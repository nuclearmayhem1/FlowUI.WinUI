# `NativeCoreController`

[Index](../Index.md) · [All types](../Glossary.md) · [Native compatibility and lifetime](../topics/hosting.md#compatibility-gate) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Rendering` · class

Owns attachment, native lifetime and restoration for one verified core.

## Declaration

```csharp
internal sealed class NativeCoreController : IDisposable
```

`Rendering/NativeCoreController.cs` L9–175

**Types named in signatures**  
[`NativeCoreResolver`](NativeCoreResolver.md) · [`NativeCoreShadowTable`](NativeCoreShadowTable.md)

## Members

**Implementation**  
[`Active`](NativeCoreController.md#m-active-1) · [`_native`](NativeCoreController.md#m-native-2) · [`_table`](NativeCoreController.md#m-table-3) · [`_core`](NativeCoreController.md#m-core-4) · [`_identity`](NativeCoreController.md#m-identity-5) · [`_disposed`](NativeCoreController.md#m-disposed-6) · [`Measure`](NativeCoreController.md#m-measure-7) · [`Arrange`](NativeCoreController.md#m-arrange-8) · [`PresentationOverride`](NativeCoreController.md#m-presentationoverride-9) · [`Find`](NativeCoreController.md#m-find-10) · [`GetController`](NativeCoreController.md#m-getcontroller-11) · [`Core`](NativeCoreController.md#m-core-12) · [`Table`](NativeCoreController.md#m-table-13) · [`IsAttached`](NativeCoreController.md#m-isattached-14) · [`ActiveCount`](NativeCoreController.md#m-activecount-15) · [`NativeCoreController`](NativeCoreController.md#m-nativecorecontroller-16) · [`Attach`](NativeCoreController.md#m-attach-17) · [`Dispose`](NativeCoreController.md#m-dispose-18)

<a id="m-active-1"></a>

### `Active`

```csharp
private static readonly ConcurrentDictionary<nint, NativeCoreController> Active
```

`Rendering/NativeCoreController.cs` L11–12

Local names in the expression or body  
[`NativeCoreController`](NativeCoreController.md#m-nativecorecontroller-16)

<a id="m-native-2"></a>

### `_native`

```csharp
private readonly FrameworkElement _native
```

`Rendering/NativeCoreController.cs` L14

<a id="m-table-3"></a>

### `_table`

```csharp
private readonly NativeCoreShadowTable _table
```

`Rendering/NativeCoreController.cs` L15

<a id="m-core-4"></a>

### `_core`

```csharp
private readonly nint _core
```

`Rendering/NativeCoreController.cs` L16

<a id="m-identity-5"></a>

### `_identity`

```csharp
private nint _identity
```

`Rendering/NativeCoreController.cs` L18

<a id="m-disposed-6"></a>

### `_disposed`

```csharp
private bool _disposed
```

`Rendering/NativeCoreController.cs` L19

<a id="m-measure-7"></a>

### `Measure`

```csharp
internal Func<Size, Func<Size, Size>, Size>? Measure { get; set; }
```

`Rendering/NativeCoreController.cs` L21

<a id="m-arrange-8"></a>

### `Arrange`

```csharp
internal Func<Size, Func<Size, Size>, Size>? Arrange { get; set; }
```

`Rendering/NativeCoreController.cs` L22

<a id="m-presentationoverride-9"></a>

### `PresentationOverride`

```csharp
internal (double? Width, double? Height)? PresentationOverride { get; set; }
```

`Rendering/NativeCoreController.cs` L25

<a id="m-find-10"></a>

### `Find`

```csharp
internal static NativeCoreController? Find(nint core)
```

`Rendering/NativeCoreController.cs` L27–28

Local names in the expression or body  
[`Active`](NativeCoreController.md#m-active-1)

<a id="m-getcontroller-11"></a>

### `GetController`

```csharp
internal static NativeCoreController? GetController(FrameworkElement native)
```

`Rendering/NativeCoreController.cs` L30–49

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`Active`](NativeCoreController.md#m-active-1) · [`_identity`](NativeCoreController.md#m-identity-5) · [`IsAttached`](NativeCoreController.md#m-isattached-14)

<a id="m-core-12"></a>

### `Core`

```csharp
internal nint Core { get; }
```

`Rendering/NativeCoreController.cs` L51

Local names in the expression or body  
[`_core`](NativeCoreController.md#m-core-4)

Expression  `_core`

<a id="m-table-13"></a>

### `Table`

```csharp
internal NativeCoreShadowTable Table { get; }
```

`Rendering/NativeCoreController.cs` L53

Local names in the expression or body  
[`_table`](NativeCoreController.md#m-table-3)

Expression  `_table`

<a id="m-isattached-14"></a>

### `IsAttached`

```csharp
internal bool IsAttached { get; }
```

`Rendering/NativeCoreController.cs` L55

Local names in the expression or body  
[`_disposed`](NativeCoreController.md#m-disposed-6)

Expression  `!_disposed`

<a id="m-activecount-15"></a>

### `ActiveCount`

```csharp
internal static int ActiveCount { get; }
```

`Rendering/NativeCoreController.cs` L57

Local names in the expression or body  
[`Active`](NativeCoreController.md#m-active-1)

Expression  `Active.Count`

<a id="m-nativecorecontroller-16"></a>

### `NativeCoreController`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
private NativeCoreController( FrameworkElement native, NativeCoreResolver.Resolution resolution, NativeCoreShadowTable table, nint identity)
```

`Rendering/NativeCoreController.cs` L59–69

Local names in the expression or body  
[`_native`](NativeCoreController.md#m-native-2) · [`_table`](NativeCoreController.md#m-table-3) · [`_core`](NativeCoreController.md#m-core-4) · [`_identity`](NativeCoreController.md#m-identity-5) · [`Core`](NativeCoreController.md#m-core-12)

<a id="m-attach-17"></a>

### `Attach`

```csharp
internal static NativeCoreController Attach( FrameworkElement native)
```

`Rendering/NativeCoreController.cs` L71–139

Direct throws in source include `InvalidOperationException`, `NotSupportedException`.

Local names in the expression or body  
[`Active`](NativeCoreController.md#m-active-1) · [`Core`](NativeCoreController.md#m-core-12) · [`NativeCoreController`](NativeCoreController.md#m-nativecorecontroller-16)

<a id="m-dispose-18"></a>

### `Dispose`

```csharp
public void Dispose()
```

`Rendering/NativeCoreController.cs` L141–174

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`Active`](NativeCoreController.md#m-active-1) · [`_native`](NativeCoreController.md#m-native-2) · [`_table`](NativeCoreController.md#m-table-3) · [`_core`](NativeCoreController.md#m-core-4) · [`_identity`](NativeCoreController.md#m-identity-5) · [`_disposed`](NativeCoreController.md#m-disposed-6) · [`Measure`](NativeCoreController.md#m-measure-7) · [`Arrange`](NativeCoreController.md#m-arrange-8) · [`PresentationOverride`](NativeCoreController.md#m-presentationoverride-9)
