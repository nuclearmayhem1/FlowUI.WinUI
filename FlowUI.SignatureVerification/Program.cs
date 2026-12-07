using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Dynamic;

class UIElement : DynamicObject { }
class UIText : UIElement {}
class UIIndicator : UIElement {}
class UIError : UIElement {}
class SolutionDeclaration {}
class SolutionDeclaration<R> : SolutionDeclaration where R : UIElement {}
class SolutionDeclaration<S,R> : SolutionDeclaration<R> where R : UIElement {}
readonly record struct ExplicitExpression<S>(S Source, SolutionDeclaration Solution);
readonly record struct ExplicitExpression<S,R>(S Source, SolutionDeclaration<R> Solution) where R : UIElement;
class UICollection : UIElement, IEnumerable { public IEnumerator GetEnumerator() => Array.Empty<object>().GetEnumerator(); }
class UICollection1D<T> : UICollection {}
class UICollection2D<T> : UICollection {}
class UICollectionList<T> : UICollection {}
class UICollectionReadOnlyList<T> : UICollection {}
class UICollectionEnumerable<T> : UICollection {}
class UIContainer : UIElement, IEnumerable {
public IEnumerator GetEnumerator() => Array.Empty<object>().GetEnumerator();
public string Last = "";
private R Hit<R>(string name) { Last = name; return default!; }

    public override bool TryInvokeMember(
    InvokeMemberBinder binder,
    object?[]? args,
    out object? result)
    {
        if (binder.Name == nameof(Add) &&
            args is { Length: 1 } &&
            args[0] is IList<int> list)
        {
            result = Add(list);
            return true;
        }

        return base.TryInvokeMember(binder, args, out result);
    }

