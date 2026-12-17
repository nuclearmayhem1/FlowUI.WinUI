using System;
using System.Collections.Immutable;

namespace FlowUI.WinUI.Core;

/// <summary>An immutable declaration of dimensions, anchored geometry and contribution operations.</summary>
public readonly record struct BoundsConfiguration
{
    public BoundsExtent Width { get; init; }
    public BoundsExtent Height { get; init; }

    public BoundsOverflow Overflow { get; init; }

    public bool IsAnchored { get; init; }

    public Anchor Position { get; init; }
    public Anchor Extent { get; init; }

    internal ImmutableArray<BoundsOperation> Operations { get; init; }

    internal BoundsConfiguration Append(BoundsOperation operation)
        => this with
        {
            Operations = Operations.IsDefault
                ? ImmutableArray.Create(operation)
                : Operations.Add(operation)
        };

    public bool IsFullAuto =>
        !IsAnchored &&
        Width.IsAuto &&
        Height.IsAuto &&
        Operations.IsDefaultOrEmpty;

    internal bool ControlsWidth =>
        !Width.IsAuto ||
        (IsAnchored && Extent.X - Position.X != 2) ||
        AltersAxis(BoundsDirection.Horizontal);

    internal bool ControlsHeight =>
        !Height.IsAuto ||
        (IsAnchored && Extent.Y - Position.Y != 2) ||
        AltersAxis(BoundsDirection.Vertical);

    private bool AltersAxis(BoundsDirection axis)
    {
        if (Operations.IsDefaultOrEmpty)
            return false;

        foreach (var operation in Operations)
        {
            if ((operation.Kind is BoundsOperationKind.Extend
                or BoundsOperationKind.Relinquish) &&
                (operation.Direction & axis) != BoundsDirection.None)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Leaves natural measurement and native presentation unchanged.</summary>
    public static BoundsConfiguration Auto => default;

    /// <summary>Anchors to the entire natural reference rectangle, enabling geometric operations.</summary>
    public static BoundsConfiguration Fill =>
        FromAnchors(Anchor.TopLeft, Anchor.BottomRight);

    public static BoundsConfiguration TopEdge =>
        FromAnchors(Anchor.TopLeft, Anchor.TopRight);

    public static BoundsConfiguration BottomEdge =>
        FromAnchors(Anchor.BottomLeft, Anchor.BottomRight);

    public static BoundsConfiguration LeftEdge =>
        FromAnchors(Anchor.TopLeft, Anchor.BottomLeft);

    public static BoundsConfiguration RightEdge =>
        FromAnchors(Anchor.TopRight, Anchor.BottomRight);

    public static BoundsConfiguration Center =>
        FromAnchors(Anchor.Center, Anchor.Center);

    public static BoundsConfiguration TopLeft =>
        FromAnchors(Anchor.TopLeft, Anchor.TopLeft);

    public static BoundsConfiguration TopRight =>
        FromAnchors(Anchor.TopRight, Anchor.TopRight);

    public static BoundsConfiguration BottomLeft =>
        FromAnchors(Anchor.BottomLeft, Anchor.BottomLeft);

    public static BoundsConfiguration BottomRight =>
        FromAnchors(Anchor.BottomRight, Anchor.BottomRight);

    /// <summary>Creates a normalized rectangle from two anchors in the natural reference rectangle.</summary>
    public static BoundsConfiguration FromAnchors(
        Anchor position,
        Anchor extent)
    {
        if (!position.IsFinite || !extent.IsFinite)
            throw new ArgumentException(
                "Bounds anchors must be finite.");

        return new BoundsConfiguration
        {
            IsAnchored = true,

            Position = new Anchor(
                Math.Min(position.X, extent.X),
                Math.Min(position.Y, extent.Y)),

            Extent = new Anchor(
                Math.Max(position.X, extent.X),
                Math.Max(position.Y, extent.Y))
        };
    }
}