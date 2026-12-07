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
            var field = new UIStack().Add(~L(source)) as UIField;
            Check(field?.ValueType == typeof(int[]) && ReferenceEquals(field.Value, source), "Alternate collection remains one field");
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
        _result.Duration = watch.Elapsed;
        return _result;
    }
}
