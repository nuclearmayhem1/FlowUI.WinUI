# `UIFoldout`

[Index](../Index.md) · [All types](../Glossary.md) · [Place an overlay](../topics/layers.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Components` · class

Button controlling an anchored layer with reversible progress and dismissal settings.

## Declaration

```csharp
public class UIFoldout : Component<UIFoldout, Button>
```

`Components/UIFoldout.cs` L18–214

**Types named in signatures**  
[`BoundsDeclaration`](BoundsDeclaration.md) · [`BoundsDirection`](BoundsDirection.md) · [`Component<TComponent, TNative>`](Component-TComponent-TNative.md) · [`ComponentContext<TNative>`](ComponentContext-TNative.md) · [`FoldoutAnimation`](FoldoutAnimation.md) · [`LayerPresentation`](LayerPresentation.md) · [`UILayer`](UILayer.md) · [`UIProperty<T>`](UIProperty-T.md)

## Members

**Public and protected**  
[`Text`](UIFoldout.md#m-text-1) · [`IsOpen`](UIFoldout.md#m-isopen-2) · [`Animation`](UIFoldout.md#m-animation-3) · [`AnimationDuration`](UIFoldout.md#m-animationduration-4) · [`AnimationEasing`](UIFoldout.md#m-animationeasing-5) · [`AnimationProgress`](UIFoldout.md#m-animationprogress-6) · [`FoldoutDirection`](UIFoldout.md#m-foldoutdirection-7) · [`DismissOnOutsideClick`](UIFoldout.md#m-dismissonoutsideclick-8) · [`DismissOnEscape`](UIFoldout.md#m-dismissonescape-9) · [`OnClick`](UIFoldout.md#m-onclick-10) · [`Content`](UIFoldout.md#m-content-17) · [`FoldoutAnchor`](UIFoldout.md#m-foldoutanchor-18) · [`FoldoutBounds`](UIFoldout.md#m-foldoutbounds-19) · [`UIFoldout`](UIFoldout.md#m-uifoldout-20) · [`Open`](UIFoldout.md#m-open-23) · [`Close`](UIFoldout.md#m-close-24) · [`Configure`](UIFoldout.md#m-configure-27) · [`Connect`](UIFoldout.md#m-connect-28) · [`CreateClone`](UIFoldout.md#m-createclone-30)

**Implementation**  
[`_running`](UIFoldout.md#m-running-11) · [`_clockWrite`](UIFoldout.md#m-clockwrite-12) · [`_connected`](UIFoldout.md#m-connected-13) · [`_resumeOnMount`](UIFoldout.md#m-resumeonmount-14) · [`_lastTick`](UIFoldout.md#m-lasttick-15) · [`PanelLayer`](UIFoldout.md#m-panellayer-16) · [`ProgressChanged`](UIFoldout.md#m-progresschanged-21) · [`SetProgress`](UIFoldout.md#m-setprogress-22) · [`Start`](UIFoldout.md#m-start-25) · [`Tick`](UIFoldout.md#m-tick-26) · [`Present`](UIFoldout.md#m-present-29)

<a id="m-text-1"></a>

### `Text`

```csharp
public UIProperty<string> Text { get; }
```

`Components/UIFoldout.cs` L20

<a id="m-isopen-2"></a>

### `IsOpen`

Logical open state can change before the transition finishes. Use AnimationProgress for the current phase.

```csharp
public UIProperty<bool> IsOpen { get; }
```

`Components/UIFoldout.cs` L21

<a id="m-animation-3"></a>

### `Animation`

```csharp
public UIProperty<FoldoutAnimation> Animation { get; }
```

`Components/UIFoldout.cs` L22

<a id="m-animationduration-4"></a>

### `AnimationDuration`

```csharp
public UIProperty<TimeSpan> AnimationDuration { get; }
```

`Components/UIFoldout.cs` L23

<a id="m-animationeasing-5"></a>

### `AnimationEasing`

```csharp
public UIProperty<Func<double, double>> AnimationEasing { get; }
```

`Components/UIFoldout.cs` L24

<a id="m-animationprogress-6"></a>

### `AnimationProgress`

Inspect progress separately from the desired open state, particularly during reversal.

```csharp
public UIProperty<double> AnimationProgress { get; }
```

`Components/UIFoldout.cs` L25

<a id="m-foldoutdirection-7"></a>

### `FoldoutDirection`

```csharp
public UIProperty<BoundsDirection> FoldoutDirection { get; }
```

`Components/UIFoldout.cs` L26

<a id="m-dismissonoutsideclick-8"></a>

### `DismissOnOutsideClick`

```csharp
public UIProperty<bool> DismissOnOutsideClick { get; }
```

`Components/UIFoldout.cs` L27

<a id="m-dismissonescape-9"></a>

### `DismissOnEscape`

```csharp
public UIProperty<bool> DismissOnEscape { get; }
```

`Components/UIFoldout.cs` L28

<a id="m-onclick-10"></a>

### `OnClick`

```csharp
public Action? OnClick { get; set; }
```

`Components/UIFoldout.cs` L29

<a id="m-content-17"></a>

### `Content`

The layer owns the supplied declaration. Do not simultaneously add it as an ordinary child.

```csharp
public FlowElement Content { get; set; }
```

`Components/UIFoldout.cs` L35

Local names in the expression or body  
[`PanelLayer`](UIFoldout.md#m-panellayer-16)

<a id="m-foldoutanchor-18"></a>

### `FoldoutAnchor`

```csharp
public FlowElement? FoldoutAnchor { get; set; }
```

`Components/UIFoldout.cs` L36

Local names in the expression or body  
[`PanelLayer`](UIFoldout.md#m-panellayer-16)

<a id="m-foldoutbounds-19"></a>

### `FoldoutBounds`

```csharp
public BoundsDeclaration FoldoutBounds { get; set; }
```

`Components/UIFoldout.cs` L37

Local names in the expression or body  
[`PanelLayer`](UIFoldout.md#m-panellayer-16)

<a id="m-uifoldout-20"></a>

### `UIFoldout`

Construction options. Check the defaults and any delegation to another constructor below.

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public UIFoldout(string text = "", FlowElement? content = null, bool isOpen = false, string? name = null) : this(text, isOpen, name)
```

`Components/UIFoldout.cs` L39–47

Local names in the expression or body  
[`Present`](UIFoldout.md#m-present-29)

```csharp
private UIFoldout(string text, bool isOpen, string? name) : base(name)
```

`Components/UIFoldout.cs` L50–66

Local names in the expression or body  
[`Text`](UIFoldout.md#m-text-1) · [`IsOpen`](UIFoldout.md#m-isopen-2) · [`Animation`](UIFoldout.md#m-animation-3) · [`AnimationDuration`](UIFoldout.md#m-animationduration-4) · [`AnimationEasing`](UIFoldout.md#m-animationeasing-5) · [`AnimationProgress`](UIFoldout.md#m-animationprogress-6) · [`FoldoutDirection`](UIFoldout.md#m-foldoutdirection-7) · [`DismissOnOutsideClick`](UIFoldout.md#m-dismissonoutsideclick-8) · [`DismissOnEscape`](UIFoldout.md#m-dismissonescape-9) · [`ProgressChanged`](UIFoldout.md#m-progresschanged-21) · [`Start`](UIFoldout.md#m-start-25)

<a id="m-open-23"></a>

### `Open`

```csharp
public void Open()
```

`Components/UIFoldout.cs` L81–85

Local names in the expression or body  
[`IsOpen`](UIFoldout.md#m-isopen-2) · [`Start`](UIFoldout.md#m-start-25)

<a id="m-close-24"></a>

### `Close`

```csharp
public void Close()
```

`Components/UIFoldout.cs` L87–91

Local names in the expression or body  
[`IsOpen`](UIFoldout.md#m-isopen-2) · [`Start`](UIFoldout.md#m-start-25)

<a id="m-configure-27"></a>

### `Configure`

Component configuration hook. Runs before the connection phase for this native mount.

```csharp
protected override void Configure(ComponentContext<Button> context)
```

`Components/UIFoldout.cs` L114–115

Local names in the expression or body  
[`Content`](UIFoldout.md#m-content-17)

<a id="m-connect-28"></a>

### `Connect`

Connects the current presentation. Track corresponding cleanup when changing this hook.

```csharp
protected override void Connect(ComponentContext<Button> context)
```

`Components/UIFoldout.cs` L117–171

Local names in the expression or body  
[`IsOpen`](UIFoldout.md#m-isopen-2) · [`DismissOnOutsideClick`](UIFoldout.md#m-dismissonoutsideclick-8) · [`DismissOnEscape`](UIFoldout.md#m-dismissonescape-9) · [`OnClick`](UIFoldout.md#m-onclick-10) · [`_running`](UIFoldout.md#m-running-11) · [`_connected`](UIFoldout.md#m-connected-13) · [`_resumeOnMount`](UIFoldout.md#m-resumeonmount-14) · [`PanelLayer`](UIFoldout.md#m-panellayer-16) · [`Content`](UIFoldout.md#m-content-17) · [`Start`](UIFoldout.md#m-start-25) · [`Tick`](UIFoldout.md#m-tick-26)

<a id="m-createclone-30"></a>

### `CreateClone`

Component-specific construction step of logical cloning. Check copied values and captured references.

```csharp
protected override FlowElement CreateClone()
```

`Components/UIFoldout.cs` L202–213

Local names in the expression or body  
[`Animation`](UIFoldout.md#m-animation-3) · [`AnimationDuration`](UIFoldout.md#m-animationduration-4) · [`AnimationEasing`](UIFoldout.md#m-animationeasing-5) · [`AnimationProgress`](UIFoldout.md#m-animationprogress-6) · [`FoldoutDirection`](UIFoldout.md#m-foldoutdirection-7) · [`DismissOnOutsideClick`](UIFoldout.md#m-dismissonoutsideclick-8) · [`DismissOnEscape`](UIFoldout.md#m-dismissonescape-9) · [`OnClick`](UIFoldout.md#m-onclick-10)

<a id="m-running-11"></a>

### `_running`

```csharp
private bool _running, _clockWrite, _connected, _resumeOnMount
```

`Components/UIFoldout.cs` L31

Local names in the expression or body  
[`_clockWrite`](UIFoldout.md#m-clockwrite-12) · [`_connected`](UIFoldout.md#m-connected-13) · [`_resumeOnMount`](UIFoldout.md#m-resumeonmount-14)

<a id="m-clockwrite-12"></a>

### `_clockWrite`

```csharp
private bool _running, _clockWrite, _connected, _resumeOnMount
```

`Components/UIFoldout.cs` L31

Local names in the expression or body  
[`_running`](UIFoldout.md#m-running-11) · [`_connected`](UIFoldout.md#m-connected-13) · [`_resumeOnMount`](UIFoldout.md#m-resumeonmount-14)

<a id="m-connected-13"></a>

### `_connected`

```csharp
private bool _running, _clockWrite, _connected, _resumeOnMount
```

`Components/UIFoldout.cs` L31

Local names in the expression or body  
[`_running`](UIFoldout.md#m-running-11) · [`_clockWrite`](UIFoldout.md#m-clockwrite-12) · [`_resumeOnMount`](UIFoldout.md#m-resumeonmount-14)

<a id="m-resumeonmount-14"></a>

### `_resumeOnMount`

```csharp
private bool _running, _clockWrite, _connected, _resumeOnMount
```

`Components/UIFoldout.cs` L31

Local names in the expression or body  
[`_running`](UIFoldout.md#m-running-11) · [`_clockWrite`](UIFoldout.md#m-clockwrite-12) · [`_connected`](UIFoldout.md#m-connected-13)

<a id="m-lasttick-15"></a>

### `_lastTick`

```csharp
private long _lastTick
```

`Components/UIFoldout.cs` L32

<a id="m-panellayer-16"></a>

### `PanelLayer`

```csharp
private UILayer PanelLayer { get; }
```

`Components/UIFoldout.cs` L33

Expression  `Layers.Single(l => l.PresentationKey == "Foldout")`

<a id="m-progresschanged-21"></a>

### `ProgressChanged`

```csharp
private void ProgressChanged(double value)
```

`Components/UIFoldout.cs` L68–72

Local names in the expression or body  
[`_running`](UIFoldout.md#m-running-11) · [`_clockWrite`](UIFoldout.md#m-clockwrite-12) · [`PanelLayer`](UIFoldout.md#m-panellayer-16)

<a id="m-setprogress-22"></a>

### `SetProgress`

```csharp
private void SetProgress(double value)
```

`Components/UIFoldout.cs` L74–79

Local names in the expression or body  
[`AnimationProgress`](UIFoldout.md#m-animationprogress-6) · [`_clockWrite`](UIFoldout.md#m-clockwrite-12)

<a id="m-start-25"></a>

### `Start`

```csharp
private void Start()
```

`Components/UIFoldout.cs` L93–98

Local names in the expression or body  
[`IsOpen`](UIFoldout.md#m-isopen-2) · [`Animation`](UIFoldout.md#m-animation-3) · [`AnimationDuration`](UIFoldout.md#m-animationduration-4) · [`_running`](UIFoldout.md#m-running-11) · [`_connected`](UIFoldout.md#m-connected-13) · [`_lastTick`](UIFoldout.md#m-lasttick-15) · [`SetProgress`](UIFoldout.md#m-setprogress-22)

<a id="m-tick-26"></a>

### `Tick`

```csharp
private void Tick()
```

`Components/UIFoldout.cs` L100–112

Local names in the expression or body  
[`IsOpen`](UIFoldout.md#m-isopen-2) · [`Animation`](UIFoldout.md#m-animation-3) · [`AnimationDuration`](UIFoldout.md#m-animationduration-4) · [`AnimationProgress`](UIFoldout.md#m-animationprogress-6) · [`_running`](UIFoldout.md#m-running-11) · [`_lastTick`](UIFoldout.md#m-lasttick-15) · [`SetProgress`](UIFoldout.md#m-setprogress-22)

<a id="m-present-29"></a>

### `Present`

```csharp
private LayerPresentation Present(Windows.Foundation.Size size)
```

`Components/UIFoldout.cs` L173–200

Local names in the expression or body  
[`Animation`](UIFoldout.md#m-animation-3) · [`AnimationEasing`](UIFoldout.md#m-animationeasing-5) · [`AnimationProgress`](UIFoldout.md#m-animationprogress-6) · [`FoldoutDirection`](UIFoldout.md#m-foldoutdirection-7)
