using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Core.Component;
using FlowUI.WinUI.Core.Component.Solution;
using FlowUI.WinUI.Rendering;
using FlowUI.WinUI.Solutions;
using Microsoft.UI.Xaml.Controls;
using FlowElement = FlowUI.WinUI.Core.UIElement;
using static FlowUI.WinUI.Core.Component.ExpressionExtensions;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using FlowUI.WinUI.Core.Component.GridLayout;
using FlowUI.WinUI.Core.Component.Collection;

namespace FlowUI.WinUI.Tests;

public static class CompositionSolutionTest
{
    private static TestResult _result = null!;
    private static TestSection _section = null!;
    private sealed record Sample(int Value);
    private static bool Same(object? a, object? b) => ReferenceEquals(a, b);
    private static void Check(bool ok, string name) => _section.Assertions.Add(new(name, ok));
    private static void Reject<T>(Action action, string name) where T : Exception
    {
        try { action(); Check(false, name); }
        catch (T) { Check(true, name); }
        catch (Exception e) { Check(false, name + ": " + e); }
    }
    private static void Group(string name, Action action)
    {
        _section = new(name);
        _result.Sections.Add(_section);
        try { action(); }
        catch (Exception e) { Check(false, "Unexpected exception: " + e); }
    }
    public static TestResult Run()
    {
        var watch = Stopwatch.StartNew();
        _result = new("Composition and Solutions");
        var previous = LogicalErrorPolicy.ErrorMode;
        try
        {
            LogicalErrorPolicy.ErrorMode = LogicalErrorMode.Show;
            Group("25 - Alternate FlexGrid presentation", Test25);
            Group("01 - Declarations and patterns", Test1);
            Group("02 - Registry and precedence", Test2);
            Group("03 - Protected contracts", Test3);
            Group("04 - Singular overloads", Test4);
            Group("05 - Null materialization", Test5);
            Group("06 - Explicit association", Test6);
            Group("07 - Typed collection overloads", Test7);
            Group("08 - Runtime specialization", Test8);
            Group("09 - Normalization and recursion", Test9);
            Group("10 - Mutation and reconstruction", Test10);
            Group("11 - Cloning and identity", Test11);
            Group("12 - Ownership and cleanup", Test12);
            Group("13 - Insertion and commitment", Test13);
            Group("14 - Named composition", Test14);
            Group("15 - Dynamic composition", Test15);
            Group("16 - Fluent navigation", Test16);
            Group("17 - Window forwarding", Test17);
            Group("18 - Logical error modes", Test18);
            Group("19 - Native lifecycle", Test19);
            Group("20 - Template propagation", Test20);
            Group("21 - Reentrant resolution", Test21);
            Group("22 - Combined stress", Test22);
            Group("23 - Alternate structural solutions", Test23);
            Group("24 - Alternate collection lifecycle", Test24);
            Group("26 - Acquisition release bookkeeping", Test26);
            Group("27 - FlexGrid acquisition lifecycle", Test27);
        }
        finally { LogicalErrorPolicy.ErrorMode = previous; }
        _result.Duration = watch.Elapsed;
        return _result;
    }

    private static void Test1()
    {
        var declaration = new SolutionDeclaration<int, UIText>("test-int", n => new UIText(n.ToString()));
        Check(declaration.Name == "test-int", "Declaration name");
        Check(declaration.ResultType == typeof(UIText), "Declared result type");
        Check(Same(declaration.Pattern, SolutionPattern.Exact<int>()), "Exact pattern identity");
        Check(Same(SolutionPattern.Collection(2), SolutionPattern.Collection(2)), "Collection pattern cache");
        Reject<ArgumentOutOfRangeException>(() => SolutionPattern.Array(0), "Invalid rank rejected");
        Reject<ArgumentException>(() => new SolutionDeclaration<int, UIText>("", n => new UIText()), "Empty name rejected");
    }

    private static void Test2()
    {
        var general = new SolutionDeclaration<Sample, UIText>("test-general", x => new UIText("general"));
        var specific = new SolutionDeclaration<Sample, UIText>("test-default", x => new UIText("default"));
        var explicitSolution = new SolutionDeclaration<Sample, UIText>("test-explicit", x => new UIText("explicit"));
        SolutionRegistry.Register(general);
        try
        {
            Check(Same(SolutionRegistry.Get(general.Name), general), "Named registration");
            Reject<InvalidOperationException>(() => SolutionRegistry.Register(general), "Duplicate registration rejected");
            var gr = SolutionRegistry.SetGeneral(SolutionPattern.Singular<Sample>(), general);
            try
            {
                Check((new UIStack().Add(new Sample(1)) as UIText)?.Text.Value == "general", "General selected");
                var dr = SolutionRegistry.SetDefault(SolutionPattern.Exact<Sample>(), specific);
                try
                {
                    Check((new UIStack().Add(new Sample(1)) as UIText)?.Text.Value == "default", "Default precedes general");
                    Check((new UIStack().Add(new Sample(1).SetExplicit(explicitSolution)) as UIText)?.Text.Value == "explicit", "Explicit precedes default");
                }
                finally { SolutionRegistry.RemoveDefault(dr); }
                Check((new UIStack().Add(new Sample(1)) as UIText)?.Text.Value == "general", "General restored");
            }
            finally { SolutionRegistry.RemoveGeneral(gr); }
        }
        finally { SolutionRegistry.Unregister(general.Name); }
        Reject<KeyNotFoundException>(() => SolutionRegistry.Get(general.Name), "Unregistered name absent");
    }

