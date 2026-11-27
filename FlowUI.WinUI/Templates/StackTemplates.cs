using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace FlowUI.WinUI.Templates;

public static class StackTemplates
{
    public static readonly TemplateKey<StackPanel> Compact =
        TemplateRegistry.Register<StackPanel>(nameof(Compact), x =>
        {
            x.Spacing = 4;
        });

    public static readonly TemplateKey<StackPanel> Indented =
        TemplateRegistry.Register<StackPanel>(nameof(Indented), x =>
        {
            x.Padding = new Thickness(12, 0, 0, 0);
        });

    public static readonly TemplateKey<StackPanel> Inline =
        TemplateRegistry.Register<StackPanel>(nameof(Inline), x =>
        {
            x.Orientation = Orientation.Horizontal;
            x.Spacing = 12;
        });
}