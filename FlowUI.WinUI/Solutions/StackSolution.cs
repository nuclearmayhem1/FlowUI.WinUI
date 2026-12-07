using FlowUI.WinUI.Core;
using FlowUI.WinUI.Core.Component.Solution;
using FlowUI.WinUI.Components;

namespace FlowUI.WinUI.Solutions;

public static class StackSolution
{
    public static SolutionDeclaration<UIStack> Declaration { get; } =
        new(
            "Stack",
            SolutionPattern.Collection(1),
            Execute);

    private static UIStack Execute(SolutionContext context)
    {
        var stack = new UIStack(
            context.Depth % 2 == 0
                ? UIOrientation.Horizontal
                : UIOrientation.Vertical);

        foreach (var member in context.Structure.Members)
        {
            var element = context.ResolveMember(member);

            if (element != null)
                stack.Children.Add(element);
        }

        return stack;
    }
}