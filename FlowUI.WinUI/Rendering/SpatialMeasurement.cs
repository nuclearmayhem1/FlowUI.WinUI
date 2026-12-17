using Windows.Foundation;

namespace FlowUI.WinUI.Rendering;

internal readonly record struct SpatialMeasurement(
    Size NativeDesiredSize,
    Rect Baseline,
    Rect Bounds,
    Size Contribution)
{
    public Point Displacement => new(
        Bounds.X - Baseline.X,
        Bounds.Y - Baseline.Y);
}