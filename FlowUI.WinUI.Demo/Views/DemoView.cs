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
            .Add(new UIStack().Tag("DemoContent")
                .Add(new UIText("FlowUI").Tag("Title"))
                .Add(new UIText(
                    "Declarative interface composition for WinUI."
                ).Tag("Caption"))
                .Add(new UIExpander("01 — Components")
                    .Add(ComponentsView.Build()))
                .Add(new UIExpander("02 — Reactivity")
                    .Add(ReactivityView.Build()))
                .Add(new UIExpander("03 — Composition")
                    .Add(CompositionView.Build()))
                .Add(new UIExpander("04 — Custom components")
                    .Add(CustomComponentsView.Build()))
                .Add(new UIExpander("05 — Presentation")
                    .Add(PresentationView.Build())));
    }
}