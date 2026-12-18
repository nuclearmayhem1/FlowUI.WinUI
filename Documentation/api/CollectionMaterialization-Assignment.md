# `CollectionMaterialization.Assignment`

[Index](../Index.md) · [All types](../Glossary.md) · [Represent collections](../topics/collections.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component.Collection` · record

Nested record used by `CollectionMaterialization`. Stages writable source-slot assignments during unconfigured element materialization.

Containing type [`CollectionMaterialization`](CollectionMaterialization.md)

## Declaration

```csharp
private sealed record Assignment( CollectionSourceSlot Slot, object? Previous, UIElement Value);
```

`Core/Component/Collection/CollectionMaterialization.cs` L9–12

**Types named in signatures**  
[`CollectionSourceSlot`](CollectionSourceSlot.md) · [`UIElement`](UIElement.md)

See the declaration above for parameters and constraints. Compiler-generated members are omitted.
