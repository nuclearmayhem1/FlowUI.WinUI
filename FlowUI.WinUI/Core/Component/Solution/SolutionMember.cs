using System;
using System.Collections.Generic;

namespace FlowUI.WinUI.Core.Component.Solution;

public sealed class SolutionMember
{
    public object? Value { get; }

    public Type DeclaredType { get; }

    public Type? RuntimeType => Value?.GetType();

    public IReadOnlyList<int> Coordinates { get; }

    internal SolutionMember(
        object? value,
        Type declaredType,
        int[] coordinates)
    {
        Value = value;
        DeclaredType = declaredType;
        Coordinates = System.Array.AsReadOnly(
            (int[])coordinates.Clone());
    }
}