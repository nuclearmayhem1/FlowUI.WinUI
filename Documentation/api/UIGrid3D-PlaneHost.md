# `UIGrid3D.PlaneHost`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Components` · class

Nested class used by `UIGrid3D`. Independent ordinary grids arranged by depth with local interactive presentation.

Containing type [`UIGrid3D`](UIGrid3D.md)

## Declaration

```csharp
private sealed class PlaneHost : Panel
```

`Components/UIGrid3D.Presentation.cs` L326–418

## Members

**Implementation**  
[`_ordered`](UIGrid3D-PlaneHost.md#m-ordered-1) · [`_firstDesired`](UIGrid3D-PlaneHost.md#m-firstdesired-2) · [`_probe`](UIGrid3D-PlaneHost.md#m-probe-3) · [`_probeMeasured`](UIGrid3D-PlaneHost.md#m-probemeasured-4) · [`HasBaseline`](UIGrid3D-PlaneHost.md#m-hasbaseline-5) · [`SetProbe`](UIGrid3D-PlaneHost.md#m-setprobe-6) · [`InvalidateBaseline`](UIGrid3D-PlaneHost.md#m-invalidatebaseline-7) · [`Remove`](UIGrid3D-PlaneHost.md#m-remove-8) · [`SetPlanes`](UIGrid3D-PlaneHost.md#m-setplanes-9) · [`MeasureOverride`](UIGrid3D-PlaneHost.md#m-measureoverride-10) · [`ArrangeOverride`](UIGrid3D-PlaneHost.md#m-arrangeoverride-11)

<a id="m-ordered-1"></a>

### `_ordered`

```csharp
private readonly List<Plane> _ordered
```

`Components/UIGrid3D.Presentation.cs` L328

<a id="m-firstdesired-2"></a>

### `_firstDesired`

```csharp
private Size? _firstDesired
```

`Components/UIGrid3D.Presentation.cs` L329

<a id="m-probe-3"></a>

### `_probe`

```csharp
private Plane? _probe
```

`Components/UIGrid3D.Presentation.cs` L330

<a id="m-probemeasured-4"></a>

### `_probeMeasured`

```csharp
private Action? _probeMeasured
```

`Components/UIGrid3D.Presentation.cs` L331

<a id="m-hasbaseline-5"></a>

### `HasBaseline`

```csharp
internal bool HasBaseline { get; }
```

`Components/UIGrid3D.Presentation.cs` L332

Local names in the expression or body  
[`_firstDesired`](UIGrid3D-PlaneHost.md#m-firstdesired-2)

Expression  `_firstDesired.HasValue`

<a id="m-setprobe-6"></a>

### `SetProbe`

```csharp
internal void SetProbe(Plane? plane, Action? measured)
```

`Components/UIGrid3D.Presentation.cs` L334–345

Local names in the expression or body  
[`_probe`](UIGrid3D-PlaneHost.md#m-probe-3) · [`_probeMeasured`](UIGrid3D-PlaneHost.md#m-probemeasured-4)

<a id="m-invalidatebaseline-7"></a>

### `InvalidateBaseline`

```csharp
internal void InvalidateBaseline()
```

`Components/UIGrid3D.Presentation.cs` L347–351

Local names in the expression or body  
[`_firstDesired`](UIGrid3D-PlaneHost.md#m-firstdesired-2)

<a id="m-remove-8"></a>

### `Remove`

```csharp
internal void Remove(Plane plane)
```

`Components/UIGrid3D.Presentation.cs` L353–362

Local names in the expression or body  
[`_ordered`](UIGrid3D-PlaneHost.md#m-ordered-1) · [`_probe`](UIGrid3D-PlaneHost.md#m-probe-3) · [`_probeMeasured`](UIGrid3D-PlaneHost.md#m-probemeasured-4)

<a id="m-setplanes-9"></a>

### `SetPlanes`

```csharp
internal void SetPlanes(List<Plane> planes)
```

`Components/UIGrid3D.Presentation.cs` L364–380

Local names in the expression or body  
[`_ordered`](UIGrid3D-PlaneHost.md#m-ordered-1)

<a id="m-measureoverride-10"></a>

### `MeasureOverride`

```csharp
protected override Size MeasureOverride(Size available)
```

`Components/UIGrid3D.Presentation.cs` L382–406

Local names in the expression or body  
[`_ordered`](UIGrid3D-PlaneHost.md#m-ordered-1) · [`_firstDesired`](UIGrid3D-PlaneHost.md#m-firstdesired-2) · [`_probe`](UIGrid3D-PlaneHost.md#m-probe-3) · [`_probeMeasured`](UIGrid3D-PlaneHost.md#m-probemeasured-4)

<a id="m-arrangeoverride-11"></a>

### `ArrangeOverride`

```csharp
protected override Size ArrangeOverride(Size finalSize)
```

`Components/UIGrid3D.Presentation.cs` L408–417

Local names in the expression or body  
[`_ordered`](UIGrid3D-PlaneHost.md#m-ordered-1) · [`_probe`](UIGrid3D-PlaneHost.md#m-probe-3)
