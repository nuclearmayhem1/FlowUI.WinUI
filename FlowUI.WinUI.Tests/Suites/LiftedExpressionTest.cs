using System;
using System.Diagnostics;
using System.Linq;
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Core.Component;
using FlowUI.WinUI.Core.Component.Solution;
using static FlowUI.WinUI.Core.Component.ExpressionExtensions;
using Expression = FlowUI.WinUI.Core.Component.ExpressionExtensions;
using FlowUI.WinUI.Solutions;
using FlowUI.WinUI.Core.Component.Field;

namespace FlowUI.WinUI.Tests;

public static class LiftedExpressionTest
{
    private static TestResult _result = null!;
    private static TestSection _section = null!;
    private static void Check(bool ok, string name) => _section.Assertions.Add(new(name, ok));
    private static void Group(string name, Action action)
    {
        _section = new(name);
        _result.Sections.Add(_section);
        try { action(); }
        catch (Exception e) { Check(false, "Unexpected exception: " + e); }
    }
    private static bool Bounds(ExpressionParameters p) => p.ValueGreaterThanOrEqual.SequenceEqual(new object?[] { 0 }) && p.ValueLessThanOrEqual.SequenceEqual(new object?[] { 10 });
    public static TestResult Run()
    {
        var watch = Stopwatch.StartNew();
        _result = new("Lifted Expressions");
        Group("01 - Lift and alternate", () =>
        {
            var a = L(5);
            Check(a.Value == 5 && !a.IsAlternate, "Lift preserves subject and interpretation");
            Check(Lift(5).Value == 5 && 5.Lift().Value == 5, "Lift aliases");
            Check(ReferenceEquals(a, L(a)) && ReferenceEquals(a, a.Lift()), "Repeated lift preserves expression");
            Check(ReferenceEquals(a.Parameters, L(true).Parameters), "Shared empty parameters");
            foreach (var e in new[] { 5.Alt(), 5.Alternate(), ~a, a.Alt(), a.Alternate() })
                Check(e.Value == 5 && e.IsAlternate, "Alternate preserves value");
            Check(!a.IsAlternate, "Original interpretation unchanged");
        });
        Group("02 - Relational operators", () =>
        {
            foreach (var e in new[] { L(5) < 10, 10 > L(5), L(5).LessThan(10) })
                Check(e.Parameters.ValueLessThan.SequenceEqual(new object?[] { 10 }), "Exclusive upper bound");
            foreach (var e in new[] { L(5) > 0, 0 < L(5), L(5).GreaterThan(0) })
                Check(e.Parameters.ValueGreaterThan.SequenceEqual(new object?[] { 0 }), "Exclusive lower bound");
            foreach (var e in new[] { 0 <= L(5) <= 10, 10 >= L(5) >= 0, L(5).GreaterThanOrEqual(0).LessThanOrEqual(10) })
                Check(Bounds(e.Parameters), "Inclusive bounds");
            var mixed = -40 <= ~L(21.5) < 60;
            Check(mixed.Value == 21.5 && mixed.IsAlternate, "Fractional subject");
            Check(mixed.Parameters.ValueGreaterThanOrEqual.SequenceEqual(new object?[] { -40d }), "Negative fractional-domain bound");
            Check(mixed.Parameters.ValueLessThan.SequenceEqual(new object?[] { 60d }), "Fractional-domain upper bound");
        });
        Group("03 - Equality and presence", () =>
        {
            foreach (var e in new[] { L(5) == 5, 5 == L(5), L(5).EqualTo(5) })
                Check(e.Parameters.ValueEqual.SequenceEqual(new object?[] { 5 }), "Equality declaration");
            foreach (var e in new[] { L(5) != 7, 7 != L(5), L(5).NotEqualTo(7) })
                Check(e.Parameters.ValueNotEqual.SequenceEqual(new object?[] { 7 }), "Exclusion declaration");
            var n = L<string?>((string?)null);
            Check(n.Parameters.ValueEqual.Count == 0, "Absent equality");
            Check((n == (string?)null).Parameters.ValueEqual.SequenceEqual(new object?[] { null }), "Explicit null equality");
            Check(((string?)null != n).Parameters.ValueNotEqual.SequenceEqual(new object?[] { null }), "Explicit null exclusion");
        });
        Group("04 - Consolidation and snapshots", () =>
        {
            var a = L(5); var b = a < 10; var c = b < 8; var d = b < 12;
            Check(a.Parameters.ValueLessThan.Count == 0, "Original empty");
            Check(b.Parameters.ValueLessThan.SequenceEqual(new object?[] { 10 }), "Original bound retained");
            Check(c.Parameters.ValueLessThan.SequenceEqual(new object?[] { 8 }), "Tighter upper bound");
            Check(d.Parameters.ValueLessThan.SequenceEqual(new object?[] { 10 }), "Looser upper bound ignored");
            Check(((L(5) > 0) > 2).Parameters.ValueGreaterThan.SequenceEqual(new object?[] { 2 }), "Tighter lower bound");
            Check(((L(5) >= 2) >= 0).Parameters.ValueGreaterThanOrEqual.SequenceEqual(new object?[] { 2 }), "Looser inclusive lower bound ignored");
            Check(((L(5) <= 10) <= 8).Parameters.ValueLessThanOrEqual.SequenceEqual(new object?[] { 8 }), "Tighter inclusive upper bound");
            Check((((L(5) != 1) != 2) != 1).Parameters.ValueNotEqual.SequenceEqual(new object?[] { 1, 2 }), "Distinct exclusions retained");
            Check(((L(5) == 1) == 2).Parameters.ValueEqual.SequenceEqual(new object?[] { 1, 2 }), "Conflicting equalities retained");
            Check((L(50) < 10).Value == 50, "Declaration does not coerce");
        });
        Group("05 - Operation ordering", () =>
        {
            foreach (var e in new[] { 0 <= ~L(5) <= 10, 0 <= L(5).Alt() <= 10, 0 <= Lift(5).Alternate() <= 10, (0 <= L(5) <= 10).Alt() })
                Check(e.IsAlternate && e.Value == 5 && Bounds(e.Parameters), "Equivalent operation ordering");
        });
        Group("06 - Implicit and alternate resolution", () =>
        {
            ExpressionParameters? seen = null; int calls = 0;
            var solution = new SolutionDeclaration<int, UIText>("lift-test-int", (n, context) => { calls++; seen = context.Parameters; return new UIText(n.ToString()); });
            SolutionRegistry.SetDefault(SolutionPattern.Exact<int>(), solution);
            try
            {
                var root = new UIStack();
                Check(root.Add(5) is UIText && calls == 1, "Ordinary solution");
                Check(ReferenceEquals(seen, L(5).Parameters), "Ordinary empty context");
                Check(root.Add(0 <= L(5) <= 10) is UIText && calls == 2, "Lifted implicit solution");
                Check(seen != null && Bounds(seen), "Implicit context bounds");
                var field = root.Add(0 <= ~L(5) <= 10) as UIField;
                Check(field != null && calls == 2, "Alternate bypasses solution");
                Check(field?.ValueType == typeof(int) && Equals(field.Value, 5), "Field subject and type");
                Check(field != null && Bounds(field.Parameters), "Field bounds");
            }
            finally
            {
                SolutionRegistry.SetDefault(
                    PrimitiveSolutions.Int32.Pattern,
                    PrimitiveSolutions.Int32);
            }
        });
        Group("07 - Collection retention and nested members", () =>
        {
            var expression = L(new[] { 1, 2 }).NotEqualTo(new[] { 3 });
            var wrapper = new UIStack().Add(expression) as UICollection1D<int>;
            Check(wrapper != null, "Lifted array specialization");
            if (wrapper != null)
            {
                Check(ReferenceEquals(wrapper.Parameters, expression.Parameters), "Collection parameters");
                wrapper[0] = 9; wrapper.Resolve();
                Check(ReferenceEquals(wrapper.Parameters, expression.Parameters), "Reconstruction retention");
                var clone = wrapper.Clone();
                Check(ReferenceEquals(clone.Parameters, expression.Parameters), "Clone parameters");
                Check(!ReferenceEquals(clone.Source, wrapper.Source), "Clone independent source");
            }
            var source = new[] { 1, 2 };
            var alternateExpression = ~L(source);

            var alternate = new UIStack().Add(alternateExpression)
                as UICollection1D<int>;

            Check(alternate != null &&
                ReferenceEquals(alternate.Source, source),
                "Alternate collection retains typed wrapper and source");

            Check(ReferenceEquals(
                alternate?.Solution, WrapSolution.Declaration),
                "Alternate collection selects Wrap");

            Check(ReferenceEquals(
                alternate?.Parameters, alternateExpression.Parameters),
                "Alternate collection retains parameters");
            int calls = 0; ExpressionParameters? seen = null;
            var solution = new SolutionDeclaration<int, UIText>("lift-test-member", (n, context) => { calls++; seen = context.Parameters; return new UIText(n.ToString()); });
            SolutionRegistry.SetDefault(SolutionPattern.Exact<int>(), solution);
            try
            {
                new UIStack().Add(new[] { 0 <= L(5) <= 10, ~L(6) });
                Check(calls == 1 && seen != null && Bounds(seen), "Nested lifted members route independently");
            }
            finally
            {
                SolutionRegistry.SetDefault(
                    PrimitiveSolutions.Int32.Pattern,
                    PrimitiveSolutions.Int32);
            }
        });
        Group("08 - Composition entry points", () =>
        {
            var root = new UIStack { L(5), ~L(true), 0 <= ~L(5) <= 10 };
            Check(root.Children.Count == 3 && root.Children[0] is UIText && root.Children[1] is UIField && root.Children[2] is UIField, "Initializer");
            Check(ReferenceEquals(root.With(~L(7)), root) && root.Children[3] is UIField, "Fluent composition");
            root["Bounded"] = 0 <= ~L(5) <= 10;
            Check(root.Get<UIField>("Bounded") is UIField f && Bounds(f.Parameters), "Indexed composition");
            dynamic d = root; d.Lifted = ~L(8);
            Check(root.Get<UIField>("Lifted")?.Value is int n && n == 8, "Dynamic named composition");
            object inserted = d.Insert(0, ~L(9));
            Check(inserted is UIField && ReferenceEquals(root.Children[0], inserted), "Dynamic insertion");
            var component = new UIText("identity");
            Check(ReferenceEquals(root.Add(component), component), "Ordinary identity");
        });

        Group("09 - Lift shorthand", () =>
        {
            var integer = 5.L;

            Check(integer.Value == 5 && !integer.IsAlternate,
                "Integer lift property");

            Check("hello".L.Value == "hello",
                "String lift property");

            Check(false.L.Value == false,
                "Boolean lift property");

            Check(2.5.L.Value == 2.5,
                "Double lift property");

            Check(ReferenceEquals(integer, integer.L),
                "Repeated property lift preserves identity");

            var bounded = 0 <= 5.L <= 10;

            Check(Bounds(bounded.Parameters),
                "Property lift supports constraints");

            Check(ReferenceEquals(bounded, bounded.L),
                "Property lift preserves constrained expression");

            var alternate = ~bounded.L;

            Check(alternate.IsAlternate &&
                alternate.Value == 5 &&
                Bounds(alternate.Parameters),
                "Property lift supports alternate constraints");

            var commitment = !alternate.L;

            Check(commitment.IsAlternate &&
                commitment.Parameters.IsAlternateCommitment &&
                Bounds(commitment.Parameters),
                "Property lift supports alternate commitment");

            Check(ReferenceEquals(commitment, commitment.L),
                "Property lift preserves complete expression");

            var root = new UIStack
    {
        5,
        5.L,
        ~5.L,
        !~5.L,
        0 <= ~5.L <= 10
    };

            Check(root.Children.Count == 5,
                "Property lift initializer composition");

            Check(root.Children[0] is UIText,
                "Ordinary integer display");

            Check(root.Children[1] is UIText,
                "Lifted integer display");

            Check(root.Children[2] is UIField field &&
                Equals(field.Value, 5),
                "Alternate integer field");

            Check(root.Children[3] is UIField committed &&
                committed.Parameters.IsAlternateCommitment,
                "Alternate commitment field");

            Check(root.Children[4] is UIField constrained &&
                Bounds(constrained.Parameters),
                "Constrained integer field");

            int[] array = { 1, 2 };
            int[,] matrix = { { 1, 2 }, { 3, 4 } };

            Check(ReferenceEquals(array.L.Value, array),
                "Property lift preserves array identity");

            Check(ReferenceEquals(matrix.L.Value, matrix),
                "Property lift preserves matrix identity");

            Check(root.Add(~array.L) is UICollection1D<int>,
                "Property lift alternate array");

            Check(root.Add(~matrix.L) is UICollection2D<int>,
                "Property lift alternate matrix");

            Check(~50 == -51,
                "Ordinary CLR complement unchanged");
        });

        Group("10 - Inferred collection lifting", () =>
        {
            LiftedExpression<int[]> integers = L([1, 2, 3]);
            LiftedExpression<int[]> canonical = Lift([1, 2, 3]);
            LiftedExpression<string[]> strings = L(["a", "b"]);
            LiftedExpression<bool[]> booleans = L([true, false]);
            LiftedExpression<double[]> doubles = L([1.5, 2.5]);

            Check(integers.Value.SequenceEqual(new[] { 1, 2, 3 }),
                "L infers integer array");

            Check(canonical.Value.SequenceEqual(new[] { 1, 2, 3 }),
                "Lift infers integer array");

            Check(strings.Value.SequenceEqual(new[] { "a", "b" }),
                "L infers string array");

            Check(booleans.Value.SequenceEqual(new[] { true, false }),
                "L infers boolean array");

            Check(doubles.Value.SequenceEqual(new[] { 1.5, 2.5 }),
                "L infers double array");

            Check(!integers.IsAlternate && !canonical.IsAlternate,
                "Inferred lifting retains default interpretation");

            var alternate = ~L([1, 2, 3]);

            Check(alternate.IsAlternate &&
                alternate.Value.SequenceEqual(new[] { 1, 2, 3 }),
                "Inferred collection supports alternate operator");

            int[] source = [1, 2, 3];

            LiftedExpression<int[]>[] expressions =
            {
        Lift(source),
        L(source),
        source.Lift(),
        source.L
    };

            foreach (var expression in expressions)
            {
                Check(ReferenceEquals(expression.Value, source),
                    "Lifting entry point preserves array identity");

                Check(ReferenceEquals(
                    expression.Parameters, integers.Parameters),
                    "Lifting entry point uses shared empty parameters");

                Check(!expression.IsAlternate,
                    "Lifting entry point retains default interpretation");

                Check((~expression).IsAlternate,
                    "Lifting entry point supports alternate interpretation");
            }

            Check(ReferenceEquals(integers, L(integers)),
                "Repeated L preserves collection expression");

            Check(ReferenceEquals(integers, Lift(integers)),
                "Repeated Lift preserves collection expression");

            Check(ReferenceEquals(integers, integers.Lift()),
                "Repeated extension Lift preserves collection expression");

            Check(ReferenceEquals(integers, integers.L),
                "Repeated property lift preserves collection expression");

            Check(L<int[]>([]).Value.Length == 0,
                "Explicitly typed empty collection via L");

            Check(Lift<int[]>([]).Value.Length == 0,
                "Explicitly typed empty collection via Lift");

            int[,] matrix = { { 1, 2 }, { 3, 4 } };

            Check(ReferenceEquals(L(matrix).Value, matrix),
                "Array overload does not interfere with matrix lifting");

            Check(ReferenceEquals(Lift(matrix).Value, matrix),
                "Canonical overload does not interfere with matrix lifting");
        });

        Group("11 - Fluent implementation selection", () =>
        {
            var first = new FieldImplementation<int>(
                c => new UIText("First"),
                c => new UIText("First"));

            var second = new FieldImplementation<int>(
                c => new UIText("Second"),
                c => new UIText("Second"));

            var original = 5.L;

            LiftedExpression<int>[] expressions =
            {
        5.Implementation(first),
        5.Imp(first),
        original.Implementation(first),
        original.Imp(first)
    };

            foreach (var expression in expressions)
            {
                Check(expression.Value == 5,
                    "Implementation selection preserves subject");

                Check(!expression.IsAlternate,
                    "Implementation selection preserves interpretation");

                Check(ReferenceEquals(
                    expression.Parameters.Implementation, first),
                    "Implementation selection retains declaration");

                Check(!expression.Parameters.IsAlternateCommitment,
                    "Implementation selection preserves commitment");
            }

            Check(original.Parameters.Implementation == null,
                "Original expression remains unchanged");

            var selected = original.Imp(first);

            Check(!ReferenceEquals(
                selected.Parameters, original.Parameters),
                "Implementation selection creates parameter snapshot");

            var replaced = selected.Imp(second);

            Check(ReferenceEquals(
                replaced.Parameters.Implementation, second),
                "Last implementation selection wins");

            Check(ReferenceEquals(
                selected.Parameters.Implementation, first),
                "Previous implementation snapshot remains unchanged");

            var repeated = selected.Imp(first);

            Check(ReferenceEquals(
                repeated.Parameters, selected.Parameters),
                "Repeated implementation reuses parameter snapshot");

            LiftedExpression<int>[] ordered =
            {
        0 <= ~5.Imp(first) <= 10,
        (0 <= ~5.L <= 10).Imp(first),
        ~(0 <= 5.L <= 10).Imp(first),
        (~5.L).Implementation(first)
            .GreaterThanOrEqual(0)
            .LessThanOrEqual(10)
    };

            foreach (var expression in ordered)
            {
                Check(expression.IsAlternate &&
                    expression.Value == 5,
                    "Implementation ordering preserves interpretation");

                Check(Bounds(expression.Parameters),
                    "Implementation ordering preserves constraints");

                Check(ReferenceEquals(
                    expression.Parameters.Implementation, first),
                    "Implementation ordering preserves declaration");
            }

            LiftedExpression<int>[] committed =
            {
        !~5.Imp(first),
        (!~5.L).Imp(first),
        !(~5.L).Implementation(first)
    };

            foreach (var expression in committed)
            {
                Check(expression.IsAlternate &&
                    expression.Parameters.IsAlternateCommitment,
                    "Implementation and commitment remain independent");

                Check(ReferenceEquals(
                    expression.Parameters.Implementation, first),
                    "Commitment preserves implementation");
            }

            var complete = !(0 <= ~5.Imp(first) <= 10);
            var updated = complete.Imp(second);

            Check(updated.IsAlternate &&
                updated.Parameters.IsAlternateCommitment &&
                Bounds(updated.Parameters),
                "Replacing implementation preserves other parameters");

            Check(ReferenceEquals(
                updated.Parameters.Implementation, second),
                "Complete expression accepts replacement");

            Check(ReferenceEquals(complete, complete.L),
                "Property lift preserves implementation expression");

            Check(ReferenceEquals(complete, L(complete)),
                "Static lift preserves implementation expression");

            Check(ReferenceEquals(complete, complete.Lift()),
                "Extension lift preserves implementation expression");
        });

        _result.Duration = watch.Elapsed;
        return _result;
    }
}
