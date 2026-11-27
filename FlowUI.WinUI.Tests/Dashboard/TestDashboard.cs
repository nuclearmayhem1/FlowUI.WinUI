using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FlowUI.WinUI.Tests;

public sealed class TestDashboard
{
    private enum AssertionFilter
    {
        All,
        Passed,
        Failed
    }

    private readonly ContentControl _testHost;

    private readonly UIState<bool> _running = new(false);
    private readonly UIState<string> _status = new("Ready");
    private readonly UIState<string> _summary = new("No tests executed");
    private readonly UIState<double> _progress = new(0);

    private readonly List<TestResult> _results = new();
    private readonly UIStack _resultPanel = new();

    private AssertionFilter _filter = AssertionFilter.All;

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
                .Add(RunButton("Run all", true, true))
                .Add(RunButton("Pipeline", true, false))
                .Add(RunButton("Omnibus", false, true)))

            .Add(new UIProgress()
                .Native(x =>
                {
                    x.Value = _progress.Value;
                    x.IsIndeterminate = _running.Value;
                }))

            .Add(new UIText("")
                .Native(x => x.Text = _summary.Value))

            .Add(new UIText("Assertion filter").Tag("Caption"))

            .Add(new UIStack().Tag("Toolbar")
                .Add(FilterButton("All", AssertionFilter.All))
                .Add(FilterButton("Passed", AssertionFilter.Passed))
                .Add(FilterButton("Failed", AssertionFilter.Failed)))

            .Add(_resultPanel);
    }

    private UIButton RunButton(string text, bool pipeline, bool omnibus)
        => new UIButton(text, async () => await RunAsync(pipeline, omnibus))
            .Native(x => x.IsEnabled = !_running.Value);

    private UIButton FilterButton(string text, AssertionFilter filter)
        => new UIButton(text, () =>
        {
            _filter = filter;
            RefreshResults();
        }).Native(x => x.IsEnabled = !_running.Value);

    private async Task RunAsync(bool pipeline, bool omnibus)
    {
        if (_running.Value)
            return;

        _running.Value = true;
        _progress.Value = 0;

        _results.Clear();
        _resultPanel.Clear();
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
        _resultPanel.Clear();

        foreach (var result in _results)
        {
            var suite = new UIExpander(
                $"{result.Name} — {result.Passed}/{result.Total}");

            suite.Add(new UIText(
                $"{result.Failed} failed | " +
                $"{result.Duration.TotalSeconds:F2}s")
                .Tag("Caption"));

            foreach (var section in result.Sections)
            {
                var assertions = section.Assertions
                    .Where(MatchesFilter)
                    .ToList();

                if (assertions.Count == 0)
                    continue;

                var group = new UIExpander(
                    $"{section.Name} — {section.Passed}/{section.Total}");

                group.IsExpanded.Value = false;

                foreach (var assertion in assertions)
                {
                    group.Add(new UIText(
                        $"{(assertion.Passed ? "✓" : "✗")} {assertion.Name}")
                        .Tag(assertion.Passed ? "Passed" : "Failed"));
                }

                suite.Add(group);
            }

            _resultPanel.Add(suite);
        }
    }

    private bool MatchesFilter(TestAssertion assertion)
        => _filter switch
        {
            AssertionFilter.Passed => assertion.Passed,
            AssertionFilter.Failed => !assertion.Passed,
            _ => true
        };
}