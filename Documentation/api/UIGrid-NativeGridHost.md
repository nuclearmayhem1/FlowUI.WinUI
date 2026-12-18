# `UIGrid.NativeGridHost`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Components` · class

Nested class used by `UIGrid`. An ordinary rectangular grid with a distinct logical child for each coordinate.

Containing type [`UIGrid`](UIGrid.md)

## Declaration

```csharp
private sealed class NativeGridHost : IChildHost
```

`Components/UIGrid.cs` L283–356

**Types named in signatures**  
[`IChildHost`](IChildHost.md)

## Members

**Implementation**  
[`_owner`](UIGrid-NativeGridHost.md#m-owner-1) · [`_grid`](UIGrid-NativeGridHost.md#m-grid-2) · [`_children`](UIGrid-NativeGridHost.md#m-children-3) · [`NativeGridHost`](UIGrid-NativeGridHost.md#m-nativegridhost-4) · [`RefreshDefinitions`](UIGrid-NativeGridHost.md#m-refreshdefinitions-5) · [`Place`](UIGrid-NativeGridHost.md#m-place-6) · [`Refresh`](UIGrid-NativeGridHost.md#m-refresh-7) · [`Insert`](UIGrid-NativeGridHost.md#m-insert-8) · [`Remove`](UIGrid-NativeGridHost.md#m-remove-9)

<a id="m-owner-1"></a>

### `_owner`

```csharp
private readonly UIGrid _owner
```

`Components/UIGrid.cs` L285

<a id="m-grid-2"></a>

### `_grid`

```csharp
private readonly Grid _grid
```

`Components/UIGrid.cs` L286

<a id="m-children-3"></a>

### `_children`

```csharp
private readonly Dictionary<FlowElement, FrameworkElement> _children
```

`Components/UIGrid.cs` L288–289

<a id="m-nativegridhost-4"></a>

### `NativeGridHost`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal NativeGridHost(UIGrid owner, Grid grid)
```

`Components/UIGrid.cs` L291–297

Local names in the expression or body  
[`_owner`](UIGrid-NativeGridHost.md#m-owner-1) · [`_grid`](UIGrid-NativeGridHost.md#m-grid-2) · [`RefreshDefinitions`](UIGrid-NativeGridHost.md#m-refreshdefinitions-5)

<a id="m-refreshdefinitions-5"></a>

### `RefreshDefinitions`

```csharp
private void RefreshDefinitions()
```

`Components/UIGrid.cs` L299

Local names in the expression or body  
[`_owner`](UIGrid-NativeGridHost.md#m-owner-1) · [`_grid`](UIGrid-NativeGridHost.md#m-grid-2)

<a id="m-place-6"></a>

### `Place`

```csharp
private void Place( FlowElement element, FrameworkElement child)
```

`Components/UIGrid.cs` L301–309

Local names in the expression or body  
[`_owner`](UIGrid-NativeGridHost.md#m-owner-1)

<a id="m-refresh-7"></a>

### `Refresh`

```csharp
internal void Refresh()
```

`Components/UIGrid.cs` L311–318

Local names in the expression or body  
[`_owner`](UIGrid-NativeGridHost.md#m-owner-1) · [`_children`](UIGrid-NativeGridHost.md#m-children-3) · [`RefreshDefinitions`](UIGrid-NativeGridHost.md#m-refreshdefinitions-5) · [`Place`](UIGrid-NativeGridHost.md#m-place-6)

<a id="m-insert-8"></a>

### `Insert`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public void Insert( int index, FlowElement element, FrameworkElement child)
```

`Components/UIGrid.cs` L320–338

Local names in the expression or body  
[`_grid`](UIGrid-NativeGridHost.md#m-grid-2) · [`_children`](UIGrid-NativeGridHost.md#m-children-3) · [`Place`](UIGrid-NativeGridHost.md#m-place-6) · [`Remove`](UIGrid-NativeGridHost.md#m-remove-9)

```csharp
public void Insert(int index, FrameworkElement child)
```

`Components/UIGrid.cs` L349–351

Direct throws in source include `NotSupportedException`.

<a id="m-remove-9"></a>

### `Remove`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public void Remove( FlowElement element, FrameworkElement child)
```

`Components/UIGrid.cs` L340–347

Local names in the expression or body  
[`_grid`](UIGrid-NativeGridHost.md#m-grid-2) · [`_children`](UIGrid-NativeGridHost.md#m-children-3)

```csharp
public void Remove(FrameworkElement child)
```

`Components/UIGrid.cs` L353–355

Direct throws in source include `NotSupportedException`.
