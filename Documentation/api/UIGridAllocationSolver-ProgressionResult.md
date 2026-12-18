# `UIGridAllocationSolver.ProgressionResult`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component.GridSolver` · record

Nested record used by `UIGridAllocationSolver`. Coordinates competition, progression, reconciliation, redistribution and finalization.

Containing type [`UIGridAllocationSolver`](UIGridAllocationSolver.md)

## Declaration

```csharp
private sealed record ProgressionResult(double[] Allocations, UIGridAllocationOutcome Outcome);
```

`Core/Component/GridSolver/UIGridAllocationSolver.Progression.cs` L22

**Types named in signatures**  
[`UIGridAllocationOutcome`](UIGridAllocationOutcome.md)

See the declaration above for parameters and constraints. Compiler-generated members are omitted.
