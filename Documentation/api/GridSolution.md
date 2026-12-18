# `GridSolution`

[Index](../Index.md) · [All types](../Glossary.md) · [Choose a representation](../topics/solutions.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Solutions` · class

Builds an ordinary grid from a rectangular two-dimensional source.

## Declaration

```csharp
public static class GridSolution
```

`Solutions/GridSolution.cs` L7–34

**Types named in signatures**  
[`SolutionContext`](SolutionContext.md) · [`SolutionDeclaration`](SolutionDeclaration.md) · [`SolutionDeclaration<TResult>`](SolutionDeclaration-TResult.md) · [`SolutionDeclaration<TSource, TResult>`](SolutionDeclaration-TSource-TResult.md) · [`UIGrid`](UIGrid.md)

## Members

**Public and protected**  
[`Declaration`](GridSolution.md#m-declaration-1)

**Implementation**  
[`Execute`](GridSolution.md#m-execute-2)

<a id="m-declaration-1"></a>

### `Declaration`

```csharp
public static SolutionDeclaration<UIGrid> Declaration { get; }
```

`Solutions/GridSolution.cs` L9–13

Local names in the expression or body  
[`Execute`](GridSolution.md#m-execute-2)

<a id="m-execute-2"></a>

### `Execute`

```csharp
private static UIGrid Execute(SolutionContext context)
```

`Solutions/GridSolution.cs` L15–33
