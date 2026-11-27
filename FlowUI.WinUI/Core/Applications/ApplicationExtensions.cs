using System;

namespace FlowUI.WinUI.Core;

public static class ApplicationExtensions
{
    public static UIApplication Activation(
        this UIApplication application,
        WindowActivationPolicy policy)
    {
        ArgumentNullException.ThrowIfNull(application);

        application.ActivationPolicy = policy;

        return application;
    }

    public static UIApplication Move(
        this UIApplication source,
        UIWindow window,
        UIApplication destination)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);

        source.Transfer(window, destination);

        return source;
    }
}