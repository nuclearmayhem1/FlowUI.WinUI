
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FlowUI.WinUI.Core.Component.Solution;

namespace FlowUI.WinUI.Core.Component.Collection;

internal static class CollectionSource
{
    internal static bool IsCollection(object? source)
        => SolutionNormalizer.Recognize(source)
            != SolutionShape.Singular;

    internal static void Validate(
        object source,
        Type declaredType)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(declaredType);

        if (!declaredType.IsInstanceOfType(source))
            throw new ArgumentException(
                $"Source must be compatible with '{declaredType}'.");

        if (!IsCollection(source))
            throw new ArgumentException(
                "Source must be a collection.");
    }

    internal static CollectionSourceSlot? GetWritableSlot(
        object source,
        IReadOnlyList<int> coordinates)
    {
        if (source is Array array)
            return GetArraySlot(array, coordinates);

        if (coordinates.Count != 1)
            return null;

        if (source is IList list)
        {
            if (list.IsReadOnly)
                return null;

            int index = coordinates[0];

            return new CollectionSourceSlot(
                () => list[index],
                value => list[index] = value);
        }

        return GetGenericListSlot(source, coordinates[0]);
    }

    private static CollectionSourceSlot GetArraySlot(
        Array array,
        IReadOnlyList<int> coordinates)
    {
        if (coordinates.Count != array.Rank)
            throw new ArgumentException(
                "Coordinate rank does not match array rank.");

        var indices = new int[array.Rank];

        for (int axis = 0; axis < indices.Length; axis++)
        {
            int coordinate = coordinates[axis];

            if (coordinate < 0 ||
                coordinate >= array.GetLength(axis))
                throw new ArgumentOutOfRangeException(
                    nameof(coordinates));

            indices[axis] =
                coordinate + array.GetLowerBound(axis);
        }

        return new CollectionSourceSlot(
            () => array.GetValue(indices),
            value => array.SetValue(value, indices));
    }

    private static CollectionSourceSlot? GetGenericListSlot(
        object source,
        int index)
    {
        var interfaces = source.GetType()
            .GetInterfaces()
            .Where(type =>
                type.IsGenericType &&
                type.GetGenericTypeDefinition() == typeof(IList<>))
            .ToArray();

        if (interfaces.Length != 1)
            return null;

        var listType = interfaces[0];

        var collectionType = typeof(ICollection<>)
            .MakeGenericType(listType.GetGenericArguments());

        var isReadOnly = collectionType
            .GetProperty(nameof(ICollection<object>.IsReadOnly))!;

        if ((bool)isReadOnly.GetValue(source)!)
            return null;

        var indexer = listType.GetProperty("Item")!;

        var arguments = new object[] { index };

        return new CollectionSourceSlot(
            () => indexer.GetValue(source, arguments),
            value => indexer.SetValue(source, value, arguments));
    }
}
