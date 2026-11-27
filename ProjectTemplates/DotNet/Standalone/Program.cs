using System;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Components;
using Microsoft.UI.Xaml.Media;

namespace FlowUIApp;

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
                    window.Title = "FlowUIApp";
                    window.SystemBackdrop = new MicaBackdrop();
                }));

        UIRuntime.Run(application);
    }
}