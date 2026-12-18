# `UISlider`

[Index](../Index.md) · [All types](../Glossary.md) · [Update state and commit input](../topics/state.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Components` · class

A bounded double input with separate edit and commit paths and optional release commitment.

## Declaration

```csharp
public class UISlider : Component<UISlider, Slider>
```

`Components/UISlider.cs` L8–122

**Types named in signatures**  
[`Component<TComponent, TNative>`](Component-TComponent-TNative.md) · [`ComponentContext<TNative>`](ComponentContext-TNative.md) · [`UIElement`](UIElement.md) · [`UIProperty<T>`](UIProperty-T.md)

## Members

**Public and protected**  
[`Value`](UISlider.md#m-value-1) · [`Minimum`](UISlider.md#m-minimum-2) · [`Maximum`](UISlider.md#m-maximum-3) · [`CommitOnRelease`](UISlider.md#m-commitonrelease-4) · [`OnValueCommitted`](UISlider.md#m-onvaluecommitted-5) · [`OnEdited`](UISlider.md#m-onedited-6) · [`UISlider`](UISlider.md#m-uislider-7) · [`SetFromUI`](UISlider.md#m-setfromui-8) · [`Create`](UISlider.md#m-create-9) · [`Configure`](UISlider.md#m-configure-10) · [`Connect`](UISlider.md#m-connect-11) · [`CreateClone`](UISlider.md#m-createclone-12)

<a id="m-value-1"></a>

### `Value`

```csharp
public UIProperty<double> Value { get; }
```

`Components/UISlider.cs` L10

<a id="m-minimum-2"></a>

### `Minimum`

```csharp
public UIProperty<double> Minimum { get; }
```

`Components/UISlider.cs` L11

<a id="m-maximum-3"></a>

### `Maximum`

```csharp
public UIProperty<double> Maximum { get; }
```

`Components/UISlider.cs` L12

<a id="m-commitonrelease-4"></a>

### `CommitOnRelease`

Choose between intermediate value commitment and a final release action.

```csharp
public UIProperty<bool> CommitOnRelease { get; }
```

`Components/UISlider.cs` L14

<a id="m-onvaluecommitted-5"></a>

### `OnValueCommitted`

```csharp
public Action<double>? OnValueCommitted { get; set; }
```

`Components/UISlider.cs` L15

<a id="m-onedited-6"></a>

### `OnEdited`

```csharp
public Action<double>? OnEdited { get; set; }
```

`Components/UISlider.cs` L17

<a id="m-uislider-7"></a>

### `UISlider`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public UISlider( double value = 0, double minimum = 0, double maximum = 100, Action<double>? onEdited = null, string? name = null) : base(name)
```

`Components/UISlider.cs` L19–42

Direct throws in source include `ArgumentException`.

Local names in the expression or body  
[`Value`](UISlider.md#m-value-1) · [`Minimum`](UISlider.md#m-minimum-2) · [`Maximum`](UISlider.md#m-maximum-3) · [`CommitOnRelease`](UISlider.md#m-commitonrelease-4) · [`OnEdited`](UISlider.md#m-onedited-6)

<a id="m-setfromui-8"></a>

### `SetFromUI`

```csharp
public void SetFromUI(double value)
```

`Components/UISlider.cs` L44–54

Local names in the expression or body  
[`Value`](UISlider.md#m-value-1) · [`Minimum`](UISlider.md#m-minimum-2) · [`Maximum`](UISlider.md#m-maximum-3) · [`CommitOnRelease`](UISlider.md#m-commitonrelease-4) · [`OnValueCommitted`](UISlider.md#m-onvaluecommitted-5) · [`OnEdited`](UISlider.md#m-onedited-6)

<a id="m-create-9"></a>

### `Create`

Creates or supplies the native representation for this mount.

```csharp
protected override Slider Create()
```

`Components/UISlider.cs` L56–62

Local names in the expression or body  
[`Value`](UISlider.md#m-value-1) · [`Minimum`](UISlider.md#m-minimum-2) · [`Maximum`](UISlider.md#m-maximum-3)

<a id="m-configure-10"></a>

### `Configure`

Component configuration hook. Runs before the connection phase for this native mount.

```csharp
protected override void Configure(ComponentContext<Slider> context)
```

`Components/UISlider.cs` L64–76

Local names in the expression or body  
[`Value`](UISlider.md#m-value-1) · [`Minimum`](UISlider.md#m-minimum-2) · [`Maximum`](UISlider.md#m-maximum-3)

<a id="m-connect-11"></a>

### `Connect`

Connects the current presentation. Track corresponding cleanup when changing this hook.

```csharp
protected override void Connect(ComponentContext<Slider> context)
```

`Components/UISlider.cs` L78–110

Local names in the expression or body  
[`Value`](UISlider.md#m-value-1) · [`CommitOnRelease`](UISlider.md#m-commitonrelease-4) · [`OnValueCommitted`](UISlider.md#m-onvaluecommitted-5) · [`SetFromUI`](UISlider.md#m-setfromui-8)

<a id="m-createclone-12"></a>

### `CreateClone`

Component-specific construction step of logical cloning. Check copied values and captured references.

```csharp
protected override UIElement CreateClone()
```

`Components/UISlider.cs` L112–121

Local names in the expression or body  
[`Value`](UISlider.md#m-value-1) · [`CommitOnRelease`](UISlider.md#m-commitonrelease-4) · [`OnValueCommitted`](UISlider.md#m-onvaluecommitted-5) · [`OnEdited`](UISlider.md#m-onedited-6)
