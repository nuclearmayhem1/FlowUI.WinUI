# `WindowLayerHost`

[Index](../Index.md) · [All types](../Glossary.md) · [Place an overlay](../topics/layers.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Rendering` · class

Coordinates anchored presentations within a FlowUI-managed native window.

Nested declarations  
[`WindowLayerHost.Entry`](WindowLayerHost-Entry.md) · [`WindowLayerHost.LayerSurface`](WindowLayerHost-LayerSurface.md)

## Declaration

```csharp
internal sealed class WindowLayerHost : Panel, IDisposable
```

`Rendering/WindowLayerHost.cs` L18–529

**Types named in signatures**  
[`UILayer`](UILayer.md) · [`UIWindow`](UIWindow.md)

## Members

**Implementation**  
[`_window`](WindowLayerHost.md#m-window-1) · [`_overlay`](WindowLayerHost.md#m-overlay-2) · [`_entries`](WindowLayerHost.md#m-entries-3) · [`_primary`](WindowLayerHost.md#m-primary-4) · [`_listening`](WindowLayerHost.md#m-listening-5) · [`_disposed`](WindowLayerHost.md#m-disposed-6) · [`_refreshing`](WindowLayerHost.md#m-refreshing-7) · [`_orderDirty`](WindowLayerHost.md#m-orderdirty-8) · [`_sequence`](WindowLayerHost.md#m-sequence-9) · [`WindowLayerHost`](WindowLayerHost.md#m-windowlayerhost-10) · [`ReserveOrder`](WindowLayerHost.md#m-reserveorder-11) · [`AttachPrimary`](WindowLayerHost.md#m-attachprimary-12) · [`DetachPrimary`](WindowLayerHost.md#m-detachprimary-13) · [`MeasureOverride`](WindowLayerHost.md#m-measureoverride-14) · [`ArrangeOverride`](WindowLayerHost.md#m-arrangeoverride-15) · [`Register`](WindowLayerHost.md#m-register-16) · [`FindSurface`](WindowLayerHost.md#m-findsurface-17) · [`IsInsideLayer`](WindowLayerHost.md#m-isinsidelayer-18) · [`Reorder`](WindowLayerHost.md#m-reorder-19) · [`StartListening`](WindowLayerHost.md#m-startlistening-20) · [`StopListening`](WindowLayerHost.md#m-stoplistening-21) · [`OnLayoutUpdated`](WindowLayerHost.md#m-onlayoutupdated-22) · [`OnRendering`](WindowLayerHost.md#m-onrendering-23) · [`Refresh`](WindowLayerHost.md#m-refresh-24) · [`Visible`](WindowLayerHost.md#m-visible-25) · [`Dispose`](WindowLayerHost.md#m-dispose-26)

<a id="m-window-1"></a>

### `_window`

```csharp
private readonly UIWindow _window
```

`Rendering/WindowLayerHost.cs` L20

<a id="m-overlay-2"></a>

### `_overlay`

```csharp
private readonly Canvas _overlay
```

`Rendering/WindowLayerHost.cs` L21

<a id="m-entries-3"></a>

### `_entries`

```csharp
private readonly List<Entry> _entries
```

`Rendering/WindowLayerHost.cs` L22

<a id="m-primary-4"></a>

### `_primary`

```csharp
private FrameworkElement? _primary
```

`Rendering/WindowLayerHost.cs` L23

<a id="m-listening-5"></a>

### `_listening`

```csharp
private bool _listening
```

`Rendering/WindowLayerHost.cs` L24

<a id="m-disposed-6"></a>

### `_disposed`

```csharp
private bool _disposed
```

`Rendering/WindowLayerHost.cs` L25

<a id="m-refreshing-7"></a>

### `_refreshing`

```csharp
private bool _refreshing
```

`Rendering/WindowLayerHost.cs` L26

<a id="m-orderdirty-8"></a>

### `_orderDirty`

```csharp
private bool _orderDirty
```

`Rendering/WindowLayerHost.cs` L27

<a id="m-sequence-9"></a>

### `_sequence`

```csharp
private long _sequence
```

`Rendering/WindowLayerHost.cs` L28

<a id="m-windowlayerhost-10"></a>

### `WindowLayerHost`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal WindowLayerHost(UIWindow window)
```

`Rendering/WindowLayerHost.cs` L30–34

Local names in the expression or body  
[`_window`](WindowLayerHost.md#m-window-1) · [`_overlay`](WindowLayerHost.md#m-overlay-2)

<a id="m-reserveorder-11"></a>

### `ReserveOrder`

```csharp
internal long ReserveOrder()
```

`Rendering/WindowLayerHost.cs` L36

Local names in the expression or body  
[`_sequence`](WindowLayerHost.md#m-sequence-9)

<a id="m-attachprimary-12"></a>

### `AttachPrimary`

```csharp
internal void AttachPrimary(FrameworkElement primary)
```

`Rendering/WindowLayerHost.cs` L38–43

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_primary`](WindowLayerHost.md#m-primary-4)

<a id="m-detachprimary-13"></a>

### `DetachPrimary`

```csharp
internal void DetachPrimary()
```

`Rendering/WindowLayerHost.cs` L45–50

Local names in the expression or body  
[`_primary`](WindowLayerHost.md#m-primary-4)

<a id="m-measureoverride-14"></a>

### `MeasureOverride`

```csharp
protected override Size MeasureOverride(Size available)
```

`Rendering/WindowLayerHost.cs` L52–57

Local names in the expression or body  
[`_overlay`](WindowLayerHost.md#m-overlay-2) · [`_primary`](WindowLayerHost.md#m-primary-4)

<a id="m-arrangeoverride-15"></a>

### `ArrangeOverride`

```csharp
protected override Size ArrangeOverride(Size finalSize)
```

`Rendering/WindowLayerHost.cs` L59–65

Local names in the expression or body  
[`_overlay`](WindowLayerHost.md#m-overlay-2) · [`_primary`](WindowLayerHost.md#m-primary-4)

<a id="m-register-16"></a>

### `Register`

```csharp
internal Entry Register(FlowElement owner, FrameworkElement ownerNative, UILayer layer, FlowElement root, FrameworkElement rootHost, long sequence)
```

`Rendering/WindowLayerHost.cs` L67–85

Direct throws in source include `ObjectDisposedException`.

Local names in the expression or body  
[`_overlay`](WindowLayerHost.md#m-overlay-2) · [`_entries`](WindowLayerHost.md#m-entries-3) · [`_disposed`](WindowLayerHost.md#m-disposed-6) · [`_orderDirty`](WindowLayerHost.md#m-orderdirty-8) · [`WindowLayerHost`](WindowLayerHost.md#m-windowlayerhost-10) · [`StartListening`](WindowLayerHost.md#m-startlistening-20) · [`Dispose`](WindowLayerHost.md#m-dispose-26)

<a id="m-findsurface-17"></a>

### `FindSurface`

```csharp
internal FrameworkElement? FindSurface(UILayer layer)
```

`Rendering/WindowLayerHost.cs` L87–88

<a id="m-isinsidelayer-18"></a>

### `IsInsideLayer`

```csharp
internal bool IsInsideLayer(DependencyObject native, UILayer layer)
```

`Rendering/WindowLayerHost.cs` L90–100

Local names in the expression or body  
[`_entries`](WindowLayerHost.md#m-entries-3)

<a id="m-reorder-19"></a>

### `Reorder`

```csharp
internal void Reorder(FlowElement owner, IReadOnlyList<UILayer> logicalLayers)
```

`Rendering/WindowLayerHost.cs` L102–113

Local names in the expression or body  
[`_entries`](WindowLayerHost.md#m-entries-3) · [`_orderDirty`](WindowLayerHost.md#m-orderdirty-8)

<a id="m-startlistening-20"></a>

### `StartListening`

```csharp
private void StartListening()
```

`Rendering/WindowLayerHost.cs` L115–121

Local names in the expression or body  
[`_listening`](WindowLayerHost.md#m-listening-5) · [`OnLayoutUpdated`](WindowLayerHost.md#m-onlayoutupdated-22) · [`OnRendering`](WindowLayerHost.md#m-onrendering-23)

<a id="m-stoplistening-21"></a>

### `StopListening`

```csharp
private void StopListening()
```

`Rendering/WindowLayerHost.cs` L123–129

Local names in the expression or body  
[`_listening`](WindowLayerHost.md#m-listening-5) · [`OnLayoutUpdated`](WindowLayerHost.md#m-onlayoutupdated-22) · [`OnRendering`](WindowLayerHost.md#m-onrendering-23)

<a id="m-onlayoutupdated-22"></a>

### `OnLayoutUpdated`

```csharp
private void OnLayoutUpdated(object? sender, object args)
```

`Rendering/WindowLayerHost.cs` L131

Local names in the expression or body  
[`Refresh`](WindowLayerHost.md#m-refresh-24)

<a id="m-onrendering-23"></a>

### `OnRendering`

```csharp
private void OnRendering(object? sender, object args)
```

`Rendering/WindowLayerHost.cs` L132

Local names in the expression or body  
[`Refresh`](WindowLayerHost.md#m-refresh-24)

<a id="m-refresh-24"></a>

### `Refresh`

```csharp
private void Refresh()
```

`Rendering/WindowLayerHost.cs` L134–215

Local names in the expression or body  
[`_window`](WindowLayerHost.md#m-window-1) · [`_overlay`](WindowLayerHost.md#m-overlay-2) · [`_entries`](WindowLayerHost.md#m-entries-3) · [`_disposed`](WindowLayerHost.md#m-disposed-6) · [`_refreshing`](WindowLayerHost.md#m-refreshing-7) · [`_orderDirty`](WindowLayerHost.md#m-orderdirty-8) · [`Visible`](WindowLayerHost.md#m-visible-25)

<a id="m-visible-25"></a>

### `Visible`

```csharp
private static bool Visible(FrameworkElement element)
```

`Rendering/WindowLayerHost.cs` L217–224

<a id="m-dispose-26"></a>

### `Dispose`

```csharp
public void Dispose()
```

`Rendering/WindowLayerHost.cs` L226–237

Direct throws in source include `AggregateException`.

Local names in the expression or body  
[`_entries`](WindowLayerHost.md#m-entries-3) · [`_disposed`](WindowLayerHost.md#m-disposed-6) · [`DetachPrimary`](WindowLayerHost.md#m-detachprimary-13) · [`StopListening`](WindowLayerHost.md#m-stoplistening-21)
