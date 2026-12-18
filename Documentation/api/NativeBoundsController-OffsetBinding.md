# `NativeBoundsController.OffsetBinding`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Rendering` · class

Nested class used by `NativeBoundsController`. Integrates natural measurement, placement, clipping and displacement with native layout.

Containing type [`NativeBoundsController`](NativeBoundsController.md)

## Declaration

```csharp
private sealed class OffsetBinding : IDisposable
```

`Rendering/NativeLayout/NativeBoundsController.cs` L261–379

**Types named in signatures**  
[`NativeOffsetController`](NativeOffsetController.md)

## Members

**Implementation**  
[`_native`](NativeBoundsController-OffsetBinding.md#m-native-1) · [`_controller`](NativeBoundsController-OffsetBinding.md#m-controller-2) · [`_requested`](NativeBoundsController-OffsetBinding.md#m-requested-3) · [`_listening`](NativeBoundsController-OffsetBinding.md#m-listening-4) · [`_disposed`](NativeBoundsController-OffsetBinding.md#m-disposed-5) · [`_waitingForLoad`](NativeBoundsController-OffsetBinding.md#m-waitingforload-6) · [`OffsetBinding`](NativeBoundsController-OffsetBinding.md#m-offsetbinding-7) · [`SetDisplacement`](NativeBoundsController-OffsetBinding.md#m-setdisplacement-8) · [`WaitForLoad`](NativeBoundsController-OffsetBinding.md#m-waitforload-9) · [`Apply`](NativeBoundsController-OffsetBinding.md#m-apply-10) · [`OnLoaded`](NativeBoundsController-OffsetBinding.md#m-onloaded-11) · [`OnUnloaded`](NativeBoundsController-OffsetBinding.md#m-onunloaded-12) · [`Detach`](NativeBoundsController-OffsetBinding.md#m-detach-13) · [`StopWaitingForLoad`](NativeBoundsController-OffsetBinding.md#m-stopwaitingforload-14) · [`StopListening`](NativeBoundsController-OffsetBinding.md#m-stoplistening-15) · [`Dispose`](NativeBoundsController-OffsetBinding.md#m-dispose-16)

<a id="m-native-1"></a>

### `_native`

```csharp
private readonly FrameworkElement _native
```

`Rendering/NativeLayout/NativeBoundsController.cs` L263

<a id="m-controller-2"></a>

### `_controller`

```csharp
private NativeOffsetController? _controller
```

`Rendering/NativeLayout/NativeBoundsController.cs` L264

<a id="m-requested-3"></a>

### `_requested`

```csharp
private Vector3 _requested
```

`Rendering/NativeLayout/NativeBoundsController.cs` L265

<a id="m-listening-4"></a>

### `_listening`

```csharp
private bool _listening
```

`Rendering/NativeLayout/NativeBoundsController.cs` L266

<a id="m-disposed-5"></a>

### `_disposed`

```csharp
private bool _disposed
```

`Rendering/NativeLayout/NativeBoundsController.cs` L267

<a id="m-waitingforload-6"></a>

### `_waitingForLoad`

```csharp
private bool _waitingForLoad
```

`Rendering/NativeLayout/NativeBoundsController.cs` L269

<a id="m-offsetbinding-7"></a>

### `OffsetBinding`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public OffsetBinding(FrameworkElement native)
```

`Rendering/NativeLayout/NativeBoundsController.cs` L271

Local names in the expression or body  
[`_native`](NativeBoundsController-OffsetBinding.md#m-native-1)

<a id="m-setdisplacement-8"></a>

### `SetDisplacement`

```csharp
public void SetDisplacement(Vector3 displacement)
```

`Rendering/NativeLayout/NativeBoundsController.cs` L273–293

Direct throws in source include `ObjectDisposedException`.

Local names in the expression or body  
[`_native`](NativeBoundsController-OffsetBinding.md#m-native-1) · [`_controller`](NativeBoundsController-OffsetBinding.md#m-controller-2) · [`_requested`](NativeBoundsController-OffsetBinding.md#m-requested-3) · [`_listening`](NativeBoundsController-OffsetBinding.md#m-listening-4) · [`_disposed`](NativeBoundsController-OffsetBinding.md#m-disposed-5) · [`OffsetBinding`](NativeBoundsController-OffsetBinding.md#m-offsetbinding-7) · [`WaitForLoad`](NativeBoundsController-OffsetBinding.md#m-waitforload-9) · [`Apply`](NativeBoundsController-OffsetBinding.md#m-apply-10) · [`OnUnloaded`](NativeBoundsController-OffsetBinding.md#m-onunloaded-12)

<a id="m-waitforload-9"></a>

### `WaitForLoad`

```csharp
private void WaitForLoad()
```

`Rendering/NativeLayout/NativeBoundsController.cs` L295–302

Local names in the expression or body  
[`_native`](NativeBoundsController-OffsetBinding.md#m-native-1) · [`_waitingForLoad`](NativeBoundsController-OffsetBinding.md#m-waitingforload-6) · [`OnLoaded`](NativeBoundsController-OffsetBinding.md#m-onloaded-11)

<a id="m-apply-10"></a>

### `Apply`

```csharp
private void Apply()
```

`Rendering/NativeLayout/NativeBoundsController.cs` L304–324

Local names in the expression or body  
[`_native`](NativeBoundsController-OffsetBinding.md#m-native-1) · [`_controller`](NativeBoundsController-OffsetBinding.md#m-controller-2) · [`_requested`](NativeBoundsController-OffsetBinding.md#m-requested-3) · [`_disposed`](NativeBoundsController-OffsetBinding.md#m-disposed-5) · [`SetDisplacement`](NativeBoundsController-OffsetBinding.md#m-setdisplacement-8) · [`Detach`](NativeBoundsController-OffsetBinding.md#m-detach-13)

<a id="m-onloaded-11"></a>

### `OnLoaded`

```csharp
private void OnLoaded(object sender, RoutedEventArgs args)
```

`Rendering/NativeLayout/NativeBoundsController.cs` L326–330

Local names in the expression or body  
[`Apply`](NativeBoundsController-OffsetBinding.md#m-apply-10) · [`StopWaitingForLoad`](NativeBoundsController-OffsetBinding.md#m-stopwaitingforload-14)

<a id="m-onunloaded-12"></a>

### `OnUnloaded`

```csharp
private void OnUnloaded(object sender, RoutedEventArgs args)
```

`Rendering/NativeLayout/NativeBoundsController.cs` L332–336

Local names in the expression or body  
[`WaitForLoad`](NativeBoundsController-OffsetBinding.md#m-waitforload-9) · [`Detach`](NativeBoundsController-OffsetBinding.md#m-detach-13)

<a id="m-detach-13"></a>

### `Detach`

```csharp
private void Detach()
```

`Rendering/NativeLayout/NativeBoundsController.cs` L338–349

Local names in the expression or body  
[`_controller`](NativeBoundsController-OffsetBinding.md#m-controller-2) · [`Dispose`](NativeBoundsController-OffsetBinding.md#m-dispose-16)

<a id="m-stopwaitingforload-14"></a>

### `StopWaitingForLoad`

```csharp
private void StopWaitingForLoad()
```

`Rendering/NativeLayout/NativeBoundsController.cs` L351–358

Local names in the expression or body  
[`_native`](NativeBoundsController-OffsetBinding.md#m-native-1) · [`_waitingForLoad`](NativeBoundsController-OffsetBinding.md#m-waitingforload-6) · [`OnLoaded`](NativeBoundsController-OffsetBinding.md#m-onloaded-11)

<a id="m-stoplistening-15"></a>

### `StopListening`

```csharp
private void StopListening()
```

`Rendering/NativeLayout/NativeBoundsController.cs` L360–369

Local names in the expression or body  
[`_native`](NativeBoundsController-OffsetBinding.md#m-native-1) · [`_listening`](NativeBoundsController-OffsetBinding.md#m-listening-4) · [`OnUnloaded`](NativeBoundsController-OffsetBinding.md#m-onunloaded-12) · [`StopWaitingForLoad`](NativeBoundsController-OffsetBinding.md#m-stopwaitingforload-14)

<a id="m-dispose-16"></a>

### `Dispose`

```csharp
public void Dispose()
```

`Rendering/NativeLayout/NativeBoundsController.cs` L371–378

Local names in the expression or body  
[`_controller`](NativeBoundsController-OffsetBinding.md#m-controller-2) · [`_requested`](NativeBoundsController-OffsetBinding.md#m-requested-3) · [`_disposed`](NativeBoundsController-OffsetBinding.md#m-disposed-5) · [`Detach`](NativeBoundsController-OffsetBinding.md#m-detach-13) · [`StopListening`](NativeBoundsController-OffsetBinding.md#m-stoplistening-15)
