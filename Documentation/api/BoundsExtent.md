# `BoundsExtent`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · record

Axis amount expressed as automatic, absolute pixels or a relative factor.

## Declaration

```csharp
public readonly record struct BoundsExtent
```

`Core/Geometry/BoundsExtent.cs` L13–42

**Types named in signatures**  
[`BoundsExtentKind`](BoundsExtentKind.md)

## Members

**Public and protected**  
[`Kind`](BoundsExtent.md#m-kind-1) · [`Value`](BoundsExtent.md#m-value-2) · [`IsAuto`](BoundsExtent.md#m-isauto-3) · [`Auto`](BoundsExtent.md#m-auto-5) · [`Relative`](BoundsExtent.md#m-relative-6) · [`Pixels`](BoundsExtent.md#m-pixels-7) · [`convert to BoundsExtent`](BoundsExtent.md#m-convert-to-boundsextent-8)

**Implementation**  
[`BoundsExtent`](BoundsExtent.md#m-boundsextent-4)

<a id="m-kind-1"></a>

### `Kind`

```csharp
public BoundsExtentKind Kind { get; }
```

`Core/Geometry/BoundsExtent.cs` L15

<a id="m-value-2"></a>

### `Value`

```csharp
public double Value { get; }
```

`Core/Geometry/BoundsExtent.cs` L17

<a id="m-isauto-3"></a>

### `IsAuto`

```csharp
public bool IsAuto { get; }
```

`Core/Geometry/BoundsExtent.cs` L19

Local names in the expression or body  
[`Kind`](BoundsExtent.md#m-kind-1) · [`Auto`](BoundsExtent.md#m-auto-5)

Expression  `Kind == BoundsExtentKind.Auto`

<a id="m-auto-5"></a>

### `Auto`

```csharp
public static BoundsExtent Auto { get; }
```

`Core/Geometry/BoundsExtent.cs` L30

Expression  `default`

<a id="m-relative-6"></a>

### `Relative`

Creates a relative amount. The reference extent depends on the operation using it.

```csharp
public static BoundsExtent Relative(double value)
```

`Core/Geometry/BoundsExtent.cs` L33–34

<a id="m-pixels-7"></a>

### `Pixels`

Use this factory for an absolute amount. Implicit numeric extents are relative.

Creates an absolute amount in device-independent pixels.

```csharp
public static BoundsExtent Pixels(double value)
```

`Core/Geometry/BoundsExtent.cs` L37–38

<a id="m-convert-to-boundsextent-8"></a>

### `convert to BoundsExtent`

```csharp
public static implicit operator BoundsExtent(double value)
```

`Core/Geometry/BoundsExtent.cs` L40–41

Local names in the expression or body  
[`Relative`](BoundsExtent.md#m-relative-6)

<a id="m-boundsextent-4"></a>

### `BoundsExtent`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
private BoundsExtent(BoundsExtentKind kind, double value)
```

`Core/Geometry/BoundsExtent.cs` L21–28

Direct throws in source include `ArgumentOutOfRangeException`.

Local names in the expression or body  
[`Kind`](BoundsExtent.md#m-kind-1) · [`Value`](BoundsExtent.md#m-value-2)
