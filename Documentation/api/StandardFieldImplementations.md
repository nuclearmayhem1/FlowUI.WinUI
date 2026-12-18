# `StandardFieldImplementations`

[Index](../Index.md) · [All types](../Glossary.md) · [Build an editor](../topics/fields.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component.Field` · class

Built-in editor families, including text, numbers, enum, bool, temporal and nullable values.

Nested declarations  
[`StandardFieldImplementations.Parser<T>`](StandardFieldImplementations-Parser-T.md)

## Declaration

```csharp
internal static partial class StandardFieldImplementations
```

`Core/Component/Field/Standard/BooleanFieldImplementations.cs` L11–22  
`Core/Component/Field/Standard/EnumFieldImplementations.cs` L11–31  
`Core/Component/Field/Standard/NullableFieldImplementations.cs` L11–59  
`Core/Component/Field/Standard/NumericFieldImplementations.cs` L11–94  
`Core/Component/Field/Standard/StandardFieldImplementations.cs` L11–36  
`Core/Component/Field/Standard/TemporalFieldImplementations.cs` L11–19  
`Core/Component/Field/Standard/TextualFieldImplementations.cs` L11–39

**Types named in signatures**  
[`FieldContext<T>`](FieldContext-T.md) · [`FieldImplementation`](FieldImplementation.md) · [`FieldImplementation<T>`](FieldImplementation-T.md) · [`NumericDomain<T>`](NumericDomain-T.md) · [`PreparedFieldImplementation`](PreparedFieldImplementation.md) · [`PreparedFieldImplementation<T>`](PreparedFieldImplementation-T.md) · [`UIElement`](UIElement.md) · [`UITextBox`](UITextBox.md)

## Members

**Implementation**  
[`BooleanImplementation`](StandardFieldImplementations.md#m-booleanimplementation-1) · [`EnumImplementation`](StandardFieldImplementations.md#m-enumimplementation-2) · [`WrapNullable`](StandardFieldImplementations.md#m-wrapnullable-3) · [`WrapReference`](StandardFieldImplementations.md#m-wrapreference-4) · [`Presence`](StandardFieldImplementations.md#m-presence-5) · [`Numeric`](StandardFieldImplementations.md#m-numeric-6) · [`NumericImplementation`](StandardFieldImplementations.md#m-numericimplementation-7) · [`TryConvertNumericEdit`](StandardFieldImplementations.md#m-tryconvertnumericedit-8) · [`NumericRepresentation`](StandardFieldImplementations.md#m-numericrepresentation-9) · [`Resolve`](StandardFieldImplementations.md#m-resolve-10) · [`Prepared`](StandardFieldImplementations.md#m-prepared-11) · [`Temporal`](StandardFieldImplementations.md#m-temporal-12) · [`TextImplementation`](StandardFieldImplementations.md#m-textimplementation-13) · [`TextRepresentation`](StandardFieldImplementations.md#m-textrepresentation-14)

<a id="m-booleanimplementation-1"></a>

### `BooleanImplementation`

```csharp
private static FieldImplementation<bool> BooleanImplementation()
```

`Core/Component/Field/Standard/BooleanFieldImplementations.cs` L13–21

<a id="m-enumimplementation-2"></a>

### `EnumImplementation`

```csharp
private static FieldImplementation<T> EnumImplementation<T>() where T : struct, Enum
```

`Core/Component/Field/Standard/EnumFieldImplementations.cs` L13–30

<a id="m-wrapnullable-3"></a>

### `WrapNullable`

```csharp
private static FieldImplementation<T?> WrapNullable<T>(FieldImplementation implementation) where T : struct
```

`Core/Component/Field/Standard/NullableFieldImplementations.cs` L13–14

<a id="m-wrapreference-4"></a>

### `WrapReference`

```csharp
private static FieldImplementation<T> WrapReference<T>(FieldImplementation<T> implementation, T initial) where T : class
```

`Core/Component/Field/Standard/NullableFieldImplementations.cs` L15–16

<a id="m-presence-5"></a>

### `Presence`

```csharp
private static FieldImplementation<TOuter> Presence<TOuter,T>(FieldImplementation<T> implementation, Func<TOuter,bool> has, Func<TOuter,T> unwrap, Func<T,TOuter> wrap, TOuter absent, T initial)
```

`Core/Component/Field/Standard/NullableFieldImplementations.cs` L18–58

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`Prepared`](StandardFieldImplementations.md#m-prepared-11)

<a id="m-numeric-6"></a>

### `Numeric`

```csharp
private static FieldImplementation? Numeric(Type type)
```

`Core/Component/Field/Standard/NumericFieldImplementations.cs` L13–31

Local names in the expression or body  
[`NumericImplementation`](StandardFieldImplementations.md#m-numericimplementation-7)

<a id="m-numericimplementation-7"></a>

### `NumericImplementation`

```csharp
private static FieldImplementation<T> NumericImplementation<T>() where T : INumber<T>
```

`Core/Component/Field/Standard/NumericFieldImplementations.cs` L32–33

Local names in the expression or body  
[`NumericRepresentation`](StandardFieldImplementations.md#m-numericrepresentation-9) · [`Prepared`](StandardFieldImplementations.md#m-prepared-11)

<a id="m-tryconvertnumericedit-8"></a>

### `TryConvertNumericEdit`

```csharp
internal static bool TryConvertNumericEdit<T>(double value, out T result) where T : INumber<T>
```

`Core/Component/Field/Standard/NumericFieldImplementations.cs` L35–64

<a id="m-numericrepresentation-9"></a>

### `NumericRepresentation`

```csharp
private static UIElement NumericRepresentation<T>(FieldContext<T> c, bool editable, NumericDomain<T> domain) where T : INumber<T>
```

`Core/Component/Field/Standard/NumericFieldImplementations.cs` L66–93

Local names in the expression or body  
[`TryConvertNumericEdit`](StandardFieldImplementations.md#m-tryconvertnumericedit-8) · [`TextRepresentation`](StandardFieldImplementations.md#m-textrepresentation-14)

<a id="m-resolve-10"></a>

### `Resolve`

```csharp
internal static FieldImplementation? Resolve(Type type)
```

`Core/Component/Field/Standard/StandardFieldImplementations.cs` L13–31

Local names in the expression or body  
[`BooleanImplementation`](StandardFieldImplementations.md#m-booleanimplementation-1) · [`EnumImplementation`](StandardFieldImplementations.md#m-enumimplementation-2) · [`WrapNullable`](StandardFieldImplementations.md#m-wrapnullable-3) · [`Numeric`](StandardFieldImplementations.md#m-numeric-6) · [`Temporal`](StandardFieldImplementations.md#m-temporal-12) · [`TextImplementation`](StandardFieldImplementations.md#m-textimplementation-13)

<a id="m-prepared-11"></a>

### `Prepared`

```csharp
private static PreparedFieldImplementation<T> Prepared<T>(Func<FieldContext<T>, bool, UIElement> factory, Func<T,T>? coerce = null)
```

`Core/Component/Field/Standard/StandardFieldImplementations.cs` L33–34

<a id="m-temporal-12"></a>

### `Temporal`

```csharp
private static FieldImplementation? Temporal(Type type)
```

`Core/Component/Field/Standard/TemporalFieldImplementations.cs` L13–18

<a id="m-textimplementation-13"></a>

### `TextImplementation`

```csharp
private static FieldImplementation<T> TextImplementation<T>(Func<T,string> format, Parser<T> parse, int maxLength = 0)
```

`Core/Component/Field/Standard/TextualFieldImplementations.cs` L14–15

Local names in the expression or body  
[`TextRepresentation`](StandardFieldImplementations.md#m-textrepresentation-14)

<a id="m-textrepresentation-14"></a>

### `TextRepresentation`

```csharp
private static UITextBox TextRepresentation<T>(FieldContext<T> c, bool editable, Func<T,string> format, Parser<T> parse, int maxLength = 0)
```

`Core/Component/Field/Standard/TextualFieldImplementations.cs` L17–38
