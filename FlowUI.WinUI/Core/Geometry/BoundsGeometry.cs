using System;
using Windows.Foundation;

namespace FlowUI.WinUI.Core;

internal static class BoundsGeometry
{
    public static Rect Normalize(Point a, Point b)
    {
        if (!double.IsFinite(a.X) ||
            !double.IsFinite(a.Y) ||
            !double.IsFinite(b.X) ||
            !double.IsFinite(b.Y))
        {
            throw new ArgumentException(
                "Bounds coordinates must be finite.");
        }

        var left = Math.Min(a.X, b.X);
        var top = Math.Min(a.Y, b.Y);

        var width = Math.Abs(b.X - a.X);
        var height = Math.Abs(b.Y - a.Y);

        if (!double.IsFinite(width) ||
            !double.IsFinite(height))
        {
            throw new ArgumentException(
                "Bounds extents must be finite.");
        }

        return new Rect(left, top, width, height);
    }

    public static Rect Resolve(
        Rect reference,
        Anchor position,
        Anchor extent)
    {
        return Normalize(
            position.Resolve(reference),
            extent.Resolve(reference));
    }
}