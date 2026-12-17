using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Microsoft.UI;

namespace FlowUI.WinUI.Components;

public class UIIndicator : Component<UIIndicator, Ellipse>
{
    private readonly UIProperty<bool> _isOn;

    public bool IsOn
    {
        get => _isOn.Value;
        set => _isOn.Value = value;
    }

    public UIIndicator(
        bool isOn = false,
        string? name = null) : base(name)
    {
        _isOn = Property(nameof(IsOn), isOn);
    }

    protected override Ellipse Create()
        => ComponentPipeline.CreateNative<Ellipse>(native =>
        {
            native.Width = 10;
            native.Height = 10;
            native.IsHitTestVisible = false;
        });

    protected override void Configure(
        ComponentContext<Ellipse> context)
    {
        context.Bind(_isOn, (native, value) =>
            native.Fill = new SolidColorBrush(
                value ? Colors.LimeGreen : Colors.Gray));
    }

    protected override UIElement CreateClone()
        => new UIIndicator(IsOn);
}