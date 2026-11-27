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
            .Add(new UIText("Conditional content")
                .When(() => visible.Value));

        return new UIStack().Tag("Section")
            .Add(new UIText("Dynamic composition").Tag("Heading"))
            .Add(new UIText(
                "Logical elements can be added, removed, replaced or conditionally represented."
            ).Tag("Caption"))
            .Add(new UIText("Conditional representation"))
            .Add(new UIButton("Toggle content", () =>
            {
                visible.Value = !visible.Value;
                conditional.InvalidateConditions();
            }))
            .Add(conditional)
            .Add(new UIText("Dynamic collections"))
            .Add(new UIStack().Tag("Toolbar")
                .Add(new UIButton("Add", () =>
                    items.Add(new UIText($"Item {nextId++}"))))
                .Add(new UIButton("Remove last", () =>
                {
                    if (items.Children.Count > 0)
                        items.Remove(items.Children[items.Children.Count - 1]);
                }))
                .Add(new UIButton("Clear", () => items.Clear())))
            .Add(items)
            .Add(new UIText("Collection constraints"))
            .Add(new UIStack()
                .Add(new UIText("This container has eligible children."))
                .RequireAtLeast(1))
            .Add(new UIText("Named element replacement"))
            .Add(new UIButton("Replace named content", () =>
            {
                alternate = !alternate;

                dynamic composition = namedContent;

                composition.Content = new UIText(
                    alternate ? "Replacement element" : "Original element");
            }))
            .Add(namedContent);
    }
}