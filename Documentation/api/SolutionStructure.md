# `SolutionStructure`

[Index](../Index.md) · [All types](../Glossary.md) · [Choose a representation](../topics/solutions.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core.Component.Solution` · class

Snapshot of type, shape, dimensions, source and member data supplied to a solution.

## Declaration

```csharp
public sealed class SolutionStructure
```

`Core/Component/Solution/SolutionStructure.cs` L6–45

**Types named in signatures**  
[`SolutionMember`](SolutionMember.md) · [`SolutionShape`](SolutionShape.md)

## Members

**Public and protected**  
[`Source`](SolutionStructure.md#m-source-1) · [`DeclaredType`](SolutionStructure.md#m-declaredtype-2) · [`RuntimeType`](SolutionStructure.md#m-runtimetype-3) · [`MemberType`](SolutionStructure.md#m-membertype-4) · [`Shape`](SolutionStructure.md#m-shape-5) · [`Rank`](SolutionStructure.md#m-rank-6) · [`Dimensions`](SolutionStructure.md#m-dimensions-7) · [`Members`](SolutionStructure.md#m-members-8) · [`IsCollection`](SolutionStructure.md#m-iscollection-9)

**Implementation**  
[`SolutionStructure`](SolutionStructure.md#m-solutionstructure-10)

<a id="m-source-1"></a>

### `Source`

```csharp
public object? Source { get; }
```

`Core/Component/Solution/SolutionStructure.cs` L8

<a id="m-declaredtype-2"></a>

### `DeclaredType`

```csharp
public Type DeclaredType { get; }
```

`Core/Component/Solution/SolutionStructure.cs` L10

<a id="m-runtimetype-3"></a>

### `RuntimeType`

```csharp
public Type? RuntimeType { get; }
```

`Core/Component/Solution/SolutionStructure.cs` L12

Local names in the expression or body  
[`Source`](SolutionStructure.md#m-source-1)

Expression  `Source?.GetType()`

<a id="m-membertype-4"></a>

### `MemberType`

```csharp
public Type MemberType { get; }
```

`Core/Component/Solution/SolutionStructure.cs` L14

<a id="m-shape-5"></a>

### `Shape`

```csharp
public SolutionShape Shape { get; }
```

`Core/Component/Solution/SolutionStructure.cs` L16

<a id="m-rank-6"></a>

### `Rank`

```csharp
public int Rank { get; }
```

`Core/Component/Solution/SolutionStructure.cs` L18

Local names in the expression or body  
[`Dimensions`](SolutionStructure.md#m-dimensions-7)

Expression  `Dimensions.Count`

<a id="m-dimensions-7"></a>

### `Dimensions`

```csharp
public IReadOnlyList<int> Dimensions { get; }
```

`Core/Component/Solution/SolutionStructure.cs` L20

<a id="m-members-8"></a>

### `Members`

```csharp
public IReadOnlyList<SolutionMember> Members { get; }
```

`Core/Component/Solution/SolutionStructure.cs` L22

<a id="m-iscollection-9"></a>

### `IsCollection`

```csharp
public bool IsCollection { get; }
```

`Core/Component/Solution/SolutionStructure.cs` L24

Local names in the expression or body  
[`Shape`](SolutionStructure.md#m-shape-5)

Expression  `Shape != SolutionShape.Singular`

<a id="m-solutionstructure-10"></a>

### `SolutionStructure`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal SolutionStructure( object? source, Type declaredType, Type memberType, SolutionShape shape, int[] dimensions, SolutionMember[] members)
```

`Core/Component/Solution/SolutionStructure.cs` L26–44

Local names in the expression or body  
[`Source`](SolutionStructure.md#m-source-1) · [`DeclaredType`](SolutionStructure.md#m-declaredtype-2) · [`MemberType`](SolutionStructure.md#m-membertype-4) · [`Shape`](SolutionStructure.md#m-shape-5) · [`Dimensions`](SolutionStructure.md#m-dimensions-7) · [`Members`](SolutionStructure.md#m-members-8)
