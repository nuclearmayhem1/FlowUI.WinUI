# `UIStack.ExpandingStackPanel`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Components` · class

Nested class used by `UIStack`. Sequential children with orientation and controllable overlap.

Containing type [`UIStack`](UIStack.md)

## Declaration

```csharp
private sealed class ExpandingStackPanel : StackPanel
```

`Components/UIStack.cs` L70–156

## Members

**Implementation**  
[`_expansion`](UIStack-ExpandingStackPanel.md#m-expansion-1) · [`SetExpansion`](UIStack-ExpandingStackPanel.md#m-setexpansion-2) · [`IsHorizontal`](UIStack-ExpandingStackPanel.md#m-ishorizontal-3) · [`Along`](UIStack-ExpandingStackPanel.md#m-along-4) · [`MeasureOverride`](UIStack-ExpandingStackPanel.md#m-measureoverride-5) · [`ArrangeOverride`](UIStack-ExpandingStackPanel.md#m-arrangeoverride-6)

<a id="m-expansion-1"></a>

### `_expansion`

```csharp
private double _expansion
```

`Components/UIStack.cs` L72

<a id="m-setexpansion-2"></a>

### `SetExpansion`

```csharp
internal void SetExpansion(double expansion)
```

`Components/UIStack.cs` L74–82

Local names in the expression or body  
[`_expansion`](UIStack-ExpandingStackPanel.md#m-expansion-1)

<a id="m-ishorizontal-3"></a>

### `IsHorizontal`

```csharp
private bool IsHorizontal { get; }
```

`Components/UIStack.cs` L84–85

Expression  `Orientation == Microsoft.UI.Xaml.Controls.Orientation.Horizontal`

<a id="m-along-4"></a>

### `Along`

```csharp
private double Along(Size size)
```

`Components/UIStack.cs` L87–88

Local names in the expression or body  
[`IsHorizontal`](UIStack-ExpandingStackPanel.md#m-ishorizontal-3)

<a id="m-measureoverride-5"></a>

### `MeasureOverride`

```csharp
protected override Size MeasureOverride(Size availableSize)
```

`Components/UIStack.cs` L90–120

Local names in the expression or body  
[`_expansion`](UIStack-ExpandingStackPanel.md#m-expansion-1) · [`IsHorizontal`](UIStack-ExpandingStackPanel.md#m-ishorizontal-3) · [`Along`](UIStack-ExpandingStackPanel.md#m-along-4)

<a id="m-arrangeoverride-6"></a>

### `ArrangeOverride`

```csharp
protected override Size ArrangeOverride(Size finalSize)
```

`Components/UIStack.cs` L122–155

Local names in the expression or body  
[`_expansion`](UIStack-ExpandingStackPanel.md#m-expansion-1) · [`IsHorizontal`](UIStack-ExpandingStackPanel.md#m-ishorizontal-3) · [`Along`](UIStack-ExpandingStackPanel.md#m-along-4)
