# `UITreeView.GuideRow`

[Index](../Index.md) · [All types](../Glossary.md) · [Load a tree in pages](../topics/tree.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Components` · record

Nested record used by `UITreeView`. Native hierarchical data, centralized events, lazy async population and retryable paging.

Containing type [`UITreeView`](UITreeView.md)

## Declaration

```csharp
private sealed record GuideRow(TreeViewNode Node, double Top, double Bottom, double X, double Y, List<TreeViewNode> Chain);
```

`Components/UITreeView.Guides.cs` L49–50

See the declaration above for parameters and constraints. Compiler-generated members are omitted.
