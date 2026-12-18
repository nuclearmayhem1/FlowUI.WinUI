# `UIImage`

[Index](../Index.md) · [All types](../Glossary.md) · [Update state and commit input](../topics/state.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Components` · class

Projects an ImageSource with stretch, diagnostics and decode callbacks.

Nested declarations  
[`UIImage.ImageFailure`](UIImage-ImageFailure.md)

## Declaration

```csharp
public class UIImage : Component<UIImage, Image>
```

`Components/UIImage.cs` L15–334

**Types named in signatures**  
[`BoundsConfiguration`](BoundsConfiguration.md) · [`Component<TComponent, TNative>`](Component-TComponent-TNative.md) · [`ComponentContext<TNative>`](ComponentContext-TNative.md) · [`UILayer`](UILayer.md) · [`UIProperty<T>`](UIProperty-T.md)

## Members

**Public and protected**  
[`Source`](UIImage.md#m-source-1) · [`Stretch`](UIImage.md#m-stretch-2) · [`ShowError`](UIImage.md#m-showerror-3) · [`OnOpened`](UIImage.md#m-onopened-6) · [`OnFailed`](UIImage.md#m-onfailed-7) · [`UIImage`](UIImage.md#m-uiimage-8) · [`GetDecodedPixelSize`](UIImage.md#m-getdecodedpixelsize-9) · [`Configure`](UIImage.md#m-configure-10) · [`CreateClone`](UIImage.md#m-createclone-17)

**Implementation**  
[`ErrorLayerKey`](UIImage.md#m-errorlayerkey-4) · [`ErrorLayer`](UIImage.md#m-errorlayer-5) · [`ErrorOffset`](UIImage.md#m-erroroffset-11) · [`ErrorWidth`](UIImage.md#m-errorwidth-12) · [`ErrorHeight`](UIImage.md#m-errorheight-13) · [`NativeRectangle`](UIImage.md#m-nativerectangle-14) · [`ErrorBounds`](UIImage.md#m-errorbounds-15) · [`CreateErrorIcon`](UIImage.md#m-createerroricon-16)

<a id="m-source-1"></a>

### `Source`

Native image source. The component presents but does not own or dispose the source, and null clears the image.

```csharp
public UIProperty<ImageSource?> Source { get; }
```

`Components/UIImage.cs` L21

<a id="m-stretch-2"></a>

### `Stretch`

```csharp
public UIProperty<ImageStretch> Stretch { get; }
```

`Components/UIImage.cs` L23

<a id="m-showerror-3"></a>

### `ShowError`

Displays a dismissible image-anchored error, or a small error icon if the presentation has no suitable FlowUI window.

```csharp
public UIProperty<bool> ShowError { get; }
```

`Components/UIImage.cs` L29

<a id="m-onopened-6"></a>

### `OnOpened`

Forwarded when a native presentation reports ImageOpened.

```csharp
public Action? OnOpened { get; set; }
```

`Components/UIImage.cs` L37

<a id="m-onfailed-7"></a>

### `OnFailed`

Forwarded when a native presentation reports ImageFailed.

```csharp
public Action<string>? OnFailed { get; set; }
```

`Components/UIImage.cs` L40

<a id="m-uiimage-8"></a>

### `UIImage`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public UIImage( ImageSource? source = null, ImageStretch stretch = ImageStretch.Uniform, string? name = null) : base(name)
```

`Components/UIImage.cs` L42–51

Local names in the expression or body  
[`Source`](UIImage.md#m-source-1) · [`Stretch`](UIImage.md#m-stretch-2) · [`ShowError`](UIImage.md#m-showerror-3)

<a id="m-getdecodedpixelsize-9"></a>

### `GetDecodedPixelSize`

The result can be null while the source lacks available decoded dimensions.

Reads the current decoded bitmap dimensions in pixels, when available. This is a snapshot, not a reactive property or the arranged UI bounds. Read after OnOpened for sources that are decoded asynchronously. Returns null for unavailable or unsupported pixel dimensions.

```csharp
public Size? GetDecodedPixelSize()
```

`Components/UIImage.cs` L59–73

Local names in the expression or body  
[`Source`](UIImage.md#m-source-1)

<a id="m-configure-10"></a>

### `Configure`

Component configuration hook. Runs before the connection phase for this native mount.

```csharp
protected override void Configure(ComponentContext<Image> context)
```

`Components/UIImage.cs` L75–207

Local names in the expression or body  
[`Source`](UIImage.md#m-source-1) · [`Stretch`](UIImage.md#m-stretch-2) · [`ShowError`](UIImage.md#m-showerror-3) · [`ErrorLayerKey`](UIImage.md#m-errorlayerkey-4) · [`ErrorLayer`](UIImage.md#m-errorlayer-5) · [`OnOpened`](UIImage.md#m-onopened-6) · [`OnFailed`](UIImage.md#m-onfailed-7) · [`ErrorBounds`](UIImage.md#m-errorbounds-15) · [`CreateErrorIcon`](UIImage.md#m-createerroricon-16)

<a id="m-createclone-17"></a>

### `CreateClone`

Component-specific construction step of logical cloning. Check copied values and captured references.

```csharp
protected override FlowElement CreateClone()
```

`Components/UIImage.cs` L327–333

Local names in the expression or body  
[`ShowError`](UIImage.md#m-showerror-3) · [`OnOpened`](UIImage.md#m-onopened-6) · [`OnFailed`](UIImage.md#m-onfailed-7)

<a id="m-errorlayerkey-4"></a>

### `ErrorLayerKey`

```csharp
private const string ErrorLayerKey = "UIImage.Error"
```

`Components/UIImage.cs` L31

Local names in the expression or body  
[`UIImage`](UIImage.md#m-uiimage-8)

<a id="m-errorlayer-5"></a>

### `ErrorLayer`

```csharp
private UILayer? ErrorLayer { get; }
```

`Components/UIImage.cs` L33–34

Local names in the expression or body  
[`ErrorLayerKey`](UIImage.md#m-errorlayerkey-4)

Expression  `ExistingLayers?.FirstOrDefault(layer => layer.PresentationKey == ErrorLayerKey)`

<a id="m-erroroffset-11"></a>

### `ErrorOffset`

```csharp
private const double ErrorOffset = 32
```

`Components/UIImage.cs` L212

<a id="m-errorwidth-12"></a>

### `ErrorWidth`

```csharp
private const double ErrorWidth = 480
```

`Components/UIImage.cs` L213

<a id="m-errorheight-13"></a>

### `ErrorHeight`

```csharp
private const double ErrorHeight = 160
```

`Components/UIImage.cs` L214

<a id="m-nativerectangle-14"></a>

### `NativeRectangle`

```csharp
private static Rect NativeRectangle(FrameworkElement native)
```

`Components/UIImage.cs` L216–218

<a id="m-errorbounds-15"></a>

### `ErrorBounds`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
private static BoundsConfiguration ErrorBounds(FrameworkElement native, Size window)
```

`Components/UIImage.cs` L220–221

Local names in the expression or body  
[`NativeRectangle`](UIImage.md#m-nativerectangle-14)

```csharp
private static BoundsConfiguration ErrorBounds(Rect image, Size window)
```

`Components/UIImage.cs` L223–243

Local names in the expression or body  
[`ErrorOffset`](UIImage.md#m-erroroffset-11) · [`ErrorWidth`](UIImage.md#m-errorwidth-12) · [`ErrorHeight`](UIImage.md#m-errorheight-13)

<a id="m-createerroricon-16"></a>

### `CreateErrorIcon`

```csharp
private static WriteableBitmap CreateErrorIcon()
```

`Components/UIImage.cs` L246–268
