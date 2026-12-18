# `WinUIRenderer`

[Index](../Index.md) · [All types](../Glossary.md) · [Host an application](../topics/hosting.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Rendering` · class

Mounts logical roots, tracks native lifetimes and keeps eligible children in order.

## Declaration

```csharp
public static class WinUIRenderer
```

`Rendering/WinUIRenderer.cs` L21–834

**Types named in signatures**  
[`IChildHost`](IChildHost.md) · [`RenderErrorMode`](RenderErrorMode.md) · [`UIContainer`](UIContainer.md) · [`UIWindow`](UIWindow.md)

## Members

**Public and protected**  
[`ErrorMode`](WinUIRenderer.md#m-errormode-1) · [`Mount`](WinUIRenderer.md#m-mount-6) · [`Unmount`](WinUIRenderer.md#m-unmount-10)

**Implementation**  
[`RenderError`](WinUIRenderer.md#m-rendererror-2) · [`DeferDelete`](WinUIRenderer.md#m-deferdelete-3) · [`RenderSafe`](WinUIRenderer.md#m-rendersafe-4) · [`RenderTransactional`](WinUIRenderer.md#m-rendertransactional-5) · [`MountWindowRoot`](WinUIRenderer.md#m-mountwindowroot-7) · [`MountSubroot`](WinUIRenderer.md#m-mountsubroot-8) · [`MountCore`](WinUIRenderer.md#m-mountcore-9) · [`UnmountSubroot`](WinUIRenderer.md#m-unmountsubroot-11) · [`UnmountCore`](WinUIRenderer.md#m-unmountcore-12) · [`_subrootHosts`](WinUIRenderer.md#m-subroothosts-13) · [`_presentationScope`](WinUIRenderer.md#m-presentationscope-14) · [`CurrentPresentationScope`](WinUIRenderer.md#m-currentpresentationscope-15) · [`_transaction`](WinUIRenderer.md#m-transaction-16) · [`_threadCleanup`](WinUIRenderer.md#m-threadcleanup-17) · [`_cleanup`](WinUIRenderer.md#m-cleanup-18) · [`VerifyNativeAvailable`](WinUIRenderer.md#m-verifynativeavailable-19) · [`RegisterNativeCleanup`](WinUIRenderer.md#m-registernativecleanup-20) · [`RegisterCleanup`](WinUIRenderer.md#m-registercleanup-21) · [`Cleanup`](WinUIRenderer.md#m-cleanup-22) · [`ExecuteCleanup`](WinUIRenderer.md#m-executecleanup-23) · [`Render`](WinUIRenderer.md#m-render-24) · [`SyncChildren`](WinUIRenderer.md#m-syncchildren-25)

<a id="m-errormode-1"></a>

### `ErrorMode`

Controls how native construction failures are presented. Logical composition has a separate policy.

```csharp
public static RenderErrorMode ErrorMode { get; set; }
```

`Rendering/WinUIRenderer.cs` L23

<a id="m-mount-6"></a>

### `Mount`

Keep the returned FrameworkElement and attach it once. The host can outlive changes of the inner presentation.

```csharp
public static FrameworkElement Mount(FlowElement element)
```

`Rendering/WinUIRenderer.cs` L173–174

Local names in the expression or body  
[`MountCore`](WinUIRenderer.md#m-mountcore-9)

<a id="m-unmount-10"></a>

### `Unmount`

Detach the returned host from native content and pass that host back on the UI thread.

```csharp
public static void Unmount(FrameworkElement control)
```

`Rendering/WinUIRenderer.cs` L387–388

Local names in the expression or body  
[`UnmountCore`](WinUIRenderer.md#m-unmountcore-12)

<a id="m-rendererror-2"></a>

### `RenderError`

```csharp
private static FrameworkElement RenderError(FlowElement element, Exception exception)
```

`Rendering/WinUIRenderer.cs` L25–35

Local names in the expression or body  
[`ErrorMode`](WinUIRenderer.md#m-errormode-1)

<a id="m-deferdelete-3"></a>

### `DeferDelete`

```csharp
private static void DeferDelete(FlowElement element)
```

`Rendering/WinUIRenderer.cs` L37–73

<a id="m-rendersafe-4"></a>

### `RenderSafe`

```csharp
private static FrameworkElement? RenderSafe(FlowElement element, object presentationScope)
```

`Rendering/WinUIRenderer.cs` L75–99

Local names in the expression or body  
[`ErrorMode`](WinUIRenderer.md#m-errormode-1) · [`RenderError`](WinUIRenderer.md#m-rendererror-2) · [`DeferDelete`](WinUIRenderer.md#m-deferdelete-3) · [`RenderTransactional`](WinUIRenderer.md#m-rendertransactional-5)

<a id="m-rendertransactional-5"></a>

### `RenderTransactional`

```csharp
private static FrameworkElement RenderTransactional(FlowElement element, object presentationScope)
```

`Rendering/WinUIRenderer.cs` L101–171

Direct throws in source include `AggregateException`.

Local names in the expression or body  
[`_presentationScope`](WinUIRenderer.md#m-presentationscope-14) · [`_transaction`](WinUIRenderer.md#m-transaction-16) · [`RegisterCleanup`](WinUIRenderer.md#m-registercleanup-21) · [`Cleanup`](WinUIRenderer.md#m-cleanup-22) · [`Render`](WinUIRenderer.md#m-render-24)

<a id="m-mountwindowroot-7"></a>

### `MountWindowRoot`

```csharp
internal static FrameworkElement MountWindowRoot( UIContainer element, UIWindow window)
```

`Rendering/WinUIRenderer.cs` L176–179

Local names in the expression or body  
[`MountCore`](WinUIRenderer.md#m-mountcore-9)

<a id="m-mountsubroot-8"></a>

### `MountSubroot`

```csharp
internal static FrameworkElement MountSubroot( FlowElement element, FlowElement owner, object? presentationScope = null)
```

`Rendering/WinUIRenderer.cs` L181–185

Local names in the expression or body  
[`MountCore`](WinUIRenderer.md#m-mountcore-9)

<a id="m-mountcore-9"></a>

### `MountCore`

```csharp
private static FrameworkElement MountCore( FlowElement element, UIWindow? window, FlowElement? subrootAuthority, object? inheritedPresentationScope = null)
```

`Rendering/WinUIRenderer.cs` L187–385

Direct throws in source include `InvalidOperationException`, `AggregateException`.

Local names in the expression or body  
[`RenderSafe`](WinUIRenderer.md#m-rendersafe-4) · [`_subrootHosts`](WinUIRenderer.md#m-subroothosts-13) · [`RegisterCleanup`](WinUIRenderer.md#m-registercleanup-21) · [`Cleanup`](WinUIRenderer.md#m-cleanup-22) · [`ExecuteCleanup`](WinUIRenderer.md#m-executecleanup-23)

<a id="m-unmountsubroot-11"></a>

### `UnmountSubroot`

```csharp
internal static void UnmountSubroot( FrameworkElement control, FlowElement owner, bool automatic = false)
```

`Rendering/WinUIRenderer.cs` L390–394

Local names in the expression or body  
[`UnmountCore`](WinUIRenderer.md#m-unmountcore-12)

<a id="m-unmountcore-12"></a>

### `UnmountCore`

```csharp
private static void UnmountCore( FrameworkElement control, FlowElement? subrootAuthority, bool automatic = false)
```

`Rendering/WinUIRenderer.cs` L396–428

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_subrootHosts`](WinUIRenderer.md#m-subroothosts-13) · [`_cleanup`](WinUIRenderer.md#m-cleanup-18) · [`Cleanup`](WinUIRenderer.md#m-cleanup-22)

<a id="m-subroothosts-13"></a>

### `_subrootHosts`

```csharp
[ThreadStatic] private static Dictionary<FrameworkElement, FlowElement>? _subrootHosts
```

`Rendering/WinUIRenderer.cs` L430–431

<a id="m-presentationscope-14"></a>

### `_presentationScope`

```csharp
[ThreadStatic] private static object? _presentationScope
```

`Rendering/WinUIRenderer.cs` L435–436

<a id="m-currentpresentationscope-15"></a>

### `CurrentPresentationScope`

```csharp
internal static object? CurrentPresentationScope { get; }
```

`Rendering/WinUIRenderer.cs` L438

Local names in the expression or body  
[`_presentationScope`](WinUIRenderer.md#m-presentationscope-14)

Expression  `_presentationScope`

<a id="m-transaction-16"></a>

### `_transaction`

```csharp
[ThreadStatic] private static List<FrameworkElement>? _transaction
```

`Rendering/WinUIRenderer.cs` L440–441

<a id="m-threadcleanup-17"></a>

### `_threadCleanup`

```csharp
[ThreadStatic] private static Dictionary<FrameworkElement, List<Action>>? _threadCleanup
```

`Rendering/WinUIRenderer.cs` L442–443

<a id="m-cleanup-18"></a>

### `_cleanup`

```csharp
private static Dictionary<FrameworkElement, List<Action>> _cleanup { get; }
```

`Rendering/WinUIRenderer.cs` L445–446

Local names in the expression or body  
[`_threadCleanup`](WinUIRenderer.md#m-threadcleanup-17)

Expression  `_threadCleanup ??= new()`

<a id="m-verifynativeavailable-19"></a>

### `VerifyNativeAvailable`

```csharp
internal static void VerifyNativeAvailable(FrameworkElement native)
```

`Rendering/WinUIRenderer.cs` L450–456

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_cleanup`](WinUIRenderer.md#m-cleanup-18)

<a id="m-registernativecleanup-20"></a>

### `RegisterNativeCleanup`

```csharp
internal static void RegisterNativeCleanup(object control, Action cleanup)
```

`Rendering/WinUIRenderer.cs` L458–466

Direct throws in source include `ArgumentException`.

Local names in the expression or body  
[`RegisterCleanup`](WinUIRenderer.md#m-registercleanup-21)

<a id="m-registercleanup-21"></a>

### `RegisterCleanup`

```csharp
private static void RegisterCleanup(FrameworkElement control, Action cleanup)
```

`Rendering/WinUIRenderer.cs` L468–479

Local names in the expression or body  
[`_transaction`](WinUIRenderer.md#m-transaction-16) · [`_cleanup`](WinUIRenderer.md#m-cleanup-18)

<a id="m-cleanup-22"></a>

### `Cleanup`

```csharp
private static void Cleanup(FrameworkElement control)
```

`Rendering/WinUIRenderer.cs` L481–486

Local names in the expression or body  
[`_cleanup`](WinUIRenderer.md#m-cleanup-18) · [`ExecuteCleanup`](WinUIRenderer.md#m-executecleanup-23)

<a id="m-executecleanup-23"></a>

### `ExecuteCleanup`

```csharp
private static void ExecuteCleanup(IEnumerable<Action> actions)
```

`Rendering/WinUIRenderer.cs` L488–506

Direct throws in source include `AggregateException`.

<a id="m-render-24"></a>

### `Render`

```csharp
private static FrameworkElement Render(FlowElement element)
```

`Rendering/WinUIRenderer.cs` L508–528

Direct throws in source include `NotSupportedException`.

<a id="m-syncchildren-25"></a>

### `SyncChildren`

```csharp
internal static void SyncChildren( UIContainer container, FrameworkElement owner, IChildHost host)
```

`Rendering/WinUIRenderer.cs` L530–833

Direct throws in source include `AggregateException`.

Local names in the expression or body  
[`RenderSafe`](WinUIRenderer.md#m-rendersafe-4) · [`_presentationScope`](WinUIRenderer.md#m-presentationscope-14) · [`RegisterCleanup`](WinUIRenderer.md#m-registercleanup-21) · [`Cleanup`](WinUIRenderer.md#m-cleanup-22) · [`ExecuteCleanup`](WinUIRenderer.md#m-executecleanup-23)
