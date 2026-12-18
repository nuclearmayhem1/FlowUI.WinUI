# `StylesheetExtensions`

[Index](../Index.md) · [All types](../Glossary.md) · [Apply reusable styles](../topics/styling.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Attaches a stylesheet at application, window or container scope.

## Declaration

```csharp
public static class StylesheetExtensions
```

`Core/Presentation/StylesheetExtensions.cs` L5–40

**Types named in signatures**  
[`Stylesheet`](Stylesheet.md) · [`UIApplication`](UIApplication.md) · [`UIContainer`](UIContainer.md) · [`UIWindow`](UIWindow.md)

## Members

**Public and protected**  
[`Stylesheet`](StylesheetExtensions.md#m-stylesheet-1)

<a id="m-stylesheet-1"></a>

### `Stylesheet`

3 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static TElement Stylesheet<TElement>( this TElement element, Stylesheet stylesheet) where TElement : UIContainer
```

`Core/Presentation/StylesheetExtensions.cs` L7–17

```csharp
public static UIWindow Stylesheet( this UIWindow window, Stylesheet stylesheet)
```

`Core/Presentation/StylesheetExtensions.cs` L19–28

```csharp
public static UIApplication Stylesheet( this UIApplication application, Stylesheet stylesheet)
```

`Core/Presentation/StylesheetExtensions.cs` L30–39
