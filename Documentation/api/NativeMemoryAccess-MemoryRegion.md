# `NativeMemoryAccess.MemoryRegion`

[Index](../Index.md) · [All types](../Glossary.md) · [Native compatibility and lifetime](../topics/hosting.md#compatibility-gate) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Rendering` · struct

Nested struct used by `NativeMemoryAccess`. Defensive native region checks for platform-specific layout code.

Containing type [`NativeMemoryAccess`](NativeMemoryAccess.md)

## Declaration

```csharp
[StructLayout(LayoutKind.Sequential)] private struct MemoryRegion
```

`Rendering/NativeMemoryAccess.cs` L8–16

## Members

**Implementation**  
[`BaseAddress`](NativeMemoryAccess-MemoryRegion.md#m-baseaddress-1) · [`AllocationBase`](NativeMemoryAccess-MemoryRegion.md#m-allocationbase-2) · [`AllocationProtect`](NativeMemoryAccess-MemoryRegion.md#m-allocationprotect-3) · [`PartitionId`](NativeMemoryAccess-MemoryRegion.md#m-partitionid-4) · [`RegionSize`](NativeMemoryAccess-MemoryRegion.md#m-regionsize-5) · [`State`](NativeMemoryAccess-MemoryRegion.md#m-state-6) · [`Protect`](NativeMemoryAccess-MemoryRegion.md#m-protect-7) · [`Type`](NativeMemoryAccess-MemoryRegion.md#m-type-8)

<a id="m-baseaddress-1"></a>

### `BaseAddress`

```csharp
public IntPtr BaseAddress, AllocationBase
```

`Rendering/NativeMemoryAccess.cs` L11

Local names in the expression or body  
[`AllocationBase`](NativeMemoryAccess-MemoryRegion.md#m-allocationbase-2)

<a id="m-allocationbase-2"></a>

### `AllocationBase`

```csharp
public IntPtr BaseAddress, AllocationBase
```

`Rendering/NativeMemoryAccess.cs` L11

Local names in the expression or body  
[`BaseAddress`](NativeMemoryAccess-MemoryRegion.md#m-baseaddress-1)

<a id="m-allocationprotect-3"></a>

### `AllocationProtect`

```csharp
public uint AllocationProtect
```

`Rendering/NativeMemoryAccess.cs` L12

<a id="m-partitionid-4"></a>

### `PartitionId`

```csharp
public ushort PartitionId
```

`Rendering/NativeMemoryAccess.cs` L13

<a id="m-regionsize-5"></a>

### `RegionSize`

```csharp
public UIntPtr RegionSize
```

`Rendering/NativeMemoryAccess.cs` L14

<a id="m-state-6"></a>

### `State`

```csharp
public uint State, Protect, Type
```

`Rendering/NativeMemoryAccess.cs` L15

Local names in the expression or body  
[`Protect`](NativeMemoryAccess-MemoryRegion.md#m-protect-7) · [`Type`](NativeMemoryAccess-MemoryRegion.md#m-type-8)

<a id="m-protect-7"></a>

### `Protect`

```csharp
public uint State, Protect, Type
```

`Rendering/NativeMemoryAccess.cs` L15

Local names in the expression or body  
[`State`](NativeMemoryAccess-MemoryRegion.md#m-state-6) · [`Type`](NativeMemoryAccess-MemoryRegion.md#m-type-8)

<a id="m-type-8"></a>

### `Type`

```csharp
public uint State, Protect, Type
```

`Rendering/NativeMemoryAccess.cs` L15

Local names in the expression or body  
[`State`](NativeMemoryAccess-MemoryRegion.md#m-state-6) · [`Protect`](NativeMemoryAccess-MemoryRegion.md#m-protect-7)
