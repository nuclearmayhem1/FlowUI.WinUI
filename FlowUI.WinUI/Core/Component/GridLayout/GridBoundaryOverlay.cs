using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core.Component.GridSolver;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using System;
using System.Collections.Generic;
using Windows.Foundation;

namespace FlowUI.WinUI.Core.Component.GridLayout;

internal sealed class GridBoundaryOverlay : Canvas
{
    private readonly Path _internalGrid = CreatePath();
    private readonly Path _occupancyGrid = CreatePath();
    private readonly Path _cellBorders = CreatePath();
    private readonly Path _perimeter = CreatePath();
    private readonly Path _bounds = CreatePath();

    internal GridBoundaryOverlay()
    {
        IsHitTestVisible = false;

        Children.Add(_internalGrid);
        Children.Add(_occupancyGrid);
        Children.Add(_cellBorders);
        Children.Add(_perimeter);
        Children.Add(_bounds);
    }

    private static Path CreatePath() => new()
    {
        IsHitTestVisible = false,
        Stretch = Stretch.None,
        Visibility = Visibility.Collapsed
    };

    internal void Render(
        UIFlexGrid grid,
        IReadOnlyList<GridBoundaryMember> members,
        Size surface)
    {
        Clip = new RectangleGeometry
        {
            Rect = new Rect(
                0, 0, surface.Width, surface.Height)
        };

        if (surface.Width <= 0 || surface.Height <= 0)
        {
            Clear();
            return;
        }

        RenderPath(
            _internalGrid,
            grid.ShowInternalGrid.Value,
            grid.InternalGridStyle,
            () => Segments(
                GridBoundaryGeometry.StructuralGrid(
                    members, true), surface));

        RenderPath(
            _occupancyGrid,
            grid.ShowOccupancyGrid.Value,
            grid.OccupancyGridStyle,
            () => Segments(
                GridBoundaryGeometry.StructuralGrid(
                    members, false), surface));

        RenderPath(
            _cellBorders,
            grid.ShowCellBorders.Value,
            grid.CellBorderStyle,
            () => Rectangles(
                GridBoundaryGeometry.CellBorders(members),
                surface,
                grid.CellBorderStyle.CornerRadius.Value));

        RenderPath(
            _perimeter,
            grid.ShowGridPerimeter.Value,
            grid.GridPerimeterStyle,
            () => Contours(
                GridBoundaryGeometry.Perimeter(members),
                surface,
                grid.GridPerimeterStyle.CornerRadius.Value));

        RenderPath(
            _bounds,
            grid.ShowGridBounds.Value,
            grid.GridBoundsStyle,
            () => Rectangles(
                new[] { GridBoundaryGeometry.Bounds },
                surface,
                grid.GridBoundsStyle.CornerRadius.Value,
                grid.GridBoundsStyle.Thickness.Value / 2));
    }

    private void RenderPath(
        Path path,
        bool enabled,
        UIGridBoundaryStyle style,
        Func<PathGeometry> geometry)
    {
        double thickness = style.Thickness.Value;

        if (!enabled || thickness <= 0)
        {
            path.Visibility = Visibility.Collapsed;
            path.Data = null;
            return;
        }

        path.Stroke = style.Brush.Value ?? ResolveDefaultBrush();
        path.StrokeThickness = thickness;

        path.StrokeDashArray =
            style.StrokePattern.Value == UIGridStrokePattern.Dashed
                ? new DoubleCollection { 4, 2 }
                : new DoubleCollection();

        path.Data = geometry();
        path.Visibility = Visibility.Visible;
    }

    private Brush ResolveDefaultBrush()
    {
        const string key = "TextFillColorSecondaryBrush";

        if (Application.Current.Resources.TryGetValue(
            key, out var resource) && resource is Brush brush)
            return brush;

        return new SolidColorBrush(
            ActualTheme == ElementTheme.Dark
                ? Microsoft.UI.Colors.White
                : Microsoft.UI.Colors.Black);
    }

    internal void Clear()
    {
        foreach (Path path in Children)
        {
            path.Data = null;
            path.Stroke = null;
            path.StrokeDashArray = new DoubleCollection();
            path.Visibility = Visibility.Collapsed;
        }

        Clip = null;
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        base.MeasureOverride(availableSize);
        return new Size(0, 0);
    }

    private static Point Scale(
        GridBoundaryPoint point,
        Size surface)
        => new(
            point.X * surface.Width,
            point.Y * surface.Height);

    private static PathGeometry Segments(
        IEnumerable<GridBoundarySegment> segments,
        Size surface)
    {
        var geometry = new PathGeometry();

        foreach (var segment in segments)
        {
            var figure = new PathFigure
            {
                StartPoint = Scale(segment.Start, surface),
                IsClosed = false,
                IsFilled = false
            };

            figure.Segments.Add(new LineSegment
            {
                Point = Scale(segment.End, surface)
            });

            geometry.Figures.Add(figure);
        }

        return geometry;
    }

    private static PathGeometry Rectangles(
        IEnumerable<UIGridAllocatedBounds> rectangles,
        Size surface,
        double radius,
        double inset = 0)
    {
        var geometry = new PathGeometry();

        foreach (var rectangle in rectangles)
        {
            double left = rectangle.Left * surface.Width + inset;
            double top = rectangle.Top * surface.Height + inset;
            double right = rectangle.Right * surface.Width - inset;
            double bottom = rectangle.Bottom * surface.Height - inset;

            if (right <= left || bottom <= top)
                continue;

            AddContour(geometry, new Point[]
            {
                new(left, top),
                new(right, top),
                new(right, bottom),
                new(left, bottom)
            }, radius);
        }

        return geometry;
    }

    private static PathGeometry Contours(
        IEnumerable<GridBoundaryPoint[]> contours,
        Size surface,
        double radius)
    {
        var geometry = new PathGeometry();

        foreach (var contour in contours)
        {
            var points = new Point[contour.Length];

            for (int i = 0; i < points.Length; i++)
                points[i] = Scale(contour[i], surface);

            AddContour(geometry, points, radius);
        }

        return geometry;
    }

    private static void AddContour(
        PathGeometry geometry,
        Point[] points,
        double radius)
    {
        if (points.Length < 3)
            return;

        var figure = new PathFigure
        {
            IsClosed = true,
            IsFilled = false
        };

        for (int i = 0; i < points.Length; i++)
        {
            var previous =
                points[(i + points.Length - 1) % points.Length];

            var current = points[i];
            var next = points[(i + 1) % points.Length];

            double localRadius = Math.Min(radius,
                Math.Min(
                    Distance(previous, current),
                    Distance(current, next)) / 2);

            var entry = Toward(
                current, previous, localRadius);

            var exit = Toward(
                current, next, localRadius);

            if (i == 0)
                figure.StartPoint = entry;
            else
                figure.Segments.Add(new LineSegment
                {
                    Point = entry
                });

            if (localRadius > 0)
            {
                figure.Segments.Add(new QuadraticBezierSegment
                {
                    Point1 = current,
                    Point2 = exit
                });
            }
        }

        geometry.Figures.Add(figure);
    }

    private static double Distance(Point a, Point b)
    {
        double x = b.X - a.X;
        double y = b.Y - a.Y;

        return Math.Sqrt(x * x + y * y);
    }

    private static Point Toward(
        Point origin,
        Point target,
        double distance)
    {
        double length = Distance(origin, target);

        if (length <= 0 || distance <= 0)
            return origin;

        double ratio = distance / length;

        return new(
            origin.X + (target.X - origin.X) * ratio,
            origin.Y + (target.Y - origin.Y) * ratio);
    }
}