# `NativeOffsetController.OffsetSetter`

[Index](../Index.md) · [All types](../Glossary.md) · [Native compatibility and lifetime](../topics/hosting.md#compatibility-gate) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Rendering` · delegate

Nested delegate used by `NativeOffsetController`. Tracks native positioning independently of the logical bounds declaration.

Containing type [`NativeOffsetController`](NativeOffsetController.md)

## Declaration

```csharp
[UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int OffsetSetter(IntPtr self, Vector3 value);
```

`Rendering/NativeLayout/NativeOffsetController.cs` L27–28

See the declaration above for parameters and constraints. Compiler-generated members are omitted.
