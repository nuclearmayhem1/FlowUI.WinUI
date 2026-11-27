using System;
using System.Collections.Generic;
using System.Linq;

namespace FlowUI.WinUI.Tests;

public sealed record TestAssertion(string Name, bool Passed);

public sealed class TestSection(string name)
{
    public string Name { get; } = name;

    public List<TestAssertion> Assertions { get; } = new();

    public int Passed => Assertions.Count(x => x.Passed);
    public int Failed => Assertions.Count(x => !x.Passed);
    public int Total => Assertions.Count;
}

public sealed class TestResult(string name)
{
    public string Name { get; } = name;

    public List<TestSection> Sections { get; } = new();

    public TimeSpan Duration { get; set; }

    public int Passed => Sections.Sum(x => x.Passed);
    public int Failed => Sections.Sum(x => x.Failed);
    public int Total => Sections.Sum(x => x.Total);

    public double SuccessRate =>
        Total == 0 ? 0 : 100.0 * Passed / Total;
}