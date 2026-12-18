# `UIFlexGrid.GridComposition`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Components` · class

Nested class used by `UIFlexGrid`. Rectangular occupancy with spans, competitive allocation, effective geometry and boundary rendering.

Containing type [`UIFlexGrid`](UIFlexGrid.md)

## Declaration

```csharp
private sealed class GridComposition : UIContainer, IComponent
```

`Components/UIFlexGrid.Rendering.cs` L126–154

**Types named in signatures**  
[`IComponent`](IComponent.md) · [`UIContainer`](UIContainer.md)

## Members

**Implementation**  
[`_owner`](UIFlexGrid-GridComposition.md#m-owner-1) · [`GridComposition`](UIFlexGrid-GridComposition.md#m-gridcomposition-2) · [`RenderComponent`](UIFlexGrid-GridComposition.md#m-rendercomponent-3)

<a id="m-owner-1"></a>

### `_owner`

```csharp
private readonly UIFlexGrid _owner
```

`Components/UIFlexGrid.Rendering.cs` L128

<a id="m-gridcomposition-2"></a>

### `GridComposition`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal GridComposition(UIFlexGrid owner)
```

`Components/UIFlexGrid.Rendering.cs` L130–133

Local names in the expression or body  
[`_owner`](UIFlexGrid-GridComposition.md#m-owner-1)

<a id="m-rendercomponent-3"></a>

### `RenderComponent`

```csharp
FrameworkElement IComponent.RenderComponent()
```

`Components/UIFlexGrid.Rendering.cs` L135–153

Local names in the expression or body  
[`_owner`](UIFlexGrid-GridComposition.md#m-owner-1)
