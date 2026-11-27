using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;

namespace FlowUI.WinUI.Demo.Views;

public static class ReactivityView
{
    public static UIStack Build()
    {
        var count = new UIState<int>(0);
        var message = new UIText("Original logical text");

        return new UIStack().Tag("Section")
            .Add(new UIText("Reactivity").Tag("Heading"))
            .Add(new UIText(
                "Multiple representations can observe the same state without manually synchronizing controls."
            ).Tag("Caption"))
            .Add(new UIText("").Native(x =>
                x.Text = $"Count: {count.Value}"))
            .Add(new UIText("").Native(x =>
                x.Text = $"Squared: {count.Value * count.Value}"))
            .Add(new UIText("").Native(x =>
                x.Text = count.Value % 2 == 0 ? "Even" : "Odd"))
            .Add(new UIStack().Tag("Toolbar")
                .Add(new UIButton("Decrease", () => count.Value--))
                .Add(new UIButton("Increase", () => count.Value++))
                .Add(new UIButton("Reset", () => count.Value = 0)))
            .Add(new UIText("Logical properties").Tag("Heading"))
            .Add(message)
            .Add(new UIText("").Native(x =>
                x.Text = $"Length: {message.Text.Value.Length}"))
            .Add(new UIStack().Tag("Toolbar")
                .Add(new UIButton("Change text", () =>
                    message.Text.Value = "The logical property changed."))
                .Add(new UIButton("Restore text", () =>
                    message.Text.Value = "Original logical text")));
    }
}