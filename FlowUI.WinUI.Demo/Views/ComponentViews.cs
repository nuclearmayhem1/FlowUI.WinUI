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
            .Add(new UIText("Built-in components").Tag("Heading"))
            .Add(new UIText(
                "Components expose logical properties and behavior independently of their native representations."
            ).Tag("Caption"))
            .Add(new UIText("Buttons"))
            .Add(new UIStack().Tag("Toolbar")
                .Add(new UIButton("First action",
                    () => status.Text.Value = "First action invoked."))
                .Add(new UIButton("Second action",
                    () => status.Text.Value = "Second action invoked.")))
            .Add(new UIText("Toggle"))
            .Add(new UIToggle().Native(x =>
                x.Header = "Enable feature"))
            .Add(new UIText("Slider and progress"))
            .Add(new UISlider
            {
                OnEdited = value =>
                {
                    progress.Value.Value = value;
                    status.Text.Value = $"Slider value: {value:F0}";
                }
            })
            .Add(progress)
            .Add(new UIExpander("Nested content")
                .Add(new UIText("Expanders are logical containers."))
                .Add(new UIButton("Nested action",
                    () => status.Text.Value = "Nested action invoked.")))
            .Add(status);
    }
}