using Windows.Foundation;

namespace FlowUI.WinUI.Rendering;

internal readonly record struct SpatialLayoutResult(
    Rect Baseline,
    Rect Bounds,
    Size Contribution);