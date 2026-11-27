using System;

namespace FlowUI.WinUI.Core;

public static class CloningExtensions
{
    public static T Clone<T>(this T element)
        where T : UIElement
    {
        ArgumentNullException.ThrowIfNull(element);

        return (T)element.CloneCore();
    }

    public static UIWindow Clone(this UIWindow window)
    {
        ArgumentNullException.ThrowIfNull(window);

        return window.CloneCore();
    }

    public static UIApplication Clone(this UIApplication application)
    {
        ArgumentNullException.ThrowIfNull(application);

        return application.CloneCore();
    }
}