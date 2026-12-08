using FlowUI.WinUI.Core;
using CommunityToolkit.WinUI.Controls;

namespace FlowUI.WinUI.Components;

public class UIWrap : ContainerComponent<UIWrap, WrapPanel>
{
    public UIProperty<UIOrientation> Orientation { get; }

    public UIWrap(
        UIOrientation orientation = UIOrientation.Vertical,
        string? name = null) : base(name)
    {
        Orientation = Property(nameof(Orientation), orientation);
    }

    protected override WrapPanel Create() => new();

    protected override IChildHost CreateChildHost(WrapPanel native)
        => ChildHost.Panel(native);

    protected override void Configure(ComponentContext<WrapPanel> context)
    {
        context.Bind(Orientation, (native, value) =>
            native.Orientation = value == UIOrientation.Horizontal
                ? Microsoft.UI.Xaml.Controls.Orientation.Horizontal
                : Microsoft.UI.Xaml.Controls.Orientation.Vertical);
    }

    protected override UIElement CreateClone() => new UIWrap
    {
        Orientation = { Value = Orientation.Value }
    };
}