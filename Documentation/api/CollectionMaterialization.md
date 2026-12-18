# `CollectionMaterialization`

[Index](../Index.md) · [All types](../Glossary.md) · [Represent collections](../topics/collections.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component.Collection` · class

Stages writable source-slot assignments during unconfigured element materialization.

Nested declarations  
[`CollectionMaterialization.Assignment`](CollectionMaterialization-Assignment.md)

## Declaration

```csharp
internal sealed class CollectionMaterialization
```

`Core/Component/Collection/CollectionMaterialization.cs` L7–110

**Types named in signatures**  
[`CollectionSourceSlot`](CollectionSourceSlot.md) · [`UIElement`](UIElement.md)

## Members

**Implementation**  
[`_assignments`](CollectionMaterialization.md#m-assignments-1) · [`_materialized`](CollectionMaterialization.md#m-materialized-2) · [`GetKey`](CollectionMaterialization.md#m-getkey-3) · [`Find`](CollectionMaterialization.md#m-find-4) · [`Stage`](CollectionMaterialization.md#m-stage-5) · [`Commit`](CollectionMaterialization.md#m-commit-6)

<a id="m-assignments-1"></a>

### `_assignments`

```csharp
private readonly List<Assignment> _assignments
```

`Core/Component/Collection/CollectionMaterialization.cs` L14

<a id="m-materialized-2"></a>

### `_materialized`

```csharp
private readonly Dictionary<object, Dictionary<string, UIElement>> _materialized
```

`Core/Component/Collection/CollectionMaterialization.cs` L16–17

<a id="m-getkey-3"></a>

### `GetKey`

```csharp
private static string GetKey( IReadOnlyList<int> coordinates)
```

`Core/Component/Collection/CollectionMaterialization.cs` L19–21

<a id="m-find-4"></a>

### `Find`

```csharp
internal UIElement? Find( object source, IReadOnlyList<int> coordinates)
```

`Core/Component/Collection/CollectionMaterialization.cs` L23–32

Local names in the expression or body  
[`_materialized`](CollectionMaterialization.md#m-materialized-2) · [`GetKey`](CollectionMaterialization.md#m-getkey-3)

<a id="m-stage-5"></a>

### `Stage`

```csharp
internal void Stage( object source, IReadOnlyList<int> coordinates, CollectionSourceSlot slot, UIElement value)
```

`Core/Component/Collection/CollectionMaterialization.cs` L34–55

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_assignments`](CollectionMaterialization.md#m-assignments-1) · [`_materialized`](CollectionMaterialization.md#m-materialized-2) · [`GetKey`](CollectionMaterialization.md#m-getkey-3)

<a id="m-commit-6"></a>

### `Commit`

```csharp
internal void Commit()
```

`Core/Component/Collection/CollectionMaterialization.cs` L57–109

Direct throws in source include `InvalidOperationException`, `AggregateException`.

Local names in the expression or body  
[`_assignments`](CollectionMaterialization.md#m-assignments-1) · [`_materialized`](CollectionMaterialization.md#m-materialized-2)
