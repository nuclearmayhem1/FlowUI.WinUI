# `BoundsDirection`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · enum

Directional choice used by bounds operations.

## Declaration

```csharp
[Flags] public enum BoundsDirection
```

`Core/Geometry/BoundsDirection.cs` L5–24

## Members

**Public and protected**  
[`None`](BoundsDirection.md#m-none-1) · [`Left`](BoundsDirection.md#m-left-2) · [`Top`](BoundsDirection.md#m-top-3) · [`Right`](BoundsDirection.md#m-right-4) · [`Bottom`](BoundsDirection.md#m-bottom-5) · [`TopLeft`](BoundsDirection.md#m-topleft-6) · [`TopRight`](BoundsDirection.md#m-topright-7) · [`BottomLeft`](BoundsDirection.md#m-bottomleft-8) · [`BottomRight`](BoundsDirection.md#m-bottomright-9) · [`Horizontal`](BoundsDirection.md#m-horizontal-10) · [`Vertical`](BoundsDirection.md#m-vertical-11) · [`All`](BoundsDirection.md#m-all-12)

<a id="m-none-1"></a>

### `None`

```csharp
None = 0
```

`Core/Geometry/BoundsDirection.cs` L8

<a id="m-left-2"></a>

### `Left`

```csharp
Left = 1 << 0
```

`Core/Geometry/BoundsDirection.cs` L10

<a id="m-top-3"></a>

### `Top`

```csharp
Top = 1 << 1
```

`Core/Geometry/BoundsDirection.cs` L11

<a id="m-right-4"></a>

### `Right`

```csharp
Right = 1 << 2
```

`Core/Geometry/BoundsDirection.cs` L12

<a id="m-bottom-5"></a>

### `Bottom`

```csharp
Bottom = 1 << 3
```

`Core/Geometry/BoundsDirection.cs` L13

<a id="m-topleft-6"></a>

### `TopLeft`

```csharp
TopLeft = Top | Left
```

`Core/Geometry/BoundsDirection.cs` L15

<a id="m-topright-7"></a>

### `TopRight`

```csharp
TopRight = Top | Right
```

`Core/Geometry/BoundsDirection.cs` L16

<a id="m-bottomleft-8"></a>

### `BottomLeft`

```csharp
BottomLeft = Bottom | Left
```

`Core/Geometry/BoundsDirection.cs` L17

<a id="m-bottomright-9"></a>

### `BottomRight`

```csharp
BottomRight = Bottom | Right
```

`Core/Geometry/BoundsDirection.cs` L18

<a id="m-horizontal-10"></a>

### `Horizontal`

```csharp
Horizontal = Left | Right
```

`Core/Geometry/BoundsDirection.cs` L20

<a id="m-vertical-11"></a>

### `Vertical`

```csharp
Vertical = Top | Bottom
```

`Core/Geometry/BoundsDirection.cs` L21

<a id="m-all-12"></a>

### `All`

```csharp
All = Horizontal | Vertical
```

`Core/Geometry/BoundsDirection.cs` L23
