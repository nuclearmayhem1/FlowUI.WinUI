# `UITextBox`

[Index](../Index.md) · [All types](../Glossary.md) · [Update state and commit input](../topics/state.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Components` · class

Text draft, constraints, changed and committed events. Escape can restore the baseline.

## Declaration

```csharp
public class UITextBox : Component<UITextBox, TextBox>
```

`Components/UITextBox.cs` L9–77

**Types named in signatures**  
[`Component<TComponent, TNative>`](Component-TComponent-TNative.md) · [`ComponentContext<TNative>`](ComponentContext-TNative.md) · [`UIElement`](UIElement.md) · [`UIProperty<T>`](UIProperty-T.md)

## Members

**Public and protected**  
[`Text`](UITextBox.md#m-text-1) · [`PlaceholderText`](UITextBox.md#m-placeholdertext-2) · [`CanEdit`](UITextBox.md#m-canedit-3) · [`AcceptsReturn`](UITextBox.md#m-acceptsreturn-4) · [`MaxLength`](UITextBox.md#m-maxlength-5) · [`OnTextChanged`](UITextBox.md#m-ontextchanged-6) · [`OnTextCommitted`](UITextBox.md#m-ontextcommitted-7) · [`UITextBox`](UITextBox.md#m-uitextbox-10) · [`Configure`](UITextBox.md#m-configure-12) · [`Connect`](UITextBox.md#m-connect-13) · [`CreateClone`](UITextBox.md#m-createclone-14)

**Implementation**  
[`_baseline`](UITextBox.md#m-baseline-8) · [`_editing`](UITextBox.md#m-editing-9) · [`SetCommitBaseline`](UITextBox.md#m-setcommitbaseline-11)

<a id="m-text-1"></a>

### `Text`

```csharp
public UIProperty<string> Text { get; }
```

`Components/UITextBox.cs` L11

<a id="m-placeholdertext-2"></a>

### `PlaceholderText`

```csharp
public UIProperty<string> PlaceholderText { get; }
```

`Components/UITextBox.cs` L12

<a id="m-canedit-3"></a>

### `CanEdit`

```csharp
public UIProperty<bool> CanEdit { get; }
```

`Components/UITextBox.cs` L13

<a id="m-acceptsreturn-4"></a>

### `AcceptsReturn`

```csharp
public UIProperty<bool> AcceptsReturn { get; }
```

`Components/UITextBox.cs` L14

<a id="m-maxlength-5"></a>

### `MaxLength`

```csharp
public UIProperty<int> MaxLength { get; }
```

`Components/UITextBox.cs` L15

<a id="m-ontextchanged-6"></a>

### `OnTextChanged`

Use for preview or validation. A draft can still be cancelled before commitment.

```csharp
public Action<string>? OnTextChanged { get; set; }
```

`Components/UITextBox.cs` L16

<a id="m-ontextcommitted-7"></a>

### `OnTextCommitted`

Use a changed baseline for durable actions. Test focus loss, Enter and Escape separately.

```csharp
public Action<string>? OnTextCommitted { get; set; }
```

`Components/UITextBox.cs` L17

<a id="m-uitextbox-10"></a>

### `UITextBox`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public UITextBox(string text = "", string? name = null) : base(name)
```

`Components/UITextBox.cs` L21–30

Local names in the expression or body  
[`Text`](UITextBox.md#m-text-1) · [`PlaceholderText`](UITextBox.md#m-placeholdertext-2) · [`CanEdit`](UITextBox.md#m-canedit-3) · [`AcceptsReturn`](UITextBox.md#m-acceptsreturn-4) · [`MaxLength`](UITextBox.md#m-maxlength-5) · [`_baseline`](UITextBox.md#m-baseline-8) · [`_editing`](UITextBox.md#m-editing-9)

<a id="m-configure-12"></a>

### `Configure`

Component configuration hook. Runs before the connection phase for this native mount.

```csharp
protected override void Configure(ComponentContext<TextBox> context)
```

`Components/UITextBox.cs` L34–41

Local names in the expression or body  
[`Text`](UITextBox.md#m-text-1) · [`PlaceholderText`](UITextBox.md#m-placeholdertext-2) · [`CanEdit`](UITextBox.md#m-canedit-3) · [`AcceptsReturn`](UITextBox.md#m-acceptsreturn-4) · [`MaxLength`](UITextBox.md#m-maxlength-5)

<a id="m-connect-13"></a>

### `Connect`

Connects the current presentation. Track corresponding cleanup when changing this hook.

```csharp
protected override void Connect(ComponentContext<TextBox> context)
```

`Components/UITextBox.cs` L42–70

Local names in the expression or body  
[`Text`](UITextBox.md#m-text-1) · [`CanEdit`](UITextBox.md#m-canedit-3) · [`AcceptsReturn`](UITextBox.md#m-acceptsreturn-4) · [`OnTextChanged`](UITextBox.md#m-ontextchanged-6) · [`OnTextCommitted`](UITextBox.md#m-ontextcommitted-7) · [`_baseline`](UITextBox.md#m-baseline-8) · [`_editing`](UITextBox.md#m-editing-9)

<a id="m-createclone-14"></a>

### `CreateClone`

Component-specific construction step of logical cloning. Check copied values and captured references.

```csharp
protected override UIElement CreateClone()
```

`Components/UITextBox.cs` L71–76

Local names in the expression or body  
[`PlaceholderText`](UITextBox.md#m-placeholdertext-2) · [`CanEdit`](UITextBox.md#m-canedit-3) · [`AcceptsReturn`](UITextBox.md#m-acceptsreturn-4) · [`MaxLength`](UITextBox.md#m-maxlength-5) · [`OnTextChanged`](UITextBox.md#m-ontextchanged-6) · [`OnTextCommitted`](UITextBox.md#m-ontextcommitted-7)

<a id="m-baseline-8"></a>

### `_baseline`

```csharp
private string _baseline
```

`Components/UITextBox.cs` L18

<a id="m-editing-9"></a>

### `_editing`

```csharp
private bool _editing
```

`Components/UITextBox.cs` L19

<a id="m-setcommitbaseline-11"></a>

### `SetCommitBaseline`

```csharp
internal void SetCommitBaseline(string text)
```

`Components/UITextBox.cs` L32

Local names in the expression or body  
[`_baseline`](UITextBox.md#m-baseline-8)
