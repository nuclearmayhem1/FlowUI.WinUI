using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using FlowElement = FlowUI.WinUI.Core.UIElement;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.ApplicationModel.DataTransfer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.UI;
using Microsoft.UI.Xaml.Media;

namespace FlowUI.WinUI.Tests;

public sealed class TestDashboard
{
    private readonly ContentControl _testHost;

    private readonly UIState<bool> _running = new(false);
    private readonly UIState<string> _status = new("Ready");
    private readonly UIState<string> _summary = new("No tests executed");
    private readonly UIState<double> _progress = new(0);

    private readonly List<TestResult> _results = new();
    private readonly UIState<string> _totals = new("No tests executed");
    private readonly UIState<string> _errors = new("No tests executed");

    public UIStack Root { get; }

    public TestDashboard(ContentControl testHost)
    {
        _testHost = testHost;

        Root = new UIStack
    {
        new UIText("Regression dashboard").Tag("Heading"),

        new UIText("")
            .Native(x => x.Text = _status.Value),

        new UIStack
        {
            new UIText("Test suites").Tag("Caption"),

            RunButton("Run all", true, true, true, true, true, true, true, true, true, true, true, true, spatial: true, compatibility: true, layering: true, foldout: true, grid3D: true, stackStacking: true, image: true)
                .Tag("RunAll"),

            new UIFlexGrid(new FlowElement[,]
            {
                {
                    RunButton("Pipeline", true, false),
                    RunButton("Omnibus", false, true),
                    RunButton("Evaluation", false, false, true)
                },
                {
                    RunButton("Structural", false, false, false, true),
                    RunButton("Subroot", false, false, false, false, true),
                    RunButton("Geometry", false, false, false, false, false, true)
                },
                {
                    RunButton("Native layout", false, false, false, false, false, false, true),
                    RunButton("Appearance", false, false, false, false, false, false, false, true),
                    RunButton("Composition", false, false, composition: true)
                },
                {
                    RunButton("Lifted expressions", false, false, liftedExpressions: true),
                    RunButton("Fields", false, false, fields: true),
                    RunButton("TreeView", false, false, treeView: true)
                },
                {
                    RunButton("Spatial layout", false, false, spatial: true),
                    RunButton("Component compatibility", false, false, compatibility: true),
                    RunButton("Both spatial suites", false, false, spatial: true, compatibility: true)
                }
            }),
            RunButton("Window layering", false, false, layering: true),
            RunButton("Foldout", false, false, foldout: true),
            RunButton("UIGrid3D", false, false, grid3D: true),
            RunButton("UIStack stacking", false, false, stackStacking: true),
            RunButton("UIImage", false, false, image: true)
        }.Tag("TestControls"),

        new UIProgress()
            .Native(x =>
            {
                x.Value = _progress.Value;
                x.IsIndeterminate = _running.Value;
            }),

        new UIText("")
            .Native(x => x.Text = _summary.Value),

        new ReportBox("Totals", _totals, 150),

        new ReportBox("Errors only", _errors, 260),

        new UIButton("Copy report", CopyReport)
            .Native(x => x.IsEnabled = !_running.Value &&
                _totals.Value != "No tests executed")

    }.Stylesheet(new DashboardStylesheet());
    }

    private UIButton RunButton(
        string text,
        bool pipeline,
        bool omnibus,
        bool evaluation = false,
        bool structural = false,
        bool subroot = false,
        bool geometry = false,
        bool nativeLayout = false,
        bool appearance = false,
        bool composition = false,
        bool liftedExpressions = false,
        bool fields = false,
        bool treeView = false,
        bool spatial = false,
        bool compatibility = false,
        bool layering = false,
        bool foldout = false,
        bool grid3D = false,
        bool stackStacking = false,
        bool image = false)
        => new UIButton(text, async () =>
            await RunAsync(pipeline, omnibus, evaluation, structural, subroot, geometry, nativeLayout, appearance, composition, liftedExpressions, fields, treeView, spatial, compatibility, layering, foldout, grid3D, stackStacking, image))
            .Native(x => x.IsEnabled = !_running.Value);

