# `ExplicitExpression<TSource, TResult>`

[Index](../Index.md) · [All types](../Glossary.md) · [Choose a representation](../topics/solutions.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core.Component` · struct

Pairs a source with a deferred solution choice. A second generic parameter preserves result typing.

## Declaration

```csharp
public readonly struct ExplicitExpression<TSource, TResult> : IExplicitExpression where TResult : UIElement
```

`Core/Component/ExplicitExpression.cs` L45–60

**Types named in signatures**  
[`IExplicitExpression`](IExplicitExpression.md) · [`SolutionDeclaration`](SolutionDeclaration.md) · [`SolutionDeclaration<TResult>`](SolutionDeclaration-TResult.md) · [`SolutionDeclaration<TSource, TResult>`](SolutionDeclaration-TSource-TResult.md) · [`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`Source`](ExplicitExpression-TSource-TResult.md#m-source-2) · [`Solution`](ExplicitExpression-TSource-TResult.md#m-solution-3)

**Implementation**  
[`_solution`](ExplicitExpression-TSource-TResult.md#m-solution-1) · [`SourceType`](ExplicitExpression-TSource-TResult.md#m-sourcetype-4) · [`ExplicitExpression`](ExplicitExpression-TSource-TResult.md#m-explicitexpression-5)

<a id="m-source-2"></a>

### `Source`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public TSource Source { get; }
```

`Core/Component/ExplicitExpression.cs` L48

```csharp
object? IExplicitExpression.Source { get; }
```

`Core/Component/ExplicitExpression.cs` L50

Expression  `Source`

<a id="m-solution-3"></a>

### `Solution`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public SolutionDeclaration<TResult> Solution { get; }
```

`Core/Component/ExplicitExpression.cs` L49

Direct throws in source include `LogicalContractException`.

Local names in the expression or body  
[`_solution`](ExplicitExpression-TSource-TResult.md#m-solution-1)

Expression  `_solution ?? throw new LogicalContractException("An explicit expression has no solution declaration.")`

```csharp
SolutionDeclaration IExplicitExpression.Solution { get; }
```

`Core/Component/ExplicitExpression.cs` L52

Expression  `Solution`

<a id="m-solution-1"></a>

### `_solution`

```csharp
private readonly SolutionDeclaration<TResult>? _solution
```

`Core/Component/ExplicitExpression.cs` L47

<a id="m-sourcetype-4"></a>

### `SourceType`

```csharp
Type IExplicitExpression.SourceType { get; }
```

`Core/Component/ExplicitExpression.cs` L51

Expression  `typeof(TSource)`

<a id="m-explicitexpression-5"></a>

### `ExplicitExpression`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal ExplicitExpression(TSource source, SolutionDeclaration<TResult> solution)
```

`Core/Component/ExplicitExpression.cs` L54–59

Local names in the expression or body  
[`_solution`](ExplicitExpression-TSource-TResult.md#m-solution-1) · [`Source`](ExplicitExpression-TSource-TResult.md#m-source-2)
