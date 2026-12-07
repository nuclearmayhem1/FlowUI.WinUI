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
            .With(new UIText("Reactivity").Tag("Heading"))
            .With(new UIText(
                "Multiple representations can observe the same state without manually synchronizing controls."
            ).Tag("Caption"))
            .With(new UIText("").Native(x =>
                x.Text = $"Count: {count.Value}"))
            .With(new UIText("").Native(x =>
                x.Text = $"Squared: {count.Value * count.Value}"))
            .With(new UIText("").Native(x =>
                x.Text = count.Value % 2 == 0 ? "Even" : "Odd"))
            .With(new UIStack().Tag("Toolbar")
                .With(new UIButton("Decrease", () => count.Value--))
                .With(new UIButton("Increase", () => count.Value++))
                .With(new UIButton("Reset", () => count.Value = 0)))
            .With(new UIText("Logical properties").Tag("Heading"))
            .With(message)
            .With(new UIText("").Native(x =>
                x.Text = $"Length: {message.Text.Value.Length}"))
            .With(new UIStack().Tag("Toolbar")
                .With(new UIButton("Change text", () =>
                    message.Text.Value = "The logical property changed."))
                .With(new UIButton("Restore text", () =>
                    message.Text.Value = "Original logical text")));
    }
}