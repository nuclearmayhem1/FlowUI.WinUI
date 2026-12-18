# `UIGrid3D.Plane`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Components` · class

Nested class used by `UIGrid3D`. Independent ordinary grids arranged by depth with local interactive presentation.

Containing type [`UIGrid3D`](UIGrid3D.md)

## Declaration

```csharp
private sealed partial class Plane
```

```csharp
private sealed partial class Plane : IDisposable
```

`Components/UIGrid3D.Occlusion.cs` L8–28  
`Components/UIGrid3D.Presentation.cs` L420–450

## Members

**Implementation**  
[`_rectangleClip`](UIGrid3D-Plane.md#m-rectangleclip-1) · [`_lastSize`](UIGrid3D-Plane.md#m-lastsize-2) · [`Clip`](UIGrid3D-Plane.md#m-clip-3) · [`ReleaseClip`](UIGrid3D-Plane.md#m-releaseclip-4) · [`Native`](UIGrid3D-Plane.md#m-native-5) · [`Surface`](UIGrid3D-Plane.md#m-surface-6) · [`HasContent`](UIGrid3D-Plane.md#m-hascontent-7) · [`Cleanups`](UIGrid3D-Plane.md#m-cleanups-8) · [`First`](UIGrid3D-Plane.md#m-first-9) · [`X`](UIGrid3D-Plane.md#m-x-10) · [`Y`](UIGrid3D-Plane.md#m-y-11) · [`Plane`](UIGrid3D-Plane.md#m-plane-12) · [`SetInteraction`](UIGrid3D-Plane.md#m-setinteraction-13) · [`Dispose`](UIGrid3D-Plane.md#m-dispose-14)

<a id="m-rectangleclip-1"></a>

### `_rectangleClip`

```csharp
private readonly RectangleGeometry _rectangleClip
```

`Components/UIGrid3D.Occlusion.cs` L10

<a id="m-lastsize-2"></a>

### `_lastSize`

```csharp
private Size? _lastSize
```

`Components/UIGrid3D.Occlusion.cs` L11

<a id="m-clip-3"></a>

### `Clip`

```csharp
internal void Clip(Size size)
```

`Components/UIGrid3D.Occlusion.cs` L15–21

Local names in the expression or body  
[`_rectangleClip`](UIGrid3D-Plane.md#m-rectangleclip-1) · [`_lastSize`](UIGrid3D-Plane.md#m-lastsize-2) · [`Surface`](UIGrid3D-Plane.md#m-surface-6)

<a id="m-releaseclip-4"></a>

### `ReleaseClip`

```csharp
private void ReleaseClip()
```

`Components/UIGrid3D.Occlusion.cs` L23–27

Local names in the expression or body  
[`_lastSize`](UIGrid3D-Plane.md#m-lastsize-2) · [`Clip`](UIGrid3D-Plane.md#m-clip-3) · [`Surface`](UIGrid3D-Plane.md#m-surface-6)

<a id="m-native-5"></a>

### `Native`

Registers native configuration while retaining the fluent logical receiver. Keep callbacks safe to repeat.

```csharp
internal FrameworkElement Native { get; }
```

`Components/UIGrid3D.Presentation.cs` L422

<a id="m-surface-6"></a>

### `Surface`

```csharp
internal Border Surface { get; }
```

`Components/UIGrid3D.Presentation.cs` L423

<a id="m-hascontent-7"></a>

### `HasContent`

```csharp
internal bool HasContent { get; }
```

`Components/UIGrid3D.Presentation.cs` L424

<a id="m-cleanups-8"></a>

### `Cleanups`

```csharp
internal List<Action>? Cleanups { get; }
```

`Components/UIGrid3D.Presentation.cs` L425

<a id="m-first-9"></a>

### `First`

```csharp
internal bool First
```

`Components/UIGrid3D.Presentation.cs` L426

<a id="m-x-10"></a>

### `X`

```csharp
internal double X, Y
```

`Components/UIGrid3D.Presentation.cs` L427

<a id="m-y-11"></a>

### `Y`

```csharp
internal double X, Y
```

`Components/UIGrid3D.Presentation.cs` L427

<a id="m-plane-12"></a>

### `Plane`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal Plane(FrameworkElement native, bool content, List<Action>? cleanups = null)
```

`Components/UIGrid3D.Presentation.cs` L429–435

Local names in the expression or body  
[`Native`](UIGrid3D-Plane.md#m-native-5) · [`Surface`](UIGrid3D-Plane.md#m-surface-6) · [`HasContent`](UIGrid3D-Plane.md#m-hascontent-7) · [`Cleanups`](UIGrid3D-Plane.md#m-cleanups-8)

<a id="m-setinteraction-13"></a>

### `SetInteraction`

```csharp
internal void SetInteraction(bool foreground, bool shadow)
```

`Components/UIGrid3D.Presentation.cs` L437–443

Local names in the expression or body  
[`Surface`](UIGrid3D-Plane.md#m-surface-6)

<a id="m-dispose-14"></a>

### `Dispose`

```csharp
public void Dispose()
```

`Components/UIGrid3D.Presentation.cs` L445–449

Local names in the expression or body  
[`ReleaseClip`](UIGrid3D-Plane.md#m-releaseclip-4) · [`Surface`](UIGrid3D-Plane.md#m-surface-6)
