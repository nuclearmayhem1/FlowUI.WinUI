# `SpatialLayout`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Rendering` · class

Computes spatial layout results for logical participants.

## Declaration

```csharp
internal static class SpatialLayout
```

`Rendering/SpatialLayout.cs` L7–185

**Types named in signatures**  
[`BoundsConfiguration`](BoundsConfiguration.md) · [`BoundsDeclaration`](BoundsDeclaration.md) · [`SpatialLayoutContext`](SpatialLayoutContext.md) · [`SpatialMeasurement`](SpatialMeasurement.md)

## Members

**Implementation**  
[`Resolve`](SpatialLayout.md#m-resolve-1) · [`Measure`](SpatialLayout.md#m-measure-2) · [`ResolveAvailable`](SpatialLayout.md#m-resolveavailable-3)

<a id="m-resolve-1"></a>

### `Resolve`

```csharp
public static Rect Resolve( BoundsDeclaration declaration, SpatialLayoutContext context, Func<BoundsConfiguration, Size> measure)
```

`Rendering/SpatialLayout.cs` L9–24

<a id="m-measure-2"></a>

### `Measure`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
internal static SpatialMeasurement Measure( BoundsDeclaration declaration, Size available, Func<Size, Size> measureNatural)
```

`Rendering/SpatialLayout.cs` L26–85

Local names in the expression or body  
[`ResolveAvailable`](SpatialLayout.md#m-resolveavailable-3)

```csharp
internal static SpatialMeasurement Measure( BoundsDeclaration declaration, SpatialLayoutContext context, Size nativeDesiredSize, Func<BoundsConfiguration, Size> measure)
```

`Rendering/SpatialLayout.cs` L101–183

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`Resolve`](SpatialLayout.md#m-resolve-1)

<a id="m-resolveavailable-3"></a>

### `ResolveAvailable`

```csharp
internal static Size ResolveAvailable( BoundsConfiguration configuration, Size available)
```

`Rendering/SpatialLayout.cs` L87–99
