using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml.Controls;

namespace FlowUI.WinUI.Components;

public class UIExpander : ContainerComponent<UIExpander, Expander>
{
    public UIProperty<string> Header { get; }
    public UIProperty<bool> IsExpanded { get; }

    public UIExpander(string header = "", string? name = null) : base(name)
    {
        Header = Property(nameof(Header), header);
        IsExpanded = Property(nameof(IsExpanded), true);
    }

    protected override Expander Create() => new();

    protected override IChildHost CreateChildHost(Expander native)
    {
        var panel = new StackPanel();

        native.Content = panel;

        return ChildHost.Panel(panel);
    }

    protected override void Configure(ComponentContext<Expander> context)
    {
        context.Bind(Header, (native, value) => native.Header = value);
        context.Bind(IsExpanded, (native, value) => native.IsExpanded = value);
    }

    protected override void Connect(ComponentContext<Expander> context)
    {
        void ExpandingHandler(Expander sender, ExpanderExpandingEventArgs e)
            => IsExpanded.Value = true;

        void CollapsedHandler(Expander sender, ExpanderCollapsedEventArgs e)
            => IsExpanded.Value = false;

        context.Subscribe(
            () => context.Native.Expanding += ExpandingHandler,
            () => context.Native.Expanding -= ExpandingHandler);

        context.Subscribe(
            () => context.Native.Collapsed += CollapsedHandler,
            () => context.Native.Collapsed -= CollapsedHandler);
    }

    protected override UIElement CreateClone()
        => new UIExpander
    {
        Header = { Value = Header.Value },
        IsExpanded = { Value = IsExpanded.Value }
    };
}