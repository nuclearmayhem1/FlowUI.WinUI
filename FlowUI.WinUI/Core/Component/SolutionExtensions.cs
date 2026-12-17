using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core.Component.Solution;

namespace FlowUI.WinUI.Core.Component;

public static class SolutionExtensions
{
    private static T Associate<T>(T source, SolutionDeclaration? solution) where T : UIElement
    {
        ArgumentNullException.ThrowIfNull(source);
        source.VerifyAccess();
        if (source is UICollection collection) collection.Solution = solution;
        else source.ExplicitSolution = solution;
        return source;
    }

    private static T CheckedSource<T>(IExplicitExpression expression, T source)
    {
        _ = expression.Solution;
        return source;
    }

    private static T Clear<T>(IExplicitExpression expression, T source) => CheckedSource(expression, source);

    private static ExplicitExpression<T> Reassociate<T>(IExplicitExpression expression, T source, SolutionDeclaration solution)
    {
        _ = expression.Solution;
        return new(source, expression.SourceType, solution);
    }

    [OverloadResolutionPriority(7)] public static T SetExplicit<T>(this T source, SolutionDeclaration? solution) where T : UIElement => Associate(source, solution);
    [OverloadResolutionPriority(0)] public static ExplicitExpression<T> SetExplicit<T>(this T source, SolutionDeclaration solution, bool deferred = true) => new(source,solution);
    [OverloadResolutionPriority(6)] public static ExplicitExpression<bool,R> SetExplicit<R>(this bool source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
    [OverloadResolutionPriority(5)] public static ExplicitExpression<bool> SetExplicit(this bool source, SolutionDeclaration solution) => new(source,solution);
    [OverloadResolutionPriority(6)] public static ExplicitExpression<string,R> SetExplicit<R>(this string source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
    [OverloadResolutionPriority(5)] public static ExplicitExpression<string> SetExplicit(this string source, SolutionDeclaration solution) => new(source,solution);
    [OverloadResolutionPriority(6)] public static ExplicitExpression<char,R> SetExplicit<R>(this char source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
    [OverloadResolutionPriority(5)] public static ExplicitExpression<char> SetExplicit(this char source, SolutionDeclaration solution) => new(source,solution);
    [OverloadResolutionPriority(6)] public static ExplicitExpression<byte,R> SetExplicit<R>(this byte source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
    [OverloadResolutionPriority(5)] public static ExplicitExpression<byte> SetExplicit(this byte source, SolutionDeclaration solution) => new(source,solution);
    [OverloadResolutionPriority(6)] public static ExplicitExpression<sbyte,R> SetExplicit<R>(this sbyte source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
    [OverloadResolutionPriority(5)] public static ExplicitExpression<sbyte> SetExplicit(this sbyte source, SolutionDeclaration solution) => new(source,solution);
    [OverloadResolutionPriority(6)] public static ExplicitExpression<short,R> SetExplicit<R>(this short source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
    [OverloadResolutionPriority(5)] public static ExplicitExpression<short> SetExplicit(this short source, SolutionDeclaration solution) => new(source,solution);
    [OverloadResolutionPriority(6)] public static ExplicitExpression<ushort,R> SetExplicit<R>(this ushort source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
    [OverloadResolutionPriority(5)] public static ExplicitExpression<ushort> SetExplicit(this ushort source, SolutionDeclaration solution) => new(source,solution);
    [OverloadResolutionPriority(6)] public static ExplicitExpression<int,R> SetExplicit<R>(this int source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
    [OverloadResolutionPriority(5)] public static ExplicitExpression<int> SetExplicit(this int source, SolutionDeclaration solution) => new(source,solution);
    [OverloadResolutionPriority(6)] public static ExplicitExpression<uint,R> SetExplicit<R>(this uint source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
    [OverloadResolutionPriority(5)] public static ExplicitExpression<uint> SetExplicit(this uint source, SolutionDeclaration solution) => new(source,solution);
    [OverloadResolutionPriority(6)] public static ExplicitExpression<long,R> SetExplicit<R>(this long source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
    [OverloadResolutionPriority(5)] public static ExplicitExpression<long> SetExplicit(this long source, SolutionDeclaration solution) => new(source,solution);
    [OverloadResolutionPriority(6)] public static ExplicitExpression<ulong,R> SetExplicit<R>(this ulong source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
    [OverloadResolutionPriority(5)] public static ExplicitExpression<ulong> SetExplicit(this ulong source, SolutionDeclaration solution) => new(source,solution);
    [OverloadResolutionPriority(6)] public static ExplicitExpression<nint,R> SetExplicit<R>(this nint source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
    [OverloadResolutionPriority(5)] public static ExplicitExpression<nint> SetExplicit(this nint source, SolutionDeclaration solution) => new(source,solution);
    [OverloadResolutionPriority(6)] public static ExplicitExpression<nuint,R> SetExplicit<R>(this nuint source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
    [OverloadResolutionPriority(5)] public static ExplicitExpression<nuint> SetExplicit(this nuint source, SolutionDeclaration solution) => new(source,solution);
    [OverloadResolutionPriority(6)] public static ExplicitExpression<Half,R> SetExplicit<R>(this Half source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
    [OverloadResolutionPriority(5)] public static ExplicitExpression<Half> SetExplicit(this Half source, SolutionDeclaration solution) => new(source,solution);
    [OverloadResolutionPriority(6)] public static ExplicitExpression<float,R> SetExplicit<R>(this float source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
    [OverloadResolutionPriority(5)] public static ExplicitExpression<float> SetExplicit(this float source, SolutionDeclaration solution) => new(source,solution);
    [OverloadResolutionPriority(6)] public static ExplicitExpression<double,R> SetExplicit<R>(this double source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
    [OverloadResolutionPriority(5)] public static ExplicitExpression<double> SetExplicit(this double source, SolutionDeclaration solution) => new(source,solution);
    [OverloadResolutionPriority(6)] public static ExplicitExpression<decimal,R> SetExplicit<R>(this decimal source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
    [OverloadResolutionPriority(5)] public static ExplicitExpression<decimal> SetExplicit(this decimal source, SolutionDeclaration solution) => new(source,solution);
    [OverloadResolutionPriority(6)] public static ExplicitExpression<Int128,R> SetExplicit<R>(this Int128 source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
    [OverloadResolutionPriority(5)] public static ExplicitExpression<Int128> SetExplicit(this Int128 source, SolutionDeclaration solution) => new(source,solution);
    [OverloadResolutionPriority(6)] public static ExplicitExpression<UInt128,R> SetExplicit<R>(this UInt128 source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
    [OverloadResolutionPriority(5)] public static ExplicitExpression<UInt128> SetExplicit(this UInt128 source, SolutionDeclaration solution) => new(source,solution);
    [OverloadResolutionPriority(6)] public static ExplicitExpression<BigInteger,R> SetExplicit<R>(this BigInteger source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
    [OverloadResolutionPriority(5)] public static ExplicitExpression<BigInteger> SetExplicit(this BigInteger source, SolutionDeclaration solution) => new(source,solution);
    [OverloadResolutionPriority(6)] public static ExplicitExpression<DateTime,R> SetExplicit<R>(this DateTime source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
    [OverloadResolutionPriority(5)] public static ExplicitExpression<DateTime> SetExplicit(this DateTime source, SolutionDeclaration solution) => new(source,solution);
    [OverloadResolutionPriority(6)] public static ExplicitExpression<DateTimeOffset,R> SetExplicit<R>(this DateTimeOffset source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
    [OverloadResolutionPriority(5)] public static ExplicitExpression<DateTimeOffset> SetExplicit(this DateTimeOffset source, SolutionDeclaration solution) => new(source,solution);
    [OverloadResolutionPriority(6)] public static ExplicitExpression<DateOnly,R> SetExplicit<R>(this DateOnly source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
    [OverloadResolutionPriority(5)] public static ExplicitExpression<DateOnly> SetExplicit(this DateOnly source, SolutionDeclaration solution) => new(source,solution);
    [OverloadResolutionPriority(6)] public static ExplicitExpression<TimeOnly,R> SetExplicit<R>(this TimeOnly source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
    [OverloadResolutionPriority(5)] public static ExplicitExpression<TimeOnly> SetExplicit(this TimeOnly source, SolutionDeclaration solution) => new(source,solution);
    [OverloadResolutionPriority(6)] public static ExplicitExpression<TimeSpan,R> SetExplicit<R>(this TimeSpan source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
    [OverloadResolutionPriority(5)] public static ExplicitExpression<TimeSpan> SetExplicit(this TimeSpan source, SolutionDeclaration solution) => new(source,solution);
    [OverloadResolutionPriority(6)] public static ExplicitExpression<Guid,R> SetExplicit<R>(this Guid source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
    [OverloadResolutionPriority(5)] public static ExplicitExpression<Guid> SetExplicit(this Guid source, SolutionDeclaration solution) => new(source,solution);
    [OverloadResolutionPriority(5)] public static ExplicitExpression<T[],R> SetExplicit<T,R>(this T[] source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
    [OverloadResolutionPriority(5)] public static ExplicitExpression<T[]> SetExplicit<T>(this T[] source, SolutionDeclaration solution) => new(source,solution);
    [OverloadResolutionPriority(5)] public static ExplicitExpression<T[,],R> SetExplicit<T,R>(this T[,] source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
    [OverloadResolutionPriority(5)] public static ExplicitExpression<T[,,],R> SetExplicit<T,R>(this T[,,] source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
    [OverloadResolutionPriority(5)] public static ExplicitExpression<T[,]> SetExplicit<T>(this T[,] source, SolutionDeclaration solution) => new(source,solution);
    [OverloadResolutionPriority(5)] public static ExplicitExpression<T[,,]> SetExplicit<T>(this T[,,] source, SolutionDeclaration solution) => new(source,solution);
    [OverloadResolutionPriority(4)] public static ExplicitExpression<IList<T>,R> SetExplicit<T,R>(this IList<T> source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
    [OverloadResolutionPriority(4)] public static ExplicitExpression<IList<T>> SetExplicit<T>(this IList<T> source, SolutionDeclaration solution) => new(source,solution);
    [OverloadResolutionPriority(3)] public static ExplicitExpression<IReadOnlyList<T>,R> SetExplicit<T,R>(this IReadOnlyList<T> source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
    [OverloadResolutionPriority(3)] public static ExplicitExpression<IReadOnlyList<T>> SetExplicit<T>(this IReadOnlyList<T> source, SolutionDeclaration solution) => new(source,solution);
    [OverloadResolutionPriority(2)] public static ExplicitExpression<IEnumerable<T>,R> SetExplicit<T,R>(this IEnumerable<T> source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
    [OverloadResolutionPriority(2)] public static ExplicitExpression<IEnumerable<T>> SetExplicit<T>(this IEnumerable<T> source, SolutionDeclaration solution) => new(source,solution);
    public static T ClearExplicit<T>(this T source) where T : UIElement => Associate(source, null);
    public static S ClearExplicit<S>(this ExplicitExpression<S> source) => Clear(source, source.Source);
    public static S ClearExplicit<S,R>(this ExplicitExpression<S,R> source) where R : UIElement => Clear(source, source.Source);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<S,R2> SetExplicit<S,R,R2>(this ExplicitExpression<S,R> source, SolutionDeclaration<R2> solution) where R : UIElement where R2 : UIElement => new(CheckedSource(source, source.Source), solution);
    [OverloadResolutionPriority(8)] public static ExplicitExpression<S> SetExplicit<S,R>(this ExplicitExpression<S,R> source, SolutionDeclaration solution) where R : UIElement => Reassociate(source, source.Source, solution);
    [OverloadResolutionPriority(8)] public static ExplicitExpression<S> SetExplicit<S>(this ExplicitExpression<S> source, SolutionDeclaration solution) => Reassociate(source, source.Source, solution);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<bool,R> SetExplicit<R>(this ExplicitExpression<bool> source, SolutionDeclaration<R> solution) where R : UIElement => new(CheckedSource(source, source.Source), solution);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<string,R> SetExplicit<R>(this ExplicitExpression<string> source, SolutionDeclaration<R> solution) where R : UIElement => new(CheckedSource(source, source.Source), solution);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<char,R> SetExplicit<R>(this ExplicitExpression<char> source, SolutionDeclaration<R> solution) where R : UIElement => new(CheckedSource(source, source.Source), solution);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<byte,R> SetExplicit<R>(this ExplicitExpression<byte> source, SolutionDeclaration<R> solution) where R : UIElement => new(CheckedSource(source, source.Source), solution);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<sbyte,R> SetExplicit<R>(this ExplicitExpression<sbyte> source, SolutionDeclaration<R> solution) where R : UIElement => new(CheckedSource(source, source.Source), solution);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<short,R> SetExplicit<R>(this ExplicitExpression<short> source, SolutionDeclaration<R> solution) where R : UIElement => new(CheckedSource(source, source.Source), solution);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<ushort,R> SetExplicit<R>(this ExplicitExpression<ushort> source, SolutionDeclaration<R> solution) where R : UIElement => new(CheckedSource(source, source.Source), solution);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<int,R> SetExplicit<R>(this ExplicitExpression<int> source, SolutionDeclaration<R> solution) where R : UIElement => new(CheckedSource(source, source.Source), solution);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<uint,R> SetExplicit<R>(this ExplicitExpression<uint> source, SolutionDeclaration<R> solution) where R : UIElement => new(CheckedSource(source, source.Source), solution);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<long,R> SetExplicit<R>(this ExplicitExpression<long> source, SolutionDeclaration<R> solution) where R : UIElement => new(CheckedSource(source, source.Source), solution);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<ulong,R> SetExplicit<R>(this ExplicitExpression<ulong> source, SolutionDeclaration<R> solution) where R : UIElement => new(CheckedSource(source, source.Source), solution);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<nint,R> SetExplicit<R>(this ExplicitExpression<nint> source, SolutionDeclaration<R> solution) where R : UIElement => new(CheckedSource(source, source.Source), solution);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<nuint,R> SetExplicit<R>(this ExplicitExpression<nuint> source, SolutionDeclaration<R> solution) where R : UIElement => new(CheckedSource(source, source.Source), solution);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<Half,R> SetExplicit<R>(this ExplicitExpression<Half> source, SolutionDeclaration<R> solution) where R : UIElement => new(CheckedSource(source, source.Source), solution);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<float,R> SetExplicit<R>(this ExplicitExpression<float> source, SolutionDeclaration<R> solution) where R : UIElement => new(CheckedSource(source, source.Source), solution);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<double,R> SetExplicit<R>(this ExplicitExpression<double> source, SolutionDeclaration<R> solution) where R : UIElement => new(CheckedSource(source, source.Source), solution);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<decimal,R> SetExplicit<R>(this ExplicitExpression<decimal> source, SolutionDeclaration<R> solution) where R : UIElement => new(CheckedSource(source, source.Source), solution);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<Int128,R> SetExplicit<R>(this ExplicitExpression<Int128> source, SolutionDeclaration<R> solution) where R : UIElement => new(CheckedSource(source, source.Source), solution);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<UInt128,R> SetExplicit<R>(this ExplicitExpression<UInt128> source, SolutionDeclaration<R> solution) where R : UIElement => new(CheckedSource(source, source.Source), solution);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<BigInteger,R> SetExplicit<R>(this ExplicitExpression<BigInteger> source, SolutionDeclaration<R> solution) where R : UIElement => new(CheckedSource(source, source.Source), solution);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<DateTime,R> SetExplicit<R>(this ExplicitExpression<DateTime> source, SolutionDeclaration<R> solution) where R : UIElement => new(CheckedSource(source, source.Source), solution);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<DateTimeOffset,R> SetExplicit<R>(this ExplicitExpression<DateTimeOffset> source, SolutionDeclaration<R> solution) where R : UIElement => new(CheckedSource(source, source.Source), solution);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<DateOnly,R> SetExplicit<R>(this ExplicitExpression<DateOnly> source, SolutionDeclaration<R> solution) where R : UIElement => new(CheckedSource(source, source.Source), solution);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<TimeOnly,R> SetExplicit<R>(this ExplicitExpression<TimeOnly> source, SolutionDeclaration<R> solution) where R : UIElement => new(CheckedSource(source, source.Source), solution);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<TimeSpan,R> SetExplicit<R>(this ExplicitExpression<TimeSpan> source, SolutionDeclaration<R> solution) where R : UIElement => new(CheckedSource(source, source.Source), solution);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<Guid,R> SetExplicit<R>(this ExplicitExpression<Guid> source, SolutionDeclaration<R> solution) where R : UIElement => new(CheckedSource(source, source.Source), solution);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<T[],R> SetExplicit<T,R>(this ExplicitExpression<T[]> source, SolutionDeclaration<R> solution) where R : UIElement => new(CheckedSource(source, source.Source), solution);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<T[,],R> SetExplicit<T,R>(this ExplicitExpression<T[,]> source, SolutionDeclaration<R> solution) where R : UIElement => new(CheckedSource(source, source.Source), solution);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<T[,,],R> SetExplicit<T,R>(this ExplicitExpression<T[,,]> source, SolutionDeclaration<R> solution) where R : UIElement => new(CheckedSource(source, source.Source), solution);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<IList<T>,R> SetExplicit<T,R>(this ExplicitExpression<IList<T>> source, SolutionDeclaration<R> solution) where R : UIElement => new(CheckedSource(source, source.Source), solution);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<IReadOnlyList<T>,R> SetExplicit<T,R>(this ExplicitExpression<IReadOnlyList<T>> source, SolutionDeclaration<R> solution) where R : UIElement => new(CheckedSource(source, source.Source), solution);
    [OverloadResolutionPriority(9)] public static ExplicitExpression<IEnumerable<T>,R> SetExplicit<T,R>(this ExplicitExpression<IEnumerable<T>> source, SolutionDeclaration<R> solution) where R : UIElement => new(CheckedSource(source, source.Source), solution);
}
