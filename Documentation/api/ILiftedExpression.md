# `ILiftedExpression`

[Index](../Index.md) · [All types](../Glossary.md) · [Choose a representation](../topics/solutions.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component` · interface

Type-erased view of a subject and its interpretation parameters.

## Declaration

```csharp
internal interface ILiftedExpression
```

`Core/Component/Expression/LiftedExpression.cs` L6–12

**Types named in signatures**  
[`ExpressionParameters`](ExpressionParameters.md)

## Members

**Implementation**  
[`Value`](ILiftedExpression.md#m-value-1) · [`ValueType`](ILiftedExpression.md#m-valuetype-2) · [`Parameters`](ILiftedExpression.md#m-parameters-3) · [`IsAlternate`](ILiftedExpression.md#m-isalternate-4)

<a id="m-value-1"></a>

### `Value`

```csharp
object? Value { get; }
```

`Core/Component/Expression/LiftedExpression.cs` L8

<a id="m-valuetype-2"></a>

### `ValueType`

```csharp
Type ValueType { get; }
```

`Core/Component/Expression/LiftedExpression.cs` L9

<a id="m-parameters-3"></a>

### `Parameters`

```csharp
ExpressionParameters Parameters { get; }
```

`Core/Component/Expression/LiftedExpression.cs` L10

<a id="m-isalternate-4"></a>

### `IsAlternate`

```csharp
bool IsAlternate { get; }
```

`Core/Component/Expression/LiftedExpression.cs` L11
