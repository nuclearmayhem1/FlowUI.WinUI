using System;

namespace FlowUI.WinUI.Core.Component.Solution;

public sealed class SolutionRegistration
{
    public SolutionPattern Pattern { get; }

    public SolutionDeclaration Solution { get; }

    internal SolutionRegistration(
        SolutionPattern pattern,
        SolutionDeclaration solution)
    {
        ArgumentNullException.ThrowIfNull(pattern);
        ArgumentNullException.ThrowIfNull(solution);

        Pattern = pattern;
        Solution = solution;
    }
}