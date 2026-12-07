using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using Windows.Foundation;

namespace FlowUI.WinUI.Core.Component.GridLayout;

internal sealed class GridPresentationSurface : Panel
{
    internal FrameworkElement Content { get; }

    internal GridBoundaryOverlay Overlay { get; } = new();

    internal Size ArrangedSize { get; private set; }

    internal event Action? ArrangedSizeChanged;

    internal GridPresentationSurface(FrameworkElement content)
    {
        Content = content;

        Children.Add(Content);
        Children.Add(Overlay);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        Content.Measure(availableSize);
        Overlay.Measure(availableSize);

        return Content.DesiredSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var bounds = new Rect(
            0, 0, finalSize.Width, finalSize.Height);

        Content.Arrange(bounds);

        if (!ArrangedSize.Equals(finalSize))
        {
            ArrangedSize = finalSize;
            ArrangedSizeChanged?.Invoke();
        }

        Overlay.Arrange(bounds);

        return finalSize;
    }
}