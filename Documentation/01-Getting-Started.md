# Getting started

[Documentation index](README.md)

## Requirements

Use a WinUI 3 desktop executable with .NET 10, C# 14, target framework `net10.0-windows10.0.19041.0`, minimum platform `10.0.17763.0` and Windows App SDK 2.7.0. Install the appropriate Windows development tools and SDK. FlowUI does not turn an ordinary console project into a fully configured WinUI project.

Add the package to your executable project once version 1.0.0 is available from your configured package source:

```xml
<ItemGroup>
    <PackageReference Include="FlowUI.WinUI" Version="1.0.0" />
</ItemGroup>
```

## Choose a hosting approach

Standalone hosting lets FlowUI start the native application. Integrated hosting lets an existing WinUI application mount FlowUI content. Both use the same logical components; the difference is who manages the native application lifetime.

### Standalone

In a configured WinUI executable, opt into the package bootstrap:

```xml
<PropertyGroup>
    <FlowUIStandalone>true</FlowUIStandalone>
</PropertyGroup>
```

Remove competing application definitions and entry points. The package links its own App.xaml and bootstrap code into the executable. A standalone project template can supply the surrounding project configuration.

```csharp
using System;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Components;
using Microsoft.UI.Xaml.Media;

public static class Program
{
    [STAThread]
    public static void Main()
    {
        var message = new UIText("Hello, FlowUI!");
        var root = new UIStack()
            .Add(message)
            .Add(new UIButton("Click me", () => message.Text.Value = "Clicked!"));

        var app = new UIApplication("Example")
            .Add(new UIWindow("Main")
                .Content(root)
                .Native(w =>
                {
                    w.Title = "My first FlowUI application";
                    w.SystemBackdrop = new MicaBackdrop();
                }));
        UIRuntime.Run(app);
    }
}
```

The text and button are logical objects. The renderer creates their native controls when the window opens. Clicking the button changes the logical text property, and the native TextBlock follows it.

### Integrated

Keep your existing App.xaml, application entry point and XamlControlsResources. Do not enable FlowUIStandalone. In an existing window, use a ContentControl named RootHost with stretch alignment. After InitializeComponent, on the UI thread:

```csharp
var root = new UIStack().Add(new UIText("Hello from FlowUI"));
var mounted = WinUIRenderer.Mount(root);
RootHost.Content = mounted;
```

Import `FlowUI.WinUI.Components` and `FlowUI.WinUI.Rendering`. Retain the returned FrameworkElement and unmount it when the host lifetime ends:

```csharp
WinUIRenderer.Unmount(mounted);
RootHost.Content = null;
```

Do not call UIRuntime.Run in an existing application. For a reloadable UserControl, pair mounting and unmounting with Loaded and Unloaded, guarding against duplicate mounts.

Next: [Composition](02-Composition.md).
