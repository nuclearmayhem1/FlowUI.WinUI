using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml;
using Windows.Foundation;
using UIElement = FlowUI.WinUI.Core.UIElement;
using System;

namespace FlowUI.WinUI.Components;

public enum UIOrientation
{
    Vertical,
    Horizontal
}

public class UIStack : ContainerComponent<UIStack, StackPanel>
{
    public UIProperty<UIOrientation> Orientation { get; }

    /// <summary>
    /// Fraction of each preceding member's layout contribution retained along
    /// the stack axis. One is an ordinary stack; zero overlaps all members.
    /// The final visible member always retains its full contribution.
    /// </summary>
    public UIProperty<double> Expansion { get; }

    public UIStack(
        UIOrientation orientation = UIOrientation.Vertical,
        string? name = null) : this(1d, orientation, name)
    { }

    public UIStack(
        double expansion,
        UIOrientation orientation = UIOrientation.Vertical,
        string? name = null) : base(name)
    {
        Orientation = Property(nameof(Orientation), orientation);
        Expansion = Property(nameof(Expansion), expansion,
            validate: double.IsFinite, coerce: v => Math.Clamp(v, 0d, 1d));
    }

    protected override StackPanel Create()
        => new ExpandingStackPanel();

    protected override IChildHost CreateChildHost(StackPanel native)
        => ChildHost.Panel(native);

    protected override void Configure(ComponentContext<StackPanel> context)
    {
        context.Bind(Orientation, (native, value) =>
            native.Orientation = value == UIOrientation.Horizontal
                ? Microsoft.UI.Xaml.Controls.Orientation.Horizontal
                : Microsoft.UI.Xaml.Controls.Orientation.Vertical);

        context.Bind(Expansion, (native, value) =>
        {
            if (native is ExpandingStackPanel stack)
                stack.SetExpansion(value);
            else if (value != 1d)
                throw new NotSupportedException(
                    "Stack expansion requires UIStack's native presentation.");
        });
    }

    protected override UIElement CreateClone()
        => new UIStack(Expansion.Value, Orientation.Value);

    // Preserve the public StackPanel native contract. In the ordinary case
    // both layout passes delegate to WinUI's original implementation.
    private sealed class ExpandingStackPanel : StackPanel
    {
        private double _expansion = 1d;

        internal void SetExpansion(double expansion)
        {
            if (_expansion == expansion)
                return;

            _expansion = expansion;
            InvalidateMeasure();
            InvalidateArrange();
        }

        private bool IsHorizontal
            => Orientation == Microsoft.UI.Xaml.Controls.Orientation.Horizontal;

        private double Along(Size size)
            => IsHorizontal ? size.Width : size.Height;

        protected override Size MeasureOverride(Size availableSize)
        {
            // WinUI still measures the original children under its normal
            // constraints, including their independent FlowUI bounds.
            var desired = base.MeasureOverride(availableSize);

            if (_expansion == 1d)
                return desired;

            double relinquished = 0;
            double previous = 0;
            bool hasPrevious = false;

            foreach (var child in Children)
            {
                if (child.Visibility == Visibility.Collapsed)
                    continue;

                if (hasPrevious)
                    relinquished += (previous + Spacing) * (1d - _expansion);

                previous = Along(child.DesiredSize);
                hasPrevious = true;
            }

            // Only the advancement between visible members is compressed.
            // Native cross-axis measurement, padding and border are retained.
            return IsHorizontal
                ? new Size(Math.Max(0, desired.Width - relinquished), desired.Height)
                : new Size(desired.Width, Math.Max(0, desired.Height - relinquished));
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            if (_expansion == 1d)
                return base.ArrangeOverride(finalSize);

            bool horizontal = IsHorizontal;
            var padding = Padding;
            var border = BorderThickness;
            double left = padding.Left + border.Left;
            double top = padding.Top + border.Top;
            double width = Math.Max(0, finalSize.Width - left - padding.Right - border.Right);
            double height = Math.Max(0, finalSize.Height - top - padding.Bottom - border.Bottom);
            double position = 0;

            foreach (var child in Children)
            {
                if (child.Visibility == Visibility.Collapsed)
                    continue;

                var desired = child.DesiredSize;

                // The child receives its complete original layout slot.
                // Only the starting position of its successor is compressed.
                child.Arrange(horizontal
                    ? new Rect(left + position, top, desired.Width, Math.Max(height, desired.Height))
                    : new Rect(left, top + position, Math.Max(width, desired.Width), desired.Height));

                position += (Along(desired) + Spacing) * _expansion;
            }

            // Relinquished extent is intentionally excluded from the panel's
            // layout contribution, even if an earlier child visually overhangs.
            return finalSize;
        }
    }
}
