# `SpatialMeasureContext`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Describes available dimensions, children and subroots for spatial measurement.

## Declaration

```csharp
public sealed class SpatialMeasureContext
```

`Core/Component/SpatialMeasureContext.cs` L7–123

**Types named in signatures**  
[`SpatialMeasureMember`](SpatialMeasureMember.md) · [`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`AvailableSize`](SpatialMeasureContext.md#m-availablesize-1) · [`AutoWidth`](SpatialMeasureContext.md#m-autowidth-2) · [`AutoHeight`](SpatialMeasureContext.md#m-autoheight-3) · [`Children`](SpatialMeasureContext.md#m-children-4) · [`Subroots`](SpatialMeasureContext.md#m-subroots-5) · [`MeasureChild`](SpatialMeasureContext.md#m-measurechild-7) · [`MeasureSubroot`](SpatialMeasureContext.md#m-measuresubroot-8) · [`MeasureVertical`](SpatialMeasureContext.md#m-measurevertical-9) · [`MeasureHorizontal`](SpatialMeasureContext.md#m-measurehorizontal-10) · [`MeasureOverlay`](SpatialMeasureContext.md#m-measureoverlay-11)

**Implementation**  
[`SpatialMeasureContext`](SpatialMeasureContext.md#m-spatialmeasurecontext-6) · [`Find`](SpatialMeasureContext.md#m-find-12)

<a id="m-availablesize-1"></a>

### `AvailableSize`

```csharp
public Size AvailableSize { get; }
```

`Core/Component/SpatialMeasureContext.cs` L9

<a id="m-autowidth-2"></a>

### `AutoWidth`

```csharp
public bool AutoWidth { get; }
```

`Core/Component/SpatialMeasureContext.cs` L11

<a id="m-autoheight-3"></a>

### `AutoHeight`

```csharp
public bool AutoHeight { get; }
```

`Core/Component/SpatialMeasureContext.cs` L12

<a id="m-children-4"></a>

### `Children`

```csharp
public IReadOnlyList<SpatialMeasureMember> Children { get; }
```

`Core/Component/SpatialMeasureContext.cs` L14

<a id="m-subroots-5"></a>

### `Subroots`

```csharp
public IReadOnlyList<SpatialMeasureMember> Subroots { get; }
```

`Core/Component/SpatialMeasureContext.cs` L15

<a id="m-measurechild-7"></a>

### `MeasureChild`

```csharp
public Size MeasureChild(UIElement element)
```

`Core/Component/SpatialMeasureContext.cs` L33–34

Local names in the expression or body  
[`Children`](SpatialMeasureContext.md#m-children-4) · [`Find`](SpatialMeasureContext.md#m-find-12)

<a id="m-measuresubroot-8"></a>

### `MeasureSubroot`

```csharp
public Size MeasureSubroot(UIElement root)
```

`Core/Component/SpatialMeasureContext.cs` L36–37

Local names in the expression or body  
[`Subroots`](SpatialMeasureContext.md#m-subroots-5) · [`Find`](SpatialMeasureContext.md#m-find-12)

<a id="m-measurevertical-9"></a>

### `MeasureVertical`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public Size MeasureVertical(double spacing = 0)
```

`Core/Component/SpatialMeasureContext.cs` L39–40

Local names in the expression or body  
[`Children`](SpatialMeasureContext.md#m-children-4)

```csharp
public Size MeasureVertical( IEnumerable<SpatialMeasureMember> members, double spacing = 0)
```

`Core/Component/SpatialMeasureContext.cs` L48–69

<a id="m-measurehorizontal-10"></a>

### `MeasureHorizontal`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public Size MeasureHorizontal(double spacing = 0)
```

`Core/Component/SpatialMeasureContext.cs` L42–43

Local names in the expression or body  
[`Children`](SpatialMeasureContext.md#m-children-4)

```csharp
public Size MeasureHorizontal( IEnumerable<SpatialMeasureMember> members, double spacing = 0)
```

`Core/Component/SpatialMeasureContext.cs` L71–92

<a id="m-measureoverlay-11"></a>

### `MeasureOverlay`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public Size MeasureOverlay()
```

`Core/Component/SpatialMeasureContext.cs` L45–46

Local names in the expression or body  
[`Children`](SpatialMeasureContext.md#m-children-4)

```csharp
public Size MeasureOverlay( IEnumerable<SpatialMeasureMember> members)
```

`Core/Component/SpatialMeasureContext.cs` L94–109

<a id="m-spatialmeasurecontext-6"></a>

### `SpatialMeasureContext`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal SpatialMeasureContext( Size availableSize, bool autoWidth, bool autoHeight, IReadOnlyList<SpatialMeasureMember> children, IReadOnlyList<SpatialMeasureMember> subroots)
```

`Core/Component/SpatialMeasureContext.cs` L17–31

Local names in the expression or body  
[`AvailableSize`](SpatialMeasureContext.md#m-availablesize-1) · [`AutoWidth`](SpatialMeasureContext.md#m-autowidth-2) · [`AutoHeight`](SpatialMeasureContext.md#m-autoheight-3) · [`Children`](SpatialMeasureContext.md#m-children-4) · [`Subroots`](SpatialMeasureContext.md#m-subroots-5)

<a id="m-find-12"></a>

### `Find`

```csharp
private static SpatialMeasureMember Find( IReadOnlyList<SpatialMeasureMember> members, UIElement element)
```

`Core/Component/SpatialMeasureContext.cs` L111–122

Direct throws in source include `ArgumentException`.
