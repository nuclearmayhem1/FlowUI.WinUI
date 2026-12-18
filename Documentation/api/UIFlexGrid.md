# `UIFlexGrid`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Components` · class

Rectangular occupancy with spans, competitive allocation, effective geometry and boundary rendering.

Nested declarations  
[`UIFlexGrid.AllocationCache`](UIFlexGrid-AllocationCache.md) · [`UIFlexGrid.EffectiveGeometryCache`](UIFlexGrid-EffectiveGeometryCache.md) · [`UIFlexGrid.GridComposition`](UIFlexGrid-GridComposition.md)

## Declaration

```csharp
public partial class UIFlexGrid
```

```csharp
public partial class UIFlexGrid : IComponent, INativeConfigurable<UIFlexGrid, Border>
```

```csharp
public partial class UIFlexGrid : UIElement
```

`Components/UIFlexGrid.Appearance.cs` L7–47  
`Components/UIFlexGrid.BoundaryGeometry.cs` L5–21  
`Components/UIFlexGrid.Geometry.cs` L11–188  
`Components/UIFlexGrid.Rendering.cs` L12–155  
`Components/UIFlexGrid.cs` L11–528

**Types named in signatures**  
[`GridBoundaryMember`](GridBoundaryMember.md) · [`IComponent`](IComponent.md) · [`INativeConfigurable<TElement, TNative>`](INativeConfigurable-TElement-TNative.md) · [`UIContainer`](UIContainer.md) · [`UIElement`](UIElement.md) · [`UIGridAllocatedBounds`](UIGridAllocatedBounds.md) · [`UIGridAllocationResult`](UIGridAllocationResult.md) · [`UIGridBoundaryStyle`](UIGridBoundaryStyle.md) · [`UIGridMemberGeometry`](UIGridMemberGeometry.md) · [`UIGridMemberPreferences`](UIGridMemberPreferences.md) · [`UIGridMemberStructure`](UIGridMemberStructure.md) · [`UIProperty<T>`](UIProperty-T.md)

## Members

