using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.Graphics;
using Color = Windows.UI.Color;
using Colors = Microsoft.UI.Colors;

namespace FlowUI.WinUI.Tests;

public static class UIStackPlayground
{
    public static void Open()
    {
        const double initialExpansion = .3;

        var expansion = new UIText($"Expansion: {initialExpansion:F2}");
        var status = new UIText("Click a visible card.");

        UIButton Card(int index, Color color, string orientation)
            => new UIButton(index == 4 ? "4 • Top" : index.ToString(),
                () => status.Text.Value = $"Clicked {orientation} card {index}")
                .Native(n =>
                {
                    n.Width = 110;
                    n.Height = 72;
                    n.Background = new SolidColorBrush(color);
                    n.Foreground = new SolidColorBrush(Colors.White);
                    n.BorderBrush = new SolidColorBrush(Colors.White);
                    n.BorderThickness = new Thickness(1);
                    n.CornerRadius = new CornerRadius(6);
                    n.FontSize = 16;
                    n.HorizontalContentAlignment = HorizontalAlignment.Left;
                    n.VerticalContentAlignment = VerticalAlignment.Top;
                    n.Padding = new Thickness(8);
                });

        UIStack Cards(UIOrientation orientation)
            => new UIStack(initialExpansion, orientation)
            {
                Card(1, Colors.SteelBlue, orientation.ToString()),
                Card(2, Colors.DarkCyan, orientation.ToString()),
                Card(3, Colors.IndianRed, orientation.ToString()),
                Card(4, Colors.DarkSlateBlue, orientation.ToString())
            }.Native(n =>
            {
                n.Spacing = 8;
                n.HorizontalAlignment = HorizontalAlignment.Left;
                n.VerticalAlignment = VerticalAlignment.Top;
            });

        var vertical = Cards(UIOrientation.Vertical);
        var horizontal = Cards(UIOrientation.Horizontal);

        var root = new UIStack
        {
            expansion.Native(n => n.FontSize = 20),

            new UISlider(initialExpansion, 0, 1, value =>
            {
                vertical.Expansion.Value = value;
                horizontal.Expansion.Value = value;
                expansion.Text.Value = $"Expansion: {value:F2}";
            }).Native(n => n.StepFrequency = .01),

            new UIStack(UIOrientation.Horizontal)
            {
                new UIStack
                {
                    new UIText("Vertical"),
                    vertical,
                    new UIText("End of stack")
                }.Native(n => { n.Width = 140; n.Spacing = 8; }),

                new UIStack
                {
                    new UIText("Horizontal"),

                    new UIStack(UIOrientation.Horizontal)
                    {
                        horizontal,
                        new UIText("End of stack")
                            .Native(n => n.VerticalAlignment = VerticalAlignment.Center)
                    }.Native(n => n.Spacing = 8)
                }.Native(n => n.Spacing = 8)
            }.Native(n => n.Spacing = 24),

            status
        }.Native(n =>
        {
            n.Padding = new Thickness(24);
            n.Spacing = 16;
        });

        var window = new UIWindow { Root = root };
        window.Open();
        if (window.NativeWindow is { } native)
        {
            native.Title = "UIStack stacking playground";
            native.AppWindow.Resize(new SizeInt32(1100, 680));
        }
    }
}
