# `Stylesheet.StylesheetRule`

[Index](../Index.md) · [All types](../Glossary.md) · [Apply reusable styles](../topics/styling.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core` · record

Nested record used by `Stylesheet`. Passive type, tag and predicate rules for component and native presentation.

Containing type [`Stylesheet`](Stylesheet.md)

## Declaration

```csharp
private sealed record StylesheetRule( Type? NativeType, Action<object>? Configure, Func<UIElement, bool>? Predicate, Type? ComponentType = null, Action<UIElement>? ConfigureComponent = null);
```

`Core/Presentation/Stylesheet.cs` L10–15

**Types named in signatures**  
[`UIElement`](UIElement.md)

See the declaration above for parameters and constraints. Compiler-generated members are omitted.
