using System;
using Windows.Foundation;

namespace FlowUI.WinUI.Core;

/// <summary>A normalized point or direction. As a point, -1 and 1 denote opposing reference edges.</summary>
public readonly record struct Anchor(double X, double Y)
{
    public static Anchor TopLeft => new(-1, -1);
    public static Anchor Top => new(0, -1);
    public static Anchor TopRight => new(1, -1);

    public static Anchor Left => new(-1, 0);
    public static Anchor Center => new(0, 0);
    public static Anchor Right => new(1, 0);

    public static Anchor BottomLeft => new(-1, 1);
    public static Anchor Bottom => new(0, 1);
    public static Anchor BottomRight => new(1, 1);

    public bool IsFinite =>
        double.IsFinite(X) && double.IsFinite(Y);

    public Point Resolve(Rect bounds) => new(
        bounds.X + bounds.Width * (X + 1) / 2,
        bounds.Y + bounds.Height * (Y + 1) / 2);

    public static implicit operator Anchor(
        (double X, double Y) value)
        => new(value.X, value.Y);

    public static Anchor operator +(Anchor a, Anchor b)
        => new(a.X + b.X, a.Y + b.Y);

    public static Anchor operator -(Anchor a, Anchor b)
        => new(a.X - b.X, a.Y - b.Y);

    public static Anchor operator -(Anchor a)
        => new(-a.X, -a.Y);

    public static Anchor operator *(Anchor a, Anchor b)
        => new(a.X * b.X, a.Y * b.Y);

    public static Anchor operator /(Anchor a, Anchor b)
        => new(a.X / b.X, a.Y / b.Y);

    public static Anchor operator *(Anchor a, double value)
        => new(a.X * value, a.Y * value);

    public static Anchor operator *(double value, Anchor a)
        => a * value;

    public static Anchor operator /(Anchor a, double value)
        => new(a.X / value, a.Y / value);
}