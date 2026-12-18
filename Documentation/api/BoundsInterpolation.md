# `BoundsInterpolation`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · record

Stores endpoints and progress for resolving intermediate bounds.

## Declaration

```csharp
public readonly record struct BoundsInterpolation( BoundsConfiguration From, BoundsConfiguration To, double Progress, Func<double, double>? Easing = null, Func<Rect, Rect, double, Rect>? Interpolator = null)
```

`Core/Geometry/BoundsInterpolation.cs` L6–25

**Types named in signatures**  
[`BoundsConfiguration`](BoundsConfiguration.md) · [`Easing`](Easing.md)

## Members

**Public and protected**  
[`Resolve`](BoundsInterpolation.md#m-resolve-1)

<a id="m-resolve-1"></a>

### `Resolve`

```csharp
public Rect Resolve( Func<BoundsConfiguration, Rect> resolver)
```

`Core/Geometry/BoundsInterpolation.cs` L13–24
