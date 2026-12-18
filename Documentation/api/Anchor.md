# `Anchor`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · record

Normalized two-axis point resolved against a rectangle.

## Declaration

```csharp
public readonly record struct Anchor(double X, double Y)
```

`Core/Geometry/Anchor.cs` L7–55

## Members

**Public and protected**  
[`TopLeft`](Anchor.md#m-topleft-1) · [`Top`](Anchor.md#m-top-2) · [`TopRight`](Anchor.md#m-topright-3) · [`Left`](Anchor.md#m-left-4) · [`Center`](Anchor.md#m-center-5) · [`Right`](Anchor.md#m-right-6) · [`BottomLeft`](Anchor.md#m-bottomleft-7) · [`Bottom`](Anchor.md#m-bottom-8) · [`BottomRight`](Anchor.md#m-bottomright-9) · [`IsFinite`](Anchor.md#m-isfinite-10) · [`Resolve`](Anchor.md#m-resolve-11) · [`convert to Anchor`](Anchor.md#m-convert-to-anchor-12) · [`operator +`](Anchor.md#m-operator-13) · [`operator -`](Anchor.md#m-operator-14) · [`operator *`](Anchor.md#m-operator-15) · [`operator /`](Anchor.md#m-operator-16)

<a id="m-topleft-1"></a>

### `TopLeft`

```csharp
public static Anchor TopLeft { get; }
```

`Core/Geometry/Anchor.cs` L9

Expression  `new(-1, -1)`

<a id="m-top-2"></a>

### `Top`

```csharp
public static Anchor Top { get; }
```

`Core/Geometry/Anchor.cs` L10

Expression  `new(0, -1)`

<a id="m-topright-3"></a>

### `TopRight`

```csharp
public static Anchor TopRight { get; }
```

`Core/Geometry/Anchor.cs` L11

Expression  `new(1, -1)`

<a id="m-left-4"></a>

### `Left`

```csharp
public static Anchor Left { get; }
```

`Core/Geometry/Anchor.cs` L13

Expression  `new(-1, 0)`

<a id="m-center-5"></a>

### `Center`

```csharp
public static Anchor Center { get; }
```

`Core/Geometry/Anchor.cs` L14

Expression  `new(0, 0)`

<a id="m-right-6"></a>

### `Right`

```csharp
public static Anchor Right { get; }
```

`Core/Geometry/Anchor.cs` L15

Expression  `new(1, 0)`

<a id="m-bottomleft-7"></a>

### `BottomLeft`

```csharp
public static Anchor BottomLeft { get; }
```

`Core/Geometry/Anchor.cs` L17

Expression  `new(-1, 1)`

<a id="m-bottom-8"></a>

### `Bottom`

```csharp
public static Anchor Bottom { get; }
```

`Core/Geometry/Anchor.cs` L18

Expression  `new(0, 1)`

<a id="m-bottomright-9"></a>

### `BottomRight`

```csharp
public static Anchor BottomRight { get; }
```

`Core/Geometry/Anchor.cs` L19

Expression  `new(1, 1)`

<a id="m-isfinite-10"></a>

### `IsFinite`

```csharp
public bool IsFinite { get; }
```

`Core/Geometry/Anchor.cs` L21–22

Expression  `double.IsFinite(X) && double.IsFinite(Y)`

<a id="m-resolve-11"></a>

### `Resolve`

```csharp
public Point Resolve(Rect bounds)
```

`Core/Geometry/Anchor.cs` L24–26

<a id="m-convert-to-anchor-12"></a>

### `convert to Anchor`

```csharp
public static implicit operator Anchor( (double X, double Y) value)
```

`Core/Geometry/Anchor.cs` L28–30

<a id="m-operator-13"></a>

### `operator +`

```csharp
public static Anchor operator +(Anchor a, Anchor b)
```

`Core/Geometry/Anchor.cs` L32–33

<a id="m-operator-14"></a>

### `operator -`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static Anchor operator -(Anchor a, Anchor b)
```

`Core/Geometry/Anchor.cs` L35–36

```csharp
public static Anchor operator -(Anchor a)
```

`Core/Geometry/Anchor.cs` L38–39

<a id="m-operator-15"></a>

### `operator *`

3 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static Anchor operator *(Anchor a, Anchor b)
```

`Core/Geometry/Anchor.cs` L41–42

```csharp
public static Anchor operator *(Anchor a, double value)
```

`Core/Geometry/Anchor.cs` L47–48

```csharp
public static Anchor operator *(double value, Anchor a)
```

`Core/Geometry/Anchor.cs` L50–51

<a id="m-operator-16"></a>

### `operator /`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static Anchor operator /(Anchor a, Anchor b)
```

`Core/Geometry/Anchor.cs` L44–45

```csharp
public static Anchor operator /(Anchor a, double value)
```

`Core/Geometry/Anchor.cs` L53–54
