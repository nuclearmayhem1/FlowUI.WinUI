# `NativeCoreResolver.InterfacePair`

[Index](../Index.md) · [All types](../Glossary.md) · [Native compatibility and lifetime](../topics/hosting.md#compatibility-gate) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Rendering` · record

Nested record used by `NativeCoreResolver`. Checks whether a native target can participate in the supported layout path.

Containing type [`NativeCoreResolver`](NativeCoreResolver.md)

## Declaration

```csharp
private readonly record struct InterfacePair( nint Framework, nint UI, nint FrameworkTable, nint UITable) : IDisposable
```

`Rendering/NativeCoreResolver.cs` L195–203

## Members

**Implementation**  
[`Dispose`](NativeCoreResolver-InterfacePair.md#m-dispose-1)

<a id="m-dispose-1"></a>

### `Dispose`

```csharp
public void Dispose()
```

`Rendering/NativeCoreResolver.cs` L198–202
