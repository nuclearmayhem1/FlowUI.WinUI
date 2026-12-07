using System;
using System.Collections.Generic;

namespace FlowUI.WinUI.Core.Component;

internal interface ILiftedExpression
{
    object? Value { get; }
    Type ValueType { get; }
    ExpressionParameters Parameters { get; }
    bool IsAlternate { get; }
}

public sealed class LiftedExpression<T> : ILiftedExpression
{
    public T Value { get; }
    object? ILiftedExpression.Value => Value;
    Type ILiftedExpression.ValueType => typeof(T);
    public ExpressionParameters Parameters { get; }
    public bool IsAlternate { get; }

    internal LiftedExpression(T value, ExpressionParameters parameters, bool isAlternate)
    {
        Value = value;
        Parameters = parameters;
        IsAlternate = isAlternate;
    }

    public static LiftedExpression<T> operator !(LiftedExpression<T> expression) => expression.AlternateCommitment();
    public static LiftedExpression<T> operator ~(LiftedExpression<T> expression) => expression.Alternate();
    public static LiftedExpression<T> operator <(LiftedExpression<T> expression, T bound) => expression.LessThan(bound);
    public static LiftedExpression<T> operator <(T bound, LiftedExpression<T> expression) => expression.GreaterThan(bound);
    public static LiftedExpression<T> operator <=(LiftedExpression<T> expression, T bound) => expression.LessThanOrEqual(bound);
    public static LiftedExpression<T> operator <=(T bound, LiftedExpression<T> expression) => expression.GreaterThanOrEqual(bound);
    public static LiftedExpression<T> operator >(LiftedExpression<T> expression, T bound) => expression.GreaterThan(bound);
    public static LiftedExpression<T> operator >(T bound, LiftedExpression<T> expression) => expression.LessThan(bound);
    public static LiftedExpression<T> operator >=(LiftedExpression<T> expression, T bound) => expression.GreaterThanOrEqual(bound);
    public static LiftedExpression<T> operator >=(T bound, LiftedExpression<T> expression) => expression.LessThanOrEqual(bound);
    public static LiftedExpression<T> operator ==(LiftedExpression<T> expression, T bound) => expression.EqualTo(bound);
    public static LiftedExpression<T> operator ==(T bound, LiftedExpression<T> expression) => expression.EqualTo(bound);
    public static LiftedExpression<T> operator !=(LiftedExpression<T> expression, T bound) => expression.NotEqualTo(bound);
    public static LiftedExpression<T> operator !=(T bound, LiftedExpression<T> expression) => expression.NotEqualTo(bound);

    public override bool Equals(object? obj) => ReferenceEquals(this, obj);
    public override int GetHashCode() => base.GetHashCode();
}
