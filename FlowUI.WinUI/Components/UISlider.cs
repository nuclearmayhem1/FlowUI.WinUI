using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using System;

namespace FlowUI.WinUI.Components;

public class UISlider : Component<UISlider, Slider>
{
    public UIProperty<double> Value { get; }
    public UIProperty<double> Minimum { get; }
    public UIProperty<double> Maximum { get; }

    public Action<double>? OnEdited { get; set; }

    public UISlider(
        double value = 0,
        double minimum = 0,
        double maximum = 100,
        Action<double>? onEdited = null,
        string? name = null) : base(name)
    {
        if (minimum > maximum)
            throw new ArgumentException("Minimum cannot exceed maximum.");

        Minimum = Property(nameof(Minimum), minimum,
            validate: x => x <= (Maximum?.Value ?? maximum),
            onChanged: _ => Value!.Coerce());

        Maximum = Property(nameof(Maximum), maximum,
            validate: x => x >= Minimum.Value,
            onChanged: _ => Value!.Coerce());

        Value = Property(nameof(Value), value,
            coerce: x => Math.Clamp(x, Minimum.Value, Maximum.Value));

        OnEdited = onEdited;
    }

    public void SetFromUI(double value)
    {
        double clamped = Math.Clamp(value, Minimum.Value, Maximum.Value);

        if (Equals(Value.Value, clamped)) return;

        Value.Value = clamped;

        OnEdited?.Invoke(clamped);
    }

    protected override Slider Create() => new()
    {
        Minimum = Minimum.Value,
        Maximum = Maximum.Value,
        Value = Value.Value
    };

    protected override void Configure(ComponentContext<Slider> context)
    {
        void Synchronize(Slider native)
        {
            native.Minimum = Minimum.Value;
            native.Maximum = Maximum.Value;
            native.Value = Value.Value;
        }

        context.Bind(Minimum, (native, _) => Synchronize(native));
        context.Bind(Maximum, (native, _) => Synchronize(native));
        context.Bind(Value, (native, _) => Synchronize(native));
    }

    protected override void Connect(ComponentContext<Slider> context)
    {
        void ValueChangedHandler(
            object sender,
            RangeBaseValueChangedEventArgs e)
        {
            if (context.IsSynchronizing) return;

            SetFromUI(e.NewValue);
        }

        context.Subscribe(
            () => context.Native.ValueChanged += ValueChangedHandler,
            () => context.Native.ValueChanged -= ValueChangedHandler);
    }

    protected override UIElement CreateClone()
        => new UISlider(
        minimum: Minimum.Value,
        maximum: Maximum.Value,
        value: Value.Value)
    {
        OnEdited = OnEdited
    };
}