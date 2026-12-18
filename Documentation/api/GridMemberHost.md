# `GridMemberHost`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component.GridLayout` · class

Native slot for one logical grid participant.

## Declaration

```csharp
internal sealed class GridMemberHost : Panel
```

`Core/Component/GridLayout/GridMemberHost.cs` L10–64

## Members

**Implementation**  
[`_clip`](GridMemberHost.md#m-clip-1) · [`Member`](GridMemberHost.md#m-member-2) · [`Representation`](GridMemberHost.md#m-representation-3) · [`GridMemberHost`](GridMemberHost.md#m-gridmemberhost-4) · [`SetSpatialVisibility`](GridMemberHost.md#m-setspatialvisibility-5) · [`ReleaseRepresentation`](GridMemberHost.md#m-releaserepresentation-6) · [`MeasureOverride`](GridMemberHost.md#m-measureoverride-7) · [`ArrangeOverride`](GridMemberHost.md#m-arrangeoverride-8)

<a id="m-clip-1"></a>

### `_clip`

```csharp
private readonly RectangleGeometry _clip
```

`Core/Component/GridLayout/GridMemberHost.cs` L12

<a id="m-member-2"></a>

### `Member`

```csharp
internal FlowElement Member { get; }
```

`Core/Component/GridLayout/GridMemberHost.cs` L14

<a id="m-representation-3"></a>

### `Representation`

```csharp
internal FrameworkElement Representation { get; }
```

`Core/Component/GridLayout/GridMemberHost.cs` L16

<a id="m-gridmemberhost-4"></a>

### `GridMemberHost`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal GridMemberHost( FlowElement member, FrameworkElement representation)
```

`Core/Component/GridLayout/GridMemberHost.cs` L18–28

Local names in the expression or body  
[`_clip`](GridMemberHost.md#m-clip-1) · [`Member`](GridMemberHost.md#m-member-2) · [`Representation`](GridMemberHost.md#m-representation-3)

<a id="m-setspatialvisibility-5"></a>

### `SetSpatialVisibility`

```csharp
internal void SetSpatialVisibility(bool visible)
```

`Core/Component/GridLayout/GridMemberHost.cs` L30–37

<a id="m-releaserepresentation-6"></a>

### `ReleaseRepresentation`

```csharp
internal void ReleaseRepresentation()
```

`Core/Component/GridLayout/GridMemberHost.cs` L39–42

Local names in the expression or body  
[`Representation`](GridMemberHost.md#m-representation-3)

<a id="m-measureoverride-7"></a>

### `MeasureOverride`

```csharp
protected override Size MeasureOverride(Size availableSize)
```

`Core/Component/GridLayout/GridMemberHost.cs` L44–49

Local names in the expression or body  
[`Representation`](GridMemberHost.md#m-representation-3)

<a id="m-arrangeoverride-8"></a>

### `ArrangeOverride`

```csharp
protected override Size ArrangeOverride(Size finalSize)
```

`Core/Component/GridLayout/GridMemberHost.cs` L51–63

Local names in the expression or body  
[`_clip`](GridMemberHost.md#m-clip-1) · [`Representation`](GridMemberHost.md#m-representation-3)
