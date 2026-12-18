# `UITreeView.ContinuationCommand`

[Index](../Index.md) · [All types](../Glossary.md) · [Load a tree in pages](../topics/tree.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Components` · class

Nested class used by `UITreeView`. Native hierarchical data, centralized events, lazy async population and retryable paging.

Containing type [`UITreeView`](UITreeView.md)

## Declaration

```csharp
private sealed class ContinuationCommand : ICommand
```

`Components/UITreeView.Loading.cs` L54–64

## Members

**Implementation**  
[`_tree`](UITreeView-ContinuationCommand.md#m-tree-1) · [`ContinuationCommand`](UITreeView-ContinuationCommand.md#m-continuationcommand-2) · [`CanExecuteChanged`](UITreeView-ContinuationCommand.md#m-canexecutechanged-3) · [`CanExecute`](UITreeView-ContinuationCommand.md#m-canexecute-4) · [`Execute`](UITreeView-ContinuationCommand.md#m-execute-5)

<a id="m-tree-1"></a>

### `_tree`

```csharp
private readonly UITreeView _tree
```

`Components/UITreeView.Loading.cs` L56

<a id="m-continuationcommand-2"></a>

### `ContinuationCommand`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal ContinuationCommand(UITreeView tree)
```

`Components/UITreeView.Loading.cs` L57

Local names in the expression or body  
[`_tree`](UITreeView-ContinuationCommand.md#m-tree-1)

<a id="m-canexecutechanged-3"></a>

### `CanExecuteChanged`

```csharp
public event EventHandler? CanExecuteChanged { add { } remove { } }
```

`Components/UITreeView.Loading.cs` L58

<a id="m-canexecute-4"></a>

### `CanExecute`

```csharp
public bool CanExecute(object? parameter)
```

`Components/UITreeView.Loading.cs` L59

<a id="m-execute-5"></a>

### `Execute`

```csharp
public void Execute(object? parameter)
```

`Components/UITreeView.Loading.cs` L60–63

Local names in the expression or body  
[`_tree`](UITreeView-ContinuationCommand.md#m-tree-1)
