# `CollectionSourceCloner`

[Index](../Index.md) · [All types](../Glossary.md) · [Represent collections](../topics/collections.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component.Collection` · class

Applies collection-specific cloning and member handling.

## Declaration

```csharp
internal sealed class CollectionSourceCloner
```

`Core/Component/Collection/CollectionSourceCloner.cs` L9–121

## Members

**Implementation**  
[`_clones`](CollectionSourceCloner.md#m-clones-1) · [`_active`](CollectionSourceCloner.md#m-active-2) · [`Clone`](CollectionSourceCloner.md#m-clone-3) · [`CloneValue`](CollectionSourceCloner.md#m-clonevalue-4) · [`CloneArray`](CollectionSourceCloner.md#m-clonearray-5) · [`CloneList`](CollectionSourceCloner.md#m-clonelist-6)

<a id="m-clones-1"></a>

### `_clones`

```csharp
private readonly Dictionary<object, object> _clones
```

`Core/Component/Collection/CollectionSourceCloner.cs` L11–12

<a id="m-active-2"></a>

### `_active`

```csharp
private readonly HashSet<object> _active
```

`Core/Component/Collection/CollectionSourceCloner.cs` L14–15

<a id="m-clone-3"></a>

### `Clone`

```csharp
internal static object Clone( object source, Type declaredType)
```

`Core/Component/Collection/CollectionSourceCloner.cs` L17–29

Local names in the expression or body  
[`CloneValue`](CollectionSourceCloner.md#m-clonevalue-4)

<a id="m-clonevalue-4"></a>

### `CloneValue`

```csharp
private object? CloneValue(object? source)
```

`Core/Component/Collection/CollectionSourceCloner.cs` L31–73

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_clones`](CollectionSourceCloner.md#m-clones-1) · [`_active`](CollectionSourceCloner.md#m-active-2) · [`CloneArray`](CollectionSourceCloner.md#m-clonearray-5) · [`CloneList`](CollectionSourceCloner.md#m-clonelist-6)

<a id="m-clonearray-5"></a>

### `CloneArray`

```csharp
private Array CloneArray(Array source)
```

`Core/Component/Collection/CollectionSourceCloner.cs` L75–90

Local names in the expression or body  
[`Clone`](CollectionSourceCloner.md#m-clone-3) · [`CloneValue`](CollectionSourceCloner.md#m-clonevalue-4)

<a id="m-clonelist-6"></a>

### `CloneList`

```csharp
private object CloneList(object source)
```

`Core/Component/Collection/CollectionSourceCloner.cs` L92–120

Direct throws in source include `NotSupportedException`.

Local names in the expression or body  
[`CloneValue`](CollectionSourceCloner.md#m-clonevalue-4)
