# `UIField<T>`

[Index](../Index.md) · [All types](../Glossary.md) · [Build an editor](../topics/fields.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Owns a value, its editability and a replaceable private presentation. The typed form exposes T directly.

## Declaration

```csharp
public class UIField<T> : UIField
```

`Components/UIField_T.cs` L6–17

**Types named in signatures**  
[`ExpressionParameters`](ExpressionParameters.md) · [`FieldImplementation`](FieldImplementation.md) · [`FieldImplementation<T>`](FieldImplementation-T.md) · [`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`Value`](UIField-T.md#m-value-1) · [`UIField`](UIField-T.md#m-uifield-2) · [`CreateClone`](UIField-T.md#m-createclone-3)

<a id="m-value-1"></a>

### `Value`

Programmatic assignment goes through validation and coercion without publishing a user edit.

```csharp
public new T Value { get; set; }
```

`Components/UIField_T.cs` L8

<a id="m-uifield-2"></a>

### `UIField`

Construction options. Check the defaults and any delegation to another constructor below.

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public UIField(T value = default!, string? name = null, FieldImplementation<T>? implementation = null) : base(typeof(T), value, name, implementation)
```

`Components/UIField_T.cs` L10–11

```csharp
private UIField(T value, FieldImplementation? implementation, ExpressionParameters parameters, bool canEdit) : base(typeof(T), value, null, implementation, parameters, canEdit)
```

`Components/UIField_T.cs` L13–14

<a id="m-createclone-3"></a>

### `CreateClone`

Component-specific construction step of logical cloning. Check copied values and captured references.

```csharp
protected override UIElement CreateClone()
```

`Components/UIField_T.cs` L16
