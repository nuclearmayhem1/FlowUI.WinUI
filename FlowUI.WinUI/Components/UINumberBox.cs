using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.System;
using System;
using System.Globalization;

namespace FlowUI.WinUI.Components;

public class UINumberBox : Component<UINumberBox, NumberBox>
{
    public UIProperty<double> Value { get; }
    public UIProperty<double> Minimum { get; }
    public UIProperty<double> Maximum { get; }
    public UIProperty<double> SmallChange { get; }
    public UIProperty<double> LargeChange { get; }
    public UIProperty<bool> CanEdit { get; }
    public UIProperty<string> PlaceholderText { get; }
    public Action<double>? OnValueChanged { get; set; }
    public Action<double>? OnValueCommitted { get; set; }

    public UINumberBox(double value = 0, string? name = null) : base(name)
    {
        Minimum = Property(nameof(Minimum), double.MinValue, validate: x => double.IsFinite(x) && x <= (Maximum?.Value ?? double.MaxValue), onChanged: _ => Value!.Coerce());
        Maximum = Property(nameof(Maximum), double.MaxValue, validate: x => double.IsFinite(x) && x >= Minimum.Value, onChanged: _ => Value!.Coerce());
        Value = Property(nameof(Value), value, validate: double.IsFinite, coerce: x => Math.Clamp(x, Minimum.Value, Maximum.Value));
        SmallChange = Property(nameof(SmallChange), 1d, validate: x => double.IsFinite(x) && x > 0);
        LargeChange = Property(nameof(LargeChange), 10d, validate: x => double.IsFinite(x) && x > 0);
        CanEdit = Property(nameof(CanEdit), true);
        PlaceholderText = Property(nameof(PlaceholderText), "");
    }
    protected override NumberBox Create()
        => ComponentPipeline.CreateNative<NumberBox>(native =>
        {
            native.SpinButtonPlacementMode = NumberBoxSpinButtonPlacementMode.Inline;
        });
    protected override void Configure(ComponentContext<NumberBox> context)
    {
        void Sync(NumberBox n)
        {
            if (Minimum.Value > n.Maximum) n.Maximum = Maximum.Value;
            n.Minimum = Minimum.Value; n.Maximum = Maximum.Value; n.Value = Value.Value;
        }
        context.Bind(Minimum, (n, _) => Sync(n));
        context.Bind(Maximum, (n, _) => Sync(n));
        context.Bind(Value, (n, _) => Sync(n));
        context.Bind(SmallChange, (n, v) => n.SmallChange = v);
        context.Bind(LargeChange, (n, v) => n.LargeChange = v);
        context.Bind(CanEdit, (n, v) => n.IsEnabled = v);
        context.Bind(PlaceholderText, (n, v) => n.PlaceholderText = v);
    }
    protected override void Connect(ComponentContext<NumberBox> context)
    {
        var native = context.Native;
        bool restoring = false;
        void Restore() { restoring = true; try { native.Value = Value.Value; native.Text = Value.Value.ToString("R", CultureInfo.CurrentCulture); } finally { restoring = false; } }
        void Changed(NumberBox sender, NumberBoxValueChangedEventArgs e)
        {
            if (context.IsSynchronizing || restoring) return;
            if (!CanEdit.Value || !double.IsFinite(e.NewValue)) { Restore(); return; }
            var next = Math.Clamp(e.NewValue, Minimum.Value, Maximum.Value);
            if (next == Value.Value) return;
            Value.Value = next;
            OnValueChanged?.Invoke(next);
            OnValueCommitted?.Invoke(next);
        }
        void Key(object sender, KeyRoutedEventArgs e) { if (e.Key == VirtualKey.Escape) { Restore(); e.Handled = true; } }
        context.Subscribe(() => native.ValueChanged += Changed, () => native.ValueChanged -= Changed);
        context.Subscribe(() => native.PreviewKeyDown += Key, () => native.PreviewKeyDown -= Key);
    }
    protected override UIElement CreateClone()
    {
        var clone = new UINumberBox(Value.Value);
        if (Minimum.Value > clone.Maximum.Value) clone.Maximum.Value = Maximum.Value;
        clone.Minimum.Value = Minimum.Value; clone.Maximum.Value = Maximum.Value;
        clone.Value.Value = Value.Value; clone.SmallChange.Value = SmallChange.Value; clone.LargeChange.Value = LargeChange.Value;
        clone.CanEdit.Value = CanEdit.Value; clone.PlaceholderText.Value = PlaceholderText.Value;
        clone.OnValueChanged = OnValueChanged; clone.OnValueCommitted = OnValueCommitted;
        return clone;
    }
}
