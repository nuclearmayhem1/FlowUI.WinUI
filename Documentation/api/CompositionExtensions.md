# `CompositionExtensions`

[Index](../Index.md) · [All types](../Glossary.md) · [Compose, name and replace](../topics/composition.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Fluent sibling composition, ascent and transfer between parents.

## Declaration

```csharp
public static class CompositionExtensions
```

`Core/Composition/CompositionExtensions.cs` L10–134

**Types named in signatures**  
[`ExplicitExpression<TSource, TResult>`](ExplicitExpression-TSource-TResult.md) · [`ExplicitExpression<TSource>`](ExplicitExpression-TSource.md) · [`UIContainer`](UIContainer.md) · [`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`Move`](CompositionExtensions.md#m-move-1) · [`With`](CompositionExtensions.md#m-with-2) · [`Finish`](CompositionExtensions.md#m-finish-4)

**Implementation**  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

<a id="m-move-1"></a>

### `Move`

Supply the existing owner, child, destination and optional index. Transfers preserve logical identity.

```csharp
public static UIContainer Move( this UIContainer source, UIElement element, UIContainer destination, int? index = null)
```

`Core/Composition/CompositionExtensions.cs` L12–25

<a id="m-with-2"></a>

### `With`

Adds the source and returns the receiver. Use it to keep composing the same parent.

49 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
[OverloadResolutionPriority(7)] public static C With<C,T>(this C container, T? source) where C : UIContainer where T : UIElement
```

`Core/Composition/CompositionExtensions.cs` L27

```csharp
[OverloadResolutionPriority(6)] public static C With<C>(this C container, UIElement? source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L28

```csharp
[OverloadResolutionPriority(0)] public static C With<C>(this C container, object? source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L29

```csharp
[OverloadResolutionPriority(5)] public static C With<C>(this C container, bool source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L30

```csharp
[OverloadResolutionPriority(5)] public static C With<C>(this C container, string? source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L31

```csharp
[OverloadResolutionPriority(5)] public static C With<C>(this C container, char source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L32

```csharp
[OverloadResolutionPriority(5)] public static C With<C>(this C container, byte source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L33

```csharp
[OverloadResolutionPriority(5)] public static C With<C>(this C container, sbyte source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L34

```csharp
[OverloadResolutionPriority(5)] public static C With<C>(this C container, short source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L35

```csharp
[OverloadResolutionPriority(5)] public static C With<C>(this C container, ushort source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L36

```csharp
[OverloadResolutionPriority(5)] public static C With<C>(this C container, int source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L37

```csharp
[OverloadResolutionPriority(5)] public static C With<C>(this C container, uint source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L38

```csharp
[OverloadResolutionPriority(5)] public static C With<C>(this C container, long source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L39

```csharp
[OverloadResolutionPriority(5)] public static C With<C>(this C container, ulong source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L40

```csharp
[OverloadResolutionPriority(5)] public static C With<C>(this C container, nint source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L41

```csharp
[OverloadResolutionPriority(5)] public static C With<C>(this C container, nuint source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L42

```csharp
[OverloadResolutionPriority(5)] public static C With<C>(this C container, Half source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L43

```csharp
[OverloadResolutionPriority(5)] public static C With<C>(this C container, float source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L44

```csharp
[OverloadResolutionPriority(5)] public static C With<C>(this C container, double source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L45

```csharp
[OverloadResolutionPriority(5)] public static C With<C>(this C container, decimal source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L46

```csharp
[OverloadResolutionPriority(5)] public static C With<C>(this C container, Int128 source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L47

```csharp
[OverloadResolutionPriority(5)] public static C With<C>(this C container, UInt128 source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L48

```csharp
[OverloadResolutionPriority(5)] public static C With<C>(this C container, BigInteger source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L49

```csharp
[OverloadResolutionPriority(5)] public static C With<C>(this C container, DateTime source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L50

```csharp
[OverloadResolutionPriority(5)] public static C With<C>(this C container, DateTimeOffset source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L51

```csharp
[OverloadResolutionPriority(5)] public static C With<C>(this C container, DateOnly source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L52

```csharp
[OverloadResolutionPriority(5)] public static C With<C>(this C container, TimeOnly source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L53

```csharp
[OverloadResolutionPriority(5)] public static C With<C>(this C container, TimeSpan source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L54

```csharp
[OverloadResolutionPriority(5)] public static C With<C>(this C container, Guid source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L55

```csharp
[OverloadResolutionPriority(4)] public static C With<C,T>(this C container, T[] source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L56

```csharp
[OverloadResolutionPriority(8)] public static C With<C,T>(this C container, ExplicitExpression<T[]> source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L57

```csharp
[OverloadResolutionPriority(8)] public static C With<C,T,R>(this C container, ExplicitExpression<T[],R> source) where C : UIContainer where R : UIElement
```

`Core/Composition/CompositionExtensions.cs` L58

```csharp
[OverloadResolutionPriority(4)] public static C With<C,T>(this C container, T[,] source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L59

```csharp
[OverloadResolutionPriority(4)] public static C With<C,T>(this C container, T[,,] source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L60

```csharp
[OverloadResolutionPriority(8)] public static C With<C,T>(this C container, ExplicitExpression<T[,]> source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L61

```csharp
[OverloadResolutionPriority(8)] public static C With<C,T>(this C container, ExplicitExpression<T[,,]> source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L62

```csharp
[OverloadResolutionPriority(8)] public static C With<C,T,R>(this C container, ExplicitExpression<T[,],R> source) where C : UIContainer where R : UIElement
```

`Core/Composition/CompositionExtensions.cs` L63

```csharp
[OverloadResolutionPriority(8)] public static C With<C,T,R>(this C container, ExplicitExpression<T[,,],R> source) where C : UIContainer where R : UIElement
```

`Core/Composition/CompositionExtensions.cs` L64

```csharp
[OverloadResolutionPriority(3)] public static C With<C,T>(this C container, IList<T> source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L65

```csharp
[OverloadResolutionPriority(8)] public static C With<C,T>(this C container, ExplicitExpression<IList<T>> source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L66

```csharp
[OverloadResolutionPriority(8)] public static C With<C,T,R>(this C container, ExplicitExpression<IList<T>,R> source) where C : UIContainer where R : UIElement
```

`Core/Composition/CompositionExtensions.cs` L67

```csharp
[OverloadResolutionPriority(2)] public static C With<C,T>(this C container, IReadOnlyList<T> source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L68

```csharp
[OverloadResolutionPriority(8)] public static C With<C,T>(this C container, ExplicitExpression<IReadOnlyList<T>> source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L69

```csharp
[OverloadResolutionPriority(8)] public static C With<C,T,R>(this C container, ExplicitExpression<IReadOnlyList<T>,R> source) where C : UIContainer where R : UIElement
```

`Core/Composition/CompositionExtensions.cs` L70

```csharp
[OverloadResolutionPriority(1)] public static C With<C,T>(this C container, IEnumerable<T> source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L71

```csharp
[OverloadResolutionPriority(8)] public static C With<C,T>(this C container, ExplicitExpression<IEnumerable<T>> source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L72

```csharp
[OverloadResolutionPriority(8)] public static C With<C,T,R>(this C container, ExplicitExpression<IEnumerable<T>,R> source) where C : UIContainer where R : UIElement
```

`Core/Composition/CompositionExtensions.cs` L73

```csharp
[OverloadResolutionPriority(8)] public static C With<C,S>(this C container, ExplicitExpression<S> source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L74

```csharp
[OverloadResolutionPriority(8)] public static C With<C,S,R>(this C container, ExplicitExpression<S,R> source) where C : UIContainer where R : UIElement
```

`Core/Composition/CompositionExtensions.cs` L75

<a id="m-finish-4"></a>

### `Finish`

Adds the final source and returns the existing parent. Start from a child container that already belongs to another container.

49 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
[OverloadResolutionPriority(7)] public static UIContainer Finish<C,T>(this C container, T? source) where C : UIContainer where T : UIElement
```

`Core/Composition/CompositionExtensions.cs` L85

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(6)] public static UIContainer Finish<C>(this C container, UIElement? source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L86

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(0)] public static UIContainer Finish<C>(this C container, object? source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L87

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, bool source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L88

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, string? source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L89

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, char source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L90

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, byte source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L91

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, sbyte source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L92

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, short source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L93

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, ushort source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L94

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, int source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L95

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, uint source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L96

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, long source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L97

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, ulong source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L98

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, nint source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L99

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, nuint source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L100

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, Half source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L101

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, float source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L102

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, double source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L103

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, decimal source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L104

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, Int128 source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L105

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, UInt128 source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L106

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, BigInteger source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L107

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, DateTime source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L108

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, DateTimeOffset source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L109

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, DateOnly source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L110

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, TimeOnly source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L111

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, TimeSpan source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L112

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(5)] public static UIContainer Finish<C>(this C container, Guid source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L113

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(4)] public static UIContainer Finish<C,T>(this C container, T[] source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L114

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(8)] public static UIContainer Finish<C,T>(this C container, ExplicitExpression<T[]> source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L115

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(8)] public static UIContainer Finish<C,T,R>(this C container, ExplicitExpression<T[],R> source) where C : UIContainer where R : UIElement
```

`Core/Composition/CompositionExtensions.cs` L116

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(4)] public static UIContainer Finish<C,T>(this C container, T[,] source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L117

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(4)] public static UIContainer Finish<C,T>(this C container, T[,,] source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L118

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(8)] public static UIContainer Finish<C,T>(this C container, ExplicitExpression<T[,]> source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L119

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(8)] public static UIContainer Finish<C,T>(this C container, ExplicitExpression<T[,,]> source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L120

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(8)] public static UIContainer Finish<C,T,R>(this C container, ExplicitExpression<T[,],R> source) where C : UIContainer where R : UIElement
```

`Core/Composition/CompositionExtensions.cs` L121

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(8)] public static UIContainer Finish<C,T,R>(this C container, ExplicitExpression<T[,,],R> source) where C : UIContainer where R : UIElement
```

`Core/Composition/CompositionExtensions.cs` L122

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(3)] public static UIContainer Finish<C,T>(this C container, IList<T> source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L123

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(8)] public static UIContainer Finish<C,T>(this C container, ExplicitExpression<IList<T>> source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L124

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(8)] public static UIContainer Finish<C,T,R>(this C container, ExplicitExpression<IList<T>,R> source) where C : UIContainer where R : UIElement
```

`Core/Composition/CompositionExtensions.cs` L125

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(2)] public static UIContainer Finish<C,T>(this C container, IReadOnlyList<T> source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L126

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(8)] public static UIContainer Finish<C,T>(this C container, ExplicitExpression<IReadOnlyList<T>> source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L127

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(8)] public static UIContainer Finish<C,T,R>(this C container, ExplicitExpression<IReadOnlyList<T>,R> source) where C : UIContainer where R : UIElement
```

`Core/Composition/CompositionExtensions.cs` L128

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(1)] public static UIContainer Finish<C,T>(this C container, IEnumerable<T> source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L129

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(8)] public static UIContainer Finish<C,T>(this C container, ExplicitExpression<IEnumerable<T>> source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L130

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(8)] public static UIContainer Finish<C,T,R>(this C container, ExplicitExpression<IEnumerable<T>,R> source) where C : UIContainer where R : UIElement
```

`Core/Composition/CompositionExtensions.cs` L131

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(8)] public static UIContainer Finish<C,S>(this C container, ExplicitExpression<S> source) where C : UIContainer
```

`Core/Composition/CompositionExtensions.cs` L132

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

```csharp
[OverloadResolutionPriority(8)] public static UIContainer Finish<C,S,R>(this C container, ExplicitExpression<S,R> source) where C : UIContainer where R : UIElement
```

`Core/Composition/CompositionExtensions.cs` L133

Local names in the expression or body  
[`RequireFinishParent`](CompositionExtensions.md#m-requirefinishparent-3)

<a id="m-requirefinishparent-3"></a>

### `RequireFinishParent`

```csharp
private static UIContainer RequireFinishParent(UIContainer container)
```

`Core/Composition/CompositionExtensions.cs` L77–83

Direct throws in source include `LogicalContractException`.
