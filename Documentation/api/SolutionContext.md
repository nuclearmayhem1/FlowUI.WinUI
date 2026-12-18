# `SolutionContext`

[Index](../Index.md) · [All types](../Glossary.md) · [Choose a representation](../topics/solutions.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core.Component.Solution` · class

Execution context for one normalized source and delegated member resolution.

## Declaration

```csharp
public sealed class SolutionContext
```

`Core/Component/Solution/SolutionContext.cs` L5–49

**Types named in signatures**  
[`ExpressionParameters`](ExpressionParameters.md) · [`SolutionDeclaration`](SolutionDeclaration.md) · [`SolutionDeclaration<TResult>`](SolutionDeclaration-TResult.md) · [`SolutionDeclaration<TSource, TResult>`](SolutionDeclaration-TSource-TResult.md) · [`SolutionMember`](SolutionMember.md) · [`SolutionStructure`](SolutionStructure.md) · [`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`Structure`](SolutionContext.md#m-structure-2) · [`Parameters`](SolutionContext.md#m-parameters-3) · [`Source`](SolutionContext.md#m-source-4) · [`Depth`](SolutionContext.md#m-depth-5) · [`IsReadOnly`](SolutionContext.md#m-isreadonly-6) · [`Edit`](SolutionContext.md#m-edit-7) · [`ResolveMember`](SolutionContext.md#m-resolvemember-9)

**Implementation**  
[`_resolveMember`](SolutionContext.md#m-resolvemember-1) · [`SolutionContext`](SolutionContext.md#m-solutioncontext-8)

<a id="m-structure-2"></a>

### `Structure`

Use shape, rank, member type and dimensions before deciding how to present nested values.

```csharp
public SolutionStructure Structure { get; }
```

`Core/Component/Solution/SolutionContext.cs` L12

<a id="m-parameters-3"></a>

### `Parameters`

```csharp
public ExpressionParameters Parameters { get; }
```

`Core/Component/Solution/SolutionContext.cs` L13

<a id="m-source-4"></a>

### `Source`

```csharp
public object? Source { get; }
```

`Core/Component/Solution/SolutionContext.cs` L15

Local names in the expression or body  
[`Structure`](SolutionContext.md#m-structure-2)

Expression  `Structure.Source`

<a id="m-depth-5"></a>

### `Depth`

```csharp
public int Depth { get; }
```

`Core/Component/Solution/SolutionContext.cs` L17

<a id="m-isreadonly-6"></a>

### `IsReadOnly`

```csharp
public bool IsReadOnly { get; }
```

`Core/Component/Solution/SolutionContext.cs` L19

<a id="m-edit-7"></a>

### `Edit`

```csharp
public Action<object?>? Edit { get; }
```

`Core/Component/Solution/SolutionContext.cs` L21

<a id="m-resolvemember-9"></a>

### `ResolveMember`

Delegate a normalized member to the solver. Handle omitted output and avoid resolving the same source recursively.

```csharp
public UIElement? ResolveMember( SolutionMember member, SolutionDeclaration? solution = null)
```

`Core/Component/Solution/SolutionContext.cs` L41–48

Local names in the expression or body  
[`_resolveMember`](SolutionContext.md#m-resolvemember-1)

<a id="m-resolvemember-1"></a>

### `_resolveMember`

```csharp
private readonly Func< SolutionMember, SolutionDeclaration?, UIElement?> _resolveMember
```

`Core/Component/Solution/SolutionContext.cs` L7–10

<a id="m-solutioncontext-8"></a>

### `SolutionContext`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal SolutionContext( SolutionStructure structure, int depth, bool isReadOnly, Action<object?>? edit, Func< SolutionMember, SolutionDeclaration?, UIElement?> resolveMember, ExpressionParameters? parameters = null)
```

`Core/Component/Solution/SolutionContext.cs` L23–39

Local names in the expression or body  
[`_resolveMember`](SolutionContext.md#m-resolvemember-1) · [`Structure`](SolutionContext.md#m-structure-2) · [`Parameters`](SolutionContext.md#m-parameters-3) · [`Depth`](SolutionContext.md#m-depth-5) · [`IsReadOnly`](SolutionContext.md#m-isreadonly-6) · [`Edit`](SolutionContext.md#m-edit-7)
