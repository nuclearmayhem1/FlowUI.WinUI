# `PrimitiveSolutions`

[Index](../Index.md) · [All types](../Glossary.md) · [Choose a representation](../topics/solutions.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Solutions` · class

Built-in scalar displays and the declared result types expected by public overloads.

## Declaration

```csharp
public static class PrimitiveSolutions
```

`Solutions/PrimitiveSolutions.cs` L10–114

**Types named in signatures**  
[`SolutionDeclaration`](SolutionDeclaration.md) · [`SolutionDeclaration<TResult>`](SolutionDeclaration-TResult.md) · [`SolutionDeclaration<TSource, TResult>`](SolutionDeclaration-TSource-TResult.md) · [`UIIndicator`](UIIndicator.md) · [`UIText`](UIText.md)

## Members

**Public and protected**  
[`Boolean`](PrimitiveSolutions.md#m-boolean-1) · [`String`](PrimitiveSolutions.md#m-string-2) · [`Char`](PrimitiveSolutions.md#m-char-3) · [`Byte`](PrimitiveSolutions.md#m-byte-4) · [`SByte`](PrimitiveSolutions.md#m-sbyte-5) · [`Int16`](PrimitiveSolutions.md#m-int16-6) · [`UInt16`](PrimitiveSolutions.md#m-uint16-7) · [`Int32`](PrimitiveSolutions.md#m-int32-8) · [`UInt32`](PrimitiveSolutions.md#m-uint32-9) · [`Int64`](PrimitiveSolutions.md#m-int64-10) · [`UInt64`](PrimitiveSolutions.md#m-uint64-11) · [`IntPtr`](PrimitiveSolutions.md#m-intptr-12) · [`UIntPtr`](PrimitiveSolutions.md#m-uintptr-13) · [`Single`](PrimitiveSolutions.md#m-single-14) · [`Double`](PrimitiveSolutions.md#m-double-15) · [`Decimal`](PrimitiveSolutions.md#m-decimal-16) · [`Half`](PrimitiveSolutions.md#m-half-17) · [`Int128`](PrimitiveSolutions.md#m-int128-18) · [`UInt128`](PrimitiveSolutions.md#m-uint128-19) · [`BigInteger`](PrimitiveSolutions.md#m-biginteger-20) · [`Enum`](PrimitiveSolutions.md#m-enum-21) · [`DateTime`](PrimitiveSolutions.md#m-datetime-22) · [`DateTimeOffset`](PrimitiveSolutions.md#m-datetimeoffset-23) · [`DateOnly`](PrimitiveSolutions.md#m-dateonly-24) · [`TimeOnly`](PrimitiveSolutions.md#m-timeonly-25) · [`TimeSpan`](PrimitiveSolutions.md#m-timespan-26) · [`Guid`](PrimitiveSolutions.md#m-guid-27)

**Implementation**  
[`Textual`](PrimitiveSolutions.md#m-textual-28) · [`Numeric`](PrimitiveSolutions.md#m-numeric-29)

<a id="m-boolean-1"></a>

### `Boolean`

```csharp
public static SolutionDeclaration<bool, UIIndicator> Boolean { get; }
```

`Solutions/PrimitiveSolutions.cs` L12–15

<a id="m-string-2"></a>

### `String`

```csharp
public static SolutionDeclaration<string, UIText> String { get; }
```

`Solutions/PrimitiveSolutions.cs` L17–20

<a id="m-char-3"></a>

### `Char`

```csharp
public static SolutionDeclaration<char, UIText> Char { get; }
```

`Solutions/PrimitiveSolutions.cs` L22–25

<a id="m-byte-4"></a>

### `Byte`

```csharp
public static SolutionDeclaration<byte, UIText> Byte { get; }
```

`Solutions/PrimitiveSolutions.cs` L27–28

Local names in the expression or body  
[`Numeric`](PrimitiveSolutions.md#m-numeric-29)

<a id="m-sbyte-5"></a>

### `SByte`

```csharp
public static SolutionDeclaration<sbyte, UIText> SByte { get; }
```

`Solutions/PrimitiveSolutions.cs` L30–31

Local names in the expression or body  
[`Numeric`](PrimitiveSolutions.md#m-numeric-29)

<a id="m-int16-6"></a>

### `Int16`

```csharp
public static SolutionDeclaration<short, UIText> Int16 { get; }
```

`Solutions/PrimitiveSolutions.cs` L33–34

Local names in the expression or body  
[`Numeric`](PrimitiveSolutions.md#m-numeric-29)

<a id="m-uint16-7"></a>

### `UInt16`

```csharp
public static SolutionDeclaration<ushort, UIText> UInt16 { get; }
```

`Solutions/PrimitiveSolutions.cs` L36–37

Local names in the expression or body  
[`Numeric`](PrimitiveSolutions.md#m-numeric-29)

<a id="m-int32-8"></a>

### `Int32`

```csharp
public static SolutionDeclaration<int, UIText> Int32 { get; }
```

`Solutions/PrimitiveSolutions.cs` L39–40

Local names in the expression or body  
[`Numeric`](PrimitiveSolutions.md#m-numeric-29)

<a id="m-uint32-9"></a>

### `UInt32`

```csharp
public static SolutionDeclaration<uint, UIText> UInt32 { get; }
```

`Solutions/PrimitiveSolutions.cs` L42–43

Local names in the expression or body  
[`Numeric`](PrimitiveSolutions.md#m-numeric-29)

<a id="m-int64-10"></a>

### `Int64`

```csharp
public static SolutionDeclaration<long, UIText> Int64 { get; }
```

`Solutions/PrimitiveSolutions.cs` L45–46

Local names in the expression or body  
[`Numeric`](PrimitiveSolutions.md#m-numeric-29)

<a id="m-uint64-11"></a>

### `UInt64`

```csharp
public static SolutionDeclaration<ulong, UIText> UInt64 { get; }
```

`Solutions/PrimitiveSolutions.cs` L48–49

Local names in the expression or body  
[`Numeric`](PrimitiveSolutions.md#m-numeric-29)

<a id="m-intptr-12"></a>

### `IntPtr`

```csharp
public static SolutionDeclaration<nint, UIText> IntPtr { get; }
```

`Solutions/PrimitiveSolutions.cs` L51–52

Local names in the expression or body  
[`Numeric`](PrimitiveSolutions.md#m-numeric-29)

<a id="m-uintptr-13"></a>

### `UIntPtr`

```csharp
public static SolutionDeclaration<nuint, UIText> UIntPtr { get; }
```

`Solutions/PrimitiveSolutions.cs` L54–55

Local names in the expression or body  
[`Numeric`](PrimitiveSolutions.md#m-numeric-29)

<a id="m-single-14"></a>

### `Single`

```csharp
public static SolutionDeclaration<float, UIText> Single { get; }
```

`Solutions/PrimitiveSolutions.cs` L57–58

Local names in the expression or body  
[`Numeric`](PrimitiveSolutions.md#m-numeric-29)

<a id="m-double-15"></a>

### `Double`

```csharp
public static SolutionDeclaration<double, UIText> Double { get; }
```

`Solutions/PrimitiveSolutions.cs` L60–61

Local names in the expression or body  
[`Numeric`](PrimitiveSolutions.md#m-numeric-29)

<a id="m-decimal-16"></a>

### `Decimal`

```csharp
public static SolutionDeclaration<decimal, UIText> Decimal { get; }
```

`Solutions/PrimitiveSolutions.cs` L63–64

Local names in the expression or body  
[`Numeric`](PrimitiveSolutions.md#m-numeric-29)

<a id="m-half-17"></a>

### `Half`

```csharp
public static SolutionDeclaration<Half, UIText> Half { get; }
```

`Solutions/PrimitiveSolutions.cs` L66–67

Local names in the expression or body  
[`Numeric`](PrimitiveSolutions.md#m-numeric-29)

<a id="m-int128-18"></a>

### `Int128`

```csharp
public static SolutionDeclaration<Int128, UIText> Int128 { get; }
```

`Solutions/PrimitiveSolutions.cs` L69–70

Local names in the expression or body  
[`Numeric`](PrimitiveSolutions.md#m-numeric-29)

<a id="m-uint128-19"></a>

### `UInt128`

```csharp
public static SolutionDeclaration<UInt128, UIText> UInt128 { get; }
```

`Solutions/PrimitiveSolutions.cs` L72–73

Local names in the expression or body  
[`Numeric`](PrimitiveSolutions.md#m-numeric-29)

<a id="m-biginteger-20"></a>

### `BigInteger`

```csharp
public static SolutionDeclaration<BigInteger, UIText> BigInteger { get; }
```

`Solutions/PrimitiveSolutions.cs` L75–76

Local names in the expression or body  
[`Numeric`](PrimitiveSolutions.md#m-numeric-29)

<a id="m-enum-21"></a>

### `Enum`

```csharp
public static SolutionDeclaration<UIText> Enum { get; }
```

`Solutions/PrimitiveSolutions.cs` L78–82

<a id="m-datetime-22"></a>

### `DateTime`

```csharp
public static SolutionDeclaration<DateTime, UIText> DateTime { get; }
```

`Solutions/PrimitiveSolutions.cs` L84–85

Local names in the expression or body  
[`Textual`](PrimitiveSolutions.md#m-textual-28)

<a id="m-datetimeoffset-23"></a>

### `DateTimeOffset`

```csharp
public static SolutionDeclaration<DateTimeOffset, UIText> DateTimeOffset { get; }
```

`Solutions/PrimitiveSolutions.cs` L87–88

Local names in the expression or body  
[`Textual`](PrimitiveSolutions.md#m-textual-28)

<a id="m-dateonly-24"></a>

### `DateOnly`

```csharp
public static SolutionDeclaration<DateOnly, UIText> DateOnly { get; }
```

`Solutions/PrimitiveSolutions.cs` L90–91

Local names in the expression or body  
[`Textual`](PrimitiveSolutions.md#m-textual-28)

<a id="m-timeonly-25"></a>

### `TimeOnly`

```csharp
public static SolutionDeclaration<TimeOnly, UIText> TimeOnly { get; }
```

`Solutions/PrimitiveSolutions.cs` L93–94

Local names in the expression or body  
[`Textual`](PrimitiveSolutions.md#m-textual-28)

<a id="m-timespan-26"></a>

### `TimeSpan`

```csharp
public static SolutionDeclaration<TimeSpan, UIText> TimeSpan { get; }
```

`Solutions/PrimitiveSolutions.cs` L96–97

Local names in the expression or body  
[`Textual`](PrimitiveSolutions.md#m-textual-28)

<a id="m-guid-27"></a>

### `Guid`

```csharp
public static SolutionDeclaration<Guid, UIText> Guid { get; }
```

`Solutions/PrimitiveSolutions.cs` L99–100

Local names in the expression or body  
[`Textual`](PrimitiveSolutions.md#m-textual-28)

<a id="m-textual-28"></a>

### `Textual`

```csharp
private static SolutionDeclaration<T, UIText> Textual<T>(string name) where T : struct
```

`Solutions/PrimitiveSolutions.cs` L102–106

<a id="m-numeric-29"></a>

### `Numeric`

```csharp
private static SolutionDeclaration<T, UIText> Numeric<T>(string name) where T : struct, IFormattable
```

`Solutions/PrimitiveSolutions.cs` L108–113
