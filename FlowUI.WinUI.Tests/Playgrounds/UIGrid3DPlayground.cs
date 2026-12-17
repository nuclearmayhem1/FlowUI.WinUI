using System;
using System.Numerics;
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml;
using Windows.Graphics;
using static FlowUI.WinUI.Core.Component.ExpressionExtensions;
using FlowElement = FlowUI.WinUI.Core.UIElement;

namespace FlowUI.WinUI.Tests;

public static class UIGrid3DPlayground
{
    public static void Open()
    {
        const int size = 5;
        var values = new int[size, size, size];
        var fieldValues = new int[size, size, size];
        var fields = new FlowElement[size, size, size];
        var buttons = new FlowElement[size, size, size];
        var status = new UIText("Click a grid button.");

        for (int z = 0; z < size; z++)
            for (int r = 0; r < size; r++)
                for (int c = 0; c < size; c++)
                {
                    int value = z * 25 + r * 5 + c;
                    string coordinate = $"[{r},{c},{z}]";
                    values[r,c,z] = fieldValues[r,c,z] = value;
                    fields[r,c,z] = new UIField<int>(value);
                    buttons[r,c,z] = new UIButton(value.ToString(),
                        () => status.Text.Value = $"Clicked {coordinate}")
                        .Native(x => x.HorizontalAlignment = HorizontalAlignment.Stretch);
                }

        var buttonGrid = new UIGrid3D(buttons)
        {
            DepthOffset = { Value = new Vector2(10, -8) },
            Shadows = { Value = true }
        };

        var implicitPanel = new UIStack { new UIText("Implicit array") };
        implicitPanel.Add(values);
        var alternatePanel = new UIStack { new UIText("Implicit fields (~L(array))") };
        alternatePanel.Add(~L(fieldValues));
        var explicitPanel = new UIStack
        {
            new UIText("Explicit fields (retained native content)"),
            new UIGrid3D(fields, retainNativeContent: true).Native(x => { x.Width = 440; x.Height = 220; })
        };
        var buttonPanel = new UIStack
        {
            new UIText("Explicit buttons"),
            buttonGrid.Native(x => { x.Width = 440; x.Height = 220; }),
            status
        };

        // Constrain the implicit presentations without bypassing materialization.
        implicitPanel.Native(x => { x.Width = 440; x.Height = 290; x.Spacing = 8; });
        alternatePanel.Native(x => { x.Width = 440; x.Height = 290; x.Spacing = 8; });
        explicitPanel.Native(x => { x.Width = 440; x.Height = 290; x.Spacing = 8; });
        buttonPanel.Native(x => { x.Width = 440; x.Spacing = 8; });

        var controls = new UIStack
        {
            new UIText("Button grid controls").Native(x => x.FontSize = 20),
            new UIText("Depth offset X"),
            new UISlider(10, -25, 25, v => buttonGrid.DepthOffset.Value =
                new Vector2((float)v, buttonGrid.DepthOffset.Value.Y)),
            new UIText("Depth offset Y"),
            new UISlider(-8, -25, 25, v => buttonGrid.DepthOffset.Value =
                new Vector2(buttonGrid.DepthOffset.Value.X, (float)v)),
            new UIButton("Toggle shadows", () => buttonGrid.Shadows.Value = !buttonGrid.Shadows.Value),
            new UIText("Use each grid’s header to navigate depth.")
        }.Native(x => { x.Width = 240; x.Spacing = 8; });

        var root = new UIStack(UIOrientation.Horizontal)
        {
            controls,
            new UIStack { implicitPanel, explicitPanel }.Native(x => x.Spacing = 48),
            new UIStack { alternatePanel, buttonPanel }.Native(x => x.Spacing = 48)
        }.Native(x => { x.Padding = new Thickness(24); x.Spacing = 48; });

        var window = new UIWindow { Root = root };
        window.Open();
        if (window.NativeWindow is { } native)
        {
            native.Title = "UIGrid3D playground";
            native.AppWindow.Resize(new SizeInt32(1400, 900));
        }
    }
}
