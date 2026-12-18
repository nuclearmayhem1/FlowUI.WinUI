# `Grid3DSolution`

[Index](../Index.md) · [All types](../Glossary.md) · [Choose a representation](../topics/solutions.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Solutions` · class

Resolves three-dimensional sources into depth planes.

## Declaration

```csharp
public static class Grid3DSolution
```

`Solutions/Grid3DSolution.cs` L7–36

**Types named in signatures**  
[`SolutionContext`](SolutionContext.md) · [`SolutionDeclaration`](SolutionDeclaration.md) · [`SolutionDeclaration<TResult>`](SolutionDeclaration-TResult.md) · [`SolutionDeclaration<TSource, TResult>`](SolutionDeclaration-TSource-TResult.md) · [`UIGrid3D`](UIGrid3D.md)

## Members

**Public and protected**  
[`Declaration`](Grid3DSolution.md#m-declaration-1)

**Implementation**  
[`Execute`](Grid3DSolution.md#m-execute-2)

<a id="m-declaration-1"></a>

### `Declaration`

```csharp
public static SolutionDeclaration<UIGrid3D> Declaration { get; }
```

`Solutions/Grid3DSolution.cs` L9–13

Local names in the expression or body  
[`Execute`](Grid3DSolution.md#m-execute-2)

<a id="m-execute-2"></a>

### `Execute`

```csharp
private static UIGrid3D Execute(SolutionContext context)
```

`Solutions/Grid3DSolution.cs` L15–35
