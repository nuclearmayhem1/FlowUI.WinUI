# `CompositionResult`

[Index](../Index.md) · [All types](../Glossary.md) · [Compose, name and replace](../topics/composition.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component` · struct

Carries the resulting element, success status and materialization information across insertion.

## Declaration

```csharp
internal readonly struct CompositionResult
```

`Core/Component/CompositionResult.cs` L5–27

**Types named in signatures**  
[`UIElement`](UIElement.md)

## Members

**Implementation**  
[`Element`](CompositionResult.md#m-element-1) · [`Failure`](CompositionResult.md#m-failure-2) · [`IsTemporaryCollection`](CompositionResult.md#m-istemporarycollection-3) · [`IsNullMaterialization`](CompositionResult.md#m-isnullmaterialization-4) · [`IsSuccessful`](CompositionResult.md#m-issuccessful-5) · [`IsSkipped`](CompositionResult.md#m-isskipped-6) · [`CompositionResult`](CompositionResult.md#m-compositionresult-7) · [`Success`](CompositionResult.md#m-success-8) · [`Failed`](CompositionResult.md#m-failed-9)

<a id="m-element-1"></a>

### `Element`

```csharp
internal UIElement? Element { get; }
```

`Core/Component/CompositionResult.cs` L7

<a id="m-failure-2"></a>

### `Failure`

```csharp
internal Exception? Failure { get; }
```

`Core/Component/CompositionResult.cs` L8

<a id="m-istemporarycollection-3"></a>

### `IsTemporaryCollection`

```csharp
internal bool IsTemporaryCollection { get; }
```

`Core/Component/CompositionResult.cs` L9

<a id="m-isnullmaterialization-4"></a>

### `IsNullMaterialization`

```csharp
internal bool IsNullMaterialization { get; }
```

`Core/Component/CompositionResult.cs` L10

<a id="m-issuccessful-5"></a>

### `IsSuccessful`

```csharp
internal bool IsSuccessful { get; }
```

`Core/Component/CompositionResult.cs` L11

Local names in the expression or body  
[`Element`](CompositionResult.md#m-element-1) · [`Failure`](CompositionResult.md#m-failure-2)

Expression  `Element != null && Failure == null`

<a id="m-isskipped-6"></a>

### `IsSkipped`

```csharp
internal bool IsSkipped { get; }
```

`Core/Component/CompositionResult.cs` L12

Local names in the expression or body  
[`Element`](CompositionResult.md#m-element-1) · [`Failure`](CompositionResult.md#m-failure-2)

Expression  `Element == null && Failure != null`

<a id="m-compositionresult-7"></a>

### `CompositionResult`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
private CompositionResult(UIElement? element, Exception? failure, bool temporary, bool nullMaterialization)
```

`Core/Component/CompositionResult.cs` L14–20

Local names in the expression or body  
[`Element`](CompositionResult.md#m-element-1) · [`Failure`](CompositionResult.md#m-failure-2) · [`IsTemporaryCollection`](CompositionResult.md#m-istemporarycollection-3) · [`IsNullMaterialization`](CompositionResult.md#m-isnullmaterialization-4)

<a id="m-success-8"></a>

### `Success`

```csharp
internal static CompositionResult Success(UIElement element, bool temporary = false, bool nullMaterialization = false)
```

`Core/Component/CompositionResult.cs` L22–23

Direct throws in source include `ArgumentNullException`.

<a id="m-failed-9"></a>

### `Failed`

```csharp
internal static CompositionResult Failed(Exception failure)
```

`Core/Component/CompositionResult.cs` L25–26
