using System;
using FlowUI.WinUI.Core.Component.Solution;

namespace FlowUI.WinUI.Core.Component;

internal interface IExplicitExpression
{
    object? Source { get; }
    Type SourceType { get; }
    SolutionDeclaration Solution { get; }
}

public readonly struct ExplicitExpression<TSource> : IExplicitExpression
{
    private readonly SolutionDeclaration? _solution;
    private readonly Type? _sourceType;
    public TSource Source { get; }
    public SolutionDeclaration Solution => _solution ?? throw new LogicalContractException("An explicit expression has no solution declaration.");
    object? IExplicitExpression.Source => Source;
    Type IExplicitExpression.SourceType => _sourceType ?? typeof(TSource);

    internal ExplicitExpression(TSource source, SolutionDeclaration solution)
    {
        ArgumentNullException.ThrowIfNull(solution);
        _sourceType = typeof(TSource);
        if (typeof(TSource) == typeof(object) && source is IExplicitExpression expression)
        {
            _ = expression.Solution;
            _sourceType = expression.SourceType;
            source = (TSource)expression.Source!;
        }
        Source = source;
        _solution = solution;
    }

    internal ExplicitExpression(TSource source, Type sourceType, SolutionDeclaration solution)
    {
        ArgumentNullException.ThrowIfNull(solution);
        Source = source;
        _sourceType = sourceType;
        _solution = solution;
    }
}

public readonly struct ExplicitExpression<TSource, TResult> : IExplicitExpression where TResult : UIElement
{
    private readonly SolutionDeclaration<TResult>? _solution;
    public TSource Source { get; }
    public SolutionDeclaration<TResult> Solution => _solution ?? throw new LogicalContractException("An explicit expression has no solution declaration.");
    object? IExplicitExpression.Source => Source;
    Type IExplicitExpression.SourceType => typeof(TSource);
    SolutionDeclaration IExplicitExpression.Solution => Solution;

    internal ExplicitExpression(TSource source, SolutionDeclaration<TResult> solution)
    {
        ArgumentNullException.ThrowIfNull(solution);
        Source = source;
        _solution = solution;
    }
}
