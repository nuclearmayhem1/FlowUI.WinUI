# `Convention`

[Index](../Index.md) · [All types](../Glossary.md) · [Apply reusable styles](../topics/styling.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Descriptive metadata recorded for a stylesheet rule.

## Declaration

```csharp
public sealed class Convention
```

`Core/Presentation/Convention.cs` L6–56

## Members

**Public and protected**  
[`Order`](Convention.md#m-order-1) · [`ComponentType`](Convention.md#m-componenttype-2) · [`NativeType`](Convention.md#m-nativetype-3) · [`HasLogicalConfiguration`](Convention.md#m-haslogicalconfiguration-4) · [`HasNativeConfiguration`](Convention.md#m-hasnativeconfiguration-5) · [`TemplateName`](Convention.md#m-templatename-6) · [`NativeTag`](Convention.md#m-nativetag-7) · [`HasPredicate`](Convention.md#m-haspredicate-8) · [`Explanation`](Convention.md#m-explanation-9) · [`Data`](Convention.md#m-data-11) · [`AddData`](Convention.md#m-adddata-13)

**Implementation**  
[`_data`](Convention.md#m-data-10) · [`Convention`](Convention.md#m-convention-12)

<a id="m-order-1"></a>

### `Order`

```csharp
public int Order { get; }
```

`Core/Presentation/Convention.cs` L8

<a id="m-componenttype-2"></a>

### `ComponentType`

```csharp
public Type? ComponentType { get; }
```

`Core/Presentation/Convention.cs` L9

<a id="m-nativetype-3"></a>

### `NativeType`

```csharp
public Type? NativeType { get; }
```

`Core/Presentation/Convention.cs` L10

<a id="m-haslogicalconfiguration-4"></a>

### `HasLogicalConfiguration`

```csharp
public bool HasLogicalConfiguration { get; }
```

`Core/Presentation/Convention.cs` L12

<a id="m-hasnativeconfiguration-5"></a>

### `HasNativeConfiguration`

```csharp
public bool HasNativeConfiguration { get; }
```

`Core/Presentation/Convention.cs` L13

<a id="m-templatename-6"></a>

### `TemplateName`

```csharp
public string? TemplateName { get; }
```

`Core/Presentation/Convention.cs` L14

<a id="m-nativetag-7"></a>

### `NativeTag`

```csharp
public string? NativeTag { get; }
```

`Core/Presentation/Convention.cs` L15

<a id="m-haspredicate-8"></a>

### `HasPredicate`

```csharp
public bool HasPredicate { get; }
```

`Core/Presentation/Convention.cs` L16

<a id="m-explanation-9"></a>

### `Explanation`

```csharp
public string Explanation { get; }
```

`Core/Presentation/Convention.cs` L17

<a id="m-data-11"></a>

### `Data`

```csharp
public IReadOnlyList<object> Data { get; }
```

`Core/Presentation/Convention.cs` L21

<a id="m-adddata-13"></a>

### `AddData`

```csharp
public Convention AddData(object data)
```

`Core/Presentation/Convention.cs` L48–55

Local names in the expression or body  
[`_data`](Convention.md#m-data-10)

<a id="m-data-10"></a>

### `_data`

```csharp
private readonly List<object> _data
```

`Core/Presentation/Convention.cs` L19

<a id="m-convention-12"></a>

### `Convention`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal Convention( int order, Type? nativeType, string? templateName, bool hasPredicate, string explanation, Type? componentType = null, bool hasLogicalConfiguration = false, bool hasNativeConfiguration = true, string? nativeTag = null)
```

`Core/Presentation/Convention.cs` L23–46

Local names in the expression or body  
[`Order`](Convention.md#m-order-1) · [`ComponentType`](Convention.md#m-componenttype-2) · [`NativeType`](Convention.md#m-nativetype-3) · [`HasLogicalConfiguration`](Convention.md#m-haslogicalconfiguration-4) · [`HasNativeConfiguration`](Convention.md#m-hasnativeconfiguration-5) · [`TemplateName`](Convention.md#m-templatename-6) · [`NativeTag`](Convention.md#m-nativetag-7) · [`HasPredicate`](Convention.md#m-haspredicate-8) · [`Explanation`](Convention.md#m-explanation-9) · [`_data`](Convention.md#m-data-10) · [`Data`](Convention.md#m-data-11)
