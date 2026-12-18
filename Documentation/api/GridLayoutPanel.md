# `GridLayoutPanel`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component.GridLayout` · class

Measures and arranges the flexible grid's member hosts.

## Declaration

```csharp
internal sealed class GridLayoutPanel : Panel
```

`Core/Component/GridLayout/GridLayoutPanel.cs` L10–207

**Types named in signatures**  
[`GridMemberHost`](GridMemberHost.md) · [`UIGridAllocatedBounds`](UIGridAllocatedBounds.md)

## Members

**Implementation**  
[`MaxIntrinsicDimension`](GridLayoutPanel.md#m-maxintrinsicdimension-1) · [`_resolveGeometry`](GridLayoutPanel.md#m-resolvegeometry-2) · [`GridLayoutPanel`](GridLayoutPanel.md#m-gridlayoutpanel-3) · [`HasArea`](GridLayoutPanel.md#m-hasarea-4) · [`Scale`](GridLayoutPanel.md#m-scale-5) · [`MeasureDimension`](GridLayoutPanel.md#m-measuredimension-6) · [`ResolveIntrinsicDimension`](GridLayoutPanel.md#m-resolveintrinsicdimension-7) · [`HasPhysicalArea`](GridLayoutPanel.md#m-hasphysicalarea-8) · [`MeasureOverride`](GridLayoutPanel.md#m-measureoverride-9) · [`ArrangeOverride`](GridLayoutPanel.md#m-arrangeoverride-10) · [`SnapshotHosts`](GridLayoutPanel.md#m-snapshothosts-11)

<a id="m-maxintrinsicdimension-1"></a>

### `MaxIntrinsicDimension`

```csharp
private const double MaxIntrinsicDimension = 1_000_000
```

`Core/Component/GridLayout/GridLayoutPanel.cs` L12

<a id="m-resolvegeometry-2"></a>

### `_resolveGeometry`

```csharp
private readonly Func< IReadOnlyDictionary<FlowElement, UIGridAllocatedBounds>> _resolveGeometry
```

`Core/Component/GridLayout/GridLayoutPanel.cs` L14–16

<a id="m-gridlayoutpanel-3"></a>

### `GridLayoutPanel`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal GridLayoutPanel( Func<IReadOnlyDictionary< FlowElement, UIGridAllocatedBounds>> resolveGeometry)
```

`Core/Component/GridLayout/GridLayoutPanel.cs` L18–23

Local names in the expression or body  
[`_resolveGeometry`](GridLayoutPanel.md#m-resolvegeometry-2)

<a id="m-hasarea-4"></a>

### `HasArea`

```csharp
private static bool HasArea(UIGridAllocatedBounds bounds)
```

`Core/Component/GridLayout/GridLayoutPanel.cs` L25–26

<a id="m-scale-5"></a>

### `Scale`

```csharp
private static Rect Scale( UIGridAllocatedBounds bounds, Size surface)
```

`Core/Component/GridLayout/GridLayoutPanel.cs` L28–43

<a id="m-measuredimension-6"></a>

### `MeasureDimension`

```csharp
private static double MeasureDimension( double start, double end, double available)
```

`Core/Component/GridLayout/GridLayoutPanel.cs` L45–57

<a id="m-resolveintrinsicdimension-7"></a>

### `ResolveIntrinsicDimension`

```csharp
private static double ResolveIntrinsicDimension( double desired, double span)
```

`Core/Component/GridLayout/GridLayoutPanel.cs` L59–69

Local names in the expression or body  
[`MaxIntrinsicDimension`](GridLayoutPanel.md#m-maxintrinsicdimension-1)

<a id="m-hasphysicalarea-8"></a>

### `HasPhysicalArea`

```csharp
private static bool HasPhysicalArea( UIGridAllocatedBounds bounds, Size surface)
```

`Core/Component/GridLayout/GridLayoutPanel.cs` L71–78

Local names in the expression or body  
[`HasArea`](GridLayoutPanel.md#m-hasarea-4)

<a id="m-measureoverride-9"></a>

### `MeasureOverride`

```csharp
protected override Size MeasureOverride(Size availableSize)
```

`Core/Component/GridLayout/GridLayoutPanel.cs` L80–166

Local names in the expression or body  
[`_resolveGeometry`](GridLayoutPanel.md#m-resolvegeometry-2) · [`Scale`](GridLayoutPanel.md#m-scale-5) · [`MeasureDimension`](GridLayoutPanel.md#m-measuredimension-6) · [`ResolveIntrinsicDimension`](GridLayoutPanel.md#m-resolveintrinsicdimension-7) · [`HasPhysicalArea`](GridLayoutPanel.md#m-hasphysicalarea-8) · [`SnapshotHosts`](GridLayoutPanel.md#m-snapshothosts-11)

<a id="m-arrangeoverride-10"></a>

### `ArrangeOverride`

```csharp
protected override Size ArrangeOverride(Size finalSize)
```

`Core/Component/GridLayout/GridLayoutPanel.cs` L168–196

Local names in the expression or body  
[`_resolveGeometry`](GridLayoutPanel.md#m-resolvegeometry-2) · [`Scale`](GridLayoutPanel.md#m-scale-5) · [`HasPhysicalArea`](GridLayoutPanel.md#m-hasphysicalarea-8) · [`SnapshotHosts`](GridLayoutPanel.md#m-snapshothosts-11)

<a id="m-snapshothosts-11"></a>

### `SnapshotHosts`

```csharp
private GridMemberHost[] SnapshotHosts()
```

`Core/Component/GridLayout/GridLayoutPanel.cs` L198–206
