
using FlowUI.WinUI.Core.Component.GridSolver;
using System.Collections.Generic;

namespace FlowUI.WinUI.Core.Component;

internal static partial class UIGridEffectiveGeometry
{
    internal static void CollectRelinquishedRegions(
        UIElement source,
        UIGridAllocatedBounds allocation,
        UIGridAllocatedBounds effective,
        List<UIGridRelinquishedRegion> regions)
    {
        if (!HasArea(allocation))
            return;

        if (!HasArea(effective))
        {
            regions.Add(new(source, allocation));
            return;
        }

        // Top
        AddRegion(
            source,
            new(
                allocation.Left,
                allocation.Top,
                allocation.Right,
                effective.Top),
            regions);

        // Bottom
        AddRegion(
            source,
            new(
                allocation.Left,
                effective.Bottom,
                allocation.Right,
                allocation.Bottom),
            regions);

        // Left
        AddRegion(
            source,
            new(
                allocation.Left,
                effective.Top,
                effective.Left,
                effective.Bottom),
            regions);

        // Right
        AddRegion(
            source,
            new(
                effective.Right,
                effective.Top,
                allocation.Right,
                effective.Bottom),
            regions);
    }

    private static void AddRegion(
        UIElement source,
        UIGridAllocatedBounds bounds,
        List<UIGridRelinquishedRegion> regions)
    {
        if (HasArea(bounds))
            regions.Add(new(source, bounds));
    }
}
