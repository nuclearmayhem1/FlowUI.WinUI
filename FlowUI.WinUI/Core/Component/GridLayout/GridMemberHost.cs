using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System;
using Windows.Foundation;
using FlowElement = FlowUI.WinUI.Core.UIElement;

namespace FlowUI.WinUI.Core.Component.GridLayout;

internal sealed class GridMemberHost : Panel
{
    private readonly RectangleGeometry _clip = new();

    internal FlowElement Member { get; }

    internal FrameworkElement Representation { get; }

    internal GridMemberHost(
        FlowElement member,
        FrameworkElement representation)
    {
        Member = member;
        Representation = representation;

        Clip = _clip;

        Children.Add(representation);
    }

    internal void SetSpatialVisibility(bool visible)
    {
        Visibility = visible
            ? Visibility.Visible
            : Visibility.Collapsed;

        IsHitTestVisible = visible;
    }

    internal void ReleaseRepresentation()
    {
        Children.Remove(Representation);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        Representation.Measure(availableSize);

        return Representation.DesiredSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var bounds = new Rect(
            0, 0,
            finalSize.Width,
            finalSize.Height);

        _clip.Rect = bounds;

        Representation.Arrange(bounds);

        return finalSize;
    }
}