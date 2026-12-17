using Windows.Foundation;

namespace FlowUI.WinUI.Rendering;

internal readonly record struct SpatialLayoutContext(
    Rect Baseline,
    Size Available,
    bool ParentAutoWidth,
    bool ParentAutoHeight)
{
    public double AvailableWidth =>
        ParentAutoWidth
            ? double.PositiveInfinity
            : Available.Width;

    public double AvailableHeight =>
        ParentAutoHeight
            ? double.PositiveInfinity
            : Available.Height;
}