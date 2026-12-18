# `UILayerCollection.MountedLayer`

[Index](../Index.md) · [All types](../Glossary.md) · [Place an overlay](../topics/layers.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core` · record

Nested record used by `UILayerCollection`. Maintains owned layers and connects visible presentations to a window.

Containing type [`UILayerCollection`](UILayerCollection.md)

## Declaration

```csharp
private sealed record MountedLayer(WindowLayerHost.Entry SurfaceEntry, FrameworkElement RootHost);
```

`Core/Elements/UILayerCollection.cs` L229

**Types named in signatures**  
[`WindowLayerHost`](WindowLayerHost.md)

See the declaration above for parameters and constraints. Compiler-generated members are omitted.
