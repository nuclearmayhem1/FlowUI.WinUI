# `FieldImplementation`

[Index](../Index.md) · [All types](../Glossary.md) · [Build an editor](../topics/fields.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core.Component.Field` · class

Factory for the read-only and editable presentations of one declared field type.

## Declaration

```csharp
public abstract class FieldImplementation
```

`Core/Component/Field/FieldImplementation.cs` L5–12

**Types named in signatures**  
[`ExpressionParameters`](ExpressionParameters.md) · [`PreparedFieldImplementation`](PreparedFieldImplementation.md) · [`PreparedFieldImplementation<T>`](PreparedFieldImplementation-T.md)

## Members

**Public and protected**  
[`ValueType`](FieldImplementation.md#m-valuetype-1) · [`FieldImplementation`](FieldImplementation.md#m-fieldimplementation-2)

**Implementation**  
[`Prepare`](FieldImplementation.md#m-prepare-3)

<a id="m-valuetype-1"></a>

### `ValueType`

```csharp
public Type ValueType { get; }
```

`Core/Component/Field/FieldImplementation.cs` L7

<a id="m-fieldimplementation-2"></a>

### `FieldImplementation`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
private protected FieldImplementation(Type valueType)
```

`Core/Component/Field/FieldImplementation.cs` L9

Local names in the expression or body  
[`ValueType`](FieldImplementation.md#m-valuetype-1)

<a id="m-prepare-3"></a>

### `Prepare`

```csharp
internal abstract PreparedFieldImplementation Prepare(ExpressionParameters parameters)
```

`Core/Component/Field/FieldImplementation.cs` L11
