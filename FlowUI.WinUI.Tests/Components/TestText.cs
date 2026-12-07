using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml.Controls;

namespace FlowUI.WinUI.Tests.Components;

public sealed class TestText : Component<TestText, TextBlock>
{
    public UIProperty<string> Text { get; }

    public TestText(string text = "", string? name = null) : base(name)
    {
        Text = Property(nameof(Text), text);
    }

    protected override TextBlock Create() => new();

    protected override void Configure(ComponentContext<TextBlock> context)
    {
        context.Bind(Text, (native, value) => native.Text = value);
    }
}