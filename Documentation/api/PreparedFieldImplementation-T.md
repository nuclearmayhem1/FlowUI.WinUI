# `PreparedFieldImplementation<T>`

[Index](../Index.md) · [All types](../Glossary.md) · [Build an editor](../topics/fields.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core.Component.Field` · class

Per-expression factories and value coercion after interpreting field parameters.

## Declaration

```csharp
public sealed class PreparedFieldImplementation<T> : PreparedFieldImplementation
```

`Core/Component/Field/PreparedFieldImplementation.cs` L16–41

**Types named in signatures**  
[`ExpressionParameters`](ExpressionParameters.md) · [`FieldContext<T>`](FieldContext-T.md) · [`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`NonEditable`](PreparedFieldImplementation-T.md#m-noneditable-1) · [`Editable`](PreparedFieldImplementation-T.md#m-editable-2) · [`Coerce`](PreparedFieldImplementation-T.md#m-coerce-3) · [`PreparedFieldImplementation`](PreparedFieldImplementation-T.md#m-preparedfieldimplementation-4)

**Implementation**  
[`CoerceValue`](PreparedFieldImplementation-T.md#m-coercevalue-5) · [`Execute`](PreparedFieldImplementation-T.md#m-execute-6)

<a id="m-noneditable-1"></a>

### `NonEditable`

```csharp
public Func<FieldContext<T>, UIElement> NonEditable { get; }
```

`Core/Component/Field/PreparedFieldImplementation.cs` L18

<a id="m-editable-2"></a>

### `Editable`

```csharp
public Func<FieldContext<T>, UIElement> Editable { get; }
```

`Core/Component/Field/PreparedFieldImplementation.cs` L19

<a id="m-coerce-3"></a>

### `Coerce`

```csharp
public Func<T, T>? Coerce { get; }
```

`Core/Component/Field/PreparedFieldImplementation.cs` L20

<a id="m-preparedfieldimplementation-4"></a>

### `PreparedFieldImplementation`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public PreparedFieldImplementation(Func<FieldContext<T>, UIElement> nonEditable, Func<FieldContext<T>, UIElement> editable, Func<T, T>? coerce = null) : base(typeof(T))
```

`Core/Component/Field/PreparedFieldImplementation.cs` L22–31

Local names in the expression or body  
[`NonEditable`](PreparedFieldImplementation-T.md#m-noneditable-1) · [`Editable`](PreparedFieldImplementation-T.md#m-editable-2) · [`Coerce`](PreparedFieldImplementation-T.md#m-coerce-3)

<a id="m-coercevalue-5"></a>

### `CoerceValue`

```csharp
internal override object? CoerceValue(object? value)
```

`Core/Component/Field/PreparedFieldImplementation.cs` L33

Local names in the expression or body  
[`Coerce`](PreparedFieldImplementation-T.md#m-coerce-3)

<a id="m-execute-6"></a>

### `Execute`

```csharp
internal override UIElement Execute(Func<object?> read, Func<bool> canEdit, Action<object?> edit, ExpressionParameters parameters, Action<Action>? registerSynchronization = null)
```

`Core/Component/Field/PreparedFieldImplementation.cs` L35–40

Local names in the expression or body  
[`NonEditable`](PreparedFieldImplementation-T.md#m-noneditable-1) · [`Editable`](PreparedFieldImplementation-T.md#m-editable-2)
