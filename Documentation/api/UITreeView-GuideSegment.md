# `UITreeView.GuideSegment`

[Index](../Index.md) · [All types](../Glossary.md) · [Load a tree in pages](../topics/tree.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Components` · record

Nested record used by `UITreeView`. Native hierarchical data, centralized events, lazy async population and retryable paging.

Containing type [`UITreeView`](UITreeView.md)

## Declaration

```csharp
private readonly record struct GuideSegment(float X1, float Y1, float X2, float Y2);
```

`Components/UITreeView.Guides.cs` L48

See the declaration above for parameters and constraints. Compiler-generated members are omitted.
