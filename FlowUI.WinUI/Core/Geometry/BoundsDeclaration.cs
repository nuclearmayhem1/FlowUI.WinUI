using System;
using Windows.Foundation;

namespace FlowUI.WinUI.Core;

/// <summary>Represents a fixed spatial configuration or an interpolation of two configurations.</summary>
public readonly record struct BoundsDeclaration
{
    public BoundsConfiguration Configuration { get; }

    public BoundsInterpolation? Interpolation { get; }

    public bool IsInterpolated => Interpolation.HasValue;

    public bool IsGeometryAuto =>
        !IsInterpolated && Configuration.IsFullAuto;

    internal bool ControlsWidth
    => Interpolation is { } interpolation
        ? interpolation.From.ControlsWidth ||
          interpolation.To.ControlsWidth
        : Configuration.ControlsWidth;

    internal bool ControlsHeight
        => Interpolation is { } interpolation
            ? interpolation.From.ControlsHeight ||
              interpolation.To.ControlsHeight
            : Configuration.ControlsHeight;

    public bool IsFullAuto =>
        IsGeometryAuto &&
        Overflow is BoundsOverflow.Auto or BoundsOverflow.Show;

    public BoundsOverflow Overflow => Configuration.Overflow;

    private BoundsDeclaration(BoundsConfiguration configuration)
    {
        Configuration = configuration;
        Interpolation = null;
    }

    private BoundsDeclaration(BoundsInterpolation interpolation)
    {
        Configuration = interpolation.To;
        Interpolation = interpolation;
    }

    public Rect Resolve(
        Func<BoundsConfiguration, Rect> resolver)
        => Interpolation is { } interpolation
            ? interpolation.Resolve(resolver)
            : resolver(Configuration);

    public static implicit operator BoundsDeclaration(
        BoundsConfiguration configuration)
        => new(configuration);

    public static implicit operator BoundsDeclaration(
        BoundsInterpolation interpolation)
        => new(interpolation);
}