using System;
using Windows.Foundation;

namespace FlowUI.WinUI.Core;

internal static class BoundsResolver
{
    public static double? ResolveDimension(
        BoundsExtent extent,
        double available)
    {
        var result = extent.Kind switch
        {
            BoundsExtentKind.Auto => (double?)null,

            BoundsExtentKind.Pixels => extent.Value,

            BoundsExtentKind.Relative
                when double.IsFinite(available)
                => extent.Value * available,

            BoundsExtentKind.Relative => null,

            _ => throw new ArgumentOutOfRangeException(
                nameof(extent))
        };

        if (result is double value &&
            (!double.IsFinite(value) || value < 0))
        {
            throw new InvalidOperationException(
                "Resolved dimensions must be finite and nonnegative.");
        }

        return result;
    }

    public static Rect Resolve(
        BoundsDeclaration declaration,
        Rect reference,
        Func<BoundsConfiguration, Size> measure)
        => Resolve(
            declaration,
            reference,
            new Size(reference.Width, reference.Height),
            measure);

    public static Rect Resolve(
        BoundsDeclaration declaration,
        Rect reference,
        Size available,
        Func<BoundsConfiguration, Size> measure)
    {
        Validate(reference);

        var result = declaration.Resolve(configuration =>
            Resolve(configuration, reference, available, measure));

        Validate(result);

        return result;
    }

    public static Rect Resolve(
        BoundsConfiguration configuration,
        Rect reference,
        Func<BoundsConfiguration, Size> measure)
        => Resolve(
            configuration,
            reference,
            new Size(reference.Width, reference.Height),
            measure);

    public static Rect Resolve(
        BoundsConfiguration configuration,
        Rect reference,
        Size available,
        Func<BoundsConfiguration, Size> measure)
    {
        Validate(reference);

        Size? measured = null;

        Size Measure()
        {
            if (measured.HasValue)
                return measured.Value;

            var size = measure(configuration);

            if (!double.IsFinite(size.Width) ||
                !double.IsFinite(size.Height) ||
                size.Width < 0 ||
                size.Height < 0)
            {
                throw new InvalidOperationException(
                    "Measured dimensions must be finite and nonnegative.");
            }

            measured = size;

            return size;
        }

        if (!configuration.IsAnchored)
        {
            var width = ResolveDimension(
                configuration.Width, available.Width)
                ?? Measure().Width;

            var height = ResolveDimension(
                configuration.Height, available.Height)
                ?? Measure().Height;

            var ordinary = new Rect(
                reference.X,
                reference.Y,
                width,
                height);

            Validate(ordinary);
            return ordinary;
        }

        var bounds = BoundsGeometry.Resolve(
            reference,
            configuration.Position,
            configuration.Extent);

        if (!configuration.Operations.IsDefault)
        {
            foreach (var operation in configuration.Operations)
            {
                bounds = operation.Kind switch
                {
                    BoundsOperationKind.Extend =>
                        Extend(bounds, reference, operation, Measure),

                    BoundsOperationKind.Move =>
                        Move(bounds, reference, operation),

                    BoundsOperationKind.Relinquish => bounds,

                    _ => throw new InvalidOperationException(
                        "Unsupported bounds operation.")
                };
            }
        }

        var result = new Rect(
            bounds.X,
            bounds.Y,

            ResolveDimension(
                configuration.Width,
                available.Width) ?? bounds.Width,

            ResolveDimension(
                configuration.Height,
                available.Height) ?? bounds.Height);

        Validate(result);

        return result;
    }

    private static Rect Extend(
        Rect bounds,
        Rect reference,
        BoundsOperation operation,
        Func<Size> measure)
    {
        var left = bounds.Left;
        var top = bounds.Top;
        var right = bounds.Right;
        var bottom = bounds.Bottom;

        var direction = operation.Direction;
        var extent = operation.Extent;

        double Horizontal()
            => extent.IsAuto
                ? measure().Width
                : ResolveDistance(extent, reference.Width);

        double Vertical()
            => extent.IsAuto
                ? measure().Height
                : ResolveDistance(extent, reference.Height);

        if (Has(direction, BoundsDirection.Left))
            left -= Horizontal();

        if (Has(direction, BoundsDirection.Right))
            right += Horizontal();

        if (Has(direction, BoundsDirection.Top))
            top -= Vertical();

        if (Has(direction, BoundsDirection.Bottom))
            bottom += Vertical();

        return BoundsGeometry.Normalize(
            new Point(left, top),
            new Point(right, bottom));
    }

    private static Rect Move(
        Rect bounds,
        Rect reference,
        BoundsOperation operation)
    {
        var x = operation.Vector.X *
            ResolveDistance(operation.Extent, reference.Width);

        var y = operation.Vector.Y *
            ResolveDistance(operation.Extent, reference.Height);

        return BoundsGeometry.Normalize(
            new Point(bounds.Left + x, bounds.Top + y),
            new Point(bounds.Right + x, bounds.Bottom + y));
    }

    internal static Size ResolveContribution(
    BoundsConfiguration configuration,
    Rect effective)
    {
        Validate(effective);

        var width = effective.Width;
        var height = effective.Height;

        if (configuration.Operations.IsDefaultOrEmpty)
            return new Size(width, height);

        foreach (var operation in configuration.Operations)
        {
            if (operation.Kind != BoundsOperationKind.Relinquish)
                continue;

            var direction = operation.Direction;
            var extent = operation.Extent;

            var horizontal =
                (Has(direction, BoundsDirection.Left) ? 1 : 0) +
                (Has(direction, BoundsDirection.Right) ? 1 : 0);

            var vertical =
                (Has(direction, BoundsDirection.Top) ? 1 : 0) +
                (Has(direction, BoundsDirection.Bottom) ? 1 : 0);

            if (horizontal > 0)
            {
                width = extent.IsAuto
                    ? 0
                    : Math.Max(
                        0,
                        width - horizontal *
                        ResolveDistance(extent, effective.Width));
            }

            if (vertical > 0)
            {
                height = extent.IsAuto
                    ? 0
                    : Math.Max(
                        0,
                        height - vertical *
                        ResolveDistance(extent, effective.Height));
            }
        }

        return new Size(width, height);
    }

    private static double ResolveDistance(
        BoundsExtent extent,
        double referenceExtent)
        => extent.Kind switch
        {
            BoundsExtentKind.Pixels => extent.Value,

            BoundsExtentKind.Relative =>
                extent.Value * referenceExtent,

            _ => throw new InvalidOperationException(
                "Automatic distances require content measurement.")
        };

    private static bool Has(
        BoundsDirection value,
        BoundsDirection flag)
        => (value & flag) == flag;

    internal static Rect Union(Rect first, Rect second)
    {
        Validate(first);
        Validate(second);

        var left = Math.Min(first.Left, second.Left);
        var top = Math.Min(first.Top, second.Top);
        var right = Math.Max(first.Right, second.Right);
        var bottom = Math.Max(first.Bottom, second.Bottom);

        var result = new Rect(
            left,
            top,
            right - left,
            bottom - top);

        Validate(result);
        return result;
    }

    internal static void Validate(Rect bounds)
    {
        if (!double.IsFinite(bounds.X) ||
            !double.IsFinite(bounds.Y) ||
            !double.IsFinite(bounds.Width) ||
            !double.IsFinite(bounds.Height) ||
            !double.IsFinite(bounds.Right) ||
            !double.IsFinite(bounds.Bottom) ||
            bounds.Width < 0 ||
            bounds.Height < 0)
        {
            throw new InvalidOperationException(
                "Resolved bounds must be finite and nonnegative in extent.");
        }
    }
}