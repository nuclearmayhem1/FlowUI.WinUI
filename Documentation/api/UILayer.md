# `UILayer`

[Index](../Index.md) · [All types](../Glossary.md) · [Place an overlay](../topics/layers.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Components` · class

Owner-relative overlay declaration. Its content is independently owned and mounted.

## Declaration

```csharp
public sealed class UILayer
```

`Components/UILayer.cs` L12–171

**Types named in signatures**  
[`Anchor`](Anchor.md) · [`BoundsDeclaration`](BoundsDeclaration.md) · [`LayerPresentation`](LayerPresentation.md) · [`UIState<T>`](UIState-T.md)

## Members

**Public and protected**  
[`MaximumZIndex`](UILayer.md#m-maximumzindex-7) · [`Owner`](UILayer.md#m-owner-14) · [`UILayer`](UILayer.md#m-uilayer-17) · [`Content`](UILayer.md#m-content-18) · [`Anchor`](UILayer.md#m-anchor-20) · [`LayoutBounds`](UILayer.md#m-layoutbounds-21) · [`WithBounds`](UILayer.md#m-withbounds-22) · [`IsVisible`](UILayer.md#m-isvisible-23) · [`ZIndex`](UILayer.md#m-zindex-24) · [`Native`](UILayer.md#m-native-25)

**Implementation**  
[`ConfigureOwnerSurface`](UILayer.md#m-configureownersurface-1) · [`LocalHost`](UILayer.md#m-localhost-2) · [`OwnerManagedPresentation`](UILayer.md#m-ownermanagedpresentation-3) · [`Inline`](UILayer.md#m-inline-4) · [`PresentationKey`](UILayer.md#m-presentationkey-5) · [`Presentation`](UILayer.md#m-presentation-6) · [`_content`](UILayer.md#m-content-8) · [`_anchor`](UILayer.md#m-anchor-9) · [`_layout`](UILayer.md#m-layout-10) · [`_visible`](UILayer.md#m-visible-11) · [`_zIndex`](UILayer.md#m-zindex-12) · [`_nativeConfigurations`](UILayer.md#m-nativeconfigurations-13) · [`Changed`](UILayer.md#m-changed-15) · [`NativeConfigurations`](UILayer.md#m-nativeconfigurations-16) · [`CommitContent`](UILayer.md#m-commitcontent-19) · [`VerifyMutation`](UILayer.md#m-verifymutation-26) · [`Set`](UILayer.md#m-set-27) · [`CloneLayer`](UILayer.md#m-clonelayer-28)

<a id="m-maximumzindex-7"></a>

### `MaximumZIndex`

```csharp
public const int MaximumZIndex = int.MaxValue - 2000
```

`Components/UILayer.cs` L23

<a id="m-owner-14"></a>

### `Owner`

```csharp
public FlowElement? Owner { get; internal set; }
```

`Components/UILayer.cs` L33

<a id="m-uilayer-17"></a>

### `UILayer`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public UILayer(FlowElement content)
```

`Components/UILayer.cs` L37–42

Local names in the expression or body  
[`_content`](UILayer.md#m-content-8)

<a id="m-content-18"></a>

### `Content`

The layer owns exactly one root, even while detached from its owner.

```csharp
public FlowElement Content { get; set; }
```

`Components/UILayer.cs` L45–74

Direct throws in source include `LogicalContractException`.

Local names in the expression or body  
[`OwnerManagedPresentation`](UILayer.md#m-ownermanagedpresentation-3) · [`_content`](UILayer.md#m-content-8) · [`Owner`](UILayer.md#m-owner-14) · [`VerifyMutation`](UILayer.md#m-verifymutation-26)

<a id="m-anchor-20"></a>

### `Anchor`

Keep the selected logical anchor available in the same intended window presentation.

Live reference in the owning window. Null references its root composition.

```csharp
public FlowElement? Anchor { get; set; }
```

`Components/UILayer.cs` L79–87

Local names in the expression or body  
[`_anchor`](UILayer.md#m-anchor-9) · [`Set`](UILayer.md#m-set-27)

<a id="m-layoutbounds-21"></a>

### `LayoutBounds`

Uses the universal geometry algebra, relative to Anchor.Bounds; defaults to Fill.

```csharp
public BoundsDeclaration LayoutBounds { get; set; }
```

`Components/UILayer.cs` L90–94

Local names in the expression or body  
[`_layout`](UILayer.md#m-layout-10) · [`Set`](UILayer.md#m-set-27)

<a id="m-withbounds-22"></a>

### `WithBounds`

```csharp
public UILayer WithBounds(BoundsDeclaration bounds)
```

`Components/UILayer.cs` L96–100

Local names in the expression or body  
[`LayoutBounds`](UILayer.md#m-layoutbounds-21)

<a id="m-isvisible-23"></a>

### `IsVisible`

Hiding a layer retains its native and logical subroot.

```csharp
public bool IsVisible { get; set; }
```

`Components/UILayer.cs` L103–107

Local names in the expression or body  
[`_visible`](UILayer.md#m-visible-11) · [`Set`](UILayer.md#m-set-27)

<a id="m-zindex-24"></a>

### `ZIndex`

Set overlay order within the supported range and avoid depending on unrelated native child indices.

Higher values appear above lower values. Equal values follow registration order.

```csharp
public int ZIndex { get; set; }
```

`Components/UILayer.cs` L110–119

Direct throws in source include `ArgumentOutOfRangeException`.

Local names in the expression or body  
[`MaximumZIndex`](UILayer.md#m-maximumzindex-7) · [`_zIndex`](UILayer.md#m-zindex-12) · [`Set`](UILayer.md#m-set-27)

<a id="m-native-25"></a>

### `Native`

Registers native configuration while retaining the fluent logical receiver. Keep callbacks safe to repeat.

```csharp
public UILayer Native(Action<Panel> configure)
```

`Components/UILayer.cs` L123–131

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_nativeConfigurations`](UILayer.md#m-nativeconfigurations-13) · [`Owner`](UILayer.md#m-owner-14) · [`VerifyMutation`](UILayer.md#m-verifymutation-26)

<a id="m-configureownersurface-1"></a>

### `ConfigureOwnerSurface`

```csharp
internal Action<FlowElement, Panel>? ConfigureOwnerSurface { get; init; }
```

`Components/UILayer.cs` L14

<a id="m-localhost-2"></a>

### `LocalHost`

```csharp
internal Func<Microsoft.UI.Xaml.FrameworkElement, Panel?>? LocalHost { get; init; }
```

`Components/UILayer.cs` L15

<a id="m-ownermanagedpresentation-3"></a>

### `OwnerManagedPresentation`

```csharp
internal bool OwnerManagedPresentation { get; init; }
```

`Components/UILayer.cs` L18

<a id="m-inline-4"></a>

### `Inline`

```csharp
internal bool Inline { get; set; }
```

`Components/UILayer.cs` L19

<a id="m-presentationkey-5"></a>

### `PresentationKey`

```csharp
internal string? PresentationKey { get; init; }
```

`Components/UILayer.cs` L20

<a id="m-presentation-6"></a>

### `Presentation`

```csharp
internal Func<FlowElement, Windows.Foundation.Size, LayerPresentation>? Presentation { get; init; }
```

`Components/UILayer.cs` L21

<a id="m-content-8"></a>

### `_content`

```csharp
private FlowElement _content
```

`Components/UILayer.cs` L25

<a id="m-anchor-9"></a>

### `_anchor`

```csharp
private readonly UIState<FlowElement?> _anchor
```

`Components/UILayer.cs` L26

<a id="m-layout-10"></a>

### `_layout`

```csharp
private readonly UIState<BoundsDeclaration> _layout
```

`Components/UILayer.cs` L27–28

<a id="m-visible-11"></a>

### `_visible`

```csharp
private readonly UIState<bool> _visible
```

`Components/UILayer.cs` L29

<a id="m-zindex-12"></a>

### `_zIndex`

```csharp
private readonly UIState<int> _zIndex
```

`Components/UILayer.cs` L30

<a id="m-nativeconfigurations-13"></a>

### `_nativeConfigurations`

```csharp
private readonly List<Action<Panel>> _nativeConfigurations
```

`Components/UILayer.cs` L31

<a id="m-changed-15"></a>

### `Changed`

```csharp
internal event Action? Changed
```

`Components/UILayer.cs` L34

<a id="m-nativeconfigurations-16"></a>

### `NativeConfigurations`

```csharp
internal IReadOnlyList<Action<Panel>> NativeConfigurations { get; }
```

`Components/UILayer.cs` L35

Local names in the expression or body  
[`_nativeConfigurations`](UILayer.md#m-nativeconfigurations-13)

Expression  `_nativeConfigurations`

<a id="m-commitcontent-19"></a>

### `CommitContent`

```csharp
internal void CommitContent(FlowElement content)
```

`Components/UILayer.cs` L76

Local names in the expression or body  
[`_content`](UILayer.md#m-content-8)

<a id="m-verifymutation-26"></a>

### `VerifyMutation`

```csharp
private void VerifyMutation()
```

`Components/UILayer.cs` L133–141

Local names in the expression or body  
[`_content`](UILayer.md#m-content-8) · [`Owner`](UILayer.md#m-owner-14)

<a id="m-set-27"></a>

### `Set`

```csharp
private void Set<T>(UIState<T> state, T value)
```

`Components/UILayer.cs` L143–151

Local names in the expression or body  
[`_content`](UILayer.md#m-content-8) · [`Owner`](UILayer.md#m-owner-14) · [`Changed`](UILayer.md#m-changed-15)

<a id="m-clonelayer-28"></a>

### `CloneLayer`

```csharp
internal UILayer CloneLayer()
```

`Components/UILayer.cs` L153–170

Local names in the expression or body  
[`ConfigureOwnerSurface`](UILayer.md#m-configureownersurface-1) · [`LocalHost`](UILayer.md#m-localhost-2) · [`OwnerManagedPresentation`](UILayer.md#m-ownermanagedpresentation-3) · [`Inline`](UILayer.md#m-inline-4) · [`PresentationKey`](UILayer.md#m-presentationkey-5) · [`Presentation`](UILayer.md#m-presentation-6) · [`_content`](UILayer.md#m-content-8) · [`_nativeConfigurations`](UILayer.md#m-nativeconfigurations-13) · [`UILayer`](UILayer.md#m-uilayer-17) · [`Anchor`](UILayer.md#m-anchor-20) · [`LayoutBounds`](UILayer.md#m-layoutbounds-21) · [`IsVisible`](UILayer.md#m-isvisible-23) · [`ZIndex`](UILayer.md#m-zindex-24)
