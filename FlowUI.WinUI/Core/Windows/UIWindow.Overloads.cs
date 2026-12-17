using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core.Component;

namespace FlowUI.WinUI.Core;

public sealed partial class UIWindow
{
    [OverloadResolutionPriority(7)] public T? Add<T>(T? source) where T : UIElement => RequireCompositionRoot().Add<T>(source);
    [OverloadResolutionPriority(6)] public UIElement? Add(UIElement? source) => RequireCompositionRoot().Add(source);
    [OverloadResolutionPriority(0)] public UIElement? Add(object? source) => RequireCompositionRoot().Add(source);
    [OverloadResolutionPriority(5)] public UIIndicator? Add(bool source) => RequireCompositionRoot().Add(source);
    [OverloadResolutionPriority(5)] public UIText? Add(string? source) => RequireCompositionRoot().Add(source);
    [OverloadResolutionPriority(5)] public UIText? Add(char source) => RequireCompositionRoot().Add(source);
    [OverloadResolutionPriority(5)] public UIText? Add(byte source) => RequireCompositionRoot().Add(source);
    [OverloadResolutionPriority(5)] public UIText? Add(sbyte source) => RequireCompositionRoot().Add(source);
    [OverloadResolutionPriority(5)] public UIText? Add(short source) => RequireCompositionRoot().Add(source);
    [OverloadResolutionPriority(5)] public UIText? Add(ushort source) => RequireCompositionRoot().Add(source);
    [OverloadResolutionPriority(5)] public UIText? Add(int source) => RequireCompositionRoot().Add(source);
    [OverloadResolutionPriority(5)] public UIText? Add(uint source) => RequireCompositionRoot().Add(source);
    [OverloadResolutionPriority(5)] public UIText? Add(long source) => RequireCompositionRoot().Add(source);
    [OverloadResolutionPriority(5)] public UIText? Add(ulong source) => RequireCompositionRoot().Add(source);
    [OverloadResolutionPriority(5)] public UIText? Add(nint source) => RequireCompositionRoot().Add(source);
    [OverloadResolutionPriority(5)] public UIText? Add(nuint source) => RequireCompositionRoot().Add(source);
    [OverloadResolutionPriority(5)] public UIText? Add(Half source) => RequireCompositionRoot().Add(source);
    [OverloadResolutionPriority(5)] public UIText? Add(float source) => RequireCompositionRoot().Add(source);
    [OverloadResolutionPriority(5)] public UIText? Add(double source) => RequireCompositionRoot().Add(source);
    [OverloadResolutionPriority(5)] public UIText? Add(decimal source) => RequireCompositionRoot().Add(source);
    [OverloadResolutionPriority(5)] public UIText? Add(Int128 source) => RequireCompositionRoot().Add(source);
    [OverloadResolutionPriority(5)] public UIText? Add(UInt128 source) => RequireCompositionRoot().Add(source);
    [OverloadResolutionPriority(5)] public UIText? Add(BigInteger source) => RequireCompositionRoot().Add(source);
    [OverloadResolutionPriority(5)] public UIText? Add(DateTime source) => RequireCompositionRoot().Add(source);
    [OverloadResolutionPriority(5)] public UIText? Add(DateTimeOffset source) => RequireCompositionRoot().Add(source);
    [OverloadResolutionPriority(5)] public UIText? Add(DateOnly source) => RequireCompositionRoot().Add(source);
    [OverloadResolutionPriority(5)] public UIText? Add(TimeOnly source) => RequireCompositionRoot().Add(source);
    [OverloadResolutionPriority(5)] public UIText? Add(TimeSpan source) => RequireCompositionRoot().Add(source);
    [OverloadResolutionPriority(5)] public UIText? Add(Guid source) => RequireCompositionRoot().Add(source);
    [OverloadResolutionPriority(4)] public UICollection1D<T> Add<T>(T[] source) => RequireCompositionRoot().Add<T>(source);
    [OverloadResolutionPriority(8)] public UICollection1D<T> Add<T>(ExplicitExpression<T[]> source) => RequireCompositionRoot().Add<T>(source);
    [OverloadResolutionPriority(8)] public UICollection1D<T> Add<T,R>(ExplicitExpression<T[],R> source) where R : UIElement => RequireCompositionRoot().Add<T,R>(source);
    [OverloadResolutionPriority(4)] public UICollection2D<T> Add<T>(T[,] source) => RequireCompositionRoot().Add<T>(source);
    [OverloadResolutionPriority(4)] public UICollection3D<T> Add<T>(T[,,] source) => RequireCompositionRoot().Add<T>(source);
    [OverloadResolutionPriority(8)] public UICollection2D<T> Add<T>(ExplicitExpression<T[,]> source) => RequireCompositionRoot().Add<T>(source);
    [OverloadResolutionPriority(8)] public UICollection3D<T> Add<T>(ExplicitExpression<T[,,]> source) => RequireCompositionRoot().Add<T>(source);
    [OverloadResolutionPriority(8)] public UICollection2D<T> Add<T,R>(ExplicitExpression<T[,],R> source) where R : UIElement => RequireCompositionRoot().Add<T,R>(source);
    [OverloadResolutionPriority(8)] public UICollection3D<T> Add<T,R>(ExplicitExpression<T[,,],R> source) where R : UIElement => RequireCompositionRoot().Add<T,R>(source);
    [OverloadResolutionPriority(3)] public UICollectionList<T> Add<T>(IList<T> source) => RequireCompositionRoot().Add<T>(source);
    [OverloadResolutionPriority(8)] public UICollectionList<T> Add<T>(ExplicitExpression<IList<T>> source) => RequireCompositionRoot().Add<T>(source);
    [OverloadResolutionPriority(8)] public UICollectionList<T> Add<T,R>(ExplicitExpression<IList<T>,R> source) where R : UIElement => RequireCompositionRoot().Add<T,R>(source);
    [OverloadResolutionPriority(2)] public UICollectionReadOnlyList<T> Add<T>(IReadOnlyList<T> source) => RequireCompositionRoot().Add<T>(source);
    [OverloadResolutionPriority(8)] public UICollectionReadOnlyList<T> Add<T>(ExplicitExpression<IReadOnlyList<T>> source) => RequireCompositionRoot().Add<T>(source);
    [OverloadResolutionPriority(8)] public UICollectionReadOnlyList<T> Add<T,R>(ExplicitExpression<IReadOnlyList<T>,R> source) where R : UIElement => RequireCompositionRoot().Add<T,R>(source);
    [OverloadResolutionPriority(1)] public UICollectionEnumerable<T> Add<T>(IEnumerable<T> source) => RequireCompositionRoot().Add<T>(source);
    [OverloadResolutionPriority(8)] public UICollectionEnumerable<T> Add<T>(ExplicitExpression<IEnumerable<T>> source) => RequireCompositionRoot().Add<T>(source);
    [OverloadResolutionPriority(8)] public UICollectionEnumerable<T> Add<T,R>(ExplicitExpression<IEnumerable<T>,R> source) where R : UIElement => RequireCompositionRoot().Add<T,R>(source);
    [OverloadResolutionPriority(8)] public UIElement? Add<S>(ExplicitExpression<S> source) => RequireCompositionRoot().Add<S>(source);
    [OverloadResolutionPriority(8)] public R? Add<S,R>(ExplicitExpression<S,R> source) where R : UIElement => RequireCompositionRoot().Add<S,R>(source);
    [OverloadResolutionPriority(7)] public T? Insert<T>(int index, T? source) where T : UIElement => RequireCompositionRoot().Insert<T>(index, source);
    [OverloadResolutionPriority(6)] public UIElement? Insert(int index, UIElement? source) => RequireCompositionRoot().Insert(index, source);
    [OverloadResolutionPriority(0)] public UIElement? Insert(int index, object? source) => RequireCompositionRoot().Insert(index, source);
    [OverloadResolutionPriority(5)] public UIIndicator? Insert(int index, bool source) => RequireCompositionRoot().Insert(index, source);
    [OverloadResolutionPriority(5)] public UIText? Insert(int index, string? source) => RequireCompositionRoot().Insert(index, source);
    [OverloadResolutionPriority(5)] public UIText? Insert(int index, char source) => RequireCompositionRoot().Insert(index, source);
    [OverloadResolutionPriority(5)] public UIText? Insert(int index, byte source) => RequireCompositionRoot().Insert(index, source);
    [OverloadResolutionPriority(5)] public UIText? Insert(int index, sbyte source) => RequireCompositionRoot().Insert(index, source);
    [OverloadResolutionPriority(5)] public UIText? Insert(int index, short source) => RequireCompositionRoot().Insert(index, source);
    [OverloadResolutionPriority(5)] public UIText? Insert(int index, ushort source) => RequireCompositionRoot().Insert(index, source);
    [OverloadResolutionPriority(5)] public UIText? Insert(int index, int source) => RequireCompositionRoot().Insert(index, source);
    [OverloadResolutionPriority(5)] public UIText? Insert(int index, uint source) => RequireCompositionRoot().Insert(index, source);
    [OverloadResolutionPriority(5)] public UIText? Insert(int index, long source) => RequireCompositionRoot().Insert(index, source);
    [OverloadResolutionPriority(5)] public UIText? Insert(int index, ulong source) => RequireCompositionRoot().Insert(index, source);
    [OverloadResolutionPriority(5)] public UIText? Insert(int index, nint source) => RequireCompositionRoot().Insert(index, source);
    [OverloadResolutionPriority(5)] public UIText? Insert(int index, nuint source) => RequireCompositionRoot().Insert(index, source);
    [OverloadResolutionPriority(5)] public UIText? Insert(int index, Half source) => RequireCompositionRoot().Insert(index, source);
    [OverloadResolutionPriority(5)] public UIText? Insert(int index, float source) => RequireCompositionRoot().Insert(index, source);
    [OverloadResolutionPriority(5)] public UIText? Insert(int index, double source) => RequireCompositionRoot().Insert(index, source);
    [OverloadResolutionPriority(5)] public UIText? Insert(int index, decimal source) => RequireCompositionRoot().Insert(index, source);
    [OverloadResolutionPriority(5)] public UIText? Insert(int index, Int128 source) => RequireCompositionRoot().Insert(index, source);
    [OverloadResolutionPriority(5)] public UIText? Insert(int index, UInt128 source) => RequireCompositionRoot().Insert(index, source);
    [OverloadResolutionPriority(5)] public UIText? Insert(int index, BigInteger source) => RequireCompositionRoot().Insert(index, source);
    [OverloadResolutionPriority(5)] public UIText? Insert(int index, DateTime source) => RequireCompositionRoot().Insert(index, source);
    [OverloadResolutionPriority(5)] public UIText? Insert(int index, DateTimeOffset source) => RequireCompositionRoot().Insert(index, source);
    [OverloadResolutionPriority(5)] public UIText? Insert(int index, DateOnly source) => RequireCompositionRoot().Insert(index, source);
    [OverloadResolutionPriority(5)] public UIText? Insert(int index, TimeOnly source) => RequireCompositionRoot().Insert(index, source);
    [OverloadResolutionPriority(5)] public UIText? Insert(int index, TimeSpan source) => RequireCompositionRoot().Insert(index, source);
    [OverloadResolutionPriority(5)] public UIText? Insert(int index, Guid source) => RequireCompositionRoot().Insert(index, source);
    [OverloadResolutionPriority(4)] public UICollection1D<T> Insert<T>(int index, T[] source) => RequireCompositionRoot().Insert<T>(index, source);
    [OverloadResolutionPriority(8)] public UICollection1D<T> Insert<T>(int index, ExplicitExpression<T[]> source) => RequireCompositionRoot().Insert<T>(index, source);
    [OverloadResolutionPriority(8)] public UICollection1D<T> Insert<T,R>(int index, ExplicitExpression<T[],R> source) where R : UIElement => RequireCompositionRoot().Insert<T,R>(index, source);
    [OverloadResolutionPriority(4)] public UICollection2D<T> Insert<T>(int index, T[,] source) => RequireCompositionRoot().Insert<T>(index, source);
    [OverloadResolutionPriority(4)] public UICollection3D<T> Insert<T>(int index, T[,,] source) => RequireCompositionRoot().Insert<T>(index, source);
    [OverloadResolutionPriority(8)] public UICollection2D<T> Insert<T>(int index, ExplicitExpression<T[,]> source) => RequireCompositionRoot().Insert<T>(index, source);
    [OverloadResolutionPriority(8)] public UICollection3D<T> Insert<T>(int index, ExplicitExpression<T[,,]> source) => RequireCompositionRoot().Insert<T>(index, source);
    [OverloadResolutionPriority(8)] public UICollection2D<T> Insert<T,R>(int index, ExplicitExpression<T[,],R> source) where R : UIElement => RequireCompositionRoot().Insert<T,R>(index, source);
    [OverloadResolutionPriority(8)] public UICollection3D<T> Insert<T,R>(int index, ExplicitExpression<T[,,],R> source) where R : UIElement => RequireCompositionRoot().Insert<T,R>(index, source);
    [OverloadResolutionPriority(3)] public UICollectionList<T> Insert<T>(int index, IList<T> source) => RequireCompositionRoot().Insert<T>(index, source);
    [OverloadResolutionPriority(8)] public UICollectionList<T> Insert<T>(int index, ExplicitExpression<IList<T>> source) => RequireCompositionRoot().Insert<T>(index, source);
    [OverloadResolutionPriority(8)] public UICollectionList<T> Insert<T,R>(int index, ExplicitExpression<IList<T>,R> source) where R : UIElement => RequireCompositionRoot().Insert<T,R>(index, source);
    [OverloadResolutionPriority(2)] public UICollectionReadOnlyList<T> Insert<T>(int index, IReadOnlyList<T> source) => RequireCompositionRoot().Insert<T>(index, source);
    [OverloadResolutionPriority(8)] public UICollectionReadOnlyList<T> Insert<T>(int index, ExplicitExpression<IReadOnlyList<T>> source) => RequireCompositionRoot().Insert<T>(index, source);
    [OverloadResolutionPriority(8)] public UICollectionReadOnlyList<T> Insert<T,R>(int index, ExplicitExpression<IReadOnlyList<T>,R> source) where R : UIElement => RequireCompositionRoot().Insert<T,R>(index, source);
    [OverloadResolutionPriority(1)] public UICollectionEnumerable<T> Insert<T>(int index, IEnumerable<T> source) => RequireCompositionRoot().Insert<T>(index, source);
    [OverloadResolutionPriority(8)] public UICollectionEnumerable<T> Insert<T>(int index, ExplicitExpression<IEnumerable<T>> source) => RequireCompositionRoot().Insert<T>(index, source);
    [OverloadResolutionPriority(8)] public UICollectionEnumerable<T> Insert<T,R>(int index, ExplicitExpression<IEnumerable<T>,R> source) where R : UIElement => RequireCompositionRoot().Insert<T,R>(index, source);
    [OverloadResolutionPriority(8)] public UIElement? Insert<S>(int index, ExplicitExpression<S> source) => RequireCompositionRoot().Insert<S>(index, source);
    [OverloadResolutionPriority(8)] public R? Insert<S,R>(int index, ExplicitExpression<S,R> source) where R : UIElement => RequireCompositionRoot().Insert<S,R>(index, source);

