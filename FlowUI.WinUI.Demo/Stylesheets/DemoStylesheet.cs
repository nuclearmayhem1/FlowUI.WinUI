using FlowUI.WinUI.Core;
using FlowUI.WinUI.Demo.Templates;
using FlowUI.WinUI.Templates;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Linq;

namespace FlowUI.WinUI.Demo.Stylesheets;

public sealed class DemoStylesheet : Stylesheet
{
    public DemoStylesheet()
    {
        Rule<StackPanel>(
            x => x.Spacing = 8,
            "Provide consistent spacing between interface elements.");

        Rule<StackPanel>(
            x =>
            {
                x.Padding = new Thickness(24);
                x.Spacing = 20;
            },
            static x => x.Tags.Contains("DemoContent"),
                "Provide spacing and padding for the demonstration content.");

        Rule(DemoTemplates.Section,
            static x => x.Tags.Contains("Section"),
            "Separate demonstration sections visually.");

        Rule(StackTemplates.Inline,
            static x => x.Tags.Contains("Toolbar"),
            "Arrange related controls horizontally.");

        Rule(DemoTemplates.Title,
            static x => x.Tags.Contains("Title"),
            "Identify the primary application heading.");

        Rule(DemoTemplates.SectionHeading,
            static x => x.Tags.Contains("Heading"),
            "Identify demonstration section headings.");

        Rule(TextTemplates.Caption,
            static x => x.Tags.Contains("Caption"),
            "Distinguish explanatory and supplementary text.");

        Rule<Expander>(
            x =>
            {
                x.HorizontalAlignment = HorizontalAlignment.Stretch;
                x.HorizontalContentAlignment = HorizontalAlignment.Stretch;
            },
            "Allow demonstration sections to occupy available width.");

        Rule<TextBlock>(
            x => x.TextWrapping = TextWrapping.Wrap,
            "Keep explanatory text readable at different window widths.");
    }
}