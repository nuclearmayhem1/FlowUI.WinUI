
using FlowUI.WinUI.Core.Component.GridSolver;
using System;
using System.Collections.Generic;

namespace FlowUI.WinUI.Core.Component;

internal static partial class UIGridEffectiveGeometry
{

    internal static UIGridAllocatedBounds[] Resolve(
        IReadOnlyList<UIElement> members,
        IReadOnlyList<UIGridAllocatedBounds> allocations,
        IReadOnlyList<UIGridMemberPreferences> preferences,
        IReadOnlyList<bool> eligibility)

    {
        int count = members.Count;

        if (allocations.Count != count ||
            preferences.Count != count ||
            eligibility.Count != count)
        {
            throw new ArgumentException(
                "Geometry input counts must match.");
        }

        ValidateAllocations(allocations);

        var initial = new UIGridAllocatedBounds[count];
        var regions = new List<UIGridRelinquishedRegion>();

        for (int i = 0; i < count; i++)
        {

            var allocation = allocations[i];

            initial[i] = eligibility[i]
                ? Transform(allocation, preferences[i])
                : new UIGridAllocatedBounds(
                    allocation.Left,
                    allocation.Top,
                    allocation.Left,
                    allocation.Top);


            CollectRelinquishedRegions(
                members[i],
                allocations[i],
                initial[i],
                regions);
        }

        var effective = (UIGridAllocatedBounds[])initial.Clone();

        if (!ValidateEffective(
                members,
                initial,
                effective,
                preferences,
                regions))
        {
            throw new InvalidOperationException(
                "Initial effective geometry is invalid.");
        }

        ReclaimAxis(
            members,
            initial,
            effective,
            preferences,
            regions,
            horizontal: true);

        ReclaimAxis(
            members,
            initial,
            effective,
            preferences,
            regions,
            horizontal: false);

        return effective;
    }

    private static void ReclaimAxis(
        IReadOnlyList<UIElement> members,
        IReadOnlyList<UIGridAllocatedBounds> initial,
        UIGridAllocatedBounds[] effective,
        IReadOnlyList<UIGridMemberPreferences> preferences,
        IReadOnlyList<UIGridRelinquishedRegion> regions,
        bool horizontal)
    {
        var candidate = (UIGridAllocatedBounds[])effective.Clone();

        ExpandAxis(
            members,
            preferences,
            candidate,
            regions,
            horizontal);

        if (ValidateEffective(
                members,
                initial,
                candidate,
                preferences,
                regions))
        {
            Array.Copy(
                candidate,
                effective,
                effective.Length);
        }
    }

    private static bool IsValidBounds(
        UIGridAllocatedBounds bounds)
        => double.IsFinite(bounds.Left) &&
           double.IsFinite(bounds.Top) &&
           double.IsFinite(bounds.Right) &&
           double.IsFinite(bounds.Bottom) &&
           bounds.Left >= 0 &&
           bounds.Top >= 0 &&
           bounds.Right <= 1 &&
           bounds.Bottom <= 1 &&
           bounds.Left <= bounds.Right &&
           bounds.Top <= bounds.Bottom;

    private static void ValidateAllocations(
        IReadOnlyList<UIGridAllocatedBounds> allocations)
    {
        for (int i = 0; i < allocations.Count; i++)
        {
            if (!IsValidBounds(allocations[i]))
            {
                throw new InvalidOperationException(
                    "Allocated rectangle is invalid.");
            }

            for (int j = 0; j < i; j++)
            {
                if (Overlaps(allocations[i], allocations[j]))
                {
                    throw new InvalidOperationException(
                        "Allocated rectangles overlap.");
                }
            }
        }
    }

    private static bool ValidateEffective(
        IReadOnlyList<UIElement> members,
        IReadOnlyList<UIGridAllocatedBounds> initial,
        IReadOnlyList<UIGridAllocatedBounds> effective,
        IReadOnlyList<UIGridMemberPreferences> preferences,
        IReadOnlyList<UIGridRelinquishedRegion> regions)
    {
        for (int i = 0; i < members.Count; i++)
        {
            var original = initial[i];
            var current = effective[i];

            if (!IsValidBounds(current) ||
                !Contains(current, original))
                return false;

            if (!HasArea(original) && current != original)
                return false;

            if (!preferences[i].GreedyX &&
                (current.Left != original.Left ||
                 current.Right != original.Right))
                return false;

            if (!preferences[i].GreedyY &&
                (current.Top != original.Top ||
                 current.Bottom != original.Bottom))
                return false;

            if (current != original &&
                !ValidateReclaimedSpace(
                    members[i],
                    original,
                    current,
                    regions))
                return false;

            for (int j = 0; j < i; j++)
            {
                if (Overlaps(current, effective[j]))
                    return false;
            }
        }

        return true;
    }

    private static bool ValidateReclaimedSpace(
        UIElement member,
        UIGridAllocatedBounds original,
        UIGridAllocatedBounds current,
        IReadOnlyList<UIGridRelinquishedRegion> regions)
    {
        var reclaimed = new List<UIGridRelinquishedRegion>();

        CollectRelinquishedRegions(
            member,
            current,
            original,
            reclaimed);

        foreach (var region in reclaimed)
        {
            if (!IsCovered(
                    member,
                    region.Bounds,
                    regions))
                return false;
        }

        return true;
    }
}
