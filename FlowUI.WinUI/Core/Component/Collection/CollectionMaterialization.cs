
using System;
using System.Collections.Generic;

namespace FlowUI.WinUI.Core.Component.Collection;

internal sealed class CollectionMaterialization
{
    private sealed record Assignment(
        CollectionSourceSlot Slot,
        object? Previous,
        UIElement Value);

    private readonly List<Assignment> _assignments = new();

    private readonly Dictionary<object, Dictionary<string, UIElement>>
        _materialized = new(ReferenceEqualityComparer.Instance);

    private static string GetKey(
        IReadOnlyList<int> coordinates)
        => string.Join(",", coordinates);

    internal UIElement? Find(
        object source,
        IReadOnlyList<int> coordinates)
    {
        return _materialized.TryGetValue(source, out var members)
            && members.TryGetValue(
                GetKey(coordinates), out var element)
            ? element
            : null;
    }

    internal void Stage(
        object source,
        IReadOnlyList<int> coordinates,
        CollectionSourceSlot slot,
        UIElement value)
    {
        var previous = slot.Read();

        if (previous != null)
            throw new InvalidOperationException(
                "The materialization slot is no longer empty.");

        if (!_materialized.TryGetValue(source, out var members))
            _materialized.Add(source, members = new());

        if (!members.TryAdd(GetKey(coordinates), value))
            throw new InvalidOperationException(
                "The source slot has already been materialized.");

        _assignments.Add(new Assignment(
            slot, previous, value));
    }

    internal void Commit()
    {
        foreach (var assignment in _assignments)
        {
            if (!ReferenceEquals(
                assignment.Slot.Read(),
                assignment.Previous))
            {
                throw new InvalidOperationException(
                    "A source slot changed during solution execution.");
            }
        }

        int attempted = 0;

        try
        {
            foreach (var assignment in _assignments)
            {
                attempted++;

                assignment.Slot.Write(assignment.Value);
            }
        }
        catch (Exception commitError)
        {
            var errors = new List<Exception> { commitError };

            for (int i = attempted - 1; i >= 0; i--)
            {
                var assignment = _assignments[i];

                try
                {
                    assignment.Slot.Write(assignment.Previous);
                }
                catch (Exception rollbackError)
                {
                    errors.Add(rollbackError);
                }
            }

            if (errors.Count == 1)
                throw;

            throw new AggregateException(
                "Materialization and rollback encountered errors.",
                errors).Flatten();
        }

        _assignments.Clear();
        _materialized.Clear();
    }
}
