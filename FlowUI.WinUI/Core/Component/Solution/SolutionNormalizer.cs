using System;
using System.Collections;
using System.Collections.Generic;

namespace FlowUI.WinUI.Core.Component.Solution;

internal static class SolutionNormalizer
{
    internal static SolutionShape Recognize(object? source)
        => source switch
        {
            UIElement => SolutionShape.Singular,
            string => SolutionShape.Singular,
            Array => SolutionShape.Array,
            IEnumerable => SolutionShape.Enumerable,
            _ => SolutionShape.Singular
        };

    internal static SolutionStructure Normalize(
        object? source,
        Type? declaredType = null)
    {
        declaredType ??= source?.GetType() ?? typeof(object);

        return Recognize(source) switch
        {
            SolutionShape.Array =>
                NormalizeArray((Array)source!, declaredType),

            SolutionShape.Enumerable =>
                NormalizeEnumerable(
                    (IEnumerable)source!, declaredType),

            _ => NormalizeSingular(source, declaredType)
        };
    }

    private static SolutionStructure NormalizeSingular(
        object? source,
        Type declaredType)
    {
        return new SolutionStructure(
            source,
            declaredType,
            declaredType,
            SolutionShape.Singular,
            Array.Empty<int>(),
            new[]
            {
                new SolutionMember(
                    source,
                    declaredType,
                    Array.Empty<int>())
            });
    }

    private static SolutionStructure NormalizeArray(
        Array source,
        Type declaredType)
    {
        int rank = source.Rank;

        var dimensions = new int[rank];
        var lowerBounds = new int[rank];
        var coordinates = new int[rank];
        var indices = new int[rank];

        for (int axis = 0; axis < rank; axis++)
        {
            dimensions[axis] = source.GetLength(axis);
            lowerBounds[axis] = source.GetLowerBound(axis);
        }

        var memberType =
            declaredType.IsArray && declaredType.GetArrayRank() == rank
                ? declaredType.GetElementType()!
                : source.GetType().GetElementType()!;

        var members = new SolutionMember[source.Length];

        for (int i = 0; i < members.Length; i++)
        {
            for (int axis = 0; axis < rank; axis++)
                indices[axis] =
                    coordinates[axis] + lowerBounds[axis];

            members[i] = new SolutionMember(
                source.GetValue(indices),
                memberType,
                coordinates);

            AdvanceCoordinates(coordinates, dimensions);
        }

        return new SolutionStructure(
            source,
            declaredType,
            memberType,
            SolutionShape.Array,
            dimensions,
            members);
    }

    private static void AdvanceCoordinates(
        int[] coordinates,
        int[] dimensions)
    {
        for (int axis = coordinates.Length - 1;
            axis >= 0;
            axis--)
        {
            coordinates[axis]++;

            if (coordinates[axis] < dimensions[axis])
                return;

            coordinates[axis] = 0;
        }
    }

    private static SolutionStructure NormalizeEnumerable(
        IEnumerable source,
        Type declaredType)
    {
        var memberType =
            FindEnumerableMemberType(declaredType)
            ?? FindEnumerableMemberType(source.GetType())
            ?? typeof(object);

        var members = new List<SolutionMember>();

        foreach (var value in source)
        {
            members.Add(new SolutionMember(
                value,
                memberType,
                new[] { members.Count }));
        }

        return new SolutionStructure(
            source,
            declaredType,
            memberType,
            SolutionShape.Enumerable,
            new[] { members.Count },
            members.ToArray());
    }

    private static Type? FindEnumerableMemberType(Type type)
    {
        if (type.IsGenericType &&
            type.GetGenericTypeDefinition() == typeof(IEnumerable<>))
        {
            return type.GetGenericArguments()[0];
        }

        Type? memberType = null;

        foreach (var implemented in type.GetInterfaces())
        {
            if (!implemented.IsGenericType ||
                implemented.GetGenericTypeDefinition()
                    != typeof(IEnumerable<>))
                continue;

            var candidate = implemented.GetGenericArguments()[0];

            if (memberType != null && memberType != candidate)
                return typeof(object);

            memberType = candidate;
        }

        return memberType;
    }
}