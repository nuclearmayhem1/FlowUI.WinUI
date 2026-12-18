# `SolutionPattern`

[Index](../Index.md) · [All types](../Glossary.md) · [Choose a representation](../topics/solutions.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core.Component.Solution` · class

Predicate over normalized structure. Exact is concrete and Singular uses assignability.

Nested declarations  
[`SolutionPattern.TypedPatterns<T>`](SolutionPattern-TypedPatterns-T.md)

## Declaration

```csharp
public sealed class SolutionPattern
```

`Core/Component/Solution/SolutionPattern.cs` L6–85

**Types named in signatures**  
[`SolutionPatternKind`](SolutionPatternKind.md) · [`SolutionStructure`](SolutionStructure.md)

## Members

**Public and protected**  
[`Kind`](SolutionPattern.md#m-kind-4) · [`SolutionPattern`](SolutionPattern.md#m-solutionpattern-6) · [`Matches`](SolutionPattern.md#m-matches-7) · [`Singular`](SolutionPattern.md#m-singular-8) · [`Collection`](SolutionPattern.md#m-collection-9) · [`Array`](SolutionPattern.md#m-array-10) · [`Exact`](SolutionPattern.md#m-exact-11)

**Implementation**  
[`_matches`](SolutionPattern.md#m-matches-1) · [`_collectionPatterns`](SolutionPattern.md#m-collectionpatterns-2) · [`_arrayPatterns`](SolutionPattern.md#m-arraypatterns-3) · [`ExactSourceType`](SolutionPattern.md#m-exactsourcetype-5)

<a id="m-kind-4"></a>

### `Kind`

```csharp
public SolutionPatternKind Kind { get; }
```

`Core/Component/Solution/SolutionPattern.cs` L16

<a id="m-solutionpattern-6"></a>

### `SolutionPattern`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public SolutionPattern( SolutionPatternKind kind, Func<SolutionStructure, bool> matches)
```

`Core/Component/Solution/SolutionPattern.cs` L37–49

Direct throws in source include `ArgumentOutOfRangeException`.

Local names in the expression or body  
[`_matches`](SolutionPattern.md#m-matches-1) · [`Kind`](SolutionPattern.md#m-kind-4)

<a id="m-matches-7"></a>

### `Matches`

```csharp
public bool Matches(SolutionStructure structure)
```

`Core/Component/Solution/SolutionPattern.cs` L51–52

Local names in the expression or body  
[`_matches`](SolutionPattern.md#m-matches-1)

<a id="m-singular-8"></a>

### `Singular`

A general rule for singular sources assignable to T. It can overlap other general rules.

```csharp
public static SolutionPattern Singular<T>()
```

`Core/Component/Solution/SolutionPattern.cs` L54–55

<a id="m-collection-9"></a>

### `Collection`

```csharp
public static SolutionPattern Collection(int rank)
```

`Core/Component/Solution/SolutionPattern.cs` L57–68

Direct throws in source include `ArgumentOutOfRangeException`.

Local names in the expression or body  
[`_collectionPatterns`](SolutionPattern.md#m-collectionpatterns-2) · [`SolutionPattern`](SolutionPattern.md#m-solutionpattern-6)

<a id="m-array-10"></a>

### `Array`

```csharp
public static SolutionPattern Array(int rank)
```

`Core/Component/Solution/SolutionPattern.cs` L70–81

Direct throws in source include `ArgumentOutOfRangeException`.

Local names in the expression or body  
[`_arrayPatterns`](SolutionPattern.md#m-arraypatterns-3) · [`SolutionPattern`](SolutionPattern.md#m-solutionpattern-6)

<a id="m-exact-11"></a>

### `Exact`

Matches the runtime type or the declared type when runtime type is absent. This concrete pattern can be used for a default.

```csharp
public static SolutionPattern Exact<T>()
```

`Core/Component/Solution/SolutionPattern.cs` L83–84

<a id="m-matches-1"></a>

### `_matches`

```csharp
private readonly Func<SolutionStructure, bool> _matches
```

`Core/Component/Solution/SolutionPattern.cs` L8

<a id="m-collectionpatterns-2"></a>

### `_collectionPatterns`

```csharp
private static readonly ConcurrentDictionary<int, SolutionPattern> _collectionPatterns
```

`Core/Component/Solution/SolutionPattern.cs` L10–11

Local names in the expression or body  
[`SolutionPattern`](SolutionPattern.md#m-solutionpattern-6)

<a id="m-arraypatterns-3"></a>

### `_arrayPatterns`

```csharp
private static readonly ConcurrentDictionary<int, SolutionPattern> _arrayPatterns
```

`Core/Component/Solution/SolutionPattern.cs` L13–14

Local names in the expression or body  
[`SolutionPattern`](SolutionPattern.md#m-solutionpattern-6)

<a id="m-exactsourcetype-5"></a>

### `ExactSourceType`

```csharp
internal Type? ExactSourceType { get; private init; }
```

`Core/Component/Solution/SolutionPattern.cs` L17
