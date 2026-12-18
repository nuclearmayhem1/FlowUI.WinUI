# `SpatialAggregation`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Rendering` · class

Groups spatial measurements by the intended arrangement.

## Declaration

```csharp
internal static class SpatialAggregation
```

`Rendering/SpatialAggregation.cs` L6–36

## Members

**Implementation**  
[`Horizontal`](SpatialAggregation.md#m-horizontal-1) · [`Vertical`](SpatialAggregation.md#m-vertical-2) · [`Overlay`](SpatialAggregation.md#m-overlay-3)

<a id="m-horizontal-1"></a>

### `Horizontal`

```csharp
internal static Size Horizontal( Size accumulated, Size contribution)
```

`Rendering/SpatialAggregation.cs` L8–15

<a id="m-vertical-2"></a>

### `Vertical`

```csharp
internal static Size Vertical( Size accumulated, Size contribution)
```

`Rendering/SpatialAggregation.cs` L17–24

<a id="m-overlay-3"></a>

### `Overlay`

```csharp
internal static Size Overlay( Size accumulated, Size contribution)
```

`Rendering/SpatialAggregation.cs` L26–35
