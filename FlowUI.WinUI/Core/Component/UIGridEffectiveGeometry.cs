
using FlowUI.WinUI.Core.Component.GridSolver;
using System;

namespace FlowUI.WinUI.Core.Component;

internal static partial class UIGridEffectiveGeometry
{
    internal static UIGridAllocatedBounds Transform(
        UIGridAllocatedBounds allocation,
        UIGridMemberPreferences preferences)
    {
        var (left, right) = TransformAxis(
            allocation.Left,
            allocation.Right,
            preferences.ExtentX,
            preferences.OffsetX);

        var (top, bottom) = TransformAxis(
            allocation.Top,
            allocation.Bottom,
            preferences.ExtentY,
            preferences.OffsetY);

        return new(left, top, right, bottom);
    }

    private static (double Start, double End) TransformAxis(
        double start,
        double end,
        double extent,
        double offset)
    {
        var relativeStart = Math.Clamp(offset, 0, 1);
        var relativeEnd = Math.Clamp(offset + extent, 0, 1);

        return (
            Interpolate(start, end, relativeStart),
            Interpolate(start, end, relativeEnd));
    }

    private static double Interpolate(
        double start,
        double end,
        double position)
    {
        if (position == 0)
            return start;

        if (position == 1)
            return end;

        return Math.Clamp(
            start + (end - start) * position,
            start,
            end);
    }

    private static bool HasArea(UIGridAllocatedBounds bounds)
        => bounds.Right > bounds.Left &&
           bounds.Bottom > bounds.Top;
}
