# `NativeCoreResolver.Resolution`

[Index](../Index.md) · [All types](../Glossary.md) · [Native compatibility and lifetime](../topics/hosting.md#compatibility-gate) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Rendering` · record

Nested record used by `NativeCoreResolver`. Checks whether a native target can participate in the supported layout path.

Containing type [`NativeCoreResolver`](NativeCoreResolver.md)

## Declaration

```csharp
internal readonly record struct Resolution( nint Core, nint Vtable, NativeCoreCompatibility.VtableProfile Profile, bool ManagedDerived)
```

`Rendering/NativeCoreResolver.cs` L25–32

**Types named in signatures**  
[`NativeCoreCompatibility`](NativeCoreCompatibility.md)

## Members

**Implementation**  
[`Route`](NativeCoreResolver-Resolution.md#m-route-1)

<a id="m-route-1"></a>

### `Route`

```csharp
internal string? Route { get; init; }
```

`Rendering/NativeCoreResolver.cs` L31
