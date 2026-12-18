# `IExplicitExpression`

[Index](../Index.md) · [All types](../Glossary.md) · [Choose a representation](../topics/solutions.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component` · interface

Erased access to an explicit source and solution at composition time.

## Declaration

```csharp
internal interface IExplicitExpression
```

`Core/Component/ExplicitExpression.cs` L6–11

**Types named in signatures**  
[`SolutionDeclaration`](SolutionDeclaration.md) · [`SolutionDeclaration<TResult>`](SolutionDeclaration-TResult.md) · [`SolutionDeclaration<TSource, TResult>`](SolutionDeclaration-TSource-TResult.md)

## Members

**Implementation**  
[`Source`](IExplicitExpression.md#m-source-1) · [`SourceType`](IExplicitExpression.md#m-sourcetype-2) · [`Solution`](IExplicitExpression.md#m-solution-3)

<a id="m-source-1"></a>

### `Source`

```csharp
object? Source { get; }
```

`Core/Component/ExplicitExpression.cs` L8

<a id="m-sourcetype-2"></a>

### `SourceType`

```csharp
Type SourceType { get; }
```

`Core/Component/ExplicitExpression.cs` L9

<a id="m-solution-3"></a>

### `Solution`

```csharp
SolutionDeclaration Solution { get; }
```

`Core/Component/ExplicitExpression.cs` L10
