# `WindowLayerHost.Entry`

[Index](../Index.md) · [All types](../Glossary.md) · [Place an overlay](../topics/layers.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Rendering` · class

Nested class used by `WindowLayerHost`. Coordinates anchored presentations within a FlowUI-managed native window.

Containing type [`WindowLayerHost`](WindowLayerHost.md)

## Declaration

```csharp
internal sealed class Entry : IDisposable
```

`Rendering/WindowLayerHost.cs` L239–311

**Types named in signatures**  
[`ReactiveEffect`](ReactiveEffect.md) · [`UILayer`](UILayer.md)

## Members

**Implementation**  
[`_host`](WindowLayerHost-Entry.md#m-host-1) · [`_effects`](WindowLayerHost-Entry.md#m-effects-2) · [`_disposed`](WindowLayerHost-Entry.md#m-disposed-3) · [`Owner`](WindowLayerHost-Entry.md#m-owner-4) · [`OwnerNative`](WindowLayerHost-Entry.md#m-ownernative-5) · [`Layer`](WindowLayerHost-Entry.md#m-layer-6) · [`Root`](WindowLayerHost-Entry.md#m-root-7) · [`Surface`](WindowLayerHost-Entry.md#m-surface-8) · [`Sequence`](WindowLayerHost-Entry.md#m-sequence-9) · [`Visit`](WindowLayerHost-Entry.md#m-visit-10) · [`Available`](WindowLayerHost-Entry.md#m-available-11) · [`Entry`](WindowLayerHost-Entry.md#m-entry-12) · [`Changed`](WindowLayerHost-Entry.md#m-changed-13) · [`Replace`](WindowLayerHost-Entry.md#m-replace-14) · [`Dispose`](WindowLayerHost-Entry.md#m-dispose-15)

<a id="m-host-1"></a>

### `_host`

```csharp
private readonly WindowLayerHost _host
```

`Rendering/WindowLayerHost.cs` L241

<a id="m-effects-2"></a>

### `_effects`

```csharp
private readonly List<ReactiveEffect> _effects
```

`Rendering/WindowLayerHost.cs` L242

<a id="m-disposed-3"></a>

### `_disposed`

```csharp
private bool _disposed
```

`Rendering/WindowLayerHost.cs` L243

<a id="m-owner-4"></a>

### `Owner`

```csharp
internal FlowElement Owner { get; }
```

`Rendering/WindowLayerHost.cs` L244

<a id="m-ownernative-5"></a>

### `OwnerNative`

```csharp
internal FrameworkElement OwnerNative { get; }
```

`Rendering/WindowLayerHost.cs` L245

<a id="m-layer-6"></a>

### `Layer`

```csharp
internal UILayer Layer { get; }
```

`Rendering/WindowLayerHost.cs` L246

<a id="m-root-7"></a>

### `Root`

```csharp
internal FlowElement Root { get; private set; }
```

`Rendering/WindowLayerHost.cs` L247

<a id="m-surface-8"></a>

### `Surface`

```csharp
internal LayerSurface Surface { get; }
```

`Rendering/WindowLayerHost.cs` L248

<a id="m-sequence-9"></a>

### `Sequence`

```csharp
internal long Sequence { get; set; }
```

`Rendering/WindowLayerHost.cs` L249

<a id="m-visit-10"></a>

### `Visit`

```csharp
internal int Visit { get; set; }
```

`Rendering/WindowLayerHost.cs` L250

<a id="m-available-11"></a>

### `Available`

```csharp
internal bool Available { get; set; }
```

`Rendering/WindowLayerHost.cs` L251

<a id="m-entry-12"></a>

### `Entry`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal Entry(WindowLayerHost host, FlowElement owner, FrameworkElement ownerNative, UILayer layer, FlowElement root, FrameworkElement rootHost, long sequence)
```

`Rendering/WindowLayerHost.cs` L253–284

Local names in the expression or body  
[`_host`](WindowLayerHost-Entry.md#m-host-1) · [`_effects`](WindowLayerHost-Entry.md#m-effects-2) · [`Owner`](WindowLayerHost-Entry.md#m-owner-4) · [`OwnerNative`](WindowLayerHost-Entry.md#m-ownernative-5) · [`Layer`](WindowLayerHost-Entry.md#m-layer-6) · [`Root`](WindowLayerHost-Entry.md#m-root-7) · [`Surface`](WindowLayerHost-Entry.md#m-surface-8) · [`Sequence`](WindowLayerHost-Entry.md#m-sequence-9) · [`Changed`](WindowLayerHost-Entry.md#m-changed-13) · [`Dispose`](WindowLayerHost-Entry.md#m-dispose-15)

<a id="m-changed-13"></a>

### `Changed`

```csharp
private void Changed()
```

`Rendering/WindowLayerHost.cs` L286–290

Local names in the expression or body  
[`_host`](WindowLayerHost-Entry.md#m-host-1) · [`Layer`](WindowLayerHost-Entry.md#m-layer-6) · [`Surface`](WindowLayerHost-Entry.md#m-surface-8)

<a id="m-replace-14"></a>

### `Replace`

```csharp
internal void Replace(FlowElement next, FrameworkElement rootHost)
```

`Rendering/WindowLayerHost.cs` L292–296

Local names in the expression or body  
[`Root`](WindowLayerHost-Entry.md#m-root-7) · [`Surface`](WindowLayerHost-Entry.md#m-surface-8)

<a id="m-dispose-15"></a>

### `Dispose`

```csharp
public void Dispose()
```

`Rendering/WindowLayerHost.cs` L298–310

Local names in the expression or body  
[`_host`](WindowLayerHost-Entry.md#m-host-1) · [`_effects`](WindowLayerHost-Entry.md#m-effects-2) · [`_disposed`](WindowLayerHost-Entry.md#m-disposed-3) · [`Layer`](WindowLayerHost-Entry.md#m-layer-6) · [`Surface`](WindowLayerHost-Entry.md#m-surface-8) · [`Changed`](WindowLayerHost-Entry.md#m-changed-13)
