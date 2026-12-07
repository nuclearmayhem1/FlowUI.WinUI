using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml.Controls;

namespace FlowUI.WinUI.Components;

public class UIText : Component<UIText, TextBlock>
{
    public UIProperty<string> Text { get; }

    public UIText(string text = "", string? name = null) : base(name)
    {
        Text = Property(nameof(Text), text);
    }

    protected override TextBlock Create() => new();

    protected override void Configure(ComponentContext<TextBlock> context)
    {
        context.Bind(Text, (native, value) => native.Text = value);
    }

    protected override UIElement CreateClone()
        => new UIText(Text.Value);
}