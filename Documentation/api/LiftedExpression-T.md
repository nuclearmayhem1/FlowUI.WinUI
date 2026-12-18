# `LiftedExpression<T>`

[Index](../Index.md) · [All types](../Glossary.md) · [Choose a representation](../topics/solutions.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core.Component` · class

Keeps the subject type while comparisons and unary operators add presentation instructions.

## Declaration

```csharp
public sealed class LiftedExpression<T> : ILiftedExpression
```

`Core/Component/Expression/LiftedExpression.cs` L14–46

**Types named in signatures**  
[`ExpressionParameters`](ExpressionParameters.md) · [`ILiftedExpression`](ILiftedExpression.md)

## Members

**Public and protected**  
[`Value`](LiftedExpression-T.md#m-value-1) · [`Parameters`](LiftedExpression-T.md#m-parameters-3) · [`IsAlternate`](LiftedExpression-T.md#m-isalternate-4) · [`operator !`](LiftedExpression-T.md#m-operator-6) · [`operator ~`](LiftedExpression-T.md#m-operator-7) · [`operator <`](LiftedExpression-T.md#m-operator-8) · [`operator <=`](LiftedExpression-T.md#m-operator-9) · [`operator >`](LiftedExpression-T.md#m-operator-10) · [`operator >=`](LiftedExpression-T.md#m-operator-11) · [`operator ==`](LiftedExpression-T.md#m-operator-12) · [`operator !=`](LiftedExpression-T.md#m-operator-13) · [`Equals`](LiftedExpression-T.md#m-equals-14) · [`GetHashCode`](LiftedExpression-T.md#m-gethashcode-15)

**Implementation**  
[`ValueType`](LiftedExpression-T.md#m-valuetype-2) · [`LiftedExpression`](LiftedExpression-T.md#m-liftedexpression-5)

<a id="m-value-1"></a>

### `Value`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public T Value { get; }
```

`Core/Component/Expression/LiftedExpression.cs` L16

```csharp
object? ILiftedExpression.Value { get; }
```

`Core/Component/Expression/LiftedExpression.cs` L17

Expression  `Value`

<a id="m-parameters-3"></a>

### `Parameters`

```csharp
public ExpressionParameters Parameters { get; }
```

`Core/Component/Expression/LiftedExpression.cs` L19

<a id="m-isalternate-4"></a>

### `IsAlternate`

```csharp
public bool IsAlternate { get; }
```

`Core/Component/Expression/LiftedExpression.cs` L20

<a id="m-operator-6"></a>

### `operator !`

```csharp
public static LiftedExpression<T> operator !(LiftedExpression<T> expression)
```

`Core/Component/Expression/LiftedExpression.cs` L29

<a id="m-operator-7"></a>

### `operator ~`

```csharp
public static LiftedExpression<T> operator ~(LiftedExpression<T> expression)
```

`Core/Component/Expression/LiftedExpression.cs` L30

<a id="m-operator-8"></a>

### `operator <`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static LiftedExpression<T> operator <(LiftedExpression<T> expression, T bound)
```

`Core/Component/Expression/LiftedExpression.cs` L31

```csharp
public static LiftedExpression<T> operator <(T bound, LiftedExpression<T> expression)
```

`Core/Component/Expression/LiftedExpression.cs` L32

<a id="m-operator-9"></a>

### `operator <=`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static LiftedExpression<T> operator <=(LiftedExpression<T> expression, T bound)
```

`Core/Component/Expression/LiftedExpression.cs` L33

```csharp
public static LiftedExpression<T> operator <=(T bound, LiftedExpression<T> expression)
```

`Core/Component/Expression/LiftedExpression.cs` L34

<a id="m-operator-10"></a>

### `operator >`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static LiftedExpression<T> operator >(LiftedExpression<T> expression, T bound)
```

`Core/Component/Expression/LiftedExpression.cs` L35

```csharp
public static LiftedExpression<T> operator >(T bound, LiftedExpression<T> expression)
```

`Core/Component/Expression/LiftedExpression.cs` L36

<a id="m-operator-11"></a>

### `operator >=`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static LiftedExpression<T> operator >=(LiftedExpression<T> expression, T bound)
```

`Core/Component/Expression/LiftedExpression.cs` L37

```csharp
public static LiftedExpression<T> operator >=(T bound, LiftedExpression<T> expression)
```

`Core/Component/Expression/LiftedExpression.cs` L38

<a id="m-operator-12"></a>

### `operator ==`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static LiftedExpression<T> operator ==(LiftedExpression<T> expression, T bound)
```

`Core/Component/Expression/LiftedExpression.cs` L39

```csharp
public static LiftedExpression<T> operator ==(T bound, LiftedExpression<T> expression)
```

`Core/Component/Expression/LiftedExpression.cs` L40

<a id="m-operator-13"></a>

### `operator !=`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static LiftedExpression<T> operator !=(LiftedExpression<T> expression, T bound)
```

`Core/Component/Expression/LiftedExpression.cs` L41

```csharp
public static LiftedExpression<T> operator !=(T bound, LiftedExpression<T> expression)
```

`Core/Component/Expression/LiftedExpression.cs` L42

<a id="m-equals-14"></a>

### `Equals`

```csharp
public override bool Equals(object? obj)
```

`Core/Component/Expression/LiftedExpression.cs` L44

<a id="m-gethashcode-15"></a>

### `GetHashCode`

```csharp
public override int GetHashCode()
```

`Core/Component/Expression/LiftedExpression.cs` L45

<a id="m-valuetype-2"></a>

### `ValueType`

```csharp
Type ILiftedExpression.ValueType { get; }
```

`Core/Component/Expression/LiftedExpression.cs` L18

Expression  `typeof(T)`

<a id="m-liftedexpression-5"></a>

### `LiftedExpression`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal LiftedExpression(T value, ExpressionParameters parameters, bool isAlternate)
```

`Core/Component/Expression/LiftedExpression.cs` L22–27

Local names in the expression or body  
[`Value`](LiftedExpression-T.md#m-value-1) · [`Parameters`](LiftedExpression-T.md#m-parameters-3) · [`IsAlternate`](LiftedExpression-T.md#m-isalternate-4)
