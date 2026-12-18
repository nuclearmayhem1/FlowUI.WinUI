# `UIGridAllocationSolver.Candidate`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component.GridSolver` · record

Nested record used by `UIGridAllocationSolver`. Coordinates competition, progression, reconciliation, redistribution and finalization.

Containing type [`UIGridAllocationSolver`](UIGridAllocationSolver.md)

## Declaration

```csharp
private sealed record Candidate(UIGridPrecedenceGraph XGraph, UIGridPrecedenceGraph YGraph, ProgressionResult X, ProgressionResult Y, UIGridAllocatedBounds[] Bounds, double[] Score);
```

`Core/Component/GridSolver/UIGridAllocationSolver.CrossAxis.cs` L25–26

**Types named in signatures**  
[`UIGridAllocatedBounds`](UIGridAllocatedBounds.md) · [`UIGridPrecedenceGraph`](UIGridPrecedenceGraph.md)

See the declaration above for parameters and constraints. Compiler-generated members are omitted.
