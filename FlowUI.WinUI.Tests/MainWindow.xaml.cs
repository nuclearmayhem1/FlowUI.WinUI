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
            () => DispatcherQueue.TryEnqueue(OpenTreeViewPlayground),
            () => DispatcherQueue.TryEnqueue(OpenSpatialShowcase));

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

    private void OpenSpatialShowcase()
    {
        Unmount();

        TestPane.Visibility = Visibility.Collapsed;
        Grid.SetColumnSpan(DashboardScroll, 2);
        _playground = SpatialShowcase.Create(() => DispatcherQueue.TryEnqueue(OpenLauncher));

        DashboardHost.Content =
            WinUIRenderer.Mount(_playground);
    }

    private void OpenLauncher()
    {
        Unmount();
        _playground = null;
        _dashboard = null;
        if (_launcher != null)
            DashboardHost.Content = WinUIRenderer.Mount(_launcher.Root);
    }

    private void Unmount()
    {
        if (DashboardHost.Content is FrameworkElement mounted)
            WinUIRenderer.Unmount(mounted);

        DashboardHost.Content = null;
        Grid.SetColumnSpan(DashboardScroll, 1);
        TestPane.Visibility = Visibility.Visible;
        DashboardScroll.ChangeView(null, 0, null, true);
    }

    private void MainWindow_Closed(object sender, WindowEventArgs args)
    {
        Unmount();

        _launcher = null;
        _dashboard = null;
        _playground = null;
    }
}