# `TreeOperationContext`

[Index](../Index.md) · [All types](../Glossary.md) · [Load a tree in pages](../topics/tree.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

An operation's scoped access to a node, checked child methods, progress and cancellation.

## Declaration

```csharp
public class TreeOperationContext
```

`Core/Component/Tree/TreeOperationContext.cs` L8–44

**Types named in signatures**  
[`TreeItemData`](TreeItemData.md) · [`UITreeView`](UITreeView.md)

## Members

**Public and protected**  
[`Tree`](TreeOperationContext.md#m-tree-2) · [`Node`](TreeOperationContext.md#m-node-3) · [`Key`](TreeOperationContext.md#m-key-4) · [`Name`](TreeOperationContext.md#m-name-5) · [`Path`](TreeOperationContext.md#m-path-6) · [`CancellationToken`](TreeOperationContext.md#m-cancellationtoken-7) · [`Progress`](TreeOperationContext.md#m-progress-8) · [`Items`](TreeOperationContext.md#m-items-11) · [`AddFolder`](TreeOperationContext.md#m-addfolder-12) · [`AddFile`](TreeOperationContext.md#m-addfile-13) · [`GetItem`](TreeOperationContext.md#m-getitem-14) · [`TryGetItem`](TreeOperationContext.md#m-trygetitem-15)

**Implementation**  
[`TreeOperationContext`](TreeOperationContext.md#m-treeoperationcontext-1) · [`Validate`](TreeOperationContext.md#m-validate-9) · [`Checked`](TreeOperationContext.md#m-checked-10)

<a id="m-tree-2"></a>

### `Tree`

```csharp
public UITreeView Tree { get; }
```

`Core/Component/Tree/TreeOperationContext.cs` L18

<a id="m-node-3"></a>

### `Node`

```csharp
public TreeViewNode? Node { get; }
```

`Core/Component/Tree/TreeOperationContext.cs` L19

<a id="m-key-4"></a>

### `Key`

```csharp
public string Key { get; }
```

`Core/Component/Tree/TreeOperationContext.cs` L20

Local names in the expression or body  
[`Node`](TreeOperationContext.md#m-node-3)

Expression  `(Node?.Content as TreeItemData)?.Key ?? ""`

<a id="m-name-5"></a>

### `Name`

```csharp
public string Name { get; }
```

`Core/Component/Tree/TreeOperationContext.cs` L21

Local names in the expression or body  
[`Node`](TreeOperationContext.md#m-node-3)

Expression  `(Node?.Content as TreeItemData)?.Name ?? ""`

<a id="m-path-6"></a>

### `Path`

```csharp
public string Path { get; }
```

`Core/Component/Tree/TreeOperationContext.cs` L22

<a id="m-cancellationtoken-7"></a>

### `CancellationToken`

Pass this token through asynchronous work and check it before applying side effects.

```csharp
public CancellationToken CancellationToken { get; }
```

`Core/Component/Tree/TreeOperationContext.cs` L23

<a id="m-progress-8"></a>

### `Progress`

Optional during population. Report percentages and stop reporting when the operation completes.

```csharp
public System.IProgress<double>? Progress { get; internal set; }
```

`Core/Component/Tree/TreeOperationContext.cs` L24

<a id="m-items-11"></a>

### `Items`

```csharp
public IList<TreeViewNode> Items { get; }
```

`Core/Component/Tree/TreeOperationContext.cs` L33

Local names in the expression or body  
[`Tree`](TreeOperationContext.md#m-tree-2) · [`Node`](TreeOperationContext.md#m-node-3)

Expression  `Checked(() => Node?.Children ?? Tree.Items)`

<a id="m-addfolder-12"></a>

### `AddFolder`

4 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public TreeViewNode AddFolder(string path)
```

`Core/Component/Tree/TreeOperationContext.cs` L34

Local names in the expression or body  
[`Tree`](TreeOperationContext.md#m-tree-2) · [`Node`](TreeOperationContext.md#m-node-3)

```csharp
public TreeViewNode AddFolder(TreeItemData data)
```

`Core/Component/Tree/TreeOperationContext.cs` L36

Local names in the expression or body  
[`Tree`](TreeOperationContext.md#m-tree-2) · [`Node`](TreeOperationContext.md#m-node-3)

```csharp
public IReadOnlyList<TreeViewNode> AddFolder(IEnumerable<string> keys)
```

`Core/Component/Tree/TreeOperationContext.cs` L38

Local names in the expression or body  
[`Tree`](TreeOperationContext.md#m-tree-2) · [`Node`](TreeOperationContext.md#m-node-3)

```csharp
public IReadOnlyList<TreeViewNode> AddFolder(IEnumerable<TreeItemData> items)
```

`Core/Component/Tree/TreeOperationContext.cs` L40

Local names in the expression or body  
[`Tree`](TreeOperationContext.md#m-tree-2) · [`Node`](TreeOperationContext.md#m-node-3)

<a id="m-addfile-13"></a>

### `AddFile`

4 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public TreeViewNode AddFile(string path)
```

`Core/Component/Tree/TreeOperationContext.cs` L35

Local names in the expression or body  
[`Tree`](TreeOperationContext.md#m-tree-2) · [`Node`](TreeOperationContext.md#m-node-3)

```csharp
public TreeViewNode AddFile(TreeItemData data)
```

`Core/Component/Tree/TreeOperationContext.cs` L37

Local names in the expression or body  
[`Tree`](TreeOperationContext.md#m-tree-2) · [`Node`](TreeOperationContext.md#m-node-3)

```csharp
public IReadOnlyList<TreeViewNode> AddFile(IEnumerable<string> keys)
```

`Core/Component/Tree/TreeOperationContext.cs` L39

Local names in the expression or body  
[`Tree`](TreeOperationContext.md#m-tree-2) · [`Node`](TreeOperationContext.md#m-node-3)

```csharp
public IReadOnlyList<TreeViewNode> AddFile(IEnumerable<TreeItemData> items)
```

`Core/Component/Tree/TreeOperationContext.cs` L41

Local names in the expression or body  
[`Tree`](TreeOperationContext.md#m-tree-2) · [`Node`](TreeOperationContext.md#m-node-3)

<a id="m-getitem-14"></a>

### `GetItem`

```csharp
public TreeViewNode? GetItem(string path)
```

`Core/Component/Tree/TreeOperationContext.cs` L42

Local names in the expression or body  
[`Tree`](TreeOperationContext.md#m-tree-2) · [`Node`](TreeOperationContext.md#m-node-3)

<a id="m-trygetitem-15"></a>

### `TryGetItem`

```csharp
public bool TryGetItem(string path, out TreeViewNode? node)
```

`Core/Component/Tree/TreeOperationContext.cs` L43

Local names in the expression or body  
[`Tree`](TreeOperationContext.md#m-tree-2) · [`Node`](TreeOperationContext.md#m-node-3) · [`Validate`](TreeOperationContext.md#m-validate-9)

<a id="m-treeoperationcontext-1"></a>

### `TreeOperationContext`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal TreeOperationContext(UITreeView tree, TreeViewNode? node, CancellationToken cancellationToken = default)
```

`Core/Component/Tree/TreeOperationContext.cs` L10–16

Local names in the expression or body  
[`Tree`](TreeOperationContext.md#m-tree-2) · [`Node`](TreeOperationContext.md#m-node-3) · [`Path`](TreeOperationContext.md#m-path-6) · [`CancellationToken`](TreeOperationContext.md#m-cancellationtoken-7)

<a id="m-validate-9"></a>

### `Validate`

```csharp
private void Validate()
```

`Core/Component/Tree/TreeOperationContext.cs` L25–30

Direct throws in source include `OperationCanceledException`.

Local names in the expression or body  
[`Tree`](TreeOperationContext.md#m-tree-2) · [`Node`](TreeOperationContext.md#m-node-3) · [`CancellationToken`](TreeOperationContext.md#m-cancellationtoken-7)

<a id="m-checked-10"></a>

### `Checked`

```csharp
private T Checked<T>(System.Func<T> action)
```

`Core/Component/Tree/TreeOperationContext.cs` L32

Local names in the expression or body  
[`Validate`](TreeOperationContext.md#m-validate-9)
