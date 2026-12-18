# `UIToggle`

[Index](../Index.md) · [All types](../Glossary.md) · [Update state and commit input](../topics/state.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Components` · class

Logical on/off state and callbacks for transitions reported through SetFromUI.

## Declaration

```csharp
public class UIToggle : Component<UIToggle, ToggleSwitch>
```

`Components/UIToggle.cs` L8–67

**Types named in signatures**  
[`Component<TComponent, TNative>`](Component-TComponent-TNative.md) · [`ComponentContext<TNative>`](ComponentContext-TNative.md) · [`UIElement`](UIElement.md) · [`UIProperty<T>`](UIProperty-T.md)

## Members

**Public and protected**  
[`IsOn`](UIToggle.md#m-ison-1) · [`OnToggled`](UIToggle.md#m-ontoggled-2) · [`OnToggledOn`](UIToggle.md#m-ontoggledon-3) · [`OnToggledOff`](UIToggle.md#m-ontoggledoff-4) · [`UIToggle`](UIToggle.md#m-uitoggle-5) · [`SetFromUI`](UIToggle.md#m-setfromui-6) · [`Configure`](UIToggle.md#m-configure-7) · [`Connect`](UIToggle.md#m-connect-8) · [`CreateClone`](UIToggle.md#m-createclone-9)

<a id="m-ison-1"></a>

### `IsOn`

```csharp
public UIProperty<bool> IsOn { get; }
```

`Components/UIToggle.cs` L10

<a id="m-ontoggled-2"></a>

### `OnToggled`

Runs after a changed SetFromUI value and before the corresponding on or off callback.

```csharp
public Action<bool>? OnToggled { get; set; }
```

`Components/UIToggle.cs` L12

<a id="m-ontoggledon-3"></a>

### `OnToggledOn`

```csharp
public Action? OnToggledOn { get; set; }
```

`Components/UIToggle.cs` L13

<a id="m-ontoggledoff-4"></a>

### `OnToggledOff`

```csharp
public Action? OnToggledOff { get; set; }
```

`Components/UIToggle.cs` L14

<a id="m-uitoggle-5"></a>

### `UIToggle`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public UIToggle( bool isOn = false, Action<bool>? onToggled = null, Action? onToggledOn = null, Action? onToggledOff = null, string? name = null) : base(name)
```

`Components/UIToggle.cs` L16–28

Local names in the expression or body  
[`IsOn`](UIToggle.md#m-ison-1) · [`OnToggled`](UIToggle.md#m-ontoggled-2) · [`OnToggledOn`](UIToggle.md#m-ontoggledon-3) · [`OnToggledOff`](UIToggle.md#m-ontoggledoff-4)

<a id="m-setfromui-6"></a>

### `SetFromUI`

```csharp
public void SetFromUI(bool value)
```

`Components/UIToggle.cs` L30–42

Local names in the expression or body  
[`IsOn`](UIToggle.md#m-ison-1) · [`OnToggled`](UIToggle.md#m-ontoggled-2) · [`OnToggledOn`](UIToggle.md#m-ontoggledon-3) · [`OnToggledOff`](UIToggle.md#m-ontoggledoff-4)

<a id="m-configure-7"></a>

### `Configure`

Component configuration hook. Runs before the connection phase for this native mount.

```csharp
protected override void Configure(ComponentContext<ToggleSwitch> context)
```

`Components/UIToggle.cs` L44–47

Local names in the expression or body  
[`IsOn`](UIToggle.md#m-ison-1)

<a id="m-connect-8"></a>

### `Connect`

Connects the current presentation. Track corresponding cleanup when changing this hook.

```csharp
protected override void Connect(ComponentContext<ToggleSwitch> context)
```

`Components/UIToggle.cs` L49–57

Local names in the expression or body  
[`IsOn`](UIToggle.md#m-ison-1) · [`SetFromUI`](UIToggle.md#m-setfromui-6)

<a id="m-createclone-9"></a>

### `CreateClone`

Component-specific construction step of logical cloning. Check copied values and captured references.

```csharp
protected override FlowUI.WinUI.Core.UIElement CreateClone()
```

`Components/UIToggle.cs` L59–66

Local names in the expression or body  
[`IsOn`](UIToggle.md#m-ison-1) · [`OnToggled`](UIToggle.md#m-ontoggled-2) · [`OnToggledOn`](UIToggle.md#m-ontoggledon-3) · [`OnToggledOff`](UIToggle.md#m-ontoggledoff-4)
