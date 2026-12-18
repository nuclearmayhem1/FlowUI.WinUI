# `UIGridAllocationOutcome`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component.GridSolver` · enum

Solver completion status for the allocation pass.

## Declaration

```csharp
[Flags] internal enum UIGridAllocationOutcome
```

`Core/Component/GridSolver/UIGridAllocationResult.cs` L28–34

## Members

**Implementation**  
[`Completed`](UIGridAllocationOutcome.md#m-completed-1) · [`SearchBudgetExhausted`](UIGridAllocationOutcome.md#m-searchbudgetexhausted-2) · [`NumericallyLimited`](UIGridAllocationOutcome.md#m-numericallylimited-3)

<a id="m-completed-1"></a>

### `Completed`

```csharp
Completed = 0
```

`Core/Component/GridSolver/UIGridAllocationResult.cs` L31

<a id="m-searchbudgetexhausted-2"></a>

### `SearchBudgetExhausted`

```csharp
SearchBudgetExhausted = 1
```

`Core/Component/GridSolver/UIGridAllocationResult.cs` L32

<a id="m-numericallylimited-3"></a>

### `NumericallyLimited`

```csharp
NumericallyLimited = 2
```

`Core/Component/GridSolver/UIGridAllocationResult.cs` L33