    private static void Test3()
    {
        var bad = new SolutionDeclaration<int, UIIndicator>("test-bad-int", n => new UIIndicator(true));
        Reject<LogicalContractException>(() => SolutionRegistry.SetDefault(SolutionPattern.Exact<int>(), bad), "Incompatible protected default rejected");
        UIText? text = new UIStack().Add(42);
        Check(text?.Text.Value == "42", "Original default retained");
        UIIndicator? indicator = new UIStack().Add(42.SetExplicit(bad));
        Check(indicator?.IsOn == true, "Explicit alternative permitted");
    }

    private static void Test4()
    {
        var root = new UIStack();
        UIText? v0 = root.Add("hello"); Check(v0 != null && Same(v0.Parent, root), "Typed primitive 1");
        UIText? v1 = root.Add('a'); Check(v1 != null && Same(v1.Parent, root), "Typed primitive 2");
        UIText? v2 = root.Add((byte)1); Check(v2 != null && Same(v2.Parent, root), "Typed primitive 3");
        UIText? v3 = root.Add((sbyte)1); Check(v3 != null && Same(v3.Parent, root), "Typed primitive 4");
        UIText? v4 = root.Add((short)1); Check(v4 != null && Same(v4.Parent, root), "Typed primitive 5");
        UIText? v5 = root.Add((ushort)1); Check(v5 != null && Same(v5.Parent, root), "Typed primitive 6");
        UIText? v6 = root.Add(1); Check(v6 != null && Same(v6.Parent, root), "Typed primitive 7");
        UIText? v7 = root.Add(1u); Check(v7 != null && Same(v7.Parent, root), "Typed primitive 8");
        UIText? v8 = root.Add(1L); Check(v8 != null && Same(v8.Parent, root), "Typed primitive 9");
        UIText? v9 = root.Add(1UL); Check(v9 != null && Same(v9.Parent, root), "Typed primitive 10");
        UIText? v10 = root.Add((nint)1); Check(v10 != null && Same(v10.Parent, root), "Typed primitive 11");
        UIText? v11 = root.Add((nuint)1); Check(v11 != null && Same(v11.Parent, root), "Typed primitive 12");
        UIText? v12 = root.Add((Half)1); Check(v12 != null && Same(v12.Parent, root), "Typed primitive 13");
        UIText? v13 = root.Add(1f); Check(v13 != null && Same(v13.Parent, root), "Typed primitive 14");
        UIText? v14 = root.Add(1d); Check(v14 != null && Same(v14.Parent, root), "Typed primitive 15");
        UIText? v15 = root.Add(1m); Check(v15 != null && Same(v15.Parent, root), "Typed primitive 16");
        UIText? v16 = root.Add((Int128)1); Check(v16 != null && Same(v16.Parent, root), "Typed primitive 17");
        UIText? v17 = root.Add((UInt128)1); Check(v17 != null && Same(v17.Parent, root), "Typed primitive 18");
        UIText? v18 = root.Add(new BigInteger(1)); Check(v18 != null && Same(v18.Parent, root), "Typed primitive 19");
        UIText? v19 = root.Add(DateTime.UnixEpoch); Check(v19 != null && Same(v19.Parent, root), "Typed primitive 20");
        UIText? v20 = root.Add(DateTimeOffset.UnixEpoch); Check(v20 != null && Same(v20.Parent, root), "Typed primitive 21");
        UIText? v21 = root.Add(new DateOnly(2026, 1, 1)); Check(v21 != null && Same(v21.Parent, root), "Typed primitive 22");
        UIText? v22 = root.Add(new TimeOnly(1, 0)); Check(v22 != null && Same(v22.Parent, root), "Typed primitive 23");
        UIText? v23 = root.Add(TimeSpan.Zero); Check(v23 != null && Same(v23.Parent, root), "Typed primitive 24");
        UIText? v24 = root.Add(Guid.Empty); Check(v24 != null && Same(v24.Parent, root), "Typed primitive 25");
        UIIndicator? flag = root.Add(true);
        Check(flag?.IsOn == true, "Boolean overload");
        var existing = new UIText("existing");
        Check(Same(root.Add(existing), existing), "Existing identity");
        Check(root.Children.Count == 27, "All entries committed");
    }

    private static void Test5()
    {
        var root = new UIStack();
        UIText? text = root.Add<UIText>(null);
        Check(text != null && Same(text.Parent, root), "Typed component materialized");
        Check(root.Add((object?)null)?.GetType() == typeof(FlowElement), "Untyped null materialized");
        UIText? missing = root.Add((string?)null);
        Check(missing == null && root.Children[2].GetType() == typeof(FlowElement), "Null string fallback");
        Reject<ArgumentNullException>(() => root.Add((int[])null!), "Null array rejected");
        Check(root.Children.Count == 3, "Rejected null array unchanged");
    }

    private static void Test6()
    {
        var a = new SolutionDeclaration<int, UIText>("test-a", n => new UIText("a"));
        var b = new SolutionDeclaration<int, UIText>("test-b", n => new UIText("b"));
        var expression = 7.SetExplicit(a);
        Check(expression.Source == 7 && Same(expression.Solution, a), "Deferred metadata");
        UIText? first = new UIStack().Add(expression);
        UIText? second = new UIStack().Add(expression.SetExplicit(b));
        Check(first?.Text.Value == "a", "Original association");
        Check(second?.Text.Value == "b", "Reassociation");
        Check(expression.ClearExplicit() == 7, "Clear returns source");
        Check(!Same(first, new UIStack().Add(expression)), "Reusable expression independent");
    }

