# `NativeCoreResolver`

[Index](../Index.md) · [All types](../Glossary.md) · [Native compatibility and lifetime](../topics/hosting.md#compatibility-gate) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Rendering` · class

Checks whether a native target can participate in the supported layout path.

Nested declarations  
[`NativeCoreResolver.Resolution`](NativeCoreResolver-Resolution.md) · [`NativeCoreResolver.InterfacePair`](NativeCoreResolver-InterfacePair.md)

## Declaration

```csharp
internal static class NativeCoreResolver
```

`Rendering/NativeCoreResolver.cs` L8–298

## Members

**Implementation**  
[`PeerCoreOffset`](NativeCoreResolver.md#m-peercoreoffset-1) · [`FrameworkToPeer`](NativeCoreResolver.md#m-frameworktopeer-2) · [`UIToPeer`](NativeCoreResolver.md#m-uitopeer-3) · [`CoreToPeer`](NativeCoreResolver.md#m-coretopeer-4) · [`FrameworkElementId`](NativeCoreResolver.md#m-frameworkelementid-5) · [`UIElementId`](NativeCoreResolver.md#m-uielementid-6) · [`TryResolve`](NativeCoreResolver.md#m-tryresolve-7) · [`TryResolveDirect`](NativeCoreResolver.md#m-tryresolvedirect-8) · [`TryResolveInterfaces`](NativeCoreResolver.md#m-tryresolveinterfaces-9) · [`TryResolvePeer`](NativeCoreResolver.md#m-tryresolvepeer-10) · [`UntagPeer`](NativeCoreResolver.md#m-untagpeer-11) · [`HasIdentity`](NativeCoreResolver.md#m-hasidentity-12) · [`TryAcquireInterfaces`](NativeCoreResolver.md#m-tryacquireinterfaces-13) · [`TryReadNativeTable`](NativeCoreResolver.md#m-tryreadnativetable-14) · [`TryResolveCandidate`](NativeCoreResolver.md#m-tryresolvecandidate-15) · [`IsNativeModuleAddress`](NativeCoreResolver.md#m-isnativemoduleaddress-16) · [`Address`](NativeCoreResolver.md#m-address-17) · [`Rva`](NativeCoreResolver.md#m-rva-18)

<a id="m-peercoreoffset-1"></a>

### `PeerCoreOffset`

```csharp
private const int PeerCoreOffset = 0x88
```

`Rendering/NativeCoreResolver.cs` L10

<a id="m-frameworktopeer-2"></a>

### `FrameworkToPeer`

```csharp
private const int FrameworkToPeer = -0x110
```

`Rendering/NativeCoreResolver.cs` L14

<a id="m-uitopeer-3"></a>

### `UIToPeer`

```csharp
private const int UIToPeer = -0xb0
```

`Rendering/NativeCoreResolver.cs` L15

<a id="m-coretopeer-4"></a>

### `CoreToPeer`

```csharp
private const int CoreToPeer = 0x28
```

`Rendering/NativeCoreResolver.cs` L16

<a id="m-frameworkelementid-5"></a>

### `FrameworkElementId`

```csharp
private static readonly Guid FrameworkElementId
```

`Rendering/NativeCoreResolver.cs` L19–20

<a id="m-uielementid-6"></a>

### `UIElementId`

```csharp
private static readonly Guid UIElementId
```

`Rendering/NativeCoreResolver.cs` L22–23

<a id="m-tryresolve-7"></a>

### `TryResolve`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
internal static bool TryResolve( FrameworkElement native, out Resolution resolution)
```

`Rendering/NativeCoreResolver.cs` L34–37

```csharp
internal static bool TryResolve( FrameworkElement native, out Resolution resolution, Action<string>? trace)
```

`Rendering/NativeCoreResolver.cs` L39–100

Local names in the expression or body  
[`TryResolveDirect`](NativeCoreResolver.md#m-tryresolvedirect-8) · [`TryResolveInterfaces`](NativeCoreResolver.md#m-tryresolveinterfaces-9) · [`HasIdentity`](NativeCoreResolver.md#m-hasidentity-12) · [`TryAcquireInterfaces`](NativeCoreResolver.md#m-tryacquireinterfaces-13) · [`Address`](NativeCoreResolver.md#m-address-17) · [`Rva`](NativeCoreResolver.md#m-rva-18)

<a id="m-tryresolvedirect-8"></a>

### `TryResolveDirect`

```csharp
private static bool TryResolveDirect( FrameworkElement native, nint identity, out Resolution resolution)
```

`Rendering/NativeCoreResolver.cs` L102–145

Local names in the expression or body  
[`PeerCoreOffset`](NativeCoreResolver.md#m-peercoreoffset-1) · [`TryResolvePeer`](NativeCoreResolver.md#m-tryresolvepeer-10) · [`TryReadNativeTable`](NativeCoreResolver.md#m-tryreadnativetable-14)

<a id="m-tryresolveinterfaces-9"></a>

### `TryResolveInterfaces`

```csharp
private static bool TryResolveInterfaces( InterfacePair interfaces, out Resolution resolution, Action<string>? trace)
```

`Rendering/NativeCoreResolver.cs` L147–161

Local names in the expression or body  
[`FrameworkToPeer`](NativeCoreResolver.md#m-frameworktopeer-2) · [`UIToPeer`](NativeCoreResolver.md#m-uitopeer-3) · [`TryResolvePeer`](NativeCoreResolver.md#m-tryresolvepeer-10) · [`Address`](NativeCoreResolver.md#m-address-17)

<a id="m-tryresolvepeer-10"></a>

### `TryResolvePeer`

```csharp
private static bool TryResolvePeer(nint peer, bool managedDerived, out Resolution resolution)
```

`Rendering/NativeCoreResolver.cs` L163–175

Local names in the expression or body  
[`PeerCoreOffset`](NativeCoreResolver.md#m-peercoreoffset-1) · [`CoreToPeer`](NativeCoreResolver.md#m-coretopeer-4) · [`UntagPeer`](NativeCoreResolver.md#m-untagpeer-11) · [`TryReadNativeTable`](NativeCoreResolver.md#m-tryreadnativetable-14) · [`TryResolveCandidate`](NativeCoreResolver.md#m-tryresolvecandidate-15)

<a id="m-untagpeer-11"></a>

### `UntagPeer`

```csharp
private static nint UntagPeer(nint pointer)
```

`Rendering/NativeCoreResolver.cs` L177–178

<a id="m-hasidentity-12"></a>

### `HasIdentity`

```csharp
private static bool HasIdentity(nint pointer, nint expected)
```

`Rendering/NativeCoreResolver.cs` L180–193

<a id="m-tryacquireinterfaces-13"></a>

### `TryAcquireInterfaces`

```csharp
private static bool TryAcquireInterfaces(nint source, out InterfacePair result)
```

`Rendering/NativeCoreResolver.cs` L205–234

Local names in the expression or body  
[`FrameworkElementId`](NativeCoreResolver.md#m-frameworkelementid-5) · [`UIElementId`](NativeCoreResolver.md#m-uielementid-6) · [`TryReadNativeTable`](NativeCoreResolver.md#m-tryreadnativetable-14)

<a id="m-tryreadnativetable-14"></a>

### `TryReadNativeTable`

```csharp
private static bool TryReadNativeTable(nint origin, out nint table)
```

`Rendering/NativeCoreResolver.cs` L236–255

Local names in the expression or body  
[`IsNativeModuleAddress`](NativeCoreResolver.md#m-isnativemoduleaddress-16)

<a id="m-tryresolvecandidate-15"></a>

### `TryResolveCandidate`

```csharp
private static bool TryResolveCandidate( nint origin, int offset, bool managedDerived, out Resolution resolution)
```

`Rendering/NativeCoreResolver.cs` L257–288

Local names in the expression or body  
[`TryResolve`](NativeCoreResolver.md#m-tryresolve-7)

<a id="m-isnativemoduleaddress-16"></a>

### `IsNativeModuleAddress`

```csharp
private static bool IsNativeModuleAddress(nint address)
```

`Rendering/NativeCoreResolver.cs` L290–293

<a id="m-address-17"></a>

### `Address`

```csharp
private static string Address(nint address)
```

`Rendering/NativeCoreResolver.cs` L295

<a id="m-rva-18"></a>

### `Rva`

```csharp
private static string Rva(nint address)
```

`Rendering/NativeCoreResolver.cs` L296–297
