using System;

namespace FlowUI.WinUI.Core;

public static class TagExtensions
{
    public static TElement Tag<TElement>(
        this TElement element,
        string tag)
        where TElement : UIElement
    {
        ArgumentNullException.ThrowIfNull(element);

        element.AddTag(tag);
        return element;
    }
}