# `GridChildHost`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component.GridLayout` · class

Bridges logical grid membership to native child hosting.

## Declaration

```csharp
internal sealed class GridChildHost : IChildHost
```

`Core/Component/GridLayout/GridChildHost.cs` L8–169

**Types named in signatures**  
[`GridLayoutPanel`](GridLayoutPanel.md) · [`GridMemberHost`](GridMemberHost.md) · [`IChildHost`](IChildHost.md)

## Members

**Implementation**  
[`_panel`](GridChildHost.md#m-panel-1) · [`_hosts`](GridChildHost.md#m-hosts-2) · [`GridChildHost`](GridChildHost.md#m-gridchildhost-3) · [`Insert`](GridChildHost.md#m-insert-4) · [`Remove`](GridChildHost.md#m-remove-5) · [`Move`](GridChildHost.md#m-move-6) · [`VerifyRepresentation`](GridChildHost.md#m-verifyrepresentation-7)

<a id="m-panel-1"></a>

### `_panel`

```csharp
private readonly GridLayoutPanel _panel
```

`Core/Component/GridLayout/GridChildHost.cs` L10

<a id="m-hosts-2"></a>

### `_hosts`

```csharp
private readonly Dictionary<FlowElement, GridMemberHost> _hosts
```

`Core/Component/GridLayout/GridChildHost.cs` L12–13

<a id="m-gridchildhost-3"></a>

### `GridChildHost`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal GridChildHost(GridLayoutPanel panel)
```

`Core/Component/GridLayout/GridChildHost.cs` L15–18

Local names in the expression or body  
[`_panel`](GridChildHost.md#m-panel-1)

<a id="m-insert-4"></a>

### `Insert`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public void Insert(int index, FrameworkElement child)
```

`Core/Component/GridLayout/GridChildHost.cs` L20–22

Direct throws in source include `NotSupportedException`.

```csharp
public void Insert( int index, FlowElement element, FrameworkElement child)
```

`Core/Component/GridLayout/GridChildHost.cs` L28–71

Direct throws in source include `InvalidOperationException`, `AggregateException`.

Local names in the expression or body  
[`_panel`](GridChildHost.md#m-panel-1) · [`_hosts`](GridChildHost.md#m-hosts-2) · [`Remove`](GridChildHost.md#m-remove-5)

<a id="m-remove-5"></a>

### `Remove`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public void Remove(FrameworkElement child)
```

`Core/Component/GridLayout/GridChildHost.cs` L24–26

Direct throws in source include `NotSupportedException`.

```csharp
public void Remove( FlowElement element, FrameworkElement child)
```

`Core/Component/GridLayout/GridChildHost.cs` L73–106

Direct throws in source include `AggregateException`.

Local names in the expression or body  
[`_panel`](GridChildHost.md#m-panel-1) · [`_hosts`](GridChildHost.md#m-hosts-2) · [`VerifyRepresentation`](GridChildHost.md#m-verifyrepresentation-7)

<a id="m-move-6"></a>

### `Move`

```csharp
public void Move( int previousIndex, int targetIndex, FlowElement element, FrameworkElement child)
```

`Core/Component/GridLayout/GridChildHost.cs` L108–159

Direct throws in source include `InvalidOperationException`, `ChildHostMoveException`.

Local names in the expression or body  
[`_panel`](GridChildHost.md#m-panel-1) · [`_hosts`](GridChildHost.md#m-hosts-2) · [`Insert`](GridChildHost.md#m-insert-4) · [`Remove`](GridChildHost.md#m-remove-5) · [`VerifyRepresentation`](GridChildHost.md#m-verifyrepresentation-7)

<a id="m-verifyrepresentation-7"></a>

### `VerifyRepresentation`

```csharp
private static void VerifyRepresentation( GridMemberHost host, FrameworkElement child)
```

`Core/Component/GridLayout/GridChildHost.cs` L161–168

Direct throws in source include `InvalidOperationException`.
