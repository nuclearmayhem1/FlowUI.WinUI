using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using System;
using System.Collections.Generic;
using Microsoft.UI.Composition;
using Microsoft.UI.Xaml.Hosting;
using System.Numerics;

namespace FlowUI.WinUI.Components;

public enum TreeGuideMode { None, Indentation, Branches }

public sealed class TreeGuideStyle
{
    public Brush? Brush { get; set; }
    public double Thickness { get; set; } = 1;
    public double Opacity { get; set; } = 1;
    public DoubleCollection? StrokeDashArray { get; set; }

    public TreeGuideStyle Clone()
    {
        DoubleCollection? dashes = null;
        if (StrokeDashArray != null)
        {
            dashes = new DoubleCollection();
            foreach (var dash in StrokeDashArray) dashes.Add(dash);
        }
        return new TreeGuideStyle { Brush = Brush, Thickness = Thickness,
            Opacity = Opacity, StrokeDashArray = dashes };
    }
}

public partial class UITreeView
{
    public TreeGuideMode GuideMode { get; set; } = TreeGuideMode.Branches;
    public TreeGuideStyle GuideStyle { get; set; } = new();
    public double Indentation { get; set; } = 20;

    private ListViewBase? _guideList;
    private TreeView? _guideTree;
    private ShapeVisual? _guideVisual;
    private readonly List<GuideSegment> _previousSegments = new();
    private string? _previousStyle;
    private bool _updatingGuides;

    private readonly record struct GuideSegment(float X1, float Y1, float X2, float Y2);
    private sealed record GuideRow(TreeViewNode Node, double Top, double Bottom,
        double X, double Y, List<TreeViewNode> Chain);

    private void ConnectGuides(ListViewBase list)
    {
        if (GuideMode == TreeGuideMode.None) return;
        var tree = GetNative();
        if (ElementCompositionPreview.GetElementChildVisual(tree) != null) return;
        var compositor = ElementCompositionPreview.GetElementVisual(tree).Compositor;
        var visual = compositor.CreateShapeVisual();
        visual.RelativeSizeAdjustment = Vector2.One;
        visual.Clip = compositor.CreateInsetClip();
        ElementCompositionPreview.SetElementChildVisual(tree, visual);
        _guideTree = tree;
        _guideVisual = visual;
        _guideList = list;
        list.LayoutUpdated += UpdateGuides;
    }

    private void DisconnectGuides()
    {
        if (_guideList != null) _guideList.LayoutUpdated -= UpdateGuides;
        if (_guideTree != null && _guideVisual != null &&
            ReferenceEquals(ElementCompositionPreview.GetElementChildVisual(_guideTree), _guideVisual))
            ElementCompositionPreview.SetElementChildVisual(_guideTree, null);
        _guideVisual?.Shapes.Clear();
        _guideVisual?.Dispose();
        _guideVisual = null;
        _guideTree = null;
        _guideList = null;
        _previousSegments.Clear();
        _previousStyle = null;
    }

    private int GetGuideDepth(TreeViewNode node)
    {
        int depth = 0;
        for (var current = node; current != null && !Items.Contains(current); current = current.Parent)
            depth++;
        return depth;
    }

    private void ApplyIndentation(TreeViewItem row, TreeViewNode node, RowPresentation presentation)
    {
        // Preserve the native root origin. Correct only the depth-dependent offset.
        var depth = GetGuideDepth(node);
        if (depth == 0) return;
        // Native WinUI TreeView indentation is 16 DIPs per level.
        var delta = depth * (Math.Max(0, Indentation) - 16);
        presentation.Visual.Margin = new Thickness(delta, 0, 0, 0);
    }

    private void UpdateGuides(object? sender, object args)
    {
        if (_updatingGuides || _guideTree == null || _guideVisual == null) return;
        _updatingGuides = true;
        try { RebuildGuideGeometry(_guideTree, _guideVisual); }
        finally { _updatingGuides = false; }
    }

