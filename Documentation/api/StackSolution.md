# `StackSolution`

[Index](../Index.md) · [All types](../Glossary.md) · [Choose a representation](../topics/solutions.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Solutions` · class

Default linear collection presentation in a stack.

## Declaration

```csharp
public static class StackSolution
```

`Solutions/StackSolution.cs` L7–32

**Types named in signatures**  
[`SolutionContext`](SolutionContext.md) · [`SolutionDeclaration`](SolutionDeclaration.md) · [`SolutionDeclaration<TResult>`](SolutionDeclaration-TResult.md) · [`SolutionDeclaration<TSource, TResult>`](SolutionDeclaration-TSource-TResult.md) · [`UIStack`](UIStack.md)

## Members

**Public and protected**  
[`Declaration`](StackSolution.md#m-declaration-1)

**Implementation**  
[`Execute`](StackSolution.md#m-execute-2)

<a id="m-declaration-1"></a>

### `Declaration`

```csharp
public static SolutionDeclaration<UIStack> Declaration { get; }
```

`Solutions/StackSolution.cs` L9–13

Local names in the expression or body  
[`Execute`](StackSolution.md#m-execute-2)

<a id="m-execute-2"></a>

### `Execute`

```csharp
private static UIStack Execute(SolutionContext context)
```

`Solutions/StackSolution.cs` L15–31
