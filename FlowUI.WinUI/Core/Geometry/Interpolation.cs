using System;
using Windows.Foundation;

namespace FlowUI.WinUI.Core;

public static class Interpolation
{
    public static double Lerp(
        double from, double to, double progress)
        => from + (to - from) * progress;

    public static Anchor Lerp(
        Anchor from, Anchor to, double progress)
        => new(
            Lerp(from.X, to.X, progress),
            Lerp(from.Y, to.Y, progress));

    public static Point Lerp(
        Point from, Point to, double progress)
        => new(
            Lerp(from.X, to.X, progress),
            Lerp(from.Y, to.Y, progress));

    public static Size Lerp(
        Size from, Size to, double progress)
        => new(
            Lerp(from.Width, to.Width, progress),
            Lerp(from.Height, to.Height, progress));

    public static Rect Lerp(
        Rect from, Rect to, double progress)
        => BoundsGeometry.Normalize(
            Lerp(
                new Point(from.Left, from.Top),
                new Point(to.Left, to.Top),
                progress),
            Lerp(
                new Point(from.Right, from.Bottom),
                new Point(to.Right, to.Bottom),
                progress));

    public static T Lerp<T>(
        T from,
        T to,
        double progress,
        Func<T, T, double, T> interpolator)
        => interpolator(from, to, progress);

    public static T Lerp<T>(
    T from,
    T to,
    double progress,
    Func<T, T, double, T> interpolator,
    Func<double, double> easing)
    => interpolator(from, to, easing(progress));

    public static double Lerp(
        double from,
        double to,
        double progress,
        Func<double, double> easing)
        => Lerp(from, to, easing(progress));
}