    [OverloadResolutionPriority(7)] public T? Add<T>(T? source) where T : UIElement => Hit<T?>("component");
[OverloadResolutionPriority(6)] public UIElement Add(UIElement? source)  => Hit<UIElement>("base");
[OverloadResolutionPriority(0)] public UIElement? Add(object? source)  => Hit<UIElement?>("object");
[OverloadResolutionPriority(5)] public UIIndicator? Add(bool source)  => Hit<UIIndicator?>("bool");
[OverloadResolutionPriority(5)] public UIText? Add(string? source)  => Hit<UIText?>("string");
[OverloadResolutionPriority(5)] public UIText? Add(char source)  => Hit<UIText?>("char");
[OverloadResolutionPriority(5)] public UIText? Add(byte source)  => Hit<UIText?>("byte");
[OverloadResolutionPriority(5)] public UIText? Add(sbyte source)  => Hit<UIText?>("sbyte");
[OverloadResolutionPriority(5)] public UIText? Add(short source)  => Hit<UIText?>("short");
[OverloadResolutionPriority(5)] public UIText? Add(ushort source)  => Hit<UIText?>("ushort");
[OverloadResolutionPriority(5)] public UIText? Add(int source)  => Hit<UIText?>("int");
[OverloadResolutionPriority(5)] public UIText? Add(uint source)  => Hit<UIText?>("uint");
[OverloadResolutionPriority(5)] public UIText? Add(long source)  => Hit<UIText?>("long");
[OverloadResolutionPriority(5)] public UIText? Add(ulong source)  => Hit<UIText?>("ulong");
[OverloadResolutionPriority(5)] public UIText? Add(nint source)  => Hit<UIText?>("nint");
[OverloadResolutionPriority(5)] public UIText? Add(nuint source)  => Hit<UIText?>("nuint");
[OverloadResolutionPriority(5)] public UIText? Add(Half source)  => Hit<UIText?>("Half");
[OverloadResolutionPriority(5)] public UIText? Add(float source)  => Hit<UIText?>("float");
[OverloadResolutionPriority(5)] public UIText? Add(double source)  => Hit<UIText?>("double");
[OverloadResolutionPriority(5)] public UIText? Add(decimal source)  => Hit<UIText?>("decimal");
[OverloadResolutionPriority(5)] public UIText? Add(Int128 source)  => Hit<UIText?>("Int128");
[OverloadResolutionPriority(5)] public UIText? Add(UInt128 source)  => Hit<UIText?>("UInt128");
[OverloadResolutionPriority(5)] public UIText? Add(BigInteger source)  => Hit<UIText?>("BigInteger");
[OverloadResolutionPriority(5)] public UIText? Add(DateTime source)  => Hit<UIText?>("DateTime");
[OverloadResolutionPriority(5)] public UIText? Add(DateTimeOffset source)  => Hit<UIText?>("DateTimeOffset");
[OverloadResolutionPriority(5)] public UIText? Add(DateOnly source)  => Hit<UIText?>("DateOnly");
[OverloadResolutionPriority(5)] public UIText? Add(TimeOnly source)  => Hit<UIText?>("TimeOnly");
[OverloadResolutionPriority(5)] public UIText? Add(TimeSpan source)  => Hit<UIText?>("TimeSpan");
[OverloadResolutionPriority(5)] public UIText? Add(Guid source)  => Hit<UIText?>("Guid");
[OverloadResolutionPriority(4)] public UICollection1D<T> Add<T>(T[] source)  => Hit<UICollection1D<T>>("UICollection1D");
[OverloadResolutionPriority(8)] public UICollection1D<T> Add<T>(ExplicitExpression<T[]> source)  => Hit<UICollection1D<T>>("UICollection1D explicit");
[OverloadResolutionPriority(8)] public UICollection1D<T> Add<T,R>(ExplicitExpression<T[],R> source) where R : UIElement => Hit<UICollection1D<T>>("UICollection1D explicit");
[OverloadResolutionPriority(4)] public UICollection2D<T> Add<T>(T[,] source)  => Hit<UICollection2D<T>>("UICollection2D");
[OverloadResolutionPriority(8)] public UICollection2D<T> Add<T>(ExplicitExpression<T[,]> source)  => Hit<UICollection2D<T>>("UICollection2D explicit");
[OverloadResolutionPriority(8)] public UICollection2D<T> Add<T,R>(ExplicitExpression<T[,],R> source) where R : UIElement => Hit<UICollection2D<T>>("UICollection2D explicit");
[OverloadResolutionPriority(3)] public UICollectionList<T> Add<T>(IList<T> source)  => Hit<UICollectionList<T>>("UICollectionList");
[OverloadResolutionPriority(8)] public UICollectionList<T> Add<T>(ExplicitExpression<IList<T>> source)  => Hit<UICollectionList<T>>("UICollectionList explicit");
[OverloadResolutionPriority(8)] public UICollectionList<T> Add<T,R>(ExplicitExpression<IList<T>,R> source) where R : UIElement => Hit<UICollectionList<T>>("UICollectionList explicit");
[OverloadResolutionPriority(2)] public UICollectionReadOnlyList<T> Add<T>(IReadOnlyList<T> source)  => Hit<UICollectionReadOnlyList<T>>("UICollectionReadOnlyList");
[OverloadResolutionPriority(8)] public UICollectionReadOnlyList<T> Add<T>(ExplicitExpression<IReadOnlyList<T>> source)  => Hit<UICollectionReadOnlyList<T>>("UICollectionReadOnlyList explicit");
[OverloadResolutionPriority(8)] public UICollectionReadOnlyList<T> Add<T,R>(ExplicitExpression<IReadOnlyList<T>,R> source) where R : UIElement => Hit<UICollectionReadOnlyList<T>>("UICollectionReadOnlyList explicit");
[OverloadResolutionPriority(1)] public UICollectionEnumerable<T> Add<T>(IEnumerable<T> source)  => Hit<UICollectionEnumerable<T>>("UICollectionEnumerable");
[OverloadResolutionPriority(8)] public UICollectionEnumerable<T> Add<T>(ExplicitExpression<IEnumerable<T>> source)  => Hit<UICollectionEnumerable<T>>("UICollectionEnumerable explicit");
[OverloadResolutionPriority(8)] public UICollectionEnumerable<T> Add<T,R>(ExplicitExpression<IEnumerable<T>,R> source) where R : UIElement => Hit<UICollectionEnumerable<T>>("UICollectionEnumerable explicit");
[OverloadResolutionPriority(8)] public UIElement? Add<S>(ExplicitExpression<S> source)  => Hit<UIElement?>("explicit general");
[OverloadResolutionPriority(8)] public R? Add<S,R>(ExplicitExpression<S,R> source) where R : UIElement => Hit<R?>("explicit typed");
[OverloadResolutionPriority(7)] public T? Insert<T>(int index, T? source) where T : UIElement => Hit<T?>("component");
[OverloadResolutionPriority(6)] public UIElement Insert(int index, UIElement? source)  => Hit<UIElement>("base");
[OverloadResolutionPriority(0)] public UIElement? Insert(int index, object? source)  => Hit<UIElement?>("object");
[OverloadResolutionPriority(5)] public UIIndicator? Insert(int index, bool source)  => Hit<UIIndicator?>("bool");
[OverloadResolutionPriority(5)] public UIText? Insert(int index, string? source)  => Hit<UIText?>("string");
[OverloadResolutionPriority(5)] public UIText? Insert(int index, char source)  => Hit<UIText?>("char");
[OverloadResolutionPriority(5)] public UIText? Insert(int index, byte source)  => Hit<UIText?>("byte");
[OverloadResolutionPriority(5)] public UIText? Insert(int index, sbyte source)  => Hit<UIText?>("sbyte");
[OverloadResolutionPriority(5)] public UIText? Insert(int index, short source)  => Hit<UIText?>("short");
[OverloadResolutionPriority(5)] public UIText? Insert(int index, ushort source)  => Hit<UIText?>("ushort");
[OverloadResolutionPriority(5)] public UIText? Insert(int index, int source)  => Hit<UIText?>("int");
[OverloadResolutionPriority(5)] public UIText? Insert(int index, uint source)  => Hit<UIText?>("uint");
[OverloadResolutionPriority(5)] public UIText? Insert(int index, long source)  => Hit<UIText?>("long");
[OverloadResolutionPriority(5)] public UIText? Insert(int index, ulong source)  => Hit<UIText?>("ulong");
[OverloadResolutionPriority(5)] public UIText? Insert(int index, nint source)  => Hit<UIText?>("nint");
[OverloadResolutionPriority(5)] public UIText? Insert(int index, nuint source)  => Hit<UIText?>("nuint");
[OverloadResolutionPriority(5)] public UIText? Insert(int index, Half source)  => Hit<UIText?>("Half");
[OverloadResolutionPriority(5)] public UIText? Insert(int index, float source)  => Hit<UIText?>("float");
[OverloadResolutionPriority(5)] public UIText? Insert(int index, double source)  => Hit<UIText?>("double");
[OverloadResolutionPriority(5)] public UIText? Insert(int index, decimal source)  => Hit<UIText?>("decimal");
[OverloadResolutionPriority(5)] public UIText? Insert(int index, Int128 source)  => Hit<UIText?>("Int128");
[OverloadResolutionPriority(5)] public UIText? Insert(int index, UInt128 source)  => Hit<UIText?>("UInt128");
[OverloadResolutionPriority(5)] public UIText? Insert(int index, BigInteger source)  => Hit<UIText?>("BigInteger");
[OverloadResolutionPriority(5)] public UIText? Insert(int index, DateTime source)  => Hit<UIText?>("DateTime");
[OverloadResolutionPriority(5)] public UIText? Insert(int index, DateTimeOffset source)  => Hit<UIText?>("DateTimeOffset");
[OverloadResolutionPriority(5)] public UIText? Insert(int index, DateOnly source)  => Hit<UIText?>("DateOnly");
[OverloadResolutionPriority(5)] public UIText? Insert(int index, TimeOnly source)  => Hit<UIText?>("TimeOnly");
[OverloadResolutionPriority(5)] public UIText? Insert(int index, TimeSpan source)  => Hit<UIText?>("TimeSpan");
[OverloadResolutionPriority(5)] public UIText? Insert(int index, Guid source)  => Hit<UIText?>("Guid");
[OverloadResolutionPriority(4)] public UICollection1D<T> Insert<T>(int index, T[] source)  => Hit<UICollection1D<T>>("UICollection1D");
[OverloadResolutionPriority(8)] public UICollection1D<T> Insert<T>(int index, ExplicitExpression<T[]> source)  => Hit<UICollection1D<T>>("UICollection1D explicit");
[OverloadResolutionPriority(8)] public UICollection1D<T> Insert<T,R>(int index, ExplicitExpression<T[],R> source) where R : UIElement => Hit<UICollection1D<T>>("UICollection1D explicit");
[OverloadResolutionPriority(4)] public UICollection2D<T> Insert<T>(int index, T[,] source)  => Hit<UICollection2D<T>>("UICollection2D");
[OverloadResolutionPriority(8)] public UICollection2D<T> Insert<T>(int index, ExplicitExpression<T[,]> source)  => Hit<UICollection2D<T>>("UICollection2D explicit");
[OverloadResolutionPriority(8)] public UICollection2D<T> Insert<T,R>(int index, ExplicitExpression<T[,],R> source) where R : UIElement => Hit<UICollection2D<T>>("UICollection2D explicit");
[OverloadResolutionPriority(3)] public UICollectionList<T> Insert<T>(int index, IList<T> source)  => Hit<UICollectionList<T>>("UICollectionList");
[OverloadResolutionPriority(8)] public UICollectionList<T> Insert<T>(int index, ExplicitExpression<IList<T>> source)  => Hit<UICollectionList<T>>("UICollectionList explicit");
[OverloadResolutionPriority(8)] public UICollectionList<T> Insert<T,R>(int index, ExplicitExpression<IList<T>,R> source) where R : UIElement => Hit<UICollectionList<T>>("UICollectionList explicit");
[OverloadResolutionPriority(2)] public UICollectionReadOnlyList<T> Insert<T>(int index, IReadOnlyList<T> source)  => Hit<UICollectionReadOnlyList<T>>("UICollectionReadOnlyList");
[OverloadResolutionPriority(8)] public UICollectionReadOnlyList<T> Insert<T>(int index, ExplicitExpression<IReadOnlyList<T>> source)  => Hit<UICollectionReadOnlyList<T>>("UICollectionReadOnlyList explicit");
[OverloadResolutionPriority(8)] public UICollectionReadOnlyList<T> Insert<T,R>(int index, ExplicitExpression<IReadOnlyList<T>,R> source) where R : UIElement => Hit<UICollectionReadOnlyList<T>>("UICollectionReadOnlyList explicit");
[OverloadResolutionPriority(1)] public UICollectionEnumerable<T> Insert<T>(int index, IEnumerable<T> source)  => Hit<UICollectionEnumerable<T>>("UICollectionEnumerable");
[OverloadResolutionPriority(8)] public UICollectionEnumerable<T> Insert<T>(int index, ExplicitExpression<IEnumerable<T>> source)  => Hit<UICollectionEnumerable<T>>("UICollectionEnumerable explicit");
[OverloadResolutionPriority(8)] public UICollectionEnumerable<T> Insert<T,R>(int index, ExplicitExpression<IEnumerable<T>,R> source) where R : UIElement => Hit<UICollectionEnumerable<T>>("UICollectionEnumerable explicit");
[OverloadResolutionPriority(8)] public UIElement? Insert<S>(int index, ExplicitExpression<S> source)  => Hit<UIElement?>("explicit general");
[OverloadResolutionPriority(8)] public R? Insert<S,R>(int index, ExplicitExpression<S,R> source) where R : UIElement => Hit<R?>("explicit typed");
}
class UIStack : UIContainer {}
static class Extensions {
[OverloadResolutionPriority(7)] public static T SetExplicit<T>(this T source, SolutionDeclaration? solution) where T : UIElement => source;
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
[OverloadResolutionPriority(5)] public static ExplicitExpression<T[,]> SetExplicit<T>(this T[,] source, SolutionDeclaration solution) => new(source,solution);
[OverloadResolutionPriority(4)] public static ExplicitExpression<IList<T>,R> SetExplicit<T,R>(this IList<T> source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
[OverloadResolutionPriority(4)] public static ExplicitExpression<IList<T>> SetExplicit<T>(this IList<T> source, SolutionDeclaration solution) => new(source,solution);
[OverloadResolutionPriority(3)] public static ExplicitExpression<IReadOnlyList<T>,R> SetExplicit<T,R>(this IReadOnlyList<T> source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
[OverloadResolutionPriority(3)] public static ExplicitExpression<IReadOnlyList<T>> SetExplicit<T>(this IReadOnlyList<T> source, SolutionDeclaration solution) => new(source,solution);
[OverloadResolutionPriority(2)] public static ExplicitExpression<IEnumerable<T>,R> SetExplicit<T,R>(this IEnumerable<T> source, SolutionDeclaration<R> solution) where R : UIElement => new(source,solution);
[OverloadResolutionPriority(2)] public static ExplicitExpression<IEnumerable<T>> SetExplicit<T>(this IEnumerable<T> source, SolutionDeclaration solution) => new(source,solution);
public static T ClearExplicit<T>(this T source) where T : UIElement => source;
public static S ClearExplicit<S>(this ExplicitExpression<S> source) => source.Source;
public static S ClearExplicit<S,R>(this ExplicitExpression<S,R> source) where R : UIElement => source.Source;
[OverloadResolutionPriority(9)] public static ExplicitExpression<S,R2> SetExplicit<S,R,R2>(this ExplicitExpression<S,R> source, SolutionDeclaration<R2> solution) where R : UIElement where R2 : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(8)] public static ExplicitExpression<S> SetExplicit<S,R>(this ExplicitExpression<S,R> source, SolutionDeclaration solution) where R : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(8)] public static ExplicitExpression<S> SetExplicit<S>(this ExplicitExpression<S> source, SolutionDeclaration solution) => new(source.Source,solution);
[OverloadResolutionPriority(9)] public static ExplicitExpression<bool,R> SetExplicit<R>(this ExplicitExpression<bool> source, SolutionDeclaration<R> solution) where R : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(9)] public static ExplicitExpression<string,R> SetExplicit<R>(this ExplicitExpression<string> source, SolutionDeclaration<R> solution) where R : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(9)] public static ExplicitExpression<char,R> SetExplicit<R>(this ExplicitExpression<char> source, SolutionDeclaration<R> solution) where R : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(9)] public static ExplicitExpression<byte,R> SetExplicit<R>(this ExplicitExpression<byte> source, SolutionDeclaration<R> solution) where R : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(9)] public static ExplicitExpression<sbyte,R> SetExplicit<R>(this ExplicitExpression<sbyte> source, SolutionDeclaration<R> solution) where R : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(9)] public static ExplicitExpression<short,R> SetExplicit<R>(this ExplicitExpression<short> source, SolutionDeclaration<R> solution) where R : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(9)] public static ExplicitExpression<ushort,R> SetExplicit<R>(this ExplicitExpression<ushort> source, SolutionDeclaration<R> solution) where R : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(9)] public static ExplicitExpression<int,R> SetExplicit<R>(this ExplicitExpression<int> source, SolutionDeclaration<R> solution) where R : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(9)] public static ExplicitExpression<uint,R> SetExplicit<R>(this ExplicitExpression<uint> source, SolutionDeclaration<R> solution) where R : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(9)] public static ExplicitExpression<long,R> SetExplicit<R>(this ExplicitExpression<long> source, SolutionDeclaration<R> solution) where R : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(9)] public static ExplicitExpression<ulong,R> SetExplicit<R>(this ExplicitExpression<ulong> source, SolutionDeclaration<R> solution) where R : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(9)] public static ExplicitExpression<nint,R> SetExplicit<R>(this ExplicitExpression<nint> source, SolutionDeclaration<R> solution) where R : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(9)] public static ExplicitExpression<nuint,R> SetExplicit<R>(this ExplicitExpression<nuint> source, SolutionDeclaration<R> solution) where R : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(9)] public static ExplicitExpression<Half,R> SetExplicit<R>(this ExplicitExpression<Half> source, SolutionDeclaration<R> solution) where R : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(9)] public static ExplicitExpression<float,R> SetExplicit<R>(this ExplicitExpression<float> source, SolutionDeclaration<R> solution) where R : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(9)] public static ExplicitExpression<double,R> SetExplicit<R>(this ExplicitExpression<double> source, SolutionDeclaration<R> solution) where R : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(9)] public static ExplicitExpression<decimal,R> SetExplicit<R>(this ExplicitExpression<decimal> source, SolutionDeclaration<R> solution) where R : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(9)] public static ExplicitExpression<Int128,R> SetExplicit<R>(this ExplicitExpression<Int128> source, SolutionDeclaration<R> solution) where R : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(9)] public static ExplicitExpression<UInt128,R> SetExplicit<R>(this ExplicitExpression<UInt128> source, SolutionDeclaration<R> solution) where R : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(9)] public static ExplicitExpression<BigInteger,R> SetExplicit<R>(this ExplicitExpression<BigInteger> source, SolutionDeclaration<R> solution) where R : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(9)] public static ExplicitExpression<DateTime,R> SetExplicit<R>(this ExplicitExpression<DateTime> source, SolutionDeclaration<R> solution) where R : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(9)] public static ExplicitExpression<DateTimeOffset,R> SetExplicit<R>(this ExplicitExpression<DateTimeOffset> source, SolutionDeclaration<R> solution) where R : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(9)] public static ExplicitExpression<DateOnly,R> SetExplicit<R>(this ExplicitExpression<DateOnly> source, SolutionDeclaration<R> solution) where R : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(9)] public static ExplicitExpression<TimeOnly,R> SetExplicit<R>(this ExplicitExpression<TimeOnly> source, SolutionDeclaration<R> solution) where R : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(9)] public static ExplicitExpression<TimeSpan,R> SetExplicit<R>(this ExplicitExpression<TimeSpan> source, SolutionDeclaration<R> solution) where R : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(9)] public static ExplicitExpression<Guid,R> SetExplicit<R>(this ExplicitExpression<Guid> source, SolutionDeclaration<R> solution) where R : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(9)] public static ExplicitExpression<T[],R> SetExplicit<T,R>(this ExplicitExpression<T[]> source, SolutionDeclaration<R> solution) where R : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(9)] public static ExplicitExpression<T[,],R> SetExplicit<T,R>(this ExplicitExpression<T[,]> source, SolutionDeclaration<R> solution) where R : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(9)] public static ExplicitExpression<IList<T>,R> SetExplicit<T,R>(this ExplicitExpression<IList<T>> source, SolutionDeclaration<R> solution) where R : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(9)] public static ExplicitExpression<IReadOnlyList<T>,R> SetExplicit<T,R>(this ExplicitExpression<IReadOnlyList<T>> source, SolutionDeclaration<R> solution) where R : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(9)] public static ExplicitExpression<IEnumerable<T>,R> SetExplicit<T,R>(this ExplicitExpression<IEnumerable<T>> source, SolutionDeclaration<R> solution) where R : UIElement => new(source.Source,solution);
[OverloadResolutionPriority(0)] public static C With<C>(this C container, object? source) where C : UIContainer { container.Add(source); return container; }
[OverloadResolutionPriority(7)] public static C With<C>(this C container, UIElement? source) where C : UIContainer { container.Add(source); return container; }
[OverloadResolutionPriority(4)] public static C With<C,T>(this C container, T[] source) where C : UIContainer { container.Add(source); return container; }
[OverloadResolutionPriority(4)] public static C With<C,T>(this C container, T[,] source) where C : UIContainer { container.Add(source); return container; }
[OverloadResolutionPriority(3)] public static C With<C,T>(this C container, IList<T> source) where C : UIContainer { container.Add(source); return container; }
[OverloadResolutionPriority(2)] public static C With<C,T>(this C container, IReadOnlyList<T> source) where C : UIContainer { container.Add(source); return container; }
[OverloadResolutionPriority(1)] public static C With<C,T>(this C container, IEnumerable<T> source) where C : UIContainer { container.Add(source); return container; }
[OverloadResolutionPriority(8)] public static C With<C,S>(this C container, ExplicitExpression<S> source) where C : UIContainer { container.Add(source); return container; }
[OverloadResolutionPriority(8)] public static C With<C,S,R>(this C container, ExplicitExpression<S,R> source) where C : UIContainer where R : UIElement { container.Add(source); return container; }
[OverloadResolutionPriority(9)] public static C With<C,T>(this C container, ExplicitExpression<T[]> source) where C : UIContainer { container.Add(source); return container; }
[OverloadResolutionPriority(9)] public static C With<C,T,R>(this C container, ExplicitExpression<T[],R> source) where C : UIContainer where R : UIElement { container.Add(source); return container; }
[OverloadResolutionPriority(9)] public static C With<C,T>(this C container, ExplicitExpression<T[,]> source) where C : UIContainer { container.Add(source); return container; }
[OverloadResolutionPriority(9)] public static C With<C,T,R>(this C container, ExplicitExpression<T[,],R> source) where C : UIContainer where R : UIElement { container.Add(source); return container; }
[OverloadResolutionPriority(9)] public static C With<C,T>(this C container, ExplicitExpression<IList<T>> source) where C : UIContainer { container.Add(source); return container; }
[OverloadResolutionPriority(9)] public static C With<C,T,R>(this C container, ExplicitExpression<IList<T>,R> source) where C : UIContainer where R : UIElement { container.Add(source); return container; }
[OverloadResolutionPriority(9)] public static C With<C,T>(this C container, ExplicitExpression<IReadOnlyList<T>> source) where C : UIContainer { container.Add(source); return container; }
[OverloadResolutionPriority(9)] public static C With<C,T,R>(this C container, ExplicitExpression<IReadOnlyList<T>,R> source) where C : UIContainer where R : UIElement { container.Add(source); return container; }
[OverloadResolutionPriority(9)] public static C With<C,T>(this C container, ExplicitExpression<IEnumerable<T>> source) where C : UIContainer { container.Add(source); return container; }
[OverloadResolutionPriority(9)] public static C With<C,T,R>(this C container, ExplicitExpression<IEnumerable<T>,R> source) where C : UIContainer where R : UIElement { container.Add(source); return container; }
}
static class Program {
static void Type<T>(ref T value) {}
static int passed, failed;
static void Check(string name, string actual, string expected) { if(actual == expected) { passed++; Console.WriteLine("PASS " + name); } else { failed++; Console.WriteLine($"FAIL {name}: {actual} != {expected}"); } }
static void Main() {
var root = new UIStack();
var sol = new SolutionDeclaration<int,UIText>();
var raw = new SolutionDeclaration();
var list = new List<int>();
IList<int> mutable = list; IReadOnlyList<int> readOnly = list; IEnumerable<int> enumerable = list;
var v0Add = root.Add(default(bool)); Type<UIIndicator?>(ref v0Add); Check("Add bool",root.Last,"bool");
var v0Insert = root.Insert(0, default(bool)); Type<UIIndicator?>(ref v0Insert); Check("Insert bool",root.Last,"bool");
var v1Add = root.Add("x"); Type<UIText?>(ref v1Add); Check("Add string",root.Last,"string");
var v1Insert = root.Insert(0, "x"); Type<UIText?>(ref v1Insert); Check("Insert string",root.Last,"string");
var v2Add = root.Add(default(char)); Type<UIText?>(ref v2Add); Check("Add char",root.Last,"char");
var v2Insert = root.Insert(0, default(char)); Type<UIText?>(ref v2Insert); Check("Insert char",root.Last,"char");
var v3Add = root.Add(default(byte)); Type<UIText?>(ref v3Add); Check("Add byte",root.Last,"byte");
var v3Insert = root.Insert(0, default(byte)); Type<UIText?>(ref v3Insert); Check("Insert byte",root.Last,"byte");
var v4Add = root.Add(default(sbyte)); Type<UIText?>(ref v4Add); Check("Add sbyte",root.Last,"sbyte");
var v4Insert = root.Insert(0, default(sbyte)); Type<UIText?>(ref v4Insert); Check("Insert sbyte",root.Last,"sbyte");
var v5Add = root.Add(default(short)); Type<UIText?>(ref v5Add); Check("Add short",root.Last,"short");
var v5Insert = root.Insert(0, default(short)); Type<UIText?>(ref v5Insert); Check("Insert short",root.Last,"short");
var v6Add = root.Add(default(ushort)); Type<UIText?>(ref v6Add); Check("Add ushort",root.Last,"ushort");
var v6Insert = root.Insert(0, default(ushort)); Type<UIText?>(ref v6Insert); Check("Insert ushort",root.Last,"ushort");
var v7Add = root.Add(default(int)); Type<UIText?>(ref v7Add); Check("Add int",root.Last,"int");
var v7Insert = root.Insert(0, default(int)); Type<UIText?>(ref v7Insert); Check("Insert int",root.Last,"int");
var v8Add = root.Add(default(uint)); Type<UIText?>(ref v8Add); Check("Add uint",root.Last,"uint");
var v8Insert = root.Insert(0, default(uint)); Type<UIText?>(ref v8Insert); Check("Insert uint",root.Last,"uint");
var v9Add = root.Add(default(long)); Type<UIText?>(ref v9Add); Check("Add long",root.Last,"long");
var v9Insert = root.Insert(0, default(long)); Type<UIText?>(ref v9Insert); Check("Insert long",root.Last,"long");
var v10Add = root.Add(default(ulong)); Type<UIText?>(ref v10Add); Check("Add ulong",root.Last,"ulong");
var v10Insert = root.Insert(0, default(ulong)); Type<UIText?>(ref v10Insert); Check("Insert ulong",root.Last,"ulong");
var v11Add = root.Add(default(nint)); Type<UIText?>(ref v11Add); Check("Add nint",root.Last,"nint");
var v11Insert = root.Insert(0, default(nint)); Type<UIText?>(ref v11Insert); Check("Insert nint",root.Last,"nint");
var v12Add = root.Add(default(nuint)); Type<UIText?>(ref v12Add); Check("Add nuint",root.Last,"nuint");
var v12Insert = root.Insert(0, default(nuint)); Type<UIText?>(ref v12Insert); Check("Insert nuint",root.Last,"nuint");
var v13Add = root.Add(default(Half)); Type<UIText?>(ref v13Add); Check("Add Half",root.Last,"Half");
var v13Insert = root.Insert(0, default(Half)); Type<UIText?>(ref v13Insert); Check("Insert Half",root.Last,"Half");
var v14Add = root.Add(default(float)); Type<UIText?>(ref v14Add); Check("Add float",root.Last,"float");
var v14Insert = root.Insert(0, default(float)); Type<UIText?>(ref v14Insert); Check("Insert float",root.Last,"float");
var v15Add = root.Add(default(double)); Type<UIText?>(ref v15Add); Check("Add double",root.Last,"double");
var v15Insert = root.Insert(0, default(double)); Type<UIText?>(ref v15Insert); Check("Insert double",root.Last,"double");
var v16Add = root.Add(default(decimal)); Type<UIText?>(ref v16Add); Check("Add decimal",root.Last,"decimal");
var v16Insert = root.Insert(0, default(decimal)); Type<UIText?>(ref v16Insert); Check("Insert decimal",root.Last,"decimal");
var v17Add = root.Add(default(Int128)); Type<UIText?>(ref v17Add); Check("Add Int128",root.Last,"Int128");
var v17Insert = root.Insert(0, default(Int128)); Type<UIText?>(ref v17Insert); Check("Insert Int128",root.Last,"Int128");
var v18Add = root.Add(default(UInt128)); Type<UIText?>(ref v18Add); Check("Add UInt128",root.Last,"UInt128");
var v18Insert = root.Insert(0, default(UInt128)); Type<UIText?>(ref v18Insert); Check("Insert UInt128",root.Last,"UInt128");
var v19Add = root.Add(default(BigInteger)); Type<UIText?>(ref v19Add); Check("Add BigInteger",root.Last,"BigInteger");
var v19Insert = root.Insert(0, default(BigInteger)); Type<UIText?>(ref v19Insert); Check("Insert BigInteger",root.Last,"BigInteger");
var v20Add = root.Add(default(DateTime)); Type<UIText?>(ref v20Add); Check("Add DateTime",root.Last,"DateTime");
var v20Insert = root.Insert(0, default(DateTime)); Type<UIText?>(ref v20Insert); Check("Insert DateTime",root.Last,"DateTime");
var v21Add = root.Add(default(DateTimeOffset)); Type<UIText?>(ref v21Add); Check("Add DateTimeOffset",root.Last,"DateTimeOffset");
var v21Insert = root.Insert(0, default(DateTimeOffset)); Type<UIText?>(ref v21Insert); Check("Insert DateTimeOffset",root.Last,"DateTimeOffset");
var v22Add = root.Add(default(DateOnly)); Type<UIText?>(ref v22Add); Check("Add DateOnly",root.Last,"DateOnly");
var v22Insert = root.Insert(0, default(DateOnly)); Type<UIText?>(ref v22Insert); Check("Insert DateOnly",root.Last,"DateOnly");
var v23Add = root.Add(default(TimeOnly)); Type<UIText?>(ref v23Add); Check("Add TimeOnly",root.Last,"TimeOnly");
var v23Insert = root.Insert(0, default(TimeOnly)); Type<UIText?>(ref v23Insert); Check("Insert TimeOnly",root.Last,"TimeOnly");
var v24Add = root.Add(default(TimeSpan)); Type<UIText?>(ref v24Add); Check("Add TimeSpan",root.Last,"TimeSpan");
var v24Insert = root.Insert(0, default(TimeSpan)); Type<UIText?>(ref v24Insert); Check("Insert TimeSpan",root.Last,"TimeSpan");
var v25Add = root.Add(default(Guid)); Type<UIText?>(ref v25Add); Check("Add Guid",root.Last,"Guid");
var v25Insert = root.Insert(0, default(Guid)); Type<UIText?>(ref v25Insert); Check("Insert Guid",root.Last,"Guid");
var a0=root.Add(null); Type<UIElement>(ref a0); Check("case 0",root.Last,"base");
var a1=root.Add((UIText?)null); Type<UIText?>(ref a1); Check("case 1",root.Last,"component");
var a2=root.Add(new UIText()); Type<UIText?>(ref a2); Check("case 2",root.Last,"component");
var a3=root.Add(new UIStack()); Type<UIStack?>(ref a3); Check("case 3",root.Last,"component");
var a4=root.Add(new int[2]); Type<UICollection1D<int>>(ref a4); Check("case 4",root.Last,"UICollection1D");
var a5=root.Add(new int[2,2]); Type<UICollection2D<int>>(ref a5); Check("case 5",root.Last,"UICollection2D");
var a6=root.Add(list); Type<UICollectionList<int>>(ref a6); Check("case 6",root.Last,"UICollectionList");
var a7=root.Add(mutable); Type<UICollectionList<int>>(ref a7); Check("case 7",root.Last,"UICollectionList");
var a8=root.Add(readOnly); Type<UICollectionReadOnlyList<int>>(ref a8); Check("case 8",root.Last,"UICollectionReadOnlyList");
var a9=root.Add(enumerable); Type<UICollectionEnumerable<int>>(ref a9); Check("case 9",root.Last,"UICollectionEnumerable");
var a10=root.Add((object)50); Type<UIElement?>(ref a10); Check("case 10",root.Last,"object");
var a11=root.Add(50.SetExplicit(sol)); Type<UIText?>(ref a11); Check("case 11",root.Last,"explicit typed");
var a12=root.Add(50.SetExplicit(raw)); Type<UIElement?>(ref a12); Check("case 12",root.Last,"explicit general");
var a13=root.Add(new int[2].SetExplicit(sol)); Type<UICollection1D<int>>(ref a13); Check("case 13",root.Last,"UICollection1D explicit");
var a14=root.Add(list.SetExplicit(raw)); Type<UICollectionList<int>>(ref a14); Check("case 14",root.Last,"UICollectionList explicit");
var e = new UIText().SetExplicit(sol); Type<UIText>(ref e);
var x = 50.SetExplicit(sol); Type<ExplicitExpression<int,UIText>>(ref x);
var y = x.SetExplicit(raw); Type<ExplicitExpression<int>>(ref y);
var z = y.SetExplicit(sol); Type<ExplicitExpression<int,UIText>>(ref z);
var cleared = z.ClearExplicit(); Type<int>(ref cleared);
var custom = new object().SetExplicit(sol); Type<ExplicitExpression<object>>(ref custom);
var f = root.With(list).With(50).With(new UIText()).With(new int[2].SetExplicit(sol)); Type<UIStack>(ref f); Check("fluent collection",root.Last,"UICollection1D explicit");
var init = new UIStack { "Settings", true, 50, new UIText(), new int[2] }; Check("initializer",init.Last,"UICollection1D");
dynamic d = root; try { d.Add(list); Check("dynamic list",root.Last,"UICollectionList"); } catch(Exception ex) { failed++; Console.WriteLine("FAIL dynamic list: " + ex.Message); }
Console.WriteLine($"{passed} passed, {failed} failed"); Environment.ExitCode = failed == 0 ? 0 : 1;
} }