    private static void Test7()
    {
        var root = new UIStack();
        int[] array = { 1, 2 };
        int[,] matrix = { { 1, 2 }, { 3, 4 } };
        IList<int> list = new List<int> { 1, 2 };
        IReadOnlyList<int> readOnly = new List<int> { 1, 2 };
        IEnumerable<int> enumerable = new List<int> { 1, 2 };
        UICollection1D<int> a = root.Add(array);
        UICollection2D<int> b = root.Add(matrix);
        UICollectionList<int> c = root.Add(list);
        UICollectionReadOnlyList<int> d = root.Add(readOnly);
        UICollectionEnumerable<int> e = root.Add(enumerable);
        Check(Same(a.Source, array), "Array source identity");
        Check(Same(b.Source, matrix) && b.RowCount == 2 && b.ColumnCount == 2, "Matrix dimensions");
        Check(Same(c.Source, list), "Mutable list source");
        Check(Same(d.Source, readOnly), "Declared read-only contract");
        Check(Same(e.Source, enumerable), "Declared enumerable contract");
        UICollection1D<int> f = root.Add(array.SetExplicit(StackSolution.Declaration));
        Check(Same(f.Source, array), "Explicit collection wrapper");
    }

    private static void Test8()
    {
        var root = new UIStack();
        Check(root.Add((object)new int[2]) is UICollection1D<int>, "Boxed array");
        Check(root.Add((object)new int[2, 2]) is UICollection2D<int>, "Boxed matrix");
        Check(root.Add((object)new List<int>()) is UICollectionList<int>, "Boxed list");
        Check(root.Add((object)new ArrayList())?.GetType() == typeof(UICollection), "Non-generic fallback");
        Check(root.Add((object)new int[1, 1, 1]) is UICollection3D<int>, "Boxed 3D array");
        Check(root.Add((object)new int[1, 1, 1, 1])?.GetType() == typeof(UICollection), "Higher rank fallback");
        Check(root.Add((object)"abc") is UIText, "String remains singular");
    }

    private static void Test9()
    {
        SolutionStructure? seen = null;
        var solution = new SolutionDeclaration<UIStack>("test-shape", SolutionPattern.Array(2), c => { seen = c.Structure; return new UIStack(); });
        var matrix = new int[,] { { 1, 2 }, { 3, 4 } };
        var wrapper = new UIStack().Add(matrix.SetExplicit(solution));
        Check(seen?.Rank == 2 && seen.Dimensions.SequenceEqual(new[] { 2, 2 }), "Normalized dimensions");
        Check(seen?.Members.Count == 4, "Normalized member count");
        Check(seen?.Members[3].Coordinates.SequenceEqual(new[] { 1, 1 }) == true, "Row-major coordinates");
        Check(seen?.Members[3].Value is int n && n == 4, "Member value");
        var nested = new UIStack().Add(new[] { new[] { 1, 2 }, new[] { 3 } });
        Check(nested.Count == 2 && nested[1][0] == 3, "Jagged source access");
    }

    private static void Test10()
    {
        var source = new[] { 1, 2 };
        int calls = 0;
        var solution = new SolutionDeclaration<UIStack>("test-mutation", SolutionPattern.Collection(1), c => { calls++; return new UIStack(); });
        var wrapper = new UIStack().Add(source.SetExplicit(solution));
        Check(calls == 1, "Initial resolution");
        wrapper[0] = 9;
        Check(source[0] == 9 && calls == 2, "Indexer mutation resolves");
        source[1] = 8;
        Check(calls == 2, "External mutation not automatically observed");
        wrapper.Resolve();
        Check(calls == 3, "Explicit reconstruction");
        var list = new UIStack().Add((IList<int>)new List<int> { 1 });
        list.Add(2); list.Insert(0, 3);
        Check(list.Count == 3 && list[0] == 3, "List insertion");
        Check(list.Remove(2) && list.Count == 2, "List removal");
        list.Clear(); Check(list.Count == 0, "List clear");
    }

    private static void Test11()
    {
        var source = new[] { new UIText("a"), new UIText("b") };
        var wrapper = new UIStack().Add(source);
        var clone = wrapper.Clone();
        Check(!Same(wrapper, clone) && !Same(wrapper.Source, clone.Source), "Independent wrapper and source");
        Check(!Same(source[0], clone[0]), "Component cloned");
        clone[0].Text.Value = "changed";
        Check(source[0].Text.Value == "a", "Clone state independent");
        var slots = new UIText[2];
        var materialized = new UIStack().Add(slots);
        Check(slots.All(x => x != null), "Writable component slots materialized");
        Check(Same(slots[0], materialized[0]), "Materialized identity");
    }

    private static void Test12()
    {
        var owner = new UIStack();
        var child = new UIText("owned"); owner.Add(child);
        var destination = new UIStack();
        Reject<InvalidOperationException>(() => destination.Add(child), "Already owned child rejected");
        Check(Same(child.Parent, owner) && destination.Children.Count == 0, "Ownership unchanged");
        var fresh = new UIText("fresh");
        var failing = new SolutionDeclaration<UIStack>("test-cleanup", SolutionPattern.Collection(1), c => { var stack = new UIStack(); stack.Children.Add(c.ResolveMember(c.Structure.Members[0])!); throw new InvalidOperationException("intentional"); });
        var wrapper = destination.Add(new[] { fresh }.SetExplicit(failing));
        Check(fresh.Parent == null, "Failed solution releases acquisition");
        Check(Same(wrapper.Parent, destination), "Failed collection wrapper retained");
    }

