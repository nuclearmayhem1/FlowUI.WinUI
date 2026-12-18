# `GridBoundaryOverlay`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component.GridLayout` · class

Native decorative surface for grid outlines.

## Declaration

```csharp
internal sealed class GridBoundaryOverlay : Canvas
```

`Core/Component/GridLayout/GridBoundaryOverlay.cs` L13–322

**Types named in signatures**  
[`GridBoundaryMember`](GridBoundaryMember.md) · [`GridBoundaryPoint`](GridBoundaryPoint.md) · [`GridBoundarySegment`](GridBoundarySegment.md) · [`UIFlexGrid`](UIFlexGrid.md) · [`UIGridAllocatedBounds`](UIGridAllocatedBounds.md) · [`UIGridBoundaryStyle`](UIGridBoundaryStyle.md)

## Members

**Implementation**  
[`_internalGrid`](GridBoundaryOverlay.md#m-internalgrid-1) · [`_occupancyGrid`](GridBoundaryOverlay.md#m-occupancygrid-2) · [`_cellBorders`](GridBoundaryOverlay.md#m-cellborders-3) · [`_perimeter`](GridBoundaryOverlay.md#m-perimeter-4) · [`_bounds`](GridBoundaryOverlay.md#m-bounds-5) · [`GridBoundaryOverlay`](GridBoundaryOverlay.md#m-gridboundaryoverlay-6) · [`CreatePath`](GridBoundaryOverlay.md#m-createpath-7) · [`Render`](GridBoundaryOverlay.md#m-render-8) · [`RenderPath`](GridBoundaryOverlay.md#m-renderpath-9) · [`ResolveDefaultBrush`](GridBoundaryOverlay.md#m-resolvedefaultbrush-10) · [`Clear`](GridBoundaryOverlay.md#m-clear-11) · [`MeasureOverride`](GridBoundaryOverlay.md#m-measureoverride-12) · [`Scale`](GridBoundaryOverlay.md#m-scale-13) · [`Segments`](GridBoundaryOverlay.md#m-segments-14) · [`Rectangles`](GridBoundaryOverlay.md#m-rectangles-15) · [`Contours`](GridBoundaryOverlay.md#m-contours-16) · [`AddContour`](GridBoundaryOverlay.md#m-addcontour-17) · [`Distance`](GridBoundaryOverlay.md#m-distance-18) · [`Toward`](GridBoundaryOverlay.md#m-toward-19)

<a id="m-internalgrid-1"></a>

### `_internalGrid`

```csharp
private readonly Path _internalGrid
```

`Core/Component/GridLayout/GridBoundaryOverlay.cs` L15

Local names in the expression or body  
[`CreatePath`](GridBoundaryOverlay.md#m-createpath-7)

<a id="m-occupancygrid-2"></a>

### `_occupancyGrid`

```csharp
private readonly Path _occupancyGrid
```

`Core/Component/GridLayout/GridBoundaryOverlay.cs` L16

Local names in the expression or body  
[`CreatePath`](GridBoundaryOverlay.md#m-createpath-7)

<a id="m-cellborders-3"></a>

### `_cellBorders`

```csharp
private readonly Path _cellBorders
```

`Core/Component/GridLayout/GridBoundaryOverlay.cs` L17

Local names in the expression or body  
[`CreatePath`](GridBoundaryOverlay.md#m-createpath-7)

<a id="m-perimeter-4"></a>

### `_perimeter`

```csharp
private readonly Path _perimeter
```

`Core/Component/GridLayout/GridBoundaryOverlay.cs` L18

Local names in the expression or body  
[`CreatePath`](GridBoundaryOverlay.md#m-createpath-7)

<a id="m-bounds-5"></a>

### `_bounds`

```csharp
private readonly Path _bounds
```

`Core/Component/GridLayout/GridBoundaryOverlay.cs` L19

Local names in the expression or body  
[`CreatePath`](GridBoundaryOverlay.md#m-createpath-7)

<a id="m-gridboundaryoverlay-6"></a>

### `GridBoundaryOverlay`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal GridBoundaryOverlay()
```

`Core/Component/GridLayout/GridBoundaryOverlay.cs` L21–30

Local names in the expression or body  
[`_internalGrid`](GridBoundaryOverlay.md#m-internalgrid-1) · [`_occupancyGrid`](GridBoundaryOverlay.md#m-occupancygrid-2) · [`_cellBorders`](GridBoundaryOverlay.md#m-cellborders-3) · [`_perimeter`](GridBoundaryOverlay.md#m-perimeter-4) · [`_bounds`](GridBoundaryOverlay.md#m-bounds-5)

<a id="m-createpath-7"></a>

### `CreatePath`

```csharp
private static Path CreatePath()
```

`Core/Component/GridLayout/GridBoundaryOverlay.cs` L32–37

<a id="m-render-8"></a>

### `Render`

```csharp
internal void Render( UIFlexGrid grid, IReadOnlyList<GridBoundaryMember> members, Size surface)
```

`Core/Component/GridLayout/GridBoundaryOverlay.cs` L39–99

Local names in the expression or body  
[`_internalGrid`](GridBoundaryOverlay.md#m-internalgrid-1) · [`_occupancyGrid`](GridBoundaryOverlay.md#m-occupancygrid-2) · [`_cellBorders`](GridBoundaryOverlay.md#m-cellborders-3) · [`_perimeter`](GridBoundaryOverlay.md#m-perimeter-4) · [`_bounds`](GridBoundaryOverlay.md#m-bounds-5) · [`RenderPath`](GridBoundaryOverlay.md#m-renderpath-9) · [`Clear`](GridBoundaryOverlay.md#m-clear-11) · [`Segments`](GridBoundaryOverlay.md#m-segments-14) · [`Rectangles`](GridBoundaryOverlay.md#m-rectangles-15) · [`Contours`](GridBoundaryOverlay.md#m-contours-16)

<a id="m-renderpath-9"></a>

### `RenderPath`

```csharp
private void RenderPath( Path path, bool enabled, UIGridBoundaryStyle style, Func<PathGeometry> geometry)
```

`Core/Component/GridLayout/GridBoundaryOverlay.cs` L101–126

Local names in the expression or body  
[`ResolveDefaultBrush`](GridBoundaryOverlay.md#m-resolvedefaultbrush-10)

<a id="m-resolvedefaultbrush-10"></a>

### `ResolveDefaultBrush`

```csharp
private Brush ResolveDefaultBrush()
```

`Core/Component/GridLayout/GridBoundaryOverlay.cs` L128–140

<a id="m-clear-11"></a>

### `Clear`

```csharp
internal void Clear()
```

`Core/Component/GridLayout/GridBoundaryOverlay.cs` L142–153

<a id="m-measureoverride-12"></a>

### `MeasureOverride`

```csharp
protected override Size MeasureOverride(Size availableSize)
```

`Core/Component/GridLayout/GridBoundaryOverlay.cs` L155–159

<a id="m-scale-13"></a>

### `Scale`

```csharp
private static Point Scale( GridBoundaryPoint point, Size surface)
```

`Core/Component/GridLayout/GridBoundaryOverlay.cs` L161–166

<a id="m-segments-14"></a>

### `Segments`

```csharp
private static PathGeometry Segments( IEnumerable<GridBoundarySegment> segments, Size surface)
```

`Core/Component/GridLayout/GridBoundaryOverlay.cs` L168–192

Local names in the expression or body  
[`Scale`](GridBoundaryOverlay.md#m-scale-13)

<a id="m-rectangles-15"></a>

### `Rectangles`

```csharp
private static PathGeometry Rectangles( IEnumerable<UIGridAllocatedBounds> rectangles, Size surface, double radius, double inset = 0)
```

`Core/Component/GridLayout/GridBoundaryOverlay.cs` L194–222

Local names in the expression or body  
[`AddContour`](GridBoundaryOverlay.md#m-addcontour-17)

<a id="m-contours-16"></a>

### `Contours`

```csharp
private static PathGeometry Contours( IEnumerable<GridBoundaryPoint[]> contours, Size surface, double radius)
```

`Core/Component/GridLayout/GridBoundaryOverlay.cs` L224–242

Local names in the expression or body  
[`Scale`](GridBoundaryOverlay.md#m-scale-13) · [`AddContour`](GridBoundaryOverlay.md#m-addcontour-17)

<a id="m-addcontour-17"></a>

### `AddContour`

```csharp
private static void AddContour( PathGeometry geometry, Point[] points, double radius)
```

`Core/Component/GridLayout/GridBoundaryOverlay.cs` L244–296

Local names in the expression or body  
[`Segments`](GridBoundaryOverlay.md#m-segments-14) · [`Distance`](GridBoundaryOverlay.md#m-distance-18) · [`Toward`](GridBoundaryOverlay.md#m-toward-19)

<a id="m-distance-18"></a>

### `Distance`

```csharp
private static double Distance(Point a, Point b)
```

`Core/Component/GridLayout/GridBoundaryOverlay.cs` L298–304

<a id="m-toward-19"></a>

### `Toward`

```csharp
private static Point Toward( Point origin, Point target, double distance)
```

`Core/Component/GridLayout/GridBoundaryOverlay.cs` L306–321

Local names in the expression or body  
[`Distance`](GridBoundaryOverlay.md#m-distance-18)
