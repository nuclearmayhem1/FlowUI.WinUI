using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace FlowUI.WinUI.Tests;

// Interactive example: ordinary layout underneath an independent anchored panel.
public static class LayerShowcase
{
    private static BoundsExtent Px(double n) => BoundsExtent.Pixels(n);
    private static SolidColorBrush Brush(byte r, byte g, byte b)
        => new(Color.FromArgb(255, r, g, b));

    private static UIStack Card(params FlowUI.WinUI.Core.UIElement[] elements)
    {
        var stack = new UIStack().Native(n =>
        {
            n.RequestedTheme = ElementTheme.Dark;
            n.Spacing = 10;
            n.Padding = new Thickness(16);
            n.Background = Brush(36, 43, 54);
            n.BorderBrush = Brush(67, 81, 100);
            n.BorderThickness = new Thickness(1);
            n.CornerRadius = new CornerRadius(10);
            n.HorizontalAlignment = HorizontalAlignment.Stretch;
        });
        foreach (var element in elements) stack.Add(element);
        return stack;
    }

    public static void Open()
    {
        var status = new UIText("Ready");
        var target = Card(new UIText("Project overview").Native(n => n.FontSize = 20),
            new UIText("Recent activity"), new UIText("3 items need review"))
            .WithBounds(BoundsConfiguration.Fill.WithSize(Px(320), Px(180)));
        var layerStatus = new UIText("Independent content");
        var panel = Card(new UIText("Quick actions").Native(n => n.FontSize = 18),
            layerStatus,
            new UIButton("Mark reviewed", () =>
            {
                status.Text.Value = "All items reviewed";
                layerStatus.Text.Value = "Review completed";
            }));
        var layer = new UILayer(panel)
        {
            Anchor = target,
            ZIndex = 10
        };

        double offset = 24;
        double width = 220;
        bool clip = false;
        void Update()
        {
            layer.LayoutBounds = BoundsConfiguration.TopRight
                .WithSize(Px(width), Px(140))
                .Move(new Anchor(-offset, 22), Px(1))
                .WithOverflow(clip ? BoundsOverflow.Hide : BoundsOverflow.Show);
        }
        Update();

        var body = new UIStack
        {
            target,
            new UIText("The layer does not move this sibling."),
            status
        }.Native(n => n.Spacing = 16);

        body.Layers.Add(layer);
        var root = new UIStack
        {
            new UIText("Window layers").Native(n => n.FontSize = 28),
            new UIText("A separate, interactive panel anchored to the project card."),
            new UIStack(UIOrientation.Horizontal)
            {
                new UIButton("Show / hide", () => layer.IsVisible = !layer.IsVisible),
                new UIButton("Toggle clipping", () => { clip = !clip; Update(); }),
                new UIButton("Move anchor", () =>
                {
                    target.LayoutBounds = BoundsConfiguration.Fill.WithSize(Px(320), Px(180))
                        .Move(new Anchor(28, 6), Px(1));
                })
            }.Native(n => n.Spacing = 8),
            new UIText("Horizontal offset from the card's right edge"),
            new UISlider(offset, -80, 260, n => { offset = n; Update(); }),
            new UIText("Panel width"),
            new UISlider(width, 120, 340, n => { width = n; Update(); }),
            body
        }.Native(n =>
        {
            n.RequestedTheme = ElementTheme.Dark;
            n.Padding = new Thickness(24);
            n.Spacing = 14;
            n.Background = Brush(23, 29, 39);
        });

        var window = new UIWindow { Root = root };
        window.Native(n => n.Title = "FlowUI — Layer showcase");
        window.Open();
    }
}
