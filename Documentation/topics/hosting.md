# Hosting and deployment

[Working entry points](../UserContext.md) · [Maintenance](../UserMaintain.md) · [Findings](../Review.md)

For the uploaded source, use an x64 WinUI 3 desktop project. These are **edits to an existing executable project**, not a complete project file. Replace corresponding properties and package references. Remove competing conditional values, including ones in publish profiles. Keep the host's own packaging, runtime identifier and app manifest settings consistent.

```xml
<PropertyGroup>
  <UseWinUI>true</UseWinUI>
  <TargetFramework>net10.0-windows10.0.19041.0</TargetFramework>
  <TargetPlatformMinVersion>10.0.17763.0</TargetPlatformMinVersion>
  <LangVersion>14.0</LangVersion>
  <PlatformTarget>x64</PlatformTarget>
  <PublishTrimmed>false</PublishTrimmed>
</PropertyGroup>
<ItemGroup>
  <PackageReference Include="FlowUI.WinUI" Version="3.0.0" />
  <PackageReference Include="Microsoft.WindowsAppSDK" Version="2.7.0" />
</ItemGroup>
```

## Startup

**Standalone.** Add `<FlowUIStandalone>true</FlowUIStandalone>` to the executable's property group. The package ships `buildTransitive/FlowUI.WinUI.targets` plus bootstrap files. A raw ProjectReference does not by itself import a package's buildTransitive assets. Inspect the evaluated project if startup differs. Use one STA entry point and one application definition. Create logical windows and pass the application to UIRuntime.Run. Delay native work until WinUI initializes. Use the window's Native callback to set a title. Choose ActivationPolicy before launch when opening multiple windows.

**Integrated.** Keep the existing App.xaml. Mount a logical screen on the window's UI thread after InitializeComponent, insert the returned host into exactly one native location and retain the handle for Unmount. Example XAML inside the window's content grid follows.

```xml
<ContentControl x:Name="RootHost"
                HorizontalContentAlignment="Stretch"
                VerticalContentAlignment="Stretch" />
```

The host preserves a place for changing eligibility or presentation. Use logical tree operations for changes inside. Avoid editing the generated native child list. Integrated roots do not automatically acquire a logical UIWindow. Test overlays separately.

## Compatibility gate

The one native image profile in this snapshot targets Windows x64, Microsoft.UI.Xaml.dll, PE image size `0xE83000` and SHA-256 `92F7B9B7FD0A26368C6A28AFB34697A80AB88349032A701C86BCF89009916D76`. PE image size is distinct from file length. A prior consuming app on the developer's machine loaded that hash from Windows App Runtime 2.7.2.0 x64. That observation says nothing about another installation or future servicing.

For a running consumer called MyApp, run in 64-bit PowerShell under the same user.

```powershell
$module = (Get-Process -Name MyApp).Modules |
    Where-Object ModuleName -eq 'Microsoft.UI.Xaml.dll' |
    Select-Object -First 1
if ($module) {
    $module | Select-Object FileName, FileVersion
    Get-FileHash -LiteralPath $module.FileName -Algorithm SHA256
}
```

If the process exits early, capture the first exception and loaded module path in a debugger. Inspect inner exceptions for reflection failures. An installed package list cannot identify the module actually loaded. An exact file match still leaves native object and table checks. Never suppress the guards. Validate on the target machine before promising deployment. Self-contained .NET, Windows App SDK deployment and MSIX identity are separate choices.

## Release checklist

1. Restore a clean sample through the package and confirm the selected version, bootstrap and architecture.
2. Run both host modes, then publish and run the actual output outside the debugger. Check constructor preservation, default editors and array composition.
3. Check keyboard focus, resizing, error surfaces, close and reopen, including a second simultaneous window. Check that shutting a window detaches events.
4. Record the runtime fingerprint, OS, packaging mode and project switches. Repeat after runtime servicing.
