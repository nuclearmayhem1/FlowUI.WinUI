using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml.Controls;

namespace FlowUI.WinUI.Components;

public class UIScrollViewer : ContainerComponent<UIScrollViewer, ScrollViewer>
{
    public UIScrollViewer(string? name = null) : base(name)
    {
    }

    protected override ScrollViewer Create()
        => ComponentPipeline.CreateNative<ScrollViewer>(native =>
        {
            native.VerticalScrollMode = ScrollMode.Auto;
            native.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
            native.HorizontalScrollMode = ScrollMode.Disabled;
            native.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
        });

    protected override IChildHost CreateChildHost(ScrollViewer native)
    {
        var panel = new StackPanel();

        native.Content = panel;

        return ChildHost.Panel(panel);
    }

    protected override UIElement CreateClone() => new UIScrollViewer();
}