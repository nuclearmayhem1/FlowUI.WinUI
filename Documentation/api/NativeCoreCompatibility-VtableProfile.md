# `NativeCoreCompatibility.VtableProfile`

[Index](../Index.md) · [All types](../Glossary.md) · [Native compatibility and lifetime](../topics/hosting.md#compatibility-gate) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Rendering` · record

Nested record used by `NativeCoreCompatibility`. Verifies platform and native module identity and records supported native layouts.

Containing type [`NativeCoreCompatibility`](NativeCoreCompatibility.md)

## Declaration

```csharp
internal readonly record struct VtableProfile( string Name, int VtableRva, int EntryCount, int MeasureRva, int ArrangeRva);
```

`Rendering/NativeCoreCompatibility.cs` L24–29

See the declaration above for parameters and constraints. Compiler-generated members are omitted.
