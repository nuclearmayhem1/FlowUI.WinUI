using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using static FlowUI.WinUI.Core.Component.ExpressionExtensions;
using FlowElement = FlowUI.WinUI.Core.UIElement;

namespace FlowUI.WinUI.Tests;

public sealed class TestLauncher
{
    public UIStack Root { get; }

    public TestLauncher(
        Action openDashboard,
        Action openPlayground,
        Action openTreeViewPlayground,
        Action openSpatialShowcase)
    {
        Root = new UIStack
        {
            new UIText("FlowUI Verification")
                .Native(x => x.FontSize = 28),

            new UIText("Select a verification environment."),

            new UIButton("Regression dashboard", openDashboard)
                .Native(x => x.HorizontalAlignment =
                    HorizontalAlignment.Stretch),

            new UIText("Execute automated regression test suites."),

            new UIButton("Field commitment playground", openPlayground)
                .Native(x => x.HorizontalAlignment =
                    HorizontalAlignment.Stretch),

            new UIText("Interactively verify field implementations."),

            new UIButton("TreeView playground", openTreeViewPlayground)
                .Native(x => x.HorizontalAlignment =
                    HorizontalAlignment.Stretch),

            new UIText("Interactively verify native TreeView behavior."),

            new UIButton("Spatial showcase",openSpatialShowcase)
                .Native(x => x.HorizontalAlignment =
                    HorizontalAlignment.Stretch),

            new UIText("Explore FlowUI geometry, layout contribution and presentation."),

            new UIButton("Layer showcase", LayerShowcase.Open)
                .Native(x => x.HorizontalAlignment = HorizontalAlignment.Stretch),

            new UIText("Explore window-wide layers using ordinary FlowUI components."),

            new UIButton("Foldout playground", FoldoutPlayground.Open)
                .Native(x => x.HorizontalAlignment = HorizontalAlignment.Stretch),

            new UIText("Interactively verify foldout animations, dismissal and content composition."),

            new UIButton("UIGrid3D playground", UIGrid3DPlayground.Open)
                .Native(x => x.HorizontalAlignment = HorizontalAlignment.Stretch),

            new UIText("Explore three-dimensional grid composition, fields and depth navigation."),

            new UIButton("UIStack playground", UIStackPlayground.Open),

            new UIButton("UIImage playground", UIImagePlayground.Open)

        };
    }
}