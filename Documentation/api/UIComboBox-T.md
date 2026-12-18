# `UIComboBox<T>`

[Index](../Index.md) · [All types](../Glossary.md) · [Update state and commit input](../topics/state.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Components` · class

Single selection over a stable list, with custom formatting and commit handling.

## Declaration

```csharp
public class UIComboBox<T> : Component<UIComboBox<T>, ComboBox>
```

`Components/UIComboBox.cs` L11–84

**Types named in signatures**  
[`Component<TComponent, TNative>`](Component-TComponent-TNative.md) · [`ComponentContext<TNative>`](ComponentContext-TNative.md) · [`UIElement`](UIElement.md) · [`UIProperty<T>`](UIProperty-T.md)

## Members

**Public and protected**  
[`Items`](UIComboBox-T.md#m-items-1) · [`SelectedIndex`](UIComboBox-T.md#m-selectedindex-2) · [`CanEdit`](UIComboBox-T.md#m-canedit-3) · [`PlaceholderText`](UIComboBox-T.md#m-placeholdertext-4) · [`HasSelection`](UIComboBox-T.md#m-hasselection-5) · [`SelectedItem`](UIComboBox-T.md#m-selecteditem-6) · [`ItemFormatter`](UIComboBox-T.md#m-itemformatter-7) · [`OnSelectionCommitted`](UIComboBox-T.md#m-onselectioncommitted-8) · [`UIComboBox`](UIComboBox-T.md#m-uicombobox-10) · [`Configure`](UIComboBox-T.md#m-configure-12) · [`Connect`](UIComboBox-T.md#m-connect-13) · [`CreateClone`](UIComboBox-T.md#m-createclone-14)

**Implementation**  
[`_previous`](UIComboBox-T.md#m-previous-9) · [`Reconcile`](UIComboBox-T.md#m-reconcile-11)

<a id="m-items-1"></a>

### `Items`

```csharp
public UIProperty<IReadOnlyList<T>> Items { get; }
```

`Components/UIComboBox.cs` L13

<a id="m-selectedindex-2"></a>

### `SelectedIndex`

Minus one means no selection. Keep the assigned list stable and replace it with a fresh snapshot.

```csharp
public UIProperty<int> SelectedIndex { get; }
```

`Components/UIComboBox.cs` L14

<a id="m-canedit-3"></a>

### `CanEdit`

```csharp
public UIProperty<bool> CanEdit { get; }
```

`Components/UIComboBox.cs` L15

<a id="m-placeholdertext-4"></a>

### `PlaceholderText`

```csharp
public UIProperty<string> PlaceholderText { get; }
```

`Components/UIComboBox.cs` L16

<a id="m-hasselection-5"></a>

### `HasSelection`

```csharp
public bool HasSelection { get; }
```

`Components/UIComboBox.cs` L17

Local names in the expression or body  
[`SelectedIndex`](UIComboBox-T.md#m-selectedindex-2)

Expression  `SelectedIndex.Value >= 0`

<a id="m-selecteditem-6"></a>

### `SelectedItem`

```csharp
public T? SelectedItem { get; }
```

`Components/UIComboBox.cs` L18

Local names in the expression or body  
[`Items`](UIComboBox-T.md#m-items-1) · [`SelectedIndex`](UIComboBox-T.md#m-selectedindex-2) · [`HasSelection`](UIComboBox-T.md#m-hasselection-5)

Expression  `HasSelection ? Items.Value[SelectedIndex.Value] : default`

<a id="m-itemformatter-7"></a>

### `ItemFormatter`

Set a projection before mounting. Keep the underlying values available for equality and selection.

```csharp
public Func<T, string>? ItemFormatter { get; set; }
```

`Components/UIComboBox.cs` L19

<a id="m-onselectioncommitted-8"></a>

### `OnSelectionCommitted`

```csharp
public Action<T>? OnSelectionCommitted { get; set; }
```

`Components/UIComboBox.cs` L20

<a id="m-uicombobox-10"></a>

### `UIComboBox`

Construction options. Check the defaults and any delegation to another constructor below.

3 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public UIComboBox() : this(Array.Empty<T>())
```

`Components/UIComboBox.cs` L23

```csharp
public UIComboBox(IReadOnlyList<T> items) : this(items, -1)
```

`Components/UIComboBox.cs` L24

```csharp
public UIComboBox(IReadOnlyList<T> items, int selectedIndex, string? name = null) : base(name)
```

`Components/UIComboBox.cs` L25–32

Direct throws in source include `ArgumentNullException`.

Local names in the expression or body  
[`Items`](UIComboBox-T.md#m-items-1) · [`SelectedIndex`](UIComboBox-T.md#m-selectedindex-2) · [`CanEdit`](UIComboBox-T.md#m-canedit-3) · [`PlaceholderText`](UIComboBox-T.md#m-placeholdertext-4) · [`_previous`](UIComboBox-T.md#m-previous-9) · [`Reconcile`](UIComboBox-T.md#m-reconcile-11)

<a id="m-configure-12"></a>

### `Configure`

Component configuration hook. Runs before the connection phase for this native mount.

```csharp
protected override void Configure(ComponentContext<ComboBox> context)
```

`Components/UIComboBox.cs` L46–52

Local names in the expression or body  
[`Items`](UIComboBox-T.md#m-items-1) · [`SelectedIndex`](UIComboBox-T.md#m-selectedindex-2) · [`CanEdit`](UIComboBox-T.md#m-canedit-3) · [`PlaceholderText`](UIComboBox-T.md#m-placeholdertext-4) · [`ItemFormatter`](UIComboBox-T.md#m-itemformatter-7)

<a id="m-connect-13"></a>

### `Connect`

Connects the current presentation. Track corresponding cleanup when changing this hook.

```csharp
protected override void Connect(ComponentContext<ComboBox> context)
```

`Components/UIComboBox.cs` L53–78

Local names in the expression or body  
[`Items`](UIComboBox-T.md#m-items-1) · [`SelectedIndex`](UIComboBox-T.md#m-selectedindex-2) · [`CanEdit`](UIComboBox-T.md#m-canedit-3) · [`OnSelectionCommitted`](UIComboBox-T.md#m-onselectioncommitted-8)

<a id="m-createclone-14"></a>

### `CreateClone`

Component-specific construction step of logical cloning. Check copied values and captured references.

```csharp
protected override UIElement CreateClone()
```

`Components/UIComboBox.cs` L79–83

Local names in the expression or body  
[`CanEdit`](UIComboBox-T.md#m-canedit-3) · [`PlaceholderText`](UIComboBox-T.md#m-placeholdertext-4) · [`ItemFormatter`](UIComboBox-T.md#m-itemformatter-7) · [`OnSelectionCommitted`](UIComboBox-T.md#m-onselectioncommitted-8)

<a id="m-previous-9"></a>

### `_previous`

```csharp
private IReadOnlyList<T> _previous
```

`Components/UIComboBox.cs` L21

<a id="m-reconcile-11"></a>

### `Reconcile`

```csharp
private void Reconcile(IReadOnlyList<T> items)
```

`Components/UIComboBox.cs` L33–45

Local names in the expression or body  
[`SelectedIndex`](UIComboBox-T.md#m-selectedindex-2) · [`_previous`](UIComboBox-T.md#m-previous-9)
