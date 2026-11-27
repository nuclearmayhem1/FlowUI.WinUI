using System;
using System.Threading;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using WinRT;

namespace FlowUI.WinUI.Core;

public static class RuntimeHost
{
    private static int _started;

    public static void Run(
        UIApplication application,
        Func<UIApplication, Application> factory)
    {
        ArgumentNullException.ThrowIfNull(application);
        ArgumentNullException.ThrowIfNull(factory);

        application.VerifyAccess();

        if (Application.Current != null)
            throw new InvalidOperationException(
                "A native application is already running.");

        if (Thread.CurrentThread.GetApartmentState() != ApartmentState.STA)
            throw new InvalidOperationException(
                "FlowUI must be started on an STA thread.");

        if (Interlocked.Exchange(ref _started, 1) != 0)
            throw new InvalidOperationException(
                "The native runtime can only be started once.");

        ComWrappersSupport.InitializeComWrappers();

        Application.Start(initialization =>
        {
            var context = new DispatcherQueueSynchronizationContext(
                DispatcherQueue.GetForCurrentThread());

            SynchronizationContext.SetSynchronizationContext(context);

            application.AcquireThreadAffinity();

            _ = factory(application);
        });
    }

    public static void Exit()
    {
        var application = Application.Current
            ?? throw new InvalidOperationException(
                "No native application is running.");

        application.Exit();
    }
}