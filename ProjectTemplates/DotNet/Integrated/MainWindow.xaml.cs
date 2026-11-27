using FlowUI.WinUI.Components;
using FlowUI.WinUI.Rendering;
using Microsoft.UI.Xaml;

namespace FlowUIApp;

public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        var root = new UIStack();

        RootHost.Content = WinUIRenderer.Mount(root);

        Closed += MainWindow_Closed;
    }

    private void MainWindow_Closed(object sender, WindowEventArgs args)
    {
        if (RootHost.Content is FrameworkElement element)
            WinUIRenderer.Unmount(element);

        RootHost.Content = null;
    }
}