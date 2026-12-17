using System;

namespace FlowUI.WinUI.Core;

public enum BoundsExtentKind
{
    Auto,
    Relative,
    Pixels
}

/// <summary>An automatic, relative or device-independent pixel extent.</summary>
public readonly record struct BoundsExtent
{
    public BoundsExtentKind Kind { get; }

    public double Value { get; }

    public bool IsAuto => Kind == BoundsExtentKind.Auto;

    private BoundsExtent(BoundsExtentKind kind, double value)
    {
        if (!double.IsFinite(value))
            throw new ArgumentOutOfRangeException(nameof(value));

        Kind = kind;
        Value = value;
    }

    public static BoundsExtent Auto => default;

    /// <summary>Creates a relative amount. The reference extent depends on the operation using it.</summary>
    public static BoundsExtent Relative(double value)
        => new(BoundsExtentKind.Relative, value);

    /// <summary>Creates an absolute amount in device-independent pixels.</summary>
    public static BoundsExtent Pixels(double value)
        => new(BoundsExtentKind.Pixels, value);

    public static implicit operator BoundsExtent(double value)
        => Relative(value);
}