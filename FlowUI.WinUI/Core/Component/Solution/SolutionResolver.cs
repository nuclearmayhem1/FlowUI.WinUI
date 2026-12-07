using System;
using FlowUI.WinUI.Solutions;

namespace FlowUI.WinUI.Core.Component.Solution;

internal static class SolutionResolver
{
    internal static SolutionDeclaration Resolve(
        SolutionStructure structure,
        SolutionDeclaration? explicitSolution)
    {
        var solution =
            explicitSolution
            ?? SolutionRegistry.FindDefault(structure)
            ?? SolutionRegistry.FindGeneral(structure)
            ?? (structure.Source == null
                ? NullSolution.Declaration
                : null)
            ?? throw new InvalidOperationException(
                $"No solution is configured for " +
                $"'{structure.RuntimeType ?? structure.DeclaredType}'.");

        if (!solution.Matches(structure))
            throw new InvalidOperationException(
                $"Solution '{solution.Name}' is incompatible " +
                "with the expression.");

        return solution;
    }
}