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

        Rule<StackPanel>(x =>
        {
            x.Spacing = 8;
            x.Padding = new Thickness(12);
            x.CornerRadius = new CornerRadius(8);
            x.BorderThickness = new Thickness(1);
            x.BorderBrush = new SolidColorBrush(
                ColorHelper.FromArgb(64, 128, 128, 128));
            x.Background = new SolidColorBrush(
                ColorHelper.FromArgb(16, 128, 128, 128));
        }, static x => x.Tags.Contains("TestControls"),
            "Group test execution controls.");

        Rule<Grid>(x =>
        {
            x.RowSpacing = 8;
            x.ColumnSpacing = 8;
            x.HorizontalAlignment = HorizontalAlignment.Stretch;
        }, "Space test suite buttons evenly.");

        Rule<Button>(x =>
        {
            x.HorizontalAlignment = HorizontalAlignment.Stretch;
            x.HorizontalContentAlignment = HorizontalAlignment.Center;
            x.MinHeight = 36;
            x.CornerRadius = new CornerRadius(6);
        }, "Provide consistent button dimensions.");

        Rule<Button>(x =>
        {
            x.Style = (Style)Application.Current.Resources["AccentButtonStyle"];
            x.MinHeight = 40;
        }, static x => x.Tags.Contains("RunAll"),
            "Emphasize complete verification.");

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