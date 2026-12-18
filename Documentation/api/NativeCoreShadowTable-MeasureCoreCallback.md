# `NativeCoreShadowTable.MeasureCoreCallback`

[Index](../Index.md) · [All types](../Glossary.md) · [Native compatibility and lifetime](../topics/hosting.md#compatibility-gate) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Rendering` · delegate

Nested delegate used by `NativeCoreShadowTable`. Stores verified native layout callback routing and original dispatch information.

Containing type [`NativeCoreShadowTable`](NativeCoreShadowTable.md)

## Declaration

```csharp
[UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int MeasureCoreCallback( nint self, ulong availableSize, nint desiredSize);
```

`Rendering/NativeCoreShadowTable.cs` L14–18

See the declaration above for parameters and constraints. Compiler-generated members are omitted.
