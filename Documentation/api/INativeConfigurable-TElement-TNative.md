# `INativeConfigurable<TElement, TNative>`

[Index](../Index.md) · [All types](../Glossary.md) · [Write a component](../topics/components.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · interface

Preserves fluent self type and native type for templates and configuration.

## Declaration

```csharp
public interface INativeConfigurable<TElement, TNative> where TElement : UIElement
```

`Core/Component/INativeConfigurable.cs` L5–9

**Types named in signatures**  
[`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`Native`](INativeConfigurable-TElement-TNative.md#m-native-1)

<a id="m-native-1"></a>

### `Native`

Registers native configuration while retaining the fluent logical receiver. Keep callbacks safe to repeat.

```csharp
TElement Native(Action<TNative> configure, params string[] properties)
```

`Core/Component/INativeConfigurable.cs` L8
