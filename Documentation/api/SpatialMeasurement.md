# `SpatialMeasurement`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Rendering` · record

Natural size and spatial measurement support.

## Declaration

```csharp
internal readonly record struct SpatialMeasurement( Size NativeDesiredSize, Rect Baseline, Rect Bounds, Size Contribution)
```

`Rendering/SpatialMeasurement.cs` L5–14

## Members

**Implementation**  
[`Displacement`](SpatialMeasurement.md#m-displacement-1)

<a id="m-displacement-1"></a>

### `Displacement`

```csharp
public Point Displacement { get; }
```

`Rendering/SpatialMeasurement.cs` L11–13

Expression  `new(
        Bounds.X - Baseline.X,
        Bounds.Y - Baseline.Y)`
