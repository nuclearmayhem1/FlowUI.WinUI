# Layout by intent

Examples use FlowUI.WinUI.Core and FlowUI.WinUI.Components. If your application also imports Microsoft.UI.Xaml, alias `UIElement` to the FlowUI type in these declarations.

## Flow

UIStack and UIWrap default to vertical. Use horizontal orientation for a toolbar or wrapping chips. Supply a finite width if you expect a horizontal wrap to break lines. UIScrollViewer hosts a vertical stack. UIExpander supplies a collapsible group. UIStack.Expansion is the fraction of each preceding visible child's contribution along the stack axis. At zero children overlap, while the last visible child retains its contribution. Consider pointer targets when overlapping.

## Fixed cells

```csharp
var table = new UIGrid(new UIElement[,]
{
    { new UIText("Name"), new UIText("Count") },
    { new UIText("Queued"), new UIText("3") }
});
table[1, 1] = new UIText("4");
```

The order is row then column. Use distinct non-null elements, including a fresh empty UIElement for a blank cell. GetElements returns an array for inspection. Apply a structural change through the indexer or SetElements. Keep a reference and update Text.Value when only the number changes.

## Spans and competition

```csharp
var title = new UIText("Queued");
var left = new UIText("Folder");
var right = new UIText("Details");
var split = new UIFlexGrid(new UIElement[,]
{
    { title, title },
    { left, right }
});
split.GetGeometry(right).WeightX = 2;
split.ShowCellBorders.Value = true;
split.CellBorderStyle.Thickness.Value = 1;
```

Repeated references describe one rectangular footprint. An L shape or disconnected repetition is invalid. A shorter jagged row can extend its final member. Use explicit rectangular input when spans matter. Weight influences competition within constraints and does not specify pixels or a guaranteed ratio. DefaultGeometry supplies defaults, GetGeometry overrides one member. Extent and Offset affect effective placement. Greedy participation can reclaim available space. Distinguish the occupancy map from allocated bounds and from the effective painted result. Toggle ShowOccupancyGrid, ShowInternalGrid, ShowGridBounds and ShowGridPerimeter to diagnose that distinction. Each boundary style controls brush, thickness, corners and stroke pattern.

## Depth

```csharp
var volume = new UIGrid3D(new UIElement[,,]
{
    { { new UIText("Monday"), new UIText("Tuesday") } }
});
volume.DepthPosition.Value = 1;
volume.RetainNativeContent.Value = false;
```

The shape is one row, one column and two planes. DepthPosition accepts finite positions clamped to the available range. DepthOffset is a Vector2. RenderLayers defaults on, RenderLayerContent and Shadows default off. RetainNativeContent normally keeps previously mounted inactive grids collapsed. Disable it when the memory cost matters and test remount behavior. Local depth planes use ordinary UIGrid instances. Window layers solve a separate overlay problem.

## Bounds

```csharp
var badge = new UIText("New").WithBounds(
    BoundsConfiguration.Center
        .WithWidth(BoundsExtent.Pixels(96))
        .Move(Anchor.Right, BoundsExtent.Pixels(4)));
```

Begin with Auto for natural measurement or an anchored preset for placement. A bare number converted to BoundsExtent expresses a relative extent. Use Pixels for an absolute amount. Anchor coordinates use -1, 0 and 1 for near, center and far. FromAnchors separates position from extent. Move and Extend require anchored configurations. Relinquish explicitly reduces measurement contribution in a direction, allowing the parent to redistribute it. Visual displacement alone does not return space. Hide overflow can claim the native clip. Avoid assigning a competing clip. Lerp describes interpolation, with optional easing. A caller or component must advance progress.

[Overlays](layers.md) · [Layout internals](../UserMaintain.md)
