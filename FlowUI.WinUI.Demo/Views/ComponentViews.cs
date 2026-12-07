using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;

namespace FlowUI.WinUI.Demo.Views;

public static class ComponentsView
{
    public static UIStack Build()
    {
        var status = new UIText("Interact with a component.");
        var progress = new UIProgress();

        return new UIStack().Tag("Section")
            .With(new UIText("Built-in components").Tag("Heading"))
            .With(new UIText(
                "Components expose logical properties and behavior independently of their native representations."
            ).Tag("Caption"))
            .With(new UIText("Buttons"))
            .With(new UIStack().Tag("Toolbar")
                .With(new UIButton("First action",
                    () => status.Text.Value = "First action invoked."))
                .With(new UIButton("Second action",
                    () => status.Text.Value = "Second action invoked.")))
            .With(new UIText("Toggle"))
            .With(new UIToggle().Native(x =>
                x.Header = "Enable feature"))
            .With(new UIText("Slider and progress"))
            .With(new UISlider
            {
                OnEdited = value =>
                {
                    progress.Value.Value = value;
                    status.Text.Value = $"Slider value: {value:F0}";
                }
            })
            .With(progress)
            .With(new UIExpander("Nested content")
                .With(new UIText("Expanders are logical containers."))
                .With(new UIButton("Nested action",
                    () => status.Text.Value = "Nested action invoked.")))
            .With(status);
    }
}