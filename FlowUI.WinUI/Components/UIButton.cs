using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml;
using System;

namespace FlowUI.WinUI.Components;

public class UIButton : Component<UIButton, Button>
{
    public UIProperty<string> Text { get; }

    public Action? OnClick { get; set; }

    public UIButton(string text = "", Action? onClick = null, string? name = null) : base(name)
    {
        Text = Property(nameof(Text), text);
        OnClick = onClick;
    }

    protected override Button Create() => new();

    protected override void Configure(ComponentContext<Button> context)
    {
        context.Bind(Text, (native, value) => native.Content = value);
    }

    protected override void Connect(ComponentContext<Button> context)
    {
        RoutedEventHandler handler = (_, _) => OnClick?.Invoke();

        context.Subscribe(
            () => context.Native.Click += handler,
            () => context.Native.Click -= handler);
    }

    protected override FlowUI.WinUI.Core.UIElement CreateClone()
    => new UIButton(Text.Value, OnClick);
}