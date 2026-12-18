# `UIGrid3D.LocalPresentation`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Components` · class

Nested class used by `UIGrid3D`. Independent ordinary grids arranged by depth with local interactive presentation.

Containing type [`UIGrid3D`](UIGrid3D.md)

## Declaration

```csharp
private sealed class LocalPresentation
```

`Components/UIGrid3D.Presentation.cs` L23–322

**Types named in signatures**  
[`ComponentContext<TNative>`](ComponentContext-TNative.md) · [`UILayer`](UILayer.md)

## Members

**Implementation**  
[`_owner`](UIGrid3D-LocalPresentation.md#m-owner-1) · [`_context`](UIGrid3D-LocalPresentation.md#m-context-2) · [`_templates`](UIGrid3D-LocalPresentation.md#m-templates-3) · [`_panelStyle`](UIGrid3D-LocalPresentation.md#m-panelstyle-4) · [`_defaultPanelBackground`](UIGrid3D-LocalPresentation.md#m-defaultpanelbackground-5) · [`_body`](UIGrid3D-LocalPresentation.md#m-body-6) · [`_renderLayers`](UIGrid3D-LocalPresentation.md#m-renderlayers-7) · [`_renderContent`](UIGrid3D-LocalPresentation.md#m-rendercontent-8) · [`_depth`](UIGrid3D-LocalPresentation.md#m-depth-9) · [`_indicator`](UIGrid3D-LocalPresentation.md#m-indicator-10) · [`_contentPlanes`](UIGrid3D-LocalPresentation.md#m-contentplanes-11) · [`_shellPlanes`](UIGrid3D-LocalPresentation.md#m-shellplanes-12) · [`_syncing`](UIGrid3D-LocalPresentation.md#m-syncing-13) · [`_disposed`](UIGrid3D-LocalPresentation.md#m-disposed-14) · [`_probeLayer`](UIGrid3D-LocalPresentation.md#m-probelayer-15) · [`LocalPresentation`](UIGrid3D-LocalPresentation.md#m-localpresentation-16) · [`StylePanel`](UIGrid3D-LocalPresentation.md#m-stylepanel-17) · [`CreateDefaultPanelBackground`](UIGrid3D-LocalPresentation.md#m-createdefaultpanelbackground-18) · [`LayersChanged`](UIGrid3D-LocalPresentation.md#m-layerschanged-19) · [`ContentChanged`](UIGrid3D-LocalPresentation.md#m-contentchanged-20) · [`DepthChanged`](UIGrid3D-LocalPresentation.md#m-depthchanged-21) · [`InvalidateBaseline`](UIGrid3D-LocalPresentation.md#m-invalidatebaseline-22) · [`Update`](UIGrid3D-LocalPresentation.md#m-update-23) · [`GetPlane`](UIGrid3D-LocalPresentation.md#m-getplane-24) · [`Create`](UIGrid3D-LocalPresentation.md#m-create-25) · [`DisposeConfigurations`](UIGrid3D-LocalPresentation.md#m-disposeconfigurations-26) · [`Release`](UIGrid3D-LocalPresentation.md#m-release-27) · [`ReleasePlane`](UIGrid3D-LocalPresentation.md#m-releaseplane-28) · [`Dispose`](UIGrid3D-LocalPresentation.md#m-dispose-29)

<a id="m-owner-1"></a>

### `_owner`

```csharp
private readonly UIGrid3D _owner
```

`Components/UIGrid3D.Presentation.cs` L25

<a id="m-context-2"></a>

### `_context`

```csharp
private readonly ComponentContext<Grid> _context
```

`Components/UIGrid3D.Presentation.cs` L26

<a id="m-templates-3"></a>

### `_templates`

```csharp
private readonly Action<Grid> _templates
```

`Components/UIGrid3D.Presentation.cs` L27

<a id="m-panelstyle-4"></a>

### `_panelStyle`

```csharp
private readonly Action<Grid>? _panelStyle
```

`Components/UIGrid3D.Presentation.cs` L28

<a id="m-defaultpanelbackground-5"></a>

### `_defaultPanelBackground`

```csharp
private readonly Brush _defaultPanelBackground
```

`Components/UIGrid3D.Presentation.cs` L29

<a id="m-body-6"></a>

### `_body`

```csharp
private readonly PlaneHost _body
```

`Components/UIGrid3D.Presentation.cs` L31

<a id="m-renderlayers-7"></a>

### `_renderLayers`

```csharp
private readonly CheckBox _renderLayers
```

`Components/UIGrid3D.Presentation.cs` L32

<a id="m-rendercontent-8"></a>

### `_renderContent`

```csharp
private readonly CheckBox _renderContent
```

`Components/UIGrid3D.Presentation.cs` L33

<a id="m-depth-9"></a>

### `_depth`

```csharp
private readonly Slider _depth
```

`Components/UIGrid3D.Presentation.cs` L34–39

<a id="m-indicator-10"></a>

### `_indicator`

```csharp
private readonly TextBlock _indicator
```

`Components/UIGrid3D.Presentation.cs` L40

<a id="m-contentplanes-11"></a>

### `_contentPlanes`

```csharp
private readonly Dictionary<UILayer, Plane> _contentPlanes
```

`Components/UIGrid3D.Presentation.cs` L44

<a id="m-shellplanes-12"></a>

### `_shellPlanes`

```csharp
private readonly Dictionary<UILayer, Plane> _shellPlanes
```

`Components/UIGrid3D.Presentation.cs` L45

<a id="m-syncing-13"></a>

### `_syncing`

```csharp
private bool _syncing
```

`Components/UIGrid3D.Presentation.cs` L46

<a id="m-disposed-14"></a>

### `_disposed`

```csharp
private bool _disposed
```

`Components/UIGrid3D.Presentation.cs` L47

<a id="m-probelayer-15"></a>

### `_probeLayer`

```csharp
private UILayer? _probeLayer
```

`Components/UIGrid3D.Presentation.cs` L48

<a id="m-localpresentation-16"></a>

### `LocalPresentation`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal LocalPresentation(UIGrid3D owner, ComponentContext<Grid> context, Action<Grid> templates)
```

`Components/UIGrid3D.Presentation.cs` L50–84

Local names in the expression or body  
[`_owner`](UIGrid3D-LocalPresentation.md#m-owner-1) · [`_context`](UIGrid3D-LocalPresentation.md#m-context-2) · [`_templates`](UIGrid3D-LocalPresentation.md#m-templates-3) · [`_panelStyle`](UIGrid3D-LocalPresentation.md#m-panelstyle-4) · [`_defaultPanelBackground`](UIGrid3D-LocalPresentation.md#m-defaultpanelbackground-5) · [`_body`](UIGrid3D-LocalPresentation.md#m-body-6) · [`_renderLayers`](UIGrid3D-LocalPresentation.md#m-renderlayers-7) · [`_renderContent`](UIGrid3D-LocalPresentation.md#m-rendercontent-8) · [`_depth`](UIGrid3D-LocalPresentation.md#m-depth-9) · [`_indicator`](UIGrid3D-LocalPresentation.md#m-indicator-10) · [`CreateDefaultPanelBackground`](UIGrid3D-LocalPresentation.md#m-createdefaultpanelbackground-18) · [`LayersChanged`](UIGrid3D-LocalPresentation.md#m-layerschanged-19) · [`ContentChanged`](UIGrid3D-LocalPresentation.md#m-contentchanged-20) · [`DepthChanged`](UIGrid3D-LocalPresentation.md#m-depthchanged-21)

<a id="m-stylepanel-17"></a>

### `StylePanel`

```csharp
internal void StylePanel(Grid grid, Action<Action>? registerCleanup = null)
```

`Components/UIGrid3D.Presentation.cs` L88–95

Local names in the expression or body  
[`_owner`](UIGrid3D-LocalPresentation.md#m-owner-1) · [`_templates`](UIGrid3D-LocalPresentation.md#m-templates-3) · [`_panelStyle`](UIGrid3D-LocalPresentation.md#m-panelstyle-4) · [`_defaultPanelBackground`](UIGrid3D-LocalPresentation.md#m-defaultpanelbackground-5)

<a id="m-createdefaultpanelbackground-18"></a>

### `CreateDefaultPanelBackground`

```csharp
private static Brush CreateDefaultPanelBackground()
```

`Components/UIGrid3D.Presentation.cs` L97–109

<a id="m-layerschanged-19"></a>

### `LayersChanged`

```csharp
private void LayersChanged(object sender, RoutedEventArgs e)
```

`Components/UIGrid3D.Presentation.cs` L111–114

Local names in the expression or body  
[`_owner`](UIGrid3D-LocalPresentation.md#m-owner-1) · [`_renderLayers`](UIGrid3D-LocalPresentation.md#m-renderlayers-7) · [`_syncing`](UIGrid3D-LocalPresentation.md#m-syncing-13)

<a id="m-contentchanged-20"></a>

### `ContentChanged`

```csharp
private void ContentChanged(object sender, RoutedEventArgs e)
```

`Components/UIGrid3D.Presentation.cs` L116–119

Local names in the expression or body  
[`_owner`](UIGrid3D-LocalPresentation.md#m-owner-1) · [`_renderContent`](UIGrid3D-LocalPresentation.md#m-rendercontent-8) · [`_syncing`](UIGrid3D-LocalPresentation.md#m-syncing-13)

<a id="m-depthchanged-21"></a>

### `DepthChanged`

```csharp
private void DepthChanged(object sender, RangeBaseValueChangedEventArgs e)
```

`Components/UIGrid3D.Presentation.cs` L121–124

Local names in the expression or body  
[`_owner`](UIGrid3D-LocalPresentation.md#m-owner-1) · [`_syncing`](UIGrid3D-LocalPresentation.md#m-syncing-13)

<a id="m-invalidatebaseline-22"></a>

### `InvalidateBaseline`

```csharp
internal void InvalidateBaseline()
```

`Components/UIGrid3D.Presentation.cs` L126

Local names in the expression or body  
[`_body`](UIGrid3D-LocalPresentation.md#m-body-6)

<a id="m-update-23"></a>

### `Update`

```csharp
internal void Update(UILayer[] layers, int foreground, double position, bool render)
```

`Components/UIGrid3D.Presentation.cs` L128–220

Local names in the expression or body  
[`_owner`](UIGrid3D-LocalPresentation.md#m-owner-1) · [`_context`](UIGrid3D-LocalPresentation.md#m-context-2) · [`_body`](UIGrid3D-LocalPresentation.md#m-body-6) · [`_renderLayers`](UIGrid3D-LocalPresentation.md#m-renderlayers-7) · [`_renderContent`](UIGrid3D-LocalPresentation.md#m-rendercontent-8) · [`_depth`](UIGrid3D-LocalPresentation.md#m-depth-9) · [`_indicator`](UIGrid3D-LocalPresentation.md#m-indicator-10) · [`_contentPlanes`](UIGrid3D-LocalPresentation.md#m-contentplanes-11) · [`_shellPlanes`](UIGrid3D-LocalPresentation.md#m-shellplanes-12) · [`_syncing`](UIGrid3D-LocalPresentation.md#m-syncing-13) · [`_disposed`](UIGrid3D-LocalPresentation.md#m-disposed-14) · [`_probeLayer`](UIGrid3D-LocalPresentation.md#m-probelayer-15) · [`GetPlane`](UIGrid3D-LocalPresentation.md#m-getplane-24) · [`ReleasePlane`](UIGrid3D-LocalPresentation.md#m-releaseplane-28)

<a id="m-getplane-24"></a>

### `GetPlane`

```csharp
private Plane GetPlane(UILayer layer, bool content)
```

`Components/UIGrid3D.Presentation.cs` L222–231

Local names in the expression or body  
[`_contentPlanes`](UIGrid3D-LocalPresentation.md#m-contentplanes-11) · [`_shellPlanes`](UIGrid3D-LocalPresentation.md#m-shellplanes-12) · [`Create`](UIGrid3D-LocalPresentation.md#m-create-25)

<a id="m-create-25"></a>

### `Create`

```csharp
private Plane Create(UILayer layer, bool content)
```

`Components/UIGrid3D.Presentation.cs` L233–259

Local names in the expression or body  
[`_context`](UIGrid3D-LocalPresentation.md#m-context-2) · [`StylePanel`](UIGrid3D-LocalPresentation.md#m-stylepanel-17) · [`DisposeConfigurations`](UIGrid3D-LocalPresentation.md#m-disposeconfigurations-26)

<a id="m-disposeconfigurations-26"></a>

### `DisposeConfigurations`

```csharp
private static void DisposeConfigurations(List<Action> cleanups)
```

`Components/UIGrid3D.Presentation.cs` L261–269

Direct throws in source include `AggregateException`.

<a id="m-release-27"></a>

### `Release`

```csharp
internal void Release(UILayer layer)
```

`Components/UIGrid3D.Presentation.cs` L272–276

Local names in the expression or body  
[`_contentPlanes`](UIGrid3D-LocalPresentation.md#m-contentplanes-11) · [`_shellPlanes`](UIGrid3D-LocalPresentation.md#m-shellplanes-12) · [`ReleasePlane`](UIGrid3D-LocalPresentation.md#m-releaseplane-28)

<a id="m-releaseplane-28"></a>

### `ReleasePlane`

```csharp
private void ReleasePlane(Dictionary<UILayer, Plane> planes, UILayer layer)
```

`Components/UIGrid3D.Presentation.cs` L278–291

Local names in the expression or body  
[`_context`](UIGrid3D-LocalPresentation.md#m-context-2) · [`_body`](UIGrid3D-LocalPresentation.md#m-body-6) · [`DisposeConfigurations`](UIGrid3D-LocalPresentation.md#m-disposeconfigurations-26) · [`Dispose`](UIGrid3D-LocalPresentation.md#m-dispose-29)

<a id="m-dispose-29"></a>

### `Dispose`

```csharp
internal void Dispose()
```

`Components/UIGrid3D.Presentation.cs` L293–321

Direct throws in source include `AggregateException`.

Local names in the expression or body  
[`_body`](UIGrid3D-LocalPresentation.md#m-body-6) · [`_renderLayers`](UIGrid3D-LocalPresentation.md#m-renderlayers-7) · [`_renderContent`](UIGrid3D-LocalPresentation.md#m-rendercontent-8) · [`_depth`](UIGrid3D-LocalPresentation.md#m-depth-9) · [`_contentPlanes`](UIGrid3D-LocalPresentation.md#m-contentplanes-11) · [`_shellPlanes`](UIGrid3D-LocalPresentation.md#m-shellplanes-12) · [`_disposed`](UIGrid3D-LocalPresentation.md#m-disposed-14) · [`LayersChanged`](UIGrid3D-LocalPresentation.md#m-layerschanged-19) · [`ContentChanged`](UIGrid3D-LocalPresentation.md#m-contentchanged-20) · [`DepthChanged`](UIGrid3D-LocalPresentation.md#m-depthchanged-21) · [`DisposeConfigurations`](UIGrid3D-LocalPresentation.md#m-disposeconfigurations-26)
