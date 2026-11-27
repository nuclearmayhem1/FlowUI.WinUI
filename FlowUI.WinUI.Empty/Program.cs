using System;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Components;
using Microsoft.UI.Xaml.Media;

namespace FlowUI.WinUI.Empty;

public static class Program
{
    [STAThread]
    public static void Main()
    {
        var application = new UIApplication()
            .Add(new UIWindow()
                .Content(new UIStack())
                .Native(window =>
                {
                    window.Title = "FlowUI.WinUI.Empty";
                    window.SystemBackdrop = new MicaBackdrop();
                }));

        UIRuntime.Run(application);
    }
}