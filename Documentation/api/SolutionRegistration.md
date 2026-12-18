# `SolutionRegistration`

[Index](../Index.md) · [All types](../Glossary.md) · [Choose a representation](../topics/solutions.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core.Component.Solution` · class

Handle for removing a specific default or general rule.

## Declaration

```csharp
public sealed class SolutionRegistration
```

`Core/Component/Solution/SolutionRegistration.cs` L5–21

**Types named in signatures**  
[`SolutionDeclaration`](SolutionDeclaration.md) · [`SolutionDeclaration<TResult>`](SolutionDeclaration-TResult.md) · [`SolutionDeclaration<TSource, TResult>`](SolutionDeclaration-TSource-TResult.md) · [`SolutionPattern`](SolutionPattern.md)

## Members

**Public and protected**  
[`Pattern`](SolutionRegistration.md#m-pattern-1) · [`Solution`](SolutionRegistration.md#m-solution-2)

**Implementation**  
[`SolutionRegistration`](SolutionRegistration.md#m-solutionregistration-3)

<a id="m-pattern-1"></a>

### `Pattern`

```csharp
public SolutionPattern Pattern { get; }
```

`Core/Component/Solution/SolutionRegistration.cs` L7

<a id="m-solution-2"></a>

### `Solution`

```csharp
public SolutionDeclaration Solution { get; }
```

`Core/Component/Solution/SolutionRegistration.cs` L9

<a id="m-solutionregistration-3"></a>

### `SolutionRegistration`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal SolutionRegistration( SolutionPattern pattern, SolutionDeclaration solution)
```

`Core/Component/Solution/SolutionRegistration.cs` L11–20

Local names in the expression or body  
[`Pattern`](SolutionRegistration.md#m-pattern-1) · [`Solution`](SolutionRegistration.md#m-solution-2)
