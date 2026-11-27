using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace FlowUI.WinUI.Demo.Components;

public sealed class UICounter : Component<UICounter, Button>
{
    public UIProperty<int> Count { get; }

    public UICounter(int count = 0, string? name = null)
        : base(name)
    {
        Count = Property(nameof(Count), count);
    }

    protected override Button Create() => new();

    protected override void Configure(ComponentContext<Button> context)
    {
        context.Bind(Count, (x, value) =>
            x.Content = $"Count: {value}");
    }

    protected override void Connect(ComponentContext<Button> context)
    {
        RoutedEventHandler handler = (_, _) => Count.Value++;

        context.Subscribe(
            () => context.Native.Click += handler,
            () => context.Native.Click -= handler);
    }
}