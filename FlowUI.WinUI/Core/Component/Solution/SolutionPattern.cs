using System;
using System.Collections.Concurrent;

namespace FlowUI.WinUI.Core.Component.Solution;

public sealed class SolutionPattern
{
    private readonly Func<SolutionStructure, bool> _matches;

    private static readonly ConcurrentDictionary<int, SolutionPattern>
        _collectionPatterns = new();

    private static readonly ConcurrentDictionary<int, SolutionPattern>
        _arrayPatterns = new();

    public SolutionPatternKind Kind { get; }
    internal Type? ExactSourceType { get; private init; }

    private static class TypedPatterns<T>
    {
        internal static readonly SolutionPattern Singular =
            new(
                SolutionPatternKind.General,
                structure =>
                    structure.Shape == SolutionShape.Singular &&
                    typeof(T).IsAssignableFrom(
                        structure.RuntimeType ?? structure.DeclaredType));

        internal static readonly SolutionPattern Exact =
            new(
                SolutionPatternKind.Concrete,
                structure =>
                    (structure.RuntimeType ?? structure.DeclaredType)
                        == typeof(T)) { ExactSourceType = typeof(T) };
    }

    public SolutionPattern(
        SolutionPatternKind kind,
        Func<SolutionStructure, bool> matches)
    {
        ArgumentNullException.ThrowIfNull(matches);

        if (kind != SolutionPatternKind.General &&
            kind != SolutionPatternKind.Concrete)
            throw new ArgumentOutOfRangeException(nameof(kind));

        Kind = kind;
        _matches = matches;
    }

    public bool Matches(SolutionStructure structure)
        => _matches(structure);

    public static SolutionPattern Singular<T>()
        => TypedPatterns<T>.Singular;

    public static SolutionPattern Collection(int rank)
    {
        if (rank < 1)
            throw new ArgumentOutOfRangeException(nameof(rank));

        return _collectionPatterns.GetOrAdd(rank, value =>
            new SolutionPattern(
                SolutionPatternKind.General,
                structure =>
                    structure.IsCollection &&
                    structure.Rank == value));
    }

    public static SolutionPattern Array(int rank)
    {
        if (rank < 1)
            throw new ArgumentOutOfRangeException(nameof(rank));

        return _arrayPatterns.GetOrAdd(rank, value =>
            new SolutionPattern(
                SolutionPatternKind.General,
                structure =>
                    structure.Shape == SolutionShape.Array &&
                    structure.Rank == value));
    }

    public static SolutionPattern Exact<T>()
        => TypedPatterns<T>.Exact;
}