# `UILayerCollection`

[Index](../Index.md) · [All types](../Glossary.md) · [Place an overlay](../topics/layers.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Maintains owned layers and connects visible presentations to a window.

Nested declarations  
[`UILayerCollection.MountedLayer`](UILayerCollection-MountedLayer.md) · [`UILayerCollection.Presentation`](UILayerCollection-Presentation.md)

## Declaration

```csharp
public sealed class UILayerCollection : IReadOnlyList<UILayer>
```

`Core/Elements/UILayerCollection.cs` L53–342

**Types named in signatures**  
[`UIElement`](UIElement.md) · [`UILayer`](UILayer.md)

## Members

**Public and protected**  
[`Count`](UILayerCollection.md#m-count-6) · [`this[]`](UILayerCollection.md#m-this-7) · [`GetEnumerator`](UILayerCollection.md#m-getenumerator-8) · [`Add`](UILayerCollection.md#m-add-9) · [`Insert`](UILayerCollection.md#m-insert-10) · [`Remove`](UILayerCollection.md#m-remove-11) · [`Move`](UILayerCollection.md#m-move-13) · [`Replace`](UILayerCollection.md#m-replace-14) · [`Clear`](UILayerCollection.md#m-clear-15)

**Implementation**  
[`_owner`](UILayerCollection.md#m-owner-1) · [`_layers`](UILayerCollection.md#m-layers-2) · [`_presentation`](UILayerCollection.md#m-presentation-3) · [`_mutating`](UILayerCollection.md#m-mutating-4) · [`UILayerCollection`](UILayerCollection.md#m-uilayercollection-5) · [`RemoveCore`](UILayerCollection.md#m-removecore-12) · [`Mutate`](UILayerCollection.md#m-mutate-16) · [`ReplaceContent`](UILayerCollection.md#m-replacecontent-17) · [`Attach`](UILayerCollection.md#m-attach-18) · [`MountLayer`](UILayerCollection.md#m-mountlayer-19) · [`UnmountLayer`](UILayerCollection.md#m-unmountlayer-20) · [`Cleanup`](UILayerCollection.md#m-cleanup-21) · [`UpdateOrder`](UILayerCollection.md#m-updateorder-22) · [`RemapClonedAnchors`](UILayerCollection.md#m-remapclonedanchors-23) · [`Pair`](UILayerCollection.md#m-pair-24)

<a id="m-count-6"></a>

### `Count`

```csharp
public int Count { get; }
```

`Core/Elements/UILayerCollection.cs` L62

Local names in the expression or body  
[`_layers`](UILayerCollection.md#m-layers-2)

Expression  `_layers.Count`

<a id="m-this-7"></a>

### `this[]`

Indexed access. The declaration gives the index order and the available accessors.

```csharp
public UILayer this[int index] { get; }
```

`Core/Elements/UILayerCollection.cs` L63

Local names in the expression or body  
[`_layers`](UILayerCollection.md#m-layers-2)

<a id="m-getenumerator-8"></a>

### `GetEnumerator`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public IEnumerator<UILayer> GetEnumerator()
```

`Core/Elements/UILayerCollection.cs` L64

Local names in the expression or body  
[`_layers`](UILayerCollection.md#m-layers-2)

```csharp
IEnumerator IEnumerable.GetEnumerator()
```

`Core/Elements/UILayerCollection.cs` L65

<a id="m-add-9"></a>

### `Add`

```csharp
public void Add(UILayer layer)
```

`Core/Elements/UILayerCollection.cs` L67

Local names in the expression or body  
[`Count`](UILayerCollection.md#m-count-6) · [`Insert`](UILayerCollection.md#m-insert-10)

<a id="m-insert-10"></a>

### `Insert`

```csharp
public void Insert(int index, UILayer layer)
```

`Core/Elements/UILayerCollection.cs` L69–100

Direct throws in source include `ArgumentOutOfRangeException`, `LogicalContractException`.

Local names in the expression or body  
[`_owner`](UILayerCollection.md#m-owner-1) · [`_layers`](UILayerCollection.md#m-layers-2) · [`_presentation`](UILayerCollection.md#m-presentation-3) · [`Count`](UILayerCollection.md#m-count-6) · [`Remove`](UILayerCollection.md#m-remove-11) · [`Mutate`](UILayerCollection.md#m-mutate-16) · [`MountLayer`](UILayerCollection.md#m-mountlayer-19) · [`UnmountLayer`](UILayerCollection.md#m-unmountlayer-20) · [`UpdateOrder`](UILayerCollection.md#m-updateorder-22)

<a id="m-remove-11"></a>

### `Remove`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public bool Remove(UILayer layer)
```

`Core/Elements/UILayerCollection.cs` L102

Local names in the expression or body  
[`RemoveCore`](UILayerCollection.md#m-removecore-12)

```csharp
internal bool Remove(UILayer layer, UIElement authority)
```

`Core/Elements/UILayerCollection.cs` L104–105

Local names in the expression or body  
[`RemoveCore`](UILayerCollection.md#m-removecore-12)

<a id="m-move-13"></a>

### `Move`

```csharp
public void Move(int oldIndex, int newIndex)
```

`Core/Elements/UILayerCollection.cs` L130–146

Direct throws in source include `ArgumentOutOfRangeException`, `LogicalContractException`.

Local names in the expression or body  
[`_layers`](UILayerCollection.md#m-layers-2) · [`Count`](UILayerCollection.md#m-count-6) · [`Insert`](UILayerCollection.md#m-insert-10) · [`Mutate`](UILayerCollection.md#m-mutate-16) · [`UpdateOrder`](UILayerCollection.md#m-updateorder-22)

<a id="m-replace-14"></a>

### `Replace`

```csharp
public void Replace(int index, UILayer layer)
```

`Core/Elements/UILayerCollection.cs` L148–158

Direct throws in source include `LogicalContractException`.

Local names in the expression or body  
[`_owner`](UILayerCollection.md#m-owner-1) · [`_layers`](UILayerCollection.md#m-layers-2) · [`Insert`](UILayerCollection.md#m-insert-10) · [`Remove`](UILayerCollection.md#m-remove-11)

<a id="m-clear-15"></a>

### `Clear`

```csharp
public void Clear()
```

`Core/Elements/UILayerCollection.cs` L160–170

Direct throws in source include `LogicalContractException`, `AggregateException`.

Local names in the expression or body  
[`_owner`](UILayerCollection.md#m-owner-1) · [`_layers`](UILayerCollection.md#m-layers-2) · [`Add`](UILayerCollection.md#m-add-9) · [`Remove`](UILayerCollection.md#m-remove-11)

<a id="m-owner-1"></a>

### `_owner`

```csharp
private readonly UIElement _owner
```

`Core/Elements/UILayerCollection.cs` L55

<a id="m-layers-2"></a>

### `_layers`

```csharp
private readonly List<UILayer> _layers
```

`Core/Elements/UILayerCollection.cs` L56

<a id="m-presentation-3"></a>

### `_presentation`

```csharp
private Presentation? _presentation
```

`Core/Elements/UILayerCollection.cs` L57

<a id="m-mutating-4"></a>

### `_mutating`

```csharp
private bool _mutating
```

`Core/Elements/UILayerCollection.cs` L58

<a id="m-uilayercollection-5"></a>

### `UILayerCollection`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal UILayerCollection(UIElement owner)
```

`Core/Elements/UILayerCollection.cs` L60

Local names in the expression or body  
[`_owner`](UILayerCollection.md#m-owner-1)

<a id="m-removecore-12"></a>

### `RemoveCore`

```csharp
private bool RemoveCore(UILayer layer, UIElement? authority)
```

`Core/Elements/UILayerCollection.cs` L107–128

Direct throws in source include `LogicalContractException`.

Local names in the expression or body  
[`_owner`](UILayerCollection.md#m-owner-1) · [`_layers`](UILayerCollection.md#m-layers-2) · [`_presentation`](UILayerCollection.md#m-presentation-3) · [`Remove`](UILayerCollection.md#m-remove-11) · [`Mutate`](UILayerCollection.md#m-mutate-16) · [`UnmountLayer`](UILayerCollection.md#m-unmountlayer-20) · [`UpdateOrder`](UILayerCollection.md#m-updateorder-22)

<a id="m-mutate-16"></a>

### `Mutate`

```csharp
private void Mutate(Action action)
```

`Core/Elements/UILayerCollection.cs` L172–183

Direct throws in source include `LogicalContractException`.

Local names in the expression or body  
[`_owner`](UILayerCollection.md#m-owner-1) · [`_mutating`](UILayerCollection.md#m-mutating-4)

<a id="m-replacecontent-17"></a>

### `ReplaceContent`

```csharp
internal void ReplaceContent(UILayer layer, UIElement next)
```

`Core/Elements/UILayerCollection.cs` L185–227

Direct throws in source include `LogicalContractException`.

Local names in the expression or body  
[`_owner`](UILayerCollection.md#m-owner-1) · [`_presentation`](UILayerCollection.md#m-presentation-3) · [`Replace`](UILayerCollection.md#m-replace-14) · [`Mutate`](UILayerCollection.md#m-mutate-16)

<a id="m-attach-18"></a>

### `Attach`

```csharp
internal void Attach(FrameworkElement native, object scope)
```

`Core/Elements/UILayerCollection.cs` L238–262

Direct throws in source include `LogicalContractException`.

Local names in the expression or body  
[`_layers`](UILayerCollection.md#m-layers-2) · [`_presentation`](UILayerCollection.md#m-presentation-3) · [`_mutating`](UILayerCollection.md#m-mutating-4) · [`MountLayer`](UILayerCollection.md#m-mountlayer-19) · [`Cleanup`](UILayerCollection.md#m-cleanup-21) · [`UpdateOrder`](UILayerCollection.md#m-updateorder-22)

<a id="m-mountlayer-19"></a>

### `MountLayer`

```csharp
private void MountLayer(Presentation p, UILayer layer)
```

`Core/Elements/UILayerCollection.cs` L264–280

Local names in the expression or body  
[`_owner`](UILayerCollection.md#m-owner-1) · [`Add`](UILayerCollection.md#m-add-9)

<a id="m-unmountlayer-20"></a>

### `UnmountLayer`

```csharp
private void UnmountLayer(Presentation p, UILayer layer, bool automatic)
```

`Core/Elements/UILayerCollection.cs` L282–287

Local names in the expression or body  
[`_owner`](UILayerCollection.md#m-owner-1) · [`Remove`](UILayerCollection.md#m-remove-11)

<a id="m-cleanup-21"></a>

### `Cleanup`

```csharp
private void Cleanup(Presentation p)
```

`Core/Elements/UILayerCollection.cs` L289–307

Direct throws in source include `AggregateException`.

Local names in the expression or body  
[`_presentation`](UILayerCollection.md#m-presentation-3) · [`_mutating`](UILayerCollection.md#m-mutating-4) · [`Add`](UILayerCollection.md#m-add-9) · [`UnmountLayer`](UILayerCollection.md#m-unmountlayer-20)

<a id="m-updateorder-22"></a>

### `UpdateOrder`

```csharp
private void UpdateOrder()
```

`Core/Elements/UILayerCollection.cs` L309–313

Local names in the expression or body  
[`_owner`](UILayerCollection.md#m-owner-1) · [`_layers`](UILayerCollection.md#m-layers-2) · [`_presentation`](UILayerCollection.md#m-presentation-3) · [`Count`](UILayerCollection.md#m-count-6)

<a id="m-remapclonedanchors-23"></a>

### `RemapClonedAnchors`

```csharp
internal static void RemapClonedAnchors(UIElement original, UIElement clone)
```

`Core/Elements/UILayerCollection.cs` L315–327

Local names in the expression or body  
[`Count`](UILayerCollection.md#m-count-6) · [`Pair`](UILayerCollection.md#m-pair-24)

<a id="m-pair-24"></a>

### `Pair`

```csharp
private static void Pair(UIElement original, UIElement clone, Dictionary<UIElement, UIElement> map)
```

`Core/Elements/UILayerCollection.cs` L329–341

Local names in the expression or body  
[`Count`](UILayerCollection.md#m-count-6)
