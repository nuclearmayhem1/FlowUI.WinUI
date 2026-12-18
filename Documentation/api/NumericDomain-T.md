# `NumericDomain<T>`

[Index](../Index.md) · [All types](../Glossary.md) · [Build an editor](../topics/fields.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component` · class

Represents permitted values, coercion and feasibility of double-backed controls.

## Declaration

```csharp
internal sealed class NumericDomain<T> where T : INumber<T>
```

`Core/Component/Field/Numeric/NumericConstraintInterpreter.cs` L150–190

**Types named in signatures**  
[`Bound<T>`](Bound-T.md)

## Members

**Implementation**  
[`_excluded`](NumericDomain-T.md#m-excluded-1) · [`_ordered`](NumericDomain-T.md#m-ordered-2) · [`Minimum`](NumericDomain-T.md#m-minimum-3) · [`Maximum`](NumericDomain-T.md#m-maximum-4) · [`IsSingleton`](NumericDomain-T.md#m-issingleton-5) · [`AllowsNaN`](NumericDomain-T.md#m-allowsnan-6) · [`SupportsDouble`](NumericDomain-T.md#m-supportsdouble-7) · [`SupportsNumberBox`](NumericDomain-T.md#m-supportsnumberbox-8) · [`HasExplicitBounds`](NumericDomain-T.md#m-hasexplicitbounds-9) · [`NumericDomain`](NumericDomain-T.md#m-numericdomain-10) · [`Coerce`](NumericDomain-T.md#m-coerce-11) · [`TryGetSlider`](NumericDomain-T.md#m-trygetslider-12)

<a id="m-excluded-1"></a>

### `_excluded`

```csharp
private readonly HashSet<T> _excluded
```

`Core/Component/Field/Numeric/NumericConstraintInterpreter.cs` L152

<a id="m-ordered-2"></a>

### `_ordered`

```csharp
private readonly bool _ordered
```

`Core/Component/Field/Numeric/NumericConstraintInterpreter.cs` L153

<a id="m-minimum-3"></a>

### `Minimum`

```csharp
internal Bound<T>? Minimum { get; }
```

`Core/Component/Field/Numeric/NumericConstraintInterpreter.cs` L154

<a id="m-maximum-4"></a>

### `Maximum`

```csharp
internal Bound<T>? Maximum { get; }
```

`Core/Component/Field/Numeric/NumericConstraintInterpreter.cs` L155

<a id="m-issingleton-5"></a>

### `IsSingleton`

```csharp
internal bool IsSingleton { get; }
```

`Core/Component/Field/Numeric/NumericConstraintInterpreter.cs` L156

Local names in the expression or body  
[`Minimum`](NumericDomain-T.md#m-minimum-3) · [`Maximum`](NumericDomain-T.md#m-maximum-4)

Expression  `Minimum is not null && Maximum is not null && Minimum.Value == Maximum.Value`

<a id="m-allowsnan-6"></a>

### `AllowsNaN`

```csharp
internal bool AllowsNaN { get; }
```

`Core/Component/Field/Numeric/NumericConstraintInterpreter.cs` L157

Local names in the expression or body  
[`_ordered`](NumericDomain-T.md#m-ordered-2)

Expression  `!_ordered && (typeof(T) == typeof(double) || typeof(T) == typeof(float) || typeof(T) == typeof(Half))`

<a id="m-supportsdouble-7"></a>

### `SupportsDouble`

```csharp
internal bool SupportsDouble { get; }
```

`Core/Component/Field/Numeric/NumericConstraintInterpreter.cs` L158

<a id="m-supportsnumberbox-8"></a>

### `SupportsNumberBox`

```csharp
internal bool SupportsNumberBox { get; }
```

`Core/Component/Field/Numeric/NumericConstraintInterpreter.cs` L159

Local names in the expression or body  
[`Minimum`](NumericDomain-T.md#m-minimum-3) · [`Maximum`](NumericDomain-T.md#m-maximum-4) · [`AllowsNaN`](NumericDomain-T.md#m-allowsnan-6) · [`SupportsDouble`](NumericDomain-T.md#m-supportsdouble-7)

<a id="m-hasexplicitbounds-9"></a>

### `HasExplicitBounds`

```csharp
internal bool HasExplicitBounds { get; }
```

`Core/Component/Field/Numeric/NumericConstraintInterpreter.cs` L160

<a id="m-numericdomain-10"></a>

### `NumericDomain`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal NumericDomain(Bound<T>? minimum, Bound<T>? maximum, HashSet<T> excluded, bool ordered, bool explicitBounds)
```

`Core/Component/Field/Numeric/NumericConstraintInterpreter.cs` L162–165

Local names in the expression or body  
[`_excluded`](NumericDomain-T.md#m-excluded-1) · [`_ordered`](NumericDomain-T.md#m-ordered-2) · [`Minimum`](NumericDomain-T.md#m-minimum-3) · [`Maximum`](NumericDomain-T.md#m-maximum-4) · [`HasExplicitBounds`](NumericDomain-T.md#m-hasexplicitbounds-9)

<a id="m-coerce-11"></a>

### `Coerce`

```csharp
internal T Coerce(T value)
```

`Core/Component/Field/Numeric/NumericConstraintInterpreter.cs` L167–179

Local names in the expression or body  
[`_excluded`](NumericDomain-T.md#m-excluded-1) · [`Minimum`](NumericDomain-T.md#m-minimum-3) · [`Maximum`](NumericDomain-T.md#m-maximum-4) · [`AllowsNaN`](NumericDomain-T.md#m-allowsnan-6)

<a id="m-trygetslider-12"></a>

### `TryGetSlider`

```csharp
internal bool TryGetSlider(out double minimum, out double maximum, out double step)
```

`Core/Component/Field/Numeric/NumericConstraintInterpreter.cs` L181–189

Local names in the expression or body  
[`Minimum`](NumericDomain-T.md#m-minimum-3) · [`Maximum`](NumericDomain-T.md#m-maximum-4) · [`IsSingleton`](NumericDomain-T.md#m-issingleton-5) · [`SupportsNumberBox`](NumericDomain-T.md#m-supportsnumberbox-8) · [`HasExplicitBounds`](NumericDomain-T.md#m-hasexplicitbounds-9)
