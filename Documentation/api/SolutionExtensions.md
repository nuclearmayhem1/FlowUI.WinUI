# `SolutionExtensions`

[Index](../Index.md) · [All types](../Glossary.md) · [Choose a representation](../topics/solutions.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core.Component` · class

Associates or clears explicit solutions and constructs deferred expressions for plain values.

## Declaration

```csharp
public static class SolutionExtensions
```

`Core/Component/SolutionExtensions.cs` L10–139

**Types named in signatures**  
[`ExplicitExpression<TSource, TResult>`](ExplicitExpression-TSource-TResult.md) · [`ExplicitExpression<TSource>`](ExplicitExpression-TSource.md) · [`IExplicitExpression`](IExplicitExpression.md) · [`SolutionDeclaration`](SolutionDeclaration.md) · [`SolutionDeclaration<TResult>`](SolutionDeclaration-TResult.md) · [`SolutionDeclaration<TSource, TResult>`](SolutionDeclaration-TSource-TResult.md) · [`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`SetExplicit`](SolutionExtensions.md#m-setexplicit-5) · [`ClearExplicit`](SolutionExtensions.md#m-clearexplicit-6)

**Implementation**  
[`Associate`](SolutionExtensions.md#m-associate-1) · [`CheckedSource`](SolutionExtensions.md#m-checkedsource-2) · [`Clear`](SolutionExtensions.md#m-clear-3) · [`Reassociate`](SolutionExtensions.md#m-reassociate-4)

<a id="m-setexplicit-5"></a>

### `SetExplicit`

An element association and a deferred source expression have different overloads. Verify which result the compiler selects.

101 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
[OverloadResolutionPriority(7)] public static T SetExplicit<T>(this T source, SolutionDeclaration? solution) where T : UIElement
```

`Core/Component/SolutionExtensions.cs` L35

Local names in the expression or body  
[`Associate`](SolutionExtensions.md#m-associate-1)

```csharp
[OverloadResolutionPriority(0)] public static ExplicitExpression<T> SetExplicit<T>(this T source, SolutionDeclaration solution, bool deferred = true)
```

`Core/Component/SolutionExtensions.cs` L36

```csharp
[OverloadResolutionPriority(6)] public static ExplicitExpression<bool,R> SetExplicit<R>(this bool source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L37

```csharp
[OverloadResolutionPriority(5)] public static ExplicitExpression<bool> SetExplicit(this bool source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L38

```csharp
[OverloadResolutionPriority(6)] public static ExplicitExpression<string,R> SetExplicit<R>(this string source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L39

```csharp
[OverloadResolutionPriority(5)] public static ExplicitExpression<string> SetExplicit(this string source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L40

```csharp
[OverloadResolutionPriority(6)] public static ExplicitExpression<char,R> SetExplicit<R>(this char source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L41

```csharp
[OverloadResolutionPriority(5)] public static ExplicitExpression<char> SetExplicit(this char source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L42

```csharp
[OverloadResolutionPriority(6)] public static ExplicitExpression<byte,R> SetExplicit<R>(this byte source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L43

```csharp
[OverloadResolutionPriority(5)] public static ExplicitExpression<byte> SetExplicit(this byte source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L44

```csharp
[OverloadResolutionPriority(6)] public static ExplicitExpression<sbyte,R> SetExplicit<R>(this sbyte source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L45

```csharp
[OverloadResolutionPriority(5)] public static ExplicitExpression<sbyte> SetExplicit(this sbyte source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L46

```csharp
[OverloadResolutionPriority(6)] public static ExplicitExpression<short,R> SetExplicit<R>(this short source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L47

```csharp
[OverloadResolutionPriority(5)] public static ExplicitExpression<short> SetExplicit(this short source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L48

```csharp
[OverloadResolutionPriority(6)] public static ExplicitExpression<ushort,R> SetExplicit<R>(this ushort source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L49

```csharp
[OverloadResolutionPriority(5)] public static ExplicitExpression<ushort> SetExplicit(this ushort source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L50

```csharp
[OverloadResolutionPriority(6)] public static ExplicitExpression<int,R> SetExplicit<R>(this int source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L51

```csharp
[OverloadResolutionPriority(5)] public static ExplicitExpression<int> SetExplicit(this int source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L52

```csharp
[OverloadResolutionPriority(6)] public static ExplicitExpression<uint,R> SetExplicit<R>(this uint source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L53

```csharp
[OverloadResolutionPriority(5)] public static ExplicitExpression<uint> SetExplicit(this uint source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L54

```csharp
[OverloadResolutionPriority(6)] public static ExplicitExpression<long,R> SetExplicit<R>(this long source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L55

```csharp
[OverloadResolutionPriority(5)] public static ExplicitExpression<long> SetExplicit(this long source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L56

```csharp
[OverloadResolutionPriority(6)] public static ExplicitExpression<ulong,R> SetExplicit<R>(this ulong source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L57

```csharp
[OverloadResolutionPriority(5)] public static ExplicitExpression<ulong> SetExplicit(this ulong source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L58

```csharp
[OverloadResolutionPriority(6)] public static ExplicitExpression<nint,R> SetExplicit<R>(this nint source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L59

```csharp
[OverloadResolutionPriority(5)] public static ExplicitExpression<nint> SetExplicit(this nint source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L60

```csharp
[OverloadResolutionPriority(6)] public static ExplicitExpression<nuint,R> SetExplicit<R>(this nuint source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L61

```csharp
[OverloadResolutionPriority(5)] public static ExplicitExpression<nuint> SetExplicit(this nuint source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L62

```csharp
[OverloadResolutionPriority(6)] public static ExplicitExpression<Half,R> SetExplicit<R>(this Half source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L63

```csharp
[OverloadResolutionPriority(5)] public static ExplicitExpression<Half> SetExplicit(this Half source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L64

```csharp
[OverloadResolutionPriority(6)] public static ExplicitExpression<float,R> SetExplicit<R>(this float source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L65

```csharp
[OverloadResolutionPriority(5)] public static ExplicitExpression<float> SetExplicit(this float source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L66

```csharp
[OverloadResolutionPriority(6)] public static ExplicitExpression<double,R> SetExplicit<R>(this double source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L67

```csharp
[OverloadResolutionPriority(5)] public static ExplicitExpression<double> SetExplicit(this double source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L68

```csharp
[OverloadResolutionPriority(6)] public static ExplicitExpression<decimal,R> SetExplicit<R>(this decimal source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L69

```csharp
[OverloadResolutionPriority(5)] public static ExplicitExpression<decimal> SetExplicit(this decimal source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L70

```csharp
[OverloadResolutionPriority(6)] public static ExplicitExpression<Int128,R> SetExplicit<R>(this Int128 source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L71

```csharp
[OverloadResolutionPriority(5)] public static ExplicitExpression<Int128> SetExplicit(this Int128 source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L72

```csharp
[OverloadResolutionPriority(6)] public static ExplicitExpression<UInt128,R> SetExplicit<R>(this UInt128 source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L73

```csharp
[OverloadResolutionPriority(5)] public static ExplicitExpression<UInt128> SetExplicit(this UInt128 source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L74

```csharp
[OverloadResolutionPriority(6)] public static ExplicitExpression<BigInteger,R> SetExplicit<R>(this BigInteger source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L75

```csharp
[OverloadResolutionPriority(5)] public static ExplicitExpression<BigInteger> SetExplicit(this BigInteger source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L76

```csharp
[OverloadResolutionPriority(6)] public static ExplicitExpression<DateTime,R> SetExplicit<R>(this DateTime source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L77

```csharp
[OverloadResolutionPriority(5)] public static ExplicitExpression<DateTime> SetExplicit(this DateTime source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L78

```csharp
[OverloadResolutionPriority(6)] public static ExplicitExpression<DateTimeOffset,R> SetExplicit<R>(this DateTimeOffset source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L79

```csharp
[OverloadResolutionPriority(5)] public static ExplicitExpression<DateTimeOffset> SetExplicit(this DateTimeOffset source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L80

```csharp
[OverloadResolutionPriority(6)] public static ExplicitExpression<DateOnly,R> SetExplicit<R>(this DateOnly source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L81

```csharp
[OverloadResolutionPriority(5)] public static ExplicitExpression<DateOnly> SetExplicit(this DateOnly source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L82

```csharp
[OverloadResolutionPriority(6)] public static ExplicitExpression<TimeOnly,R> SetExplicit<R>(this TimeOnly source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L83

```csharp
[OverloadResolutionPriority(5)] public static ExplicitExpression<TimeOnly> SetExplicit(this TimeOnly source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L84

```csharp
[OverloadResolutionPriority(6)] public static ExplicitExpression<TimeSpan,R> SetExplicit<R>(this TimeSpan source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L85

```csharp
[OverloadResolutionPriority(5)] public static ExplicitExpression<TimeSpan> SetExplicit(this TimeSpan source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L86

```csharp
[OverloadResolutionPriority(6)] public static ExplicitExpression<Guid,R> SetExplicit<R>(this Guid source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L87

```csharp
[OverloadResolutionPriority(5)] public static ExplicitExpression<Guid> SetExplicit(this Guid source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L88

```csharp
[OverloadResolutionPriority(5)] public static ExplicitExpression<T[],R> SetExplicit<T,R>(this T[] source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L89

```csharp
[OverloadResolutionPriority(5)] public static ExplicitExpression<T[]> SetExplicit<T>(this T[] source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L90

```csharp
[OverloadResolutionPriority(5)] public static ExplicitExpression<T[,],R> SetExplicit<T,R>(this T[,] source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L91

```csharp
[OverloadResolutionPriority(5)] public static ExplicitExpression<T[,,],R> SetExplicit<T,R>(this T[,,] source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L92

```csharp
[OverloadResolutionPriority(5)] public static ExplicitExpression<T[,]> SetExplicit<T>(this T[,] source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L93

```csharp
[OverloadResolutionPriority(5)] public static ExplicitExpression<T[,,]> SetExplicit<T>(this T[,,] source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L94

```csharp
[OverloadResolutionPriority(4)] public static ExplicitExpression<IList<T>,R> SetExplicit<T,R>(this IList<T> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L95

```csharp
[OverloadResolutionPriority(4)] public static ExplicitExpression<IList<T>> SetExplicit<T>(this IList<T> source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L96

```csharp
[OverloadResolutionPriority(3)] public static ExplicitExpression<IReadOnlyList<T>,R> SetExplicit<T,R>(this IReadOnlyList<T> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L97

```csharp
[OverloadResolutionPriority(3)] public static ExplicitExpression<IReadOnlyList<T>> SetExplicit<T>(this IReadOnlyList<T> source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L98

```csharp
[OverloadResolutionPriority(2)] public static ExplicitExpression<IEnumerable<T>,R> SetExplicit<T,R>(this IEnumerable<T> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L99

```csharp
[OverloadResolutionPriority(2)] public static ExplicitExpression<IEnumerable<T>> SetExplicit<T>(this IEnumerable<T> source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L100

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<S,R2> SetExplicit<S,R,R2>(this ExplicitExpression<S,R> source, SolutionDeclaration<R2> solution) where R : UIElement where R2 : UIElement
```

`Core/Component/SolutionExtensions.cs` L104

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

```csharp
[OverloadResolutionPriority(8)] public static ExplicitExpression<S> SetExplicit<S,R>(this ExplicitExpression<S,R> source, SolutionDeclaration solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L105

Local names in the expression or body  
[`Reassociate`](SolutionExtensions.md#m-reassociate-4)

```csharp
[OverloadResolutionPriority(8)] public static ExplicitExpression<S> SetExplicit<S>(this ExplicitExpression<S> source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L106

Local names in the expression or body  
[`Reassociate`](SolutionExtensions.md#m-reassociate-4)

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<bool,R> SetExplicit<R>(this ExplicitExpression<bool> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L107

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<string,R> SetExplicit<R>(this ExplicitExpression<string> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L108

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<char,R> SetExplicit<R>(this ExplicitExpression<char> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L109

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<byte,R> SetExplicit<R>(this ExplicitExpression<byte> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L110

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<sbyte,R> SetExplicit<R>(this ExplicitExpression<sbyte> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L111

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<short,R> SetExplicit<R>(this ExplicitExpression<short> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L112

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<ushort,R> SetExplicit<R>(this ExplicitExpression<ushort> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L113

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<int,R> SetExplicit<R>(this ExplicitExpression<int> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L114

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<uint,R> SetExplicit<R>(this ExplicitExpression<uint> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L115

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<long,R> SetExplicit<R>(this ExplicitExpression<long> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L116

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<ulong,R> SetExplicit<R>(this ExplicitExpression<ulong> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L117

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<nint,R> SetExplicit<R>(this ExplicitExpression<nint> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L118

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<nuint,R> SetExplicit<R>(this ExplicitExpression<nuint> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L119

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<Half,R> SetExplicit<R>(this ExplicitExpression<Half> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L120

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<float,R> SetExplicit<R>(this ExplicitExpression<float> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L121

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<double,R> SetExplicit<R>(this ExplicitExpression<double> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L122

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<decimal,R> SetExplicit<R>(this ExplicitExpression<decimal> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L123

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<Int128,R> SetExplicit<R>(this ExplicitExpression<Int128> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L124

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<UInt128,R> SetExplicit<R>(this ExplicitExpression<UInt128> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L125

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<BigInteger,R> SetExplicit<R>(this ExplicitExpression<BigInteger> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L126

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<DateTime,R> SetExplicit<R>(this ExplicitExpression<DateTime> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L127

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<DateTimeOffset,R> SetExplicit<R>(this ExplicitExpression<DateTimeOffset> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L128

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<DateOnly,R> SetExplicit<R>(this ExplicitExpression<DateOnly> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L129

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<TimeOnly,R> SetExplicit<R>(this ExplicitExpression<TimeOnly> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L130

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<TimeSpan,R> SetExplicit<R>(this ExplicitExpression<TimeSpan> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L131

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<Guid,R> SetExplicit<R>(this ExplicitExpression<Guid> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L132

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<T[],R> SetExplicit<T,R>(this ExplicitExpression<T[]> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L133

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<T[,],R> SetExplicit<T,R>(this ExplicitExpression<T[,]> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L134

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<T[,,],R> SetExplicit<T,R>(this ExplicitExpression<T[,,]> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L135

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<IList<T>,R> SetExplicit<T,R>(this ExplicitExpression<IList<T>> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L136

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<IReadOnlyList<T>,R> SetExplicit<T,R>(this ExplicitExpression<IReadOnlyList<T>> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L137

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

```csharp
[OverloadResolutionPriority(9)] public static ExplicitExpression<IEnumerable<T>,R> SetExplicit<T,R>(this ExplicitExpression<IEnumerable<T>> source, SolutionDeclaration<R> solution) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L138

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

<a id="m-clearexplicit-6"></a>

### `ClearExplicit`

3 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static T ClearExplicit<T>(this T source) where T : UIElement
```

`Core/Component/SolutionExtensions.cs` L101

Local names in the expression or body  
[`Associate`](SolutionExtensions.md#m-associate-1)

```csharp
public static S ClearExplicit<S>(this ExplicitExpression<S> source)
```

`Core/Component/SolutionExtensions.cs` L102

Local names in the expression or body  
[`Clear`](SolutionExtensions.md#m-clear-3)

```csharp
public static S ClearExplicit<S,R>(this ExplicitExpression<S,R> source) where R : UIElement
```

`Core/Component/SolutionExtensions.cs` L103

Local names in the expression or body  
[`Clear`](SolutionExtensions.md#m-clear-3)

<a id="m-associate-1"></a>

### `Associate`

```csharp
private static T Associate<T>(T source, SolutionDeclaration? solution) where T : UIElement
```

`Core/Component/SolutionExtensions.cs` L12–19

<a id="m-checkedsource-2"></a>

### `CheckedSource`

```csharp
private static T CheckedSource<T>(IExplicitExpression expression, T source)
```

`Core/Component/SolutionExtensions.cs` L21–25

<a id="m-clear-3"></a>

### `Clear`

```csharp
private static T Clear<T>(IExplicitExpression expression, T source)
```

`Core/Component/SolutionExtensions.cs` L27

Local names in the expression or body  
[`CheckedSource`](SolutionExtensions.md#m-checkedsource-2)

<a id="m-reassociate-4"></a>

### `Reassociate`

```csharp
private static ExplicitExpression<T> Reassociate<T>(IExplicitExpression expression, T source, SolutionDeclaration solution)
```

`Core/Component/SolutionExtensions.cs` L29–33
