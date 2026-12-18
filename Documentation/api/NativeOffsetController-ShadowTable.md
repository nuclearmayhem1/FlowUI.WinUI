# `NativeOffsetController.ShadowTable`

[Index](../Index.md) · [All types](../Glossary.md) · [Native compatibility and lifetime](../topics/hosting.md#compatibility-gate) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Rendering` · class

Nested class used by `NativeOffsetController`. Tracks native positioning independently of the logical bounds declaration.

Containing type [`NativeOffsetController`](NativeOffsetController.md)

## Declaration

```csharp
private sealed class ShadowTable
```

`Rendering/NativeLayout/NativeOffsetController.cs` L37–89

## Members

**Implementation**  
[`Original`](NativeOffsetController-ShadowTable.md#m-original-1) · [`Shadow`](NativeOffsetController-ShadowTable.md#m-shadow-2) · [`SetOriginal`](NativeOffsetController-ShadowTable.md#m-setoriginal-3) · [`_callback`](NativeOffsetController-ShadowTable.md#m-callback-4) · [`Active`](NativeOffsetController-ShadowTable.md#m-active-5) · [`ShadowTable`](NativeOffsetController-ShadowTable.md#m-shadowtable-6) · [`OnOffset`](NativeOffsetController-ShadowTable.md#m-onoffset-7)

<a id="m-original-1"></a>

### `Original`

```csharp
public readonly IntPtr Original, Shadow
```

`Rendering/NativeLayout/NativeOffsetController.cs` L39

Local names in the expression or body  
[`Shadow`](NativeOffsetController-ShadowTable.md#m-shadow-2)

<a id="m-shadow-2"></a>

### `Shadow`

```csharp
public readonly IntPtr Original, Shadow
```

`Rendering/NativeLayout/NativeOffsetController.cs` L39

Local names in the expression or body  
[`Original`](NativeOffsetController-ShadowTable.md#m-original-1)

<a id="m-setoriginal-3"></a>

### `SetOriginal`

```csharp
public readonly OffsetSetter SetOriginal
```

`Rendering/NativeLayout/NativeOffsetController.cs` L40

<a id="m-callback-4"></a>

### `_callback`

```csharp
private readonly OffsetSetter _callback
```

`Rendering/NativeLayout/NativeOffsetController.cs` L41

<a id="m-active-5"></a>

### `Active`

```csharp
public readonly ConcurrentDictionary<IntPtr, NativeOffsetController> Active
```

`Rendering/NativeLayout/NativeOffsetController.cs` L43

<a id="m-shadowtable-6"></a>

### `ShadowTable`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public ShadowTable(IntPtr original)
```

`Rendering/NativeLayout/NativeOffsetController.cs` L45–71

Direct throws in source include `NotSupportedException`.

Local names in the expression or body  
[`Original`](NativeOffsetController-ShadowTable.md#m-original-1) · [`Shadow`](NativeOffsetController-ShadowTable.md#m-shadow-2) · [`SetOriginal`](NativeOffsetController-ShadowTable.md#m-setoriginal-3) · [`_callback`](NativeOffsetController-ShadowTable.md#m-callback-4) · [`OnOffset`](NativeOffsetController-ShadowTable.md#m-onoffset-7)

<a id="m-onoffset-7"></a>

### `OnOffset`

```csharp
private int OnOffset(IntPtr self, Vector3 value)
```

`Rendering/NativeLayout/NativeOffsetController.cs` L73–88

Local names in the expression or body  
[`SetOriginal`](NativeOffsetController-ShadowTable.md#m-setoriginal-3) · [`Active`](NativeOffsetController-ShadowTable.md#m-active-5)
