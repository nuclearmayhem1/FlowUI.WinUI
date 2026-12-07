
using FlowUI.WinUI.Core.Component.GridSolver;
using System;
using System.Collections.Generic;

namespace FlowUI.WinUI.Core.Component;

internal static partial class UIGridEffectiveGeometry
{
    private static double AxisStart(
        UIGridAllocatedBounds bounds,
        bool horizontal)
        => horizontal ? bounds.Left : bounds.Top;

    private static double AxisEnd(
        UIGridAllocatedBounds bounds,
        bool horizontal)
        => horizontal ? bounds.Right : bounds.Bottom;

    private static double CrossStart(
        UIGridAllocatedBounds bounds,
        bool horizontal)
        => horizontal ? bounds.Top : bounds.Left;

    private static double CrossEnd(
        UIGridAllocatedBounds bounds,
        bool horizontal)
        => horizontal ? bounds.Bottom : bounds.Right;

    private static bool IntervalsOverlap(
        double startA,
        double endA,
        double startB,
        double endB)
        => startA < endB && startB < endA;

    private static bool Overlaps(
        UIGridAllocatedBounds a,
        UIGridAllocatedBounds b)
        => HasArea(a) &&
           HasArea(b) &&
           IntervalsOverlap(a.Left, a.Right, b.Left, b.Right) &&
           IntervalsOverlap(a.Top, a.Bottom, b.Top, b.Bottom);

    private static bool Contains(
        UIGridAllocatedBounds outer,
        UIGridAllocatedBounds inner)
        => outer.Left <= inner.Left &&
           outer.Top <= inner.Top &&
           outer.Right >= inner.Right &&
           outer.Bottom >= inner.Bottom;

    private static UIGridAllocatedBounds WithAxis(
        UIGridAllocatedBounds bounds,
        bool horizontal,
        double start,
        double end)
        => horizontal
            ? new(start, bounds.Top, end, bounds.Bottom)
            : new(bounds.Left, start, bounds.Right, end);

    private static bool HasCrossCoverage(
        IReadOnlyList<UIGridAllocatedBounds> regions,
        bool horizontal,
        double axisStart,
        double axisEnd,
        double crossStart,
        double crossEnd)
    {
        var intervals = new List<(double Start, double End)>();

        foreach (var region in regions)
        {
            if (AxisStart(region, horizontal) > axisStart ||
                AxisEnd(region, horizontal) < axisEnd)
                continue;

            var start = Math.Max(
                crossStart,
                CrossStart(region, horizontal));

            var end = Math.Min(
                crossEnd,
                CrossEnd(region, horizontal));

            if (end > start)
                intervals.Add((start, end));
        }

        intervals.Sort((a, b) => a.Start.CompareTo(b.Start));

        var covered = crossStart;

        foreach (var interval in intervals)
        {
            if (interval.Start > covered)
                return false;

            covered = Math.Max(covered, interval.End);

            if (covered >= crossEnd)
                return true;
        }

        return covered >= crossEnd;
    }

    private static double FindExpansionLimit(
        UIElement member,
        UIGridAllocatedBounds bounds,
        IReadOnlyList<UIGridRelinquishedRegion> regions,
        bool horizontal,
        bool positive)
    {
        var origin = positive
            ? AxisEnd(bounds, horizontal)
            : AxisStart(bounds, horizontal);

        var crossStart = CrossStart(bounds, horizontal);
        var crossEnd = CrossEnd(bounds, horizontal);

        var eligible = new List<UIGridAllocatedBounds>();
        var boundaries = new SortedSet<double> { origin };

        foreach (var region in regions)
        {
            if (ReferenceEquals(region.Source, member))
                continue;

            var rectangle = region.Bounds;

            if (!IntervalsOverlap(
                    crossStart,
                    crossEnd,
                    CrossStart(rectangle, horizontal),
                    CrossEnd(rectangle, horizontal)))
                continue;

            var start = AxisStart(rectangle, horizontal);
            var end = AxisEnd(rectangle, horizontal);

            if (positive)
            {
                if (end <= origin)
                    continue;

                boundaries.Add(Math.Max(origin, start));
                boundaries.Add(end);
            }
            else
            {
                if (start >= origin)
                    continue;

                boundaries.Add(start);
                boundaries.Add(Math.Min(origin, end));
            }

            eligible.Add(rectangle);
        }

        var ordered = new List<double>(boundaries);

        if (!positive)
            ordered.Reverse();

        var limit = origin;

        for (int i = 1; i < ordered.Count; i++)
        {
            var next = ordered[i];

            if (!HasCrossCoverage(
                    eligible,
                    horizontal,
                    Math.Min(limit, next),
                    Math.Max(limit, next),
                    crossStart,
                    crossEnd))
                break;

            limit = next;
        }

        return limit;
    }

    private static bool IsCovered(
        UIElement member,
        UIGridAllocatedBounds bounds,
        IReadOnlyList<UIGridRelinquishedRegion> regions)
    {
        if (!HasArea(bounds))
            return true;

        return FindExpansionLimit(
            member,
            new(
                bounds.Left,
                bounds.Top,
                bounds.Left,
                bounds.Bottom),
            regions,
            horizontal: true,
            positive: true) >= bounds.Right;
    }
}