    private static void Test13()
    {
        var root = new UIStack { "a", "c" };
        UIText? middle = root.Insert(1, "b");
        Check(Same(root.Children[1], middle), "Inserted representation identity");
        int calls = 0;
        var solution = new SolutionDeclaration<int, UIText>("test-insert", n => { calls++; return new UIText(); });
        Reject<ArgumentOutOfRangeException>(() => root.Insert(99, 1.SetExplicit(solution)), "Invalid index rejected");
        Check(calls == 0 && root.Children.Count == 3, "Prevalidation precedes resolution");
    }

    private static void Test14()
    {
        var root = new UIStack();
        root["a"] = "first"; root["b"] = true;
        var first = root.Get<UIText>("a");
        Check(first?.Text.Value == "first", "Typed named retrieval");
        root["a"] = 12;
        Check(root.Get<UIText>("a")?.Text.Value == "12", "Named replacement");
        Check(first?.Parent == null && Same(root.Children[0], root.Get("a")), "Position and detachment");
        Check(root.Get("missing") == null, "Missing name");
    }

    private static void Test15()
    {
        var root = new UIStack(); dynamic d = root;
        d.Title = "hello";
        Check(root.Get<UIText>("Title")?.Text.Value == "hello", "Dynamic assignment");
        object added = d.Add(new[] { 1, 2 });
        Check(added is UICollection1D<int>, "Dynamic array addition");
        object inserted = d.Insert(0, true);
        Check(inserted is UIIndicator && Same(root.Children[0], inserted), "Dynamic insertion");
    }

    private static void Test16()
    {
        var root = new UIStack();
        UIStack same = root.With("first");
        Check(Same(root, same), "With returns destination");
        var child = root.Add(new UIStack())!;
        Check(Same(child.Parent, root), "Add descends");
        var deep = child.Add(new UIStack())!;
        Check(Same(deep.Finish("deep"), child), "Finish ascends one level");
        Check(Same(child.Finish("nested"), root), "Finish ascends again");
        root.With("last");
        Check(root.Children.Count == 3 && deep.Children.Count == 1 && child.Children.Count == 2, "Fluent hierarchy");
        Reject<LogicalContractException>(() => root.Finish("invalid"), "Parentless finish rejected");
        Check(root.Children.Count == 3, "Parentless finish does not compose");
    }

    private static void Test17()
    {
        var root = new UIStack(); var window = new UIWindow { Root = root };
        UIText? text = window.Add("hello");
        Check(Same(text?.Parent, root), "Window Add forwards");
        Check(Same(window.With(true), window), "Window With identity");
        UICollection1D<int> array = window.Insert(0, new[] { 1 });
        Check(Same(root.Children[0], array), "Window Insert forwards");
        window["name"] = 12;
        Check(window.Get<UIText>("name")?.Text.Value == "12", "Window named forwarding");
    }

    private static void Test18()
    {
        var failure = new SolutionDeclaration<int, UIText>("test-failure", n => throw new InvalidOperationException("intentional"));
        var previous = LogicalErrorPolicy.ErrorMode;
        try
        {
            foreach (var mode in Enum.GetValues<LogicalErrorMode>())
            {
                LogicalErrorPolicy.ErrorMode = mode;
                var root = new UIStack();
                UIText? result = root.Add(1.SetExplicit(failure));
                Check(result == null, mode + " typed failure returns null");
                Check(root.Children.Count == (mode == LogicalErrorMode.Skip ? 0 : 1), mode + " structural policy");
                if (mode == LogicalErrorMode.Show || mode == LogicalErrorMode.Closable)
                    Check(root.Children[0] is UIError, mode + " error representation");
            }
        }
        finally { LogicalErrorPolicy.ErrorMode = previous; }
    }

    private static void Test19()
    {
        var root = new UIStack(); var wrapper = root.Add(new[] { 1, 2 });
        var native = WinUIRenderer.Mount(root);
        try { Check(wrapper.IsMounted, "Collection mounted"); wrapper[0] = 8; Check(wrapper.IsMounted, "Reconstruction retains mount"); }
        finally { WinUIRenderer.Unmount(native); }
        Check(!wrapper.IsMounted && Same(wrapper.Parent, root), "Unmount preserves logical ownership");
        var remounted = WinUIRenderer.Mount(root);
        try { Check(wrapper.IsMounted, "Collection remounted"); }
        finally { WinUIRenderer.Unmount(remounted); }
    }

    private static void Test20()
    {
        var root = new UIStack()
            .TemplateScope((TextBlock x) => x.FontSize = 29);

        var member = new UIText("nested");
        root.Add(new[] { member });

        var native = WinUIRenderer.Mount(root);

        try
        {
            var panel = (StackPanel)((Border)native).Child;
            var host = (ContentControl)panel.Children[0];
            var inner = (StackPanel)((Border)host.Content).Child;

            Check(inner.Children[0] is TextBlock text &&
                text.FontSize == 29,
                "Scope reaches private presentation");
        }
        finally { WinUIRenderer.Unmount(native); }
    }

    private static void Test21()
    {
        UICollection1D<int>? wrapper = null;
        var solution = new SolutionDeclaration<UIStack>("test-reentrant", SolutionPattern.Collection(1), c => { wrapper?.Resolve(); return new UIStack(); });
        wrapper = new UIStack().Add(new[] { 1 }.SetExplicit(solution));
        Reject<LogicalContractException>(() => wrapper.Resolve(), "Reentrant reconstruction rejected");
    }

