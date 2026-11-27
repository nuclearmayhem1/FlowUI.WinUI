using FlowUI.WinUI.Core;
using FlowUI.WinUI.Templates;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System.Linq;

namespace FlowUI.WinUI.Tests;

public sealed class DashboardStylesheet : Stylesheet
{
    public DashboardStylesheet()
    {
        Rule(StackTemplates.Compact,
            "Compact vertical spacing throughout the dashboard.");

        Rule<StackPanel>(x =>
        {
            x.Padding = new Thickness(16);
            x.Spacing = 12;
        }, static x => x.Parent == null,
            "Provide breathing room around the dashboard.");

        Rule(StackTemplates.Inline,
            static x => x.Tags.Contains("Toolbar"),
            "Arrange related controls horizontally.");

        Rule(TextTemplates.Heading,
            static x => x.Tags.Contains("Heading"),
            "Identify major dashboard sections.");

        Rule(TextTemplates.Caption,
            static x => x.Tags.Contains("Caption"),
            "Secondary information uses smaller typography.");

        Rule<TextBlock>(x => x.TextWrapping = TextWrapping.Wrap,
            "Allow long assertion descriptions to wrap.");

        Rule<TextBlock>(x =>
            x.Foreground = new SolidColorBrush(Colors.MediumSeaGreen),
            static x => x.Tags.Contains("Passed"),
            "Identify successful assertions.");

        Rule<TextBlock>(x =>
            x.Foreground = new SolidColorBrush(Colors.IndianRed),
            static x => x.Tags.Contains("Failed"),
            "Identify failed assertions.");

        Rule<Expander>(x =>
        {
            x.HorizontalAlignment = HorizontalAlignment.Stretch;
            x.HorizontalContentAlignment = HorizontalAlignment.Stretch;
        }, "Expanders occupy the available dashboard width.");
    }
}