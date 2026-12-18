# `NativeLayoutController`

[Index](../Index.md) · [All types](../Glossary.md) · [Native compatibility and lifetime](../topics/hosting.md#compatibility-gate) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Rendering` · class

Projection support for native layout overrides. Check call sites before using this as an entry point.

## Declaration

```csharp
public class NativeLayoutController : DispatchProxy, ICustomQueryInterface
```

`Rendering/NativeLayout/NativeLayoutController.cs` L16–328

## Members

**Public and protected**  
[`NativeLayoutController`](NativeLayoutController.md#m-nativelayoutcontroller-15) · [`Invoke`](NativeLayoutController.md#m-invoke-33) · [`GetInterface`](NativeLayoutController.md#m-getinterface-34)

**Implementation**  
[`UnknownId`](NativeLayoutController.md#m-unknownid-1) · [`InspectableId`](NativeLayoutController.md#m-inspectableid-2) · [`OverridesId`](NativeLayoutController.md#m-overridesid-3) · [`OverrideMethods`](NativeLayoutController.md#m-overridemethods-4) · [`OriginalMeasure`](NativeLayoutController.md#m-originalmeasure-5) · [`OriginalArrange`](NativeLayoutController.md#m-originalarrange-6) · [`OriginalApplyTemplate`](NativeLayoutController.md#m-originalapplytemplate-7) · [`OriginalGoToElementState`](NativeLayoutController.md#m-originalgotoelementstate-8) · [`_inner`](NativeLayoutController.md#m-inner-9) · [`_innerOwner`](NativeLayoutController.md#m-innerowner-10) · [`_outerIdentity`](NativeLayoutController.md#m-outeridentity-11) · [`_innerIdentity`](NativeLayoutController.md#m-inneridentity-12) · [`_measureOriginal`](NativeLayoutController.md#m-measureoriginal-13) · [`_arrangeOriginal`](NativeLayoutController.md#m-arrangeoriginal-14) · [`Measure`](NativeLayoutController.md#m-measure-16) · [`Arrange`](NativeLayoutController.md#m-arrange-17) · [`Initialize`](NativeLayoutController.md#m-initialize-18) · [`InnerPointer`](NativeLayoutController.md#m-innerpointer-19) · [`AcquireInnerIdentity`](NativeLayoutController.md#m-acquireinneridentity-20) · [`RegisterIdentities`](NativeLayoutController.md#m-registeridentities-21) · [`ReleaseIdentities`](NativeLayoutController.md#m-releaseidentities-22) · [`Disconnect`](NativeLayoutController.md#m-disconnect-23) · [`ReleaseInner`](NativeLayoutController.md#m-releaseinner-24) · [`GetOriginalMethod`](NativeLayoutController.md#m-getoriginalmethod-25) · [`InvokeOriginal`](NativeLayoutController.md#m-invokeoriginal-26) · [`CreateSizeForwarder`](NativeLayoutController.md#m-createsizeforwarder-27) · [`ForwardSize`](NativeLayoutController.md#m-forwardsize-28) · [`MeasureOriginal`](NativeLayoutController.md#m-measureoriginal-29) · [`ArrangeOriginal`](NativeLayoutController.md#m-arrangeoriginal-30) · [`MeasureCore`](NativeLayoutController.md#m-measurecore-31) · [`ArrangeCore`](NativeLayoutController.md#m-arrangecore-32)

<a id="m-nativelayoutcontroller-15"></a>

### `NativeLayoutController`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public NativeLayoutController()
```

`Rendering/NativeLayout/NativeLayoutController.cs` L55–59

Local names in the expression or body  
[`_measureOriginal`](NativeLayoutController.md#m-measureoriginal-13) · [`_arrangeOriginal`](NativeLayoutController.md#m-arrangeoriginal-14) · [`MeasureOriginal`](NativeLayoutController.md#m-measureoriginal-29) · [`ArrangeOriginal`](NativeLayoutController.md#m-arrangeoriginal-30)

<a id="m-invoke-33"></a>

### `Invoke`

```csharp
protected override object? Invoke( MethodInfo? targetMethod, object?[]? args)
```

`Rendering/NativeLayout/NativeLayoutController.cs` L281–302

Direct throws in source include `NotSupportedException`.

Local names in the expression or body  
[`OriginalApplyTemplate`](NativeLayoutController.md#m-originalapplytemplate-7) · [`OriginalGoToElementState`](NativeLayoutController.md#m-originalgotoelementstate-8) · [`InvokeOriginal`](NativeLayoutController.md#m-invokeoriginal-26) · [`MeasureCore`](NativeLayoutController.md#m-measurecore-31) · [`ArrangeCore`](NativeLayoutController.md#m-arrangecore-32)

<a id="m-getinterface-34"></a>

### `GetInterface`

```csharp
public CustomQueryInterfaceResult GetInterface( ref Guid iid, out IntPtr pointer)
```

`Rendering/NativeLayout/NativeLayoutController.cs` L304–327

Local names in the expression or body  
[`UnknownId`](NativeLayoutController.md#m-unknownid-1) · [`InspectableId`](NativeLayoutController.md#m-inspectableid-2) · [`OverridesId`](NativeLayoutController.md#m-overridesid-3) · [`_inner`](NativeLayoutController.md#m-inner-9) · [`_innerOwner`](NativeLayoutController.md#m-innerowner-10)

<a id="m-unknownid-1"></a>

### `UnknownId`

```csharp
private static readonly Guid UnknownId
```

`Rendering/NativeLayout/NativeLayoutController.cs` L19–20

<a id="m-inspectableid-2"></a>

### `InspectableId`

```csharp
private static readonly Guid InspectableId
```

`Rendering/NativeLayout/NativeLayoutController.cs` L22–23

<a id="m-overridesid-3"></a>

### `OverridesId`

```csharp
private static readonly Guid OverridesId
```

`Rendering/NativeLayout/NativeLayoutController.cs` L25–26

<a id="m-overridemethods-4"></a>

### `OverrideMethods`

```csharp
private static readonly Type OverrideMethods
```

`Rendering/NativeLayout/NativeLayoutController.cs` L28–32

<a id="m-originalmeasure-5"></a>

### `OriginalMeasure`

```csharp
private static readonly Func<NativeReference, Size, Size> OriginalMeasure
```

`Rendering/NativeLayout/NativeLayoutController.cs` L34–35

Local names in the expression or body  
[`CreateSizeForwarder`](NativeLayoutController.md#m-createsizeforwarder-27)

<a id="m-originalarrange-6"></a>

### `OriginalArrange`

```csharp
private static readonly Func<NativeReference, Size, Size> OriginalArrange
```

`Rendering/NativeLayout/NativeLayoutController.cs` L37–38

Local names in the expression or body  
[`CreateSizeForwarder`](NativeLayoutController.md#m-createsizeforwarder-27)

<a id="m-originalapplytemplate-7"></a>

### `OriginalApplyTemplate`

```csharp
private static readonly MethodInfo OriginalApplyTemplate
```

`Rendering/NativeLayout/NativeLayoutController.cs` L40–41

Local names in the expression or body  
[`GetOriginalMethod`](NativeLayoutController.md#m-getoriginalmethod-25)

<a id="m-originalgotoelementstate-8"></a>

### `OriginalGoToElementState`

```csharp
private static readonly MethodInfo OriginalGoToElementState
```

`Rendering/NativeLayout/NativeLayoutController.cs` L43–44

Local names in the expression or body  
[`GetOriginalMethod`](NativeLayoutController.md#m-getoriginalmethod-25)

<a id="m-inner-9"></a>

### `_inner`

```csharp
private IntPtr _inner
```

`Rendering/NativeLayout/NativeLayoutController.cs` L46

<a id="m-innerowner-10"></a>

### `_innerOwner`

```csharp
private NativeReference? _innerOwner
```

`Rendering/NativeLayout/NativeLayoutController.cs` L47

<a id="m-outeridentity-11"></a>

### `_outerIdentity`

```csharp
private IntPtr _outerIdentity
```

`Rendering/NativeLayout/NativeLayoutController.cs` L49

<a id="m-inneridentity-12"></a>

### `_innerIdentity`

```csharp
private IntPtr _innerIdentity
```

`Rendering/NativeLayout/NativeLayoutController.cs` L50

<a id="m-measureoriginal-13"></a>

### `_measureOriginal`

```csharp
private readonly Func<Size, Size> _measureOriginal
```

`Rendering/NativeLayout/NativeLayoutController.cs` L52

<a id="m-arrangeoriginal-14"></a>

### `_arrangeOriginal`

```csharp
private readonly Func<Size, Size> _arrangeOriginal
```

`Rendering/NativeLayout/NativeLayoutController.cs` L53

<a id="m-measure-16"></a>

### `Measure`

```csharp
internal Func<Size, Func<Size, Size>, Size>? Measure { get; set; }
```

`Rendering/NativeLayout/NativeLayoutController.cs` L61–65

<a id="m-arrange-17"></a>

### `Arrange`

```csharp
internal Func<Size, Func<Size, Size>, Size>? Arrange { get; set; }
```

`Rendering/NativeLayout/NativeLayoutController.cs` L67–71

<a id="m-initialize-18"></a>

### `Initialize`

```csharp
internal void Initialize(IntPtr inner)
```

`Rendering/NativeLayout/NativeLayoutController.cs` L73–92

Direct throws in source include `ArgumentException`, `InvalidOperationException`.

Local names in the expression or body  
[`_inner`](NativeLayoutController.md#m-inner-9) · [`_innerOwner`](NativeLayoutController.md#m-innerowner-10) · [`Disconnect`](NativeLayoutController.md#m-disconnect-23)

<a id="m-innerpointer-19"></a>

### `InnerPointer`

```csharp
internal IntPtr InnerPointer { get; }
```

`Rendering/NativeLayout/NativeLayoutController.cs` L94

Local names in the expression or body  
[`_inner`](NativeLayoutController.md#m-inner-9)

Expression  `_inner`

<a id="m-acquireinneridentity-20"></a>

### `AcquireInnerIdentity`

```csharp
internal IntPtr AcquireInnerIdentity()
```

`Rendering/NativeLayout/NativeLayoutController.cs` L96–106

Local names in the expression or body  
[`_inner`](NativeLayoutController.md#m-inner-9) · [`_innerOwner`](NativeLayoutController.md#m-innerowner-10)

<a id="m-registeridentities-21"></a>

### `RegisterIdentities`

```csharp
internal void RegisterIdentities( Microsoft.UI.Xaml.FrameworkElement native)
```

`Rendering/NativeLayout/NativeLayoutController.cs` L108–131

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_outerIdentity`](NativeLayoutController.md#m-outeridentity-11) · [`_innerIdentity`](NativeLayoutController.md#m-inneridentity-12) · [`AcquireInnerIdentity`](NativeLayoutController.md#m-acquireinneridentity-20) · [`ReleaseIdentities`](NativeLayoutController.md#m-releaseidentities-22)

<a id="m-releaseidentities-22"></a>

### `ReleaseIdentities`

```csharp
internal void ReleaseIdentities()
```

`Rendering/NativeLayout/NativeLayoutController.cs` L133–149

Local names in the expression or body  
[`_outerIdentity`](NativeLayoutController.md#m-outeridentity-11) · [`_innerIdentity`](NativeLayoutController.md#m-inneridentity-12)

<a id="m-disconnect-23"></a>

### `Disconnect`

```csharp
internal void Disconnect()
```

`Rendering/NativeLayout/NativeLayoutController.cs` L151–155

Local names in the expression or body  
[`Measure`](NativeLayoutController.md#m-measure-16) · [`Arrange`](NativeLayoutController.md#m-arrange-17)

<a id="m-releaseinner-24"></a>

### `ReleaseInner`

```csharp
internal void ReleaseInner()
```

`Rendering/NativeLayout/NativeLayoutController.cs` L157–163

Local names in the expression or body  
[`_inner`](NativeLayoutController.md#m-inner-9) · [`_innerOwner`](NativeLayoutController.md#m-innerowner-10)

<a id="m-getoriginalmethod-25"></a>

### `GetOriginalMethod`

```csharp
private static MethodInfo GetOriginalMethod(string name)
```

`Rendering/NativeLayout/NativeLayoutController.cs` L165–172

Direct throws in source include `MissingMethodException`.

Local names in the expression or body  
[`OverrideMethods`](NativeLayoutController.md#m-overridemethods-4)

<a id="m-invokeoriginal-26"></a>

### `InvokeOriginal`

```csharp
private object? InvokeOriginal( MethodInfo method, params object?[] arguments)
```

`Rendering/NativeLayout/NativeLayoutController.cs` L174–216

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`OverridesId`](NativeLayoutController.md#m-overridesid-3) · [`_inner`](NativeLayoutController.md#m-inner-9) · [`_innerOwner`](NativeLayoutController.md#m-innerowner-10) · [`Invoke`](NativeLayoutController.md#m-invoke-33)

<a id="m-createsizeforwarder-27"></a>

### `CreateSizeForwarder`

```csharp
private static Func<NativeReference, Size, Size> CreateSizeForwarder(string name)
```

`Rendering/NativeLayout/NativeLayoutController.cs` L221–239

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`GetOriginalMethod`](NativeLayoutController.md#m-getoriginalmethod-25)

<a id="m-forwardsize-28"></a>

### `ForwardSize`

```csharp
private Size ForwardSize( Func<NativeReference, Size, Size> forward, Size size)
```

`Rendering/NativeLayout/NativeLayoutController.cs` L241–263

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`OverridesId`](NativeLayoutController.md#m-overridesid-3) · [`_inner`](NativeLayoutController.md#m-inner-9) · [`_innerOwner`](NativeLayoutController.md#m-innerowner-10)

<a id="m-measureoriginal-29"></a>

### `MeasureOriginal`

```csharp
private Size MeasureOriginal(Size available)
```

`Rendering/NativeLayout/NativeLayoutController.cs` L265–266

Local names in the expression or body  
[`OriginalMeasure`](NativeLayoutController.md#m-originalmeasure-5) · [`ForwardSize`](NativeLayoutController.md#m-forwardsize-28)

<a id="m-arrangeoriginal-30"></a>

### `ArrangeOriginal`

```csharp
private Size ArrangeOriginal(Size final)
```

`Rendering/NativeLayout/NativeLayoutController.cs` L268–269

Local names in the expression or body  
[`OriginalArrange`](NativeLayoutController.md#m-originalarrange-6) · [`ForwardSize`](NativeLayoutController.md#m-forwardsize-28)

<a id="m-measurecore-31"></a>

### `MeasureCore`

```csharp
private Size MeasureCore(Size available)
```

`Rendering/NativeLayout/NativeLayoutController.cs` L271–274

Local names in the expression or body  
[`_measureOriginal`](NativeLayoutController.md#m-measureoriginal-13)

<a id="m-arrangecore-32"></a>

### `ArrangeCore`

```csharp
private Size ArrangeCore(Size final)
```

`Rendering/NativeLayout/NativeLayoutController.cs` L276–279

Local names in the expression or body  
[`_arrangeOriginal`](NativeLayoutController.md#m-arrangeoriginal-14)
