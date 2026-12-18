# `UIGridAllocationResult`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component.GridSolver` · class

Carries allocation output and status into later geometry work.

## Declaration

```csharp
internal sealed class UIGridAllocationResult
```

`Core/Component/GridSolver/UIGridAllocationResult.cs` L36–46

**Types named in signatures**  
[`UIGridAllocatedBounds`](UIGridAllocatedBounds.md) · [`UIGridAllocationOutcome`](UIGridAllocationOutcome.md)

## Members

**Implementation**  
[`Bounds`](UIGridAllocationResult.md#m-bounds-1) · [`Outcome`](UIGridAllocationResult.md#m-outcome-2) · [`UIGridAllocationResult`](UIGridAllocationResult.md#m-uigridallocationresult-3)

<a id="m-bounds-1"></a>

### `Bounds`

```csharp
internal IReadOnlyList<UIGridAllocatedBounds> Bounds { get; }
```

`Core/Component/GridSolver/UIGridAllocationResult.cs` L38

<a id="m-outcome-2"></a>

### `Outcome`

```csharp
internal UIGridAllocationOutcome Outcome { get; }
```

`Core/Component/GridSolver/UIGridAllocationResult.cs` L39

<a id="m-uigridallocationresult-3"></a>

### `UIGridAllocationResult`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal UIGridAllocationResult(UIGridAllocatedBounds[] bounds, UIGridAllocationOutcome outcome)
```

`Core/Component/GridSolver/UIGridAllocationResult.cs` L41–45

Local names in the expression or body  
[`Bounds`](UIGridAllocationResult.md#m-bounds-1) · [`Outcome`](UIGridAllocationResult.md#m-outcome-2)
