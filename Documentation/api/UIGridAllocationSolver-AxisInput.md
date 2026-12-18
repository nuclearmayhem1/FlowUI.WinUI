# `UIGridAllocationSolver.AxisInput`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component.GridSolver` · record

Nested record used by `UIGridAllocationSolver`. Coordinates competition, progression, reconciliation, redistribution and finalization.

Containing type [`UIGridAllocationSolver`](UIGridAllocationSolver.md)

## Declaration

```csharp
private sealed record AxisInput(double[] Weights, double[] Demands, UIGridPrecedenceGraph Graph);
```

`Core/Component/GridSolver/UIGridAllocationSolver.Competition.cs` L24

**Types named in signatures**  
[`UIGridPrecedenceGraph`](UIGridPrecedenceGraph.md)

See the declaration above for parameters and constraints. Compiler-generated members are omitted.