    private static void Test22()
    {
        for (int i = 0; i < 30; i++)
        {
            var root = new UIStack { "header", true, new[] { i, i + 1 } };
            var nested = root.Add(new UIStack())!;
            nested.With(new int[,] { { i, i + 1 } }).Finish("end");
            Check(root.Children.Count == 4 && nested.Children.Count == 2, "Hierarchy iteration " + i);
            Check(Same(nested.Parent, root), "Ownership iteration " + i);
        }
    }

    private static void Test23()
    {
        Check(Same(
            SolutionRegistry.Get("Wrap"),
            WrapSolution.Declaration),
            "Wrap registered");

        Check(Same(
            SolutionRegistry.Get("FlexGrid"),
            FlexGridSolution.Declaration),
            "FlexGrid registered");

        var root = new UIStack();

        int[] array = { 1, 2, 3 };
        int[,] matrix = { { 1, 2 }, { 3, 4 } };

        var ordinaryArray = root.Add(array);
        var ordinaryMatrix = root.Add(matrix);

        Check(ordinaryArray.Solution == null,
            "Ordinary array retains default resolution");

        Check(ordinaryMatrix.Solution == null,
            "Ordinary matrix retains default resolution");

        var explicitWrap = root.Add(
            array.SetExplicit(WrapSolution.Declaration));

        var explicitFlexGrid = root.Add(
            matrix.SetExplicit(FlexGridSolution.Declaration));

        Check(Same(explicitWrap.Solution, WrapSolution.Declaration),
            "Explicit Wrap selection");

        Check(Same(explicitFlexGrid.Solution, FlexGridSolution.Declaration),
            "Explicit FlexGrid selection");

        var alternateArray = root.Add(~array.L) as UICollection1D<int>;
        var alternateMatrix = root.Add(~matrix.L) as UICollection2D<int>;

        Check(alternateArray != null,
            "Alternate array retains typed wrapper");

        Check(alternateMatrix != null,
            "Alternate matrix retains typed wrapper");

        Check(Same(alternateArray?.Source, array),
            "Alternate array source identity");

        Check(Same(alternateMatrix?.Source, matrix),
            "Alternate matrix source identity");

        Check(Same(alternateArray?.Solution, WrapSolution.Declaration),
            "Alternate array selects Wrap");

        Check(Same(alternateMatrix?.Solution, FlexGridSolution.Declaration),
            "Alternate matrix selects FlexGrid");

        IList<int> list = new List<int> { 1, 2 };
        IReadOnlyList<int> readOnly = new List<int> { 3, 4 };
        IEnumerable<int> enumerable = Enumerable.Range(1, 3);

        var alternateList = root.Add(~list.L) as UICollectionList<int>;

        var alternateReadOnly =
            root.Add(~readOnly.L) as UICollectionReadOnlyList<int>;

        var alternateEnumerable =
            root.Add(~enumerable.L) as UICollectionEnumerable<int>;

        Check(alternateList != null &&
            Same(alternateList.Source, list) &&
            Same(alternateList.Solution, WrapSolution.Declaration),
            "Alternate mutable list");

        Check(alternateReadOnly != null &&
            Same(alternateReadOnly.Source, readOnly) &&
            Same(alternateReadOnly.Solution, WrapSolution.Declaration),
            "Alternate read-only list");

        Check(alternateEnumerable != null &&
            Same(alternateEnumerable.Source, enumerable) &&
            Same(alternateEnumerable.Solution, WrapSolution.Declaration),
            "Alternate enumerable");

        Check(root.Add(~"abc".L) is UIField,
            "String remains a singular field");

        Check(root.Add(~5.L) is UIField,
            "Integer remains a singular field");

        Check(root.Add(~false.L) is UIField,
            "Boolean remains a singular field");

        Check(root.Add(~L<int[]>([10, 20])) is UICollection1D<int>,
            "Inline alternate collection expression");

        Check(root.Add(~L([10, 20])) is UICollection1D<int> a &&
    Same(a.Solution, WrapSolution.Declaration),
    "Inferred inline integer collection via L");

        Check(root.Add(~Lift([10, 20])) is UICollection1D<int> b &&
            Same(b.Solution, WrapSolution.Declaration),
            "Inferred inline integer collection via Lift");

        Check(root.Add(~L(["a", "b"])) is UICollection1D<string> c &&
            Same(c.Solution, WrapSolution.Declaration),
            "Inferred inline string collection");

        Check(root.Add(~L([true, false])) is UICollection1D<bool> d &&
            Same(d.Solution, WrapSolution.Declaration),
            "Inferred inline boolean collection");

        Check(root.Add(L([10, 20])) is UICollection1D<int> e &&
            e.Solution == null,
            "Inferred lifting retains default structural interpretation");

        var inline = new UIStack
        {
            new[] { 2 },
            ~L([2]),
            2,
            ~2.L
        };

        Check(inline.Children.Count == 4 &&
            inline.Children[0] is UICollection &&
            inline.Children[1] is UICollection1D<int> wrapped &&
            Same(wrapped.Solution, WrapSolution.Declaration) &&
            inline.Children[2] is UIText &&
            inline.Children[3] is UIField,
            "Concise algebraic composition");

        var overridden = root.Add(
            (~array.L).SetExplicit(StackSolution.Declaration))
            as UICollection1D<int>;

        Check(Same(overridden?.Solution, StackSolution.Declaration),
            "Explicit solution precedes alternate selection");
    }

