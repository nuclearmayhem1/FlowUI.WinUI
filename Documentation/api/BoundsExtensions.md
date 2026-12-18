# `BoundsExtensions`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Builds new sizing, translation, relinquishment and interpolation declarations.

## Declaration

```csharp
public static class BoundsExtensions
```

`Core/Geometry/BoundsExtensions.cs` L6–195

**Types named in signatures**  
[`Anchor`](Anchor.md) · [`BoundsConfiguration`](BoundsConfiguration.md) · [`BoundsDirection`](BoundsDirection.md) · [`BoundsExtent`](BoundsExtent.md) · [`BoundsInterpolation`](BoundsInterpolation.md) · [`BoundsOverflow`](BoundsOverflow.md)

## Members

**Public and protected**  
[`WithWidth`](BoundsExtensions.md#m-withwidth-1) · [`WithHeight`](BoundsExtensions.md#m-withheight-2) · [`WithSize`](BoundsExtensions.md#m-withsize-3) · [`WithOverflow`](BoundsExtensions.md#m-withoverflow-4) · [`Extend`](BoundsExtensions.md#m-extend-5) · [`Move`](BoundsExtensions.md#m-move-6) · [`Relinquish`](BoundsExtensions.md#m-relinquish-7) · [`Lerp`](BoundsExtensions.md#m-lerp-13)

**Implementation**  
[`Has`](BoundsExtensions.md#m-has-8) · [`RequireAnchored`](BoundsExtensions.md#m-requireanchored-9) · [`ValidateDirection`](BoundsExtensions.md#m-validatedirection-10) · [`ValidateSize`](BoundsExtensions.md#m-validatesize-11) · [`ValidateAuto`](BoundsExtensions.md#m-validateauto-12)

<a id="m-withwidth-1"></a>

### `WithWidth`

Overrides the natural width; relative values use the available parent width.

```csharp
public static BoundsConfiguration WithWidth( this BoundsConfiguration bounds, BoundsExtent width)
```

`Core/Geometry/BoundsExtensions.cs` L9–16

Local names in the expression or body  
[`ValidateSize`](BoundsExtensions.md#m-validatesize-11)

<a id="m-withheight-2"></a>

### `WithHeight`

Overrides the natural height; relative values use the available parent height.

```csharp
public static BoundsConfiguration WithHeight( this BoundsConfiguration bounds, BoundsExtent height)
```

`Core/Geometry/BoundsExtensions.cs` L19–26

Local names in the expression or body  
[`ValidateSize`](BoundsExtensions.md#m-validatesize-11)

<a id="m-withsize-3"></a>

### `WithSize`

Overrides both natural dimensions independently.

```csharp
public static BoundsConfiguration WithSize( this BoundsConfiguration bounds, BoundsExtent width, BoundsExtent height)
```

`Core/Geometry/BoundsExtensions.cs` L29–35

Local names in the expression or body  
[`WithWidth`](BoundsExtensions.md#m-withwidth-1) · [`WithHeight`](BoundsExtensions.md#m-withheight-2)

<a id="m-withoverflow-4"></a>

### `WithOverflow`

Sets whether the owning component clips content to its resolved render rectangle.

```csharp
public static BoundsConfiguration WithOverflow( this BoundsConfiguration bounds, BoundsOverflow overflow)
```

`Core/Geometry/BoundsExtensions.cs` L38–47

Direct throws in source include `ArgumentOutOfRangeException`.

<a id="m-extend-5"></a>

### `Extend`

Extends selected anchored edges. The resulting extent contributes to native measurement.

```csharp
public static BoundsConfiguration Extend( this BoundsConfiguration bounds, BoundsDirection direction, BoundsExtent extent)
```

`Core/Geometry/BoundsExtensions.cs` L50–69

Local names in the expression or body  
[`RequireAnchored`](BoundsExtensions.md#m-requireanchored-9) · [`ValidateDirection`](BoundsExtensions.md#m-validatedirection-10) · [`ValidateAuto`](BoundsExtensions.md#m-validateauto-12)

<a id="m-move-6"></a>

### `Move`

Use a finite direction and an explicit non-automatic distance. Account for measurement separately.

Translates anchored presentation without changing its dimensions or releasing layout space.

```csharp
public static BoundsConfiguration Move( this BoundsConfiguration bounds, Anchor direction, BoundsExtent distance)
```

`Core/Geometry/BoundsExtensions.cs` L72–94

Direct throws in source include `ArgumentException`.

Local names in the expression or body  
[`RequireAnchored`](BoundsExtensions.md#m-requireanchored-9)

<a id="m-relinquish-7"></a>

### `Relinquish`

Reduces contribution explicitly. Movement alone does not release space to siblings.

3 declarations in this group. Use the parameter types and generic constraints to select an overload.

Reduces contribution along selected edges without reducing the resolved visual rectangle.

```csharp
public static BoundsConfiguration Relinquish( this BoundsConfiguration bounds, BoundsDirection direction, BoundsExtent extent)
```

`Core/Geometry/BoundsExtensions.cs` L98–114

Local names in the expression or body  
[`ValidateDirection`](BoundsExtensions.md#m-validatedirection-10) · [`ValidateSize`](BoundsExtensions.md#m-validatesize-11)

```csharp
public static BoundsConfiguration Relinquish( this BoundsConfiguration bounds, BoundsDirection direction)
```

`Core/Geometry/BoundsExtensions.cs` L116–119

```csharp
public static BoundsConfiguration Relinquish( this BoundsConfiguration bounds)
```

`Core/Geometry/BoundsExtensions.cs` L121–123

<a id="m-lerp-13"></a>

### `Lerp`

Describe an intermediate configuration. Advance progress separately.

Interpolates effective geometry and measurement contribution between two declarations.

```csharp
public static BoundsInterpolation Lerp( this BoundsConfiguration from, BoundsConfiguration to, double progress, Func<double, double>? easing = null, Func<Rect, Rect, double, Rect>? interpolator = null)
```

`Core/Geometry/BoundsExtensions.cs` L188–194

<a id="m-has-8"></a>

### `Has`

```csharp
private static bool Has( BoundsDirection value, BoundsDirection flag)
```

`Core/Geometry/BoundsExtensions.cs` L125–128

<a id="m-requireanchored-9"></a>

### `RequireAnchored`

```csharp
private static void RequireAnchored( BoundsConfiguration bounds)
```

`Core/Geometry/BoundsExtensions.cs` L130–136

Direct throws in source include `InvalidOperationException`.

<a id="m-validatedirection-10"></a>

### `ValidateDirection`

```csharp
private static void ValidateDirection( BoundsDirection direction)
```

`Core/Geometry/BoundsExtensions.cs` L138–144

Direct throws in source include `ArgumentOutOfRangeException`.

<a id="m-validatesize-11"></a>

### `ValidateSize`

```csharp
private static void ValidateSize(BoundsExtent extent)
```

`Core/Geometry/BoundsExtensions.cs` L146–152

Direct throws in source include `ArgumentOutOfRangeException`.

<a id="m-validateauto-12"></a>

### `ValidateAuto`

```csharp
private static void ValidateAuto( BoundsConfiguration bounds, BoundsDirection direction)
```

`Core/Geometry/BoundsExtensions.cs` L154–185

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`Extend`](BoundsExtensions.md#m-extend-5) · [`Has`](BoundsExtensions.md#m-has-8)
