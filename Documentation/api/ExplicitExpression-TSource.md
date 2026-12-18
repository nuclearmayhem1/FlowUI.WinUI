# `ExplicitExpression<TSource>`

[Index](../Index.md) · [All types](../Glossary.md) · [Choose a representation](../topics/solutions.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core.Component` · struct

Pairs a source with a deferred solution choice. A second generic parameter preserves result typing.

## Declaration

```csharp
public readonly struct ExplicitExpression<TSource> : IExplicitExpression
```

`Core/Component/ExplicitExpression.cs` L13–43

**Types named in signatures**  
[`IExplicitExpression`](IExplicitExpression.md) · [`SolutionDeclaration`](SolutionDeclaration.md) · [`SolutionDeclaration<TResult>`](SolutionDeclaration-TResult.md) · [`SolutionDeclaration<TSource, TResult>`](SolutionDeclaration-TSource-TResult.md)

## Members

**Public and protected**  
[`Source`](ExplicitExpression-TSource.md#m-source-3) · [`Solution`](ExplicitExpression-TSource.md#m-solution-4)

**Implementation**  
[`_solution`](ExplicitExpression-TSource.md#m-solution-1) · [`_sourceType`](ExplicitExpression-TSource.md#m-sourcetype-2) · [`SourceType`](ExplicitExpression-TSource.md#m-sourcetype-5) · [`ExplicitExpression`](ExplicitExpression-TSource.md#m-explicitexpression-6)

<a id="m-source-3"></a>

### `Source`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public TSource Source { get; }
```

`Core/Component/ExplicitExpression.cs` L17

```csharp
object? IExplicitExpression.Source { get; }
```

`Core/Component/ExplicitExpression.cs` L19

Expression  `Source`

<a id="m-solution-4"></a>

### `Solution`

```csharp
public SolutionDeclaration Solution { get; }
```

`Core/Component/ExplicitExpression.cs` L18

Direct throws in source include `LogicalContractException`.

Local names in the expression or body  
[`_solution`](ExplicitExpression-TSource.md#m-solution-1)

Expression  `_solution ?? throw new LogicalContractException("An explicit expression has no solution declaration.")`

<a id="m-solution-1"></a>

### `_solution`

```csharp
private readonly SolutionDeclaration? _solution
```

`Core/Component/ExplicitExpression.cs` L15

<a id="m-sourcetype-2"></a>

### `_sourceType`

```csharp
private readonly Type? _sourceType
```

`Core/Component/ExplicitExpression.cs` L16

<a id="m-sourcetype-5"></a>

### `SourceType`

```csharp
Type IExplicitExpression.SourceType { get; }
```

`Core/Component/ExplicitExpression.cs` L20

Local names in the expression or body  
[`_sourceType`](ExplicitExpression-TSource.md#m-sourcetype-2)

Expression  `_sourceType ?? typeof(TSource)`

<a id="m-explicitexpression-6"></a>

### `ExplicitExpression`

Construction options. Check the defaults and any delegation to another constructor below.

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
internal ExplicitExpression(TSource source, SolutionDeclaration solution)
```

`Core/Component/ExplicitExpression.cs` L22–34

Local names in the expression or body  
[`_solution`](ExplicitExpression-TSource.md#m-solution-1) · [`_sourceType`](ExplicitExpression-TSource.md#m-sourcetype-2) · [`Source`](ExplicitExpression-TSource.md#m-source-3) · [`Solution`](ExplicitExpression-TSource.md#m-solution-4) · [`SourceType`](ExplicitExpression-TSource.md#m-sourcetype-5)

```csharp
internal ExplicitExpression(TSource source, Type sourceType, SolutionDeclaration solution)
```

`Core/Component/ExplicitExpression.cs` L36–42

Local names in the expression or body  
[`_solution`](ExplicitExpression-TSource.md#m-solution-1) · [`_sourceType`](ExplicitExpression-TSource.md#m-sourcetype-2) · [`Source`](ExplicitExpression-TSource.md#m-source-3)