    private static void Test24()
    {
        var root = new UIStack();

        int[] source = { 1, 2, 3 };

        var wrapper = root.Add(~source.L) as UICollection1D<int>;

        Check(wrapper != null, "Alternate wrapper constructed");

        if (wrapper == null)
            return;

        wrapper[0] = 9;

        Check(source[0] == 9,
            "Alternate array mutation reaches source");

        Check(Same(wrapper.Solution, WrapSolution.Declaration),
            "Mutation retains alternate solution");

        wrapper.Resolve();

        Check(Same(wrapper.Solution, WrapSolution.Declaration),
            "Reconstruction retains alternate solution");

        var clone = wrapper.Clone();

        Check(!Same(wrapper, clone),
            "Alternate clone has independent identity");

        Check(!Same(wrapper.Source, clone.Source),
            "Alternate clone has independent source");

        Check(Same(clone.Solution, WrapSolution.Declaration),
            "Clone retains alternate solution");

        clone[0] = 20;

        Check(source[0] == 9,
            "Clone mutation independent");

        var first = new UIText("first");
        var second = new UIText("second");

        var componentWrapper = root.Add(
            ~new[] { first, second }.L)
            as UICollection1D<UIText>;

        Check(componentWrapper != null,
            "Alternate component collection constructed");

        Check(first.LogicalParent is UIWrap &&
            Same(first.LogicalParent, second.LogicalParent),
            "Components owned by Wrap presentation");

        Check(first.LogicalParent is UIWrap wrap &&
            wrap.Orientation.Value == UIOrientation.Horizontal,
            "Root Wrap orientation");

        Check(first.Parent == null && second.Parent == null,
            "Private Wrap presentation ownership remains concealed");

        componentWrapper?.Resolve();

        Check(first.LogicalParent is UIWrap &&
            Same(first.LogicalParent, second.LogicalParent),
            "Reconstruction reacquires existing components");

        Check(componentWrapper != null &&
            Same(componentWrapper[0], first) &&
            Same(componentWrapper[1], second),
            "Reconstruction preserves component identity");

        var nestedFirst = new UIText("nested");

        var nested = root.Add(new[]
        {
        ~new[] { nestedFirst }.L
    });

        Check(nested != null,
            "Nested alternate collection constructed");

        Check(nestedFirst.Parent is UIWrap nestedWrap &&
            nestedWrap.Orientation.Value == UIOrientation.Vertical,
            "Nested Wrap orientation follows depth");

        var native = WinUIRenderer.Mount(root);

        try
        {
            Check(wrapper.IsMounted,
                "Alternate wrapper mounted");

            var panel = (StackPanel)((Border)native).Child;
            var host = (ContentControl)panel.Children[0];

            Check(host.Content is Border border &&
                border.Child is CommunityToolkit.WinUI.Controls.WrapPanel,
                "Alternate presentation uses native WrapPanel");

            wrapper[1] = 30;

            Check(wrapper.IsMounted,
                "Mounted mutation retains wrapper mount");

            Check(host.Content is Border updated &&
                updated.Child is CommunityToolkit.WinUI.Controls.WrapPanel,
                "Mounted reconstruction retains Wrap presentation");
        }
        finally
        {
            WinUIRenderer.Unmount(native);
        }

        Check(!wrapper.IsMounted && Same(wrapper.Parent, root),
            "Unmount preserves alternate logical ownership");

        var remounted = WinUIRenderer.Mount(root);

        try
        {
            Check(wrapper.IsMounted,
                "Alternate wrapper remounted");
        }
        finally
        {
            WinUIRenderer.Unmount(remounted);
        }
    }

    private static T? FindNative<T>(DependencyObject root)
    where T : DependencyObject
    {
        if (root is T match)
            return match;

        for (int i = 0;
            i < VisualTreeHelper.GetChildrenCount(root);
            i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            var result = FindNative<T>(child);

            if (result != null)
                return result;
        }

        return null;
    }

    private static IEnumerable<string> GridTexts(
    GridLayoutPanel grid)
    => grid.Children
        .OfType<GridMemberHost>()
        .Select(host => host.Representation)
        .OfType<TextBlock>()
        .Select(text => text.Text);

