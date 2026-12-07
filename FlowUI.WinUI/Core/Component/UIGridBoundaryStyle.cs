using FlowUI.WinUI.Components;
using Microsoft.UI.Xaml.Media;
using System;

namespace FlowUI.WinUI.Core.Component;

public enum UIGridStrokePattern
{
    Solid,
    Dashed
}

public sealed class UIGridBoundaryStyle
{
    public UIProperty<Brush?> Brush { get; }
    public UIProperty<double> Thickness { get; }
    public UIProperty<double> CornerRadius { get; }
    public UIProperty<UIGridStrokePattern> StrokePattern { get; }

    internal UIGridBoundaryStyle(UIFlexGrid owner, string name)
    {
        Brush = new(
            owner, $"{name}.{nameof(Brush)}", null,
            onChanged: _ => owner.InvalidateAppearance());

        Thickness = new(
            owner, $"{name}.{nameof(Thickness)}", 1,
            IsNonNegative,
            onChanged: _ => owner.InvalidateAppearance());

        CornerRadius = new(
            owner, $"{name}.{nameof(CornerRadius)}", 0,
            IsNonNegative,
            onChanged: _ => owner.InvalidateAppearance());

        StrokePattern = new(
            owner, $"{name}.{nameof(StrokePattern)}",
            UIGridStrokePattern.Solid,
            value => Enum.IsDefined(value),
            onChanged: _ => owner.InvalidateAppearance());
    }

    internal void CopyFrom(UIGridBoundaryStyle source)
    {
        Brush.Value = source.Brush.Value;
        Thickness.Value = source.Thickness.Value;
        CornerRadius.Value = source.CornerRadius.Value;
        StrokePattern.Value = source.StrokePattern.Value;
    }

    private static bool IsNonNegative(double value)
        => double.IsFinite(value) && value >= 0;
}