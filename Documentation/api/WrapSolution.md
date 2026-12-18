# `WrapSolution`

[Index](../Index.md) · [All types](../Glossary.md) · [Choose a representation](../topics/solutions.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Solutions` · class

Alternate linear collection presentation with line wrapping.

## Declaration

```csharp
public static class WrapSolution
```

`Solutions/WrapSolution.cs` L7–32

**Types named in signatures**  
[`SolutionContext`](SolutionContext.md) · [`SolutionDeclaration`](SolutionDeclaration.md) · [`SolutionDeclaration<TResult>`](SolutionDeclaration-TResult.md) · [`SolutionDeclaration<TSource, TResult>`](SolutionDeclaration-TSource-TResult.md) · [`UIWrap`](UIWrap.md)

## Members

**Public and protected**  
[`Declaration`](WrapSolution.md#m-declaration-1)

**Implementation**  
[`Execute`](WrapSolution.md#m-execute-2)

<a id="m-declaration-1"></a>

### `Declaration`

```csharp
public static SolutionDeclaration<UIWrap> Declaration { get; }
```

`Solutions/WrapSolution.cs` L9–13

Local names in the expression or body  
[`Execute`](WrapSolution.md#m-execute-2)

<a id="m-execute-2"></a>

### `Execute`

```csharp
private static UIWrap Execute(SolutionContext context)
```

`Solutions/WrapSolution.cs` L15–31
