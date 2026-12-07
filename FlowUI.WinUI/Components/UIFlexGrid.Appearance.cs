using FlowUI.WinUI.Core;
using FlowUI.WinUI.Core.Component;
using System;

namespace FlowUI.WinUI.Components;

public partial class UIFlexGrid
{
    public UIProperty<bool> ShowGridBounds { get; }
    public UIProperty<bool> ShowGridPerimeter { get; }
    public UIProperty<bool> ShowCellBorders { get; }
    public UIProperty<bool> ShowInternalGrid { get; }
    public UIProperty<bool> ShowOccupancyGrid { get; }

    public UIGridBoundaryStyle GridBoundsStyle { get; }
    public UIGridBoundaryStyle GridPerimeterStyle { get; }
    public UIGridBoundaryStyle CellBorderStyle { get; }
    public UIGridBoundaryStyle InternalGridStyle { get; }
    public UIGridBoundaryStyle OccupancyGridStyle { get; }

    internal event Action? AppearanceInvalidated;

    internal void InvalidateAppearance()
        => AppearanceInvalidated?.Invoke();

    private bool HasVisibleBoundaries()
    => ShowGridBounds.Value
    || ShowGridPerimeter.Value
    || ShowCellBorders.Value
    || ShowInternalGrid.Value
    || ShowOccupancyGrid.Value;

    private void CopyAppearanceTo(UIFlexGrid destination)
    {
        destination.ShowGridBounds.Value = ShowGridBounds.Value;
        destination.ShowGridPerimeter.Value = ShowGridPerimeter.Value;
        destination.ShowCellBorders.Value = ShowCellBorders.Value;
        destination.ShowInternalGrid.Value = ShowInternalGrid.Value;
        destination.ShowOccupancyGrid.Value = ShowOccupancyGrid.Value;

        destination.GridBoundsStyle.CopyFrom(GridBoundsStyle);
        destination.GridPerimeterStyle.CopyFrom(GridPerimeterStyle);
        destination.CellBorderStyle.CopyFrom(CellBorderStyle);
        destination.InternalGridStyle.CopyFrom(InternalGridStyle);
        destination.OccupancyGridStyle.CopyFrom(OccupancyGridStyle);
    }
}