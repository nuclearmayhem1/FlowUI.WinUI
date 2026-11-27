using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml;
using System;

namespace FlowUI.WinUI.Components;

public class UIToggle : Component<UIToggle, ToggleSwitch>
{
    public UIProperty<bool> IsOn { get; }

    public Action<bool>? OnToggled { get; set; }
    public Action? OnToggledOn { get; set; }
    public Action? OnToggledOff { get; set; }

    public UIToggle(
        bool isOn = false,
        Action<bool>? onToggled = null,
        Action? onToggledOn = null,
        Action? onToggledOff = null,
        string? name = null) : base(name)
    {
        IsOn = Property(nameof(IsOn), isOn);

        OnToggled = onToggled;
        OnToggledOn = onToggledOn;
        OnToggledOff = onToggledOff;
    }

    public void SetFromUI(bool value)
    {
        if (IsOn.Value == value) return;

        IsOn.Value = value;

        OnToggled?.Invoke(value);

        if (value)
            OnToggledOn?.Invoke();
        else
            OnToggledOff?.Invoke();
    }

    protected override ToggleSwitch Create() => new();

    protected override void Configure(ComponentContext<ToggleSwitch> context)
    {
        context.Bind(IsOn, (native, value) => native.IsOn = value);
    }

    protected override void Connect(ComponentContext<ToggleSwitch> context)
    {
        RoutedEventHandler handler = (_, _) =>
            SetFromUI(context.Native.IsOn);

        context.Subscribe(
            () => context.Native.Toggled += handler,
            () => context.Native.Toggled -= handler);
    }

    protected override FlowUI.WinUI.Core.UIElement CreateClone()
        => new UIToggle
    {
        IsOn = { Value = IsOn.Value },
        OnToggled = OnToggled,
        OnToggledOn = OnToggledOn,
        OnToggledOff = OnToggledOff
    };
}