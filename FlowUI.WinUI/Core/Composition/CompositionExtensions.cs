using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core.Component;

namespace FlowUI.WinUI.Core;

public static class CompositionExtensions
{
    public static UIContainer Move(
        this UIContainer source,
        UIElement element,
        UIContainer destination,
        int? index = null)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);

        source.Children.Transfer(
            element, destination.Children, index);

        return source;
    }

    [OverloadResolutionPriority(7)] public static C With<C,T>(this C container, T? source) where C : UIContainer where T : UIElement { container.Add(source); return container; }
    [OverloadResolutionPriority(6)] public static C With<C>(this C container, UIElement? source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(0)] public static C With<C>(this C container, object? source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(5)] public static C With<C>(this C container, bool source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(5)] public static C With<C>(this C container, string? source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(5)] public static C With<C>(this C container, char source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(5)] public static C With<C>(this C container, byte source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(5)] public static C With<C>(this C container, sbyte source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(5)] public static C With<C>(this C container, short source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(5)] public static C With<C>(this C container, ushort source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(5)] public static C With<C>(this C container, int source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(5)] public static C With<C>(this C container, uint source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(5)] public static C With<C>(this C container, long source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(5)] public static C With<C>(this C container, ulong source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(5)] public static C With<C>(this C container, nint source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(5)] public static C With<C>(this C container, nuint source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(5)] public static C With<C>(this C container, Half source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(5)] public static C With<C>(this C container, float source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(5)] public static C With<C>(this C container, double source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(5)] public static C With<C>(this C container, decimal source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(5)] public static C With<C>(this C container, Int128 source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(5)] public static C With<C>(this C container, UInt128 source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(5)] public static C With<C>(this C container, BigInteger source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(5)] public static C With<C>(this C container, DateTime source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(5)] public static C With<C>(this C container, DateTimeOffset source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(5)] public static C With<C>(this C container, DateOnly source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(5)] public static C With<C>(this C container, TimeOnly source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(5)] public static C With<C>(this C container, TimeSpan source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(5)] public static C With<C>(this C container, Guid source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(4)] public static C With<C,T>(this C container, T[] source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(8)] public static C With<C,T>(this C container, ExplicitExpression<T[]> source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(8)] public static C With<C,T,R>(this C container, ExplicitExpression<T[],R> source) where C : UIContainer where R : UIElement { container.Add(source); return container; }
    [OverloadResolutionPriority(4)] public static C With<C,T>(this C container, T[,] source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(4)] public static C With<C,T>(this C container, T[,,] source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(8)] public static C With<C,T>(this C container, ExplicitExpression<T[,]> source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(8)] public static C With<C,T>(this C container, ExplicitExpression<T[,,]> source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(8)] public static C With<C,T,R>(this C container, ExplicitExpression<T[,],R> source) where C : UIContainer where R : UIElement { container.Add(source); return container; }
    [OverloadResolutionPriority(8)] public static C With<C,T,R>(this C container, ExplicitExpression<T[,,],R> source) where C : UIContainer where R : UIElement { container.Add(source); return container; }
    [OverloadResolutionPriority(3)] public static C With<C,T>(this C container, IList<T> source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(8)] public static C With<C,T>(this C container, ExplicitExpression<IList<T>> source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(8)] public static C With<C,T,R>(this C container, ExplicitExpression<IList<T>,R> source) where C : UIContainer where R : UIElement { container.Add(source); return container; }
    [OverloadResolutionPriority(2)] public static C With<C,T>(this C container, IReadOnlyList<T> source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(8)] public static C With<C,T>(this C container, ExplicitExpression<IReadOnlyList<T>> source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(8)] public static C With<C,T,R>(this C container, ExplicitExpression<IReadOnlyList<T>,R> source) where C : UIContainer where R : UIElement { container.Add(source); return container; }
    [OverloadResolutionPriority(1)] public static C With<C,T>(this C container, IEnumerable<T> source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(8)] public static C With<C,T>(this C container, ExplicitExpression<IEnumerable<T>> source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(8)] public static C With<C,T,R>(this C container, ExplicitExpression<IEnumerable<T>,R> source) where C : UIContainer where R : UIElement { container.Add(source); return container; }
    [OverloadResolutionPriority(8)] public static C With<C,S>(this C container, ExplicitExpression<S> source) where C : UIContainer { container.Add(source); return container; }
    [OverloadResolutionPriority(8)] public static C With<C,S,R>(this C container, ExplicitExpression<S,R> source) where C : UIContainer where R : UIElement { container.Add(source); return container; }

    private static UIContainer RequireFinishParent(UIContainer container)
    {
        ArgumentNullException.ThrowIfNull(container);
        container.VerifyAccess();
        return container.Parent ?? throw new LogicalContractException(
            "Cannot finish composition without a public logical parent.");
    }

    [OverloadResolutionPriority(7)] public static UIContainer Finish<C,T>(this C container, T? source) where C : UIContainer where T : UIElement { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(6)] public static UIContainer Finish<C>(this C container, UIElement? source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(0)] public static UIContainer Finish<C>(this C container, object? source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, bool source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, string? source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, char source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, byte source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, sbyte source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, short source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, ushort source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, int source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, uint source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, long source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, ulong source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, nint source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, nuint source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, Half source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, float source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, double source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, decimal source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, Int128 source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, UInt128 source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, BigInteger source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, DateTime source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, DateTimeOffset source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, DateOnly source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, TimeOnly source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, TimeSpan source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, Guid source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(4)] public static UIContainer Finish<C,T>(this C container, T[] source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(8)] public static UIContainer Finish<C,T>(this C container, ExplicitExpression<T[]> source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(8)] public static UIContainer Finish<C,T,R>(this C container, ExplicitExpression<T[],R> source) where C : UIContainer where R : UIElement { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(4)] public static UIContainer Finish<C,T>(this C container, T[,] source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(4)] public static UIContainer Finish<C,T>(this C container, T[,,] source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(8)] public static UIContainer Finish<C,T>(this C container, ExplicitExpression<T[,]> source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(8)] public static UIContainer Finish<C,T>(this C container, ExplicitExpression<T[,,]> source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(8)] public static UIContainer Finish<C,T,R>(this C container, ExplicitExpression<T[,],R> source) where C : UIContainer where R : UIElement { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(8)] public static UIContainer Finish<C,T,R>(this C container, ExplicitExpression<T[,,],R> source) where C : UIContainer where R : UIElement { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(3)] public static UIContainer Finish<C,T>(this C container, IList<T> source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(8)] public static UIContainer Finish<C,T>(this C container, ExplicitExpression<IList<T>> source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(8)] public static UIContainer Finish<C,T,R>(this C container, ExplicitExpression<IList<T>,R> source) where C : UIContainer where R : UIElement { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(2)] public static UIContainer Finish<C,T>(this C container, IReadOnlyList<T> source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(8)] public static UIContainer Finish<C,T>(this C container, ExplicitExpression<IReadOnlyList<T>> source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(8)] public static UIContainer Finish<C,T,R>(this C container, ExplicitExpression<IReadOnlyList<T>,R> source) where C : UIContainer where R : UIElement { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(1)] public static UIContainer Finish<C,T>(this C container, IEnumerable<T> source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(8)] public static UIContainer Finish<C,T>(this C container, ExplicitExpression<IEnumerable<T>> source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(8)] public static UIContainer Finish<C,T,R>(this C container, ExplicitExpression<IEnumerable<T>,R> source) where C : UIContainer where R : UIElement { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(8)] public static UIContainer Finish<C,S>(this C container, ExplicitExpression<S> source) where C : UIContainer { var parent = RequireFinishParent(container); container.Add(source); return parent; }
    [OverloadResolutionPriority(8)] public static UIContainer Finish<C,S,R>(this C container, ExplicitExpression<S,R> source) where C : UIContainer where R : UIElement { var parent = RequireFinishParent(container); container.Add(source); return parent; }
}
