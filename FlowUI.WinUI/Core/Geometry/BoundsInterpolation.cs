using System;
using Windows.Foundation;

namespace FlowUI.WinUI.Core;

public readonly record struct BoundsInterpolation(
    BoundsConfiguration From,
    BoundsConfiguration To,
    double Progress,
    Func<double, double>? Easing = null,
    Func<Rect, Rect, double, Rect>? Interpolator = null)
{
    public Rect Resolve(
        Func<BoundsConfiguration, Rect> resolver)
    {
        var from = resolver(From);
        var to = resolver(To);

        var progress = Easing?.Invoke(Progress) ?? Progress;

        return Interpolator != null
            ? Interpolator(from, to, progress)
            : Interpolation.Lerp(from, to, progress);
    }
}