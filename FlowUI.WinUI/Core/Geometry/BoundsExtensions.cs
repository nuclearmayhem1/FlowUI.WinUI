using System;
using Windows.Foundation;

namespace FlowUI.WinUI.Core;

public static class BoundsExtensions
{
    /// <summary>Overrides the natural width; relative values use the available parent width.</summary>
    public static BoundsConfiguration WithWidth(
        this BoundsConfiguration bounds,
        BoundsExtent width)
    {
        ValidateSize(width);

        return bounds with { Width = width };
    }

    /// <summary>Overrides the natural height; relative values use the available parent height.</summary>
    public static BoundsConfiguration WithHeight(
        this BoundsConfiguration bounds,
        BoundsExtent height)
    {
        ValidateSize(height);

        return bounds with { Height = height };
    }

    /// <summary>Overrides both natural dimensions independently.</summary>
    public static BoundsConfiguration WithSize(
        this BoundsConfiguration bounds,
        BoundsExtent width,
        BoundsExtent height)
        => bounds
            .WithWidth(width)
            .WithHeight(height);

    /// <summary>Sets whether the owning component clips content to its resolved render rectangle.</summary>
    public static BoundsConfiguration WithOverflow(
        this BoundsConfiguration bounds,
        BoundsOverflow overflow)
    {
        if (!Enum.IsDefined(overflow))
            throw new ArgumentOutOfRangeException(
                nameof(overflow));

        return bounds with { Overflow = overflow };
    }

    /// <summary>Extends selected anchored edges. The resulting extent contributes to native measurement.</summary>
    public static BoundsConfiguration Extend(
    this BoundsConfiguration bounds,
    BoundsDirection direction,
    BoundsExtent extent)
    {
        ValidateDirection(direction);
        RequireAnchored(bounds);

        if (direction == BoundsDirection.None)
            return bounds;

        if (extent.IsAuto)
            ValidateAuto(bounds, direction);

        return bounds.Append(new BoundsOperation(
            BoundsOperationKind.Extend,
            direction,
            default,
            extent));
    }

    /// <summary>Translates anchored presentation without changing its dimensions or releasing layout space.</summary>
    public static BoundsConfiguration Move(
        this BoundsConfiguration bounds,
        Anchor direction,
        BoundsExtent distance)
    {
        RequireAnchored(bounds);

        if (!direction.IsFinite)
            throw new ArgumentException(
                "Movement direction must be finite.",
                nameof(direction));

        if (distance.IsAuto)
            throw new ArgumentException(
                "Movement cannot have an automatic distance.",
                nameof(distance));

        return bounds.Append(new BoundsOperation(
            BoundsOperationKind.Move,
            BoundsDirection.None,
            direction,
            distance));
    }

    /// <summary>Reduces contribution along selected edges without reducing the resolved visual rectangle.</summary>
    /// <remarks>Relative amounts use the effective extent, once per selected edge. Automatic amounts release the selected axes entirely.</remarks>
    public static BoundsConfiguration Relinquish(
    this BoundsConfiguration bounds,
    BoundsDirection direction,
    BoundsExtent extent)
    {
        ValidateDirection(direction);
        ValidateSize(extent);

        if (direction == BoundsDirection.None)
            return bounds;

        return bounds.Append(new BoundsOperation(
            BoundsOperationKind.Relinquish,
            direction,
            default,
            extent));
    }

    public static BoundsConfiguration Relinquish(
        this BoundsConfiguration bounds,
        BoundsDirection direction)
        => bounds.Relinquish(direction, default);

    public static BoundsConfiguration Relinquish(
        this BoundsConfiguration bounds)
        => bounds.Relinquish(BoundsDirection.All);

    private static bool Has(
        BoundsDirection value,
        BoundsDirection flag)
        => (value & flag) == flag;

    private static void RequireAnchored(
        BoundsConfiguration bounds)
    {
        if (!bounds.IsAnchored)
            throw new InvalidOperationException(
                "This operation requires anchored bounds.");
    }

    private static void ValidateDirection(
        BoundsDirection direction)
    {
        if ((direction & ~BoundsDirection.All) != 0)
            throw new ArgumentOutOfRangeException(
                nameof(direction));
    }

    private static void ValidateSize(BoundsExtent extent)
    {
        if (!extent.IsAuto && extent.Value < 0)
            throw new ArgumentOutOfRangeException(
                nameof(extent),
                "Explicit dimensions cannot be negative.");
    }

    private static void ValidateAuto(
        BoundsConfiguration bounds,
        BoundsDirection direction)
    {
        var existing = BoundsDirection.None;

        if (!bounds.Operations.IsDefault)
        {
            foreach (var operation in bounds.Operations)
            {
                if (operation.Kind == BoundsOperationKind.Extend &&
                    operation.Extent.IsAuto)
                {
                    existing |= operation.Direction;
                }
            }
        }

        if ((existing & direction) != BoundsDirection.None)
            throw new InvalidOperationException(
                "A boundary cannot extend automatically more than once.");

        var combined = existing | direction;

        if (Has(combined, BoundsDirection.Horizontal))
            throw new InvalidOperationException(
                "Only one horizontal boundary may extend automatically.");

        if (Has(combined, BoundsDirection.Vertical))
            throw new InvalidOperationException(
                "Only one vertical boundary may extend automatically.");
    }

    /// <summary>Interpolates effective geometry and measurement contribution between two declarations.</summary>
    public static BoundsInterpolation Lerp(
        this BoundsConfiguration from,
        BoundsConfiguration to,
        double progress,
        Func<double, double>? easing = null,
        Func<Rect, Rect, double, Rect>? interpolator = null)
        => new(from, to, progress, easing, interpolator);
}