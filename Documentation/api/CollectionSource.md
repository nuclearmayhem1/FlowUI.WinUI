# `CollectionSource`

[Index](../Index.md) · [All types](../Glossary.md) · [Represent collections](../topics/collections.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component.Collection` · class

Checks collection source compatibility and shape.

## Declaration

```csharp
internal static class CollectionSource
```

`Core/Component/Collection/CollectionSource.cs` L10–118

**Types named in signatures**  
[`CollectionSourceSlot`](CollectionSourceSlot.md)

## Members

**Implementation**  
[`IsCollection`](CollectionSource.md#m-iscollection-1) · [`Validate`](CollectionSource.md#m-validate-2) · [`GetWritableSlot`](CollectionSource.md#m-getwritableslot-3) · [`GetArraySlot`](CollectionSource.md#m-getarrayslot-4) · [`GetGenericListSlot`](CollectionSource.md#m-getgenericlistslot-5)

<a id="m-iscollection-1"></a>

### `IsCollection`

```csharp
internal static bool IsCollection(object? source)
```

`Core/Component/Collection/CollectionSource.cs` L12–14

<a id="m-validate-2"></a>

### `Validate`

```csharp
internal static void Validate( object source, Type declaredType)
```

`Core/Component/Collection/CollectionSource.cs` L16–30

Direct throws in source include `ArgumentException`.

Local names in the expression or body  
[`IsCollection`](CollectionSource.md#m-iscollection-1)

<a id="m-getwritableslot-3"></a>

### `GetWritableSlot`

```csharp
internal static CollectionSourceSlot? GetWritableSlot( object source, IReadOnlyList<int> coordinates)
```

`Core/Component/Collection/CollectionSource.cs` L32–55

Local names in the expression or body  
[`GetArraySlot`](CollectionSource.md#m-getarrayslot-4) · [`GetGenericListSlot`](CollectionSource.md#m-getgenericlistslot-5)

<a id="m-getarrayslot-4"></a>

### `GetArraySlot`

```csharp
private static CollectionSourceSlot GetArraySlot( Array array, IReadOnlyList<int> coordinates)
```

`Core/Component/Collection/CollectionSource.cs` L57–83

Direct throws in source include `ArgumentException`, `ArgumentOutOfRangeException`.

<a id="m-getgenericlistslot-5"></a>

### `GetGenericListSlot`

```csharp
private static CollectionSourceSlot? GetGenericListSlot( object source, int index)
```

`Core/Component/Collection/CollectionSource.cs` L85–117
