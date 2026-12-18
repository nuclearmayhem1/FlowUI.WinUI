# `BoundsOverflow`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · enum

Determines whether overflow is displayed or clipped.

## Declaration

```csharp
public enum BoundsOverflow
```

`Core/Geometry/BoundsOverflow.cs` L4–15

## Members

**Public and protected**  
[`Auto`](BoundsOverflow.md#m-auto-1) · [`Show`](BoundsOverflow.md#m-show-2) · [`Hide`](BoundsOverflow.md#m-hide-3)

<a id="m-auto-1"></a>

### `Auto`

Uses the owning presentation's default overflow policy.

```csharp
Auto
```

`Core/Geometry/BoundsOverflow.cs` L7

<a id="m-show-2"></a>

### `Show`

Does not impose FlowUI clipping; native clipping remains in effect.

```csharp
Show
```

`Core/Geometry/BoundsOverflow.cs` L10

<a id="m-hide-3"></a>

### `Hide`

Clips the component and its content to its own resolved render extent.

```csharp
Hide
```

`Core/Geometry/BoundsOverflow.cs` L14
