# `SolutionPipeline`

[Index](../Index.md) · [All types](../Glossary.md) · [Choose a representation](../topics/solutions.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component.Solution` · class

Checks recursion, executes declarations and protects result and identity contracts.

## Declaration

```csharp
internal sealed class SolutionPipeline
```

`Core/Component/Solution/SolutionPipeline.cs` L8–273

**Types named in signatures**  
[`CollectionAcquisitions`](CollectionAcquisitions.md) · [`CollectionMaterialization`](CollectionMaterialization.md) · [`CollectionSolutionResult`](CollectionSolutionResult.md) · [`ExpressionParameters`](ExpressionParameters.md) · [`SolutionDeclaration`](SolutionDeclaration.md) · [`SolutionDeclaration<TResult>`](SolutionDeclaration-TResult.md) · [`SolutionDeclaration<TSource, TResult>`](SolutionDeclaration-TSource-TResult.md) · [`SolutionMember`](SolutionMember.md) · [`SolutionStructure`](SolutionStructure.md) · [`UIElement`](UIElement.md)

## Members

**Implementation**  
[`_activeSources`](SolutionPipeline.md#m-activesources-1) · [`_acquisitions`](SolutionPipeline.md#m-acquisitions-2) · [`_materialization`](SolutionPipeline.md#m-materialization-3) · [`SolutionPipeline`](SolutionPipeline.md#m-solutionpipeline-4) · [`Solve`](SolutionPipeline.md#m-solve-5) · [`SolveCollection`](SolutionPipeline.md#m-solvecollection-6) · [`Execute`](SolutionPipeline.md#m-execute-7) · [`RegisterMembers`](SolutionPipeline.md#m-registermembers-8) · [`ResolveMember`](SolutionPipeline.md#m-resolvemember-9)

<a id="m-activesources-1"></a>

### `_activeSources`

```csharp
private readonly HashSet<object> _activeSources
```

`Core/Component/Solution/SolutionPipeline.cs` L10–11

<a id="m-acquisitions-2"></a>

### `_acquisitions`

```csharp
private readonly CollectionAcquisitions? _acquisitions
```

`Core/Component/Solution/SolutionPipeline.cs` L13

<a id="m-materialization-3"></a>

### `_materialization`

```csharp
private CollectionMaterialization? _materialization
```

`Core/Component/Solution/SolutionPipeline.cs` L15

<a id="m-solutionpipeline-4"></a>

### `SolutionPipeline`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
private SolutionPipeline( CollectionAcquisitions? acquisitions = null)
```

`Core/Component/Solution/SolutionPipeline.cs` L17–21

Local names in the expression or body  
[`_acquisitions`](SolutionPipeline.md#m-acquisitions-2)

<a id="m-solve-5"></a>

### `Solve`

```csharp
internal static UIElement Solve( object? source, Type? declaredType = null, SolutionDeclaration? explicitSolution = null, bool isReadOnly = true, Action<object?>? edit = null, ExpressionParameters? parameters = null)
```

`Core/Component/Solution/SolutionPipeline.cs` L23–43

Local names in the expression or body  
[`SolutionPipeline`](SolutionPipeline.md#m-solutionpipeline-4) · [`Execute`](SolutionPipeline.md#m-execute-7)

<a id="m-solvecollection-6"></a>

### `SolveCollection`

```csharp
internal static CollectionSolutionResult SolveCollection( object source, Type declaredType, SolutionDeclaration? explicitSolution = null, bool isReadOnly = true, Action<object?>? edit = null, ExpressionParameters? parameters = null)
```

`Core/Component/Solution/SolutionPipeline.cs` L45–92

Direct throws in source include `AggregateException`.

Local names in the expression or body  
[`_materialization`](SolutionPipeline.md#m-materialization-3) · [`SolutionPipeline`](SolutionPipeline.md#m-solutionpipeline-4) · [`Execute`](SolutionPipeline.md#m-execute-7)

<a id="m-execute-7"></a>

### `Execute`

```csharp
private UIElement Execute( object? source, Type? declaredType, SolutionDeclaration? explicitSolution, bool isReadOnly, Action<object?>? edit, int depth = 0, ExpressionParameters? parameters = null)
```

`Core/Component/Solution/SolutionPipeline.cs` L94–192

Direct throws in source include `InvalidOperationException`, `LogicalContractException`.

Local names in the expression or body  
[`_activeSources`](SolutionPipeline.md#m-activesources-1) · [`_acquisitions`](SolutionPipeline.md#m-acquisitions-2) · [`RegisterMembers`](SolutionPipeline.md#m-registermembers-8) · [`ResolveMember`](SolutionPipeline.md#m-resolvemember-9)

<a id="m-registermembers-8"></a>

### `RegisterMembers`

```csharp
private void RegisterMembers( SolutionStructure structure)
```

`Core/Component/Solution/SolutionPipeline.cs` L194–204

Local names in the expression or body  
[`_acquisitions`](SolutionPipeline.md#m-acquisitions-2)

<a id="m-resolvemember-9"></a>

### `ResolveMember`

```csharp
private UIElement ResolveMember( SolutionStructure structure, SolutionMember member, SolutionDeclaration? explicitSolution, bool isReadOnly, int depth)
```

`Core/Component/Solution/SolutionPipeline.cs` L207–271

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_acquisitions`](SolutionPipeline.md#m-acquisitions-2) · [`_materialization`](SolutionPipeline.md#m-materialization-3) · [`Execute`](SolutionPipeline.md#m-execute-7)
