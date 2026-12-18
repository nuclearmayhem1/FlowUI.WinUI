# `RuntimeApplication`

[Index](../Index.md) · [All types](../Glossary.md) · [Host an application](../topics/hosting.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

WinUI application created by the packaged standalone bootstrap. Launch forwards to UIApplication.

This bootstrap source is included by the standalone package target. Check the consuming project before referencing it.

## Declaration

```csharp
public sealed partial class RuntimeApplication : Application
```

`App.xaml.cs` L5–17

**Types named in signatures**  
[`UIApplication`](UIApplication.md)

## Members

**Public and protected**  
[`RuntimeApplication`](RuntimeApplication.md#m-runtimeapplication-2) · [`OnLaunched`](RuntimeApplication.md#m-onlaunched-3)

**Implementation**  
[`_flowApplication`](RuntimeApplication.md#m-flowapplication-1)

<a id="m-runtimeapplication-2"></a>

### `RuntimeApplication`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public RuntimeApplication(UIApplication application)
```

`App.xaml.cs` L9–13

Local names in the expression or body  
[`_flowApplication`](RuntimeApplication.md#m-flowapplication-1)

<a id="m-onlaunched-3"></a>

### `OnLaunched`

```csharp
protected override void OnLaunched(LaunchActivatedEventArgs args)
```

`App.xaml.cs` L15–16

Local names in the expression or body  
[`_flowApplication`](RuntimeApplication.md#m-flowapplication-1)

<a id="m-flowapplication-1"></a>

### `_flowApplication`

```csharp
private readonly UIApplication _flowApplication
```

`App.xaml.cs` L7
