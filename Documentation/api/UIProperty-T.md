# `UIProperty<T>`

[Index](../Index.md) · [All types](../Glossary.md) · [Update state and commit input](../topics/state.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Validated and optionally coerced observable state owned by a logical element.

## Declaration

```csharp
public sealed class UIProperty<T>
```

`Core/Reactivity/UIProperty.cs` L6–147

**Types named in signatures**  
[`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`Name`](UIProperty-T.md#m-name-7) · [`Value`](UIProperty-T.md#m-value-10) · [`Coerce`](UIProperty-T.md#m-coerce-12)

**Implementation**  
[`_owner`](UIProperty-T.md#m-owner-1) · [`_validate`](UIProperty-T.md#m-validate-2) · [`_coerce`](UIProperty-T.md#m-coerce-3) · [`_onChanged`](UIProperty-T.md#m-onchanged-4) · [`_value`](UIProperty-T.md#m-value-5) · [`Changed`](UIProperty-T.md#m-changed-6) · [`Owner`](UIProperty-T.md#m-owner-8) · [`UIProperty`](UIProperty-T.md#m-uiproperty-9) · [`PrepareValue`](UIProperty-T.md#m-preparevalue-11) · [`NotifyValueChanged`](UIProperty-T.md#m-notifyvaluechanged-13) · [`Subscribe`](UIProperty-T.md#m-subscribe-14) · [`NotifyChanged`](UIProperty-T.md#m-notifychanged-15)

<a id="m-name-7"></a>

### `Name`

```csharp
public string Name { get; }
```

`Core/Reactivity/UIProperty.cs` L17

<a id="m-value-10"></a>

### `Value`

Set through the owner. Validation and coercion precede comparison. Notifications follow commitment.

```csharp
public T Value { get; set; }
```

`Core/Reactivity/UIProperty.cs` L39–64

Local names in the expression or body  
[`_owner`](UIProperty-T.md#m-owner-1) · [`_value`](UIProperty-T.md#m-value-5) · [`PrepareValue`](UIProperty-T.md#m-preparevalue-11) · [`Subscribe`](UIProperty-T.md#m-subscribe-14) · [`NotifyChanged`](UIProperty-T.md#m-notifychanged-15)

<a id="m-coerce-12"></a>

### `Coerce`

Reevaluate the current value when related bounds or other coercion inputs change.

```csharp
public void Coerce()
```

`Core/Reactivity/UIProperty.cs` L79–84

Local names in the expression or body  
[`_owner`](UIProperty-T.md#m-owner-1) · [`_value`](UIProperty-T.md#m-value-5) · [`Value`](UIProperty-T.md#m-value-10)

<a id="m-owner-1"></a>

### `_owner`

```csharp
private readonly UIElement _owner
```

`Core/Reactivity/UIProperty.cs` L8

<a id="m-validate-2"></a>

### `_validate`

```csharp
private readonly Func<T, bool>? _validate
```

`Core/Reactivity/UIProperty.cs` L9

<a id="m-coerce-3"></a>

### `_coerce`

```csharp
private readonly Func<T, T>? _coerce
```

`Core/Reactivity/UIProperty.cs` L10

<a id="m-onchanged-4"></a>

### `_onChanged`

```csharp
private readonly Action<T>? _onChanged
```

`Core/Reactivity/UIProperty.cs` L11

<a id="m-value-5"></a>

### `_value`

```csharp
private T _value
```

`Core/Reactivity/UIProperty.cs` L13

<a id="m-changed-6"></a>

### `Changed`

```csharp
private event Action? Changed
```

`Core/Reactivity/UIProperty.cs` L15

<a id="m-owner-8"></a>

### `Owner`

```csharp
internal UIElement Owner { get; }
```

`Core/Reactivity/UIProperty.cs` L19

Local names in the expression or body  
[`_owner`](UIProperty-T.md#m-owner-1)

Expression  `_owner`

<a id="m-uiproperty-9"></a>

### `UIProperty`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal UIProperty( UIElement owner, string name, T value, Func<T, bool>? validate = null, Func<T, T>? coerce = null, Action<T>? onChanged = null)
```

`Core/Reactivity/UIProperty.cs` L21–37

Local names in the expression or body  
[`_owner`](UIProperty-T.md#m-owner-1) · [`_validate`](UIProperty-T.md#m-validate-2) · [`_coerce`](UIProperty-T.md#m-coerce-3) · [`_onChanged`](UIProperty-T.md#m-onchanged-4) · [`_value`](UIProperty-T.md#m-value-5) · [`Name`](UIProperty-T.md#m-name-7) · [`PrepareValue`](UIProperty-T.md#m-preparevalue-11)

<a id="m-preparevalue-11"></a>

### `PrepareValue`

```csharp
private T PrepareValue(T value)
```

`Core/Reactivity/UIProperty.cs` L66–77

Direct throws in source include `ArgumentException`.

Local names in the expression or body  
[`_validate`](UIProperty-T.md#m-validate-2) · [`_coerce`](UIProperty-T.md#m-coerce-3) · [`Name`](UIProperty-T.md#m-name-7)

<a id="m-notifyvaluechanged-13"></a>

### `NotifyValueChanged`

```csharp
internal void NotifyValueChanged()
```

`Core/Reactivity/UIProperty.cs` L86–92

Local names in the expression or body  
[`_owner`](UIProperty-T.md#m-owner-1) · [`NotifyChanged`](UIProperty-T.md#m-notifychanged-15)

<a id="m-subscribe-14"></a>

### `Subscribe`

```csharp
internal Action Subscribe(Action callback)
```

`Core/Reactivity/UIProperty.cs` L94–103

Local names in the expression or body  
[`_owner`](UIProperty-T.md#m-owner-1) · [`Changed`](UIProperty-T.md#m-changed-6)

<a id="m-notifychanged-15"></a>

### `NotifyChanged`

```csharp
private void NotifyChanged()
```

`Core/Reactivity/UIProperty.cs` L105–146

Direct throws in source include `AggregateException`.

Local names in the expression or body  
[`_owner`](UIProperty-T.md#m-owner-1) · [`_onChanged`](UIProperty-T.md#m-onchanged-4) · [`_value`](UIProperty-T.md#m-value-5) · [`Changed`](UIProperty-T.md#m-changed-6) · [`Name`](UIProperty-T.md#m-name-7)
