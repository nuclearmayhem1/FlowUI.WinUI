using FlowUI.WinUI.Core;
using FlowUI.WinUI.Core.Component.Solution;
using FlowUI.WinUI.Components;

namespace FlowUI.WinUI.Solutions;

public static class Grid3DSolution
{
    public static SolutionDeclaration<UIGrid3D> Declaration { get; } =
        new(
            "Grid3D",
            SolutionPattern.Array(3),
            Execute);

    private static UIGrid3D Execute(SolutionContext context)
    {
        var structure = context.Structure;

        var elements = new UIElement[
            structure.Dimensions[0],
            structure.Dimensions[1],
            structure.Dimensions[2]];

        foreach (var member in structure.Members)
        {
            elements[
                member.Coordinates[0],
                member.Coordinates[1],
                member.Coordinates[2]] =
                    context.ResolveMember(member)
                    ?? new UIElement();
        }

        return new UIGrid3D(elements);
    }
}