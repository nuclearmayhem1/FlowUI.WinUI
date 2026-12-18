# A paged file tree

UITreeView uses native TreeViewNode objects. It centralizes loading and selection. You do not create a FlowUI component or event subscription for each row. The example starts with one folder, loads two pages and displays the selected path.

```csharp
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using System.Threading.Tasks;

public static class Catalog
{
    public static UIStack Build()
    {
        var selected = new UIText("Select a file");
        var tree = new UITreeView
        {
            OnInitialize = ctx =>
            {
                ctx.AddFolder("Reports");
                return Task.FromResult(new TreeLoadResult(true));
            },
            OnFolderOpenedFirst = ctx => Load(ctx, 0),
            OnLoadMore = (ctx, token) => Load(ctx, (int)token!),
            OnSelectionChanged = ctx =>
            {
                selected.Text.Value = ctx.Node == null ? "Select a file" : ctx.Path;
                return Task.CompletedTask;
            }
        };
        return new UIStack { selected, tree };
    }

    private static async Task<TreeLoadResult> Load(TreeOperationContext ctx, int offset)
    {
        await Task.Delay(100, ctx.CancellationToken);
        ctx.CancellationToken.ThrowIfCancellationRequested();
        ctx.AddFile(new[] { $"report-{offset}.txt", $"report-{offset + 1}.txt" });
        ctx.Progress?.Report(100);
        return offset == 0 ? new TreeLoadResult(false, 2) : new TreeLoadResult(true);
    }
}
```

Use a bounded layout for a long tree so its internal scroller can have a viewport. In a real provider replace Delay with a cancellable page fetch. Pass a continuation that belongs to this folder and this query. Use a generation check if the application also changes a filter during loading.

## Events

| Hook | Responsibility |
|---|---|
| OnInitialize | Populate roots with a result. Context node is null. |
| OnFolderOpenedFirst | Initial population of a folder. Return a result. |
| OnFolderOpened | Notification after the first-open path or on subsequent open. Return Task. |
| OnFolderClosed | Independent notification. Closing alone does not cancel population. |
| OnSelectionChanged | Read the file or cleared selection. A later selection cancels earlier work. |
| OnItemAdded | Synchronous notification of a new node, including implicit parents. |
| OnLoadMore | Consume the opaque continuation. A fully loaded result removes the continuation. |

## Paths and retries

Single-string AddFile and AddFolder accept slash paths. Batch overloads take **local** nonempty keys without slashes and build a sibling index. Keys are ordinal and case-sensitive. Friendly Name can differ from Key. Use a fresh TreeItemData per node. A matching sibling of the same kind returns the existing node. A file/folder collision throws. An invalid later entry can leave a partial batch.

Use GetItem or TryGetItem for lookup and GetPath for the reverse. The logical root is represented by null. Select a file belonging to this tree or null. Set guide mode, indentation and appearance tags before mounting. Infrastructure rows, including progress, retries and continuations, can coexist with data in Items. Check Content before casting.

Report 0–100 progress while populating. Let failures reach the recoverable operation boundary for inline retry. Design the callback to safely repeat after partial success. Context methods guard cancellation and node membership. Access the WinUI tree on its owning thread. For large searches cache the full result separately, materialize a page, then supply the next cursor. Paging limits initial node count. Repeatedly appending pages still grows the tree.

[Styling infrastructure](styling.md) · [Failure analysis](../Review.md)
