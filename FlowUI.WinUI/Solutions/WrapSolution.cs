using FlowUI.WinUI.Core;
using FlowUI.WinUI.Core.Component.Solution;
using FlowUI.WinUI.Components;

namespace FlowUI.WinUI.Solutions;

public static class WrapSolution
{
    public static SolutionDeclaration<UIWrap> Declaration { get; } =
        new(
            "Wrap",
            SolutionPattern.Collection(1),
            Execute);

    private static UIWrap Execute(SolutionContext context)
    {
        var wrap = new UIWrap(
            context.Depth % 2 == 0
                ? UIOrientation.Horizontal
                : UIOrientation.Vertical);

        foreach (var member in context.Structure.Members)
        {
            var element = context.ResolveMember(member);

            if (element != null)
                wrap.Children.Add(element);
        }

        return wrap;
    }
}