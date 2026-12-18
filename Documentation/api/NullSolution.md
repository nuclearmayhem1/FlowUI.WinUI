# `NullSolution`

[Index](../Index.md) · [All types](../Glossary.md) · [Choose a representation](../topics/solutions.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Solutions` · class

Fallback declaration for a null source.

## Declaration

```csharp
public static class NullSolution
```

`Solutions/NullSolution.cs` L8–27

**Types named in signatures**  
[`SolutionContext`](SolutionContext.md) · [`SolutionDeclaration`](SolutionDeclaration.md) · [`SolutionDeclaration<TResult>`](SolutionDeclaration-TResult.md) · [`SolutionDeclaration<TSource, TResult>`](SolutionDeclaration-TSource-TResult.md) · [`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`Declaration`](NullSolution.md#m-declaration-1)

**Implementation**  
[`Execute`](NullSolution.md#m-execute-2)

<a id="m-declaration-1"></a>

### `Declaration`

```csharp
public static SolutionDeclaration Declaration { get; }
```

`Solutions/NullSolution.cs` L10–16

Local names in the expression or body  
[`Execute`](NullSolution.md#m-execute-2)

<a id="m-execute-2"></a>

### `Execute`

```csharp
private static UIElement Execute(SolutionContext context)
```

`Solutions/NullSolution.cs` L18–26
