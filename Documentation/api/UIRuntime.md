# `UIRuntime`

[Index](../Index.md) · [All types](../Glossary.md) · [Host an application](../topics/hosting.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Standalone entry and exit helpers contributed by the application bootstrap.

This bootstrap source is included by the standalone package target. Check the consuming project before referencing it.

## Declaration

```csharp
public static class UIRuntime
```

`App.xaml.cs` L19–26

**Types named in signatures**  
[`UIApplication`](UIApplication.md)

## Members

**Public and protected**  
[`Run`](UIRuntime.md#m-run-1) · [`Exit`](UIRuntime.md#m-exit-2)

<a id="m-run-1"></a>

### `Run`

Enter once from the STA entry point with the configured logical application.

```csharp
public static void Run(UIApplication application)
```

`App.xaml.cs` L21–22

<a id="m-exit-2"></a>

### `Exit`

```csharp
public static void Exit()
```

`App.xaml.cs` L24–25
