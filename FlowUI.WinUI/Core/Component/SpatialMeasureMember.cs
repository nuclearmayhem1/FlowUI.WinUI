using System;
using Windows.Foundation;

namespace FlowUI.WinUI.Core;

public sealed class SpatialMeasureMember
{
    private readonly Func<Size, Size> _measure;

    private Size _lastConstraint;
    private Size _lastMeasurement;
    private bool _hasMeasurement;

    public UIElement Element { get; }

    public Size AvailableSize { get; }

    internal SpatialMeasureMember(
        UIElement element,
        Size availableSize,
        Func<Size, Size> measure)
    {
        Element = element;
        AvailableSize = availableSize;
        _measure = measure;
    }

    public Size Measure()
        => Measure(AvailableSize);

    public Size Measure(Size availableSize)
    {
        if (_hasMeasurement &&
            _lastConstraint.Equals(availableSize))
            return _lastMeasurement;

        var measurement = _measure(availableSize);

        _lastConstraint = availableSize;
        _lastMeasurement = measurement;
        _hasMeasurement = true;

        return measurement;
    }

    public double MeasureWidth()
        => Measure().Width;

    public double MeasureHeight()
        => Measure().Height;

    public double MeasureWidth(Size availableSize)
        => Measure(availableSize).Width;

    public double MeasureHeight(Size availableSize)
        => Measure(availableSize).Height;
}