# `NativeBoundsController`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Rendering` · class

Integrates natural measurement, placement, clipping and displacement with native layout.

Nested declarations  
[`NativeBoundsController.OverflowBinding`](NativeBoundsController-OverflowBinding.md) · [`NativeBoundsController.OffsetBinding`](NativeBoundsController-OffsetBinding.md)

## Declaration

```csharp
internal static class NativeBoundsController
```

`Rendering/NativeLayout/NativeBoundsController.cs` L12–380

**Types named in signatures**  
[`BoundsDeclaration`](BoundsDeclaration.md) · [`SpatialMeasurement`](SpatialMeasurement.md)

## Members

**Implementation**  
[`Attach`](NativeBoundsController.md#m-attach-1) · [`MeasureConfigured`](NativeBoundsController.md#m-measureconfigured-2)

<a id="m-attach-1"></a>

### `Attach`

```csharp
public static void Attach( FlowElement element, FrameworkElement native, object presentationScope)
```

`Rendering/NativeLayout/NativeBoundsController.cs` L14–159

Direct throws in source include `ArgumentOutOfRangeException`, `InvalidOperationException`.

Local names in the expression or body  
[`MeasureConfigured`](NativeBoundsController.md#m-measureconfigured-2)

<a id="m-measureconfigured-2"></a>

### `MeasureConfigured`

```csharp
private static SpatialMeasurement MeasureConfigured( FlowElement element, BoundsDeclaration declaration, Size available, Func<Size, Size> original, object presentationScope)
```

`Rendering/NativeLayout/NativeBoundsController.cs` L162–166
