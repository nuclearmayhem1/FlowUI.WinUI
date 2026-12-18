# `UIGridPrecedenceGraph`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component.GridSolver` · class

Tracks ordering constraints used by allocation.

## Declaration

```csharp
internal sealed class UIGridPrecedenceGraph
```

`Core/Component/GridSolver/UIGridPrecedenceGraph.cs` L22–117

## Members

**Implementation**  
[`_order`](UIGridPrecedenceGraph.md#m-order-1) · [`_rank`](UIGridPrecedenceGraph.md#m-rank-2) · [`_predecessors`](UIGridPrecedenceGraph.md#m-predecessors-3) · [`_successors`](UIGridPrecedenceGraph.md#m-successors-4) · [`_edges`](UIGridPrecedenceGraph.md#m-edges-5) · [`Count`](UIGridPrecedenceGraph.md#m-count-6) · [`UIGridPrecedenceGraph`](UIGridPrecedenceGraph.md#m-uigridprecedencegraph-7) · [`WithEdges`](UIGridPrecedenceGraph.md#m-withedges-8) · [`Implies`](UIGridPrecedenceGraph.md#m-implies-9) · [`Forward`](UIGridPrecedenceGraph.md#m-forward-10) · [`Backward`](UIGridPrecedenceGraph.md#m-backward-11) · [`SatisfiesEdges`](UIGridPrecedenceGraph.md#m-satisfiesedges-12)

<a id="m-order-1"></a>

### `_order`

```csharp
private readonly int[] _order
```

`Core/Component/GridSolver/UIGridPrecedenceGraph.cs` L24

<a id="m-rank-2"></a>

### `_rank`

```csharp
private readonly int[] _rank
```

`Core/Component/GridSolver/UIGridPrecedenceGraph.cs` L25

<a id="m-predecessors-3"></a>

### `_predecessors`

```csharp
private readonly int[][] _predecessors
```

`Core/Component/GridSolver/UIGridPrecedenceGraph.cs` L26

<a id="m-successors-4"></a>

### `_successors`

```csharp
private readonly int[][] _successors
```

`Core/Component/GridSolver/UIGridPrecedenceGraph.cs` L27

<a id="m-edges-5"></a>

### `_edges`

```csharp
private readonly (int From, int To)[] _edges
```

`Core/Component/GridSolver/UIGridPrecedenceGraph.cs` L28

<a id="m-count-6"></a>

### `Count`

```csharp
internal int Count { get; }
```

`Core/Component/GridSolver/UIGridPrecedenceGraph.cs` L30

Local names in the expression or body  
[`_order`](UIGridPrecedenceGraph.md#m-order-1)

Expression  `_order.Length`

<a id="m-uigridprecedencegraph-7"></a>

### `UIGridPrecedenceGraph`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal UIGridPrecedenceGraph(int[] order, IEnumerable<(int From, int To)> edges)
```

`Core/Component/GridSolver/UIGridPrecedenceGraph.cs` L32–58

Direct throws in source include `ArgumentException`.

Local names in the expression or body  
[`_order`](UIGridPrecedenceGraph.md#m-order-1) · [`_rank`](UIGridPrecedenceGraph.md#m-rank-2) · [`_predecessors`](UIGridPrecedenceGraph.md#m-predecessors-3) · [`_successors`](UIGridPrecedenceGraph.md#m-successors-4) · [`_edges`](UIGridPrecedenceGraph.md#m-edges-5) · [`Count`](UIGridPrecedenceGraph.md#m-count-6)

<a id="m-withedges-8"></a>

### `WithEdges`

```csharp
internal UIGridPrecedenceGraph WithEdges(IEnumerable<(int From, int To)> edges)
```

`Core/Component/GridSolver/UIGridPrecedenceGraph.cs` L60–61

Local names in the expression or body  
[`_order`](UIGridPrecedenceGraph.md#m-order-1) · [`_edges`](UIGridPrecedenceGraph.md#m-edges-5)

<a id="m-implies-9"></a>

### `Implies`

```csharp
internal bool Implies(int from, int to)
```

`Core/Component/GridSolver/UIGridPrecedenceGraph.cs` L63–77

Direct throws in source include `ArgumentOutOfRangeException`.

Local names in the expression or body  
[`_order`](UIGridPrecedenceGraph.md#m-order-1) · [`_rank`](UIGridPrecedenceGraph.md#m-rank-2) · [`_successors`](UIGridPrecedenceGraph.md#m-successors-4) · [`Count`](UIGridPrecedenceGraph.md#m-count-6)

<a id="m-forward-10"></a>

### `Forward`

```csharp
internal double Forward(ReadOnlySpan<double> allocations, Span<double> starts, Span<double> ends)
```

`Core/Component/GridSolver/UIGridPrecedenceGraph.cs` L80–94

Direct throws in source include `ArgumentException`.

Local names in the expression or body  
[`_order`](UIGridPrecedenceGraph.md#m-order-1) · [`_predecessors`](UIGridPrecedenceGraph.md#m-predecessors-3) · [`Count`](UIGridPrecedenceGraph.md#m-count-6)

<a id="m-backward-11"></a>

### `Backward`

```csharp
internal void Backward(ReadOnlySpan<double> allocations, Span<double> suffixes)
```

`Core/Component/GridSolver/UIGridPrecedenceGraph.cs` L96–107

Direct throws in source include `ArgumentException`.

Local names in the expression or body  
[`_order`](UIGridPrecedenceGraph.md#m-order-1) · [`_successors`](UIGridPrecedenceGraph.md#m-successors-4) · [`Count`](UIGridPrecedenceGraph.md#m-count-6)

<a id="m-satisfiesedges-12"></a>

### `SatisfiesEdges`

```csharp
internal bool SatisfiesEdges(ReadOnlySpan<double> starts, ReadOnlySpan<double> ends)
```

`Core/Component/GridSolver/UIGridPrecedenceGraph.cs` L109–116

Direct throws in source include `ArgumentException`.

Local names in the expression or body  
[`_edges`](UIGridPrecedenceGraph.md#m-edges-5) · [`Count`](UIGridPrecedenceGraph.md#m-count-6)
