# `CollectionSourceSlot`

[Index](../Index.md) · [All types](../Glossary.md) · [Represent collections](../topics/collections.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component.Collection` · class

Identifies a source position for access and possible materialization.

## Declaration

```csharp
internal sealed class CollectionSourceSlot
```

`Core/Component/Collection/CollectionSourceSlot.cs` L6–22

## Members

**Implementation**  
[`_read`](CollectionSourceSlot.md#m-read-1) · [`_write`](CollectionSourceSlot.md#m-write-2) · [`CollectionSourceSlot`](CollectionSourceSlot.md#m-collectionsourceslot-3) · [`Read`](CollectionSourceSlot.md#m-read-4) · [`Write`](CollectionSourceSlot.md#m-write-5)

<a id="m-read-1"></a>

### `_read`

```csharp
private readonly Func<object?> _read
```

`Core/Component/Collection/CollectionSourceSlot.cs` L8

<a id="m-write-2"></a>

### `_write`

```csharp
private readonly Action<object?> _write
```

`Core/Component/Collection/CollectionSourceSlot.cs` L9

<a id="m-collectionsourceslot-3"></a>

### `CollectionSourceSlot`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal CollectionSourceSlot( Func<object?> read, Action<object?> write)
```

`Core/Component/Collection/CollectionSourceSlot.cs` L11–17

Local names in the expression or body  
[`_read`](CollectionSourceSlot.md#m-read-1) · [`_write`](CollectionSourceSlot.md#m-write-2)

<a id="m-read-4"></a>

### `Read`

```csharp
internal object? Read()
```

`Core/Component/Collection/CollectionSourceSlot.cs` L19

Local names in the expression or body  
[`_read`](CollectionSourceSlot.md#m-read-1)

<a id="m-write-5"></a>

### `Write`

```csharp
internal void Write(object? value)
```

`Core/Component/Collection/CollectionSourceSlot.cs` L21

Local names in the expression or body  
[`_write`](CollectionSourceSlot.md#m-write-2)
