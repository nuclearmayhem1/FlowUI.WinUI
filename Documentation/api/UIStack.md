# `UIStack`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Components` · class

Sequential children with orientation and controllable overlap.

Nested declarations  
[`UIStack.ExpandingStackPanel`](UIStack-ExpandingStackPanel.md)

## Declaration

```csharp
public class UIStack : ContainerComponent<UIStack, StackPanel>
```

`Components/UIStack.cs` L16–157

**Types named in signatures**  
[`ComponentContext<TNative>`](ComponentContext-TNative.md) · [`ContainerComponent<TComponent, TNative>`](ContainerComponent-TComponent-TNative.md) · [`IChildHost`](IChildHost.md) · [`UIElement`](UIElement.md) · [`UIOrientation`](UIOrientation.md) · [`UIProperty<T>`](UIProperty-T.md)

## Members

**Public and protected**  
[`Orientation`](UIStack.md#m-orientation-1) · [`Expansion`](UIStack.md#m-expansion-2) · [`UIStack`](UIStack.md#m-uistack-3) · [`Create`](UIStack.md#m-create-4) · [`CreateChildHost`](UIStack.md#m-createchildhost-5) · [`Configure`](UIStack.md#m-configure-6) · [`CreateClone`](UIStack.md#m-createclone-7)

<a id="m-orientation-1"></a>

### `Orientation`

```csharp
public UIProperty<UIOrientation> Orientation { get; }
```

`Components/UIStack.cs` L18

<a id="m-expansion-2"></a>

### `Expansion`

One retains normal stack spacing contributions. Zero overlaps members. The last visible member retains its full contribution.

Fraction of each preceding member's layout contribution retained along the stack axis. One is an ordinary stack; zero overlaps all members. The final visible member always retains its full contribution.

```csharp
public UIProperty<double> Expansion { get; }
```

`Components/UIStack.cs` L25

<a id="m-uistack-3"></a>

### `UIStack`

Construction options. Check the defaults and any delegation to another constructor below.

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public UIStack( UIOrientation orientation = UIOrientation.Vertical, string? name = null) : this(1d, orientation, name)
```

`Components/UIStack.cs` L27–30

```csharp
public UIStack( double expansion, UIOrientation orientation = UIOrientation.Vertical, string? name = null) : base(name)
```

`Components/UIStack.cs` L32–40

Local names in the expression or body  
[`Orientation`](UIStack.md#m-orientation-1) · [`Expansion`](UIStack.md#m-expansion-2)

<a id="m-create-4"></a>

### `Create`

Creates or supplies the native representation for this mount.

```csharp
protected override StackPanel Create()
```

`Components/UIStack.cs` L42–43

<a id="m-createchildhost-5"></a>

### `CreateChildHost`

```csharp
protected override IChildHost CreateChildHost(StackPanel native)
```

`Components/UIStack.cs` L45–46

<a id="m-configure-6"></a>

### `Configure`

Component configuration hook. Runs before the connection phase for this native mount.

```csharp
protected override void Configure(ComponentContext<StackPanel> context)
```

`Components/UIStack.cs` L48–63

Direct throws in source include `NotSupportedException`.

Local names in the expression or body  
[`Orientation`](UIStack.md#m-orientation-1) · [`Expansion`](UIStack.md#m-expansion-2) · [`UIStack`](UIStack.md#m-uistack-3)

<a id="m-createclone-7"></a>

### `CreateClone`

Component-specific construction step of logical cloning. Check copied values and captured references.

```csharp
protected override UIElement CreateClone()
```

`Components/UIStack.cs` L65–66

Local names in the expression or body  
[`Orientation`](UIStack.md#m-orientation-1) · [`Expansion`](UIStack.md#m-expansion-2) · [`UIStack`](UIStack.md#m-uistack-3)