    private static void Test25()
    {
        var root = new UIStack();

        int[,] source =
        {
        { 11, 12, 13 },
        { 21, 22, 23 }
    };

        var wrapper = root.Add(~source.L)
            as UICollection2D<int>;

        Check(wrapper != null,
            "Alternate matrix wrapper constructed");

        if (wrapper == null)
            return;

        Check(Same(wrapper.Source, source),
            "Alternate matrix retains source identity");

        Check(wrapper.RowCount == 2 &&
            wrapper.ColumnCount == 3,
            "Alternate matrix retains rectangular dimensions");

        Check(Same(wrapper.Solution, FlexGridSolution.Declaration),
            "Alternate matrix selects FlexGrid");

        var native = WinUIRenderer.Mount(root);

        try
        {
            var panel = (StackPanel)((Border)native).Child;
            var host = (ContentControl)panel.Children[0];

            GridLayoutPanel? GetGrid()
                => host.Content is DependencyObject content
                    ? FindNative<GridLayoutPanel>(content)
                    : null;

            Check(wrapper.IsMounted,
                "Alternate matrix mounted");

            var grid = GetGrid();

            Check(grid != null,
                "Alternate matrix uses native GridLayoutPanel");

            Check(grid?.Children.Count == 6,
                "Native grid contains six members");

            Check(grid != null &&
                GridTexts(grid).SequenceEqual(new[]
                {
                "11", "12", "13",
                "21", "22", "23"
                }),
                "Native members retain row-major ordering");

            wrapper[1, 2] = 99;

            Check(source[1, 2] == 99,
                "Matrix mutation reaches authoritative source");

            Check(wrapper.IsMounted,
                "Matrix mutation retains wrapper mount");

            Check(Same(wrapper.Solution, FlexGridSolution.Declaration),
                "Matrix mutation retains alternate solution");

            var updated = GetGrid();

            Check(updated != null,
                "Reconstruction retains native FlexGrid");

            Check(updated != null && !Same(updated, grid),
                "Reconstruction replaces private native presentation");

            Check(updated != null &&
                GridTexts(updated).SequenceEqual(new[]
                {
                "11", "12", "13",
                "21", "22", "99"
                }),
                "Reconstructed native matrix reflects mutation");

            source[0, 0] = 77;
            wrapper.Resolve();

            var resolved = GetGrid();

            Check(resolved != null && !Same(resolved, updated),
                "Explicit reconstruction replaces native presentation");

            Check(resolved != null &&
                GridTexts(resolved).SequenceEqual(new[]
                {
                "77", "12", "13",
                "21", "22", "99"
                }),
                "Explicit reconstruction reflects external mutation");
        }
        finally
        {
            WinUIRenderer.Unmount(native);
        }

        Check(!wrapper.IsMounted &&
            Same(wrapper.Parent, root),
            "Unmount preserves matrix logical ownership");

        var remounted = WinUIRenderer.Mount(root);

        try
        {
            Check(wrapper.IsMounted,
                "Alternate matrix remounted");

            var panel = (StackPanel)((Border)remounted).Child;
            var host = (ContentControl)panel.Children[0];

            var grid = FindNative<GridLayoutPanel>(
                host.Content as DependencyObject ?? host);

            Check(grid != null,
                "Remount restores native FlexGrid");

            Check(grid != null &&
                GridTexts(grid).SequenceEqual(new[]
                {
                "77", "12", "13",
                "21", "22", "99"
                }),
                "Remount restores authoritative matrix values");
        }
        finally
        {
            WinUIRenderer.Unmount(remounted);
        }

        var clone = wrapper.Clone();

        Check(!Same(clone, wrapper) &&
            !Same(clone.Source, wrapper.Source),
            "Matrix clone retains independent identity and source");

        Check(Same(clone.Solution, FlexGridSolution.Declaration),
            "Matrix clone retains alternate solution");

        clone[0, 0] = 500;

        Check(source[0, 0] == 77 &&
            clone[0, 0] == 500,
            "Matrix clone mutation remains independent");

        var first = new UIText("first");
        var second = new UIText("second");
        var third = new UIText("third");
        var fourth = new UIText("fourth");

        var components = new[,]
        {
        { first, second },
        { third, fourth }
    };

        var componentWrapper = root.Add(~components.L)
            as UICollection2D<UIText>;

        Check(componentWrapper != null,
            "Alternate component matrix constructed");

        if (componentWrapper == null)
            return;

        var members = new[] { first, second, third, fourth };
        var previousParent = first.LogicalParent;

        Check(previousParent != null &&
            members.All(member =>
                Same(member.LogicalParent, previousParent)),
            "Component matrix members share private composition");

        Check(members.All(member => member.Parent == null),
            "Private FlexGrid ownership remains concealed");

        componentWrapper.Resolve();

        var currentParent = first.LogicalParent;

        Check(currentParent != null &&
            !Same(currentParent, previousParent),
            "Reconstruction creates new private composition");

        Check(members.All(member =>
            Same(member.LogicalParent, currentParent)),
            "Reconstruction reacquires component matrix members");

        Check(members.All(member => member.Parent == null),
            "Reconstruction preserves concealed ownership");

        Check(Same(componentWrapper[0, 0], first) &&
            Same(componentWrapper[0, 1], second) &&
            Same(componentWrapper[1, 0], third) &&
            Same(componentWrapper[1, 1], fourth),
            "Reconstruction preserves component coordinate identity");
    }

    private static void Test26()
    {
        // A — Ordinary container release

        var source = new UIText("source");
        var parent = new UIStack();

        var acquisitions = new CollectionAcquisitions();

        acquisitions.Register(source);
        acquisitions.RegisterGenerated(parent);

        parent.Add(source);

        acquisitions.ObserveAcquisition(source, parent);
        acquisitions.ValidatePresentation(parent);

        acquisitions.Release();

        Check(
            source.LogicalParent == null,
            "Ordinary acquisition release detaches source");

        Check(
            parent.Children.Count == 0,
            "Ordinary acquisition release updates container");

        acquisitions.Release();

        Check(
            source.LogicalParent == null,
            "Completed acquisition release is repeatable");


        // B — Stale acquisition after transfer

        var transferred = new UIText("transferred");
        var previous = new UIStack();
        var destination = new UIStack();

        acquisitions = new CollectionAcquisitions();

        acquisitions.Register(transferred);
        acquisitions.RegisterGenerated(previous);

        previous.Add(transferred);

        acquisitions.ObserveAcquisition(transferred, previous);
        acquisitions.ValidatePresentation(previous);

        previous.Remove(transferred);
        destination.Add(transferred);

        acquisitions.Release();

        Check(
            Same(transferred.LogicalParent, destination),
            "Stale acquisition preserves transferred source");

        Check(
            destination.Children.Count == 1 &&
            Same(destination.Children[0], transferred),
            "Stale release preserves destination composition");


        // C — Stale acquisition with identical parent
        // but a different ownership version

        var reacquired = new UIText("reacquired");
        var original = new UIStack();

        acquisitions = new CollectionAcquisitions();

        acquisitions.Register(reacquired);
        acquisitions.RegisterGenerated(original);

        original.Add(reacquired);

        acquisitions.ObserveAcquisition(reacquired, original);
        acquisitions.ValidatePresentation(original);

        var version = reacquired.OwnershipVersion;

        original.Remove(reacquired);
        original.Add(reacquired);

        Check(
            reacquired.OwnershipVersion != version,
            "Reacquisition changes ownership version");

        acquisitions.Release();

        Check(
            Same(reacquired.LogicalParent, original),
            "Stale version protects reacquired source");

        Check(
            original.Children.Count == 1 &&
            Same(original.Children[0], reacquired),
            "Stale version preserves original container structure");
    }

