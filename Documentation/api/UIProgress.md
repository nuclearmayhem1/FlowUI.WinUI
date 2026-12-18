# `UIProgress`

[Index](../Index.md) · [All types](../Glossary.md) · [Update state and commit input](../topics/state.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Components` · class

A ProgressBar with a clamped percentage and an indeterminate mode.

## Declaration

```csharp
public class UIProgress : Component<UIProgress, ProgressBar>
```

`Components/UIProgress.cs` L7–44

**Types named in signatures**  
[`Component<TComponent, TNative>`](Component-TComponent-TNative.md) · [`ComponentContext<TNative>`](ComponentContext-TNative.md) · [`UIElement`](UIElement.md) · [`UIProperty<T>`](UIProperty-T.md)

## Members

**Public and protected**  
[`Value`](UIProgress.md#m-value-1) · [`IsIndeterminate`](UIProgress.md#m-isindeterminate-2) · [`UIProgress`](UIProgress.md#m-uiprogress-3) · [`Create`](UIProgress.md#m-create-4) · [`Configure`](UIProgress.md#m-configure-5) · [`CreateClone`](UIProgress.md#m-createclone-6)

<a id="m-value-1"></a>

### `Value`

```csharp
public UIProperty<double> Value { get; }
```

`Components/UIProgress.cs` L9

<a id="m-isindeterminate-2"></a>

### `IsIndeterminate`

Switch from an unknown duration to explicit percentage when the provider starts returning usable values.

```csharp
public UIProperty<bool> IsIndeterminate { get; }
```

`Components/UIProgress.cs` L10

<a id="m-uiprogress-3"></a>

### `UIProgress`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public UIProgress( double value = 0, bool isIndeterminate = false, string? name = null) : base(name)
```

`Components/UIProgress.cs` L12–21

Local names in the expression or body  
[`Value`](UIProgress.md#m-value-1) · [`IsIndeterminate`](UIProgress.md#m-isindeterminate-2)

<a id="m-create-4"></a>

### `Create`

Creates or supplies the native representation for this mount.

```csharp
protected override ProgressBar Create()
```

`Components/UIProgress.cs` L23–28

<a id="m-configure-5"></a>

### `Configure`

Component configuration hook. Runs before the connection phase for this native mount.

```csharp
protected override void Configure(ComponentContext<ProgressBar> context)
```

`Components/UIProgress.cs` L30–36

Local names in the expression or body  
[`Value`](UIProgress.md#m-value-1) · [`IsIndeterminate`](UIProgress.md#m-isindeterminate-2)

<a id="m-createclone-6"></a>

### `CreateClone`

Component-specific construction step of logical cloning. Check copied values and captured references.

```csharp
protected override UIElement CreateClone()
```

`Components/UIProgress.cs` L38–43

Local names in the expression or body  
[`Value`](UIProgress.md#m-value-1) · [`IsIndeterminate`](UIProgress.md#m-isindeterminate-2)
