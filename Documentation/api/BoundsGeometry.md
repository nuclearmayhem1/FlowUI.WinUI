# `BoundsGeometry`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core` · class

Intermediate geometry used to separate contribution from presentation.

## Declaration

```csharp
internal static class BoundsGeometry
```

`Core/Geometry/BoundsGeometry.cs` L6–44

**Types named in signatures**  
[`Anchor`](Anchor.md)

## Members

**Implementation**  
[`Normalize`](BoundsGeometry.md#m-normalize-1) · [`Resolve`](BoundsGeometry.md#m-resolve-2)

<a id="m-normalize-1"></a>

### `Normalize`

```csharp
public static Rect Normalize(Point a, Point b)
```

`Core/Geometry/BoundsGeometry.cs` L8–33

Direct throws in source include `ArgumentException`.

<a id="m-resolve-2"></a>

### `Resolve`

```csharp
public static Rect Resolve( Rect reference, Anchor position, Anchor extent)
```

`Core/Geometry/BoundsGeometry.cs` L35–43

Local names in the expression or body  
[`Normalize`](BoundsGeometry.md#m-normalize-1)
