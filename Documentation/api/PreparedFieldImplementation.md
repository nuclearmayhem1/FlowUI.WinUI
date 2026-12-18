# `PreparedFieldImplementation`

[Index](../Index.md) · [All types](../Glossary.md) · [Build an editor](../topics/fields.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core.Component.Field` · class

Per-expression factories and value coercion after interpreting field parameters.

## Declaration

```csharp
public abstract class PreparedFieldImplementation
```

`Core/Component/Field/PreparedFieldImplementation.cs` L5–14

**Types named in signatures**  
[`ExpressionParameters`](ExpressionParameters.md) · [`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`ValueType`](PreparedFieldImplementation.md#m-valuetype-1) · [`PreparedFieldImplementation`](PreparedFieldImplementation.md#m-preparedfieldimplementation-2)

**Implementation**  
[`CoerceValue`](PreparedFieldImplementation.md#m-coercevalue-3) · [`Execute`](PreparedFieldImplementation.md#m-execute-4)

<a id="m-valuetype-1"></a>

### `ValueType`

```csharp
public Type ValueType { get; }
```

`Core/Component/Field/PreparedFieldImplementation.cs` L7

<a id="m-preparedfieldimplementation-2"></a>

### `PreparedFieldImplementation`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
private protected PreparedFieldImplementation(Type valueType)
```

`Core/Component/Field/PreparedFieldImplementation.cs` L9

Local names in the expression or body  
[`ValueType`](PreparedFieldImplementation.md#m-valuetype-1)

<a id="m-coercevalue-3"></a>

### `CoerceValue`

```csharp
internal abstract object? CoerceValue(object? value)
```

`Core/Component/Field/PreparedFieldImplementation.cs` L11

<a id="m-execute-4"></a>

### `Execute`

```csharp
internal abstract UIElement Execute(Func<object?> read, Func<bool> canEdit, Action<object?> edit, ExpressionParameters parameters, Action<Action>? registerSynchronization = null)
```

`Core/Component/Field/PreparedFieldImplementation.cs` L12–13