    [OverloadResolutionPriority(7)] public UIWindow With<T>(T? source) where T : UIElement { RequireCompositionRoot().Add<T>(source); return this; }
    [OverloadResolutionPriority(6)] public UIWindow With(UIElement? source) { RequireCompositionRoot().Add(source); return this; }
    [OverloadResolutionPriority(0)] public UIWindow With(object? source) { RequireCompositionRoot().Add(source); return this; }
    [OverloadResolutionPriority(5)] public UIWindow With(bool source) { RequireCompositionRoot().Add(source); return this; }
    [OverloadResolutionPriority(5)] public UIWindow With(string? source) { RequireCompositionRoot().Add(source); return this; }
    [OverloadResolutionPriority(5)] public UIWindow With(char source) { RequireCompositionRoot().Add(source); return this; }
    [OverloadResolutionPriority(5)] public UIWindow With(byte source) { RequireCompositionRoot().Add(source); return this; }
    [OverloadResolutionPriority(5)] public UIWindow With(sbyte source) { RequireCompositionRoot().Add(source); return this; }
    [OverloadResolutionPriority(5)] public UIWindow With(short source) { RequireCompositionRoot().Add(source); return this; }
    [OverloadResolutionPriority(5)] public UIWindow With(ushort source) { RequireCompositionRoot().Add(source); return this; }
    [OverloadResolutionPriority(5)] public UIWindow With(int source) { RequireCompositionRoot().Add(source); return this; }
    [OverloadResolutionPriority(5)] public UIWindow With(uint source) { RequireCompositionRoot().Add(source); return this; }
    [OverloadResolutionPriority(5)] public UIWindow With(long source) { RequireCompositionRoot().Add(source); return this; }
    [OverloadResolutionPriority(5)] public UIWindow With(ulong source) { RequireCompositionRoot().Add(source); return this; }
    [OverloadResolutionPriority(5)] public UIWindow With(nint source) { RequireCompositionRoot().Add(source); return this; }
    [OverloadResolutionPriority(5)] public UIWindow With(nuint source) { RequireCompositionRoot().Add(source); return this; }
    [OverloadResolutionPriority(5)] public UIWindow With(Half source) { RequireCompositionRoot().Add(source); return this; }
    [OverloadResolutionPriority(5)] public UIWindow With(float source) { RequireCompositionRoot().Add(source); return this; }
    [OverloadResolutionPriority(5)] public UIWindow With(double source) { RequireCompositionRoot().Add(source); return this; }
    [OverloadResolutionPriority(5)] public UIWindow With(decimal source) { RequireCompositionRoot().Add(source); return this; }
    [OverloadResolutionPriority(5)] public UIWindow With(Int128 source) { RequireCompositionRoot().Add(source); return this; }
    [OverloadResolutionPriority(5)] public UIWindow With(UInt128 source) { RequireCompositionRoot().Add(source); return this; }
    [OverloadResolutionPriority(5)] public UIWindow With(BigInteger source) { RequireCompositionRoot().Add(source); return this; }
    [OverloadResolutionPriority(5)] public UIWindow With(DateTime source) { RequireCompositionRoot().Add(source); return this; }
    [OverloadResolutionPriority(5)] public UIWindow With(DateTimeOffset source) { RequireCompositionRoot().Add(source); return this; }
    [OverloadResolutionPriority(5)] public UIWindow With(DateOnly source) { RequireCompositionRoot().Add(source); return this; }
    [OverloadResolutionPriority(5)] public UIWindow With(TimeOnly source) { RequireCompositionRoot().Add(source); return this; }
    [OverloadResolutionPriority(5)] public UIWindow With(TimeSpan source) { RequireCompositionRoot().Add(source); return this; }
    [OverloadResolutionPriority(5)] public UIWindow With(Guid source) { RequireCompositionRoot().Add(source); return this; }
    [OverloadResolutionPriority(4)] public UIWindow With<T>(T[] source) { RequireCompositionRoot().Add<T>(source); return this; }
    [OverloadResolutionPriority(8)] public UIWindow With<T>(ExplicitExpression<T[]> source) { RequireCompositionRoot().Add<T>(source); return this; }
    [OverloadResolutionPriority(8)] public UIWindow With<T,R>(ExplicitExpression<T[],R> source) where R : UIElement { RequireCompositionRoot().Add<T,R>(source); return this; }
    [OverloadResolutionPriority(4)] public UIWindow With<T>(T[,] source) { RequireCompositionRoot().Add<T>(source); return this; }
    [OverloadResolutionPriority(4)] public UIWindow With<T>(T[,,] source) { RequireCompositionRoot().Add<T>(source); return this; }
    [OverloadResolutionPriority(8)] public UIWindow With<T>(ExplicitExpression<T[,]> source) { RequireCompositionRoot().Add<T>(source); return this; }
    [OverloadResolutionPriority(8)] public UIWindow With<T>(ExplicitExpression<T[,,]> source) { RequireCompositionRoot().Add<T>(source); return this; }
    [OverloadResolutionPriority(8)] public UIWindow With<T,R>(ExplicitExpression<T[,],R> source) where R : UIElement { RequireCompositionRoot().Add<T,R>(source); return this; }
    [OverloadResolutionPriority(8)] public UIWindow With<T,R>(ExplicitExpression<T[,,],R> source) where R : UIElement { RequireCompositionRoot().Add<T,R>(source); return this; }
    [OverloadResolutionPriority(3)] public UIWindow With<T>(IList<T> source) { RequireCompositionRoot().Add<T>(source); return this; }
    [OverloadResolutionPriority(8)] public UIWindow With<T>(ExplicitExpression<IList<T>> source) { RequireCompositionRoot().Add<T>(source); return this; }
    [OverloadResolutionPriority(8)] public UIWindow With<T,R>(ExplicitExpression<IList<T>,R> source) where R : UIElement { RequireCompositionRoot().Add<T,R>(source); return this; }
    [OverloadResolutionPriority(2)] public UIWindow With<T>(IReadOnlyList<T> source) { RequireCompositionRoot().Add<T>(source); return this; }
    [OverloadResolutionPriority(8)] public UIWindow With<T>(ExplicitExpression<IReadOnlyList<T>> source) { RequireCompositionRoot().Add<T>(source); return this; }
    [OverloadResolutionPriority(8)] public UIWindow With<T,R>(ExplicitExpression<IReadOnlyList<T>,R> source) where R : UIElement { RequireCompositionRoot().Add<T,R>(source); return this; }
    [OverloadResolutionPriority(1)] public UIWindow With<T>(IEnumerable<T> source) { RequireCompositionRoot().Add<T>(source); return this; }
    [OverloadResolutionPriority(8)] public UIWindow With<T>(ExplicitExpression<IEnumerable<T>> source) { RequireCompositionRoot().Add<T>(source); return this; }
    [OverloadResolutionPriority(8)] public UIWindow With<T,R>(ExplicitExpression<IEnumerable<T>,R> source) where R : UIElement { RequireCompositionRoot().Add<T,R>(source); return this; }
    [OverloadResolutionPriority(8)] public UIWindow With<S>(ExplicitExpression<S> source) { RequireCompositionRoot().Add<S>(source); return this; }
    [OverloadResolutionPriority(8)] public UIWindow With<S,R>(ExplicitExpression<S,R> source) where R : UIElement { RequireCompositionRoot().Add<S,R>(source); return this; }
}
