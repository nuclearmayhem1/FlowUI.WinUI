using System;
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml;
using FlowElement = FlowUI.WinUI.Core.UIElement;
using static FlowUI.WinUI.Core.Component.ExpressionExtensions;

namespace FlowUI.WinUI.Tests;

public sealed class TestLauncher
{
    public UIStack Root { get; }

    public TestLauncher(Action openDashboard, Action openPlayground, Action openTreeViewPlayground)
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
        };
    }
}