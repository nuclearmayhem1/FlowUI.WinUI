using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core.Component.Solution;
using Microsoft.UI.Xaml.Media;

namespace FlowUI.WinUI.Solutions;

/// <summary>Standard presentation of an existing native image source.</summary>
public static class ImageSolution
{
    public static SolutionDeclaration<UIImage> Declaration { get; } =
        new(
            "Image",
            SolutionPattern.Singular<ImageSource>(),
            context => new UIImage((ImageSource?)context.Source));
}
