# `NativeOffsetController`

[Index](../Index.md) · [All types](../Glossary.md) · [Native compatibility and lifetime](../topics/hosting.md#compatibility-gate) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Rendering` · class

Tracks native positioning independently of the logical bounds declaration.

Nested declarations  
[`NativeOffsetController.OffsetSetter`](NativeOffsetController-OffsetSetter.md) · [`NativeOffsetController.ShadowTable`](NativeOffsetController-ShadowTable.md)

## Declaration

```csharp
internal sealed class NativeOffsetController : IDisposable
```

`Rendering/NativeLayout/NativeOffsetController.cs` L21–319

## Members

**Implementation**  
[`VisualId`](NativeOffsetController.md#m-visualid-1) · [`OffsetSlot`](NativeOffsetController.md#m-offsetslot-2) · [`SlotCount`](NativeOffsetController.md#m-slotcount-3) · [`TablesGate`](NativeOffsetController.md#m-tablesgate-4) · [`Tables`](NativeOffsetController.md#m-tables-5) · [`ShadowAddresses`](NativeOffsetController.md#m-shadowaddresses-6) · [`_gate`](NativeOffsetController.md#m-gate-7) · [`_table`](NativeOffsetController.md#m-table-8) · [`_interface`](NativeOffsetController.md#m-interface-9) · [`_nativeOffset`](NativeOffsetController.md#m-nativeoffset-10) · [`_displacement`](NativeOffsetController.md#m-displacement-11) · [`_attached`](NativeOffsetController.md#m-attached-12) · [`IsAttached`](NativeOffsetController.md#m-isattached-13) · [`NativeOffsetController`](NativeOffsetController.md#m-nativeoffsetcontroller-14) · [`Attach`](NativeOffsetController.md#m-attach-15) · [`GetTable`](NativeOffsetController.md#m-gettable-16) · [`Forward`](NativeOffsetController.md#m-forward-17) · [`SetDisplacement`](NativeOffsetController.md#m-setdisplacement-18) · [`Dispose`](NativeOffsetController.md#m-dispose-19) · [`Validate`](NativeOffsetController.md#m-validate-20) · [`VerifyProjection`](NativeOffsetController.md#m-verifyprojection-21) · [`IsWritable`](NativeOffsetController.md#m-iswritable-22)

<a id="m-visualid-1"></a>

### `VisualId`

```csharp
private static readonly Guid VisualId
```

`Rendering/NativeLayout/NativeOffsetController.cs` L23

<a id="m-offsetslot-2"></a>

### `OffsetSlot`

```csharp
private const int OffsetSlot = 21
```

`Rendering/NativeLayout/NativeOffsetController.cs` L24

<a id="m-slotcount-3"></a>

### `SlotCount`

```csharp
private const int SlotCount = 39
```

`Rendering/NativeLayout/NativeOffsetController.cs` L25

<a id="m-tablesgate-4"></a>

### `TablesGate`

```csharp
private static readonly object TablesGate
```

`Rendering/NativeLayout/NativeOffsetController.cs` L30

<a id="m-tables-5"></a>

### `Tables`

```csharp
private static readonly Dictionary<IntPtr, ShadowTable> Tables
```

`Rendering/NativeLayout/NativeOffsetController.cs` L31

<a id="m-shadowaddresses-6"></a>

### `ShadowAddresses`

```csharp
private static readonly HashSet<IntPtr> ShadowAddresses
```

`Rendering/NativeLayout/NativeOffsetController.cs` L32

<a id="m-gate-7"></a>

### `_gate`

```csharp
private readonly object _gate
```

`Rendering/NativeLayout/NativeOffsetController.cs` L91

<a id="m-table-8"></a>

### `_table`

```csharp
private readonly ShadowTable _table
```

`Rendering/NativeLayout/NativeOffsetController.cs` L92

<a id="m-interface-9"></a>

### `_interface`

```csharp
private IntPtr _interface
```

`Rendering/NativeLayout/NativeOffsetController.cs` L93

<a id="m-nativeoffset-10"></a>

### `_nativeOffset`

```csharp
private Vector3 _nativeOffset
```

`Rendering/NativeLayout/NativeOffsetController.cs` L94

<a id="m-displacement-11"></a>

### `_displacement`

```csharp
private Vector3 _displacement
```

`Rendering/NativeLayout/NativeOffsetController.cs` L95

<a id="m-attached-12"></a>

### `_attached`

```csharp
private bool _attached
```

`Rendering/NativeLayout/NativeOffsetController.cs` L96

<a id="m-isattached-13"></a>

### `IsAttached`

```csharp
internal bool IsAttached { get; }
```

`Rendering/NativeLayout/NativeOffsetController.cs` L98–101

Local names in the expression or body  
[`_gate`](NativeOffsetController.md#m-gate-7) · [`_attached`](NativeOffsetController.md#m-attached-12)

<a id="m-nativeoffsetcontroller-14"></a>

### `NativeOffsetController`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
private NativeOffsetController( IntPtr pointer, ShadowTable table, Vector3 nativeOffset)
```

`Rendering/NativeLayout/NativeOffsetController.cs` L103–111

Local names in the expression or body  
[`_table`](NativeOffsetController.md#m-table-8) · [`_interface`](NativeOffsetController.md#m-interface-9) · [`_nativeOffset`](NativeOffsetController.md#m-nativeoffset-10)

<a id="m-attach-15"></a>

### `Attach`

```csharp
public static NativeOffsetController Attach(Visual visual)
```

`Rendering/NativeLayout/NativeOffsetController.cs` L113–175

Direct throws in source include `PlatformNotSupportedException`, `InvalidOperationException`.

Local names in the expression or body  
[`VisualId`](NativeOffsetController.md#m-visualid-1) · [`_gate`](NativeOffsetController.md#m-gate-7) · [`_attached`](NativeOffsetController.md#m-attached-12) · [`NativeOffsetController`](NativeOffsetController.md#m-nativeoffsetcontroller-14) · [`GetTable`](NativeOffsetController.md#m-gettable-16) · [`IsWritable`](NativeOffsetController.md#m-iswritable-22)

<a id="m-gettable-16"></a>

### `GetTable`

```csharp
private static ShadowTable GetTable(IntPtr original)
```

`Rendering/NativeLayout/NativeOffsetController.cs` L177–193

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`TablesGate`](NativeOffsetController.md#m-tablesgate-4) · [`Tables`](NativeOffsetController.md#m-tables-5) · [`ShadowAddresses`](NativeOffsetController.md#m-shadowaddresses-6) · [`VerifyProjection`](NativeOffsetController.md#m-verifyprojection-21)

<a id="m-forward-17"></a>

### `Forward`

```csharp
private int Forward(IntPtr self, Vector3 value)
```

`Rendering/NativeLayout/NativeOffsetController.cs` L195–211

Local names in the expression or body  
[`_gate`](NativeOffsetController.md#m-gate-7) · [`_table`](NativeOffsetController.md#m-table-8) · [`_interface`](NativeOffsetController.md#m-interface-9) · [`_nativeOffset`](NativeOffsetController.md#m-nativeoffset-10) · [`_displacement`](NativeOffsetController.md#m-displacement-11) · [`_attached`](NativeOffsetController.md#m-attached-12) · [`Validate`](NativeOffsetController.md#m-validate-20)

<a id="m-setdisplacement-18"></a>

### `SetDisplacement`

```csharp
public void SetDisplacement(Vector3 displacement)
```

`Rendering/NativeLayout/NativeOffsetController.cs` L213–235

Direct throws in source include `ObjectDisposedException`.

Local names in the expression or body  
[`_gate`](NativeOffsetController.md#m-gate-7) · [`_table`](NativeOffsetController.md#m-table-8) · [`_interface`](NativeOffsetController.md#m-interface-9) · [`_nativeOffset`](NativeOffsetController.md#m-nativeoffset-10) · [`_displacement`](NativeOffsetController.md#m-displacement-11) · [`_attached`](NativeOffsetController.md#m-attached-12) · [`NativeOffsetController`](NativeOffsetController.md#m-nativeoffsetcontroller-14) · [`Validate`](NativeOffsetController.md#m-validate-20)

<a id="m-dispose-19"></a>

### `Dispose`

```csharp
public void Dispose()
```

`Rendering/NativeLayout/NativeOffsetController.cs` L237–275

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_gate`](NativeOffsetController.md#m-gate-7) · [`_table`](NativeOffsetController.md#m-table-8) · [`_interface`](NativeOffsetController.md#m-interface-9) · [`_nativeOffset`](NativeOffsetController.md#m-nativeoffset-10) · [`_displacement`](NativeOffsetController.md#m-displacement-11) · [`_attached`](NativeOffsetController.md#m-attached-12) · [`IsWritable`](NativeOffsetController.md#m-iswritable-22)

<a id="m-validate-20"></a>

### `Validate`

```csharp
private static void Validate(Vector3 value)
```

`Rendering/NativeLayout/NativeOffsetController.cs` L277–281

Direct throws in source include `InvalidOperationException`.

<a id="m-verifyprojection-21"></a>

### `VerifyProjection`

```csharp
private static void VerifyProjection()
```

`Rendering/NativeLayout/NativeOffsetController.cs` L283–314

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`VisualId`](NativeOffsetController.md#m-visualid-1) · [`OffsetSlot`](NativeOffsetController.md#m-offsetslot-2)

<a id="m-iswritable-22"></a>

### `IsWritable`

```csharp
private static bool IsWritable(IntPtr address)
```

`Rendering/NativeLayout/NativeOffsetController.cs` L316–317
