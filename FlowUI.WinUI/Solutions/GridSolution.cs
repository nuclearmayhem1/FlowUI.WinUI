using FlowUI.WinUI.Core;
using FlowUI.WinUI.Core.Component.Solution;
using FlowUI.WinUI.Components;

namespace FlowUI.WinUI.Solutions;

public static class GridSolution
{
    public static SolutionDeclaration<UIGrid> Declaration { get; } =
        new(
            "Grid",
            SolutionPattern.Array(2),
            Execute);

    private static UIGrid Execute(SolutionContext context)
    {
        var structure = context.Structure;

        var elements = new UIElement[
            structure.Dimensions[0],
            structure.Dimensions[1]];

        foreach (var member in structure.Members)
        {
            elements[
                member.Coordinates[0],
                member.Coordinates[1]] =
                    context.ResolveMember(member)
                    ?? new UIElement();
        }

        return new UIGrid(elements);
    }
}