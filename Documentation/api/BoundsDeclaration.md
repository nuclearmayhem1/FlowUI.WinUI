# `BoundsDeclaration`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · record

Assignable representation of a configuration or interpolation.

## Declaration

```csharp
public readonly record struct BoundsDeclaration
```

`Core/Geometry/BoundsDeclaration.cs` L7–61

**Types named in signatures**  
[`BoundsConfiguration`](BoundsConfiguration.md) · [`BoundsInterpolation`](BoundsInterpolation.md) · [`BoundsOverflow`](BoundsOverflow.md) · [`Interpolation`](Interpolation.md)

## Members

**Public and protected**  
[`Configuration`](BoundsDeclaration.md#m-configuration-1) · [`Interpolation`](BoundsDeclaration.md#m-interpolation-2) · [`IsInterpolated`](BoundsDeclaration.md#m-isinterpolated-3) · [`IsGeometryAuto`](BoundsDeclaration.md#m-isgeometryauto-4) · [`IsFullAuto`](BoundsDeclaration.md#m-isfullauto-7) · [`Overflow`](BoundsDeclaration.md#m-overflow-8) · [`Resolve`](BoundsDeclaration.md#m-resolve-10) · [`convert to BoundsDeclaration`](BoundsDeclaration.md#m-convert-to-boundsdeclaration-11)

**Implementation**  
[`ControlsWidth`](BoundsDeclaration.md#m-controlswidth-5) · [`ControlsHeight`](BoundsDeclaration.md#m-controlsheight-6) · [`BoundsDeclaration`](BoundsDeclaration.md#m-boundsdeclaration-9)

<a id="m-configuration-1"></a>

### `Configuration`

```csharp
public BoundsConfiguration Configuration { get; }
```

`Core/Geometry/BoundsDeclaration.cs` L9

<a id="m-interpolation-2"></a>

### `Interpolation`

```csharp
public BoundsInterpolation? Interpolation { get; }
```

`Core/Geometry/BoundsDeclaration.cs` L11

<a id="m-isinterpolated-3"></a>

### `IsInterpolated`

```csharp
public bool IsInterpolated { get; }
```

`Core/Geometry/BoundsDeclaration.cs` L13

Local names in the expression or body  
[`Interpolation`](BoundsDeclaration.md#m-interpolation-2)

Expression  `Interpolation.HasValue`

<a id="m-isgeometryauto-4"></a>

### `IsGeometryAuto`

```csharp
public bool IsGeometryAuto { get; }
```

`Core/Geometry/BoundsDeclaration.cs` L15–16

Local names in the expression or body  
[`Configuration`](BoundsDeclaration.md#m-configuration-1) · [`IsInterpolated`](BoundsDeclaration.md#m-isinterpolated-3) · [`IsFullAuto`](BoundsDeclaration.md#m-isfullauto-7)

Expression  `!IsInterpolated && Configuration.IsFullAuto`

<a id="m-isfullauto-7"></a>

### `IsFullAuto`

```csharp
public bool IsFullAuto { get; }
```

`Core/Geometry/BoundsDeclaration.cs` L30–32

Local names in the expression or body  
[`IsGeometryAuto`](BoundsDeclaration.md#m-isgeometryauto-4) · [`Overflow`](BoundsDeclaration.md#m-overflow-8)

Expression  `IsGeometryAuto &&
        Overflow is BoundsOverflow.Auto or BoundsOverflow.Show`

<a id="m-overflow-8"></a>

### `Overflow`

```csharp
public BoundsOverflow Overflow { get; }
```

`Core/Geometry/BoundsDeclaration.cs` L34

Local names in the expression or body  
[`Configuration`](BoundsDeclaration.md#m-configuration-1)

Expression  `Configuration.Overflow`

<a id="m-resolve-10"></a>

### `Resolve`

```csharp
public Rect Resolve( Func<BoundsConfiguration, Rect> resolver)
```

`Core/Geometry/BoundsDeclaration.cs` L48–52

Local names in the expression or body  
[`Configuration`](BoundsDeclaration.md#m-configuration-1)

<a id="m-convert-to-boundsdeclaration-11"></a>

### `convert to BoundsDeclaration`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static implicit operator BoundsDeclaration( BoundsConfiguration configuration)
```

`Core/Geometry/BoundsDeclaration.cs` L54–56

```csharp
public static implicit operator BoundsDeclaration( BoundsInterpolation interpolation)
```

`Core/Geometry/BoundsDeclaration.cs` L58–60

<a id="m-controlswidth-5"></a>

### `ControlsWidth`

```csharp
internal bool ControlsWidth { get; }
```

`Core/Geometry/BoundsDeclaration.cs` L18–22

Local names in the expression or body  
[`Configuration`](BoundsDeclaration.md#m-configuration-1)

<a id="m-controlsheight-6"></a>

### `ControlsHeight`

```csharp
internal bool ControlsHeight { get; }
```

`Core/Geometry/BoundsDeclaration.cs` L24–28

Local names in the expression or body  
[`Configuration`](BoundsDeclaration.md#m-configuration-1)

<a id="m-boundsdeclaration-9"></a>

### `BoundsDeclaration`

Construction options. Check the defaults and any delegation to another constructor below.

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
private BoundsDeclaration(BoundsConfiguration configuration)
```

`Core/Geometry/BoundsDeclaration.cs` L36–40

Local names in the expression or body  
[`Configuration`](BoundsDeclaration.md#m-configuration-1) · [`Interpolation`](BoundsDeclaration.md#m-interpolation-2)

```csharp
private BoundsDeclaration(BoundsInterpolation interpolation)
```

`Core/Geometry/BoundsDeclaration.cs` L42–46

Local names in the expression or body  
[`Configuration`](BoundsDeclaration.md#m-configuration-1) · [`Interpolation`](BoundsDeclaration.md#m-interpolation-2)
