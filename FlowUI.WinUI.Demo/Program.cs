using System;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Demo.Views;
using Microsoft.UI.Xaml.Media;

namespace FlowUI.WinUI.Demo;

public static class Program
{
    [STAThread]
    public static void Main()
    {
        var application = new UIApplication("FlowUI Demo")
            .Add(new UIWindow("Main")
                .Content(DemoView.Build())
                .Native(window =>
                {
                    window.Title = "FlowUI — Demonstration";
                    window.SystemBackdrop = new MicaBackdrop();
                }));

        UIRuntime.Run(application);
    }
}