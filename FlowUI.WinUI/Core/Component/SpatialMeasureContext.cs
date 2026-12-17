using System;
using System.Collections.Generic;
using Windows.Foundation;

namespace FlowUI.WinUI.Core;

public sealed class SpatialMeasureContext
{
    public Size AvailableSize { get; }

    public bool AutoWidth { get; }
    public bool AutoHeight { get; }

    public IReadOnlyList<SpatialMeasureMember> Children { get; }
    public IReadOnlyList<SpatialMeasureMember> Subroots { get; }

    internal SpatialMeasureContext(
        Size availableSize,
        bool autoWidth,
        bool autoHeight,
        IReadOnlyList<SpatialMeasureMember> children,
        IReadOnlyList<SpatialMeasureMember> subroots)
    {
        AvailableSize = availableSize;

        AutoWidth = autoWidth;
        AutoHeight = autoHeight;

        Children = children;
        Subroots = subroots;
    }

    public Size MeasureChild(UIElement element)
        => Find(Children, element).Measure();

    public Size MeasureSubroot(UIElement root)
        => Find(Subroots, root).Measure();

    public Size MeasureVertical(double spacing = 0)
        => MeasureVertical(Children, spacing);

    public Size MeasureHorizontal(double spacing = 0)
        => MeasureHorizontal(Children, spacing);

    public Size MeasureOverlay()
        => MeasureOverlay(Children);

    public Size MeasureVertical(
        IEnumerable<SpatialMeasureMember> members,
        double spacing = 0)
    {
        double width = 0;
        double height = 0;
        int count = 0;

        foreach (var member in members)
        {
            var measurement = member.Measure();

            width = Math.Max(width, measurement.Width);
            height += measurement.Height;

            count++;
        }

        return new Size(
            width,
            height + Math.Max(0, count - 1) * spacing);
    }

    public Size MeasureHorizontal(
        IEnumerable<SpatialMeasureMember> members,
        double spacing = 0)
    {
        double width = 0;
        double height = 0;
        int count = 0;

        foreach (var member in members)
        {
            var measurement = member.Measure();

            width += measurement.Width;
            height = Math.Max(height, measurement.Height);

            count++;
        }

        return new Size(
            width + Math.Max(0, count - 1) * spacing,
            height);
    }

    public Size MeasureOverlay(
        IEnumerable<SpatialMeasureMember> members)
    {
        double width = 0;
        double height = 0;

        foreach (var member in members)
        {
            var measurement = member.Measure();

            width = Math.Max(width, measurement.Width);
            height = Math.Max(height, measurement.Height);
        }

        return new Size(width, height);
    }

    private static SpatialMeasureMember Find(
        IReadOnlyList<SpatialMeasureMember> members,
        UIElement element)
    {
        foreach (var member in members)
            if (ReferenceEquals(member.Element, element))
                return member;

        throw new ArgumentException(
            "The element does not participate in this measurement context.",
            nameof(element));
    }
}