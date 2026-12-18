# `UILayerCollection.Presentation`

[Index](../Index.md) · [All types](../Glossary.md) · [Place an overlay](../topics/layers.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core` · class

Nested class used by `UILayerCollection`. Maintains owned layers and connects visible presentations to a window.

Containing type [`UILayerCollection`](UILayerCollection.md)

## Declaration

```csharp
private sealed class Presentation(FrameworkElement native, object scope)
```

`Core/Elements/UILayerCollection.cs` L231–236

**Types named in signatures**  
[`UILayer`](UILayer.md)

## Members

**Implementation**  
[`Native`](UILayerCollection-Presentation.md#m-native-1) · [`Scope`](UILayerCollection-Presentation.md#m-scope-2) · [`Entries`](UILayerCollection-Presentation.md#m-entries-3)

<a id="m-native-1"></a>

### `Native`

Registers native configuration while retaining the fluent logical receiver. Keep callbacks safe to repeat.

```csharp
internal FrameworkElement Native { get; }
```

`Core/Elements/UILayerCollection.cs` L233

<a id="m-scope-2"></a>

### `Scope`

```csharp
internal object Scope { get; }
```

`Core/Elements/UILayerCollection.cs` L234

<a id="m-entries-3"></a>

### `Entries`

```csharp
internal Dictionary<UILayer, MountedLayer> Entries { get; }
```

`Core/Elements/UILayerCollection.cs` L235
