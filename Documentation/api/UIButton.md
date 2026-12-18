# `UIButton`

[Index](../Index.md) · [All types](../Glossary.md) · [Update state and commit input](../topics/state.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Components` · class

Invokes an Action from a native Button. Change the label through Text.Value.

## Declaration

```csharp
public class UIButton : Component<UIButton, Button>
```

`Components/UIButton.cs` L8–36

**Types named in signatures**  
[`Component<TComponent, TNative>`](Component-TComponent-TNative.md) · [`ComponentContext<TNative>`](ComponentContext-TNative.md) · [`UIElement`](UIElement.md) · [`UIProperty<T>`](UIProperty-T.md)

## Members

**Public and protected**  
[`Text`](UIButton.md#m-text-1) · [`OnClick`](UIButton.md#m-onclick-2) · [`UIButton`](UIButton.md#m-uibutton-3) · [`Configure`](UIButton.md#m-configure-4) · [`Connect`](UIButton.md#m-connect-5) · [`CreateClone`](UIButton.md#m-createclone-6)

<a id="m-text-1"></a>

### `Text`

```csharp
public UIProperty<string> Text { get; }
```

`Components/UIButton.cs` L10

<a id="m-onclick-2"></a>

### `OnClick`

```csharp
public Action? OnClick { get; set; }
```

`Components/UIButton.cs` L12

<a id="m-uibutton-3"></a>

### `UIButton`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public UIButton(string text = "", Action? onClick = null, string? name = null) : base(name)
```

`Components/UIButton.cs` L14–18

Local names in the expression or body  
[`Text`](UIButton.md#m-text-1) · [`OnClick`](UIButton.md#m-onclick-2)

<a id="m-configure-4"></a>

### `Configure`

Component configuration hook. Runs before the connection phase for this native mount.

```csharp
protected override void Configure(ComponentContext<Button> context)
```

`Components/UIButton.cs` L20–23

Local names in the expression or body  
[`Text`](UIButton.md#m-text-1)

<a id="m-connect-5"></a>

### `Connect`

Connects the current presentation. Track corresponding cleanup when changing this hook.

```csharp
protected override void Connect(ComponentContext<Button> context)
```

`Components/UIButton.cs` L25–32

Local names in the expression or body  
[`OnClick`](UIButton.md#m-onclick-2)

<a id="m-createclone-6"></a>

### `CreateClone`

Component-specific construction step of logical cloning. Check copied values and captured references.

```csharp
protected override FlowUI.WinUI.Core.UIElement CreateClone()
```

`Components/UIButton.cs` L34–35

Local names in the expression or body  
[`Text`](UIButton.md#m-text-1) · [`OnClick`](UIButton.md#m-onclick-2) · [`UIButton`](UIButton.md#m-uibutton-3)
