# `NativeMemoryAccess`

[Index](../Index.md) · [All types](../Glossary.md) · [Native compatibility and lifetime](../topics/hosting.md#compatibility-gate) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Rendering` · class

Defensive native region checks for platform-specific layout code.

Nested declarations  
[`NativeMemoryAccess.MemoryRegion`](NativeMemoryAccess-MemoryRegion.md)

## Declaration

```csharp
internal static class NativeMemoryAccess
```

`Rendering/NativeMemoryAccess.cs` L6–88

## Members

**Implementation**  
[`VirtualQuery`](NativeMemoryAccess.md#m-virtualquery-1) · [`TryQuery`](NativeMemoryAccess.md#m-tryquery-2) · [`IsReadable`](NativeMemoryAccess.md#m-isreadable-3) · [`IsWritable`](NativeMemoryAccess.md#m-iswritable-4) · [`IsExecutable`](NativeMemoryAccess.md#m-isexecutable-5) · [`TryReadPointer`](NativeMemoryAccess.md#m-tryreadpointer-6)

<a id="m-virtualquery-1"></a>

### `VirtualQuery`

```csharp
[DllImport("kernel32.dll", ExactSpelling = true)] private static extern UIntPtr VirtualQuery( IntPtr address, out MemoryRegion info, UIntPtr length)
```

`Rendering/NativeMemoryAccess.cs` L18–22

<a id="m-tryquery-2"></a>

### `TryQuery`

```csharp
private static bool TryQuery( nint address, int length, out uint protection)
```

`Rendering/NativeMemoryAccess.cs` L24–61

Local names in the expression or body  
[`VirtualQuery`](NativeMemoryAccess.md#m-virtualquery-1)

<a id="m-isreadable-3"></a>

### `IsReadable`

```csharp
internal static bool IsReadable(nint address, int length)
```

`Rendering/NativeMemoryAccess.cs` L63–66

Local names in the expression or body  
[`TryQuery`](NativeMemoryAccess.md#m-tryquery-2)

<a id="m-iswritable-4"></a>

### `IsWritable`

```csharp
internal static bool IsWritable(nint address, int length)
```

`Rendering/NativeMemoryAccess.cs` L68–70

Local names in the expression or body  
[`TryQuery`](NativeMemoryAccess.md#m-tryquery-2)

<a id="m-isexecutable-5"></a>

### `IsExecutable`

```csharp
internal static bool IsExecutable(nint address)
```

`Rendering/NativeMemoryAccess.cs` L72–74

Local names in the expression or body  
[`TryQuery`](NativeMemoryAccess.md#m-tryquery-2)

<a id="m-tryreadpointer-6"></a>

### `TryReadPointer`

```csharp
internal static bool TryReadPointer( nint address, out nint value)
```

`Rendering/NativeMemoryAccess.cs` L76–87

Local names in the expression or body  
[`IsReadable`](NativeMemoryAccess.md#m-isreadable-3)
