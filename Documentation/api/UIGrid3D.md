# `UIGrid3D`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Components` · class

Independent ordinary grids arranged by depth with local interactive presentation.

Nested declarations  
[`UIGrid3D.Plane`](UIGrid3D-Plane.md) · [`UIGrid3D.LocalPresentation`](UIGrid3D-LocalPresentation.md) · [`UIGrid3D.PlaneHost`](UIGrid3D-PlaneHost.md)

## Declaration

```csharp
public partial class UIGrid3D
```

```csharp
public partial class UIGrid3D : Component<UIGrid3D, Grid>
```

`Components/UIGrid3D.Occlusion.cs` L6–29  
`Components/UIGrid3D.Presentation.cs` L14–451  
`Components/UIGrid3D.cs` L12–267

**Types named in signatures**  
[`Component<TComponent, TNative>`](Component-TComponent-TNative.md) · [`ComponentContext<TNative>`](ComponentContext-TNative.md) · [`UIContainer`](UIContainer.md) · [`UILayer`](UILayer.md) · [`UIProperty<T>`](UIProperty-T.md)

## Members

**Public and protected**  
[`PanelTag`](UIGrid3D.md#m-paneltag-1) · [`HeaderTag`](UIGrid3D.md#m-headertag-2) · [`RenderLayersTag`](UIGrid3D.md#m-renderlayerstag-3) · [`RenderLayerContentTag`](UIGrid3D.md#m-renderlayercontenttag-4) · [`DepthSliderTag`](UIGrid3D.md#m-depthslidertag-5) · [`DepthIndicatorTag`](UIGrid3D.md#m-depthindicatortag-6) · [`RenderLayers`](UIGrid3D.md#m-renderlayers-11) · [`RenderLayerContent`](UIGrid3D.md#m-renderlayercontent-12) · [`RetainNativeContent`](UIGrid3D.md#m-retainnativecontent-13) · [`DepthOffset`](UIGrid3D.md#m-depthoffset-14) · [`DepthPosition`](UIGrid3D.md#m-depthposition-15) · [`Shadows`](UIGrid3D.md#m-shadows-16) · [`UIGrid3D`](UIGrid3D.md#m-uigrid3d-17) · [`RowCount`](UIGrid3D.md#m-rowcount-20) · [`ColumnCount`](UIGrid3D.md#m-columncount-21) · [`DepthCount`](UIGrid3D.md#m-depthcount-22) · [`GetElements`](UIGrid3D.md#m-getelements-23) · [`this[]`](UIGrid3D.md#m-this-24) · [`SetElements`](UIGrid3D.md#m-setelements-26) · [`OnSubrootAcquisitionRelease`](UIGrid3D.md#m-onsubrootacquisitionrelease-27) · [`OnSubrootDeferredDelete`](UIGrid3D.md#m-onsubrootdeferreddelete-28) · [`ConfigureNativeRepresentation`](UIGrid3D.md#m-configurenativerepresentation-29) · [`Connect`](UIGrid3D.md#m-connect-30) · [`CreateClone`](UIGrid3D.md#m-createclone-33)

**Implementation**  
[`_elements`](UIGrid3D.md#m-elements-7) · [`_restoreFromClone`](UIGrid3D.md#m-restorefromclone-8) · [`_reconciling`](UIGrid3D.md#m-reconciling-9) · [`_presentation`](UIGrid3D.md#m-presentation-10) · [`Planes`](UIGrid3D.md#m-planes-18) · [`RestoreClone`](UIGrid3D.md#m-restoreclone-19) · [`Slice`](UIGrid3D.md#m-slice-25) · [`RefreshPresentation`](UIGrid3D.md#m-refreshpresentation-31) · [`UpdatePresentation`](UIGrid3D.md#m-updatepresentation-32)

<a id="m-paneltag-1"></a>

### `PanelTag`

```csharp
public string? PanelTag { get; set; }
```

`Components/UIGrid3D.Presentation.cs` L16

<a id="m-headertag-2"></a>

### `HeaderTag`

```csharp
public string? HeaderTag { get; set; }
```

`Components/UIGrid3D.Presentation.cs` L17

<a id="m-renderlayerstag-3"></a>

### `RenderLayersTag`

```csharp
public string? RenderLayersTag { get; set; }
```

`Components/UIGrid3D.Presentation.cs` L18

<a id="m-renderlayercontenttag-4"></a>

### `RenderLayerContentTag`

```csharp
public string? RenderLayerContentTag { get; set; }
```

`Components/UIGrid3D.Presentation.cs` L19

<a id="m-depthslidertag-5"></a>

### `DepthSliderTag`

```csharp
public string? DepthSliderTag { get; set; }
```

`Components/UIGrid3D.Presentation.cs` L20

<a id="m-depthindicatortag-6"></a>

### `DepthIndicatorTag`

```csharp
public string? DepthIndicatorTag { get; set; }
```

`Components/UIGrid3D.Presentation.cs` L21

<a id="m-renderlayers-11"></a>

### `RenderLayers`

```csharp
public UIProperty<bool> RenderLayers { get; }
```

`Components/UIGrid3D.cs` L19

<a id="m-renderlayercontent-12"></a>

### `RenderLayerContent`

Controls content rendering for depth layers separately from RenderLayers and native retention.

```csharp
public UIProperty<bool> RenderLayerContent { get; }
```

`Components/UIGrid3D.cs` L20

<a id="m-retainnativecontent-13"></a>

### `RetainNativeContent`

Keeping previously activated grids collapsed can avoid recreation at a memory cost.

Retains previously mounted native grids when not in use. Inactive native grids remain collapsed until needed again.

```csharp
public UIProperty<bool> RetainNativeContent { get; }
```

`Components/UIGrid3D.cs` L24

<a id="m-depthoffset-14"></a>

### `DepthOffset`

A Vector2 displacement between planes. Adjust DepthPosition to move the active focus through the volume.

```csharp
public UIProperty<Vector2> DepthOffset { get; }
```

`Components/UIGrid3D.cs` L25

<a id="m-depthposition-15"></a>

### `DepthPosition`

Finite positions are clamped to the available zero-based depth interval.

```csharp
public UIProperty<double> DepthPosition { get; }
```

`Components/UIGrid3D.cs` L26

<a id="m-shadows-16"></a>

### `Shadows`

```csharp
public UIProperty<bool> Shadows { get; }
```

`Components/UIGrid3D.cs` L27

<a id="m-uigrid3d-17"></a>

### `UIGrid3D`

Construction options. Check the defaults and any delegation to another constructor below.

4 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public UIGrid3D(string? name = null) : this(true, name)
```

`Components/UIGrid3D.cs` L29

```csharp
public UIGrid3D(bool retainNativeContent, string? name = null) : base(name)
```

`Components/UIGrid3D.cs` L31–44

Local names in the expression or body  
[`RenderLayers`](UIGrid3D.md#m-renderlayers-11) · [`RenderLayerContent`](UIGrid3D.md#m-renderlayercontent-12) · [`RetainNativeContent`](UIGrid3D.md#m-retainnativecontent-13) · [`DepthOffset`](UIGrid3D.md#m-depthoffset-14) · [`DepthPosition`](UIGrid3D.md#m-depthposition-15) · [`Shadows`](UIGrid3D.md#m-shadows-16) · [`DepthCount`](UIGrid3D.md#m-depthcount-22) · [`RefreshPresentation`](UIGrid3D.md#m-refreshpresentation-31)

```csharp
public UIGrid3D(FlowElement[,,] elements, string? name = null) : this(elements, true, name)
```

`Components/UIGrid3D.cs` L46–47

```csharp
public UIGrid3D(FlowElement[,,] elements, bool retainNativeContent, string? name = null) : this(retainNativeContent, name)
```

`Components/UIGrid3D.cs` L49–51

Local names in the expression or body  
[`SetElements`](UIGrid3D.md#m-setelements-26)

<a id="m-rowcount-20"></a>

### `RowCount`

```csharp
public int RowCount { get; }
```

`Components/UIGrid3D.cs` L69

Local names in the expression or body  
[`_elements`](UIGrid3D.md#m-elements-7)

Expression  `_elements.GetLength(0)`

<a id="m-columncount-21"></a>

### `ColumnCount`

```csharp
public int ColumnCount { get; }
```

`Components/UIGrid3D.cs` L70

Local names in the expression or body  
[`_elements`](UIGrid3D.md#m-elements-7)

Expression  `_elements.GetLength(1)`

<a id="m-depthcount-22"></a>

### `DepthCount`

```csharp
public int DepthCount { get; }
```

`Components/UIGrid3D.cs` L71

Local names in the expression or body  
[`_elements`](UIGrid3D.md#m-elements-7)

Expression  `_elements.GetLength(2)`

<a id="m-getelements-23"></a>

### `GetElements`

```csharp
public FlowElement[,,] GetElements()
```

`Components/UIGrid3D.cs` L73–78

Local names in the expression or body  
[`_elements`](UIGrid3D.md#m-elements-7) · [`RestoreClone`](UIGrid3D.md#m-restoreclone-19)

<a id="m-this-24"></a>

### `this[]`

Indexed access. The declaration gives the index order and the available accessors.

```csharp
public FlowElement this[int row, int column, int depth] { get; set; }
```

`Components/UIGrid3D.cs` L80–84

Local names in the expression or body  
[`_elements`](UIGrid3D.md#m-elements-7) · [`RestoreClone`](UIGrid3D.md#m-restoreclone-19) · [`GetElements`](UIGrid3D.md#m-getelements-23) · [`SetElements`](UIGrid3D.md#m-setelements-26)

<a id="m-setelements-26"></a>

### `SetElements`

```csharp
public void SetElements(FlowElement[,,] elements)
```

`Components/UIGrid3D.cs` L94–192

Direct throws in source include `InvalidOperationException`, `AggregateException`.

Local names in the expression or body  
[`_elements`](UIGrid3D.md#m-elements-7) · [`_reconciling`](UIGrid3D.md#m-reconciling-9) · [`_presentation`](UIGrid3D.md#m-presentation-10) · [`DepthPosition`](UIGrid3D.md#m-depthposition-15) · [`UIGrid3D`](UIGrid3D.md#m-uigrid3d-17) · [`Planes`](UIGrid3D.md#m-planes-18) · [`RestoreClone`](UIGrid3D.md#m-restoreclone-19) · [`RowCount`](UIGrid3D.md#m-rowcount-20) · [`ColumnCount`](UIGrid3D.md#m-columncount-21) · [`DepthCount`](UIGrid3D.md#m-depthcount-22) · [`GetElements`](UIGrid3D.md#m-getelements-23) · [`Slice`](UIGrid3D.md#m-slice-25) · [`UpdatePresentation`](UIGrid3D.md#m-updatepresentation-32)

<a id="m-onsubrootacquisitionrelease-27"></a>

### `OnSubrootAcquisitionRelease`

```csharp
protected override void OnSubrootAcquisitionRelease(UIContainer root, FlowElement element)
```

`Components/UIGrid3D.cs` L194–204

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_elements`](UIGrid3D.md#m-elements-7) · [`_reconciling`](UIGrid3D.md#m-reconciling-9) · [`Planes`](UIGrid3D.md#m-planes-18) · [`RestoreClone`](UIGrid3D.md#m-restoreclone-19) · [`RowCount`](UIGrid3D.md#m-rowcount-20) · [`ColumnCount`](UIGrid3D.md#m-columncount-21) · [`DepthCount`](UIGrid3D.md#m-depthcount-22)

<a id="m-onsubrootdeferreddelete-28"></a>

### `OnSubrootDeferredDelete`

```csharp
protected override void OnSubrootDeferredDelete(UIContainer root, FlowElement element)
```

`Components/UIGrid3D.cs` L206–207

Local names in the expression or body  
[`OnSubrootAcquisitionRelease`](UIGrid3D.md#m-onsubrootacquisitionrelease-27)

<a id="m-configurenativerepresentation-29"></a>

### `ConfigureNativeRepresentation`

```csharp
protected override bool ConfigureNativeRepresentation { get; }
```

`Components/UIGrid3D.cs` L209

Expression  `false`

<a id="m-connect-30"></a>

### `Connect`

Connects the current presentation. Track corresponding cleanup when changing this hook.

```csharp
protected override void Connect(ComponentContext<Grid> context)
```

`Components/UIGrid3D.cs` L211–224

Direct throws in source include `LogicalContractException`.

Local names in the expression or body  
[`_presentation`](UIGrid3D.md#m-presentation-10) · [`UIGrid3D`](UIGrid3D.md#m-uigrid3d-17) · [`UpdatePresentation`](UIGrid3D.md#m-updatepresentation-32)

<a id="m-createclone-33"></a>

### `CreateClone`

Component-specific construction step of logical cloning. Check copied values and captured references.

```csharp
protected override FlowElement CreateClone()
```

`Components/UIGrid3D.cs` L246–266

Local names in the expression or body  
[`PanelTag`](UIGrid3D.md#m-paneltag-1) · [`HeaderTag`](UIGrid3D.md#m-headertag-2) · [`RenderLayersTag`](UIGrid3D.md#m-renderlayerstag-3) · [`RenderLayerContentTag`](UIGrid3D.md#m-renderlayercontenttag-4) · [`DepthSliderTag`](UIGrid3D.md#m-depthslidertag-5) · [`DepthIndicatorTag`](UIGrid3D.md#m-depthindicatortag-6) · [`_elements`](UIGrid3D.md#m-elements-7) · [`_restoreFromClone`](UIGrid3D.md#m-restorefromclone-8) · [`RenderLayers`](UIGrid3D.md#m-renderlayers-11) · [`RenderLayerContent`](UIGrid3D.md#m-renderlayercontent-12) · [`RetainNativeContent`](UIGrid3D.md#m-retainnativecontent-13) · [`DepthOffset`](UIGrid3D.md#m-depthoffset-14) · [`DepthPosition`](UIGrid3D.md#m-depthposition-15) · [`Shadows`](UIGrid3D.md#m-shadows-16) · [`UIGrid3D`](UIGrid3D.md#m-uigrid3d-17) · [`RowCount`](UIGrid3D.md#m-rowcount-20) · [`ColumnCount`](UIGrid3D.md#m-columncount-21) · [`DepthCount`](UIGrid3D.md#m-depthcount-22)

<a id="m-elements-7"></a>

### `_elements`

```csharp
private FlowElement[,,] _elements
```

`Components/UIGrid3D.cs` L14

<a id="m-restorefromclone-8"></a>

### `_restoreFromClone`

```csharp
private bool _restoreFromClone
```

`Components/UIGrid3D.cs` L15

<a id="m-reconciling-9"></a>

### `_reconciling`

```csharp
private bool _reconciling
```

`Components/UIGrid3D.cs` L16

<a id="m-presentation-10"></a>

### `_presentation`

```csharp
private LocalPresentation? _presentation
```

`Components/UIGrid3D.cs` L17

<a id="m-planes-18"></a>

### `Planes`

```csharp
private UILayer[] Planes { get; }
```

`Components/UIGrid3D.cs` L53

Local names in the expression or body  
[`UIGrid3D`](UIGrid3D.md#m-uigrid3d-17)

Expression  `Layers.Where(l => l.PresentationKey == "UIGrid3D.Plane").ToArray()`

<a id="m-restoreclone-19"></a>

### `RestoreClone`

```csharp
private void RestoreClone()
```

`Components/UIGrid3D.cs` L55–67

Local names in the expression or body  
[`_elements`](UIGrid3D.md#m-elements-7) · [`_restoreFromClone`](UIGrid3D.md#m-restorefromclone-8) · [`Planes`](UIGrid3D.md#m-planes-18)

<a id="m-slice-25"></a>

### `Slice`

```csharp
private static FlowElement[,] Slice(FlowElement[,,] source, int z)
```

`Components/UIGrid3D.cs` L86–92

<a id="m-refreshpresentation-31"></a>

### `RefreshPresentation`

```csharp
private void RefreshPresentation()
```

`Components/UIGrid3D.cs` L226–229

Local names in the expression or body  
[`_reconciling`](UIGrid3D.md#m-reconciling-9) · [`UpdatePresentation`](UIGrid3D.md#m-updatepresentation-32)

<a id="m-updatepresentation-32"></a>

### `UpdatePresentation`

```csharp
private void UpdatePresentation()
```

`Components/UIGrid3D.cs` L231–244

Local names in the expression or body  
[`_presentation`](UIGrid3D.md#m-presentation-10) · [`RenderLayers`](UIGrid3D.md#m-renderlayers-11) · [`DepthOffset`](UIGrid3D.md#m-depthoffset-14) · [`DepthPosition`](UIGrid3D.md#m-depthposition-15) · [`Planes`](UIGrid3D.md#m-planes-18)
