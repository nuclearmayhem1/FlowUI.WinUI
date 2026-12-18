# `NumericConstraintInterpreter`

[Index](../Index.md) · [All types](../Glossary.md) · [Build an editor](../topics/fields.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component` · class

Interprets typed limits and exclusions to construct an admissible numeric domain.

## Declaration

```csharp
internal static class NumericConstraintInterpreter
```

`Core/Component/Field/Numeric/NumericConstraintInterpreter.cs` L9–146

**Types named in signatures**  
[`Bound<T>`](Bound-T.md) · [`ExpressionParameters`](ExpressionParameters.md) · [`NumericDomain<T>`](NumericDomain-T.md)

## Members

**Implementation**  
[`Interpret`](NumericConstraintInterpreter.md#m-interpret-1) · [`Empty`](NumericConstraintInterpreter.md#m-empty-2) · [`Limits`](NumericConstraintInterpreter.md#m-limits-3) · [`TryAdjacent`](NumericConstraintInterpreter.md#m-tryadjacent-4) · [`AdjacentDecimal`](NumericConstraintInterpreter.md#m-adjacentdecimal-5) · [`Rational`](NumericConstraintInterpreter.md#m-rational-6) · [`Nearest`](NumericConstraintInterpreter.md#m-nearest-7)

<a id="m-interpret-1"></a>

### `Interpret`

```csharp
internal static NumericDomain<T> Interpret<T>(ExpressionParameters parameters) where T : INumber<T>
```

`Core/Component/Field/Numeric/NumericConstraintInterpreter.cs` L11–53

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`Empty`](NumericConstraintInterpreter.md#m-empty-2) · [`Limits`](NumericConstraintInterpreter.md#m-limits-3) · [`TryAdjacent`](NumericConstraintInterpreter.md#m-tryadjacent-4)

<a id="m-empty-2"></a>

### `Empty`

```csharp
internal static InvalidOperationException Empty<T>()
```

`Core/Component/Field/Numeric/NumericConstraintInterpreter.cs` L55

<a id="m-limits-3"></a>

### `Limits`

```csharp
private static (Bound<T>?, Bound<T>?) Limits<T>() where T : INumber<T>
```

`Core/Component/Field/Numeric/NumericConstraintInterpreter.cs` L57–79

Direct throws in source include `NotSupportedException`.

<a id="m-tryadjacent-4"></a>

### `TryAdjacent`

```csharp
internal static bool TryAdjacent<T>(T value, bool up, out T result) where T : INumber<T>
```

`Core/Component/Field/Numeric/NumericConstraintInterpreter.cs` L81–95

Local names in the expression or body  
[`AdjacentDecimal`](NumericConstraintInterpreter.md#m-adjacentdecimal-5)

<a id="m-adjacentdecimal-5"></a>

### `AdjacentDecimal`

```csharp
private static decimal AdjacentDecimal(decimal value, bool up)
```

`Core/Component/Field/Numeric/NumericConstraintInterpreter.cs` L97–113

Direct throws in source include `OverflowException`.

Local names in the expression or body  
[`Rational`](NumericConstraintInterpreter.md#m-rational-6)

<a id="m-rational-6"></a>

### `Rational`

```csharp
private static (BigInteger, BigInteger) Rational<T>(T value) where T : INumber<T>
```

`Core/Component/Field/Numeric/NumericConstraintInterpreter.cs` L116–135

<a id="m-nearest-7"></a>

### `Nearest`

```csharp
internal static T Nearest<T>(T value, T lower, T upper) where T : INumber<T>
```

`Core/Component/Field/Numeric/NumericConstraintInterpreter.cs` L137–145

Local names in the expression or body  
[`Rational`](NumericConstraintInterpreter.md#m-rational-6)