    private async Task RunAsync(
        bool pipeline,
        bool omnibus,
        bool evaluation,
        bool structural,
        bool subroot,
        bool geometry,
        bool nativeLayout,
        bool appearance,
        bool composition,
        bool liftedExpressions,
        bool fields,
        bool treeView,
        bool spatial,
        bool compatibility,
        bool layering,
        bool foldout,
        bool grid3D,
        bool stackStacking,
        bool image)
    {
        if (_running.Value)
            return;

        _running.Value = true;
        _progress.Value = 0;

        _results.Clear();
        _totals.Value = "Executing tests...";
        _errors.Value = "Executing tests...";
        _summary.Value = "Executing tests...";

        try
        {
            if (pipeline)
            {
                _status.Value = "Running Component Pipeline";

                await Task.Yield();

                _results.Add(ComponentPipelineTest.Run());
            }

            if (omnibus)
            {
                _status.Value = "Running Omnibus";

                await Task.Yield();

                _results.Add(
                    await FlowUIOmnibusTest.RunAsync(_testHost));
            }

            if (evaluation)
            {
                _status.Value = "Running Conditional Evaluator";

                await Task.Yield();

                _results.Add(ConditionalEvaluatorTest.Run());
            }

            if (structural)
            {
                _status.Value = "Running Structural Validation";

                await Task.Yield();

                _results.Add(StructuralValidationTest.Run());
            }

            if (subroot)
            {
                _status.Value = "Running Subroot Infrastructure";

                await Task.Yield();

                _results.Add(await SubrootInfrastructureTest.RunAsync());
            }

            if (geometry)
            {
                _status.Value = "Running UIGrid Geometry";

                await Task.Yield();

                _results.Add(UIGridGeometryTest.Run());
            }

            if (nativeLayout)
            {
                _status.Value = "Running UIGrid Native Layout";
                await Task.Yield();
                _results.Add(UIGridNativeLayoutTest.Run());
            }

            if (appearance)
            {
                _status.Value = "Running UIGrid Appearance";
                await Task.Yield();
                _results.Add(UIGridAppearanceTest.Run());
            }

            if (composition)
            {
                _status.Value = "Running Composition and Solutions";
                await Task.Yield();
                _results.Add(CompositionSolutionTest.Run());
            }

            if (liftedExpressions)
            {
                _status.Value = "Running Lifted Expressions";
                await Task.Yield();
                _results.Add(LiftedExpressionTest.Run());
            }

            if (fields)
            {
                _status.Value = "Running Field Implementations";
                await Task.Yield();
                _results.Add(FieldImplementationTest.Run());
            }

            if (treeView)
            {
                _status.Value = "Running UITreeView";
                await Task.Yield();
                _results.Add(await UITreeViewTest.RunAsync(_testHost));
            }

            if (spatial)
            {
                _status.Value = "Running Spatial Layout";
                await Task.Yield();
                _results.Add(await SpatialLayoutTest.RunAsync(_testHost));
            }

            if (compatibility)
            {
                _status.Value = "Running Spatial Component Compatibility";
                await Task.Yield();
                _results.Add(await SpatialLayoutTest.RunCompatibilityAsync(_testHost));
            }

            if (layering)
            {
                _status.Value = "Running window layering";
                await Task.Yield();
                _results.Add(await LayeringTest.RunAsync());
            }

            if (foldout)
            {
                _status.Value = "Running Foldout";
                await Task.Yield();
                _results.Add(await FoldoutTest.RunAsync());
            }

            if (grid3D)
            {
                _status.Value = "Running UIGrid3D";
                await Task.Yield();
                _results.Add(await UIGrid3DTest.RunAsync());
            }

            if (stackStacking)
            {
                _status.Value = "Running UIStack stacking";
                await Task.Yield();
                _results.Add(await UIStackStackingTest.RunAsync());
            }

            if (image)
            {
                _status.Value = "Running UIImage";
                await Task.Yield();
                _results.Add(await UIImageTest.RunAsync());
            }

            _status.Value = "Execution completed";
        }
        catch (Exception e)
        {
            _status.Value = "Execution interrupted";

            var result = new TestResult("Execution error");
            var section = new TestSection("Unexpected exception");

            section.Assertions.Add(new TestAssertion(e.ToString(), false));
            result.Sections.Add(section);
            _results.Add(result);
        }
        finally
        {
            int passed = _results.Sum(x => x.Passed);
            int failed = _results.Sum(x => x.Failed);
            int total = _results.Sum(x => x.Total);

            _summary.Value =
                $"{passed} passed | {failed} failed | {total} total";

            _progress.Value = total == 0
                ? 0
                : 100.0 * passed / total;

            _running.Value = false;

            RefreshResults();
        }
    }

    private void RefreshResults()
    {
        var totals = new StringBuilder();
        var errors = new StringBuilder();

        totals.AppendLine(_summary.Value);
        totals.AppendLine();

        foreach (var result in _results)
        {
            totals.AppendLine($"{result.Name}: {result.Passed}/{result.Total} | {result.Failed} failed | {result.Duration.TotalSeconds:F2}s");

            if (result.Failed == 0)
                continue;

            errors.AppendLine($"{result.Name} — {result.Failed} failed");

            foreach (var section in result.Sections.Where(x => x.Failed > 0))
            {
                errors.AppendLine($"  {section.Name} — {section.Failed} failed");

                foreach (var assertion in section.Assertions.Where(x => !x.Passed))
                    errors.AppendLine($"    ✗ {assertion.Name}");
            }

            errors.AppendLine();
        }

        _totals.Value = totals.ToString().TrimEnd();
        _errors.Value = errors.Length == 0 ? "No errors." : errors.ToString().TrimEnd();
    }

    private void CopyReport()
    {
        var data = new DataPackage();
        data.SetText($"{_totals.Value}\n\nErrors:\n{_errors.Value}");
        Clipboard.SetContent(data);
    }

    private sealed class ReportBox : Component<ReportBox, TextBox>
    {
        private readonly string _header;
        private readonly UIState<string> _text;
        private readonly double _height;

        public ReportBox() : this("", new UIState<string>(""), 150) { }

        public ReportBox(string header, UIState<string> text, double height)
        {
            _header = header;
            _text = text;
            _height = height;
        }

        protected override TextBox Create() => new()
        {
            Header = _header,
            IsReadOnly = true,
            AcceptsReturn = true,
            TextWrapping = TextWrapping.Wrap,
            Height = _height,
            HorizontalAlignment = HorizontalAlignment.Stretch
        };

        protected override void Configure(ComponentContext<TextBox> context)
        {
            ScrollViewer.SetVerticalScrollBarVisibility(context.Native, ScrollBarVisibility.Auto);
            context.React(native => native.Text = _text.Value);
        }
    }
}
