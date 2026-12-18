# `UIGridEffectiveGeometry.ExpansionCollision`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component` · record

Nested record used by `UIGridEffectiveGeometry`. Applies effective placement, coverage, released space and expansion rules after allocation.

Containing type [`UIGridEffectiveGeometry`](UIGridEffectiveGeometry.md)

## Declaration

```csharp
private readonly record struct ExpansionCollision( ExpansionEdge Positive, ExpansionEdge Negative);
```

`Core/Component/UIGridEffectiveGeometry.Expansion.cs` L54–56

See the declaration above for parameters and constraints. Compiler-generated members are omitted.
