using System;
using System.Collections.Generic;

namespace FlowUI.WinUI.Core.Component;

public sealed partial class ExpressionParameters
{
    internal static ExpressionParameters Empty { get; } = new();
    private readonly object?[][] _values;

    internal ExpressionParameters() => _values = new object?[6][];
    private ExpressionParameters(object?[][] values, bool isAlternateCommitment)
    {
        _values = values;
        IsAlternateCommitment = isAlternateCommitment;
    }

    public bool IsAlternateCommitment { get; }

    internal ExpressionParameters WithAlternateCommitment()
        => IsAlternateCommitment ? this : new ExpressionParameters(_values, true);

    internal ExpressionParameters Add(int index, object? value)
    {
        var values = (object?[][])_values.Clone();
        var previous = values[index] ?? Array.Empty<object?>();
        if (index < 4 && previous.Length == 1 && previous[0] is IComparable comparable && value != null && previous[0]!.GetType() == value.GetType())
        {
            int comparison = comparable.CompareTo(value);
            if (index < 2 ? comparison <= 0 : comparison >= 0) return this;
            values[index] = new[] { value };
            return new ExpressionParameters(values, IsAlternateCommitment);
        }
        foreach (var existing in previous)
            if (Equals(existing, value)) return this;
        var next = new object?[previous.Length + 1];
        Array.Copy(previous, next, previous.Length);
        next[previous.Length] = value;
        values[index] = next;
        return new ExpressionParameters(values, IsAlternateCommitment);
    }

    private IReadOnlyList<object?> Get(int index) => Array.AsReadOnly(_values[index] ?? Array.Empty<object?>());
    public IReadOnlyList<object?> ValueLessThan => Get(0);
    public IReadOnlyList<object?> ValueLessThanOrEqual => Get(1);
    public IReadOnlyList<object?> ValueGreaterThan => Get(2);
    public IReadOnlyList<object?> ValueGreaterThanOrEqual => Get(3);
    public IReadOnlyList<object?> ValueEqual => Get(4);
    public IReadOnlyList<object?> ValueNotEqual => Get(5);
}
