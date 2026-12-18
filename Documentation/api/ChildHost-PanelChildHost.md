# `ChildHost.PanelChildHost`

[Index](../Index.md) · [All types](../Glossary.md) · [Write a component](../topics/components.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core` · class

Nested class used by `ChildHost`. Adapts a native Panel to the renderer's ordered child protocol.

Containing type [`ChildHost`](ChildHost.md)

## Declaration

```csharp
private sealed class PanelChildHost : IChildHost
```

`Core/Component/ChildHost.cs` L16–28

**Types named in signatures**  
[`IChildHost`](IChildHost.md)

## Members

**Implementation**  
[`_panel`](ChildHost-PanelChildHost.md#m-panel-1) · [`PanelChildHost`](ChildHost-PanelChildHost.md#m-panelchildhost-2) · [`Insert`](ChildHost-PanelChildHost.md#m-insert-3) · [`Remove`](ChildHost-PanelChildHost.md#m-remove-4)

<a id="m-panel-1"></a>

### `_panel`

```csharp
private readonly Panel _panel
```

`Core/Component/ChildHost.cs` L18

<a id="m-panelchildhost-2"></a>

### `PanelChildHost`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public PanelChildHost(Panel panel)
```

`Core/Component/ChildHost.cs` L20–21

Local names in the expression or body  
[`_panel`](ChildHost-PanelChildHost.md#m-panel-1)

<a id="m-insert-3"></a>

### `Insert`

```csharp
public void Insert(int index, FrameworkElement child)
```

`Core/Component/ChildHost.cs` L23–24

Local names in the expression or body  
[`_panel`](ChildHost-PanelChildHost.md#m-panel-1)

<a id="m-remove-4"></a>

### `Remove`

```csharp
public void Remove(FrameworkElement child)
```

`Core/Component/ChildHost.cs` L26–27

Local names in the expression or body  
[`_panel`](ChildHost-PanelChildHost.md#m-panel-1)
