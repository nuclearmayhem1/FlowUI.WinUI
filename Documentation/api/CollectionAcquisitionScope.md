# `CollectionAcquisitionScope`

[Index](../Index.md) · [All types](../Glossary.md) · [Represent collections](../topics/collections.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component.Collection` · class

Carries ownership bookkeeping while resolving a collection.

## Declaration

```csharp
internal sealed class CollectionAcquisitionScope : IDisposable
```

`Core/Component/Collection/CollectionAcquisitionScope.cs` L6–40

**Types named in signatures**  
[`CollectionAcquisitions`](CollectionAcquisitions.md) · [`UIContainer`](UIContainer.md) · [`UIElement`](UIElement.md)

## Members

**Implementation**  
[`_current`](CollectionAcquisitionScope.md#m-current-1) · [`_previous`](CollectionAcquisitionScope.md#m-previous-2) · [`CollectionAcquisitionScope`](CollectionAcquisitionScope.md#m-collectionacquisitionscope-3) · [`ObserveConstruction`](CollectionAcquisitionScope.md#m-observeconstruction-4) · [`ValidateAcquisition`](CollectionAcquisitionScope.md#m-validateacquisition-5) · [`ValidateSubrootAcquisition`](CollectionAcquisitionScope.md#m-validatesubrootacquisition-6) · [`Observe`](CollectionAcquisitionScope.md#m-observe-7) · [`Dispose`](CollectionAcquisitionScope.md#m-dispose-8)

<a id="m-current-1"></a>

### `_current`

```csharp
[ThreadStatic] private static CollectionAcquisitions? _current
```

`Core/Component/Collection/CollectionAcquisitionScope.cs` L8–9

<a id="m-previous-2"></a>

### `_previous`

```csharp
private readonly CollectionAcquisitions? _previous
```

`Core/Component/Collection/CollectionAcquisitionScope.cs` L11

<a id="m-collectionacquisitionscope-3"></a>

### `CollectionAcquisitionScope`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal CollectionAcquisitionScope( CollectionAcquisitions acquisitions)
```

`Core/Component/Collection/CollectionAcquisitionScope.cs` L13–18

Local names in the expression or body  
[`_current`](CollectionAcquisitionScope.md#m-current-1) · [`_previous`](CollectionAcquisitionScope.md#m-previous-2)

<a id="m-observeconstruction-4"></a>

### `ObserveConstruction`

```csharp
internal static void ObserveConstruction(UIElement element)
```

`Core/Component/Collection/CollectionAcquisitionScope.cs` L20–21

Local names in the expression or body  
[`_current`](CollectionAcquisitionScope.md#m-current-1)

<a id="m-validateacquisition-5"></a>

### `ValidateAcquisition`

```csharp
internal static void ValidateAcquisition( UIElement element, UIElement owner)
```

`Core/Component/Collection/CollectionAcquisitionScope.cs` L23–26

Local names in the expression or body  
[`_current`](CollectionAcquisitionScope.md#m-current-1)

<a id="m-validatesubrootacquisition-6"></a>

### `ValidateSubrootAcquisition`

```csharp
internal static void ValidateSubrootAcquisition( UIElement element, UIElement owner)
```

`Core/Component/Collection/CollectionAcquisitionScope.cs` L28–31

Local names in the expression or body  
[`_current`](CollectionAcquisitionScope.md#m-current-1)

<a id="m-observe-7"></a>

### `Observe`

```csharp
internal static void Observe( UIElement element, UIContainer parent)
```

`Core/Component/Collection/CollectionAcquisitionScope.cs` L33–36

Local names in the expression or body  
[`_current`](CollectionAcquisitionScope.md#m-current-1)

<a id="m-dispose-8"></a>

### `Dispose`

```csharp
public void Dispose()
```

`Core/Component/Collection/CollectionAcquisitionScope.cs` L38–39

Local names in the expression or body  
[`_current`](CollectionAcquisitionScope.md#m-current-1) · [`_previous`](CollectionAcquisitionScope.md#m-previous-2)
