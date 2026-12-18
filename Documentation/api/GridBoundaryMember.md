# `GridBoundaryMember`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component.GridLayout` · record

Participant information used to derive the boundaries.

## Declaration

```csharp
internal readonly record struct GridBoundaryMember( UIGridMemberStructure Structure, UIGridAllocatedBounds Allocation, UIGridAllocatedBounds Effective);
```

`Core/Component/GridLayout/GridBoundaryGeometry.cs` L10–13

**Types named in signatures**  
[`UIGridAllocatedBounds`](UIGridAllocatedBounds.md) · [`UIGridMemberStructure`](UIGridMemberStructure.md)

See the declaration above for parameters and constraints. Compiler-generated members are omitted.
