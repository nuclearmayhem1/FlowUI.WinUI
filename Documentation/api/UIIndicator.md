# `UIIndicator`

[Index](../Index.md) · [All types](../Glossary.md) · [Update state and commit input](../topics/state.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Components` · class

An ellipse reflecting a boolean value. IsOn is a direct bool.

## Declaration

```csharp
public class UIIndicator : Component<UIIndicator, Ellipse>
```

`Components/UIIndicator.cs` L8–43

**Types named in signatures**  
[`Component<TComponent, TNative>`](Component-TComponent-TNative.md) · [`ComponentContext<TNative>`](ComponentContext-TNative.md) · [`UIElement`](UIElement.md) · [`UIProperty<T>`](UIProperty-T.md)

## Members

**Public and protected**  
[`IsOn`](UIIndicator.md#m-ison-2) · [`UIIndicator`](UIIndicator.md#m-uiindicator-3) · [`Create`](UIIndicator.md#m-create-4) · [`Configure`](UIIndicator.md#m-configure-5) · [`CreateClone`](UIIndicator.md#m-createclone-6)

**Implementation**  
[`_isOn`](UIIndicator.md#m-ison-1)

<a id="m-ison-2"></a>

### `IsOn`

```csharp
public bool IsOn { get; set; }
```

`Components/UIIndicator.cs` L12–16

Local names in the expression or body  
[`_isOn`](UIIndicator.md#m-ison-1)

<a id="m-uiindicator-3"></a>

### `UIIndicator`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public UIIndicator( bool isOn = false, string? name = null) : base(name)
```

`Components/UIIndicator.cs` L18–23

Local names in the expression or body  
[`_isOn`](UIIndicator.md#m-ison-1) · [`IsOn`](UIIndicator.md#m-ison-2)

<a id="m-create-4"></a>

### `Create`

Creates or supplies the native representation for this mount.

```csharp
protected override Ellipse Create()
```

`Components/UIIndicator.cs` L25–31

<a id="m-configure-5"></a>

### `Configure`

Component configuration hook. Runs before the connection phase for this native mount.

```csharp
protected override void Configure( ComponentContext<Ellipse> context)
```

`Components/UIIndicator.cs` L33–39

Local names in the expression or body  
[`_isOn`](UIIndicator.md#m-ison-1)

<a id="m-createclone-6"></a>

### `CreateClone`

Component-specific construction step of logical cloning. Check copied values and captured references.

```csharp
protected override UIElement CreateClone()
```

`Components/UIIndicator.cs` L41–42

Local names in the expression or body  
[`IsOn`](UIIndicator.md#m-ison-2) · [`UIIndicator`](UIIndicator.md#m-uiindicator-3)

<a id="m-ison-1"></a>

### `_isOn`

```csharp
private readonly UIProperty<bool> _isOn
```

`Components/UIIndicator.cs` L10
