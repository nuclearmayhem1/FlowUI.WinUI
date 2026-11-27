using System;

namespace FlowUI.WinUI.Core;

public static class StylesheetExtensions
{
    public static TElement Stylesheet<TElement>(
        this TElement element,
        Stylesheet stylesheet)
        where TElement : UIContainer
    {
        ArgumentNullException.ThrowIfNull(element);

        element.SetStylesheet(stylesheet);

        return element;
    }

    public static UIWindow Stylesheet(
        this UIWindow window,
        Stylesheet stylesheet)
    {
        ArgumentNullException.ThrowIfNull(window);

        window.SetStylesheet(stylesheet);

        return window;
    }

    public static UIApplication Stylesheet(
        this UIApplication application,
        Stylesheet stylesheet)
    {
        ArgumentNullException.ThrowIfNull(application);

        application.SetStylesheet(stylesheet);

        return application;
    }
}