    private static void Test27()
    {
        var first = new UIText("first");
        var second = new UIText("second");
        var third = new UIText("third");
        var fourth = new UIText("fourth");

        var source = new[,]
        {
        { first, second },
        { third, fourth }
    };

        var elements = new[]
        {
        first, second, third, fourth
    };

        var root = new UIStack();

        var wrapper = root.Add(~source.L)
            as UICollection2D<UIText>;

        Check(
            wrapper != null,
            "FlexGrid lifecycle wrapper constructed");

        if (wrapper == null)
            return;


        // A — Repeated detached reconstruction

        for (int i = 0; i < 3; i++)
        {
            var previous = first.LogicalParent;

            wrapper.Resolve();

            var current = first.LogicalParent;

            Check(
                current != null &&
                !Same(previous, current),
                $"Detached reconstruction {i + 1} replaces composition");

            Check(
                current != null &&
                elements.All(element =>
                    Same(element.LogicalParent, current)),
                $"Detached reconstruction {i + 1} reacquires all members");

            Check(
                elements.All(element => element.Parent == null),
                $"Detached reconstruction {i + 1} preserves isolation");

            Check(
                previous != null &&
                !previous.Children.Any(child =>
                    elements.Any(element => Same(child, element))),
                $"Detached reconstruction {i + 1} releases previous members");
        }


        // B — Mounted reconstruction

        var native = WinUIRenderer.Mount(root);

        try
        {
            Check(
                wrapper.IsMounted &&
                elements.All(element => element.IsMounted),
                "Initial collection and source members mounted");

            var panel = (StackPanel)((Border)native).Child;
            var host = (ContentControl)panel.Children[0];

            GridLayoutPanel? GetGrid()
                => host.Content is DependencyObject content
                    ? FindNative<GridLayoutPanel>(content)
                    : null;

            for (int i = 0; i < 3; i++)
            {
                var previousParent = first.LogicalParent;
                var previousGrid = GetGrid();

                wrapper.Resolve();

                var currentParent = first.LogicalParent;
                var currentGrid = GetGrid();

                Check(
                    wrapper.IsMounted,
                    $"Mounted reconstruction {i + 1} retains wrapper");

                Check(
                    elements.All(element => element.IsMounted),
                    $"Mounted reconstruction {i + 1} remounts all sources");

                Check(
                    currentParent != null &&
                    !Same(previousParent, currentParent),
                    $"Mounted reconstruction {i + 1} replaces composition");

                Check(
                    currentParent != null &&
                    elements.All(element =>
                        Same(element.LogicalParent, currentParent)),
                    $"Mounted reconstruction {i + 1} reacquires all sources");

                Check(
                    previousGrid != null &&
                    currentGrid != null &&
                    !Same(previousGrid, currentGrid),
                    $"Mounted reconstruction {i + 1} replaces native grid");

                Check(
                    currentGrid != null &&
                    currentGrid.Children.Count == 4,
                    $"Mounted reconstruction {i + 1} retains four hosts");

                Check(
                    currentGrid != null &&
                    GridTexts(currentGrid).SequenceEqual(new[]
                    {
                    "first", "second", "third", "fourth"
                    }),
                    $"Mounted reconstruction {i + 1} preserves native values");
            }
        }
        finally
        {
            WinUIRenderer.Unmount(native);
        }

        Check(
            !wrapper.IsMounted &&
            elements.All(element => !element.IsMounted),
            "Unmount releases all native lifetimes");

        Check(
            Same(wrapper[0, 0], first) &&
            Same(wrapper[0, 1], second) &&
            Same(wrapper[1, 0], third) &&
            Same(wrapper[1, 1], fourth),
            "Repeated reconstruction preserves coordinate identities");


        // C — Direct authorized FlexGrid release
        // and occupancy reconciliation

        var a = new UIText("A");
        var b = new UIText("B");
        var c = new UIText("C");

        var grid = new UIFlexGrid(new FlowElement[,]
        {
        { a, a },
        { b, c }
        });

        var privateRoot = a.LogicalParent;

        Check(
            privateRoot != null,
            "Spanning member belongs to private composition");

        if (privateRoot == null)
            return;

        grid.RequestSubrootAcquisitionRelease(privateRoot, a);

        var occupancy = grid.GetOccupancy();

        Check(
            a.LogicalParent == null,
            "Authorized release detaches spanning member");

        Check(
            grid.RowCount == 2 &&
            grid.ColumnCount == 2,
            "Authorized release preserves grid dimensions");

        Check(
            !Same(occupancy[0, 0], a) &&
            !Same(occupancy[0, 1], a),
            "Authorized release removes every occupied coordinate");

        Check(
            Same(occupancy[0, 0], occupancy[0, 1]),
            "Released span retains coherent placeholder occupancy");

        Check(
            Same(occupancy[1, 0], b) &&
            Same(occupancy[1, 1], c),
            "Authorized release preserves unaffected coordinates");

        Check(
            Same(b.LogicalParent, privateRoot) &&
            Same(c.LogicalParent, privateRoot),
            "Unaffected members retain private ownership");

        Check(
            !privateRoot.Children.Any(child => Same(child, a)),
            "Private composition no longer contains released member");
    }

}
