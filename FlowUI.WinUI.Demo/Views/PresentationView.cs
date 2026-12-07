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
            .With(new UIText("Presentation").Tag("Heading"))
            .With(new UIText(
                "Presentation can be declared locally, distributed through scopes or governed by stylesheet conventions."
            ).Tag("Caption"))
            .With(new UIText("Local templates"))
            .With(new UIText("Heading template")
                .Template(TextTemplates.Heading))
            .With(new UIText("Caption template")
                .Template(TextTemplates.Caption))
            .With(new UIText("Template scopes"))
            .With(new UIStack()
                .TemplateScope(TextTemplates.Caption)
                .With(new UIText("First scoped element"))
                .With(new UIText("Second scoped element"))
                .With(new UIText("Local override")
                    .Template(DemoTemplates.Emphasis)))
            .With(new UIText("Reactive presentation"))
            .With(new UIButton("Toggle emphasis",
                () => emphasized.Value = !emphasized.Value))
            .With(new UIText("Reactive template selection")
                .ReactiveTemplate(() => emphasized.Value
                    ? DemoTemplates.Emphasis
                    : TextTemplates.Heading))
            .With(new UIText("Native configuration"))
            .With(new UIText("Explicit native presentation")
                .Native(x => x.FontSize = 16))
            .With(new UIText(
                "The layout, headings and spacing of this entire demonstration are governed by DemoStylesheet."
            ).Tag("Caption"));
    }
}