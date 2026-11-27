using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml.Controls;

namespace FlowUI.WinUI.Components;

public enum UIOrientation
{
    Vertical,
    Horizontal
}

public class UIStack : ContainerComponent<UIStack, StackPanel>
{
    public UIProperty<UIOrientation> Orientation { get; }

    public UIStack(
        UIOrientation orientation = UIOrientation.Vertical,
        string? name = null) : base(name)
    {
        Orientation = Property(nameof(Orientation), orientation);
    }

    protected override StackPanel Create() => new();

    protected override IChildHost CreateChildHost(StackPanel native)
        => ChildHost.Panel(native);

    protected override void Configure(ComponentContext<StackPanel> context)
    {
        context.Bind(Orientation, (native, value) =>
            native.Orientation = value == UIOrientation.Horizontal
                ? Microsoft.UI.Xaml.Controls.Orientation.Horizontal
                : Microsoft.UI.Xaml.Controls.Orientation.Vertical);
    }

    protected override UIElement CreateClone()
        => new UIStack
    {
        Orientation = { Value = Orientation.Value }
    };
}