using Microsoft.UI.Xaml;

namespace FlowUI.WinUI.Core;

public sealed partial class RuntimeApplication : Application
{
    private readonly UIApplication _flowApplication;

    public RuntimeApplication(UIApplication application)
    {
        _flowApplication = application;
        InitializeComponent();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
        => _flowApplication.Activate();
}

public static class UIRuntime
{
    public static void Run(UIApplication application)
        => RuntimeHost.Run(application, app => new RuntimeApplication(app));

    public static void Exit()
        => RuntimeHost.Exit();
}