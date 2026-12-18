# `LayerPresentation`

[Index](../Index.md) · [All types](../Glossary.md) · [Place an overlay](../topics/layers.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Rendering` · record

Carries the geometry and appearance for an overlay presentation.

## Declaration

```csharp
internal readonly record struct LayerPresentation(Rect? Clip, double X, double Y, double Scale, double Opacity, bool HitTestVisible);
```

`Rendering/WindowLayerHost.cs` L14

See the declaration above for parameters and constraints. Compiler-generated members are omitted.
