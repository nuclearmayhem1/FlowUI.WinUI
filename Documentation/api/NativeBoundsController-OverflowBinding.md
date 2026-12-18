# `NativeBoundsController.OverflowBinding`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Rendering` · class

Nested class used by `NativeBoundsController`. Integrates natural measurement, placement, clipping and displacement with native layout.

Containing type [`NativeBoundsController`](NativeBoundsController.md)

## Declaration

```csharp
private sealed class OverflowBinding : IDisposable
```

`Rendering/NativeLayout/NativeBoundsController.cs` L171–256

## Members

**Implementation**  
[`ClipProperty`](NativeBoundsController-OverflowBinding.md#m-clipproperty-1) · [`_native`](NativeBoundsController-OverflowBinding.md#m-native-2) · [`_clip`](NativeBoundsController-OverflowBinding.md#m-clip-3) · [`_previousClip`](NativeBoundsController-OverflowBinding.md#m-previousclip-4) · [`_hadLocalClip`](NativeBoundsController-OverflowBinding.md#m-hadlocalclip-5) · [`_applying`](NativeBoundsController-OverflowBinding.md#m-applying-6) · [`_disposed`](NativeBoundsController-OverflowBinding.md#m-disposed-7) · [`_propertyToken`](NativeBoundsController-OverflowBinding.md#m-propertytoken-8) · [`OverflowBinding`](NativeBoundsController-OverflowBinding.md#m-overflowbinding-9) · [`CaptureNativeClip`](NativeBoundsController-OverflowBinding.md#m-capturenativeclip-10) · [`Update`](NativeBoundsController-OverflowBinding.md#m-update-11) · [`OnSizeChanged`](NativeBoundsController-OverflowBinding.md#m-onsizechanged-12) · [`OnClipChanged`](NativeBoundsController-OverflowBinding.md#m-onclipchanged-13) · [`Dispose`](NativeBoundsController-OverflowBinding.md#m-dispose-14)

<a id="m-clipproperty-1"></a>

### `ClipProperty`

```csharp
private static readonly DependencyProperty ClipProperty
```

`Rendering/NativeLayout/NativeBoundsController.cs` L173–174

<a id="m-native-2"></a>

### `_native`

```csharp
private readonly FrameworkElement _native
```

`Rendering/NativeLayout/NativeBoundsController.cs` L176

<a id="m-clip-3"></a>

### `_clip`

```csharp
private readonly RectangleGeometry _clip
```

`Rendering/NativeLayout/NativeBoundsController.cs` L177

<a id="m-previousclip-4"></a>

### `_previousClip`

```csharp
private RectangleGeometry? _previousClip
```

`Rendering/NativeLayout/NativeBoundsController.cs` L178

<a id="m-hadlocalclip-5"></a>

### `_hadLocalClip`

```csharp
private bool _hadLocalClip
```

`Rendering/NativeLayout/NativeBoundsController.cs` L179

<a id="m-applying-6"></a>

### `_applying`

```csharp
private bool _applying
```

`Rendering/NativeLayout/NativeBoundsController.cs` L180

<a id="m-disposed-7"></a>

### `_disposed`

```csharp
private bool _disposed
```

`Rendering/NativeLayout/NativeBoundsController.cs` L181

<a id="m-propertytoken-8"></a>

### `_propertyToken`

```csharp
private long _propertyToken
```

`Rendering/NativeLayout/NativeBoundsController.cs` L182

<a id="m-overflowbinding-9"></a>

### `OverflowBinding`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal OverflowBinding(FrameworkElement native)
```

`Rendering/NativeLayout/NativeBoundsController.cs` L184–196

Local names in the expression or body  
[`ClipProperty`](NativeBoundsController-OverflowBinding.md#m-clipproperty-1) · [`_native`](NativeBoundsController-OverflowBinding.md#m-native-2) · [`_propertyToken`](NativeBoundsController-OverflowBinding.md#m-propertytoken-8) · [`CaptureNativeClip`](NativeBoundsController-OverflowBinding.md#m-capturenativeclip-10) · [`Update`](NativeBoundsController-OverflowBinding.md#m-update-11) · [`OnSizeChanged`](NativeBoundsController-OverflowBinding.md#m-onsizechanged-12) · [`OnClipChanged`](NativeBoundsController-OverflowBinding.md#m-onclipchanged-13) · [`Dispose`](NativeBoundsController-OverflowBinding.md#m-dispose-14)

<a id="m-capturenativeclip-10"></a>

### `CaptureNativeClip`

```csharp
private void CaptureNativeClip()
```

`Rendering/NativeLayout/NativeBoundsController.cs` L198–207

Direct throws in source include `NotSupportedException`.

Local names in the expression or body  
[`ClipProperty`](NativeBoundsController-OverflowBinding.md#m-clipproperty-1) · [`_native`](NativeBoundsController-OverflowBinding.md#m-native-2) · [`_previousClip`](NativeBoundsController-OverflowBinding.md#m-previousclip-4) · [`_hadLocalClip`](NativeBoundsController-OverflowBinding.md#m-hadlocalclip-5)

<a id="m-update-11"></a>

### `Update`

```csharp
internal void Update()
```

`Rendering/NativeLayout/NativeBoundsController.cs` L209–224

Local names in the expression or body  
[`_native`](NativeBoundsController-OverflowBinding.md#m-native-2) · [`_clip`](NativeBoundsController-OverflowBinding.md#m-clip-3) · [`_applying`](NativeBoundsController-OverflowBinding.md#m-applying-6) · [`_disposed`](NativeBoundsController-OverflowBinding.md#m-disposed-7)

<a id="m-onsizechanged-12"></a>

### `OnSizeChanged`

```csharp
private void OnSizeChanged(object sender, SizeChangedEventArgs args)
```

`Rendering/NativeLayout/NativeBoundsController.cs` L226–227

Local names in the expression or body  
[`Update`](NativeBoundsController-OverflowBinding.md#m-update-11)

<a id="m-onclipchanged-13"></a>

### `OnClipChanged`

```csharp
private void OnClipChanged(DependencyObject sender, DependencyProperty property)
```

`Rendering/NativeLayout/NativeBoundsController.cs` L229–237

Local names in the expression or body  
[`_native`](NativeBoundsController-OverflowBinding.md#m-native-2) · [`_clip`](NativeBoundsController-OverflowBinding.md#m-clip-3) · [`_applying`](NativeBoundsController-OverflowBinding.md#m-applying-6) · [`_disposed`](NativeBoundsController-OverflowBinding.md#m-disposed-7) · [`CaptureNativeClip`](NativeBoundsController-OverflowBinding.md#m-capturenativeclip-10) · [`Update`](NativeBoundsController-OverflowBinding.md#m-update-11)

<a id="m-dispose-14"></a>

### `Dispose`

```csharp
public void Dispose()
```

`Rendering/NativeLayout/NativeBoundsController.cs` L239–255

Local names in the expression or body  
[`ClipProperty`](NativeBoundsController-OverflowBinding.md#m-clipproperty-1) · [`_native`](NativeBoundsController-OverflowBinding.md#m-native-2) · [`_clip`](NativeBoundsController-OverflowBinding.md#m-clip-3) · [`_previousClip`](NativeBoundsController-OverflowBinding.md#m-previousclip-4) · [`_hadLocalClip`](NativeBoundsController-OverflowBinding.md#m-hadlocalclip-5) · [`_disposed`](NativeBoundsController-OverflowBinding.md#m-disposed-7) · [`_propertyToken`](NativeBoundsController-OverflowBinding.md#m-propertytoken-8) · [`OnSizeChanged`](NativeBoundsController-OverflowBinding.md#m-onsizechanged-12)
