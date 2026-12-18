# `SolutionResolver`

[Index](../Index.md) · [All types](../Glossary.md) · [Choose a representation](../topics/solutions.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component.Solution` · class

Selects an explicit declaration, default, general match or null fallback and validates compatibility.

## Declaration

```csharp
internal static class SolutionResolver
```

`Core/Component/Solution/SolutionResolver.cs` L6–30

**Types named in signatures**  
[`SolutionDeclaration`](SolutionDeclaration.md) · [`SolutionDeclaration<TResult>`](SolutionDeclaration-TResult.md) · [`SolutionDeclaration<TSource, TResult>`](SolutionDeclaration-TSource-TResult.md) · [`SolutionStructure`](SolutionStructure.md)

## Members

**Implementation**  
[`Resolve`](SolutionResolver.md#m-resolve-1)

<a id="m-resolve-1"></a>

### `Resolve`

```csharp
internal static SolutionDeclaration Resolve( SolutionStructure structure, SolutionDeclaration? explicitSolution)
```

`Core/Component/Solution/SolutionResolver.cs` L8–29

Direct throws in source include `InvalidOperationException`.
