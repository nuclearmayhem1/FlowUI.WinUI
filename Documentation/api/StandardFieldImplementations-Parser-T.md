# `StandardFieldImplementations.Parser<T>`

[Index](../Index.md) · [All types](../Glossary.md) · [Build an editor](../topics/fields.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component.Field` · delegate

Nested delegate used by `StandardFieldImplementations`. Built-in editor families, including text, numbers, enum, bool, temporal and nullable values.

Containing type [`StandardFieldImplementations`](StandardFieldImplementations.md)

## Declaration

```csharp
private delegate bool Parser<T>(string text, out T value);
```

`Core/Component/Field/Standard/TextualFieldImplementations.cs` L13

See the declaration above for parameters and constraints. Compiler-generated members are omitted.
