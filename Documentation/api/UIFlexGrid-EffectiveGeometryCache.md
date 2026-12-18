# `UIFlexGrid.EffectiveGeometryCache`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Components` · record

Nested record used by `UIFlexGrid`. Rectangular occupancy with spans, competitive allocation, effective geometry and boundary rendering.

Containing type [`UIFlexGrid`](UIFlexGrid.md)

## Declaration

```csharp
private sealed record EffectiveGeometryCache( AllocationCache Allocation, bool[] Eligibility, UIGridAllocatedBounds[] Bounds);
```

`Components/UIFlexGrid.Geometry.cs` L17–20

**Types named in signatures**  
[`UIGridAllocatedBounds`](UIGridAllocatedBounds.md)

See the declaration above for parameters and constraints. Compiler-generated members are omitted.
