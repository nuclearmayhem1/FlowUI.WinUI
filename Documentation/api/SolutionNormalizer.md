# `SolutionNormalizer`

[Index](../Index.md) · [All types](../Glossary.md) · [Choose a representation](../topics/solutions.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component.Solution` · class

Classifies input shape and enumerates its members with type information.

## Declaration

```csharp
internal static class SolutionNormalizer
```

`Core/Component/Solution/SolutionNormalizer.cs` L7–176

**Types named in signatures**  
[`SolutionShape`](SolutionShape.md) · [`SolutionStructure`](SolutionStructure.md)

## Members

**Implementation**  
[`Recognize`](SolutionNormalizer.md#m-recognize-1) · [`Normalize`](SolutionNormalizer.md#m-normalize-2) · [`NormalizeSingular`](SolutionNormalizer.md#m-normalizesingular-3) · [`NormalizeArray`](SolutionNormalizer.md#m-normalizearray-4) · [`AdvanceCoordinates`](SolutionNormalizer.md#m-advancecoordinates-5) · [`NormalizeEnumerable`](SolutionNormalizer.md#m-normalizeenumerable-6) · [`FindEnumerableMemberType`](SolutionNormalizer.md#m-findenumerablemembertype-7)

<a id="m-recognize-1"></a>

### `Recognize`

```csharp
internal static SolutionShape Recognize(object? source)
```

`Core/Component/Solution/SolutionNormalizer.cs` L9–17

<a id="m-normalize-2"></a>

### `Normalize`

```csharp
internal static SolutionStructure Normalize( object? source, Type? declaredType = null)
```

`Core/Component/Solution/SolutionNormalizer.cs` L19–36

Local names in the expression or body  
[`Recognize`](SolutionNormalizer.md#m-recognize-1) · [`NormalizeSingular`](SolutionNormalizer.md#m-normalizesingular-3) · [`NormalizeArray`](SolutionNormalizer.md#m-normalizearray-4) · [`NormalizeEnumerable`](SolutionNormalizer.md#m-normalizeenumerable-6)

<a id="m-normalizesingular-3"></a>

### `NormalizeSingular`

```csharp
private static SolutionStructure NormalizeSingular( object? source, Type declaredType)
```

`Core/Component/Solution/SolutionNormalizer.cs` L38–55

<a id="m-normalizearray-4"></a>

### `NormalizeArray`

```csharp
private static SolutionStructure NormalizeArray( Array source, Type declaredType)
```

`Core/Component/Solution/SolutionNormalizer.cs` L57–102

Local names in the expression or body  
[`AdvanceCoordinates`](SolutionNormalizer.md#m-advancecoordinates-5)

<a id="m-advancecoordinates-5"></a>

### `AdvanceCoordinates`

```csharp
private static void AdvanceCoordinates( int[] coordinates, int[] dimensions)
```

`Core/Component/Solution/SolutionNormalizer.cs` L104–119

<a id="m-normalizeenumerable-6"></a>

### `NormalizeEnumerable`

```csharp
private static SolutionStructure NormalizeEnumerable( IEnumerable source, Type declaredType)
```

`Core/Component/Solution/SolutionNormalizer.cs` L121–147

Local names in the expression or body  
[`FindEnumerableMemberType`](SolutionNormalizer.md#m-findenumerablemembertype-7)

<a id="m-findenumerablemembertype-7"></a>

### `FindEnumerableMemberType`

```csharp
private static Type? FindEnumerableMemberType(Type type)
```

`Core/Component/Solution/SolutionNormalizer.cs` L149–175
