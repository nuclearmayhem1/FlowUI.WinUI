# `NaturalBoundsContext`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Component-facing natural measurement operations available during DefineBounds.

## Declaration

```csharp
public sealed class NaturalBoundsContext
```

`Core/Component/NaturalBoundsContext.cs` L8–228

**Types named in signatures**  
[`BoundsConfiguration`](BoundsConfiguration.md) · [`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`AvailableWidth`](NaturalBoundsContext.md#m-availablewidth-5) · [`AvailableHeight`](NaturalBoundsContext.md#m-availableheight-6) · [`Width`](NaturalBoundsContext.md#m-width-7) · [`Height`](NaturalBoundsContext.md#m-height-8) · [`SetSize`](NaturalBoundsContext.md#m-setsize-12) · [`MeasureSize`](NaturalBoundsContext.md#m-measuresize-14) · [`MeasureWidth`](NaturalBoundsContext.md#m-measurewidth-15) · [`MeasureHeight`](NaturalBoundsContext.md#m-measureheight-16) · [`Measure`](NaturalBoundsContext.md#m-measure-17) · [`MeasureVertical`](NaturalBoundsContext.md#m-measurevertical-18) · [`MeasureHorizontal`](NaturalBoundsContext.md#m-measurehorizontal-19) · [`MeasureOverlay`](NaturalBoundsContext.md#m-measureoverlay-20) · [`MeasureExtent`](NaturalBoundsContext.md#m-measureextent-21)

**Implementation**  
[`_owner`](NaturalBoundsContext.md#m-owner-1) · [`_scope`](NaturalBoundsContext.md#m-scope-2) · [`_width`](NaturalBoundsContext.md#m-width-3) · [`_height`](NaturalBoundsContext.md#m-height-4) · [`NaturalBoundsContext`](NaturalBoundsContext.md#m-naturalboundscontext-9) · [`IsComplete`](NaturalBoundsContext.md#m-iscomplete-10) · [`Resolve`](NaturalBoundsContext.md#m-resolve-11) · [`Validate`](NaturalBoundsContext.md#m-validate-13)

<a id="m-availablewidth-5"></a>

### `AvailableWidth`

```csharp
public double AvailableWidth { get; }
```

`Core/Component/NaturalBoundsContext.cs` L16

<a id="m-availableheight-6"></a>

### `AvailableHeight`

```csharp
public double AvailableHeight { get; }
```

`Core/Component/NaturalBoundsContext.cs` L17

<a id="m-width-7"></a>

### `Width`

```csharp
public double Width { get; set; }
```

`Core/Component/NaturalBoundsContext.cs` L19–25

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_width`](NaturalBoundsContext.md#m-width-3) · [`Validate`](NaturalBoundsContext.md#m-validate-13)

<a id="m-height-8"></a>

### `Height`

```csharp
public double Height { get; set; }
```

`Core/Component/NaturalBoundsContext.cs` L27–33

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_height`](NaturalBoundsContext.md#m-height-4) · [`Validate`](NaturalBoundsContext.md#m-validate-13)

<a id="m-setsize-12"></a>

### `SetSize`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public void SetSize(double width, double height)
```

`Core/Component/NaturalBoundsContext.cs` L54–58

Local names in the expression or body  
[`Width`](NaturalBoundsContext.md#m-width-7) · [`Height`](NaturalBoundsContext.md#m-height-8)

```csharp
public void SetSize(Size size)
```

`Core/Component/NaturalBoundsContext.cs` L60–61

Local names in the expression or body  
[`Width`](NaturalBoundsContext.md#m-width-7) · [`Height`](NaturalBoundsContext.md#m-height-8)

<a id="m-measuresize-14"></a>

### `MeasureSize`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public Size MeasureSize(UIElement element)
```

`Core/Component/NaturalBoundsContext.cs` L71–74

Local names in the expression or body  
[`AvailableWidth`](NaturalBoundsContext.md#m-availablewidth-5) · [`AvailableHeight`](NaturalBoundsContext.md#m-availableheight-6)

```csharp
public Size MeasureSize( UIElement element, Size available)
```

`Core/Component/NaturalBoundsContext.cs` L76–90

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_owner`](NaturalBoundsContext.md#m-owner-1) · [`_scope`](NaturalBoundsContext.md#m-scope-2)

<a id="m-measurewidth-15"></a>

### `MeasureWidth`

```csharp
public double MeasureWidth(UIElement element)
```

`Core/Component/NaturalBoundsContext.cs` L92–93

Local names in the expression or body  
[`Width`](NaturalBoundsContext.md#m-width-7) · [`MeasureSize`](NaturalBoundsContext.md#m-measuresize-14)

<a id="m-measureheight-16"></a>

### `MeasureHeight`

```csharp
public double MeasureHeight(UIElement element)
```

`Core/Component/NaturalBoundsContext.cs` L95–96

Local names in the expression or body  
[`Height`](NaturalBoundsContext.md#m-height-8) · [`MeasureSize`](NaturalBoundsContext.md#m-measuresize-14)

<a id="m-measure-17"></a>

### `Measure`

```csharp
public void Measure(UIElement element)
```

`Core/Component/NaturalBoundsContext.cs` L98–99

Local names in the expression or body  
[`SetSize`](NaturalBoundsContext.md#m-setsize-12) · [`MeasureSize`](NaturalBoundsContext.md#m-measuresize-14)

<a id="m-measurevertical-18"></a>

### `MeasureVertical`

```csharp
public void MeasureVertical( IEnumerable<UIElement> elements, double spacing = 0)
```

`Core/Component/NaturalBoundsContext.cs` L101–130

Local names in the expression or body  
[`AvailableWidth`](NaturalBoundsContext.md#m-availablewidth-5) · [`Width`](NaturalBoundsContext.md#m-width-7) · [`Height`](NaturalBoundsContext.md#m-height-8) · [`SetSize`](NaturalBoundsContext.md#m-setsize-12) · [`Validate`](NaturalBoundsContext.md#m-validate-13) · [`MeasureSize`](NaturalBoundsContext.md#m-measuresize-14)

<a id="m-measurehorizontal-19"></a>

### `MeasureHorizontal`

```csharp
public void MeasureHorizontal( IEnumerable<UIElement> elements, double spacing = 0)
```

`Core/Component/NaturalBoundsContext.cs` L132–161

Local names in the expression or body  
[`AvailableHeight`](NaturalBoundsContext.md#m-availableheight-6) · [`Width`](NaturalBoundsContext.md#m-width-7) · [`Height`](NaturalBoundsContext.md#m-height-8) · [`SetSize`](NaturalBoundsContext.md#m-setsize-12) · [`Validate`](NaturalBoundsContext.md#m-validate-13) · [`MeasureSize`](NaturalBoundsContext.md#m-measuresize-14)

<a id="m-measureoverlay-20"></a>

### `MeasureOverlay`

```csharp
public void MeasureOverlay( IEnumerable<UIElement> elements)
```

`Core/Component/NaturalBoundsContext.cs` L163–178

Local names in the expression or body  
[`Width`](NaturalBoundsContext.md#m-width-7) · [`Height`](NaturalBoundsContext.md#m-height-8) · [`SetSize`](NaturalBoundsContext.md#m-setsize-12) · [`MeasureSize`](NaturalBoundsContext.md#m-measuresize-14)

<a id="m-measureextent-21"></a>

### `MeasureExtent`

Explicitly computes the union of resolved visual rectangles, including displacement.

```csharp
public Rect MeasureExtent( IEnumerable<UIElement> elements, Rect reference, Func<UIElement, BoundsConfiguration, Size> measureNatural)
```

`Core/Component/NaturalBoundsContext.cs` L182–226

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_owner`](NaturalBoundsContext.md#m-owner-1) · [`Width`](NaturalBoundsContext.md#m-width-7) · [`Height`](NaturalBoundsContext.md#m-height-8) · [`Resolve`](NaturalBoundsContext.md#m-resolve-11) · [`Validate`](NaturalBoundsContext.md#m-validate-13)

<a id="m-owner-1"></a>

### `_owner`

```csharp
private readonly UIElement _owner
```

`Core/Component/NaturalBoundsContext.cs` L10

<a id="m-scope-2"></a>

### `_scope`

```csharp
private readonly object? _scope
```

`Core/Component/NaturalBoundsContext.cs` L11

<a id="m-width-3"></a>

### `_width`

```csharp
private double? _width
```

`Core/Component/NaturalBoundsContext.cs` L13

<a id="m-height-4"></a>

### `_height`

```csharp
private double? _height
```

`Core/Component/NaturalBoundsContext.cs` L14

<a id="m-naturalboundscontext-9"></a>

### `NaturalBoundsContext`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal NaturalBoundsContext( UIElement owner, Size available, object? scope = null)
```

`Core/Component/NaturalBoundsContext.cs` L35–44

Local names in the expression or body  
[`_owner`](NaturalBoundsContext.md#m-owner-1) · [`_scope`](NaturalBoundsContext.md#m-scope-2) · [`AvailableWidth`](NaturalBoundsContext.md#m-availablewidth-5) · [`AvailableHeight`](NaturalBoundsContext.md#m-availableheight-6) · [`Width`](NaturalBoundsContext.md#m-width-7) · [`Height`](NaturalBoundsContext.md#m-height-8)

<a id="m-iscomplete-10"></a>

### `IsComplete`

```csharp
internal bool IsComplete { get; }
```

`Core/Component/NaturalBoundsContext.cs` L46–47

Local names in the expression or body  
[`_width`](NaturalBoundsContext.md#m-width-3) · [`_height`](NaturalBoundsContext.md#m-height-4)

Expression  `_width.HasValue && _height.HasValue`

<a id="m-resolve-11"></a>

### `Resolve`

```csharp
internal Size Resolve(Size natural)
```

`Core/Component/NaturalBoundsContext.cs` L49–52

Local names in the expression or body  
[`_width`](NaturalBoundsContext.md#m-width-3) · [`_height`](NaturalBoundsContext.md#m-height-4) · [`Width`](NaturalBoundsContext.md#m-width-7) · [`Height`](NaturalBoundsContext.md#m-height-8)

<a id="m-validate-13"></a>

### `Validate`

```csharp
private static double Validate(double value)
```

`Core/Component/NaturalBoundsContext.cs` L63–69

Direct throws in source include `ArgumentOutOfRangeException`.
