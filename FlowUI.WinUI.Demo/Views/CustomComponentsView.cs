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
            .With(new UIText("Custom components").Tag("Heading"))
            .With(new UIText(
                "Custom components participate in the same rendering and lifecycle contracts as built-in components."
            ).Tag("Caption"))
            .With(counter)
            .With(new UIText("").Native(x =>
                x.Text = $"Observed count: {counter.Count.Value}"))
            .With(new UIButton("Reset counter",
                () => counter.Count.Value = 0));
    }
}