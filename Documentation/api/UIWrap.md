# `UIWrap`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Components` · class

Wraps ordered children into additional runs when space is constrained.

## Declaration

```csharp
public class UIWrap : ContainerComponent<UIWrap, WrapPanel>
```

`Components/UIWrap.cs` L6–32

**Types named in signatures**  
[`ComponentContext<TNative>`](ComponentContext-TNative.md) · [`ContainerComponent<TComponent, TNative>`](ContainerComponent-TComponent-TNative.md) · [`IChildHost`](IChildHost.md) · [`UIElement`](UIElement.md) · [`UIOrientation`](UIOrientation.md) · [`UIProperty<T>`](UIProperty-T.md)

## Members

**Public and protected**  
[`Orientation`](UIWrap.md#m-orientation-1) · [`UIWrap`](UIWrap.md#m-uiwrap-2) · [`CreateChildHost`](UIWrap.md#m-createchildhost-3) · [`Configure`](UIWrap.md#m-configure-4) · [`CreateClone`](UIWrap.md#m-createclone-5)

<a id="m-orientation-1"></a>

### `Orientation`

```csharp
public UIProperty<UIOrientation> Orientation { get; }
```

`Components/UIWrap.cs` L8

<a id="m-uiwrap-2"></a>

### `UIWrap`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public UIWrap( UIOrientation orientation = UIOrientation.Vertical, string? name = null) : base(name)
```

`Components/UIWrap.cs` L10–15

Local names in the expression or body  
[`Orientation`](UIWrap.md#m-orientation-1)

<a id="m-createchildhost-3"></a>

### `CreateChildHost`

```csharp
protected override IChildHost CreateChildHost(WrapPanel native)
```

`Components/UIWrap.cs` L17–18

<a id="m-configure-4"></a>

### `Configure`

Component configuration hook. Runs before the connection phase for this native mount.

```csharp
protected override void Configure(ComponentContext<WrapPanel> context)
```

`Components/UIWrap.cs` L20–26

Local names in the expression or body  
[`Orientation`](UIWrap.md#m-orientation-1)

<a id="m-createclone-5"></a>

### `CreateClone`

Component-specific construction step of logical cloning. Check copied values and captured references.

```csharp
protected override UIElement CreateClone()
```

`Components/UIWrap.cs` L28–31

Local names in the expression or body  
[`Orientation`](UIWrap.md#m-orientation-1)
