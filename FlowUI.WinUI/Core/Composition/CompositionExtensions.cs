using System;

namespace FlowUI.WinUI.Core;

public static class CompositionExtensions
{
    public static UIContainer Move(
        this UIContainer source,
        UIElement element,
        UIContainer destination,
        int? index = null)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);

        source.Children.Transfer(
            element, destination.Children, index);

        return source;
    }
}