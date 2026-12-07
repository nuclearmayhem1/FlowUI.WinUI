
using System;
using System.Collections;
using System.Collections.Generic;
using FlowUI.WinUI.Core.Component.Solution;

namespace FlowUI.WinUI.Core.Component.Collection;

internal sealed class CollectionSourceCloner
{
    private readonly Dictionary<object, object> _clones =
        new(ReferenceEqualityComparer.Instance);

    private readonly HashSet<object> _active =
        new(ReferenceEqualityComparer.Instance);

    internal static object Clone(
        object source,
        Type declaredType)
    {
        CollectionSource.Validate(source, declaredType);

        var result = new CollectionSourceCloner()
            .CloneValue(source)!;

        CollectionSource.Validate(result, declaredType);

        return result;
    }

    private object? CloneValue(object? source)
    {
        if (source == null)
            return null;

        if (_active.Contains(source))
            throw new InvalidOperationException(
                "Circular collection sources cannot be cloned.");

        if (_clones.TryGetValue(source, out var existing))
            return existing;

        if (source is UIElement element)
        {
            var clone = element.CloneCore();

            _clones.Add(source, clone);

            return clone;
        }

        if (!CollectionSource.IsCollection(source))
            return source;

        _active.Add(source);

        try
        {
            var clone = source switch
            {
                Array array => CloneArray(array),
                _ => CloneList(source)
            };

            _clones.Add(source, clone);

            return clone;
        }
        finally
        {
            _active.Remove(source);
        }
    }

    private Array CloneArray(Array source)
    {
        var clone = (Array)source.Clone();

        var structure = SolutionNormalizer.Normalize(source);

        foreach (var member in structure.Members)
        {
            var slot = CollectionSource.GetWritableSlot(
                clone, member.Coordinates)!;

            slot.Write(CloneValue(member.Value));
        }

        return clone;
    }

    private object CloneList(object source)
    {
        var type = source.GetType();

        if (type == typeof(ArrayList))
        {
            var clone = new ArrayList();

            foreach (var value in (ArrayList)source)
                clone.Add(CloneValue(value));

            return clone;
        }

        if (type.IsGenericType &&
            type.GetGenericTypeDefinition() == typeof(List<>))
        {
            var clone = (IList)Activator.CreateInstance(type)!;

            foreach (var value in (IEnumerable)source)
                clone.Add(CloneValue(value));

            return clone;
        }

        throw new NotSupportedException(
            $"Independent cloning of collection type " +
            $"'{type}' is not supported.");
    }
}
