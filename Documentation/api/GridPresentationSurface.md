# `GridPresentationSurface`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component.GridLayout` · class

Coordinates native grid content and decorative layers.

## Declaration

```csharp
internal sealed class GridPresentationSurface : Panel
```

`Core/Component/GridLayout/GridPresentationSurface.cs` L8–51

**Types named in signatures**  
[`GridBoundaryOverlay`](GridBoundaryOverlay.md)

## Members

**Implementation**  
[`Content`](GridPresentationSurface.md#m-content-1) · [`Overlay`](GridPresentationSurface.md#m-overlay-2) · [`ArrangedSize`](GridPresentationSurface.md#m-arrangedsize-3) · [`ArrangedSizeChanged`](GridPresentationSurface.md#m-arrangedsizechanged-4) · [`GridPresentationSurface`](GridPresentationSurface.md#m-gridpresentationsurface-5) · [`MeasureOverride`](GridPresentationSurface.md#m-measureoverride-6) · [`ArrangeOverride`](GridPresentationSurface.md#m-arrangeoverride-7)

<a id="m-content-1"></a>

### `Content`

```csharp
internal FrameworkElement Content { get; }
```

`Core/Component/GridLayout/GridPresentationSurface.cs` L10

<a id="m-overlay-2"></a>

### `Overlay`

```csharp
internal GridBoundaryOverlay Overlay { get; }
```

`Core/Component/GridLayout/GridPresentationSurface.cs` L12

<a id="m-arrangedsize-3"></a>

### `ArrangedSize`

```csharp
internal Size ArrangedSize { get; private set; }
```

`Core/Component/GridLayout/GridPresentationSurface.cs` L14

<a id="m-arrangedsizechanged-4"></a>

### `ArrangedSizeChanged`

```csharp
internal event Action? ArrangedSizeChanged
```

`Core/Component/GridLayout/GridPresentationSurface.cs` L16

<a id="m-gridpresentationsurface-5"></a>

### `GridPresentationSurface`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal GridPresentationSurface(FrameworkElement content)
```

`Core/Component/GridLayout/GridPresentationSurface.cs` L18–24

Local names in the expression or body  
[`Content`](GridPresentationSurface.md#m-content-1) · [`Overlay`](GridPresentationSurface.md#m-overlay-2)

<a id="m-measureoverride-6"></a>

### `MeasureOverride`

```csharp
protected override Size MeasureOverride(Size availableSize)
```

`Core/Component/GridLayout/GridPresentationSurface.cs` L26–32

Local names in the expression or body  
[`Content`](GridPresentationSurface.md#m-content-1) · [`Overlay`](GridPresentationSurface.md#m-overlay-2)

<a id="m-arrangeoverride-7"></a>

### `ArrangeOverride`

```csharp
protected override Size ArrangeOverride(Size finalSize)
```

`Core/Component/GridLayout/GridPresentationSurface.cs` L34–50

Local names in the expression or body  
[`Content`](GridPresentationSurface.md#m-content-1) · [`Overlay`](GridPresentationSurface.md#m-overlay-2) · [`ArrangedSize`](GridPresentationSurface.md#m-arrangedsize-3) · [`ArrangedSizeChanged`](GridPresentationSurface.md#m-arrangedsizechanged-4)
