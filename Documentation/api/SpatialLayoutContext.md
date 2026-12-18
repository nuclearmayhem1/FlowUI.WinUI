# `SpatialLayoutContext`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Rendering` · record

Supplies spatial layout with the current reference and participant data.

## Declaration

```csharp
internal readonly record struct SpatialLayoutContext( Rect Baseline, Size Available, bool ParentAutoWidth, bool ParentAutoHeight)
```

`Rendering/SpatialLayoutContext.cs` L5–20

## Members

**Implementation**  
[`AvailableWidth`](SpatialLayoutContext.md#m-availablewidth-1) · [`AvailableHeight`](SpatialLayoutContext.md#m-availableheight-2)

<a id="m-availablewidth-1"></a>

### `AvailableWidth`

```csharp
public double AvailableWidth { get; }
```

`Rendering/SpatialLayoutContext.cs` L11–14

Expression  `ParentAutoWidth
            ? double.PositiveInfinity
            : Available.Width`

<a id="m-availableheight-2"></a>

### `AvailableHeight`

```csharp
public double AvailableHeight { get; }
```

`Rendering/SpatialLayoutContext.cs` L16–19

Expression  `ParentAutoHeight
            ? double.PositiveInfinity
            : Available.Height`
