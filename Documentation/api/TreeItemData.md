# `TreeItemData`

[Index](../Index.md) · [All types](../Glossary.md) · [Load a tree in pages](../topics/tree.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Mutable data attached to one node. Key identifies a sibling and Name supplies its label.

## Declaration

```csharp
public class TreeItemData
```

`Core/Component/Tree/TreeItemData.cs` L3–10

## Members

**Public and protected**  
[`Key`](TreeItemData.md#m-key-1) · [`Name`](TreeItemData.md#m-name-2) · [`IsFolder`](TreeItemData.md#m-isfolder-3)

**Implementation**  
[`HasBeenOpened`](TreeItemData.md#m-hasbeenopened-4)

<a id="m-key-1"></a>

### `Key`

Use a nonempty local key without a slash. Keep the key stable while the node is in the tree.

```csharp
public string Key { get; set; }
```

`Core/Component/Tree/TreeItemData.cs` L5

<a id="m-name-2"></a>

### `Name`

```csharp
public string Name { get; set; }
```

`Core/Component/Tree/TreeItemData.cs` L6

<a id="m-isfolder-3"></a>

### `IsFolder`

```csharp
public bool IsFolder { get; set; }
```

`Core/Component/Tree/TreeItemData.cs` L7

<a id="m-hasbeenopened-4"></a>

### `HasBeenOpened`

```csharp
internal bool HasBeenOpened { get; set; }
```

`Core/Component/Tree/TreeItemData.cs` L9