    private void RebuildGuideGeometry(TreeView tree, ShapeVisual visual)
    {
        var segments = new List<GuideSegment>();
        var step = Math.Max(0, Indentation);
        if (GuideMode != TreeGuideMode.None && step > 0)
        {
            var rows = new List<GuideRow>();
            foreach (var pair in _rowPresentations)
            {
                var row = pair.Key;
                var node = tree.NodeFromContainer(row);
                if (node == null || !ContainsNode(node) ||
                    !ReferenceEquals(tree.ContainerFromNode(node), row) ||
                    !row.IsLoaded || row.ActualHeight <= 0) continue;
                var chain = new List<TreeViewNode>();
                for (var current = node; current != null && !Items.Contains(current); current = current.Parent)
                    chain.Add(current);
                chain.Reverse();
                var bounds = row.TransformToVisual(tree).TransformBounds(new Rect(0, 0, row.ActualWidth, row.ActualHeight));
                var content = pair.Value.Visual;
                var position = content.TransformToVisual(tree).TransformPoint(new Point(0, content.ActualHeight / 2));
                rows.Add(new GuideRow(node, bounds.Top, bounds.Bottom, position.X, position.Y, chain));
            }
            rows.Sort((a, b) => a.Top.CompareTo(b.Top));
            // Accumulate vertical intervals in a common coordinate system, then merge touching intervals.
            var verticals = new Dictionary<float, List<(float Top, float Bottom)>>();
            void Vertical(double x, double top, double bottom)
            {
                top = Math.Max(0, top);
                bottom = Math.Min(tree.ActualHeight, bottom);
                if (bottom <= top) return;
                var key = (float)x;
                if (!verticals.TryGetValue(key, out var intervals))
                    verticals.Add(key, intervals = new());
                intervals.Add(((float)top, (float)bottom));
            }
            for (int r = 0; r < rows.Count; r++)
            {
                var row = rows[r];
                int depth = row.Chain.Count;
                var top = r == 0 ? row.Top : (rows[r - 1].Bottom + row.Top) / 2;
                var bottom = r == rows.Count - 1 ? row.Bottom : (row.Bottom + rows[r + 1].Top) / 2;
                for (int i = 0; i < depth; i++)
                {
                    var child = row.Chain[i];
                    var siblings = child.Parent.Children;
                    bool laterSibling = siblings.IndexOf(child) < siblings.Count - 1;
                    double x = row.X - (depth - i - 0.5) * step;
                    if (GuideMode == TreeGuideMode.Indentation || laterSibling)
                        Vertical(x, top, bottom);
                    else if (i == depth - 1)
                        Vertical(x, top, row.Y);
                    if (GuideMode == TreeGuideMode.Branches && i == depth - 1 && row.Y >= 0 && row.Y <= tree.ActualHeight)
                        segments.Add(new GuideSegment((float)x, (float)row.Y, (float)row.X, (float)row.Y));
                }
                // Bridge the parent icon's lower edge to the first child's branch.
                if (GuideMode == TreeGuideMode.Branches && r + 1 < rows.Count &&
                    ReferenceEquals(rows[r + 1].Node.Parent, row.Node))
                {
                    var next = rows[r + 1];
                    Vertical(next.X - step / 2, row.Y + Math.Min(10, (row.Bottom - row.Top) / 2),
                        (row.Bottom + next.Top) / 2);
                }
            }
            var columns = new List<float>(verticals.Keys);
            columns.Sort();
            foreach (var x in columns)
            {
                var intervals = verticals[x];
                intervals.Sort((a, b) => a.Top.CompareTo(b.Top));
                var (top, bottom) = intervals[0];
                for (int i = 1; i < intervals.Count; i++)
                {
                    var next = intervals[i];
                    if (next.Top <= bottom + 0.1f) bottom = Math.Max(bottom, next.Bottom);
                    else { segments.Add(new GuideSegment(x, top, x, bottom)); (top, bottom) = next; }
                }
                segments.Add(new GuideSegment(x, top, x, bottom));
            }
        }
        var brush = GuideStyle.Brush as SolidColorBrush;
        if (brush == null && GuideStyle.Brush == null &&
            Microsoft.UI.Xaml.Application.Current.Resources.ContainsKey("ControlStrokeColorDefaultBrush"))
            brush = Microsoft.UI.Xaml.Application.Current.Resources["ControlStrokeColorDefaultBrush"] as SolidColorBrush;
        var color = brush?.Color ?? Microsoft.UI.Colors.Gray;
        var opacity = (float)Math.Clamp(GuideStyle.Opacity * (brush?.Opacity ?? 1), 0, 1);
        var thickness = (float)Math.Max(0, GuideStyle.Thickness);
        var style = $"{color}:{opacity:R}:{thickness:R}:{(GuideStyle.StrokeDashArray == null ? "" : string.Join(",", GuideStyle.StrokeDashArray))}";
        bool unchanged = style == _previousStyle && segments.Count == _previousSegments.Count;
        if (unchanged)
            for (int i = 0; i < segments.Count; i++)
                if (segments[i] != _previousSegments[i]) { unchanged = false; break; }
        if (unchanged) return;
        visual.Shapes.Clear();
        visual.Opacity = opacity;
        var compositor = visual.Compositor;
        var stroke = compositor.CreateColorBrush(color);
        foreach (var segment in segments)
        {
            var line = compositor.CreateLineGeometry();
            line.Start = new Vector2(segment.X1, segment.Y1);
            line.End = new Vector2(segment.X2, segment.Y2);
            var shape = compositor.CreateSpriteShape(line);
            shape.StrokeBrush = stroke;
            shape.StrokeThickness = thickness;
            if (GuideStyle.StrokeDashArray != null)
                foreach (var dash in GuideStyle.StrokeDashArray)
                    if (dash > 0) shape.StrokeDashArray.Add((float)dash * thickness);
            visual.Shapes.Add(shape);
        }
        _previousSegments.Clear();
        _previousSegments.AddRange(segments);
        _previousStyle = style;
    }
}
