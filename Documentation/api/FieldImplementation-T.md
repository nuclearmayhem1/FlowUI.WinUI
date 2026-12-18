# `FieldImplementation<T>`

[Index](../Index.md) · [All types](../Glossary.md) · [Build an editor](../topics/fields.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core.Component.Field` · class

Factory for the read-only and editable presentations of one declared field type.

## Declaration

```csharp
public sealed class FieldImplementation<T> : FieldImplementation
```

`Core/Component/Field/FieldImplementation.Generic.cs` L5–28

**Types named in signatures**  
[`ExpressionParameters`](ExpressionParameters.md) · [`FieldContext<T>`](FieldContext-T.md) · [`PreparedFieldImplementation`](PreparedFieldImplementation.md) · [`PreparedFieldImplementation<T>`](PreparedFieldImplementation-T.md) · [`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`FieldImplementation`](FieldImplementation-T.md#m-fieldimplementation-2)

**Implementation**  
[`_prepare`](FieldImplementation-T.md#m-prepare-1) · [`Prepare`](FieldImplementation-T.md#m-prepare-3)

<a id="m-fieldimplementation-2"></a>

### `FieldImplementation`

Construction options. Check the defaults and any delegation to another constructor below.

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public FieldImplementation( Func<FieldContext<T>, UIElement> nonEditable, Func<FieldContext<T>, UIElement> editable) : base(typeof(T))
```

`Core/Component/Field/FieldImplementation.Generic.cs` L9–17

Local names in the expression or body  
[`_prepare`](FieldImplementation-T.md#m-prepare-1)

```csharp
public FieldImplementation(Func<ExpressionParameters, PreparedFieldImplementation<T>> prepare) : base(typeof(T))
```

`Core/Component/Field/FieldImplementation.Generic.cs` L19–24

Local names in the expression or body  
[`_prepare`](FieldImplementation-T.md#m-prepare-1)

<a id="m-prepare-1"></a>

### `_prepare`

```csharp
private readonly Func<ExpressionParameters, PreparedFieldImplementation<T>> _prepare
```

`Core/Component/Field/FieldImplementation.Generic.cs` L7

<a id="m-prepare-3"></a>

### `Prepare`

```csharp
internal override PreparedFieldImplementation Prepare(ExpressionParameters parameters)
```

`Core/Component/Field/FieldImplementation.Generic.cs` L26–27

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_prepare`](FieldImplementation-T.md#m-prepare-1)
