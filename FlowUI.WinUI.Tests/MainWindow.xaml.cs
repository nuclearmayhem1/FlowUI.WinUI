using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Rendering;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace FlowUI.WinUI.Tests;

public sealed partial class MainWindow : Window
{
    private TestDashboard? _dashboard;

    public MainWindow()
    {
        InitializeComponent();
        var a = new UIApplication();
        var b = new UIApplication();

        var window = new UIWindow
        {
            Root = new UIStack
    {
        new UIText("Window test")
    }
        };

        a.Add(window);
        var title = new UIState<string>("Initial");

        window.Native(x => x.Title = title.Value);
        window.Open(false);
        title.Value = "Updated";
        a.Move(window, b);

        window.Close();

        window.Close();
        Closed += MainWindow_Closed;
    }

    private void TestHost_Loaded(object sender, RoutedEventArgs e)
    {
        ((Grid)sender).Loaded -= TestHost_Loaded;

        _dashboard = new TestDashboard(TestHost);

        DashboardHost.Content =
            WinUIRenderer.Mount(_dashboard.Root);
    }

    private void MainWindow_Closed(object sender, WindowEventArgs args)
    {
        if (DashboardHost.Content is FrameworkElement mounted)
            WinUIRenderer.Unmount(mounted);

        DashboardHost.Content = null;
        _dashboard = null;
    }
}