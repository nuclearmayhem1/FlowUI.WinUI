using FlowUI.WinUI.Core.Component.GridSolver;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using Windows.Foundation;
using FlowElement = FlowUI.WinUI.Core.UIElement;

namespace FlowUI.WinUI.Core.Component.GridLayout;

internal sealed class GridLayoutPanel : Panel
{
    private const double MaxIntrinsicDimension = 1_000_000;

    private readonly Func<
        IReadOnlyDictionary<FlowElement, UIGridAllocatedBounds>>
        _resolveGeometry;

    internal GridLayoutPanel(
        Func<IReadOnlyDictionary<
            FlowElement, UIGridAllocatedBounds>> resolveGeometry)
    {
        _resolveGeometry = resolveGeometry;
    }

    private static bool HasArea(UIGridAllocatedBounds bounds)
        => bounds.Width > 0 && bounds.Height > 0;

    private static Rect Scale(
        UIGridAllocatedBounds bounds,
        Size surface)
    {
        double left = bounds.Left * surface.Width;
        double top = bounds.Top * surface.Height;

        double right = bounds.Right * surface.Width;
        double bottom = bounds.Bottom * surface.Height;

        return new Rect(
            left,
            top,
            right - left,
            bottom - top);
    }

    private static double MeasureDimension(
        double start,
        double end,
        double available)
    {
        if (end <= start)
            return 0;

        if (double.IsPositiveInfinity(available))
            return double.PositiveInfinity;

        return end * available - start * available;
    }

    private static double ResolveIntrinsicDimension(
        double desired,
        double span)
    {
        if (span <= 0 || desired <= 0 || double.IsNaN(desired))
            return 0;

        return Math.Min(
            desired / span,
            MaxIntrinsicDimension);
    }

    private static bool HasPhysicalArea(
        UIGridAllocatedBounds bounds,
        Size surface)
    {
        return HasArea(bounds)
            && surface.Width > 0
            && surface.Height > 0;
    }

    protected override Size MeasureOverride(Size availableSize)
    {

        var geometry = _resolveGeometry();

        bool unboundedX =
            double.IsPositiveInfinity(availableSize.Width);

        bool unboundedY =
            double.IsPositiveInfinity(availableSize.Height);

        double width = unboundedX ? 0 : availableSize.Width;
        double height = unboundedY ? 0 : availableSize.Height;

        var hosts = SnapshotHosts();

        // Pass I — allocated or intrinsic measurement.

        foreach (var host in hosts)
        {
            if (!Children.Contains(host))
                continue;

            if (!geometry.TryGetValue(host.Member, out var bounds) ||
                !HasPhysicalArea(bounds, availableSize))
            {
                host.SetSpatialVisibility(false);
                continue;
            }

            host.SetSpatialVisibility(true);

            host.Measure(new Size(
                MeasureDimension(
                    bounds.Left,
                    bounds.Right,
                    availableSize.Width),
                MeasureDimension(
                    bounds.Top,
                    bounds.Bottom,
                    availableSize.Height)));

            var desired = host.DesiredSize;

            if (unboundedX)
                width = Math.Max(width,
                    ResolveIntrinsicDimension(
                        desired.Width, bounds.Width));

            if (unboundedY)
                height = Math.Max(height,
                    ResolveIntrinsicDimension(
                        desired.Height, bounds.Height));
        }

        var surface = new Size(width, height);

        // Pass II — finite allocated measurement.

        if (unboundedX || unboundedY)
        {
            foreach (var host in hosts)
            {
                if (!Children.Contains(host))
                    continue;

                if (!geometry.TryGetValue(host.Member, out var bounds) ||
                    !HasPhysicalArea(bounds, surface))
                {
                    host.SetSpatialVisibility(false);
                    continue;
                }

                var rect = Scale(bounds, surface);

                bool visible =
                    rect.Width > 0 && rect.Height > 0;

                host.SetSpatialVisibility(visible);

                if (visible)
                    host.Measure(new Size(rect.Width, rect.Height));
            }
        }

        return surface;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var geometry = _resolveGeometry();

        foreach (var host in SnapshotHosts())
        {
            if (!Children.Contains(host))
                continue;

            if (!geometry.TryGetValue(host.Member, out var bounds) ||
                !HasPhysicalArea(bounds, finalSize))
            {
                host.SetSpatialVisibility(false);
                continue;
            }

            var rect = Scale(bounds, finalSize);

            bool visible =
                rect.Width > 0 && rect.Height > 0;

            host.SetSpatialVisibility(visible);

            if (visible)
                host.Arrange(rect);
        }

        return finalSize;
    }

    private GridMemberHost[] SnapshotHosts()
    {
        var hosts = new GridMemberHost[Children.Count];

        for (int i = 0; i < hosts.Length; i++)
            hosts[i] = (GridMemberHost)Children[i];

        return hosts;
    }
}