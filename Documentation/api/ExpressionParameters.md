# `ExpressionParameters`

[Index](../Index.md) · [All types](../Glossary.md) · [Choose a representation](../topics/solutions.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core.Component` · class

Shared empty or enriched metadata for value comparisons and commitment preferences.

## Declaration

```csharp
public sealed partial class ExpressionParameters
```

`Core/Component/Expression/ExpressionParameters.cs` L7–70

**Types named in signatures**  
[`FieldImplementation`](FieldImplementation.md) · [`FieldImplementation<T>`](FieldImplementation-T.md)

## Members

**Public and protected**  
[`IsAlternateCommitment`](ExpressionParameters.md#m-isalternatecommitment-4) · [`Implementation`](ExpressionParameters.md#m-implementation-5) · [`ValueLessThan`](ExpressionParameters.md#m-valuelessthan-10) · [`ValueLessThanOrEqual`](ExpressionParameters.md#m-valuelessthanorequal-11) · [`ValueGreaterThan`](ExpressionParameters.md#m-valuegreaterthan-12) · [`ValueGreaterThanOrEqual`](ExpressionParameters.md#m-valuegreaterthanorequal-13) · [`ValueEqual`](ExpressionParameters.md#m-valueequal-14) · [`ValueNotEqual`](ExpressionParameters.md#m-valuenotequal-15)

**Implementation**  
[`Empty`](ExpressionParameters.md#m-empty-1) · [`_values`](ExpressionParameters.md#m-values-2) · [`ExpressionParameters`](ExpressionParameters.md#m-expressionparameters-3) · [`WithImplementation`](ExpressionParameters.md#m-withimplementation-6) · [`WithAlternateCommitment`](ExpressionParameters.md#m-withalternatecommitment-7) · [`Add`](ExpressionParameters.md#m-add-8) · [`Get`](ExpressionParameters.md#m-get-9)

<a id="m-isalternatecommitment-4"></a>

### `IsAlternateCommitment`

```csharp
public bool IsAlternateCommitment { get; }
```

`Core/Component/Expression/ExpressionParameters.cs` L23

<a id="m-implementation-5"></a>

### `Implementation`

```csharp
public FieldImplementation? Implementation { get; }
```

`Core/Component/Expression/ExpressionParameters.cs` L25

<a id="m-valuelessthan-10"></a>

### `ValueLessThan`

```csharp
public IReadOnlyList<object?> ValueLessThan { get; }
```

`Core/Component/Expression/ExpressionParameters.cs` L64

Local names in the expression or body  
[`Get`](ExpressionParameters.md#m-get-9)

Expression  `Get(0)`

<a id="m-valuelessthanorequal-11"></a>

### `ValueLessThanOrEqual`

```csharp
public IReadOnlyList<object?> ValueLessThanOrEqual { get; }
```

`Core/Component/Expression/ExpressionParameters.cs` L65

Local names in the expression or body  
[`Get`](ExpressionParameters.md#m-get-9)

Expression  `Get(1)`

<a id="m-valuegreaterthan-12"></a>

### `ValueGreaterThan`

```csharp
public IReadOnlyList<object?> ValueGreaterThan { get; }
```

`Core/Component/Expression/ExpressionParameters.cs` L66

Local names in the expression or body  
[`Get`](ExpressionParameters.md#m-get-9)

Expression  `Get(2)`

<a id="m-valuegreaterthanorequal-13"></a>

### `ValueGreaterThanOrEqual`

```csharp
public IReadOnlyList<object?> ValueGreaterThanOrEqual { get; }
```

`Core/Component/Expression/ExpressionParameters.cs` L67

Local names in the expression or body  
[`Get`](ExpressionParameters.md#m-get-9)

Expression  `Get(3)`

<a id="m-valueequal-14"></a>

### `ValueEqual`

```csharp
public IReadOnlyList<object?> ValueEqual { get; }
```

`Core/Component/Expression/ExpressionParameters.cs` L68

Local names in the expression or body  
[`Get`](ExpressionParameters.md#m-get-9)

Expression  `Get(4)`

<a id="m-valuenotequal-15"></a>

### `ValueNotEqual`

```csharp
public IReadOnlyList<object?> ValueNotEqual { get; }
```

`Core/Component/Expression/ExpressionParameters.cs` L69

Local names in the expression or body  
[`Get`](ExpressionParameters.md#m-get-9)

Expression  `Get(5)`

<a id="m-empty-1"></a>

### `Empty`

```csharp
internal static ExpressionParameters Empty { get; }
```

`Core/Component/Expression/ExpressionParameters.cs` L9

<a id="m-values-2"></a>

### `_values`

```csharp
private readonly object?[][] _values
```

`Core/Component/Expression/ExpressionParameters.cs` L10

<a id="m-expressionparameters-3"></a>

### `ExpressionParameters`

Construction options. Check the defaults and any delegation to another constructor below.

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
internal ExpressionParameters()
```

`Core/Component/Expression/ExpressionParameters.cs` L12

Local names in the expression or body  
[`_values`](ExpressionParameters.md#m-values-2)

```csharp
private ExpressionParameters( object?[][] values, bool isAlternateCommitment, FieldImplementation? implementation)
```

`Core/Component/Expression/ExpressionParameters.cs` L13–21

Local names in the expression or body  
[`_values`](ExpressionParameters.md#m-values-2) · [`IsAlternateCommitment`](ExpressionParameters.md#m-isalternatecommitment-4) · [`Implementation`](ExpressionParameters.md#m-implementation-5)

<a id="m-withimplementation-6"></a>

### `WithImplementation`

```csharp
internal ExpressionParameters WithImplementation( FieldImplementation implementation)
```

`Core/Component/Expression/ExpressionParameters.cs` L27–36

Local names in the expression or body  
[`_values`](ExpressionParameters.md#m-values-2) · [`ExpressionParameters`](ExpressionParameters.md#m-expressionparameters-3) · [`IsAlternateCommitment`](ExpressionParameters.md#m-isalternatecommitment-4) · [`Implementation`](ExpressionParameters.md#m-implementation-5)

<a id="m-withalternatecommitment-7"></a>

### `WithAlternateCommitment`

```csharp
internal ExpressionParameters WithAlternateCommitment()
```

`Core/Component/Expression/ExpressionParameters.cs` L38–41

Local names in the expression or body  
[`_values`](ExpressionParameters.md#m-values-2) · [`ExpressionParameters`](ExpressionParameters.md#m-expressionparameters-3) · [`IsAlternateCommitment`](ExpressionParameters.md#m-isalternatecommitment-4) · [`Implementation`](ExpressionParameters.md#m-implementation-5)

<a id="m-add-8"></a>

### `Add`

```csharp
internal ExpressionParameters Add(int index, object? value)
```

`Core/Component/Expression/ExpressionParameters.cs` L43–61

Local names in the expression or body  
[`Empty`](ExpressionParameters.md#m-empty-1) · [`_values`](ExpressionParameters.md#m-values-2) · [`ExpressionParameters`](ExpressionParameters.md#m-expressionparameters-3) · [`IsAlternateCommitment`](ExpressionParameters.md#m-isalternatecommitment-4) · [`Implementation`](ExpressionParameters.md#m-implementation-5)

<a id="m-get-9"></a>

### `Get`

```csharp
private IReadOnlyList<object?> Get(int index)
```

`Core/Component/Expression/ExpressionParameters.cs` L63

Local names in the expression or body  
[`Empty`](ExpressionParameters.md#m-empty-1) · [`_values`](ExpressionParameters.md#m-values-2)
