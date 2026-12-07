using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Demo.Stylesheets;

namespace FlowUI.WinUI.Demo.Views;

public static class DemoView
{
    public static UIScrollViewer Build()
    {
        return new UIScrollViewer()
            .Stylesheet(new DemoStylesheet())
            .With(new UIStack().Tag("DemoContent")
                .With(new UIText("FlowUI").Tag("Title"))
                .With(new UIText(
                    "Declarative interface composition for WinUI."
                ).Tag("Caption"))
                .With(new UIExpander("01 — Components")
                    .With(ComponentsView.Build()))
                .With(new UIExpander("02 — Reactivity")
                    .With(ReactivityView.Build()))
                .With(new UIExpander("03 — Composition")
                    .With(CompositionView.Build()))
                .With(new UIExpander("04 — Custom components")
                    .With(CustomComponentsView.Build()))
                .With(new UIExpander("05 — Presentation")
                    .With(PresentationView.Build())));
    }
}