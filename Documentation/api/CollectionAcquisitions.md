# `CollectionAcquisitions`

[Index](../Index.md) · [All types](../Glossary.md) · [Represent collections](../topics/collections.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component.Collection` · class

Tracks acquired elements against their parent and ownership version for safe release.

Nested declarations  
[`CollectionAcquisitions.Acquisition`](CollectionAcquisitions-Acquisition.md)

## Declaration

```csharp
internal sealed class CollectionAcquisitions
```

`Core/Component/Collection/CollectionAcquisitions.cs` L7–154

**Types named in signatures**  
[`UIContainer`](UIContainer.md) · [`UIElement`](UIElement.md)

## Members

**Implementation**  
[`_sources`](CollectionAcquisitions.md#m-sources-1) · [`_generated`](CollectionAcquisitions.md#m-generated-2) · [`_acquired`](CollectionAcquisitions.md#m-acquired-3) · [`Register`](CollectionAcquisitions.md#m-register-4) · [`RegisterGenerated`](CollectionAcquisitions.md#m-registergenerated-5) · [`ValidateAcquisition`](CollectionAcquisitions.md#m-validateacquisition-6) · [`ValidateSubrootAcquisition`](CollectionAcquisitions.md#m-validatesubrootacquisition-7) · [`ObserveAcquisition`](CollectionAcquisitions.md#m-observeacquisition-8) · [`ValidatePresentation`](CollectionAcquisitions.md#m-validatepresentation-9) · [`Release`](CollectionAcquisitions.md#m-release-10)

<a id="m-sources-1"></a>

### `_sources`

```csharp
private readonly HashSet<UIElement> _sources
```

`Core/Component/Collection/CollectionAcquisitions.cs` L13–14

<a id="m-generated-2"></a>

### `_generated`

```csharp
private readonly HashSet<UIElement> _generated
```

`Core/Component/Collection/CollectionAcquisitions.cs` L16–17

<a id="m-acquired-3"></a>

### `_acquired`

```csharp
private readonly Dictionary<UIElement, Acquisition> _acquired
```

`Core/Component/Collection/CollectionAcquisitions.cs` L19–20

<a id="m-register-4"></a>

### `Register`

```csharp
internal void Register(UIElement element)
```

`Core/Component/Collection/CollectionAcquisitions.cs` L22–27

Local names in the expression or body  
[`_sources`](CollectionAcquisitions.md#m-sources-1)

<a id="m-registergenerated-5"></a>

### `RegisterGenerated`

```csharp
internal void RegisterGenerated(UIElement element)
```

`Core/Component/Collection/CollectionAcquisitions.cs` L29–30

Local names in the expression or body  
[`_generated`](CollectionAcquisitions.md#m-generated-2)

<a id="m-validateacquisition-6"></a>

### `ValidateAcquisition`

```csharp
internal void ValidateAcquisition( UIElement element, UIElement owner)
```

`Core/Component/Collection/CollectionAcquisitions.cs` L32–46

Direct throws in source include `LogicalContractException`.

Local names in the expression or body  
[`_sources`](CollectionAcquisitions.md#m-sources-1) · [`_generated`](CollectionAcquisitions.md#m-generated-2)

<a id="m-validatesubrootacquisition-7"></a>

### `ValidateSubrootAcquisition`

```csharp
internal void ValidateSubrootAcquisition( UIElement element, UIElement owner)
```

`Core/Component/Collection/CollectionAcquisitions.cs` L48–58

Direct throws in source include `LogicalContractException`.

Local names in the expression or body  
[`_sources`](CollectionAcquisitions.md#m-sources-1)

<a id="m-observeacquisition-8"></a>

### `ObserveAcquisition`

```csharp
internal void ObserveAcquisition( UIElement element, UIContainer parent)
```

`Core/Component/Collection/CollectionAcquisitions.cs` L60–71

Local names in the expression or body  
[`_sources`](CollectionAcquisitions.md#m-sources-1) · [`_generated`](CollectionAcquisitions.md#m-generated-2) · [`_acquired`](CollectionAcquisitions.md#m-acquired-3)

<a id="m-validatepresentation-9"></a>

### `ValidatePresentation`

```csharp
internal void ValidatePresentation(UIElement presentation)
```

`Core/Component/Collection/CollectionAcquisitions.cs` L73–107

Direct throws in source include `LogicalContractException`.

Local names in the expression or body  
[`_sources`](CollectionAcquisitions.md#m-sources-1) · [`_generated`](CollectionAcquisitions.md#m-generated-2) · [`_acquired`](CollectionAcquisitions.md#m-acquired-3)

<a id="m-release-10"></a>

### `Release`

```csharp
internal void Release()
```

`Core/Component/Collection/CollectionAcquisitions.cs` L109–153

Direct throws in source include `LogicalContractException`, `AggregateException`.

Local names in the expression or body  
[`_sources`](CollectionAcquisitions.md#m-sources-1) · [`_generated`](CollectionAcquisitions.md#m-generated-2) · [`_acquired`](CollectionAcquisitions.md#m-acquired-3)
