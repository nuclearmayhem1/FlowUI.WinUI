# `CollectionAcquisitions.Acquisition`

[Index](../Index.md) · [All types](../Glossary.md) · [Represent collections](../topics/collections.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component.Collection` · record

Nested record used by `CollectionAcquisitions`. Tracks acquired elements against their parent and ownership version for safe release.

Containing type [`CollectionAcquisitions`](CollectionAcquisitions.md)

## Declaration

```csharp
private sealed record Acquisition( UIContainer Parent, long Version);
```

`Core/Component/Collection/CollectionAcquisitions.cs` L9–11

**Types named in signatures**  
[`UIContainer`](UIContainer.md)

See the declaration above for parameters and constraints. Compiler-generated members are omitted.
