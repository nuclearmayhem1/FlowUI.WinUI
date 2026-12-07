using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;

namespace FlowUI.WinUI.Demo.Views;

public static class CompositionView
{
    public static UIStack Build()
    {
        var visible = new UIState<bool>(true);
        var items = new UIStack();
        var namedContent = new UIStack();

        var nextId = 1;
        var alternate = false;

        namedContent.Add(new UIText("Original element", "Content"));

        var conditional = new UIStack()
            .With(new UIText("Conditional content")
                .When(() => visible.Value));

        return new UIStack().Tag("Section")
            .With(new UIText("Dynamic composition").Tag("Heading"))
            .With(new UIText(
                "Logical elements can be added, removed, replaced or conditionally represented."
            ).Tag("Caption"))
            .With(new UIText("Conditional representation"))
            .With(new UIButton("Toggle content", () =>
            {
                visible.Value = !visible.Value;
                conditional.InvalidateConditions();
            }))
            .With(conditional)
            .With(new UIText("Dynamic collections"))
            .With(new UIStack().Tag("Toolbar")
                .With(new UIButton("Add", () =>
                    items.Add(new UIText($"Item {nextId++}"))))
                .With(new UIButton("Remove last", () =>
                {
                    if (items.Children.Count > 0)
                        items.Remove(items.Children[items.Children.Count - 1]);
                }))
                .With(new UIButton("Clear", () => items.Clear())))
            .With(items)
            .With(new UIText("Collection constraints"))
            .With(new UIStack()
                .With(new UIText("This container has eligible children."))
                .RequireAtLeast(1))
            .With(new UIText("Named element replacement"))
            .With(new UIButton("Replace named content", () =>
            {
                alternate = !alternate;

                dynamic composition = namedContent;

                composition.Content = new UIText(
                    alternate ? "Replacement element" : "Original element");
            }))
            .With(namedContent);
    }
}