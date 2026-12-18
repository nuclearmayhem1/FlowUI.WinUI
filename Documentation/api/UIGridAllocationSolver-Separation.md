# `UIGridAllocationSolver.Separation`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component.GridSolver` · record

Nested record used by `UIGridAllocationSolver`. Coordinates competition, progression, reconciliation, redistribution and finalization.

Containing type [`UIGridAllocationSolver`](UIGridAllocationSolver.md)

## Declaration

```csharp
private readonly record struct Separation(int XFrom, int XTo, int YFrom, int YTo);
```

`Core/Component/GridSolver/UIGridAllocationSolver.CrossAxis.cs` L24

See the declaration above for parameters and constraints. Compiler-generated members are omitted.
