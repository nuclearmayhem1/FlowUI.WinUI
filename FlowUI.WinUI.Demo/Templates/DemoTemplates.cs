using FlowUI.WinUI.Core;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace FlowUI.WinUI.Demo.Templates;

public static class DemoTemplates
{
    public static readonly TemplateKey<TextBlock> Title =
        TemplateRegistry.Register<TextBlock>("Demo.Title", x =>
        {
            x.FontSize = 32;
            x.FontWeight = FontWeights.SemiBold;
        });

    public static readonly TemplateKey<TextBlock> SectionHeading =
        TemplateRegistry.Register<TextBlock>("Demo.SectionHeading", x =>
        {
            x.FontSize = 22;
            x.FontWeight = FontWeights.SemiBold;
        });

    public static readonly TemplateKey<StackPanel> Section =
        TemplateRegistry.Register<StackPanel>("Demo.Section", x =>
        {
            x.Spacing = 12;
            x.Padding = new Thickness(16);
        });

    public static readonly TemplateKey<TextBlock> Emphasis =
        TemplateRegistry.Register<TextBlock>("Demo.Emphasis", x =>
        {
            x.FontSize = 20;
            x.FontWeight = FontWeights.Bold;
        });
}