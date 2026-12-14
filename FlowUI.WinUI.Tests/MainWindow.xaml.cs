using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Rendering;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace FlowUI.WinUI.Tests;

public sealed partial class MainWindow : Window
{
    private TestLauncher? _launcher;
    private TestDashboard? _dashboard;
    private UIStack? _playground;

    public MainWindow()
    {
        InitializeComponent();
        Closed += MainWindow_Closed;
    }

    private void TestHost_Loaded(object sender, RoutedEventArgs e)
    {
        ((Grid)sender).Loaded -= TestHost_Loaded;

        _launcher = new TestLauncher(
            () => DispatcherQueue.TryEnqueue(OpenDashboard),
            () => DispatcherQueue.TryEnqueue(OpenPlayground),
            () => DispatcherQueue.TryEnqueue(OpenTreeViewPlayground));

        DashboardHost.Content =
            WinUIRenderer.Mount(_launcher.Root);
    }

    private void OpenDashboard()
    {
        Unmount();

        _dashboard = new TestDashboard(TestHost);

        DashboardHost.Content =
            WinUIRenderer.Mount(_dashboard.Root);
    }

    private void OpenPlayground()
    {
        Unmount();

        _playground = FieldCommitmentPlayground.Create();

        DashboardHost.Content =
            WinUIRenderer.Mount(_playground);
    }

    private void OpenTreeViewPlayground()
    {
        Unmount();

        _playground = TreeViewPlayground.Create();

        DashboardHost.Content =
            WinUIRenderer.Mount(_playground);
    }

    private void Unmount()
    {
        if (DashboardHost.Content is FrameworkElement mounted)
            WinUIRenderer.Unmount(mounted);

        DashboardHost.Content = null;
    }

    private void MainWindow_Closed(object sender, WindowEventArgs args)
    {
        Unmount();

        _launcher = null;
        _dashboard = null;
        _playground = null;
    }
}