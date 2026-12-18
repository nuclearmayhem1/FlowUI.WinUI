# `UITreeView.RowPresentation`

[Index](../Index.md) · [All types](../Glossary.md) · [Load a tree in pages](../topics/tree.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Components` · record

Nested record used by `UITreeView`. Native hierarchical data, centralized events, lazy async population and retryable paging.

Containing type [`UITreeView`](UITreeView.md)

## Declaration

```csharp
private sealed record RowPresentation(Grid Host, ContentPresenter Presenter, FrameworkElement Chevron, FrameworkElement Visual, double PresenterOpacity, double ChevronOpacity, Visibility ChevronVisibility);
```

`Components/UITreeView.Rendering.cs` L16–18

See the declaration above for parameters and constraints. Compiler-generated members are omitted.