**Public and protected**  
[`ShowGridBounds`](UIFlexGrid.md#m-showgridbounds-1) · [`ShowGridPerimeter`](UIFlexGrid.md#m-showgridperimeter-2) · [`ShowCellBorders`](UIFlexGrid.md#m-showcellborders-3) · [`ShowInternalGrid`](UIFlexGrid.md#m-showinternalgrid-4) · [`ShowOccupancyGrid`](UIFlexGrid.md#m-showoccupancygrid-5) · [`GridBoundsStyle`](UIFlexGrid.md#m-gridboundsstyle-6) · [`GridPerimeterStyle`](UIFlexGrid.md#m-gridperimeterstyle-7) · [`CellBorderStyle`](UIFlexGrid.md#m-cellborderstyle-8) · [`InternalGridStyle`](UIFlexGrid.md#m-internalgridstyle-9) · [`OccupancyGridStyle`](UIFlexGrid.md#m-occupancygridstyle-10) · [`Native`](UIFlexGrid.md#m-native-30) · [`DefaultGeometry`](UIFlexGrid.md#m-defaultgeometry-38) · [`RowCount`](UIFlexGrid.md#m-rowcount-39) · [`ColumnCount`](UIFlexGrid.md#m-columncount-40) · [`UIFlexGrid`](UIFlexGrid.md#m-uiflexgrid-41) · [`GetOccupancy`](UIFlexGrid.md#m-getoccupancy-42) · [`GetGeometry`](UIFlexGrid.md#m-getgeometry-43) · [`SetOccupancy`](UIFlexGrid.md#m-setoccupancy-48) · [`this[]`](UIFlexGrid.md#m-this-50) · [`Remove`](UIFlexGrid.md#m-remove-51) · [`Clear`](UIFlexGrid.md#m-clear-52) · [`RemoveRow`](UIFlexGrid.md#m-removerow-53) · [`AddRow`](UIFlexGrid.md#m-addrow-54) · [`Add`](UIFlexGrid.md#m-add-55) · [`TryGetMember`](UIFlexGrid.md#m-trygetmember-57) · [`TrySetMember`](UIFlexGrid.md#m-trysetmember-58) · [`CreateClone`](UIFlexGrid.md#m-createclone-59) · [`OnSubrootDeferredDelete`](UIFlexGrid.md#m-onsubrootdeferreddelete-60) · [`OnSubrootAcquisitionRelease`](UIFlexGrid.md#m-onsubrootacquisitionrelease-61)

**Implementation**  
[`AppearanceInvalidated`](UIFlexGrid.md#m-appearanceinvalidated-11) · [`InvalidateAppearance`](UIFlexGrid.md#m-invalidateappearance-12) · [`HasVisibleBoundaries`](UIFlexGrid.md#m-hasvisibleboundaries-13) · [`CopyAppearanceTo`](UIFlexGrid.md#m-copyappearanceto-14) · [`ResolveBoundaryMembers`](UIFlexGrid.md#m-resolveboundarymembers-15) · [`_allocationCache`](UIFlexGrid.md#m-allocationcache-16) · [`_effectiveGeometryCache`](UIFlexGrid.md#m-effectivegeometrycache-17) · [`GeometryInvalidated`](UIFlexGrid.md#m-geometryinvalidated-18) · [`ClearAllocationCache`](UIFlexGrid.md#m-clearallocationcache-19) · [`InvalidateAllocation`](UIFlexGrid.md#m-invalidateallocation-20) · [`InvalidateEffectiveGeometry`](UIFlexGrid.md#m-invalidateeffectivegeometry-21) · [`ReconcileGeometrySubscriptions`](UIFlexGrid.md#m-reconcilegeometrysubscriptions-22) · [`OnMemberGeometryChanged`](UIFlexGrid.md#m-onmembergeometrychanged-23) · [`PublishGeometryCommit`](UIFlexGrid.md#m-publishgeometrycommit-24) · [`ResolveAllocation`](UIFlexGrid.md#m-resolveallocation-25) · [`ResolveGeometry`](UIFlexGrid.md#m-resolvegeometry-26) · [`ResolveGeometryCore`](UIFlexGrid.md#m-resolvegeometrycore-27) · [`_presentationGeometrySource`](UIFlexGrid.md#m-presentationgeometrysource-28) · [`_presentationGeometry`](UIFlexGrid.md#m-presentationgeometry-29) · [`RenderComponent`](UIFlexGrid.md#m-rendercomponent-31) · [`ResolvePresentationGeometry`](UIFlexGrid.md#m-resolvepresentationgeometry-32) · [`ClearPresentationGeometry`](UIFlexGrid.md#m-clearpresentationgeometry-33) · [`_composition`](UIFlexGrid.md#m-composition-34) · [`_occupancy`](UIFlexGrid.md#m-occupancy-35) · [`_structure`](UIFlexGrid.md#m-structure-36) · [`_geometry`](UIFlexGrid.md#m-geometry-37) · [`ResolvePreferences`](UIFlexGrid.md#m-resolvepreferences-44) · [`NormalizeOccupancy`](UIFlexGrid.md#m-normalizeoccupancy-45) · [`ValidateOccupancy`](UIFlexGrid.md#m-validateoccupancy-46) · [`CreateGeometryMap`](UIFlexGrid.md#m-creategeometrymap-47) · [`PublishOccupancyChanged`](UIFlexGrid.md#m-publishoccupancychanged-49) · [`CreateAppendOccupancy`](UIFlexGrid.md#m-createappendoccupancy-56)

<a id="m-showgridbounds-1"></a>

### `ShowGridBounds`

```csharp
public UIProperty<bool> ShowGridBounds { get; }
```

`Components/UIFlexGrid.Appearance.cs` L9

<a id="m-showgridperimeter-2"></a>

### `ShowGridPerimeter`

```csharp
public UIProperty<bool> ShowGridPerimeter { get; }
```

`Components/UIFlexGrid.Appearance.cs` L10

<a id="m-showcellborders-3"></a>

### `ShowCellBorders`

```csharp
public UIProperty<bool> ShowCellBorders { get; }
```

`Components/UIFlexGrid.Appearance.cs` L11

<a id="m-showinternalgrid-4"></a>

### `ShowInternalGrid`

```csharp
public UIProperty<bool> ShowInternalGrid { get; }
```

`Components/UIFlexGrid.Appearance.cs` L12

<a id="m-showoccupancygrid-5"></a>

### `ShowOccupancyGrid`

Enable the occupancy overlay to compare structural cells with the final presentation.

```csharp
public UIProperty<bool> ShowOccupancyGrid { get; }
```

`Components/UIFlexGrid.Appearance.cs` L13

<a id="m-gridboundsstyle-6"></a>

### `GridBoundsStyle`

```csharp
public UIGridBoundaryStyle GridBoundsStyle { get; }
```

`Components/UIFlexGrid.Appearance.cs` L15

<a id="m-gridperimeterstyle-7"></a>

### `GridPerimeterStyle`

```csharp
public UIGridBoundaryStyle GridPerimeterStyle { get; }
```

`Components/UIFlexGrid.Appearance.cs` L16

<a id="m-cellborderstyle-8"></a>

### `CellBorderStyle`

```csharp
public UIGridBoundaryStyle CellBorderStyle { get; }
```

`Components/UIFlexGrid.Appearance.cs` L17

<a id="m-internalgridstyle-9"></a>

### `InternalGridStyle`

```csharp
public UIGridBoundaryStyle InternalGridStyle { get; }
```

`Components/UIFlexGrid.Appearance.cs` L18

<a id="m-occupancygridstyle-10"></a>

### `OccupancyGridStyle`

```csharp
public UIGridBoundaryStyle OccupancyGridStyle { get; }
```

`Components/UIFlexGrid.Appearance.cs` L19

<a id="m-native-30"></a>

### `Native`

Registers native configuration while retaining the fluent logical receiver. Keep callbacks safe to repeat.

```csharp
public UIFlexGrid Native( Action<Border> configure, params string[] properties)
```

`Components/UIFlexGrid.Rendering.cs` L22–29

<a id="m-defaultgeometry-38"></a>

### `DefaultGeometry`

Set grid-wide defaults and use GetGeometry to override a particular member.

```csharp
public UIGridMemberGeometry DefaultGeometry { get; }
```

`Components/UIFlexGrid.cs` L23

<a id="m-rowcount-39"></a>

### `RowCount`

```csharp
public int RowCount { get; }
```

`Components/UIFlexGrid.cs` L25

Local names in the expression or body  
[`_occupancy`](UIFlexGrid.md#m-occupancy-35)

Expression  `_occupancy.GetLength(0)`

<a id="m-columncount-40"></a>

### `ColumnCount`

```csharp
public int ColumnCount { get; }
```

`Components/UIFlexGrid.cs` L26

Local names in the expression or body  
[`_occupancy`](UIFlexGrid.md#m-occupancy-35)

Expression  `_occupancy.GetLength(1)`

<a id="m-uiflexgrid-41"></a>

### `UIFlexGrid`

Construction options. Check the defaults and any delegation to another constructor below.

3 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public UIFlexGrid(string? name = null) : base(name)
```

`Components/UIFlexGrid.cs` L28–61

Local names in the expression or body  
[`ShowGridBounds`](UIFlexGrid.md#m-showgridbounds-1) · [`ShowGridPerimeter`](UIFlexGrid.md#m-showgridperimeter-2) · [`ShowCellBorders`](UIFlexGrid.md#m-showcellborders-3) · [`ShowInternalGrid`](UIFlexGrid.md#m-showinternalgrid-4) · [`ShowOccupancyGrid`](UIFlexGrid.md#m-showoccupancygrid-5) · [`GridBoundsStyle`](UIFlexGrid.md#m-gridboundsstyle-6) · [`GridPerimeterStyle`](UIFlexGrid.md#m-gridperimeterstyle-7) · [`CellBorderStyle`](UIFlexGrid.md#m-cellborderstyle-8) · [`InternalGridStyle`](UIFlexGrid.md#m-internalgridstyle-9) · [`OccupancyGridStyle`](UIFlexGrid.md#m-occupancygridstyle-10) · [`InvalidateAppearance`](UIFlexGrid.md#m-invalidateappearance-12) · [`_composition`](UIFlexGrid.md#m-composition-34) · [`DefaultGeometry`](UIFlexGrid.md#m-defaultgeometry-38)

```csharp
public UIFlexGrid(UIElement[,] occupancy, string? name = null) : this(name)
```

`Components/UIFlexGrid.cs` L63–67

Local names in the expression or body  
[`SetOccupancy`](UIFlexGrid.md#m-setoccupancy-48)

```csharp
public UIFlexGrid(UIElement[][] occupancy, string? name = null) : this(NormalizeOccupancy(occupancy), name)
```

`Components/UIFlexGrid.cs` L69–71

<a id="m-getoccupancy-42"></a>

### `GetOccupancy`

```csharp
public UIElement[,] GetOccupancy()
```

`Components/UIFlexGrid.cs` L73–77

Local names in the expression or body  
[`_occupancy`](UIFlexGrid.md#m-occupancy-35)

<a id="m-getgeometry-43"></a>

### `GetGeometry`

Obtain per-member overrides for a participating element. A weight is a relative preference.

```csharp
public UIGridMemberGeometry GetGeometry(UIElement member)
```

`Components/UIFlexGrid.cs` L79–90

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_geometry`](UIFlexGrid.md#m-geometry-37)

<a id="m-setoccupancy-48"></a>

### `SetOccupancy`

Repeated references must occupy a rectangle. Prefer explicit rectangles over inferred jagged-row extension.

3 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public UIFlexGrid SetOccupancy(UIElement[,] occupancy)
```

`Components/UIFlexGrid.cs` L211–212

```csharp
private UIFlexGrid SetOccupancy( UIElement[,] occupancy, UIElement? namedElement, string? assignedName)
```

`Components/UIFlexGrid.cs` L214–268

Local names in the expression or body  
[`ClearAllocationCache`](UIFlexGrid.md#m-clearallocationcache-19) · [`ReconcileGeometrySubscriptions`](UIFlexGrid.md#m-reconcilegeometrysubscriptions-22) · [`PublishGeometryCommit`](UIFlexGrid.md#m-publishgeometrycommit-24) · [`_composition`](UIFlexGrid.md#m-composition-34) · [`_occupancy`](UIFlexGrid.md#m-occupancy-35) · [`_structure`](UIFlexGrid.md#m-structure-36) · [`_geometry`](UIFlexGrid.md#m-geometry-37) · [`ValidateOccupancy`](UIFlexGrid.md#m-validateoccupancy-46) · [`CreateGeometryMap`](UIFlexGrid.md#m-creategeometrymap-47)

```csharp
public UIFlexGrid SetOccupancy(UIElement[][] occupancy)
```

`Components/UIFlexGrid.cs` L287–288

Local names in the expression or body  
[`NormalizeOccupancy`](UIFlexGrid.md#m-normalizeoccupancy-45)

<a id="m-this-50"></a>

### `this[]`

Indexed access. The declaration gives the index order and the available accessors.

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public UIElement this[int row, int column] { get; set; }
```

`Components/UIFlexGrid.cs` L290–312

Local names in the expression or body  
[`_occupancy`](UIFlexGrid.md#m-occupancy-35) · [`GetOccupancy`](UIFlexGrid.md#m-getoccupancy-42) · [`SetOccupancy`](UIFlexGrid.md#m-setoccupancy-48)

```csharp
public UIElement? this[string name] { get; set; }
```

`Components/UIFlexGrid.cs` L422–455

Local names in the expression or body  
[`_composition`](UIFlexGrid.md#m-composition-34) · [`RowCount`](UIFlexGrid.md#m-rowcount-39) · [`ColumnCount`](UIFlexGrid.md#m-columncount-40) · [`GetOccupancy`](UIFlexGrid.md#m-getoccupancy-42) · [`SetOccupancy`](UIFlexGrid.md#m-setoccupancy-48) · [`CreateAppendOccupancy`](UIFlexGrid.md#m-createappendoccupancy-56)

<a id="m-remove-51"></a>

### `Remove`

```csharp
public bool Remove(UIElement element)
```

`Components/UIFlexGrid.cs` L314–334

Local names in the expression or body  
[`_composition`](UIFlexGrid.md#m-composition-34) · [`RowCount`](UIFlexGrid.md#m-rowcount-39) · [`ColumnCount`](UIFlexGrid.md#m-columncount-40) · [`GetOccupancy`](UIFlexGrid.md#m-getoccupancy-42) · [`SetOccupancy`](UIFlexGrid.md#m-setoccupancy-48)

<a id="m-clear-52"></a>

### `Clear`

```csharp
public void Clear()
```

`Components/UIFlexGrid.cs` L336–337

Local names in the expression or body  
[`SetOccupancy`](UIFlexGrid.md#m-setoccupancy-48)

<a id="m-removerow-53"></a>

### `RemoveRow`

```csharp
public UIFlexGrid RemoveRow(int row)
```

`Components/UIFlexGrid.cs` L339–359

Direct throws in source include `ArgumentOutOfRangeException`.

Local names in the expression or body  
[`_occupancy`](UIFlexGrid.md#m-occupancy-35) · [`RowCount`](UIFlexGrid.md#m-rowcount-39) · [`ColumnCount`](UIFlexGrid.md#m-columncount-40) · [`SetOccupancy`](UIFlexGrid.md#m-setoccupancy-48)

<a id="m-addrow-54"></a>

### `AddRow`

```csharp
public UIFlexGrid AddRow(params UIElement[] elements)
```

`Components/UIFlexGrid.cs` L361–389

Local names in the expression or body  
[`_occupancy`](UIFlexGrid.md#m-occupancy-35) · [`RowCount`](UIFlexGrid.md#m-rowcount-39) · [`ColumnCount`](UIFlexGrid.md#m-columncount-40) · [`SetOccupancy`](UIFlexGrid.md#m-setoccupancy-48)

<a id="m-add-55"></a>

### `Add`

```csharp
public UIFlexGrid Add(UIElement element)
```

`Components/UIFlexGrid.cs` L391–398

Local names in the expression or body  
[`SetOccupancy`](UIFlexGrid.md#m-setoccupancy-48) · [`CreateAppendOccupancy`](UIFlexGrid.md#m-createappendoccupancy-56)

<a id="m-trygetmember-57"></a>

### `TryGetMember`

```csharp
public override bool TryGetMember(GetMemberBinder binder, out object? result)
```

`Components/UIFlexGrid.cs` L457–461

<a id="m-trysetmember-58"></a>

### `TrySetMember`

```csharp
public override bool TrySetMember(SetMemberBinder binder, object? value)
```

`Components/UIFlexGrid.cs` L463–471

Direct throws in source include `ArgumentException`.

<a id="m-createclone-59"></a>

### `CreateClone`

Component-specific construction step of logical cloning. Check copied values and captured references.

```csharp
protected override UIElement CreateClone()
```

`Components/UIFlexGrid.cs` L473–505

Local names in the expression or body  
[`CopyAppearanceTo`](UIFlexGrid.md#m-copyappearanceto-14) · [`_occupancy`](UIFlexGrid.md#m-occupancy-35) · [`DefaultGeometry`](UIFlexGrid.md#m-defaultgeometry-38) · [`RowCount`](UIFlexGrid.md#m-rowcount-39) · [`ColumnCount`](UIFlexGrid.md#m-columncount-40) · [`UIFlexGrid`](UIFlexGrid.md#m-uiflexgrid-41) · [`GetGeometry`](UIFlexGrid.md#m-getgeometry-43) · [`Add`](UIFlexGrid.md#m-add-55)

<a id="m-onsubrootdeferreddelete-60"></a>

### `OnSubrootDeferredDelete`

```csharp
protected override void OnSubrootDeferredDelete(UIContainer root, UIElement element)
```

`Components/UIFlexGrid.cs` L507–511

Local names in the expression or body  
[`_composition`](UIFlexGrid.md#m-composition-34) · [`Remove`](UIFlexGrid.md#m-remove-51)

<a id="m-onsubrootacquisitionrelease-61"></a>

### `OnSubrootAcquisitionRelease`

```csharp
protected override void OnSubrootAcquisitionRelease( UIContainer root, UIElement element)
```

`Components/UIFlexGrid.cs` L513–527

Direct throws in source include `LogicalContractException`.

Local names in the expression or body  
[`_composition`](UIFlexGrid.md#m-composition-34) · [`Remove`](UIFlexGrid.md#m-remove-51)

<a id="m-appearanceinvalidated-11"></a>

### `AppearanceInvalidated`

```csharp
internal event Action? AppearanceInvalidated
```

`Components/UIFlexGrid.Appearance.cs` L21

<a id="m-invalidateappearance-12"></a>

### `InvalidateAppearance`

```csharp
internal void InvalidateAppearance()
```

`Components/UIFlexGrid.Appearance.cs` L23–24

Local names in the expression or body  
[`AppearanceInvalidated`](UIFlexGrid.md#m-appearanceinvalidated-11)

<a id="m-hasvisibleboundaries-13"></a>

### `HasVisibleBoundaries`

```csharp
private bool HasVisibleBoundaries()
```

`Components/UIFlexGrid.Appearance.cs` L26–31

Local names in the expression or body  
[`ShowGridBounds`](UIFlexGrid.md#m-showgridbounds-1) · [`ShowGridPerimeter`](UIFlexGrid.md#m-showgridperimeter-2) · [`ShowCellBorders`](UIFlexGrid.md#m-showcellborders-3) · [`ShowInternalGrid`](UIFlexGrid.md#m-showinternalgrid-4) · [`ShowOccupancyGrid`](UIFlexGrid.md#m-showoccupancygrid-5)

<a id="m-copyappearanceto-14"></a>

### `CopyAppearanceTo`

```csharp
private void CopyAppearanceTo(UIFlexGrid destination)
```

`Components/UIFlexGrid.Appearance.cs` L33–46

Local names in the expression or body  
[`ShowGridBounds`](UIFlexGrid.md#m-showgridbounds-1) · [`ShowGridPerimeter`](UIFlexGrid.md#m-showgridperimeter-2) · [`ShowCellBorders`](UIFlexGrid.md#m-showcellborders-3) · [`ShowInternalGrid`](UIFlexGrid.md#m-showinternalgrid-4) · [`ShowOccupancyGrid`](UIFlexGrid.md#m-showoccupancygrid-5) · [`GridBoundsStyle`](UIFlexGrid.md#m-gridboundsstyle-6) · [`GridPerimeterStyle`](UIFlexGrid.md#m-gridperimeterstyle-7) · [`CellBorderStyle`](UIFlexGrid.md#m-cellborderstyle-8) · [`InternalGridStyle`](UIFlexGrid.md#m-internalgridstyle-9) · [`OccupancyGridStyle`](UIFlexGrid.md#m-occupancygridstyle-10)

<a id="m-resolveboundarymembers-15"></a>

### `ResolveBoundaryMembers`

```csharp
private GridBoundaryMember[] ResolveBoundaryMembers()
```

`Components/UIFlexGrid.BoundaryGeometry.cs` L7–20

Local names in the expression or body  
[`ResolveGeometry`](UIFlexGrid.md#m-resolvegeometry-26) · [`_structure`](UIFlexGrid.md#m-structure-36)

<a id="m-allocationcache-16"></a>

### `_allocationCache`

```csharp
private AllocationCache? _allocationCache
```

`Components/UIFlexGrid.Geometry.cs` L22

<a id="m-effectivegeometrycache-17"></a>

### `_effectiveGeometryCache`

```csharp
private EffectiveGeometryCache? _effectiveGeometryCache
```

`Components/UIFlexGrid.Geometry.cs` L23

<a id="m-geometryinvalidated-18"></a>

### `GeometryInvalidated`

```csharp
internal event Action? GeometryInvalidated
```

`Components/UIFlexGrid.Geometry.cs` L25

<a id="m-clearallocationcache-19"></a>

### `ClearAllocationCache`

```csharp
private void ClearAllocationCache()
```

`Components/UIFlexGrid.Geometry.cs` L27–33

Local names in the expression or body  
[`_allocationCache`](UIFlexGrid.md#m-allocationcache-16) · [`_effectiveGeometryCache`](UIFlexGrid.md#m-effectivegeometrycache-17) · [`ClearPresentationGeometry`](UIFlexGrid.md#m-clearpresentationgeometry-33)

<a id="m-invalidateallocation-20"></a>

### `InvalidateAllocation`

```csharp
internal void InvalidateAllocation()
```

`Components/UIFlexGrid.Geometry.cs` L35–39

Local names in the expression or body  
[`GeometryInvalidated`](UIFlexGrid.md#m-geometryinvalidated-18) · [`ClearAllocationCache`](UIFlexGrid.md#m-clearallocationcache-19)

<a id="m-invalidateeffectivegeometry-21"></a>

### `InvalidateEffectiveGeometry`

```csharp
internal void InvalidateEffectiveGeometry()
```

`Components/UIFlexGrid.Geometry.cs` L41–48

Local names in the expression or body  
[`_effectiveGeometryCache`](UIFlexGrid.md#m-effectivegeometrycache-17) · [`GeometryInvalidated`](UIFlexGrid.md#m-geometryinvalidated-18) · [`ClearPresentationGeometry`](UIFlexGrid.md#m-clearpresentationgeometry-33)

<a id="m-reconcilegeometrysubscriptions-22"></a>

### `ReconcileGeometrySubscriptions`

```csharp
private void ReconcileGeometrySubscriptions( Dictionary<UIElement, UIGridMemberGeometry> previous, Dictionary<UIElement, UIGridMemberGeometry> next)
```

`Components/UIFlexGrid.Geometry.cs` L50–61

Local names in the expression or body  
[`OnMemberGeometryChanged`](UIFlexGrid.md#m-onmembergeometrychanged-23)

<a id="m-onmembergeometrychanged-23"></a>

### `OnMemberGeometryChanged`

```csharp
private void OnMemberGeometryChanged( object? sender, PropertyChangedEventArgs e)
```

`Components/UIFlexGrid.Geometry.cs` L63–73

Local names in the expression or body  
[`InvalidateEffectiveGeometry`](UIFlexGrid.md#m-invalidateeffectivegeometry-21) · [`_geometry`](UIFlexGrid.md#m-geometry-37)

<a id="m-publishgeometrycommit-24"></a>

### `PublishGeometryCommit`

```csharp
private void PublishGeometryCommit()
```

`Components/UIFlexGrid.Geometry.cs` L75–99

Direct throws in source include `AggregateException`.

Local names in the expression or body  
[`InvalidateAllocation`](UIFlexGrid.md#m-invalidateallocation-20) · [`PublishOccupancyChanged`](UIFlexGrid.md#m-publishoccupancychanged-49) · [`Add`](UIFlexGrid.md#m-add-55)

<a id="m-resolveallocation-25"></a>

### `ResolveAllocation`

```csharp
private AllocationCache ResolveAllocation()
```

`Components/UIFlexGrid.Geometry.cs` L101–124

Local names in the expression or body  
[`_structure`](UIFlexGrid.md#m-structure-36) · [`ResolvePreferences`](UIFlexGrid.md#m-resolvepreferences-44)

<a id="m-resolvegeometry-26"></a>

### `ResolveGeometry`

```csharp
private ( UIElement[] Members, UIGridAllocationResult Allocation, UIGridAllocatedBounds[] Effective) ResolveGeometry()
```

`Components/UIFlexGrid.Geometry.cs` L126–135

Local names in the expression or body  
[`ResolveGeometryCore`](UIFlexGrid.md#m-resolvegeometrycore-27)

<a id="m-resolvegeometrycore-27"></a>

### `ResolveGeometryCore`

```csharp
private ( UIElement[] Members, UIGridAllocationResult Allocation, UIGridAllocatedBounds[] Effective) ResolveGeometryCore()
```

`Components/UIFlexGrid.Geometry.cs` L137–187

Local names in the expression or body  
[`_allocationCache`](UIFlexGrid.md#m-allocationcache-16) · [`_effectiveGeometryCache`](UIFlexGrid.md#m-effectivegeometrycache-17) · [`ResolveAllocation`](UIFlexGrid.md#m-resolveallocation-25) · [`ResolvePreferences`](UIFlexGrid.md#m-resolvepreferences-44)

<a id="m-presentationgeometrysource-28"></a>

### `_presentationGeometrySource`

```csharp
private UIGridAllocatedBounds[]? _presentationGeometrySource
```

`Components/UIFlexGrid.Rendering.cs` L17

<a id="m-presentationgeometry-29"></a>

### `_presentationGeometry`

```csharp
private IReadOnlyDictionary<FlowElement, UIGridAllocatedBounds>? _presentationGeometry
```

`Components/UIFlexGrid.Rendering.cs` L19–20

<a id="m-rendercomponent-31"></a>

### `RenderComponent`

```csharp
FrameworkElement IComponent.RenderComponent()
```

`Components/UIFlexGrid.Rendering.cs` L31–92

Local names in the expression or body  
[`AppearanceInvalidated`](UIFlexGrid.md#m-appearanceinvalidated-11) · [`HasVisibleBoundaries`](UIFlexGrid.md#m-hasvisibleboundaries-13) · [`ResolveBoundaryMembers`](UIFlexGrid.md#m-resolveboundarymembers-15) · [`GeometryInvalidated`](UIFlexGrid.md#m-geometryinvalidated-18) · [`Native`](UIFlexGrid.md#m-native-30) · [`ClearPresentationGeometry`](UIFlexGrid.md#m-clearpresentationgeometry-33) · [`_composition`](UIFlexGrid.md#m-composition-34) · [`Clear`](UIFlexGrid.md#m-clear-52)

<a id="m-resolvepresentationgeometry-32"></a>

### `ResolvePresentationGeometry`

```csharp
private IReadOnlyDictionary<FlowElement, UIGridAllocatedBounds> ResolvePresentationGeometry()
```

`Components/UIFlexGrid.Rendering.cs` L94–118

Local names in the expression or body  
[`ResolveGeometry`](UIFlexGrid.md#m-resolvegeometry-26) · [`_presentationGeometrySource`](UIFlexGrid.md#m-presentationgeometrysource-28) · [`_presentationGeometry`](UIFlexGrid.md#m-presentationgeometry-29) · [`Add`](UIFlexGrid.md#m-add-55)

<a id="m-clearpresentationgeometry-33"></a>

### `ClearPresentationGeometry`

```csharp
private void ClearPresentationGeometry()
```

`Components/UIFlexGrid.Rendering.cs` L120–124

Local names in the expression or body  
[`_presentationGeometrySource`](UIFlexGrid.md#m-presentationgeometrysource-28) · [`_presentationGeometry`](UIFlexGrid.md#m-presentationgeometry-29)

<a id="m-composition-34"></a>

### `_composition`

```csharp
private readonly GridComposition _composition
```

`Components/UIFlexGrid.cs` L13

<a id="m-occupancy-35"></a>

### `_occupancy`

```csharp
private UIElement[,] _occupancy
```

`Components/UIFlexGrid.cs` L15

<a id="m-structure-36"></a>

### `_structure`

```csharp
private Dictionary<UIElement, UIGridMemberStructure> _structure
```

`Components/UIFlexGrid.cs` L17–18

<a id="m-geometry-37"></a>

### `_geometry`

```csharp
private Dictionary<UIElement, UIGridMemberGeometry> _geometry
```

`Components/UIFlexGrid.cs` L20–21

<a id="m-resolvepreferences-44"></a>

### `ResolvePreferences`

```csharp
private UIGridMemberPreferences ResolvePreferences(UIElement member)
```

`Components/UIFlexGrid.cs` L93–107

Local names in the expression or body  
[`_structure`](UIFlexGrid.md#m-structure-36) · [`_geometry`](UIFlexGrid.md#m-geometry-37) · [`DefaultGeometry`](UIFlexGrid.md#m-defaultgeometry-38)

<a id="m-normalizeoccupancy-45"></a>

### `NormalizeOccupancy`

```csharp
private static UIElement[,] NormalizeOccupancy(UIElement[][] occupancy)
```

`Components/UIFlexGrid.cs` L109–141

<a id="m-validateoccupancy-46"></a>

### `ValidateOccupancy`

```csharp
private static UIElement[] ValidateOccupancy( UIElement[,] occupancy, out Dictionary<UIElement, UIGridMemberStructure> structure)
```

`Components/UIFlexGrid.cs` L143–194

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`Add`](UIFlexGrid.md#m-add-55)

<a id="m-creategeometrymap-47"></a>

### `CreateGeometryMap`

```csharp
private Dictionary<UIElement, UIGridMemberGeometry> CreateGeometryMap( IReadOnlyList<UIElement> members)
```

`Components/UIFlexGrid.cs` L196–209

Local names in the expression or body  
[`_geometry`](UIFlexGrid.md#m-geometry-37) · [`Add`](UIFlexGrid.md#m-add-55)

<a id="m-publishoccupancychanged-49"></a>

### `PublishOccupancyChanged`

```csharp
private void PublishOccupancyChanged()
```

`Components/UIFlexGrid.cs` L270–285

Direct throws in source include `AggregateException`.

Local names in the expression or body  
[`RowCount`](UIFlexGrid.md#m-rowcount-39) · [`ColumnCount`](UIFlexGrid.md#m-columncount-40) · [`Add`](UIFlexGrid.md#m-add-55)

<a id="m-createappendoccupancy-56"></a>

### `CreateAppendOccupancy`

```csharp
private UIElement[,] CreateAppendOccupancy(UIElement element)
```

`Components/UIFlexGrid.cs` L400–420

Local names in the expression or body  
[`_occupancy`](UIFlexGrid.md#m-occupancy-35) · [`RowCount`](UIFlexGrid.md#m-rowcount-39) · [`ColumnCount`](UIFlexGrid.md#m-columncount-40)
