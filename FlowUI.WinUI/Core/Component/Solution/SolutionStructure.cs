using System;
using System.Collections.Generic;

namespace FlowUI.WinUI.Core.Component.Solution;

public sealed class SolutionStructure
{
    public object? Source { get; }

    public Type DeclaredType { get; }

    public Type? RuntimeType => Source?.GetType();

    public Type MemberType { get; }

    public SolutionShape Shape { get; }

    public int Rank => Dimensions.Count;

    public IReadOnlyList<int> Dimensions { get; }

    public IReadOnlyList<SolutionMember> Members { get; }

    public bool IsCollection => Shape != SolutionShape.Singular;

    internal SolutionStructure(
        object? source,
        Type declaredType,
        Type memberType,
        SolutionShape shape,
        int[] dimensions,
        SolutionMember[] members)
    {
        Source = source;
        DeclaredType = declaredType;
        MemberType = memberType;
        Shape = shape;

        Dimensions = Array.AsReadOnly(
            (int[])dimensions.Clone());

        Members = Array.AsReadOnly(
            (SolutionMember[])members.Clone());
    }
}