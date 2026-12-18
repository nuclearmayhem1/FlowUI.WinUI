# `SolutionMember`

[Index](../Index.md) · [All types](../Glossary.md) · [Choose a representation](../topics/solutions.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core.Component.Solution` · class

One member of a normalized structure, including its source coordinates and type.

## Declaration

```csharp
public sealed class SolutionMember
```

`Core/Component/Solution/SolutionMember.cs` L6–26

## Members

**Public and protected**  
[`Value`](SolutionMember.md#m-value-1) · [`DeclaredType`](SolutionMember.md#m-declaredtype-2) · [`RuntimeType`](SolutionMember.md#m-runtimetype-3) · [`Coordinates`](SolutionMember.md#m-coordinates-4)

**Implementation**  
[`SolutionMember`](SolutionMember.md#m-solutionmember-5)

<a id="m-value-1"></a>

### `Value`

```csharp
public object? Value { get; }
```

`Core/Component/Solution/SolutionMember.cs` L8

<a id="m-declaredtype-2"></a>

### `DeclaredType`

```csharp
public Type DeclaredType { get; }
```

`Core/Component/Solution/SolutionMember.cs` L10

<a id="m-runtimetype-3"></a>

### `RuntimeType`

```csharp
public Type? RuntimeType { get; }
```

`Core/Component/Solution/SolutionMember.cs` L12

Local names in the expression or body  
[`Value`](SolutionMember.md#m-value-1)

Expression  `Value?.GetType()`

<a id="m-coordinates-4"></a>

### `Coordinates`

Use normalized positions when resolving nested members. Account for lower bounds if directly indexing CLR arrays.

```csharp
public IReadOnlyList<int> Coordinates { get; }
```

`Core/Component/Solution/SolutionMember.cs` L14

<a id="m-solutionmember-5"></a>

### `SolutionMember`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal SolutionMember( object? value, Type declaredType, int[] coordinates)
```

`Core/Component/Solution/SolutionMember.cs` L16–25

Local names in the expression or body  
[`Value`](SolutionMember.md#m-value-1) · [`DeclaredType`](SolutionMember.md#m-declaredtype-2) · [`Coordinates`](SolutionMember.md#m-coordinates-4)
