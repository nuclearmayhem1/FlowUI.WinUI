# `ExpressionExtensions`

[Index](../Index.md) · [All types](../Glossary.md) · [Choose a representation](../topics/solutions.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core.Component` · class

Static and fluent construction of immutable expression parameters and alternate choices.

## Declaration

```csharp
public static class ExpressionExtensions
```

`Core/Component/Expression/ExpressionExtensions.cs` L29–88

**Types named in signatures**  
[`FieldImplementation`](FieldImplementation.md) · [`FieldImplementation<T>`](FieldImplementation-T.md) · [`LiftedExpression<T>`](LiftedExpression-T.md)

## Members

**Public and protected**  
[`Lift`](ExpressionExtensions.md#m-lift-1) · [`L`](ExpressionExtensions.md#m-l-2) · [`Alternate`](ExpressionExtensions.md#m-alternate-3) · [`Alt`](ExpressionExtensions.md#m-alt-4) · [`AlternateCommitment`](ExpressionExtensions.md#m-alternatecommitment-5) · [`AltCommit`](ExpressionExtensions.md#m-altcommit-6) · [`LessThan`](ExpressionExtensions.md#m-lessthan-7) · [`LessThanOrEqual`](ExpressionExtensions.md#m-lessthanorequal-8) · [`GreaterThan`](ExpressionExtensions.md#m-greaterthan-9) · [`GreaterThanOrEqual`](ExpressionExtensions.md#m-greaterthanorequal-10) · [`EqualTo`](ExpressionExtensions.md#m-equalto-11) · [`NotEqualTo`](ExpressionExtensions.md#m-notequalto-12) · [`Implementation`](ExpressionExtensions.md#m-implementation-13) · [`Imp`](ExpressionExtensions.md#m-imp-14)

<a id="m-lift-1"></a>

### `Lift`

3 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static LiftedExpression<T> Lift<T>(T value)
```

`Core/Component/Expression/ExpressionExtensions.cs` L31–32

```csharp
[OverloadResolutionPriority(1)] public static LiftedExpression<T[]> Lift<T>(T[] value)
```

`Core/Component/Expression/ExpressionExtensions.cs` L37–39

```csharp
[OverloadResolutionPriority(1)] public static LiftedExpression<T> Lift<T>(LiftedExpression<T> expression)
```

`Core/Component/Expression/ExpressionExtensions.cs` L45–47

<a id="m-l-2"></a>

### `L`

3 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static LiftedExpression<T> L<T>(T value)
```

`Core/Component/Expression/ExpressionExtensions.cs` L34–35

Local names in the expression or body  
[`Lift`](ExpressionExtensions.md#m-lift-1)

```csharp
[OverloadResolutionPriority(1)] public static LiftedExpression<T[]> L<T>(T[] value)
```

`Core/Component/Expression/ExpressionExtensions.cs` L41–43

```csharp
[OverloadResolutionPriority(1)] public static LiftedExpression<T> L<T>(LiftedExpression<T> expression)
```

`Core/Component/Expression/ExpressionExtensions.cs` L49–51

Local names in the expression or body  
[`Lift`](ExpressionExtensions.md#m-lift-1)

<a id="m-alternate-3"></a>

### `Alternate`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static LiftedExpression<T> Alternate<T>(this T value)
```

`Core/Component/Expression/ExpressionExtensions.cs` L52

Local names in the expression or body  
[`Lift`](ExpressionExtensions.md#m-lift-1)

```csharp
public static LiftedExpression<T> Alternate<T>(this LiftedExpression<T> expression)
```

`Core/Component/Expression/ExpressionExtensions.cs` L54

<a id="m-alt-4"></a>

### `Alt`

Request a different representation. Check the source shape before assuming the result is a field.

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static LiftedExpression<T> Alt<T>(this T value)
```

`Core/Component/Expression/ExpressionExtensions.cs` L53

Local names in the expression or body  
[`Alternate`](ExpressionExtensions.md#m-alternate-3)

```csharp
public static LiftedExpression<T> Alt<T>(this LiftedExpression<T> expression)
```

`Core/Component/Expression/ExpressionExtensions.cs` L55

Local names in the expression or body  
[`Alternate`](ExpressionExtensions.md#m-alternate-3)

<a id="m-alternatecommitment-5"></a>

### `AlternateCommitment`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static LiftedExpression<T> AlternateCommitment<T>(this T value)
```

`Core/Component/Expression/ExpressionExtensions.cs` L56

Local names in the expression or body  
[`Lift`](ExpressionExtensions.md#m-lift-1)

```csharp
public static LiftedExpression<T> AlternateCommitment<T>(this LiftedExpression<T> expression)
```

`Core/Component/Expression/ExpressionExtensions.cs` L58–59

<a id="m-altcommit-6"></a>

### `AltCommit`

Request alternate commitment behavior. The selected implementation decides how to honor it.

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static LiftedExpression<T> AltCommit<T>(this T value)
```

`Core/Component/Expression/ExpressionExtensions.cs` L57

Local names in the expression or body  
[`AlternateCommitment`](ExpressionExtensions.md#m-alternatecommitment-5)

```csharp
public static LiftedExpression<T> AltCommit<T>(this LiftedExpression<T> expression)
```

`Core/Component/Expression/ExpressionExtensions.cs` L60

Local names in the expression or body  
[`AlternateCommitment`](ExpressionExtensions.md#m-alternatecommitment-5)

<a id="m-lessthan-7"></a>

### `LessThan`

```csharp
public static LiftedExpression<T> LessThan<T>(this LiftedExpression<T> expression, T bound)
```

`Core/Component/Expression/ExpressionExtensions.cs` L61

<a id="m-lessthanorequal-8"></a>

### `LessThanOrEqual`

```csharp
public static LiftedExpression<T> LessThanOrEqual<T>(this LiftedExpression<T> expression, T bound)
```

`Core/Component/Expression/ExpressionExtensions.cs` L62

<a id="m-greaterthan-9"></a>

### `GreaterThan`

```csharp
public static LiftedExpression<T> GreaterThan<T>(this LiftedExpression<T> expression, T bound)
```

`Core/Component/Expression/ExpressionExtensions.cs` L63

<a id="m-greaterthanorequal-10"></a>

### `GreaterThanOrEqual`

```csharp
public static LiftedExpression<T> GreaterThanOrEqual<T>(this LiftedExpression<T> expression, T bound)
```

`Core/Component/Expression/ExpressionExtensions.cs` L64

<a id="m-equalto-11"></a>

### `EqualTo`

```csharp
public static LiftedExpression<T> EqualTo<T>(this LiftedExpression<T> expression, T bound)
```

`Core/Component/Expression/ExpressionExtensions.cs` L65

<a id="m-notequalto-12"></a>

### `NotEqualTo`

```csharp
public static LiftedExpression<T> NotEqualTo<T>(this LiftedExpression<T> expression, T bound)
```

`Core/Component/Expression/ExpressionExtensions.cs` L66

<a id="m-implementation-13"></a>

### `Implementation`

Attach a typed field implementation to a lifted subject. Request alternate field presentation to use the factory.

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static LiftedExpression<T> Implementation<T>( this T value, FieldImplementation<T> implementation)
```

`Core/Component/Expression/ExpressionExtensions.cs` L68–70

Local names in the expression or body  
[`Lift`](ExpressionExtensions.md#m-lift-1)

```csharp
public static LiftedExpression<T> Implementation<T>( this LiftedExpression<T> expression, FieldImplementation<T> implementation)
```

`Core/Component/Expression/ExpressionExtensions.cs` L72–78

<a id="m-imp-14"></a>

### `Imp`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static LiftedExpression<T> Imp<T>( this T value, FieldImplementation<T> implementation)
```

`Core/Component/Expression/ExpressionExtensions.cs` L80–82

Local names in the expression or body  
[`Implementation`](ExpressionExtensions.md#m-implementation-13)

```csharp
public static LiftedExpression<T> Imp<T>( this LiftedExpression<T> expression, FieldImplementation<T> implementation)
```

`Core/Component/Expression/ExpressionExtensions.cs` L84–87

Local names in the expression or body  
[`Implementation`](ExpressionExtensions.md#m-implementation-13)
