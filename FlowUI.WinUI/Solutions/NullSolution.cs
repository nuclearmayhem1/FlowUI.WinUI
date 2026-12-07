using System;
using FlowUI.WinUI.Core.Component;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Core.Component.Solution;

namespace FlowUI.WinUI.Solutions;

public static class NullSolution
{
    public static SolutionDeclaration Declaration { get; } =
        new(
            "Null",
            new SolutionPattern(
                SolutionPatternKind.General,
                structure => structure.Source == null),
            Execute);

    private static UIElement Execute(SolutionContext context)
    {
        var type = context.Structure.DeclaredType;

        if (!typeof(UIElement).IsAssignableFrom(type))
            return new UIElement();

        return ComponentConstruction.Create(type);
    }
}
