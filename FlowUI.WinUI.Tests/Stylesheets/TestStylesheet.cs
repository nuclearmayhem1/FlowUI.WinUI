using System.Linq;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Templates;
using Microsoft.UI.Xaml.Controls;

namespace FlowUI.WinUI.Tests.Stylesheets;

public sealed class TestStylesheet : Stylesheet
{
    public TestStylesheet()
    {
        Rule((TextBlock x) => x.FontSize = 12,
            "Establishes the default text size.");

        Rule(TextTemplates.Heading,
            static x => x.Tags.Contains("Heading"),
            "Identifies section headings.")
            .AddData("Example supplementary data");

        Rule((TextBlock x) => x.FontSize = 32,
            static x => x.Tags.Contains("Important"),
            "Emphasizes important information.");

        Rule((StackPanel x) => x.Spacing = 8,
            "Establishes consistent stack spacing.");
    }
}

public sealed class InvalidStylesheet : Stylesheet
{
    public InvalidStylesheet()
    {
        Rule(TextTemplates.Heading);
    }
}

public sealed class UndocumentedStylesheet : Stylesheet
{
    public UndocumentedStylesheet() : base(false)
    {
        Rule(TextTemplates.Heading);
    }
}