# `UIGridBoundaryStyle`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core.Component` · class

Independent brush, thickness, corner radius and stroke properties for one boundary overlay.

## Declaration

```csharp
public sealed class UIGridBoundaryStyle
```

`Core/Component/UIGridBoundaryStyle.cs` L13–53

**Types named in signatures**  
[`UIFlexGrid`](UIFlexGrid.md) · [`UIGridStrokePattern`](UIGridStrokePattern.md) · [`UIProperty<T>`](UIProperty-T.md)

## Members

**Public and protected**  
[`Brush`](UIGridBoundaryStyle.md#m-brush-1) · [`Thickness`](UIGridBoundaryStyle.md#m-thickness-2) · [`CornerRadius`](UIGridBoundaryStyle.md#m-cornerradius-3) · [`StrokePattern`](UIGridBoundaryStyle.md#m-strokepattern-4)

**Implementation**  
[`UIGridBoundaryStyle`](UIGridBoundaryStyle.md#m-uigridboundarystyle-5) · [`CopyFrom`](UIGridBoundaryStyle.md#m-copyfrom-6) · [`IsNonNegative`](UIGridBoundaryStyle.md#m-isnonnegative-7)

<a id="m-brush-1"></a>

### `Brush`

```csharp
public UIProperty<Brush?> Brush { get; }
```

`Core/Component/UIGridBoundaryStyle.cs` L15

<a id="m-thickness-2"></a>

### `Thickness`

```csharp
public UIProperty<double> Thickness { get; }
```

`Core/Component/UIGridBoundaryStyle.cs` L16

<a id="m-cornerradius-3"></a>

### `CornerRadius`

```csharp
public UIProperty<double> CornerRadius { get; }
```

`Core/Component/UIGridBoundaryStyle.cs` L17

<a id="m-strokepattern-4"></a>

### `StrokePattern`

```csharp
public UIProperty<UIGridStrokePattern> StrokePattern { get; }
```

`Core/Component/UIGridBoundaryStyle.cs` L18

<a id="m-uigridboundarystyle-5"></a>

### `UIGridBoundaryStyle`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal UIGridBoundaryStyle(UIFlexGrid owner, string name)
```

`Core/Component/UIGridBoundaryStyle.cs` L20–41

Local names in the expression or body  
[`Brush`](UIGridBoundaryStyle.md#m-brush-1) · [`Thickness`](UIGridBoundaryStyle.md#m-thickness-2) · [`CornerRadius`](UIGridBoundaryStyle.md#m-cornerradius-3) · [`StrokePattern`](UIGridBoundaryStyle.md#m-strokepattern-4) · [`IsNonNegative`](UIGridBoundaryStyle.md#m-isnonnegative-7)

<a id="m-copyfrom-6"></a>

### `CopyFrom`

```csharp
internal void CopyFrom(UIGridBoundaryStyle source)
```

`Core/Component/UIGridBoundaryStyle.cs` L43–49

Local names in the expression or body  
[`Brush`](UIGridBoundaryStyle.md#m-brush-1) · [`Thickness`](UIGridBoundaryStyle.md#m-thickness-2) · [`CornerRadius`](UIGridBoundaryStyle.md#m-cornerradius-3) · [`StrokePattern`](UIGridBoundaryStyle.md#m-strokepattern-4)

<a id="m-isnonnegative-7"></a>

### `IsNonNegative`

```csharp
private static bool IsNonNegative(double value)
```

`Core/Component/UIGridBoundaryStyle.cs` L51–52
