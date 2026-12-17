using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using System;
using Windows.Graphics;

namespace FlowUI.WinUI.Tests;

public static class FoldoutPlayground
{
    public static void Open()
    {
        // Automatic foldout

        var foldout = new UIFoldout("Automatic foldout", new UIStack
        {
            new UIText("Interactive foldout")
                .Native(x => x.FontSize = 24),

            new UIText("This panel uses automatic height."),

            new UIText("Volume"),
            new UISlider(50, 0, 100),

            new UIText("Intensity"),
            new UISlider(75, 0, 100),

            new UIButton("Inside panel"),
            new UIButton("Another focus target")
        }
        .Native(x =>
        {
            x.Padding = new Thickness(20);
            x.Spacing = 12;
            x.Background = (Brush)Application.Current.Resources[
                "SolidBackgroundFillColorSecondaryBrush"];
        }))
        {
            FoldoutBounds = BoundsConfiguration.BottomEdge
                .Extend(BoundsDirection.Bottom, BoundsExtent.Auto),

            AnimationDuration = { Value = TimeSpan.FromMilliseconds(700) }
        };

        foldout.Native(x => x.Width = 420);


        // Fixed foldout

        var fixedFoldout = new UIFoldout("Fixed foldout", new UIStack
        {
            new UIText("Fixed-size foldout")
                .Native(x => x.FontSize = 24),

            new UIText("This panel has an explicit height of 300."),

            new UIText("No interactive content."),

            new UIText("Its size is independent of its content.")
        }
        .Native(x =>
        {
            x.Padding = new Thickness(20);
            x.Spacing = 12;
            x.Background = (Brush)Application.Current.Resources[
                "SolidBackgroundFillColorSecondaryBrush"];
        }))
        {
            FoldoutBounds = BoundsConfiguration.BottomEdge
                .Extend(BoundsDirection.Bottom, BoundsExtent.Pixels(300)),

            AnimationDuration = { Value = TimeSpan.FromMilliseconds(700) }
        };

        fixedFoldout.Native(x => x.Width = 420);


        // Controls

        var controls = new UIStack
        {
            new UIText("Controls")
                .Native(x => x.FontSize = 24),

            new UIButton("Outside / focus target"),

            new UIButton("Manual half progress",
                () => foldout.AnimationProgress.Value = 0.5),

            new UIButton("Open", foldout.Open),

            new UIButton("Close", foldout.Close),

            new UIText("Animation")
                .Native(x => x.FontSize = 20)
        };

        foreach (var mode in Enum.GetValues<FoldoutAnimation>())
            controls.Children.Add(
                new UIButton(mode.ToString(),
                    () => foldout.Animation.Value = mode));

        controls.Children.Add(new UIText("Easing functions"));

        controls.Children.Add(new UIButton("Linear", () =>
            foldout.AnimationEasing.Value = Easing.Linear));

        controls.Children.Add(new UIButton("Ease In", () =>
            foldout.AnimationEasing.Value = Easing.EaseIn));

        controls.Children.Add(new UIButton("Ease Out", () =>
            foldout.AnimationEasing.Value = Easing.EaseOut));

        controls.Children.Add(new UIButton("Ease In Out", () =>
            foldout.AnimationEasing.Value = Easing.EaseInOut));

        controls.Children.Add(new UIButton("Smooth Step", () =>
            foldout.AnimationEasing.Value = Easing.SmoothStep));

        controls.Children.Add(new UIButton("Smoother Step", () =>
            foldout.AnimationEasing.Value = Easing.SmootherStep));

        controls.Children.Add(new UIButton("Ease In Cubic", () =>
            foldout.AnimationEasing.Value = Easing.EaseInCubic));

        controls.Children.Add(new UIButton("Ease Out Cubic", () =>
            foldout.AnimationEasing.Value = Easing.EaseOutCubic));

        controls.Children.Add(new UIButton("Ease In Out Cubic", () =>
            foldout.AnimationEasing.Value = Easing.EaseInOutCubic));

        controls.Children.Add(new UIButton("Ease Out Back", () =>
            foldout.AnimationEasing.Value = Easing.EaseOutBack));

        controls.Native(x =>
        {
            x.Width = 260;
            x.Spacing = 8;
        });


        // Demonstrations

        var demonstration = new UIStack
        {
            new UIText("Foldout demonstration")
                .Native(x => x.FontSize = 28),

            new UIText("Compare automatic and explicit panel bounds."),

            new UIStack(UIOrientation.Horizontal)
            {
                new UIStack
                {
                    new UIText("Automatic bounds")
                        .Native(x => x.FontSize = 20),

                    foldout
                }
                .Native(x => x.Spacing = 12),

                new UIStack
                {
                    new UIText("Fixed bounds")
                        .Native(x => x.FontSize = 20),

                    fixedFoldout
                }
                .Native(x => x.Spacing = 12)
            }
            .Native(x => x.Spacing = 32)
        }
        .Native(x => x.Spacing = 16);


        // Window

        var root = new UIStack(UIOrientation.Horizontal)
        {
            controls,
            demonstration
        }
        .Native(x =>
        {
            x.Padding = new Thickness(24);
            x.Spacing = 32;
        });

        var window = new UIWindow { Root = root };

        window.Open();

        if (window.NativeWindow is { } native)
        {
            native.Title = "FlowUI — Foldout playground";
            native.AppWindow.Resize(new SizeInt32(1400, 900));
        }
    }
}