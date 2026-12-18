# `Stylesheet.NativeTagEntry`

[Index](../Index.md) · [All types](../Glossary.md) · [Apply reusable styles](../topics/styling.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core` · record

Nested record used by `Stylesheet`. Passive type, tag and predicate rules for component and native presentation.

Containing type [`Stylesheet`](Stylesheet.md)

## Declaration

```csharp
private sealed record NativeTagEntry(Type NativeType, string Tag, Delegate Configure);
```

`Core/Presentation/Stylesheet.NativeTags.cs` L9

See the declaration above for parameters and constraints. Compiler-generated members are omitted.
