# `UIField`

[Index](../Index.md) · [All types](../Glossary.md) · [Build an editor](../topics/fields.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Owns a value, its editability and a replaceable private presentation. The typed form exposes T directly.

## Declaration

```csharp
public class UIField : Component<UIField, ContentControl>
```

`Components/UIField.cs` L12–182

**Types named in signatures**  
[`Component<TComponent, TNative>`](Component-TComponent-TNative.md) · [`ComponentContext<TNative>`](ComponentContext-TNative.md) · [`ExpressionParameters`](ExpressionParameters.md) · [`FieldImplementation`](FieldImplementation.md) · [`FieldImplementation<T>`](FieldImplementation-T.md) · [`PreparedFieldImplementation`](PreparedFieldImplementation.md) · [`PreparedFieldImplementation<T>`](PreparedFieldImplementation-T.md) · [`UIElement`](UIElement.md) · [`UIProperty<T>`](UIProperty-T.md)

## Members

**Public and protected**  
[`ValueType`](UIField.md#m-valuetype-1) · [`Parameters`](UIField.md#m-parameters-2) · [`Implementation`](UIField.md#m-implementation-3) · [`Value`](UIField.md#m-value-13) · [`CanEdit`](UIField.md#m-canedit-14) · [`OnEdited`](UIField.md#m-onedited-15) · [`UIField`](UIField.md#m-uifield-16) · [`SetFromUI`](UIField.md#m-setfromui-20) · [`Create`](UIField.md#m-create-25) · [`Configure`](UIField.md#m-configure-26) · [`CreateClone`](UIField.md#m-createclone-27)

**Implementation**  
[`_prepared`](UIField.md#m-prepared-4) · [`_value`](UIField.md#m-value-5) · [`_canEdit`](UIField.md#m-canedit-6) · [`_presentation`](UIField.md#m-presentation-7) · [`_context`](UIField.md#m-context-8) · [`_synchronizers`](UIField.md#m-synchronizers-9) · [`_generation`](UIField.md#m-generation-10) · [`_rankThree`](UIField.md#m-rankthree-11) · [`_representedArray`](UIField.md#m-representedarray-12) · [`IsCollectionType`](UIField.md#m-iscollectiontype-17) · [`AcceptsValue`](UIField.md#m-acceptsvalue-18) · [`NotifyValueChanged`](UIField.md#m-notifyvaluechanged-19) · [`Synchronize`](UIField.md#m-synchronize-21) · [`Rebuild`](UIField.md#m-rebuild-22) · [`BuildRankThree`](UIField.md#m-buildrankthree-23) · [`MountPresentation`](UIField.md#m-mountpresentation-24)

<a id="m-valuetype-1"></a>

### `ValueType`

Used to validate assignments and prepare the field even if its current value is null.

```csharp
public Type ValueType { get; }
```

`Components/UIField.cs` L14

<a id="m-parameters-2"></a>

### `Parameters`

```csharp
public ExpressionParameters Parameters { get; }
```

`Components/UIField.cs` L15

<a id="m-implementation-3"></a>

### `Implementation`

The optional supplied implementation is distinct from the prepared default that may actually render a standard value.

```csharp
public FieldImplementation? Implementation { get; }
```

`Components/UIField.cs` L16

<a id="m-value-13"></a>

### `Value`

Programmatic assignment goes through validation and coercion without publishing a user edit.

```csharp
public object? Value { get; set; }
```

`Components/UIField.cs` L27

Local names in the expression or body  
[`_value`](UIField.md#m-value-5)

<a id="m-canedit-14"></a>

### `CanEdit`

A direct boolean. Switching modes can rebuild the presentation and invalidate previously captured editor contexts.

```csharp
public bool CanEdit { get; set; }
```

`Components/UIField.cs` L28

Local names in the expression or body  
[`_canEdit`](UIField.md#m-canedit-6) · [`Value`](UIField.md#m-value-13)

<a id="m-onedited-15"></a>

### `OnEdited`

Use for accepted UI edits. Read the field again for the typed, coerced value.

```csharp
public Action<object?>? OnEdited { get; set; }
```

`Components/UIField.cs` L29

<a id="m-uifield-16"></a>

### `UIField`

Construction options. Check the defaults and any delegation to another constructor below.

4 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public UIField() : this(typeof(object), null, null, null, null, true, true)
```

`Components/UIField.cs` L31

```csharp
public UIField(object value, string? name = null, FieldImplementation? implementation = null) : this(value?.GetType() ?? throw new ArgumentNullException(nameof(value)), value, name, implementation)
```

`Components/UIField.cs` L32–33

Direct throws in source include `ArgumentNullException`.

```csharp
public UIField(Type valueType, object? value, string? name = null, FieldImplementation? implementation = null) : this(valueType, value, name, implementation, null, true, false)
```

`Components/UIField.cs` L34–35

```csharp
internal UIField(Type valueType, object? value, string? name, FieldImplementation? implementation, ExpressionParameters? parameters, bool canEdit = true, bool placeholder = false) : base(name)
```

`Components/UIField.cs` L37–53

Local names in the expression or body  
[`ValueType`](UIField.md#m-valuetype-1) · [`Parameters`](UIField.md#m-parameters-2) · [`Implementation`](UIField.md#m-implementation-3) · [`_prepared`](UIField.md#m-prepared-4) · [`_value`](UIField.md#m-value-5) · [`_canEdit`](UIField.md#m-canedit-6) · [`_rankThree`](UIField.md#m-rankthree-11) · [`Value`](UIField.md#m-value-13) · [`CanEdit`](UIField.md#m-canedit-14) · [`IsCollectionType`](UIField.md#m-iscollectiontype-17) · [`AcceptsValue`](UIField.md#m-acceptsvalue-18) · [`Synchronize`](UIField.md#m-synchronize-21) · [`Rebuild`](UIField.md#m-rebuild-22)

<a id="m-setfromui-20"></a>

### `SetFromUI`

Checks editability and type, assigns through the value path and reports a changed accepted value.

```csharp
public void SetFromUI(object? value)
```

`Components/UIField.cs` L66–74

Local names in the expression or body  
[`Value`](UIField.md#m-value-13) · [`CanEdit`](UIField.md#m-canedit-14) · [`OnEdited`](UIField.md#m-onedited-15) · [`AcceptsValue`](UIField.md#m-acceptsvalue-18)

<a id="m-create-25"></a>

### `Create`

Creates or supplies the native representation for this mount.

```csharp
protected override ContentControl Create()
```

`Components/UIField.cs` L161–168

<a id="m-configure-26"></a>

### `Configure`

Component configuration hook. Runs before the connection phase for this native mount.

```csharp
protected override void Configure(ComponentContext<ContentControl> context)
```

`Components/UIField.cs` L170–179

Local names in the expression or body  
[`_context`](UIField.md#m-context-8) · [`MountPresentation`](UIField.md#m-mountpresentation-24)

<a id="m-createclone-27"></a>

### `CreateClone`

Component-specific construction step of logical cloning. Check copied values and captured references.

```csharp
protected override UIElement CreateClone()
```

`Components/UIField.cs` L181

Local names in the expression or body  
[`OnEdited`](UIField.md#m-onedited-15)

<a id="m-prepared-4"></a>

### `_prepared`

```csharp
private readonly PreparedFieldImplementation? _prepared
```

`Components/UIField.cs` L17

<a id="m-value-5"></a>

### `_value`

```csharp
private readonly UIProperty<object?> _value
```

`Components/UIField.cs` L18

<a id="m-canedit-6"></a>

### `_canEdit`

```csharp
private readonly UIProperty<bool> _canEdit
```

`Components/UIField.cs` L19

<a id="m-presentation-7"></a>

### `_presentation`

```csharp
private UIElement? _presentation
```

`Components/UIField.cs` L20

<a id="m-context-8"></a>

### `_context`

```csharp
private ComponentContext<ContentControl>? _context
```

`Components/UIField.cs` L21

<a id="m-synchronizers-9"></a>

### `_synchronizers`

```csharp
private List<Action>? _synchronizers
```

`Components/UIField.cs` L22

<a id="m-generation-10"></a>

### `_generation`

```csharp
private object? _generation
```

`Components/UIField.cs` L23

<a id="m-rankthree-11"></a>

### `_rankThree`

```csharp
private readonly bool _rankThree
```

`Components/UIField.cs` L24

<a id="m-representedarray-12"></a>

### `_representedArray`

```csharp
private Array? _representedArray
```

`Components/UIField.cs` L25

<a id="m-iscollectiontype-17"></a>

### `IsCollectionType`

```csharp
private static bool IsCollectionType(Type type)
```

`Components/UIField.cs` L55–56

<a id="m-acceptsvalue-18"></a>

### `AcceptsValue`

```csharp
private bool AcceptsValue(object? value)
```

`Components/UIField.cs` L58–62

Local names in the expression or body  
[`ValueType`](UIField.md#m-valuetype-1)

<a id="m-notifyvaluechanged-19"></a>

### `NotifyValueChanged`

```csharp
internal void NotifyValueChanged()
```

`Components/UIField.cs` L64

Local names in the expression or body  
[`_value`](UIField.md#m-value-5)

<a id="m-synchronize-21"></a>

### `Synchronize`

```csharp
private void Synchronize()
```

`Components/UIField.cs` L76–86

Local names in the expression or body  
[`_synchronizers`](UIField.md#m-synchronizers-9) · [`_rankThree`](UIField.md#m-rankthree-11) · [`_representedArray`](UIField.md#m-representedarray-12) · [`Value`](UIField.md#m-value-13) · [`Rebuild`](UIField.md#m-rebuild-22)

<a id="m-rebuild-22"></a>

### `Rebuild`

```csharp
private void Rebuild()
```

`Components/UIField.cs` L88–123

Local names in the expression or body  
[`Parameters`](UIField.md#m-parameters-2) · [`_prepared`](UIField.md#m-prepared-4) · [`_presentation`](UIField.md#m-presentation-7) · [`_context`](UIField.md#m-context-8) · [`_synchronizers`](UIField.md#m-synchronizers-9) · [`_generation`](UIField.md#m-generation-10) · [`_rankThree`](UIField.md#m-rankthree-11) · [`Value`](UIField.md#m-value-13) · [`CanEdit`](UIField.md#m-canedit-14) · [`SetFromUI`](UIField.md#m-setfromui-20) · [`BuildRankThree`](UIField.md#m-buildrankthree-23) · [`MountPresentation`](UIField.md#m-mountpresentation-24)

<a id="m-buildrankthree-23"></a>

### `BuildRankThree`

```csharp
private UIElement? BuildRankThree(object generation, List<Action> callbacks)
```

`Components/UIField.cs` L125–151

Local names in the expression or body  
[`ValueType`](UIField.md#m-valuetype-1) · [`Parameters`](UIField.md#m-parameters-2) · [`_generation`](UIField.md#m-generation-10) · [`_representedArray`](UIField.md#m-representedarray-12) · [`Value`](UIField.md#m-value-13) · [`CanEdit`](UIField.md#m-canedit-14) · [`OnEdited`](UIField.md#m-onedited-15) · [`NotifyValueChanged`](UIField.md#m-notifyvaluechanged-19)

<a id="m-mountpresentation-24"></a>

### `MountPresentation`

```csharp
private void MountPresentation()
```

`Components/UIField.cs` L153–159

Local names in the expression or body  
[`_presentation`](UIField.md#m-presentation-7) · [`_context`](UIField.md#m-context-8)
