# `NativeCoreCompatibility`

[Index](../Index.md) · [All types](../Glossary.md) · [Native compatibility and lifetime](../topics/hosting.md#compatibility-gate) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Rendering` · class

Verifies platform and native module identity and records supported native layouts.

Nested declarations  
[`NativeCoreCompatibility.VtableProfile`](NativeCoreCompatibility-VtableProfile.md) · [`NativeCoreCompatibility.RuntimeStatus`](NativeCoreCompatibility-RuntimeStatus.md)

## Declaration

```csharp
internal static class NativeCoreCompatibility
```

`Rendering/NativeCoreCompatibility.cs` L10–269

## Members

**Implementation**  
[`MeasureSlot`](NativeCoreCompatibility.md#m-measureslot-1) · [`ArrangeSlot`](NativeCoreCompatibility.md#m-arrangeslot-2) · [`ArrangeOverrideSlot`](NativeCoreCompatibility.md#m-arrangeoverrideslot-3) · [`OrdinaryCoreOffset`](NativeCoreCompatibility.md#m-ordinarycoreoffset-4) · [`ManagedCoreOffset`](NativeCoreCompatibility.md#m-managedcoreoffset-5) · [`ImageSize`](NativeCoreCompatibility.md#m-imagesize-6) · [`ExpectedHash`](NativeCoreCompatibility.md#m-expectedhash-7) · [`Profiles`](NativeCoreCompatibility.md#m-profiles-8) · [`CompatibilityGate`](NativeCoreCompatibility.md#m-compatibilitygate-9) · [`_runtimeStatus`](NativeCoreCompatibility.md#m-runtimestatus-10) · [`Status`](NativeCoreCompatibility.md#m-status-11) · [`IsSupported`](NativeCoreCompatibility.md#m-issupported-12) · [`BaseAddress`](NativeCoreCompatibility.md#m-baseaddress-13) · [`UnsupportedReason`](NativeCoreCompatibility.md#m-unsupportedreason-14) · [`IsModuleAddress`](NativeCoreCompatibility.md#m-ismoduleaddress-15) · [`TryResolve`](NativeCoreCompatibility.md#m-tryresolve-16) · [`ResolveModuleBase`](NativeCoreCompatibility.md#m-resolvemodulebase-17)

<a id="m-measureslot-1"></a>

### `MeasureSlot`

```csharp
internal const int MeasureSlot = 113
```

`Rendering/NativeCoreCompatibility.cs` L12

<a id="m-arrangeslot-2"></a>

### `ArrangeSlot`

```csharp
internal const int ArrangeSlot = 114
```

`Rendering/NativeCoreCompatibility.cs` L13

<a id="m-arrangeoverrideslot-3"></a>

### `ArrangeOverrideSlot`

```csharp
internal const int ArrangeOverrideSlot = 176
```

`Rendering/NativeCoreCompatibility.cs` L14

<a id="m-ordinarycoreoffset-4"></a>

### `OrdinaryCoreOffset`

```csharp
internal const int OrdinaryCoreOffset = 0x80
```

`Rendering/NativeCoreCompatibility.cs` L16

<a id="m-managedcoreoffset-5"></a>

### `ManagedCoreOffset`

```csharp
internal const int ManagedCoreOffset = 0x98
```

`Rendering/NativeCoreCompatibility.cs` L17

<a id="m-imagesize-6"></a>

### `ImageSize`

```csharp
internal const int ImageSize = 0xE83000
```

`Rendering/NativeCoreCompatibility.cs` L19

<a id="m-expectedhash-7"></a>

### `ExpectedHash`

```csharp
private const string ExpectedHash = "92F7B9B7FD0A26368C6A28AFB34697A80AB88349032A701C86BCF89009916D76"
```

`Rendering/NativeCoreCompatibility.cs` L21–22

<a id="m-profiles-8"></a>

### `Profiles`

```csharp
private static readonly Dictionary<int, VtableProfile> Profiles
```

`Rendering/NativeCoreCompatibility.cs` L31–167

<a id="m-compatibilitygate-9"></a>

### `CompatibilityGate`

```csharp
private static readonly object CompatibilityGate
```

`Rendering/NativeCoreCompatibility.cs` L170

<a id="m-runtimestatus-10"></a>

### `_runtimeStatus`

```csharp
private static volatile RuntimeStatus? _runtimeStatus
```

`Rendering/NativeCoreCompatibility.cs` L171

<a id="m-status-11"></a>

### `Status`

```csharp
private static RuntimeStatus Status { get; }
```

`Rendering/NativeCoreCompatibility.cs` L173–193

Local names in the expression or body  
[`CompatibilityGate`](NativeCoreCompatibility.md#m-compatibilitygate-9) · [`_runtimeStatus`](NativeCoreCompatibility.md#m-runtimestatus-10) · [`ResolveModuleBase`](NativeCoreCompatibility.md#m-resolvemodulebase-17)

<a id="m-issupported-12"></a>

### `IsSupported`

```csharp
internal static bool IsSupported { get; }
```

`Rendering/NativeCoreCompatibility.cs` L195

Local names in the expression or body  
[`Status`](NativeCoreCompatibility.md#m-status-11)

Expression  `Status.Base != 0`

<a id="m-baseaddress-13"></a>

### `BaseAddress`

```csharp
internal static nint BaseAddress { get; }
```

`Rendering/NativeCoreCompatibility.cs` L197

Local names in the expression or body  
[`Status`](NativeCoreCompatibility.md#m-status-11)

Expression  `Status.Base`

<a id="m-unsupportedreason-14"></a>

### `UnsupportedReason`

```csharp
internal static string? UnsupportedReason { get; }
```

`Rendering/NativeCoreCompatibility.cs` L199

Local names in the expression or body  
[`Status`](NativeCoreCompatibility.md#m-status-11)

Expression  `Status.Reason`

<a id="m-ismoduleaddress-15"></a>

### `IsModuleAddress`

```csharp
internal static bool IsModuleAddress(nint address)
```

`Rendering/NativeCoreCompatibility.cs` L201–206

Local names in the expression or body  
[`ImageSize`](NativeCoreCompatibility.md#m-imagesize-6) · [`BaseAddress`](NativeCoreCompatibility.md#m-baseaddress-13)

<a id="m-tryresolve-16"></a>

### `TryResolve`

```csharp
internal static bool TryResolve( nint vtable, out VtableProfile profile)
```

`Rendering/NativeCoreCompatibility.cs` L208–225

Local names in the expression or body  
[`ImageSize`](NativeCoreCompatibility.md#m-imagesize-6) · [`Profiles`](NativeCoreCompatibility.md#m-profiles-8) · [`BaseAddress`](NativeCoreCompatibility.md#m-baseaddress-13)

<a id="m-resolvemodulebase-17"></a>

### `ResolveModuleBase`

```csharp
private static RuntimeStatus ResolveModuleBase()
```

`Rendering/NativeCoreCompatibility.cs` L227–268

Local names in the expression or body  
[`ImageSize`](NativeCoreCompatibility.md#m-imagesize-6) · [`ExpectedHash`](NativeCoreCompatibility.md#m-expectedhash-7) · [`BaseAddress`](NativeCoreCompatibility.md#m-baseaddress-13)
