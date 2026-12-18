# `SpatialMeasureMember`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

One measurable logical participant and its available size.

## Declaration

```csharp
public sealed class SpatialMeasureMember
```

`Core/Component/SpatialMeasureMember.cs` L6–57

**Types named in signatures**  
[`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`Element`](SpatialMeasureMember.md#m-element-5) · [`AvailableSize`](SpatialMeasureMember.md#m-availablesize-6) · [`Measure`](SpatialMeasureMember.md#m-measure-8) · [`MeasureWidth`](SpatialMeasureMember.md#m-measurewidth-9) · [`MeasureHeight`](SpatialMeasureMember.md#m-measureheight-10)

**Implementation**  
[`_measure`](SpatialMeasureMember.md#m-measure-1) · [`_lastConstraint`](SpatialMeasureMember.md#m-lastconstraint-2) · [`_lastMeasurement`](SpatialMeasureMember.md#m-lastmeasurement-3) · [`_hasMeasurement`](SpatialMeasureMember.md#m-hasmeasurement-4) · [`SpatialMeasureMember`](SpatialMeasureMember.md#m-spatialmeasuremember-7)

<a id="m-element-5"></a>

### `Element`

```csharp
public UIElement Element { get; }
```

`Core/Component/SpatialMeasureMember.cs` L14

<a id="m-availablesize-6"></a>

### `AvailableSize`

```csharp
public Size AvailableSize { get; }
```

`Core/Component/SpatialMeasureMember.cs` L16

<a id="m-measure-8"></a>

### `Measure`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public Size Measure()
```

`Core/Component/SpatialMeasureMember.cs` L28–29

Local names in the expression or body  
[`AvailableSize`](SpatialMeasureMember.md#m-availablesize-6)

```csharp
public Size Measure(Size availableSize)
```

`Core/Component/SpatialMeasureMember.cs` L31–44

Local names in the expression or body  
[`_measure`](SpatialMeasureMember.md#m-measure-1) · [`_lastConstraint`](SpatialMeasureMember.md#m-lastconstraint-2) · [`_lastMeasurement`](SpatialMeasureMember.md#m-lastmeasurement-3) · [`_hasMeasurement`](SpatialMeasureMember.md#m-hasmeasurement-4)

<a id="m-measurewidth-9"></a>

### `MeasureWidth`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public double MeasureWidth()
```

`Core/Component/SpatialMeasureMember.cs` L46–47

Local names in the expression or body  
[`Measure`](SpatialMeasureMember.md#m-measure-8)

```csharp
public double MeasureWidth(Size availableSize)
```

`Core/Component/SpatialMeasureMember.cs` L52–53

Local names in the expression or body  
[`Measure`](SpatialMeasureMember.md#m-measure-8)

<a id="m-measureheight-10"></a>

### `MeasureHeight`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public double MeasureHeight()
```

`Core/Component/SpatialMeasureMember.cs` L49–50

Local names in the expression or body  
[`Measure`](SpatialMeasureMember.md#m-measure-8)

```csharp
public double MeasureHeight(Size availableSize)
```

`Core/Component/SpatialMeasureMember.cs` L55–56

Local names in the expression or body  
[`Measure`](SpatialMeasureMember.md#m-measure-8)

<a id="m-measure-1"></a>

### `_measure`

```csharp
private readonly Func<Size, Size> _measure
```

`Core/Component/SpatialMeasureMember.cs` L8

<a id="m-lastconstraint-2"></a>

### `_lastConstraint`

```csharp
private Size _lastConstraint
```

`Core/Component/SpatialMeasureMember.cs` L10

<a id="m-lastmeasurement-3"></a>

### `_lastMeasurement`

```csharp
private Size _lastMeasurement
```

`Core/Component/SpatialMeasureMember.cs` L11

<a id="m-hasmeasurement-4"></a>

### `_hasMeasurement`

```csharp
private bool _hasMeasurement
```

`Core/Component/SpatialMeasureMember.cs` L12

<a id="m-spatialmeasuremember-7"></a>

### `SpatialMeasureMember`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal SpatialMeasureMember( UIElement element, Size availableSize, Func<Size, Size> measure)
```

`Core/Component/SpatialMeasureMember.cs` L18–26

Local names in the expression or body  
[`_measure`](SpatialMeasureMember.md#m-measure-1) · [`Element`](SpatialMeasureMember.md#m-element-5) · [`AvailableSize`](SpatialMeasureMember.md#m-availablesize-6)
