using System;

namespace FlowUI.WinUI.Core;

public static class Easing
{
    public static double Linear(double t)
        => t;

    public static double EaseIn(double t)
        => t * t;

    public static double EaseOut(double t)
        => 1 - (1 - t) * (1 - t);

    public static double EaseInOut(double t)
        => t < 0.5
            ? 2 * t * t
            : 1 - Math.Pow(-2 * t + 2, 2) / 2;

    public static double SmoothStep(double t)
        => t * t * (3 - 2 * t);

    public static double SmootherStep(double t)
        => t * t * t * (t * (t * 6 - 15) + 10);

    public static double EaseInCubic(double t)
        => t * t * t;

    public static double EaseOutCubic(double t)
        => 1 - Math.Pow(1 - t, 3);

    public static double EaseInOutCubic(double t)
        => t < 0.5
            ? 4 * t * t * t
            : 1 - Math.Pow(-2 * t + 2, 3) / 2;

    public static double EaseOutBack(double t)
    {
        const double c1 = 1.70158;
        const double c3 = c1 + 1;

        return 1
            + c3 * Math.Pow(t - 1, 3)
            + c1 * Math.Pow(t - 1, 2);
    }
}