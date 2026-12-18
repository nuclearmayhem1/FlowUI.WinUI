# `UIGrid`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Components` · class

An ordinary rectangular grid with a distinct logical child for each coordinate.

Nested declarations  
[`UIGrid.NativeGridHost`](UIGrid-NativeGridHost.md)

## Declaration

```csharp
public class UIGrid : UIContainer, IComponent, INativeConfigurable<UIGrid, Grid>
```

`Components/UIGrid.cs` L11–357

**Types named in signatures**  
[`ComponentContext<TNative>`](ComponentContext-TNative.md) · [`IComponent`](IComponent.md) · [`INativeConfigurable<TElement, TNative>`](INativeConfigurable-TElement-TNative.md) · [`UIContainer`](UIContainer.md)

## Members

**Public and protected**  
[`RowCount`](UIGrid.md#m-rowcount-5) · [`ColumnCount`](UIGrid.md#m-columncount-6) · [`UIGrid`](UIGrid.md#m-uigrid-7) · [`GetElements`](UIGrid.md#m-getelements-8) · [`SetElements`](UIGrid.md#m-setelements-9) · [`this[]`](UIGrid.md#m-this-10) · [`ValidateCompositionDestination`](UIGrid.md#m-validatecompositiondestination-11) · [`ValidateDirectChildMutation`](UIGrid.md#m-validatedirectchildmutation-12) · [`HandleChildReplacement`](UIGrid.md#m-handlechildreplacement-13) · [`HandleChildRemoval`](UIGrid.md#m-handlechildremoval-14) · [`HandleChildClear`](UIGrid.md#m-handlechildclear-15) · [`HandleNamedAssignment`](UIGrid.md#m-handlenamedassignment-16) · [`CreateClone`](UIGrid.md#m-createclone-18) · [`CloneCompositionTo`](UIGrid.md#m-clonecompositionto-19) · [`Native`](UIGrid.md#m-native-20)

**Implementation**  
[`_elements`](UIGrid.md#m-elements-1) · [`_coordinates`](UIGrid.md#m-coordinates-2) · [`CompositionChanged`](UIGrid.md#m-compositionchanged-3) · [`ConfigureOwnerNative`](UIGrid.md#m-configureownernative-4) · [`PublishCompositionChanged`](UIGrid.md#m-publishcompositionchanged-17) · [`RenderComponent`](UIGrid.md#m-rendercomponent-21) · [`RefreshDefinitions`](UIGrid.md#m-refreshdefinitions-22)

<a id="m-rowcount-5"></a>

### `RowCount`

```csharp
public int RowCount { get; }
```

`Components/UIGrid.cs` L25

Local names in the expression or body  
[`_elements`](UIGrid.md#m-elements-1)

Expression  `_elements.GetLength(0)`

<a id="m-columncount-6"></a>

### `ColumnCount`

```csharp
public int ColumnCount { get; }
```

`Components/UIGrid.cs` L26

Local names in the expression or body  
[`_elements`](UIGrid.md#m-elements-1)

Expression  `_elements.GetLength(1)`

<a id="m-uigrid-7"></a>

### `UIGrid`

Construction options. Check the defaults and any delegation to another constructor below.

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public UIGrid(string? name = null) : base(name)
```

`Components/UIGrid.cs` L28

```csharp
public UIGrid(FlowElement[,] elements, string? name = null) : this(name)
```

`Components/UIGrid.cs` L30–34

Local names in the expression or body  
[`SetElements`](UIGrid.md#m-setelements-9)

<a id="m-getelements-8"></a>

### `GetElements`

```csharp
public FlowElement[,] GetElements()
```

`Components/UIGrid.cs` L36–41

Local names in the expression or body  
[`_elements`](UIGrid.md#m-elements-1)

<a id="m-setelements-9"></a>

### `SetElements`

Use a rectangular array of distinct non-null elements indexed by row and column.

3 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public void SetElements(FlowElement[,] elements)
```

`Components/UIGrid.cs` L43–44

```csharp
internal void SetElements(FlowElement[,] elements, FlowElement authority)
```

`Components/UIGrid.cs` L46–47

```csharp
private void SetElements( FlowElement[,] elements, FlowElement? namedElement, string? assignedName, Action? committed = null, FlowElement? authority = null)
```

`Components/UIGrid.cs` L49–99

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_elements`](UIGrid.md#m-elements-1) · [`_coordinates`](UIGrid.md#m-coordinates-2) · [`PublishCompositionChanged`](UIGrid.md#m-publishcompositionchanged-17)

<a id="m-this-10"></a>

### `this[]`

Indexed access. The declaration gives the index order and the available accessors.

```csharp
public FlowElement this[int row, int column] { get; set; }
```

`Components/UIGrid.cs` L101–124

Local names in the expression or body  
[`_elements`](UIGrid.md#m-elements-1) · [`GetElements`](UIGrid.md#m-getelements-8) · [`SetElements`](UIGrid.md#m-setelements-9)

<a id="m-validatecompositiondestination-11"></a>

### `ValidateCompositionDestination`

```csharp
protected internal override void ValidateCompositionDestination(string? name)
```

`Components/UIGrid.cs` L126–130

Local names in the expression or body  
[`ValidateDirectChildMutation`](UIGrid.md#m-validatedirectchildmutation-12)

<a id="m-validatedirectchildmutation-12"></a>

### `ValidateDirectChildMutation`

```csharp
protected internal override void ValidateDirectChildMutation()
```

`Components/UIGrid.cs` L132–134

Direct throws in source include `InvalidOperationException`.

<a id="m-handlechildreplacement-13"></a>

### `HandleChildReplacement`

```csharp
protected internal override bool HandleChildReplacement( int index, FlowElement element)
```

`Components/UIGrid.cs` L136–142

Local names in the expression or body  
[`ColumnCount`](UIGrid.md#m-columncount-6)

<a id="m-handlechildremoval-14"></a>

### `HandleChildRemoval`

```csharp
protected internal override bool HandleChildRemoval(int index)
```

`Components/UIGrid.cs` L144–150

Local names in the expression or body  
[`ColumnCount`](UIGrid.md#m-columncount-6)

<a id="m-handlechildclear-15"></a>

### `HandleChildClear`

```csharp
protected internal override bool HandleChildClear()
```

`Components/UIGrid.cs` L152–157

Local names in the expression or body  
[`SetElements`](UIGrid.md#m-setelements-9)

<a id="m-handlenamedassignment-16"></a>

### `HandleNamedAssignment`

```csharp
protected internal override bool HandleNamedAssignment( string name, FlowElement element, Action? committed = null)
```

`Components/UIGrid.cs` L159–182

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_coordinates`](UIGrid.md#m-coordinates-2) · [`GetElements`](UIGrid.md#m-getelements-8) · [`SetElements`](UIGrid.md#m-setelements-9)

<a id="m-createclone-18"></a>

### `CreateClone`

Component-specific construction step of logical cloning. Check copied values and captured references.

```csharp
protected override FlowElement CreateClone()
```

`Components/UIGrid.cs` L210–211

Local names in the expression or body  
[`ConfigureOwnerNative`](UIGrid.md#m-configureownernative-4)

<a id="m-clonecompositionto-19"></a>

### `CloneCompositionTo`

```csharp
protected internal override void CloneCompositionTo( UIContainer destination)
```

`Components/UIGrid.cs` L213–228

Local names in the expression or body  
[`_elements`](UIGrid.md#m-elements-1) · [`RowCount`](UIGrid.md#m-rowcount-5) · [`ColumnCount`](UIGrid.md#m-columncount-6) · [`UIGrid`](UIGrid.md#m-uigrid-7) · [`SetElements`](UIGrid.md#m-setelements-9)

<a id="m-native-20"></a>

### `Native`

Registers native configuration while retaining the fluent logical receiver. Keep callbacks safe to repeat.

```csharp
public UIGrid Native( Action<Grid> configure, params string[] properties)
```

`Components/UIGrid.cs` L230–237

<a id="m-elements-1"></a>

### `_elements`

```csharp
private FlowElement[,] _elements
```

`Components/UIGrid.cs` L15

<a id="m-coordinates-2"></a>

### `_coordinates`

```csharp
private Dictionary<FlowElement, (int Row, int Column)> _coordinates
```

`Components/UIGrid.cs` L17–18

<a id="m-compositionchanged-3"></a>

### `CompositionChanged`

```csharp
private event Action? CompositionChanged
```

`Components/UIGrid.cs` L20

<a id="m-configureownernative-4"></a>

### `ConfigureOwnerNative`

```csharp
internal Action<UIGrid, ComponentContext<Grid>>? ConfigureOwnerNative { get; init; }
```

`Components/UIGrid.cs` L23

<a id="m-publishcompositionchanged-17"></a>

### `PublishCompositionChanged`

```csharp
private void PublishCompositionChanged()
```

`Components/UIGrid.cs` L184–208

Direct throws in source include `AggregateException`.

Local names in the expression or body  
[`CompositionChanged`](UIGrid.md#m-compositionchanged-3) · [`RowCount`](UIGrid.md#m-rowcount-5) · [`ColumnCount`](UIGrid.md#m-columncount-6)

<a id="m-rendercomponent-21"></a>

### `RenderComponent`

```csharp
FrameworkElement IComponent.RenderComponent()
```

`Components/UIGrid.cs` L239–257

Local names in the expression or body  
[`CompositionChanged`](UIGrid.md#m-compositionchanged-3) · [`ConfigureOwnerNative`](UIGrid.md#m-configureownernative-4)

<a id="m-refreshdefinitions-22"></a>

### `RefreshDefinitions`

```csharp
internal void RefreshDefinitions(Grid grid)
```

`Components/UIGrid.cs` L259–280

Local names in the expression or body  
[`RowCount`](UIGrid.md#m-rowcount-5) · [`ColumnCount`](UIGrid.md#m-columncount-6)
