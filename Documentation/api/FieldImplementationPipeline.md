# `FieldImplementationPipeline`

[Index](../Index.md) · [All types](../Glossary.md) · [Build an editor](../topics/fields.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component.Field` · class

Selects, checks and prepares a field implementation and applies its coercion strategy.

## Declaration

```csharp
internal static class FieldImplementationPipeline
```

`Core/Component/Field/FieldImplementationPipeline.cs` L5–47

**Types named in signatures**  
[`ExpressionParameters`](ExpressionParameters.md) · [`FieldImplementation`](FieldImplementation.md) · [`FieldImplementation<T>`](FieldImplementation-T.md) · [`PreparedFieldImplementation`](PreparedFieldImplementation.md) · [`PreparedFieldImplementation<T>`](PreparedFieldImplementation-T.md) · [`UIElement`](UIElement.md)

## Members

**Implementation**  
[`Prepare`](FieldImplementationPipeline.md#m-prepare-1) · [`Coerce`](FieldImplementationPipeline.md#m-coerce-2) · [`ValidateValue`](FieldImplementationPipeline.md#m-validatevalue-3) · [`Execute`](FieldImplementationPipeline.md#m-execute-4)

<a id="m-prepare-1"></a>

### `Prepare`

```csharp
internal static PreparedFieldImplementation Prepare(Type valueType, FieldImplementation? explicitImplementation = null, ExpressionParameters? parameters = null)
```

`Core/Component/Field/FieldImplementationPipeline.cs` L7–16

Direct throws in source include `InvalidOperationException`.

<a id="m-coerce-2"></a>

### `Coerce`

```csharp
internal static object? Coerce(PreparedFieldImplementation prepared, object? value)
```

`Core/Component/Field/FieldImplementationPipeline.cs` L18–24

Local names in the expression or body  
[`ValidateValue`](FieldImplementationPipeline.md#m-validatevalue-3)

<a id="m-validatevalue-3"></a>

### `ValidateValue`

```csharp
private static void ValidateValue(Type type, object? value)
```

`Core/Component/Field/FieldImplementationPipeline.cs` L26–31

Direct throws in source include `ArgumentException`.

<a id="m-execute-4"></a>

### `Execute`

```csharp
internal static UIElement Execute(PreparedFieldImplementation prepared, Func<object?> read, Func<bool> canEdit, Action<object?> edit, ExpressionParameters? parameters = null, Action<Action>? registerSynchronization = null)
```

`Core/Component/Field/FieldImplementationPipeline.cs` L33–46

Direct throws in source include `InvalidOperationException`, `LogicalContractException`.
