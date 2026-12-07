
using FlowUI.WinUI.Components;
using System;

namespace FlowUI.WinUI.Core.Component;

public sealed class UIGridMemberGeometry
{
    private readonly UIFlexGrid _owner;
    private bool _isDetached;

    private readonly UIProperty<double?> _weightX;
    private readonly UIProperty<double?> _weightY;

    private readonly UIProperty<double?> _extentX;
    private readonly UIProperty<double?> _extentY;

    private readonly UIProperty<double?> _offsetX;
    private readonly UIProperty<double?> _offsetY;

    private readonly UIProperty<bool?> _greedyX;
    private readonly UIProperty<bool?> _greedyY;

    public double? WeightX
    {
        get => _weightX.Value;
        set => SetValue(_weightX, value);
    }

    public double? WeightY
    {
        get => _weightY.Value;
        set => SetValue(_weightY, value);
    }

    public double? ExtentX
    {
        get => _extentX.Value;
        set => SetValue(_extentX, value);
    }

    public double? ExtentY
    {
        get => _extentY.Value;
        set => SetValue(_extentY, value);
    }

    public double? OffsetX
    {
        get => _offsetX.Value;
        set => SetValue(_offsetX, value);
    }

    public double? OffsetY
    {
        get => _offsetY.Value;
        set => SetValue(_offsetY, value);
    }

    public bool? GreedyX
    {
        get => _greedyX.Value;
        set => SetValue(_greedyX, value);
    }

    public bool? GreedyY
    {
        get => _greedyY.Value;
        set => SetValue(_greedyY, value);
    }

    internal UIGridMemberGeometry(UIFlexGrid owner)
    {
        _owner = owner;

        _weightX = new(owner, nameof(WeightX), null, IsNonNegative,
            onChanged: _ => owner.InvalidateAllocation());

        _weightY = new(owner, nameof(WeightY), null, IsNonNegative,
            onChanged: _ => owner.InvalidateAllocation());

        _extentX = new(owner, nameof(ExtentX), null, IsNonNegative,
            onChanged: _ => owner.InvalidateEffectiveGeometry());

        _extentY = new(owner, nameof(ExtentY), null, IsNonNegative,
            onChanged: _ => owner.InvalidateEffectiveGeometry());

        _offsetX = new(owner, nameof(OffsetX), null, IsFinite,
            onChanged: _ => owner.InvalidateEffectiveGeometry());

        _offsetY = new(owner, nameof(OffsetY), null, IsFinite,
            onChanged: _ => owner.InvalidateEffectiveGeometry());

        _greedyX = new(owner, nameof(GreedyX), null,
            onChanged: _ => owner.InvalidateEffectiveGeometry());

        _greedyY = new(owner, nameof(GreedyY), null,
            onChanged: _ => owner.InvalidateEffectiveGeometry());
    }

    private void SetValue<T>(UIProperty<T> property, T value)
    {
        _owner.VerifyAccess();

        if (_isDetached)
            throw new InvalidOperationException(
                "Detached geometry cannot be modified.");

        property.Value = value;
    }

    internal void Detach() => _isDetached = true;

    internal void CopyFrom(UIGridMemberGeometry source)
    {
        WeightX = source.WeightX;
        WeightY = source.WeightY;

        ExtentX = source.ExtentX;
        ExtentY = source.ExtentY;

        OffsetX = source.OffsetX;
        OffsetY = source.OffsetY;

        GreedyX = source.GreedyX;
        GreedyY = source.GreedyY;
    }

    private static bool IsFinite(double? value)
        => value == null || double.IsFinite(value.Value);

    private static bool IsNonNegative(double? value)
        => IsFinite(value) && (value == null || value.Value >= 0);
}
