using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Demo.Templates;
using FlowUI.WinUI.Templates;
using Microsoft.UI.Xaml.Controls;

namespace FlowUI.WinUI.Demo.Views;

public static class PresentationView
{
    public static UIStack Build()
    {
        var emphasized = new UIState<bool>(false);

        return new UIStack().Tag("Section")
            .Add(new UIText("Presentation").Tag("Heading"))
            .Add(new UIText(
                "Presentation can be declared locally, distributed through scopes or governed by stylesheet conventions."
            ).Tag("Caption"))
            .Add(new UIText("Local templates"))
            .Add(new UIText("Heading template")
                .Template(TextTemplates.Heading))
            .Add(new UIText("Caption template")
                .Template(TextTemplates.Caption))
            .Add(new UIText("Template scopes"))
            .Add(new UIStack()
                .TemplateScope(TextTemplates.Caption)
                .Add(new UIText("First scoped element"))
                .Add(new UIText("Second scoped element"))
                .Add(new UIText("Local override")
                    .Template(DemoTemplates.Emphasis)))
            .Add(new UIText("Reactive presentation"))
            .Add(new UIButton("Toggle emphasis",
                () => emphasized.Value = !emphasized.Value))
            .Add(new UIText("Reactive template selection")
                .ReactiveTemplate(() => emphasized.Value
                    ? DemoTemplates.Emphasis
                    : TextTemplates.Heading))
            .Add(new UIText("Native configuration"))
            .Add(new UIText("Explicit native presentation")
                .Native(x => x.FontSize = 16))
            .Add(new UIText(
                "The layout, headings and spacing of this entire demonstration are governed by DemoStylesheet."
            ).Tag("Caption"));
    }
}