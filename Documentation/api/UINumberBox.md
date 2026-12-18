# `UINumberBox`

[Index](../Index.md) · [All types](../Glossary.md) · [Update state and commit input](../topics/state.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Components` · class

A double input with range, steps, change and commitment callbacks.

## Declaration

```csharp
public class UINumberBox : Component<UINumberBox, NumberBox>
```

`Components/UINumberBox.cs` L10–81

**Types named in signatures**  
[`Component<TComponent, TNative>`](Component-TComponent-TNative.md) · [`ComponentContext<TNative>`](ComponentContext-TNative.md) · [`UIElement`](UIElement.md) · [`UIProperty<T>`](UIProperty-T.md)

## Members

**Public and protected**  
[`Value`](UINumberBox.md#m-value-1) · [`Minimum`](UINumberBox.md#m-minimum-2) · [`Maximum`](UINumberBox.md#m-maximum-3) · [`SmallChange`](UINumberBox.md#m-smallchange-4) · [`LargeChange`](UINumberBox.md#m-largechange-5) · [`CanEdit`](UINumberBox.md#m-canedit-6) · [`PlaceholderText`](UINumberBox.md#m-placeholdertext-7) · [`OnValueChanged`](UINumberBox.md#m-onvaluechanged-8) · [`OnValueCommitted`](UINumberBox.md#m-onvaluecommitted-9) · [`UINumberBox`](UINumberBox.md#m-uinumberbox-10) · [`Create`](UINumberBox.md#m-create-11) · [`Configure`](UINumberBox.md#m-configure-12) · [`Connect`](UINumberBox.md#m-connect-13) · [`CreateClone`](UINumberBox.md#m-createclone-14)

<a id="m-value-1"></a>

### `Value`

```csharp
public UIProperty<double> Value { get; }
```

`Components/UINumberBox.cs` L12

<a id="m-minimum-2"></a>

### `Minimum`

```csharp
public UIProperty<double> Minimum { get; }
```

`Components/UINumberBox.cs` L13

<a id="m-maximum-3"></a>

### `Maximum`

```csharp
public UIProperty<double> Maximum { get; }
```

`Components/UINumberBox.cs` L14

<a id="m-smallchange-4"></a>

### `SmallChange`

```csharp
public UIProperty<double> SmallChange { get; }
```

`Components/UINumberBox.cs` L15

<a id="m-largechange-5"></a>

### `LargeChange`

```csharp
public UIProperty<double> LargeChange { get; }
```

`Components/UINumberBox.cs` L16

<a id="m-canedit-6"></a>

### `CanEdit`

```csharp
public UIProperty<bool> CanEdit { get; }
```

`Components/UINumberBox.cs` L17

<a id="m-placeholdertext-7"></a>

### `PlaceholderText`

```csharp
public UIProperty<string> PlaceholderText { get; }
```

`Components/UINumberBox.cs` L18

<a id="m-onvaluechanged-8"></a>

### `OnValueChanged`

```csharp
public Action<double>? OnValueChanged { get; set; }
```

`Components/UINumberBox.cs` L19

<a id="m-onvaluecommitted-9"></a>

### `OnValueCommitted`

Use this boundary for accepted numeric input. Compare OnValueChanged when subsequent draft or intermediate behavior matters.

```csharp
public Action<double>? OnValueCommitted { get; set; }
```

`Components/UINumberBox.cs` L20

<a id="m-uinumberbox-10"></a>

### `UINumberBox`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public UINumberBox(double value = 0, string? name = null) : base(name)
```

`Components/UINumberBox.cs` L22–31

Local names in the expression or body  
[`Value`](UINumberBox.md#m-value-1) · [`Minimum`](UINumberBox.md#m-minimum-2) · [`Maximum`](UINumberBox.md#m-maximum-3) · [`SmallChange`](UINumberBox.md#m-smallchange-4) · [`LargeChange`](UINumberBox.md#m-largechange-5) · [`CanEdit`](UINumberBox.md#m-canedit-6) · [`PlaceholderText`](UINumberBox.md#m-placeholdertext-7)

<a id="m-create-11"></a>

### `Create`

Creates or supplies the native representation for this mount.

```csharp
protected override NumberBox Create()
```

`Components/UINumberBox.cs` L32–36

<a id="m-configure-12"></a>

### `Configure`

Component configuration hook. Runs before the connection phase for this native mount.

```csharp
protected override void Configure(ComponentContext<NumberBox> context)
```

`Components/UINumberBox.cs` L37–51

Local names in the expression or body  
[`Value`](UINumberBox.md#m-value-1) · [`Minimum`](UINumberBox.md#m-minimum-2) · [`Maximum`](UINumberBox.md#m-maximum-3) · [`SmallChange`](UINumberBox.md#m-smallchange-4) · [`LargeChange`](UINumberBox.md#m-largechange-5) · [`CanEdit`](UINumberBox.md#m-canedit-6) · [`PlaceholderText`](UINumberBox.md#m-placeholdertext-7)

<a id="m-connect-13"></a>

### `Connect`

Connects the current presentation. Track corresponding cleanup when changing this hook.

```csharp
protected override void Connect(ComponentContext<NumberBox> context)
```

`Components/UINumberBox.cs` L52–70

Local names in the expression or body  
[`Value`](UINumberBox.md#m-value-1) · [`Minimum`](UINumberBox.md#m-minimum-2) · [`Maximum`](UINumberBox.md#m-maximum-3) · [`CanEdit`](UINumberBox.md#m-canedit-6) · [`OnValueChanged`](UINumberBox.md#m-onvaluechanged-8) · [`OnValueCommitted`](UINumberBox.md#m-onvaluecommitted-9)

<a id="m-createclone-14"></a>

### `CreateClone`

Component-specific construction step of logical cloning. Check copied values and captured references.

```csharp
protected override UIElement CreateClone()
```

`Components/UINumberBox.cs` L71–80

Local names in the expression or body  
[`Value`](UINumberBox.md#m-value-1) · [`Minimum`](UINumberBox.md#m-minimum-2) · [`Maximum`](UINumberBox.md#m-maximum-3) · [`SmallChange`](UINumberBox.md#m-smallchange-4) · [`LargeChange`](UINumberBox.md#m-largechange-5) · [`CanEdit`](UINumberBox.md#m-canedit-6) · [`PlaceholderText`](UINumberBox.md#m-placeholdertext-7) · [`OnValueChanged`](UINumberBox.md#m-onvaluechanged-8) · [`OnValueCommitted`](UINumberBox.md#m-onvaluecommitted-9) · [`UINumberBox`](UINumberBox.md#m-uinumberbox-10)
