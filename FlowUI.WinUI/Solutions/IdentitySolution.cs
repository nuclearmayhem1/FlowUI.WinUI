using FlowUI.WinUI.Core;
using FlowUI.WinUI.Core.Component.Solution;

namespace FlowUI.WinUI.Solutions;

public static class IdentitySolution
{
    public static SolutionDeclaration Declaration { get; } =
        new(
            "Identity",
            SolutionPattern.Singular<UIElement>(),
            context => (UIElement)context.Source!);
}