using FlowUI.WinUI.Core;
using FlowUI.WinUI.Core.Component;
using FlowUI.WinUI.Core.Component.GridSolver;
using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;

namespace FlowUI.WinUI.Components;

public partial class UIFlexGrid
{
    private sealed record AllocationCache(
        UIElement[] Members,
        UIGridAllocationResult Result);

    private sealed record EffectiveGeometryCache(
        AllocationCache Allocation,
        bool[] Eligibility,
        UIGridAllocatedBounds[] Bounds);

    private AllocationCache? _allocationCache;
    private EffectiveGeometryCache? _effectiveGeometryCache;

    internal event Action? GeometryInvalidated;

    private void ClearAllocationCache()
    {
        _allocationCache = null;
        _effectiveGeometryCache = null;

        ClearPresentationGeometry();
    }

    internal void InvalidateAllocation()
    {
        ClearAllocationCache();
        GeometryInvalidated?.Invoke();
    }

    internal void InvalidateEffectiveGeometry()
    {
        _effectiveGeometryCache = null;

        ClearPresentationGeometry();

        GeometryInvalidated?.Invoke();
    }

    private void ReconcileGeometrySubscriptions(
    Dictionary<UIElement, UIGridMemberGeometry> previous,
    Dictionary<UIElement, UIGridMemberGeometry> next)
    {
        foreach (var member in previous.Keys)
            if (!next.ContainsKey(member))
                member.PropertyChanged -= OnMemberGeometryChanged;

        foreach (var member in next.Keys)
            if (!previous.ContainsKey(member))
                member.PropertyChanged += OnMemberGeometryChanged;
    }

    private void OnMemberGeometryChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(UIElement.IsEligible))
            return;

        if (sender is UIElement member &&
            _geometry.ContainsKey(member))
            InvalidateEffectiveGeometry();
    }

    private void PublishGeometryCommit()
    {
        List<Exception>? errors = null;

        try
        {
            InvalidateAllocation();
        }
        catch (Exception ex)
        {
            (errors ??= new()).Add(ex);
        }

        try
        {
            PublishOccupancyChanged();
        }
        catch (Exception ex)
        {
            (errors ??= new()).Add(ex);
        }

        if (errors != null)
            throw new AggregateException(errors).Flatten();
    }

    private AllocationCache ResolveAllocation()
    {
        var members = _structure.Keys
            .OrderBy(member => _structure[member].Row)
            .ThenBy(member => _structure[member].Column)
            .ToArray();

        var input = new UIGridAllocationInput[members.Length];

        for (int i = 0; i < members.Length; i++)
        {
            var member = members[i];
            var preferences = ResolvePreferences(member);

            input[i] = new(
                _structure[member],
                preferences.WeightX,
                preferences.WeightY);
        }

        return new(
            members,
            UIGridAllocationSolver.Solve(input));
    }

    private (
        UIElement[] Members,
        UIGridAllocationResult Allocation,
        UIGridAllocatedBounds[] Effective)
        ResolveGeometry()
    {
        VerifyAccess();

        return ReactiveEffect.Untracked(ResolveGeometryCore);
    }

    private (
        UIElement[] Members,
        UIGridAllocationResult Allocation,
        UIGridAllocatedBounds[] Effective)
        ResolveGeometryCore()
    {
        bool cacheable = !ConditionalEvaluator.IsEvaluating;

        var allocation = _allocationCache
            ?? ResolveAllocation();

        if (cacheable)
            _allocationCache = allocation;

        var members = allocation.Members;

        var eligibility = new bool[members.Length];

        for (int i = 0; i < members.Length; i++)
            eligibility[i] = members[i].IsEligible;

        var effective = _effectiveGeometryCache;

        if (effective == null ||
            !ReferenceEquals(effective.Allocation, allocation) ||
            !effective.Eligibility.SequenceEqual(eligibility))
        {
            var preferences =
                new UIGridMemberPreferences[members.Length];

            for (int i = 0; i < members.Length; i++)
                preferences[i] = ResolvePreferences(members[i]);

            effective = new(
                allocation,
                eligibility,
                UIGridEffectiveGeometry.Resolve(
                    members,
                    allocation.Result.Bounds,
                    preferences,
                    eligibility));

            if (cacheable)
                _effectiveGeometryCache = effective;
        }

        return (
            members,
            allocation.Result,
            effective.Bounds);
    }
}