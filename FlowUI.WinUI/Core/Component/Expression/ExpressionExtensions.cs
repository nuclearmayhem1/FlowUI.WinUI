using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using FlowUI.WinUI.Core.Component.Field;

namespace FlowUI.WinUI.Core.Component;

public static class LiftExtensions
{
    public static LiftedExpression<T> Lift<T>(this T value)
        => ExpressionExtensions.Lift(value);

    [OverloadResolutionPriority(1)]
    public static LiftedExpression<T> Lift<T>(
        this LiftedExpression<T> expression)
        => expression;

    extension<T>(T value)
    {
        public LiftedExpression<T> L => value.Lift();
    }

    extension<T>(LiftedExpression<T> expression)
    {
        public LiftedExpression<T> L => expression;
    }
}

public static class ExpressionExtensions
{
    public static LiftedExpression<T> Lift<T>(T value)
        => new(value, ExpressionParameters.Empty, false);

    public static LiftedExpression<T> L<T>(T value)
        => value.Lift();

    [OverloadResolutionPriority(1)]
    public static LiftedExpression<T[]> Lift<T>(T[] value)
        => new(value, ExpressionParameters.Empty, false);

    [OverloadResolutionPriority(1)]
    public static LiftedExpression<T[]> L<T>(T[] value)
        => new(value, ExpressionParameters.Empty, false);

    [OverloadResolutionPriority(1)]
    public static LiftedExpression<T> Lift<T>(LiftedExpression<T> expression)
        => expression;

    [OverloadResolutionPriority(1)]
    public static LiftedExpression<T> L<T>(LiftedExpression<T> expression)
        => expression.Lift();
    public static LiftedExpression<T> Alternate<T>(this T value) => value.Lift().Alternate();
    public static LiftedExpression<T> Alt<T>(this T value) => value.Alternate();
    public static LiftedExpression<T> Alternate<T>(this LiftedExpression<T> expression) => new(expression.Value, expression.Parameters, true);
    public static LiftedExpression<T> Alt<T>(this LiftedExpression<T> expression) => expression.Alternate();
    public static LiftedExpression<T> AlternateCommitment<T>(this T value) => value.Lift().AlternateCommitment();
    public static LiftedExpression<T> AltCommit<T>(this T value) => value.AlternateCommitment();
    public static LiftedExpression<T> AlternateCommitment<T>(this LiftedExpression<T> expression)
        => new(expression.Value, expression.Parameters.WithAlternateCommitment(), expression.IsAlternate);
    public static LiftedExpression<T> AltCommit<T>(this LiftedExpression<T> expression) => expression.AlternateCommitment();
    public static LiftedExpression<T> LessThan<T>(this LiftedExpression<T> expression, T bound) => new(expression.Value, expression.Parameters.Add(0, bound), expression.IsAlternate);
    public static LiftedExpression<T> LessThanOrEqual<T>(this LiftedExpression<T> expression, T bound) => new(expression.Value, expression.Parameters.Add(1, bound), expression.IsAlternate);
    public static LiftedExpression<T> GreaterThan<T>(this LiftedExpression<T> expression, T bound) => new(expression.Value, expression.Parameters.Add(2, bound), expression.IsAlternate);
    public static LiftedExpression<T> GreaterThanOrEqual<T>(this LiftedExpression<T> expression, T bound) => new(expression.Value, expression.Parameters.Add(3, bound), expression.IsAlternate);
    public static LiftedExpression<T> EqualTo<T>(this LiftedExpression<T> expression, T bound) => new(expression.Value, expression.Parameters.Add(4, bound), expression.IsAlternate);
    public static LiftedExpression<T> NotEqualTo<T>(this LiftedExpression<T> expression, T bound) => new(expression.Value, expression.Parameters.Add(5, bound), expression.IsAlternate);

    public static LiftedExpression<T> Implementation<T>(
    this T value, FieldImplementation<T> implementation)
    => value.Lift().Implementation(implementation);

    public static LiftedExpression<T> Implementation<T>(
        this LiftedExpression<T> expression,
        FieldImplementation<T> implementation)
        => new(
            expression.Value,
            expression.Parameters.WithImplementation(implementation),
            expression.IsAlternate);

    public static LiftedExpression<T> Imp<T>(
        this T value, FieldImplementation<T> implementation)
        => value.Implementation(implementation);

    public static LiftedExpression<T> Imp<T>(
        this LiftedExpression<T> expression,
        FieldImplementation<T> implementation)
        => expression.Implementation(implementation);
}
