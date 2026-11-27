using System;
using Microsoft.UI.Xaml;

namespace FlowUI.WinUI.Core;

public static class WindowExtensions
{
    public static UIWindow Content(
        this UIWindow window,
        UIContainer root)
    {
        ArgumentNullException.ThrowIfNull(window);
        ArgumentNullException.ThrowIfNull(root);

        window.Root = root;

        return window;
    }

    public static UIWindow Factory(
    this UIWindow window,
    Func<Window> factory)
    {
        ArgumentNullException.ThrowIfNull(window);

        window.SetFactory(factory);

        return window;
    }

    public static UIWindow Wrap(
        this UIWindow window,
        Window nativeWindow)
    {
        ArgumentNullException.ThrowIfNull(window);

        window.Attach(nativeWindow);

        return window;
    }

    public static UIWindow Native(
    this UIWindow window,
    Action<Window> configure)
    {
        ArgumentNullException.ThrowIfNull(window);

        window.AddNativeConfiguration(configure);

        return window;
    }

    public static UIWindow Move(
        this UIWindow source,
        UIElement element,
        UIWindow destination,
        int? index = null)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(element);
        ArgumentNullException.ThrowIfNull(destination);

        source.VerifyAccess();
        destination.VerifyAccess();

        source.VerifyLifecycleIdle();
        destination.VerifyLifecycleIdle();

        if (!ReferenceEquals(source.Application, destination.Application))
            throw new InvalidOperationException(
                "Windows must belong to the same application.");

        if (!ReferenceEquals(element.Window, source))
            throw new InvalidOperationException(
                "The element does not belong to the source window.");

        var parent = element.Parent
            ?? throw new InvalidOperationException(
                "Window roots cannot be moved as elements.");

        var root = destination.Root
            ?? throw new InvalidOperationException(
                "The destination window does not have a content root.");

        parent.Move(element, root, index);

        return source;
    }
}