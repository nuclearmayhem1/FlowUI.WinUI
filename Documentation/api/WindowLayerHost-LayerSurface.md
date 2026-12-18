# `WindowLayerHost.LayerSurface`

[Index](../Index.md) · [All types](../Glossary.md) · [Place an overlay](../topics/layers.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Rendering` · class

Nested class used by `WindowLayerHost`. Coordinates anchored presentations within a FlowUI-managed native window.

Containing type [`WindowLayerHost`](WindowLayerHost.md)

## Declaration

```csharp
internal sealed class LayerSurface : Panel
```

`Rendering/WindowLayerHost.cs` L313–528

**Types named in signatures**  
[`BoundsConfiguration`](BoundsConfiguration.md) · [`BoundsDeclaration`](BoundsDeclaration.md) · [`LayerPresentation`](LayerPresentation.md)

## Members

**Implementation**  
[`_rootHost`](WindowLayerHost-LayerSurface.md#m-roothost-1) · [`_inlineHost`](WindowLayerHost-LayerSurface.md#m-inlinehost-2) · [`SetInlineHost`](WindowLayerHost-LayerSurface.md#m-setinlinehost-3) · [`_reference`](WindowLayerHost-LayerSurface.md#m-reference-4) · [`_declaration`](WindowLayerHost-LayerSurface.md#m-declaration-5) · [`_boundsClip`](WindowLayerHost-LayerSurface.md#m-boundsclip-6) · [`_previousClip`](WindowLayerHost-LayerSurface.md#m-previousclip-7) · [`_presentation`](WindowLayerHost-LayerSurface.md#m-presentation-8) · [`_viewport`](WindowLayerHost-LayerSurface.md#m-viewport-9) · [`_motion`](WindowLayerHost-LayerSurface.md#m-motion-10) · [`_presentationClip`](WindowLayerHost-LayerSurface.md#m-presentationclip-11) · [`_presentationTransform`](WindowLayerHost-LayerSurface.md#m-presentationtransform-12) · [`_lastPresentation`](WindowLayerHost-LayerSurface.md#m-lastpresentation-13) · [`RefreshPresentation`](WindowLayerHost-LayerSurface.md#m-refreshpresentation-14) · [`ApplyPresentation`](WindowLayerHost-LayerSurface.md#m-applypresentation-15) · [`LayerSurface`](WindowLayerHost-LayerSurface.md#m-layersurface-16) · [`Replace`](WindowLayerHost-LayerSurface.md#m-replace-17) · [`DetachContent`](WindowLayerHost-LayerSurface.md#m-detachcontent-18) · [`SetDeclaration`](WindowLayerHost-LayerSurface.md#m-setdeclaration-19) · [`SetReference`](WindowLayerHost-LayerSurface.md#m-setreference-20) · [`ResolveMeasurementConstraints`](WindowLayerHost-LayerSurface.md#m-resolvemeasurementconstraints-21) · [`MeasureOverride`](WindowLayerHost-LayerSurface.md#m-measureoverride-22) · [`ArrangeOverride`](WindowLayerHost-LayerSurface.md#m-arrangeoverride-23)

<a id="m-roothost-1"></a>

### `_rootHost`

```csharp
private FrameworkElement _rootHost
```

`Rendering/WindowLayerHost.cs` L315

<a id="m-inlinehost-2"></a>

### `_inlineHost`

```csharp
private Panel? _inlineHost
```

`Rendering/WindowLayerHost.cs` L316

<a id="m-setinlinehost-3"></a>

### `SetInlineHost`

```csharp
internal void SetInlineHost(Panel? host)
```

`Rendering/WindowLayerHost.cs` L318–327

Local names in the expression or body  
[`_rootHost`](WindowLayerHost-LayerSurface.md#m-roothost-1) · [`_inlineHost`](WindowLayerHost-LayerSurface.md#m-inlinehost-2) · [`_motion`](WindowLayerHost-LayerSurface.md#m-motion-10)

<a id="m-reference-4"></a>

### `_reference`

```csharp
private Rect? _reference
```

`Rendering/WindowLayerHost.cs` L328

<a id="m-declaration-5"></a>

### `_declaration`

```csharp
private BoundsDeclaration _declaration
```

`Rendering/WindowLayerHost.cs` L329

<a id="m-boundsclip-6"></a>

### `_boundsClip`

```csharp
private RectangleGeometry? _boundsClip
```

`Rendering/WindowLayerHost.cs` L330

<a id="m-previousclip-7"></a>

### `_previousClip`

```csharp
private RectangleGeometry? _previousClip
```

`Rendering/WindowLayerHost.cs` L331

<a id="m-presentation-8"></a>

### `_presentation`

```csharp
private readonly Func<Size, LayerPresentation>? _presentation
```

`Rendering/WindowLayerHost.cs` L332

<a id="m-viewport-9"></a>

### `_viewport`

```csharp
private readonly Grid? _viewport
```

`Rendering/WindowLayerHost.cs` L333

<a id="m-motion-10"></a>

### `_motion`

```csharp
private readonly Grid? _motion
```

`Rendering/WindowLayerHost.cs` L334

<a id="m-presentationclip-11"></a>

### `_presentationClip`

```csharp
private readonly RectangleGeometry _presentationClip
```

`Rendering/WindowLayerHost.cs` L335

<a id="m-presentationtransform-12"></a>

### `_presentationTransform`

```csharp
private readonly CompositeTransform _presentationTransform
```

`Rendering/WindowLayerHost.cs` L336

<a id="m-lastpresentation-13"></a>

### `_lastPresentation`

```csharp
private LayerPresentation? _lastPresentation
```

`Rendering/WindowLayerHost.cs` L337

<a id="m-refreshpresentation-14"></a>

### `RefreshPresentation`

```csharp
internal void RefreshPresentation()
```

`Rendering/WindowLayerHost.cs` L339

Local names in the expression or body  
[`ApplyPresentation`](WindowLayerHost-LayerSurface.md#m-applypresentation-15)

<a id="m-applypresentation-15"></a>

### `ApplyPresentation`

```csharp
private void ApplyPresentation(Size size)
```

`Rendering/WindowLayerHost.cs` L341–358

Local names in the expression or body  
[`_presentation`](WindowLayerHost-LayerSurface.md#m-presentation-8) · [`_viewport`](WindowLayerHost-LayerSurface.md#m-viewport-9) · [`_motion`](WindowLayerHost-LayerSurface.md#m-motion-10) · [`_presentationClip`](WindowLayerHost-LayerSurface.md#m-presentationclip-11) · [`_presentationTransform`](WindowLayerHost-LayerSurface.md#m-presentationtransform-12) · [`_lastPresentation`](WindowLayerHost-LayerSurface.md#m-lastpresentation-13)

<a id="m-layersurface-16"></a>

### `LayerSurface`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal LayerSurface(FrameworkElement rootHost, BoundsDeclaration declaration, Func<Size, LayerPresentation>? presentation)
```

`Rendering/WindowLayerHost.cs` L360–376

Local names in the expression or body  
[`_rootHost`](WindowLayerHost-LayerSurface.md#m-roothost-1) · [`_declaration`](WindowLayerHost-LayerSurface.md#m-declaration-5) · [`_presentation`](WindowLayerHost-LayerSurface.md#m-presentation-8) · [`_viewport`](WindowLayerHost-LayerSurface.md#m-viewport-9) · [`_motion`](WindowLayerHost-LayerSurface.md#m-motion-10) · [`_presentationTransform`](WindowLayerHost-LayerSurface.md#m-presentationtransform-12)

<a id="m-replace-17"></a>

### `Replace`

```csharp
internal void Replace(FrameworkElement next)
```

`Rendering/WindowLayerHost.cs` L378–387

Local names in the expression or body  
[`_rootHost`](WindowLayerHost-LayerSurface.md#m-roothost-1) · [`_inlineHost`](WindowLayerHost-LayerSurface.md#m-inlinehost-2) · [`_motion`](WindowLayerHost-LayerSurface.md#m-motion-10)

<a id="m-detachcontent-18"></a>

### `DetachContent`

```csharp
internal void DetachContent()
```

`Rendering/WindowLayerHost.cs` L389–395

Local names in the expression or body  
[`_rootHost`](WindowLayerHost-LayerSurface.md#m-roothost-1) · [`_inlineHost`](WindowLayerHost-LayerSurface.md#m-inlinehost-2) · [`_motion`](WindowLayerHost-LayerSurface.md#m-motion-10)

<a id="m-setdeclaration-19"></a>

### `SetDeclaration`

```csharp
internal void SetDeclaration(BoundsDeclaration declaration)
```

`Rendering/WindowLayerHost.cs` L397–402

Local names in the expression or body  
[`_declaration`](WindowLayerHost-LayerSurface.md#m-declaration-5)

<a id="m-setreference-20"></a>

### `SetReference`

```csharp
internal void SetReference(Rect? reference)
```

`Rendering/WindowLayerHost.cs` L404–410

Local names in the expression or body  
[`_reference`](WindowLayerHost-LayerSurface.md#m-reference-4)

<a id="m-resolvemeasurementconstraints-21"></a>

### `ResolveMeasurementConstraints`

```csharp
private static Size ResolveMeasurementConstraints( BoundsConfiguration configuration, Rect reference)
```

`Rendering/WindowLayerHost.cs` L412–460

<a id="m-measureoverride-22"></a>

### `MeasureOverride`

```csharp
protected override Size MeasureOverride(Size available)
```

`Rendering/WindowLayerHost.cs` L462–501

Local names in the expression or body  
[`_rootHost`](WindowLayerHost-LayerSurface.md#m-roothost-1) · [`_reference`](WindowLayerHost-LayerSurface.md#m-reference-4) · [`_declaration`](WindowLayerHost-LayerSurface.md#m-declaration-5) · [`_viewport`](WindowLayerHost-LayerSurface.md#m-viewport-9) · [`ResolveMeasurementConstraints`](WindowLayerHost-LayerSurface.md#m-resolvemeasurementconstraints-21)

<a id="m-arrangeoverride-23"></a>

### `ArrangeOverride`

```csharp
protected override Size ArrangeOverride(Size finalSize)
```

`Rendering/WindowLayerHost.cs` L503–527

Local names in the expression or body  
[`_rootHost`](WindowLayerHost-LayerSurface.md#m-roothost-1) · [`_declaration`](WindowLayerHost-LayerSurface.md#m-declaration-5) · [`_boundsClip`](WindowLayerHost-LayerSurface.md#m-boundsclip-6) · [`_previousClip`](WindowLayerHost-LayerSurface.md#m-previousclip-7) · [`_viewport`](WindowLayerHost-LayerSurface.md#m-viewport-9) · [`ApplyPresentation`](WindowLayerHost-LayerSurface.md#m-applypresentation-15)
