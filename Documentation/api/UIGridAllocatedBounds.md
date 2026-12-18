# `UIGridAllocatedBounds`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component.GridSolver` · record

Allocated rectangle for a participant before effective geometry.

## Declaration

```csharp
internal readonly record struct UIGridAllocatedBounds( double Left, double Top, double Right, double Bottom)
```

`Core/Component/GridSolver/UIGridAllocationResult.cs` L21–26

## Members

**Implementation**  
[`Width`](UIGridAllocatedBounds.md#m-width-1) · [`Height`](UIGridAllocatedBounds.md#m-height-2)

<a id="m-width-1"></a>

### `Width`

```csharp
public double Width { get; }
```

`Core/Component/GridSolver/UIGridAllocationResult.cs` L24

Expression  `Right - Left`

<a id="m-height-2"></a>

### `Height`

```csharp
public double Height { get; }
```

`Core/Component/GridSolver/UIGridAllocationResult.cs` L25

Expression  `Bottom - Top`
