# `BoundsOperation`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core` · record

One ordered instruction in a bounds configuration.

## Declaration

```csharp
internal readonly record struct BoundsOperation( BoundsOperationKind Kind, BoundsDirection Direction, Anchor Vector, BoundsExtent Extent);
```

`Core/Geometry/BoundsOperation.cs` L10–14

**Types named in signatures**  
[`Anchor`](Anchor.md) · [`BoundsDirection`](BoundsDirection.md) · [`BoundsExtent`](BoundsExtent.md) · [`BoundsOperationKind`](BoundsOperationKind.md)

See the declaration above for parameters and constraints. Compiler-generated members are omitted.
