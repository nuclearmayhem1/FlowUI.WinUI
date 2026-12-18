# `UIExpander`

[Index](../Index.md) · [All types](../Glossary.md) · [Update state and commit input](../topics/state.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Components` · class

A header and collapsible stack of children with a logical expansion property.

## Declaration

```csharp
public class UIExpander : ContainerComponent<UIExpander, Expander>
```

`Components/UIExpander.cs` L6–55

**Types named in signatures**  
[`ComponentContext<TNative>`](ComponentContext-TNative.md) · [`ContainerComponent<TComponent, TNative>`](ContainerComponent-TComponent-TNative.md) · [`IChildHost`](IChildHost.md) · [`UIElement`](UIElement.md) · [`UIProperty<T>`](UIProperty-T.md)

## Members

**Public and protected**  
[`Header`](UIExpander.md#m-header-1) · [`IsExpanded`](UIExpander.md#m-isexpanded-2) · [`UIExpander`](UIExpander.md#m-uiexpander-3) · [`CreateChildHost`](UIExpander.md#m-createchildhost-4) · [`Configure`](UIExpander.md#m-configure-5) · [`Connect`](UIExpander.md#m-connect-6) · [`CreateClone`](UIExpander.md#m-createclone-7)

<a id="m-header-1"></a>

### `Header`

```csharp
public UIProperty<string> Header { get; }
```

`Components/UIExpander.cs` L8

<a id="m-isexpanded-2"></a>

### `IsExpanded`

Set the UIProperty value to change expansion while retaining the logical section.

```csharp
public UIProperty<bool> IsExpanded { get; }
```

`Components/UIExpander.cs` L9

<a id="m-uiexpander-3"></a>

### `UIExpander`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public UIExpander(string header = "", string? name = null) : base(name)
```

`Components/UIExpander.cs` L11–15

Local names in the expression or body  
[`Header`](UIExpander.md#m-header-1) · [`IsExpanded`](UIExpander.md#m-isexpanded-2)

<a id="m-createchildhost-4"></a>

### `CreateChildHost`

```csharp
protected override IChildHost CreateChildHost(Expander native)
```

`Components/UIExpander.cs` L17–24

<a id="m-configure-5"></a>

### `Configure`

Component configuration hook. Runs before the connection phase for this native mount.

```csharp
protected override void Configure(ComponentContext<Expander> context)
```

`Components/UIExpander.cs` L26–30

Local names in the expression or body  
[`Header`](UIExpander.md#m-header-1) · [`IsExpanded`](UIExpander.md#m-isexpanded-2)

<a id="m-connect-6"></a>

### `Connect`

Connects the current presentation. Track corresponding cleanup when changing this hook.

```csharp
protected override void Connect(ComponentContext<Expander> context)
```

`Components/UIExpander.cs` L32–47

Local names in the expression or body  
[`IsExpanded`](UIExpander.md#m-isexpanded-2)

<a id="m-createclone-7"></a>

### `CreateClone`

Component-specific construction step of logical cloning. Check copied values and captured references.

```csharp
protected override UIElement CreateClone()
```

`Components/UIExpander.cs` L49–54

Local names in the expression or body  
[`Header`](UIExpander.md#m-header-1) · [`IsExpanded`](UIExpander.md#m-isexpanded-2)
