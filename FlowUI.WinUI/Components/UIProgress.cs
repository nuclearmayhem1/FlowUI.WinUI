using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml.Controls;
using System;

namespace FlowUI.WinUI.Components;

public class UIProgress : Component<UIProgress, ProgressBar>
{
    public UIProperty<double> Value { get; }
    public UIProperty<bool> IsIndeterminate { get; }

    public UIProgress(
        double value = 0,
        bool isIndeterminate = false,
        string? name = null) : base(name)
    {
        Value = Property(nameof(Value), value,
            coerce: x => Math.Clamp(x, 0, 100));

        IsIndeterminate = Property(nameof(IsIndeterminate), isIndeterminate);
    }

    protected override ProgressBar Create()
        => ComponentPipeline.CreateNative<ProgressBar>(native =>
        {
            native.Minimum = 0;
            native.Maximum = 100;
        });

    protected override void Configure(ComponentContext<ProgressBar> context)
    {
        context.Bind(Value, (native, value) => native.Value = value);

        context.Bind(IsIndeterminate, (native, value) =>
            native.IsIndeterminate = value);
    }

    protected override UIElement CreateClone()
    => new UIProgress
    {
        Value = { Value = Value.Value },
        IsIndeterminate = { Value = IsIndeterminate.Value }
    };
}