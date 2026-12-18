# `NativeCoreShadowTable`

[Index](../Index.md) · [All types](../Glossary.md) · [Native compatibility and lifetime](../topics/hosting.md#compatibility-gate) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Rendering` · class

Stores verified native layout callback routing and original dispatch information.

Nested declarations  
[`NativeCoreShadowTable.MeasureCoreCallback`](NativeCoreShadowTable-MeasureCoreCallback.md) · [`NativeCoreShadowTable.ArrangeCoreCallback`](NativeCoreShadowTable-ArrangeCoreCallback.md)

## Declaration

```csharp
internal sealed class NativeCoreShadowTable
```

`Rendering/NativeCoreShadowTable.cs` L9–356

**Types named in signatures**  
[`NativeCoreCompatibility`](NativeCoreCompatibility.md) · [`NativeCoreResolver`](NativeCoreResolver.md)

## Members

**Implementation**  
[`PrefixCount`](NativeCoreShadowTable.md#m-prefixcount-1) · [`ArrangeOverrideSlot`](NativeCoreShadowTable.md#m-arrangeoverrideslot-2) · [`Gate`](NativeCoreShadowTable.md#m-gate-3) · [`Tables`](NativeCoreShadowTable.md#m-tables-4) · [`Original`](NativeCoreShadowTable.md#m-original-5) · [`Shadow`](NativeCoreShadowTable.md#m-shadow-6) · [`EntryCount`](NativeCoreShadowTable.md#m-entrycount-7) · [`OriginalMeasure`](NativeCoreShadowTable.md#m-originalmeasure-8) · [`OriginalArrange`](NativeCoreShadowTable.md#m-originalarrange-9) · [`_allocation`](NativeCoreShadowTable.md#m-allocation-10) · [`_originalArrangeOverridePointer`](NativeCoreShadowTable.md#m-originalarrangeoverridepointer-11) · [`_originalArrangeOverride`](NativeCoreShadowTable.md#m-originalarrangeoverride-12) · [`_arrangeOverrideCallback`](NativeCoreShadowTable.md#m-arrangeoverridecallback-13) · [`_arrangeOverrideCallbackPointer`](NativeCoreShadowTable.md#m-arrangeoverridecallbackpointer-14) · [`_originalMeasure`](NativeCoreShadowTable.md#m-originalmeasure-15) · [`_originalArrange`](NativeCoreShadowTable.md#m-originalarrange-16) · [`_measureCallback`](NativeCoreShadowTable.md#m-measurecallback-17) · [`_arrangeCallback`](NativeCoreShadowTable.md#m-arrangecallback-18) · [`_measureCallbackPointer`](NativeCoreShadowTable.md#m-measurecallbackpointer-19) · [`_arrangeCallbackPointer`](NativeCoreShadowTable.md#m-arrangecallbackpointer-20) · [`_measureCount`](NativeCoreShadowTable.md#m-measurecount-21) · [`_arrangeCount`](NativeCoreShadowTable.md#m-arrangecount-22) · [`MeasureCount`](NativeCoreShadowTable.md#m-measurecount-23) · [`ArrangeCount`](NativeCoreShadowTable.md#m-arrangecount-24) · [`NativeCoreShadowTable`](NativeCoreShadowTable.md#m-nativecoreshadowtable-25) · [`GetOrCreate`](NativeCoreShadowTable.md#m-getorcreate-26) · [`VerifyCopy`](NativeCoreShadowTable.md#m-verifycopy-27) · [`TableCount`](NativeCoreShadowTable.md#m-tablecount-28) · [`OnMeasure`](NativeCoreShadowTable.md#m-onmeasure-29) · [`OnArrange`](NativeCoreShadowTable.md#m-onarrange-30) · [`OnArrangeOverride`](NativeCoreShadowTable.md#m-onarrangeoverride-31) · [`UnpackSize`](NativeCoreShadowTable.md#m-unpacksize-32) · [`PackSize`](NativeCoreShadowTable.md#m-packsize-33) · [`ReadSize`](NativeCoreShadowTable.md#m-readsize-34) · [`WriteSize`](NativeCoreShadowTable.md#m-writesize-35)

<a id="m-prefixcount-1"></a>

### `PrefixCount`

```csharp
private const int PrefixCount = 2
```

`Rendering/NativeCoreShadowTable.cs` L11

<a id="m-arrangeoverrideslot-2"></a>

### `ArrangeOverrideSlot`

```csharp
private const int ArrangeOverrideSlot = NativeCoreCompatibility.ArrangeOverrideSlot
```

`Rendering/NativeCoreShadowTable.cs` L12

<a id="m-gate-3"></a>

### `Gate`

```csharp
private static readonly object Gate
```

`Rendering/NativeCoreShadowTable.cs` L25

<a id="m-tables-4"></a>

### `Tables`

```csharp
private static readonly Dictionary<nint, NativeCoreShadowTable> Tables
```

`Rendering/NativeCoreShadowTable.cs` L27–28

Local names in the expression or body  
[`NativeCoreShadowTable`](NativeCoreShadowTable.md#m-nativecoreshadowtable-25)

<a id="m-original-5"></a>

### `Original`

```csharp
internal nint Original { get; }
```

`Rendering/NativeCoreShadowTable.cs` L30

<a id="m-shadow-6"></a>

### `Shadow`

```csharp
internal nint Shadow { get; }
```

`Rendering/NativeCoreShadowTable.cs` L31

<a id="m-entrycount-7"></a>

### `EntryCount`

```csharp
internal int EntryCount { get; }
```

`Rendering/NativeCoreShadowTable.cs` L32

<a id="m-originalmeasure-8"></a>

### `OriginalMeasure`

```csharp
internal nint OriginalMeasure { get; }
```

`Rendering/NativeCoreShadowTable.cs` L34

<a id="m-originalarrange-9"></a>

### `OriginalArrange`

```csharp
internal nint OriginalArrange { get; }
```

`Rendering/NativeCoreShadowTable.cs` L35

<a id="m-allocation-10"></a>

### `_allocation`

```csharp
private readonly nint _allocation
```

`Rendering/NativeCoreShadowTable.cs` L37

<a id="m-originalarrangeoverridepointer-11"></a>

### `_originalArrangeOverridePointer`

```csharp
private readonly nint _originalArrangeOverridePointer
```

`Rendering/NativeCoreShadowTable.cs` L38

<a id="m-originalarrangeoverride-12"></a>

### `_originalArrangeOverride`

```csharp
private readonly MeasureCoreCallback _originalArrangeOverride
```

`Rendering/NativeCoreShadowTable.cs` L39

<a id="m-arrangeoverridecallback-13"></a>

### `_arrangeOverrideCallback`

```csharp
private readonly MeasureCoreCallback _arrangeOverrideCallback
```

`Rendering/NativeCoreShadowTable.cs` L40

<a id="m-arrangeoverridecallbackpointer-14"></a>

### `_arrangeOverrideCallbackPointer`

```csharp
private readonly nint _arrangeOverrideCallbackPointer
```

`Rendering/NativeCoreShadowTable.cs` L41

<a id="m-originalmeasure-15"></a>

### `_originalMeasure`

```csharp
private readonly MeasureCoreCallback _originalMeasure
```

`Rendering/NativeCoreShadowTable.cs` L43

<a id="m-originalarrange-16"></a>

### `_originalArrange`

```csharp
private readonly ArrangeCoreCallback _originalArrange
```

`Rendering/NativeCoreShadowTable.cs` L44

<a id="m-measurecallback-17"></a>

### `_measureCallback`

```csharp
private readonly MeasureCoreCallback _measureCallback
```

`Rendering/NativeCoreShadowTable.cs` L46

<a id="m-arrangecallback-18"></a>

### `_arrangeCallback`

```csharp
private readonly ArrangeCoreCallback _arrangeCallback
```

`Rendering/NativeCoreShadowTable.cs` L47

<a id="m-measurecallbackpointer-19"></a>

### `_measureCallbackPointer`

```csharp
private readonly nint _measureCallbackPointer
```

`Rendering/NativeCoreShadowTable.cs` L49

<a id="m-arrangecallbackpointer-20"></a>

### `_arrangeCallbackPointer`

```csharp
private readonly nint _arrangeCallbackPointer
```

`Rendering/NativeCoreShadowTable.cs` L50

<a id="m-measurecount-21"></a>

### `_measureCount`

```csharp
private long _measureCount
```

`Rendering/NativeCoreShadowTable.cs` L52

<a id="m-arrangecount-22"></a>

### `_arrangeCount`

```csharp
private long _arrangeCount
```

`Rendering/NativeCoreShadowTable.cs` L53

<a id="m-measurecount-23"></a>

### `MeasureCount`

```csharp
internal long MeasureCount { get; }
```

`Rendering/NativeCoreShadowTable.cs` L55

Local names in the expression or body  
[`_measureCount`](NativeCoreShadowTable.md#m-measurecount-21)

Expression  `Interlocked.Read(ref _measureCount)`

<a id="m-arrangecount-24"></a>

### `ArrangeCount`

```csharp
internal long ArrangeCount { get; }
```

`Rendering/NativeCoreShadowTable.cs` L56

Local names in the expression or body  
[`_arrangeCount`](NativeCoreShadowTable.md#m-arrangecount-22)

Expression  `Interlocked.Read(ref _arrangeCount)`

<a id="m-nativecoreshadowtable-25"></a>

### `NativeCoreShadowTable`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
private NativeCoreShadowTable( NativeCoreResolver.Resolution resolution)
```

`Rendering/NativeCoreShadowTable.cs` L58–152

Direct throws in source include `InvalidOperationException`, `NotSupportedException`.

Local names in the expression or body  
[`PrefixCount`](NativeCoreShadowTable.md#m-prefixcount-1) · [`ArrangeOverrideSlot`](NativeCoreShadowTable.md#m-arrangeoverrideslot-2) · [`Original`](NativeCoreShadowTable.md#m-original-5) · [`Shadow`](NativeCoreShadowTable.md#m-shadow-6) · [`EntryCount`](NativeCoreShadowTable.md#m-entrycount-7) · [`OriginalMeasure`](NativeCoreShadowTable.md#m-originalmeasure-8) · [`OriginalArrange`](NativeCoreShadowTable.md#m-originalarrange-9) · [`_allocation`](NativeCoreShadowTable.md#m-allocation-10) · [`_originalArrangeOverridePointer`](NativeCoreShadowTable.md#m-originalarrangeoverridepointer-11) · [`_originalArrangeOverride`](NativeCoreShadowTable.md#m-originalarrangeoverride-12) · [`_arrangeOverrideCallback`](NativeCoreShadowTable.md#m-arrangeoverridecallback-13) · [`_arrangeOverrideCallbackPointer`](NativeCoreShadowTable.md#m-arrangeoverridecallbackpointer-14) · [`_originalMeasure`](NativeCoreShadowTable.md#m-originalmeasure-15) · [`_originalArrange`](NativeCoreShadowTable.md#m-originalarrange-16) · [`_measureCallback`](NativeCoreShadowTable.md#m-measurecallback-17) · [`_arrangeCallback`](NativeCoreShadowTable.md#m-arrangecallback-18) · [`_measureCallbackPointer`](NativeCoreShadowTable.md#m-measurecallbackpointer-19) · [`_arrangeCallbackPointer`](NativeCoreShadowTable.md#m-arrangecallbackpointer-20) · [`VerifyCopy`](NativeCoreShadowTable.md#m-verifycopy-27) · [`OnMeasure`](NativeCoreShadowTable.md#m-onmeasure-29) · [`OnArrange`](NativeCoreShadowTable.md#m-onarrange-30) · [`OnArrangeOverride`](NativeCoreShadowTable.md#m-onarrangeoverride-31)

<a id="m-getorcreate-26"></a>

### `GetOrCreate`

```csharp
internal static NativeCoreShadowTable GetOrCreate( NativeCoreResolver.Resolution resolution)
```

`Rendering/NativeCoreShadowTable.cs` L154–169

Local names in the expression or body  
[`Gate`](NativeCoreShadowTable.md#m-gate-3) · [`Tables`](NativeCoreShadowTable.md#m-tables-4) · [`NativeCoreShadowTable`](NativeCoreShadowTable.md#m-nativecoreshadowtable-25)

<a id="m-verifycopy-27"></a>

### `VerifyCopy`

```csharp
internal bool VerifyCopy()
```

`Rendering/NativeCoreShadowTable.cs` L171–209

Local names in the expression or body  
[`PrefixCount`](NativeCoreShadowTable.md#m-prefixcount-1) · [`ArrangeOverrideSlot`](NativeCoreShadowTable.md#m-arrangeoverrideslot-2) · [`Original`](NativeCoreShadowTable.md#m-original-5) · [`Shadow`](NativeCoreShadowTable.md#m-shadow-6) · [`EntryCount`](NativeCoreShadowTable.md#m-entrycount-7) · [`OriginalMeasure`](NativeCoreShadowTable.md#m-originalmeasure-8) · [`OriginalArrange`](NativeCoreShadowTable.md#m-originalarrange-9) · [`_originalArrangeOverridePointer`](NativeCoreShadowTable.md#m-originalarrangeoverridepointer-11) · [`_arrangeOverrideCallbackPointer`](NativeCoreShadowTable.md#m-arrangeoverridecallbackpointer-14) · [`_measureCallbackPointer`](NativeCoreShadowTable.md#m-measurecallbackpointer-19) · [`_arrangeCallbackPointer`](NativeCoreShadowTable.md#m-arrangecallbackpointer-20)

<a id="m-tablecount-28"></a>

### `TableCount`

```csharp
internal static int TableCount { get; }
```

`Rendering/NativeCoreShadowTable.cs` L211–218

Local names in the expression or body  
[`Gate`](NativeCoreShadowTable.md#m-gate-3) · [`Tables`](NativeCoreShadowTable.md#m-tables-4)

<a id="m-onmeasure-29"></a>

### `OnMeasure`

```csharp
private int OnMeasure( nint self, ulong availableSize, nint desiredSize)
```

`Rendering/NativeCoreShadowTable.cs` L220–252

Local names in the expression or body  
[`Original`](NativeCoreShadowTable.md#m-original-5) · [`_originalMeasure`](NativeCoreShadowTable.md#m-originalmeasure-15) · [`_measureCount`](NativeCoreShadowTable.md#m-measurecount-21) · [`UnpackSize`](NativeCoreShadowTable.md#m-unpacksize-32) · [`PackSize`](NativeCoreShadowTable.md#m-packsize-33) · [`ReadSize`](NativeCoreShadowTable.md#m-readsize-34) · [`WriteSize`](NativeCoreShadowTable.md#m-writesize-35)

<a id="m-onarrange-30"></a>

### `OnArrange`

```csharp
private int OnArrange( nint self, nint finalRect)
```

`Rendering/NativeCoreShadowTable.cs` L254–302

Local names in the expression or body  
[`Original`](NativeCoreShadowTable.md#m-original-5) · [`_originalArrange`](NativeCoreShadowTable.md#m-originalarrange-16) · [`_arrangeCount`](NativeCoreShadowTable.md#m-arrangecount-22) · [`ReadSize`](NativeCoreShadowTable.md#m-readsize-34) · [`WriteSize`](NativeCoreShadowTable.md#m-writesize-35)

<a id="m-onarrangeoverride-31"></a>

### `OnArrangeOverride`

```csharp
private int OnArrangeOverride(nint self, ulong finalSize, nint inkSize)
```

`Rendering/NativeCoreShadowTable.cs` L307–327

Local names in the expression or body  
[`_originalArrangeOverride`](NativeCoreShadowTable.md#m-originalarrangeoverride-12) · [`UnpackSize`](NativeCoreShadowTable.md#m-unpacksize-32) · [`PackSize`](NativeCoreShadowTable.md#m-packsize-33) · [`ReadSize`](NativeCoreShadowTable.md#m-readsize-34) · [`WriteSize`](NativeCoreShadowTable.md#m-writesize-35)

<a id="m-unpacksize-32"></a>

### `UnpackSize`

```csharp
private static Size UnpackSize(ulong bits)
```

`Rendering/NativeCoreShadowTable.cs` L329–331

<a id="m-packsize-33"></a>

### `PackSize`

```csharp
private static ulong PackSize(Size size, bool allowInfinity = false)
```

`Rendering/NativeCoreShadowTable.cs` L333–349

Direct throws in source include `InvalidOperationException`.

<a id="m-readsize-34"></a>

### `ReadSize`

```csharp
private static Size ReadSize(nint pointer)
```

`Rendering/NativeCoreShadowTable.cs` L351–352

Local names in the expression or body  
[`UnpackSize`](NativeCoreShadowTable.md#m-unpacksize-32)

<a id="m-writesize-35"></a>

### `WriteSize`

```csharp
private static void WriteSize(nint pointer, Size size)
```

`Rendering/NativeCoreShadowTable.cs` L354–355

Local names in the expression or body  
[`PackSize`](NativeCoreShadowTable.md#m-packsize-33)
