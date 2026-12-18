# `ComponentPipeline.NativeConstruction<TNative>`

[Index](../Index.md) · [All types](../Glossary.md) · [Write a component](../topics/components.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core` · class

Nested class used by `ComponentPipeline`. Creates and checks native instances, synchronizes children and orders configuration and connection.

Containing type [`ComponentPipeline`](ComponentPipeline.md)

## Declaration

```csharp
private static class NativeConstruction<TNative> where TNative : FrameworkElement
```

`Core/Component/ComponentPipeline.cs` L99–109

## Members

**Implementation**  
[`Create`](ComponentPipeline-NativeConstruction-TNative.md#m-create-1)

<a id="m-create-1"></a>

### `Create`

```csharp
internal static readonly Func<TNative> Create
```

`Core/Component/ComponentPipeline.cs` L104–108
