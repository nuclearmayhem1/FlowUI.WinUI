using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Demo.Components;

namespace FlowUI.WinUI.Demo.Views;

public static class CustomComponentsView
{
    public static UIStack Build()
    {
        var counter = new UICounter();

        return new UIStack().Tag("Section")
            .Add(new UIText("Custom components").Tag("Heading"))
            .Add(new UIText(
                "Custom components participate in the same rendering and lifecycle contracts as built-in components."
            ).Tag("Caption"))
            .Add(counter)
            .Add(new UIText("").Native(x =>
                x.Text = $"Observed count: {counter.Count.Value}"))
            .Add(new UIButton("Reset counter",
                () => counter.Count.Value = 0));
    }
}