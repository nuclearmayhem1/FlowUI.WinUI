# `NativeCoreShadowTable.ArrangeCoreCallback`

[Index](../Index.md) · [All types](../Glossary.md) · [Native compatibility and lifetime](../topics/hosting.md#compatibility-gate) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Rendering` · delegate

Nested delegate used by `NativeCoreShadowTable`. Stores verified native layout callback routing and original dispatch information.

Containing type [`NativeCoreShadowTable`](NativeCoreShadowTable.md)

## Declaration

```csharp
[UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int ArrangeCoreCallback( nint self, nint finalRect);
```

`Rendering/NativeCoreShadowTable.cs` L20–23

See the declaration above for parameters and constraints. Compiler-generated members are omitted.
