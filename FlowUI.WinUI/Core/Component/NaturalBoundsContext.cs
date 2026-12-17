using System;
using Windows.Foundation;
using System.Collections.Generic;

namespace FlowUI.WinUI.Core;

/// <summary>Defines intrinsic extents and measures directly owned members in the current presentation.</summary>
public sealed class NaturalBoundsContext
{
    private readonly UIElement _owner;
    private readonly object? _scope;

    private double? _width;
    private double? _height;

    public double AvailableWidth { get; }
    public double AvailableHeight { get; }

    public double Width
    {
        get => _width ?? throw new InvalidOperationException(
            "Natural width has not been defined.");

        set => _width = Validate(value);
    }

    public double Height
    {
        get => _height ?? throw new InvalidOperationException(
            "Natural height has not been defined.");

        set => _height = Validate(value);
    }

    internal NaturalBoundsContext(
        UIElement owner,
        Size available, object? scope = null)
    {
        _owner = owner;
        _scope = scope;

        AvailableWidth = available.Width;
        AvailableHeight = available.Height;
    }

    internal bool IsComplete =>
        _width.HasValue && _height.HasValue;

    internal Size Resolve(Size natural)
        => new(
            _width ?? natural.Width,
            _height ?? natural.Height);

    public void SetSize(double width, double height)
    {
        Width = width;
        Height = height;
    }

    public void SetSize(Size size)
        => SetSize(size.Width, size.Height);

    private static double Validate(double value)
    {
        if (!double.IsFinite(value) || value < 0)
            throw new ArgumentOutOfRangeException(nameof(value));

        return value;
    }

    public Size MeasureSize(UIElement element)
    => MeasureSize(
        element,
        new Size(AvailableWidth, AvailableHeight));

    public Size MeasureSize(
        UIElement element,
        Size available)
    {
        ArgumentNullException.ThrowIfNull(element);

        if (!ReferenceEquals(element.OwnershipParent, _owner))
            throw new InvalidOperationException(
                "Only directly owned elements can be measured.");

        if (!element.IsEligible)
            return new Size(0, 0);

        return element.MeasureContribution(available, _scope);
    }

    public double MeasureWidth(UIElement element)
        => MeasureSize(element).Width;

    public double MeasureHeight(UIElement element)
        => MeasureSize(element).Height;

    public void Measure(UIElement element)
        => SetSize(MeasureSize(element));

    public void MeasureVertical(
    IEnumerable<UIElement> elements,
    double spacing = 0)
    {
        Validate(spacing);

        double width = 0;
        double height = 0;
        int count = 0;

        foreach (var element in elements)
        {
            if (!element.IsEligible)
                continue;

            var size = MeasureSize(
                element,
                new Size(
                    AvailableWidth,
                    double.PositiveInfinity));

            width = Math.Max(width, size.Width);
            height += size.Height;
            count++;
        }

        SetSize(
            width,
            height + Math.Max(0, count - 1) * spacing);
    }

    public void MeasureHorizontal(
        IEnumerable<UIElement> elements,
        double spacing = 0)
    {
        Validate(spacing);

        double width = 0;
        double height = 0;
        int count = 0;

        foreach (var element in elements)
        {
            if (!element.IsEligible)
                continue;

            var size = MeasureSize(
                element,
                new Size(
                    double.PositiveInfinity,
                    AvailableHeight));

            width += size.Width;
            height = Math.Max(height, size.Height);
            count++;
        }

        SetSize(
            width + Math.Max(0, count - 1) * spacing,
            height);
    }

    public void MeasureOverlay(
        IEnumerable<UIElement> elements)
    {
        double width = 0;
        double height = 0;

        foreach (var element in elements)
        {
            var size = MeasureSize(element);

            width = Math.Max(width, size.Width);
            height = Math.Max(height, size.Height);
        }

        SetSize(width, height);
    }

    /// <summary>Explicitly computes the union of resolved visual rectangles, including displacement.</summary>
    /// <remarks>This opt-in geometric calculation does not change normal native layout participation.</remarks>
    public Rect MeasureExtent(
    IEnumerable<UIElement> elements,
    Rect reference,
    Func<UIElement, BoundsConfiguration, Size> measureNatural)
    {
        ArgumentNullException.ThrowIfNull(elements);
        ArgumentNullException.ThrowIfNull(measureNatural);

        BoundsResolver.Validate(reference);

        Rect? extent = null;

        var available = new Size(
            reference.Width,
            reference.Height);

        foreach (var element in elements)
        {
            ArgumentNullException.ThrowIfNull(element);

            if (!ReferenceEquals(element.OwnershipParent, _owner))
                throw new InvalidOperationException(
                    "Only directly owned elements can be measured.");

            if (!element.IsEligible)
                continue;

            var bounds = BoundsResolver.Resolve(
                element.LayoutBounds,
                reference,
                available,
                configuration => measureNatural(
                    element,
                    configuration));

            extent = extent.HasValue
                ? BoundsResolver.Union(extent.Value, bounds)
                : bounds;
        }

        return extent ?? new Rect(
            reference.X,
            reference.Y,
            0, 0);
    }

}