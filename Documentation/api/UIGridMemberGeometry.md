# `UIGridMemberGeometry`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core.Component` · class

Nullable horizontal and vertical overrides for one participant's geometry.

## Declaration

```csharp
public sealed class UIGridMemberGeometry
```

`Core/Component/UIGridMemberGeometry.cs` L7–134

**Types named in signatures**  
[`UIFlexGrid`](UIFlexGrid.md) · [`UIProperty<T>`](UIProperty-T.md)

## Members

**Public and protected**  
[`WeightX`](UIGridMemberGeometry.md#m-weightx-11) · [`WeightY`](UIGridMemberGeometry.md#m-weighty-12) · [`ExtentX`](UIGridMemberGeometry.md#m-extentx-13) · [`ExtentY`](UIGridMemberGeometry.md#m-extenty-14) · [`OffsetX`](UIGridMemberGeometry.md#m-offsetx-15) · [`OffsetY`](UIGridMemberGeometry.md#m-offsety-16) · [`GreedyX`](UIGridMemberGeometry.md#m-greedyx-17) · [`GreedyY`](UIGridMemberGeometry.md#m-greedyy-18)

**Implementation**  
[`_owner`](UIGridMemberGeometry.md#m-owner-1) · [`_isDetached`](UIGridMemberGeometry.md#m-isdetached-2) · [`_weightX`](UIGridMemberGeometry.md#m-weightx-3) · [`_weightY`](UIGridMemberGeometry.md#m-weighty-4) · [`_extentX`](UIGridMemberGeometry.md#m-extentx-5) · [`_extentY`](UIGridMemberGeometry.md#m-extenty-6) · [`_offsetX`](UIGridMemberGeometry.md#m-offsetx-7) · [`_offsetY`](UIGridMemberGeometry.md#m-offsety-8) · [`_greedyX`](UIGridMemberGeometry.md#m-greedyx-9) · [`_greedyY`](UIGridMemberGeometry.md#m-greedyy-10) · [`UIGridMemberGeometry`](UIGridMemberGeometry.md#m-uigridmembergeometry-19) · [`SetValue`](UIGridMemberGeometry.md#m-setvalue-20) · [`Detach`](UIGridMemberGeometry.md#m-detach-21) · [`CopyFrom`](UIGridMemberGeometry.md#m-copyfrom-22) · [`IsFinite`](UIGridMemberGeometry.md#m-isfinite-23) · [`IsNonNegative`](UIGridMemberGeometry.md#m-isnonnegative-24)

<a id="m-weightx-11"></a>

### `WeightX`

Set the relative horizontal preference on the geometry object. A null override uses the grid default.

```csharp
public double? WeightX { get; set; }
```

`Core/Component/UIGridMemberGeometry.cs` L24–28

Local names in the expression or body  
[`_weightX`](UIGridMemberGeometry.md#m-weightx-3) · [`SetValue`](UIGridMemberGeometry.md#m-setvalue-20)

<a id="m-weighty-12"></a>

### `WeightY`

```csharp
public double? WeightY { get; set; }
```

`Core/Component/UIGridMemberGeometry.cs` L30–34

Local names in the expression or body  
[`_weightY`](UIGridMemberGeometry.md#m-weighty-4) · [`SetValue`](UIGridMemberGeometry.md#m-setvalue-20)

<a id="m-extentx-13"></a>

### `ExtentX`

```csharp
public double? ExtentX { get; set; }
```

`Core/Component/UIGridMemberGeometry.cs` L36–40

Local names in the expression or body  
[`_extentX`](UIGridMemberGeometry.md#m-extentx-5) · [`SetValue`](UIGridMemberGeometry.md#m-setvalue-20)

<a id="m-extenty-14"></a>

### `ExtentY`

```csharp
public double? ExtentY { get; set; }
```

`Core/Component/UIGridMemberGeometry.cs` L42–46

Local names in the expression or body  
[`_extentY`](UIGridMemberGeometry.md#m-extenty-6) · [`SetValue`](UIGridMemberGeometry.md#m-setvalue-20)

<a id="m-offsetx-15"></a>

### `OffsetX`

```csharp
public double? OffsetX { get; set; }
```

`Core/Component/UIGridMemberGeometry.cs` L48–52

Local names in the expression or body  
[`_offsetX`](UIGridMemberGeometry.md#m-offsetx-7) · [`SetValue`](UIGridMemberGeometry.md#m-setvalue-20)

<a id="m-offsety-16"></a>

### `OffsetY`

```csharp
public double? OffsetY { get; set; }
```

`Core/Component/UIGridMemberGeometry.cs` L54–58

Local names in the expression or body  
[`_offsetY`](UIGridMemberGeometry.md#m-offsety-8) · [`SetValue`](UIGridMemberGeometry.md#m-setvalue-20)

<a id="m-greedyx-17"></a>

### `GreedyX`

```csharp
public bool? GreedyX { get; set; }
```

`Core/Component/UIGridMemberGeometry.cs` L60–64

Local names in the expression or body  
[`_greedyX`](UIGridMemberGeometry.md#m-greedyx-9) · [`SetValue`](UIGridMemberGeometry.md#m-setvalue-20)

<a id="m-greedyy-18"></a>

### `GreedyY`

Request participation in reclaiming available vertical space, subject to coverage and collisions.

```csharp
public bool? GreedyY { get; set; }
```

`Core/Component/UIGridMemberGeometry.cs` L66–70

Local names in the expression or body  
[`_greedyY`](UIGridMemberGeometry.md#m-greedyy-10) · [`SetValue`](UIGridMemberGeometry.md#m-setvalue-20)

<a id="m-owner-1"></a>

### `_owner`

```csharp
private readonly UIFlexGrid _owner
```

`Core/Component/UIGridMemberGeometry.cs` L9

<a id="m-isdetached-2"></a>

### `_isDetached`

```csharp
private bool _isDetached
```

`Core/Component/UIGridMemberGeometry.cs` L10

<a id="m-weightx-3"></a>

### `_weightX`

```csharp
private readonly UIProperty<double?> _weightX
```

`Core/Component/UIGridMemberGeometry.cs` L12

<a id="m-weighty-4"></a>

### `_weightY`

```csharp
private readonly UIProperty<double?> _weightY
```

`Core/Component/UIGridMemberGeometry.cs` L13

<a id="m-extentx-5"></a>

### `_extentX`

```csharp
private readonly UIProperty<double?> _extentX
```

`Core/Component/UIGridMemberGeometry.cs` L15

<a id="m-extenty-6"></a>

### `_extentY`

```csharp
private readonly UIProperty<double?> _extentY
```

`Core/Component/UIGridMemberGeometry.cs` L16

<a id="m-offsetx-7"></a>

### `_offsetX`

```csharp
private readonly UIProperty<double?> _offsetX
```

`Core/Component/UIGridMemberGeometry.cs` L18

<a id="m-offsety-8"></a>

### `_offsetY`

```csharp
private readonly UIProperty<double?> _offsetY
```

`Core/Component/UIGridMemberGeometry.cs` L19

<a id="m-greedyx-9"></a>

### `_greedyX`

```csharp
private readonly UIProperty<bool?> _greedyX
```

`Core/Component/UIGridMemberGeometry.cs` L21

<a id="m-greedyy-10"></a>

### `_greedyY`

```csharp
private readonly UIProperty<bool?> _greedyY
```

`Core/Component/UIGridMemberGeometry.cs` L22

<a id="m-uigridmembergeometry-19"></a>

### `UIGridMemberGeometry`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal UIGridMemberGeometry(UIFlexGrid owner)
```

`Core/Component/UIGridMemberGeometry.cs` L72–99

Local names in the expression or body  
[`_owner`](UIGridMemberGeometry.md#m-owner-1) · [`_weightX`](UIGridMemberGeometry.md#m-weightx-3) · [`_weightY`](UIGridMemberGeometry.md#m-weighty-4) · [`_extentX`](UIGridMemberGeometry.md#m-extentx-5) · [`_extentY`](UIGridMemberGeometry.md#m-extenty-6) · [`_offsetX`](UIGridMemberGeometry.md#m-offsetx-7) · [`_offsetY`](UIGridMemberGeometry.md#m-offsety-8) · [`_greedyX`](UIGridMemberGeometry.md#m-greedyx-9) · [`_greedyY`](UIGridMemberGeometry.md#m-greedyy-10) · [`WeightX`](UIGridMemberGeometry.md#m-weightx-11) · [`WeightY`](UIGridMemberGeometry.md#m-weighty-12) · [`ExtentX`](UIGridMemberGeometry.md#m-extentx-13) · [`ExtentY`](UIGridMemberGeometry.md#m-extenty-14) · [`OffsetX`](UIGridMemberGeometry.md#m-offsetx-15) · [`OffsetY`](UIGridMemberGeometry.md#m-offsety-16) · [`GreedyX`](UIGridMemberGeometry.md#m-greedyx-17) · [`GreedyY`](UIGridMemberGeometry.md#m-greedyy-18) · [`IsFinite`](UIGridMemberGeometry.md#m-isfinite-23) · [`IsNonNegative`](UIGridMemberGeometry.md#m-isnonnegative-24)

<a id="m-setvalue-20"></a>

### `SetValue`

```csharp
private void SetValue<T>(UIProperty<T> property, T value)
```

`Core/Component/UIGridMemberGeometry.cs` L101–110

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_owner`](UIGridMemberGeometry.md#m-owner-1) · [`_isDetached`](UIGridMemberGeometry.md#m-isdetached-2)

<a id="m-detach-21"></a>

### `Detach`

```csharp
internal void Detach()
```

`Core/Component/UIGridMemberGeometry.cs` L112

Local names in the expression or body  
[`_isDetached`](UIGridMemberGeometry.md#m-isdetached-2)

<a id="m-copyfrom-22"></a>

### `CopyFrom`

```csharp
internal void CopyFrom(UIGridMemberGeometry source)
```

`Core/Component/UIGridMemberGeometry.cs` L114–127

Local names in the expression or body  
[`WeightX`](UIGridMemberGeometry.md#m-weightx-11) · [`WeightY`](UIGridMemberGeometry.md#m-weighty-12) · [`ExtentX`](UIGridMemberGeometry.md#m-extentx-13) · [`ExtentY`](UIGridMemberGeometry.md#m-extenty-14) · [`OffsetX`](UIGridMemberGeometry.md#m-offsetx-15) · [`OffsetY`](UIGridMemberGeometry.md#m-offsety-16) · [`GreedyX`](UIGridMemberGeometry.md#m-greedyx-17) · [`GreedyY`](UIGridMemberGeometry.md#m-greedyy-18)

<a id="m-isfinite-23"></a>

### `IsFinite`

```csharp
private static bool IsFinite(double? value)
```

`Core/Component/UIGridMemberGeometry.cs` L129–130

<a id="m-isnonnegative-24"></a>

### `IsNonNegative`

```csharp
private static bool IsNonNegative(double? value)
```

`Core/Component/UIGridMemberGeometry.cs` L132–133

Local names in the expression or body  
[`IsFinite`](UIGridMemberGeometry.md#m-isfinite-23)
