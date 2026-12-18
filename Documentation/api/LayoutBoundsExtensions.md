# `LayoutBoundsExtensions`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Fluent assignment of a bounds declaration to a logical element.

## Declaration

```csharp
public static class LayoutBoundsExtensions
```

`Core/Geometry/LayoutBoundsExtensions.cs` L3–15

**Types named in signatures**  
[`BoundsDeclaration`](BoundsDeclaration.md) · [`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`WithBounds`](LayoutBoundsExtensions.md#m-withbounds-1)

<a id="m-withbounds-1"></a>

### `WithBounds`

Assigns a spatial declaration without changing logical composition or native hierarchy.

```csharp
public static T WithBounds<T>( this T element, BoundsDeclaration bounds) where T : UIElement
```

`Core/Geometry/LayoutBoundsExtensions.cs` L6–14
