# `UIGridEffectiveGeometry`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component` · class

Applies effective placement, coverage, released space and expansion rules after allocation.

Nested declarations  
[`UIGridEffectiveGeometry.ExpansionEdge`](UIGridEffectiveGeometry-ExpansionEdge.md) · [`UIGridEffectiveGeometry.ExpansionCollision`](UIGridEffectiveGeometry-ExpansionCollision.md)

## Declaration

```csharp
internal static partial class UIGridEffectiveGeometry
```

`Core/Component/UIGridEffectiveGeometry.Coverage.cs` L8–207  
`Core/Component/UIGridEffectiveGeometry.Expansion.cs` L8–301  
`Core/Component/UIGridEffectiveGeometry.Processing.cs` L8–224  
`Core/Component/UIGridEffectiveGeometry.Regions.cs` L7–73  
`Core/Component/UIGridEffectiveGeometry.cs` L7–62

**Types named in signatures**  
[`UIElement`](UIElement.md) · [`UIGridAllocatedBounds`](UIGridAllocatedBounds.md) · [`UIGridMemberPreferences`](UIGridMemberPreferences.md) · [`UIGridRelinquishedRegion`](UIGridRelinquishedRegion.md)

## Members

**Implementation**  
[`AxisStart`](UIGridEffectiveGeometry.md#m-axisstart-1) · [`AxisEnd`](UIGridEffectiveGeometry.md#m-axisend-2) · [`CrossStart`](UIGridEffectiveGeometry.md#m-crossstart-3) · [`CrossEnd`](UIGridEffectiveGeometry.md#m-crossend-4) · [`IntervalsOverlap`](UIGridEffectiveGeometry.md#m-intervalsoverlap-5) · [`Overlaps`](UIGridEffectiveGeometry.md#m-overlaps-6) · [`Contains`](UIGridEffectiveGeometry.md#m-contains-7) · [`WithAxis`](UIGridEffectiveGeometry.md#m-withaxis-8) · [`HasCrossCoverage`](UIGridEffectiveGeometry.md#m-hascrosscoverage-9) · [`FindExpansionLimit`](UIGridEffectiveGeometry.md#m-findexpansionlimit-10) · [`IsCovered`](UIGridEffectiveGeometry.md#m-iscovered-11) · [`ExpandAxis`](UIGridEffectiveGeometry.md#m-expandaxis-12) · [`CollisionTime`](UIGridEffectiveGeometry.md#m-collisiontime-13) · [`IsExpansionValid`](UIGridEffectiveGeometry.md#m-isexpansionvalid-14) · [`ProgressExpansion`](UIGridEffectiveGeometry.md#m-progressexpansion-15) · [`RestoreExpansion`](UIGridEffectiveGeometry.md#m-restoreexpansion-16) · [`Resolve`](UIGridEffectiveGeometry.md#m-resolve-17) · [`ReclaimAxis`](UIGridEffectiveGeometry.md#m-reclaimaxis-18) · [`IsValidBounds`](UIGridEffectiveGeometry.md#m-isvalidbounds-19) · [`ValidateAllocations`](UIGridEffectiveGeometry.md#m-validateallocations-20) · [`ValidateEffective`](UIGridEffectiveGeometry.md#m-validateeffective-21) · [`ValidateReclaimedSpace`](UIGridEffectiveGeometry.md#m-validatereclaimedspace-22) · [`CollectRelinquishedRegions`](UIGridEffectiveGeometry.md#m-collectrelinquishedregions-23) · [`AddRegion`](UIGridEffectiveGeometry.md#m-addregion-24) · [`Transform`](UIGridEffectiveGeometry.md#m-transform-25) · [`TransformAxis`](UIGridEffectiveGeometry.md#m-transformaxis-26) · [`Interpolate`](UIGridEffectiveGeometry.md#m-interpolate-27) · [`HasArea`](UIGridEffectiveGeometry.md#m-hasarea-28)

<a id="m-axisstart-1"></a>

### `AxisStart`

```csharp
private static double AxisStart( UIGridAllocatedBounds bounds, bool horizontal)
```

`Core/Component/UIGridEffectiveGeometry.Coverage.cs` L10–13

<a id="m-axisend-2"></a>

### `AxisEnd`

```csharp
private static double AxisEnd( UIGridAllocatedBounds bounds, bool horizontal)
```

`Core/Component/UIGridEffectiveGeometry.Coverage.cs` L15–18

<a id="m-crossstart-3"></a>

### `CrossStart`

```csharp
private static double CrossStart( UIGridAllocatedBounds bounds, bool horizontal)
```

`Core/Component/UIGridEffectiveGeometry.Coverage.cs` L20–23

<a id="m-crossend-4"></a>

### `CrossEnd`

```csharp
private static double CrossEnd( UIGridAllocatedBounds bounds, bool horizontal)
```

`Core/Component/UIGridEffectiveGeometry.Coverage.cs` L25–28

<a id="m-intervalsoverlap-5"></a>

### `IntervalsOverlap`

```csharp
private static bool IntervalsOverlap( double startA, double endA, double startB, double endB)
```

`Core/Component/UIGridEffectiveGeometry.Coverage.cs` L30–35

<a id="m-overlaps-6"></a>

### `Overlaps`

```csharp
private static bool Overlaps( UIGridAllocatedBounds a, UIGridAllocatedBounds b)
```

`Core/Component/UIGridEffectiveGeometry.Coverage.cs` L37–43

Local names in the expression or body  
[`IntervalsOverlap`](UIGridEffectiveGeometry.md#m-intervalsoverlap-5) · [`HasArea`](UIGridEffectiveGeometry.md#m-hasarea-28)

<a id="m-contains-7"></a>

### `Contains`

```csharp
private static bool Contains( UIGridAllocatedBounds outer, UIGridAllocatedBounds inner)
```

`Core/Component/UIGridEffectiveGeometry.Coverage.cs` L45–51

<a id="m-withaxis-8"></a>

### `WithAxis`

```csharp
private static UIGridAllocatedBounds WithAxis( UIGridAllocatedBounds bounds, bool horizontal, double start, double end)
```

`Core/Component/UIGridEffectiveGeometry.Coverage.cs` L53–60

<a id="m-hascrosscoverage-9"></a>

### `HasCrossCoverage`

```csharp
private static bool HasCrossCoverage( IReadOnlyList<UIGridAllocatedBounds> regions, bool horizontal, double axisStart, double axisEnd, double crossStart, double crossEnd)
```

`Core/Component/UIGridEffectiveGeometry.Coverage.cs` L62–106

Local names in the expression or body  
[`AxisStart`](UIGridEffectiveGeometry.md#m-axisstart-1) · [`AxisEnd`](UIGridEffectiveGeometry.md#m-axisend-2) · [`CrossStart`](UIGridEffectiveGeometry.md#m-crossstart-3) · [`CrossEnd`](UIGridEffectiveGeometry.md#m-crossend-4)

<a id="m-findexpansionlimit-10"></a>

### `FindExpansionLimit`

```csharp
private static double FindExpansionLimit( UIElement member, UIGridAllocatedBounds bounds, IReadOnlyList<UIGridRelinquishedRegion> regions, bool horizontal, bool positive)
```

`Core/Component/UIGridEffectiveGeometry.Coverage.cs` L108–186

Local names in the expression or body  
[`AxisStart`](UIGridEffectiveGeometry.md#m-axisstart-1) · [`AxisEnd`](UIGridEffectiveGeometry.md#m-axisend-2) · [`CrossStart`](UIGridEffectiveGeometry.md#m-crossstart-3) · [`CrossEnd`](UIGridEffectiveGeometry.md#m-crossend-4) · [`IntervalsOverlap`](UIGridEffectiveGeometry.md#m-intervalsoverlap-5) · [`HasCrossCoverage`](UIGridEffectiveGeometry.md#m-hascrosscoverage-9)

<a id="m-iscovered-11"></a>

### `IsCovered`

```csharp
private static bool IsCovered( UIElement member, UIGridAllocatedBounds bounds, IReadOnlyList<UIGridRelinquishedRegion> regions)
```

`Core/Component/UIGridEffectiveGeometry.Coverage.cs` L188–206

Local names in the expression or body  
[`FindExpansionLimit`](UIGridEffectiveGeometry.md#m-findexpansionlimit-10) · [`HasArea`](UIGridEffectiveGeometry.md#m-hasarea-28)

<a id="m-expandaxis-12"></a>

### `ExpandAxis`

```csharp
private static void ExpandAxis( IReadOnlyList<UIElement> members, IReadOnlyList<UIGridMemberPreferences> preferences, UIGridAllocatedBounds[] effective, IReadOnlyList<UIGridRelinquishedRegion> regions, bool horizontal)
```

`Core/Component/UIGridEffectiveGeometry.Expansion.cs` L58–160

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`AxisStart`](UIGridEffectiveGeometry.md#m-axisstart-1) · [`AxisEnd`](UIGridEffectiveGeometry.md#m-axisend-2) · [`CrossStart`](UIGridEffectiveGeometry.md#m-crossstart-3) · [`CrossEnd`](UIGridEffectiveGeometry.md#m-crossend-4) · [`IntervalsOverlap`](UIGridEffectiveGeometry.md#m-intervalsoverlap-5) · [`WithAxis`](UIGridEffectiveGeometry.md#m-withaxis-8) · [`FindExpansionLimit`](UIGridEffectiveGeometry.md#m-findexpansionlimit-10) · [`ProgressExpansion`](UIGridEffectiveGeometry.md#m-progressexpansion-15) · [`HasArea`](UIGridEffectiveGeometry.md#m-hasarea-28)

<a id="m-collisiontime-13"></a>

### `CollisionTime`

```csharp
private static double CollisionTime( ExpansionCollision collision)
```

`Core/Component/UIGridEffectiveGeometry.Expansion.cs` L162–177

<a id="m-isexpansionvalid-14"></a>

### `IsExpansionValid`

```csharp
private static bool IsExpansionValid( IReadOnlyList<ExpansionEdge> edges, IReadOnlyList<ExpansionCollision> collisions)
```

`Core/Component/UIGridEffectiveGeometry.Expansion.cs` L179–204

<a id="m-progressexpansion-15"></a>

### `ProgressExpansion`

```csharp
private static void ProgressExpansion( IReadOnlyList<ExpansionEdge> edges, IReadOnlyList<ExpansionCollision> collisions)
```

`Core/Component/UIGridEffectiveGeometry.Expansion.cs` L206–288

Local names in the expression or body  
[`CollisionTime`](UIGridEffectiveGeometry.md#m-collisiontime-13) · [`IsExpansionValid`](UIGridEffectiveGeometry.md#m-isexpansionvalid-14) · [`RestoreExpansion`](UIGridEffectiveGeometry.md#m-restoreexpansion-16)

<a id="m-restoreexpansion-16"></a>

### `RestoreExpansion`

```csharp
private static void RestoreExpansion( IReadOnlyList<ExpansionEdge> edges, IReadOnlyList<double> positions, IReadOnlyList<bool> active)
```

`Core/Component/UIGridEffectiveGeometry.Expansion.cs` L290–300

<a id="m-resolve-17"></a>

### `Resolve`

```csharp
internal static UIGridAllocatedBounds[] Resolve( IReadOnlyList<UIElement> members, IReadOnlyList<UIGridAllocatedBounds> allocations, IReadOnlyList<UIGridMemberPreferences> preferences, IReadOnlyList<bool> eligibility)
```

`Core/Component/UIGridEffectiveGeometry.Processing.cs` L11–84

Direct throws in source include `ArgumentException`, `InvalidOperationException`.

Local names in the expression or body  
[`ReclaimAxis`](UIGridEffectiveGeometry.md#m-reclaimaxis-18) · [`ValidateAllocations`](UIGridEffectiveGeometry.md#m-validateallocations-20) · [`ValidateEffective`](UIGridEffectiveGeometry.md#m-validateeffective-21) · [`CollectRelinquishedRegions`](UIGridEffectiveGeometry.md#m-collectrelinquishedregions-23) · [`Transform`](UIGridEffectiveGeometry.md#m-transform-25)

<a id="m-reclaimaxis-18"></a>

### `ReclaimAxis`

```csharp
private static void ReclaimAxis( IReadOnlyList<UIElement> members, IReadOnlyList<UIGridAllocatedBounds> initial, UIGridAllocatedBounds[] effective, IReadOnlyList<UIGridMemberPreferences> preferences, IReadOnlyList<UIGridRelinquishedRegion> regions, bool horizontal)
```

`Core/Component/UIGridEffectiveGeometry.Processing.cs` L86–115

Local names in the expression or body  
[`ExpandAxis`](UIGridEffectiveGeometry.md#m-expandaxis-12) · [`ValidateEffective`](UIGridEffectiveGeometry.md#m-validateeffective-21)

<a id="m-isvalidbounds-19"></a>

### `IsValidBounds`

```csharp
private static bool IsValidBounds( UIGridAllocatedBounds bounds)
```

`Core/Component/UIGridEffectiveGeometry.Processing.cs` L117–128

<a id="m-validateallocations-20"></a>

### `ValidateAllocations`

```csharp
private static void ValidateAllocations( IReadOnlyList<UIGridAllocatedBounds> allocations)
```

`Core/Component/UIGridEffectiveGeometry.Processing.cs` L130–150

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`Overlaps`](UIGridEffectiveGeometry.md#m-overlaps-6) · [`IsValidBounds`](UIGridEffectiveGeometry.md#m-isvalidbounds-19)

<a id="m-validateeffective-21"></a>

### `ValidateEffective`

```csharp
private static bool ValidateEffective( IReadOnlyList<UIElement> members, IReadOnlyList<UIGridAllocatedBounds> initial, IReadOnlyList<UIGridAllocatedBounds> effective, IReadOnlyList<UIGridMemberPreferences> preferences, IReadOnlyList<UIGridRelinquishedRegion> regions)
```

`Core/Component/UIGridEffectiveGeometry.Processing.cs` L152–197

Local names in the expression or body  
[`Overlaps`](UIGridEffectiveGeometry.md#m-overlaps-6) · [`Contains`](UIGridEffectiveGeometry.md#m-contains-7) · [`IsValidBounds`](UIGridEffectiveGeometry.md#m-isvalidbounds-19) · [`ValidateReclaimedSpace`](UIGridEffectiveGeometry.md#m-validatereclaimedspace-22) · [`HasArea`](UIGridEffectiveGeometry.md#m-hasarea-28)

<a id="m-validatereclaimedspace-22"></a>

### `ValidateReclaimedSpace`

```csharp
private static bool ValidateReclaimedSpace( UIElement member, UIGridAllocatedBounds original, UIGridAllocatedBounds current, IReadOnlyList<UIGridRelinquishedRegion> regions)
```

`Core/Component/UIGridEffectiveGeometry.Processing.cs` L199–223

Local names in the expression or body  
[`IsCovered`](UIGridEffectiveGeometry.md#m-iscovered-11) · [`CollectRelinquishedRegions`](UIGridEffectiveGeometry.md#m-collectrelinquishedregions-23)

<a id="m-collectrelinquishedregions-23"></a>

### `CollectRelinquishedRegions`

```csharp
internal static void CollectRelinquishedRegions( UIElement source, UIGridAllocatedBounds allocation, UIGridAllocatedBounds effective, List<UIGridRelinquishedRegion> regions)
```

`Core/Component/UIGridEffectiveGeometry.Regions.cs` L9–63

Local names in the expression or body  
[`AddRegion`](UIGridEffectiveGeometry.md#m-addregion-24) · [`HasArea`](UIGridEffectiveGeometry.md#m-hasarea-28)

<a id="m-addregion-24"></a>

### `AddRegion`

```csharp
private static void AddRegion( UIElement source, UIGridAllocatedBounds bounds, List<UIGridRelinquishedRegion> regions)
```

`Core/Component/UIGridEffectiveGeometry.Regions.cs` L65–72

Local names in the expression or body  
[`HasArea`](UIGridEffectiveGeometry.md#m-hasarea-28)

<a id="m-transform-25"></a>

### `Transform`

```csharp
internal static UIGridAllocatedBounds Transform( UIGridAllocatedBounds allocation, UIGridMemberPreferences preferences)
```

`Core/Component/UIGridEffectiveGeometry.cs` L9–26

Local names in the expression or body  
[`TransformAxis`](UIGridEffectiveGeometry.md#m-transformaxis-26)

<a id="m-transformaxis-26"></a>

### `TransformAxis`

```csharp
private static (double Start, double End) TransformAxis( double start, double end, double extent, double offset)
```

`Core/Component/UIGridEffectiveGeometry.cs` L28–40

Local names in the expression or body  
[`Interpolate`](UIGridEffectiveGeometry.md#m-interpolate-27)

<a id="m-interpolate-27"></a>

### `Interpolate`

```csharp
private static double Interpolate( double start, double end, double position)
```

`Core/Component/UIGridEffectiveGeometry.cs` L42–57

<a id="m-hasarea-28"></a>

### `HasArea`

```csharp
private static bool HasArea(UIGridAllocatedBounds bounds)
```

`Core/Component/UIGridEffectiveGeometry.cs` L59–61
