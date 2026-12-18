# `BoundsConfiguration`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · record

Immutable sizing, anchors, overflow and ordered spatial operations.

## Declaration

```csharp
public readonly record struct BoundsConfiguration
```

`Core/Geometry/BoundsConfiguration.cs` L7–119

**Types named in signatures**  
[`Anchor`](Anchor.md) · [`BoundsDirection`](BoundsDirection.md) · [`BoundsExtent`](BoundsExtent.md) · [`BoundsOperation`](BoundsOperation.md) · [`BoundsOverflow`](BoundsOverflow.md)

## Members

**Public and protected**  
[`Width`](BoundsConfiguration.md#m-width-1) · [`Height`](BoundsConfiguration.md#m-height-2) · [`Overflow`](BoundsConfiguration.md#m-overflow-3) · [`IsAnchored`](BoundsConfiguration.md#m-isanchored-4) · [`Position`](BoundsConfiguration.md#m-position-5) · [`Extent`](BoundsConfiguration.md#m-extent-6) · [`IsFullAuto`](BoundsConfiguration.md#m-isfullauto-9) · [`Auto`](BoundsConfiguration.md#m-auto-13) · [`Fill`](BoundsConfiguration.md#m-fill-14) · [`TopEdge`](BoundsConfiguration.md#m-topedge-15) · [`BottomEdge`](BoundsConfiguration.md#m-bottomedge-16) · [`LeftEdge`](BoundsConfiguration.md#m-leftedge-17) · [`RightEdge`](BoundsConfiguration.md#m-rightedge-18) · [`Center`](BoundsConfiguration.md#m-center-19) · [`TopLeft`](BoundsConfiguration.md#m-topleft-20) · [`TopRight`](BoundsConfiguration.md#m-topright-21) · [`BottomLeft`](BoundsConfiguration.md#m-bottomleft-22) · [`BottomRight`](BoundsConfiguration.md#m-bottomright-23) · [`FromAnchors`](BoundsConfiguration.md#m-fromanchors-24)

**Implementation**  
[`Operations`](BoundsConfiguration.md#m-operations-7) · [`Append`](BoundsConfiguration.md#m-append-8) · [`ControlsWidth`](BoundsConfiguration.md#m-controlswidth-10) · [`ControlsHeight`](BoundsConfiguration.md#m-controlsheight-11) · [`AltersAxis`](BoundsConfiguration.md#m-altersaxis-12)

<a id="m-width-1"></a>

### `Width`

```csharp
public BoundsExtent Width { get; init; }
```

`Core/Geometry/BoundsConfiguration.cs` L9

<a id="m-height-2"></a>

### `Height`

```csharp
public BoundsExtent Height { get; init; }
```

`Core/Geometry/BoundsConfiguration.cs` L10

<a id="m-overflow-3"></a>

### `Overflow`

```csharp
public BoundsOverflow Overflow { get; init; }
```

`Core/Geometry/BoundsConfiguration.cs` L12

<a id="m-isanchored-4"></a>

### `IsAnchored`

```csharp
public bool IsAnchored { get; init; }
```

`Core/Geometry/BoundsConfiguration.cs` L14

<a id="m-position-5"></a>

### `Position`

```csharp
public Anchor Position { get; init; }
```

`Core/Geometry/BoundsConfiguration.cs` L16

<a id="m-extent-6"></a>

### `Extent`

```csharp
public Anchor Extent { get; init; }
```

`Core/Geometry/BoundsConfiguration.cs` L17

<a id="m-isfullauto-9"></a>

### `IsFullAuto`

```csharp
public bool IsFullAuto { get; }
```

`Core/Geometry/BoundsConfiguration.cs` L29–33

Local names in the expression or body  
[`Width`](BoundsConfiguration.md#m-width-1) · [`Height`](BoundsConfiguration.md#m-height-2) · [`IsAnchored`](BoundsConfiguration.md#m-isanchored-4) · [`Operations`](BoundsConfiguration.md#m-operations-7)

Expression  `!IsAnchored &&
        Width.IsAuto &&
        Height.IsAuto &&
        Operations.IsDefaultOrEmpty`

<a id="m-auto-13"></a>

### `Auto`

Preserve the native baseline when there are no spatial modifications.

Leaves natural measurement and native presentation unchanged.

```csharp
public static BoundsConfiguration Auto { get; }
```

`Core/Geometry/BoundsConfiguration.cs` L64

Expression  `default`

<a id="m-fill-14"></a>

### `Fill`

Anchors to the entire natural reference rectangle, enabling geometric operations.

```csharp
public static BoundsConfiguration Fill { get; }
```

`Core/Geometry/BoundsConfiguration.cs` L67–68

Local names in the expression or body  
[`TopLeft`](BoundsConfiguration.md#m-topleft-20) · [`BottomRight`](BoundsConfiguration.md#m-bottomright-23) · [`FromAnchors`](BoundsConfiguration.md#m-fromanchors-24)

Expression  `FromAnchors(Anchor.TopLeft, Anchor.BottomRight)`

<a id="m-topedge-15"></a>

### `TopEdge`

```csharp
public static BoundsConfiguration TopEdge { get; }
```

`Core/Geometry/BoundsConfiguration.cs` L70–71

Local names in the expression or body  
[`TopLeft`](BoundsConfiguration.md#m-topleft-20) · [`TopRight`](BoundsConfiguration.md#m-topright-21) · [`FromAnchors`](BoundsConfiguration.md#m-fromanchors-24)

Expression  `FromAnchors(Anchor.TopLeft, Anchor.TopRight)`

<a id="m-bottomedge-16"></a>

### `BottomEdge`

```csharp
public static BoundsConfiguration BottomEdge { get; }
```

`Core/Geometry/BoundsConfiguration.cs` L73–74

Local names in the expression or body  
[`BottomLeft`](BoundsConfiguration.md#m-bottomleft-22) · [`BottomRight`](BoundsConfiguration.md#m-bottomright-23) · [`FromAnchors`](BoundsConfiguration.md#m-fromanchors-24)

Expression  `FromAnchors(Anchor.BottomLeft, Anchor.BottomRight)`

<a id="m-leftedge-17"></a>

### `LeftEdge`

```csharp
public static BoundsConfiguration LeftEdge { get; }
```

`Core/Geometry/BoundsConfiguration.cs` L76–77

Local names in the expression or body  
[`TopLeft`](BoundsConfiguration.md#m-topleft-20) · [`BottomLeft`](BoundsConfiguration.md#m-bottomleft-22) · [`FromAnchors`](BoundsConfiguration.md#m-fromanchors-24)

Expression  `FromAnchors(Anchor.TopLeft, Anchor.BottomLeft)`

<a id="m-rightedge-18"></a>

### `RightEdge`

```csharp
public static BoundsConfiguration RightEdge { get; }
```

`Core/Geometry/BoundsConfiguration.cs` L79–80

Local names in the expression or body  
[`TopRight`](BoundsConfiguration.md#m-topright-21) · [`BottomRight`](BoundsConfiguration.md#m-bottomright-23) · [`FromAnchors`](BoundsConfiguration.md#m-fromanchors-24)

Expression  `FromAnchors(Anchor.TopRight, Anchor.BottomRight)`

<a id="m-center-19"></a>

### `Center`

```csharp
public static BoundsConfiguration Center { get; }
```

`Core/Geometry/BoundsConfiguration.cs` L82–83

Local names in the expression or body  
[`FromAnchors`](BoundsConfiguration.md#m-fromanchors-24)

Expression  `FromAnchors(Anchor.Center, Anchor.Center)`

<a id="m-topleft-20"></a>

### `TopLeft`

```csharp
public static BoundsConfiguration TopLeft { get; }
```

`Core/Geometry/BoundsConfiguration.cs` L85–86

Local names in the expression or body  
[`FromAnchors`](BoundsConfiguration.md#m-fromanchors-24)

Expression  `FromAnchors(Anchor.TopLeft, Anchor.TopLeft)`

<a id="m-topright-21"></a>

### `TopRight`

```csharp
public static BoundsConfiguration TopRight { get; }
```

`Core/Geometry/BoundsConfiguration.cs` L88–89

Local names in the expression or body  
[`FromAnchors`](BoundsConfiguration.md#m-fromanchors-24)

Expression  `FromAnchors(Anchor.TopRight, Anchor.TopRight)`

<a id="m-bottomleft-22"></a>

### `BottomLeft`

```csharp
public static BoundsConfiguration BottomLeft { get; }
```

`Core/Geometry/BoundsConfiguration.cs` L91–92

Local names in the expression or body  
[`FromAnchors`](BoundsConfiguration.md#m-fromanchors-24)

Expression  `FromAnchors(Anchor.BottomLeft, Anchor.BottomLeft)`

<a id="m-bottomright-23"></a>

### `BottomRight`

```csharp
public static BoundsConfiguration BottomRight { get; }
```

`Core/Geometry/BoundsConfiguration.cs` L94–95

Local names in the expression or body  
[`FromAnchors`](BoundsConfiguration.md#m-fromanchors-24)

Expression  `FromAnchors(Anchor.BottomRight, Anchor.BottomRight)`

<a id="m-fromanchors-24"></a>

### `FromAnchors`

Choose position and extent anchors explicitly before applying anchored operations.

Creates a normalized rectangle from two anchors in the natural reference rectangle.

```csharp
public static BoundsConfiguration FromAnchors( Anchor position, Anchor extent)
```

`Core/Geometry/BoundsConfiguration.cs` L98–118

Direct throws in source include `ArgumentException`.

Local names in the expression or body  
[`IsAnchored`](BoundsConfiguration.md#m-isanchored-4) · [`Position`](BoundsConfiguration.md#m-position-5) · [`Extent`](BoundsConfiguration.md#m-extent-6)

<a id="m-operations-7"></a>

### `Operations`

```csharp
internal ImmutableArray<BoundsOperation> Operations { get; init; }
```

`Core/Geometry/BoundsConfiguration.cs` L19

<a id="m-append-8"></a>

### `Append`

```csharp
internal BoundsConfiguration Append(BoundsOperation operation)
```

`Core/Geometry/BoundsConfiguration.cs` L21–27

Local names in the expression or body  
[`Operations`](BoundsConfiguration.md#m-operations-7)

<a id="m-controlswidth-10"></a>

### `ControlsWidth`

```csharp
internal bool ControlsWidth { get; }
```

`Core/Geometry/BoundsConfiguration.cs` L35–38

Local names in the expression or body  
[`Width`](BoundsConfiguration.md#m-width-1) · [`IsAnchored`](BoundsConfiguration.md#m-isanchored-4) · [`Position`](BoundsConfiguration.md#m-position-5) · [`Extent`](BoundsConfiguration.md#m-extent-6) · [`AltersAxis`](BoundsConfiguration.md#m-altersaxis-12)

Expression  `!Width.IsAuto ||
        (IsAnchored && Extent.X - Position.X != 2) ||
        AltersAxis(BoundsDirection.Horizontal)`

<a id="m-controlsheight-11"></a>

### `ControlsHeight`

```csharp
internal bool ControlsHeight { get; }
```

`Core/Geometry/BoundsConfiguration.cs` L40–43

Local names in the expression or body  
[`Height`](BoundsConfiguration.md#m-height-2) · [`IsAnchored`](BoundsConfiguration.md#m-isanchored-4) · [`Position`](BoundsConfiguration.md#m-position-5) · [`Extent`](BoundsConfiguration.md#m-extent-6) · [`AltersAxis`](BoundsConfiguration.md#m-altersaxis-12)

Expression  `!Height.IsAuto ||
        (IsAnchored && Extent.Y - Position.Y != 2) ||
        AltersAxis(BoundsDirection.Vertical)`

<a id="m-altersaxis-12"></a>

### `AltersAxis`

```csharp
private bool AltersAxis(BoundsDirection axis)
```

`Core/Geometry/BoundsConfiguration.cs` L45–61

Local names in the expression or body  
[`Operations`](BoundsConfiguration.md#m-operations-7)
