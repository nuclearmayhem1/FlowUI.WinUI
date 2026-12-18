# `UIFlexGrid.AllocationCache`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Components` · record

Nested record used by `UIFlexGrid`. Rectangular occupancy with spans, competitive allocation, effective geometry and boundary rendering.

Containing type [`UIFlexGrid`](UIFlexGrid.md)

## Declaration

```csharp
private sealed record AllocationCache( UIElement[] Members, UIGridAllocationResult Result);
```

`Components/UIFlexGrid.Geometry.cs` L13–15

**Types named in signatures**  
[`UIElement`](UIElement.md) · [`UIGridAllocationResult`](UIGridAllocationResult.md)

See the declaration above for parameters and constraints. Compiler-generated members are omitted.
