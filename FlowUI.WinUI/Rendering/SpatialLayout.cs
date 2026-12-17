using FlowUI.WinUI.Core;
using System;
using Windows.Foundation;

namespace FlowUI.WinUI.Rendering;

internal static class SpatialLayout
{
    public static Rect Resolve(
        BoundsDeclaration declaration,
        SpatialLayoutContext context,
        Func<BoundsConfiguration, Size> measure)
    {
        if (declaration.IsGeometryAuto)
            return context.Baseline;

        return BoundsResolver.Resolve(
            declaration,
            context.Baseline,
            new Size(
                context.AvailableWidth,
                context.AvailableHeight),
            measure);
    }

    internal static SpatialMeasurement Measure(
    BoundsDeclaration declaration,
    Size available,
    Func<Size, Size> measureNatural)
    {
        var natural = measureNatural(available);

        var baseline = new Rect(
            0, 0,
            natural.Width,
            natural.Height);

        var context = new SpatialLayoutContext(
            baseline,
            available,
            double.IsPositiveInfinity(available.Width),
            double.IsPositiveInfinity(available.Height));

        var lastAvailable = available;
        var lastMeasured = natural;

        Size MeasureConfiguration(
            BoundsConfiguration configuration)
        {
            var constraints = ResolveAvailable(
                configuration,
                available);

            if (!constraints.Equals(lastAvailable))
            {
                lastMeasured = measureNatural(constraints);
                lastAvailable = constraints;
            }

            return lastMeasured;
        }

        var result = Measure(
            declaration,
            context,
            natural,
            MeasureConfiguration);

        if (!declaration.IsGeometryAuto)
        {
            var effective = new Size(
                declaration.ControlsWidth
                    ? result.Bounds.Width
                    : available.Width,

                declaration.ControlsHeight
                    ? result.Bounds.Height
                    : available.Height);

            if (!effective.Equals(lastAvailable))
                measureNatural(effective);
        }

        return result;
    }

    internal static Size ResolveAvailable(
    BoundsConfiguration configuration,
    Size available)
    {
        return new Size(
            BoundsResolver.ResolveDimension(
                configuration.Width,
                available.Width) ?? available.Width,

            BoundsResolver.ResolveDimension(
                configuration.Height,
                available.Height) ?? available.Height);
    }

    internal static SpatialMeasurement Measure(
    BoundsDeclaration declaration,
    SpatialLayoutContext context,
    Size nativeDesiredSize,
    Func<BoundsConfiguration, Size> measure)
    {
        if (declaration.IsGeometryAuto)
            return new SpatialMeasurement(
                nativeDesiredSize,
                context.Baseline,
                context.Baseline,
                nativeDesiredSize);

        SpatialMeasurement ResolveConfiguration(
            BoundsConfiguration configuration)
        {
            var bounds = BoundsResolver.Resolve(
                configuration,
                context.Baseline,
                new Size(
                    context.AvailableWidth,
                    context.AvailableHeight),
                measure);

            var contribution =
                BoundsResolver.ResolveContribution(
                    configuration,
                    bounds);

            return new SpatialMeasurement(
                nativeDesiredSize,
                context.Baseline,
                bounds,
                contribution);
        }

        if (declaration.Interpolation is not { } interpolation)
            return ResolveConfiguration(
                declaration.Configuration);

        var from = ResolveConfiguration(interpolation.From);
        var to = ResolveConfiguration(interpolation.To);

        var progress =
            interpolation.Easing?.Invoke(interpolation.Progress)
            ?? interpolation.Progress;

        var effective = interpolation.Interpolator is { } interpolator
            ? interpolator(from.Bounds, to.Bounds, progress)
            : Interpolation.Lerp(
                from.Bounds,
                to.Bounds,
                progress);

        BoundsResolver.Validate(effective);

        var contributionWidth = Interpolation.Lerp(
            from.Contribution.Width,
            to.Contribution.Width,
            progress);

        var contributionHeight = Interpolation.Lerp(
            from.Contribution.Height,
            to.Contribution.Height,
            progress);

        if (!double.IsFinite(contributionWidth) ||
            !double.IsFinite(contributionHeight))
        {
            throw new InvalidOperationException(
                "Interpolated contribution must be finite.");
        }

        var contribution = new Size(
            Math.Max(0, contributionWidth),
            Math.Max(0, contributionHeight));

        return new SpatialMeasurement(
            nativeDesiredSize,
            context.Baseline,
            effective,
            contribution);
    }

}