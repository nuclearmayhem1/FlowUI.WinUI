# `GridBoundaryGeometry`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component.GridLayout` · class

Builds boundary paths from participant geometry.

Nested declarations  
[`GridBoundaryGeometry.Vertex`](GridBoundaryGeometry-Vertex.md)

## Declaration

```csharp
internal static class GridBoundaryGeometry
```

`Core/Component/GridLayout/GridBoundaryGeometry.cs` L15–178

**Types named in signatures**  
[`GridBoundaryMember`](GridBoundaryMember.md) · [`GridBoundaryPoint`](GridBoundaryPoint.md) · [`GridBoundarySegment`](GridBoundarySegment.md) · [`UIGridAllocatedBounds`](UIGridAllocatedBounds.md)

## Members

**Implementation**  
[`Bounds`](GridBoundaryGeometry.md#m-bounds-1) · [`HasArea`](GridBoundaryGeometry.md#m-hasarea-2) · [`CellBorders`](GridBoundaryGeometry.md#m-cellborders-3) · [`StructuralGrid`](GridBoundaryGeometry.md#m-structuralgrid-4) · [`Perimeter`](GridBoundaryGeometry.md#m-perimeter-5) · [`Direction`](GridBoundaryGeometry.md#m-direction-6) · [`TurnPriority`](GridBoundaryGeometry.md#m-turnpriority-7)

<a id="m-bounds-1"></a>

### `Bounds`

```csharp
internal static UIGridAllocatedBounds Bounds { get; }
```

`Core/Component/GridLayout/GridBoundaryGeometry.cs` L17

Expression  `new(0, 0, 1, 1)`

<a id="m-hasarea-2"></a>

### `HasArea`

```csharp
private static bool HasArea(UIGridAllocatedBounds r)
```

`Core/Component/GridLayout/GridBoundaryGeometry.cs` L19–20

<a id="m-cellborders-3"></a>

### `CellBorders`

```csharp
internal static UIGridAllocatedBounds[] CellBorders(IReadOnlyList<GridBoundaryMember> members)
```

`Core/Component/GridLayout/GridBoundaryGeometry.cs` L22–23

Local names in the expression or body  
[`HasArea`](GridBoundaryGeometry.md#m-hasarea-2)

<a id="m-structuralgrid-4"></a>

### `StructuralGrid`

```csharp
internal static GridBoundarySegment[] StructuralGrid( IReadOnlyList<GridBoundaryMember> members, bool subdivide)
```

`Core/Component/GridLayout/GridBoundaryGeometry.cs` L25–71

Local names in the expression or body  
[`HasArea`](GridBoundaryGeometry.md#m-hasarea-2)

<a id="m-perimeter-5"></a>

### `Perimeter`

```csharp
internal static GridBoundaryPoint[][] Perimeter(IReadOnlyList<GridBoundaryMember> members)
```

`Core/Component/GridLayout/GridBoundaryGeometry.cs` L73–171

Local names in the expression or body  
[`CellBorders`](GridBoundaryGeometry.md#m-cellborders-3) · [`Direction`](GridBoundaryGeometry.md#m-direction-6) · [`TurnPriority`](GridBoundaryGeometry.md#m-turnpriority-7)

<a id="m-direction-6"></a>

### `Direction`

```csharp
private static int Direction(Vertex a, Vertex b)
```

`Core/Component/GridLayout/GridBoundaryGeometry.cs` L174–175

<a id="m-turnpriority-7"></a>

### `TurnPriority`

```csharp
private static int TurnPriority(int incoming, int outgoing)
```

`Core/Component/GridLayout/GridBoundaryGeometry.cs` L176–177
