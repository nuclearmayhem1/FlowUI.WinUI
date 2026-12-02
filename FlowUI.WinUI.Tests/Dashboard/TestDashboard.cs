using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.ApplicationModel.DataTransfer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        Root = new UIStack()
            .Stylesheet(new DashboardStylesheet())

            .Add(new UIText("Regression dashboard").Tag("Heading"))

            .Add(new UIText("")
                .Native(x => x.Text = _status.Value))

            .Add(new UIStack().Tag("Toolbar")
                .Add(RunButton("Run all", true, true, true, true))
                .Add(RunButton("Pipeline", true, false))
                .Add(RunButton("Omnibus", false, true))
                .Add(RunButton("Evaluation", false, false, true))
                .Add(RunButton("Structural", false, false, false, true)))

            .Add(new UIProgress()
                .Native(x =>
                {
                    x.Value = _progress.Value;
                    x.IsIndeterminate = _running.Value;
                }))

            .Add(new UIText("")
                .Native(x => x.Text = _summary.Value))

            .Add(new ReportBox("Totals", _totals, 150))
            .Add(new ReportBox("Errors only", _errors, 260))
            .Add(new UIButton("Copy report", CopyReport)
                .Native(x => x.IsEnabled = !_running.Value && _totals.Value != "No tests executed"));
    }

    private UIButton RunButton(
        string text,
        bool pipeline,
        bool omnibus,
        bool evaluation = false,
        bool structural = false)
        => new UIButton(text, async () =>
            await RunAsync(pipeline, omnibus, evaluation, structural))
            .Native(x => x.IsEnabled = !_running.Value);

    private async Task RunAsync(
        bool pipeline,
        bool omnibus,
        bool evaluation,
        bool structural)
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
