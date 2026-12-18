# `UIText`

[Index](../Index.md) · [All types](../Glossary.md) · [Update state and commit input](../topics/state.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Components` · class

Projects a string onto a TextBlock. Set Text.Value to replace it in place.

## Declaration

```csharp
public class UIText : Component<UIText, TextBlock>
```

`Components/UIText.cs` L6–22

**Types named in signatures**  
[`Component<TComponent, TNative>`](Component-TComponent-TNative.md) · [`ComponentContext<TNative>`](ComponentContext-TNative.md) · [`UIElement`](UIElement.md) · [`UIProperty<T>`](UIProperty-T.md)

## Members

**Public and protected**  
[`Text`](UIText.md#m-text-1) · [`UIText`](UIText.md#m-uitext-2) · [`Configure`](UIText.md#m-configure-3) · [`CreateClone`](UIText.md#m-createclone-4)

<a id="m-text-1"></a>

### `Text`

```csharp
public UIProperty<string> Text { get; }
```

`Components/UIText.cs` L8

<a id="m-uitext-2"></a>

### `UIText`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public UIText(string text = "", string? name = null) : base(name)
```

`Components/UIText.cs` L10–13

Local names in the expression or body  
[`Text`](UIText.md#m-text-1)

<a id="m-configure-3"></a>

### `Configure`

Component configuration hook. Runs before the connection phase for this native mount.

```csharp
protected override void Configure(ComponentContext<TextBlock> context)
```

`Components/UIText.cs` L15–18

Local names in the expression or body  
[`Text`](UIText.md#m-text-1)

<a id="m-createclone-4"></a>

### `CreateClone`

Component-specific construction step of logical cloning. Check copied values and captured references.

```csharp
protected override UIElement CreateClone()
```

`Components/UIText.cs` L20–21

Local names in the expression or body  
[`Text`](UIText.md#m-text-1) · [`UIText`](UIText.md#m-uitext-2)
