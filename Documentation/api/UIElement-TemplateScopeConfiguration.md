# `UIElement.TemplateScopeConfiguration`

[Index](../Index.md) · [All types](../Glossary.md) · [Compose, name and replace](../topics/composition.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core` · record

Nested record used by `UIElement`. Base logical identity with ownership, naming, properties, eligibility, bounds and rendering declarations.

Containing type [`UIElement`](UIElement.md)

## Declaration

```csharp
private sealed record TemplateScopeConfiguration( Action<object> Configure, Func<UIElement, bool>? Predicate, string? TemplateName);
```

`Core/Elements/UIElement.cs` L251–254

See the declaration above for parameters and constraints. Compiler-generated members are omitted.
