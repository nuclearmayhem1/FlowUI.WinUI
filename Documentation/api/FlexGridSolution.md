# `FlexGridSolution`

[Index](../Index.md) · [All types](../Glossary.md) · [Choose a representation](../topics/solutions.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Solutions` · class

Builds a flexible occupancy grid from a two-dimensional source.

## Declaration

```csharp
public static class FlexGridSolution
```

`Solutions/FlexGridSolution.cs` L7–34

**Types named in signatures**  
[`SolutionContext`](SolutionContext.md) · [`SolutionDeclaration`](SolutionDeclaration.md) · [`SolutionDeclaration<TResult>`](SolutionDeclaration-TResult.md) · [`SolutionDeclaration<TSource, TResult>`](SolutionDeclaration-TSource-TResult.md) · [`UIFlexGrid`](UIFlexGrid.md)

## Members

**Public and protected**  
[`Declaration`](FlexGridSolution.md#m-declaration-1)

**Implementation**  
[`Execute`](FlexGridSolution.md#m-execute-2)

<a id="m-declaration-1"></a>

### `Declaration`

```csharp
public static SolutionDeclaration<UIFlexGrid> Declaration { get; }
```

`Solutions/FlexGridSolution.cs` L9–13

Local names in the expression or body  
[`Execute`](FlexGridSolution.md#m-execute-2)

<a id="m-execute-2"></a>

### `Execute`

```csharp
private static UIFlexGrid Execute(SolutionContext context)
```

`Solutions/FlexGridSolution.cs` L15–33
