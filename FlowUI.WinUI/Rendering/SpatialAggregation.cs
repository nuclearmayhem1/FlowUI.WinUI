using System;
using Windows.Foundation;

namespace FlowUI.WinUI.Rendering;

internal static class SpatialAggregation
{
    internal static Size Horizontal(
        Size accumulated,
        Size contribution)
        => new(
            accumulated.Width + contribution.Width,
            Math.Max(
                accumulated.Height,
                contribution.Height));

    internal static Size Vertical(
        Size accumulated,
        Size contribution)
        => new(
            Math.Max(
                accumulated.Width,
                contribution.Width),
            accumulated.Height + contribution.Height);

    internal static Size Overlay(
        Size accumulated,
        Size contribution)
        => new(
            Math.Max(
                accumulated.Width,
                contribution.Width),
            Math.Max(
                accumulated.Height,
                contribution.Height));
}