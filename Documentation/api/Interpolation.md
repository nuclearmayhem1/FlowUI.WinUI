# `Interpolation`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Numerical blending helpers for intermediate presentation values.

## Declaration

```csharp
public static class Interpolation
```

`Core/Geometry/Interpolation.cs` L6–63

**Types named in signatures**  
[`Anchor`](Anchor.md)

## Members

**Public and protected**  
[`Lerp`](Interpolation.md#m-lerp-1)

<a id="m-lerp-1"></a>

### `Lerp`

8 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static double Lerp( double from, double to, double progress)
```

`Core/Geometry/Interpolation.cs` L8–10

```csharp
public static Anchor Lerp( Anchor from, Anchor to, double progress)
```

`Core/Geometry/Interpolation.cs` L12–16

```csharp
public static Point Lerp( Point from, Point to, double progress)
```

`Core/Geometry/Interpolation.cs` L18–22

```csharp
public static Size Lerp( Size from, Size to, double progress)
```

`Core/Geometry/Interpolation.cs` L24–28

```csharp
public static Rect Lerp( Rect from, Rect to, double progress)
```

`Core/Geometry/Interpolation.cs` L30–40

```csharp
public static T Lerp<T>( T from, T to, double progress, Func<T, T, double, T> interpolator)
```

`Core/Geometry/Interpolation.cs` L42–47

```csharp
public static T Lerp<T>( T from, T to, double progress, Func<T, T, double, T> interpolator, Func<double, double> easing)
```

`Core/Geometry/Interpolation.cs` L49–55

```csharp
public static double Lerp( double from, double to, double progress, Func<double, double> easing)
```

`Core/Geometry/Interpolation.cs` L57–62
