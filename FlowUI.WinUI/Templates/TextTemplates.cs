using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Text;

namespace FlowUI.WinUI.Templates;

public static class TextTemplates
{
    public static readonly TemplateKey<TextBlock> Heading =
        TemplateRegistry.Register<TextBlock>(nameof(Heading), x =>
        {
            x.FontSize = 18;
            x.FontWeight = FontWeights.SemiBold;
        });

    public static readonly TemplateKey<TextBlock> Subheading =
        TemplateRegistry.Register<TextBlock>(nameof(Subheading), x =>
        {
            x.FontWeight = FontWeights.SemiBold;
        });

    public static readonly TemplateKey<TextBlock> Caption =
        TemplateRegistry.Register<TextBlock>(nameof(Caption), x =>
        {
            x.FontSize = 12;
        });
}