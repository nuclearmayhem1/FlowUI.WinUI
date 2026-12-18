# `LayerExtensions`

[Index](../Index.md) · [All types](../Glossary.md) · [Place an overlay](../topics/layers.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Fluent owner and layer configuration.

## Declaration

```csharp
public static class LayerExtensions
```

`Core/Elements/LayerExtensions.cs` L5–64

**Types named in signatures**  
[`UIElement`](UIElement.md) · [`UILayer`](UILayer.md)

## Members

**Public and protected**  
[`AddLayer`](LayerExtensions.md#m-addlayer-1) · [`WithLayer`](LayerExtensions.md#m-withlayer-2) · [`Finalize`](LayerExtensions.md#m-finalize-3) · [`WithContent`](LayerExtensions.md#m-withcontent-4) · [`WithAnchor`](LayerExtensions.md#m-withanchor-5) · [`WithVisibility`](LayerExtensions.md#m-withvisibility-6) · [`WithZIndex`](LayerExtensions.md#m-withzindex-7)

<a id="m-addlayer-1"></a>

### `AddLayer`

```csharp
public static UILayer AddLayer<T>( this T owner, UILayer layer) where T : UIElement
```

`Core/Elements/LayerExtensions.cs` L9–15

<a id="m-withlayer-2"></a>

### `WithLayer`

Own a layer while retaining the fluent element receiver. Its content needs independent ownership.

```csharp
public static T WithLayer<T>( this T owner, UILayer layer) where T : UIElement
```

`Core/Elements/LayerExtensions.cs` L17–23

<a id="m-finalize-3"></a>

### `Finalize`

```csharp
public static UIElement Finalize(this UILayer layer)
```

`Core/Elements/LayerExtensions.cs` L25–33

Direct throws in source include `LogicalContractException`.

<a id="m-withcontent-4"></a>

### `WithContent`

```csharp
public static UILayer WithContent( this UILayer layer, UIElement content)
```

`Core/Elements/LayerExtensions.cs` L37–42

<a id="m-withanchor-5"></a>

### `WithAnchor`

```csharp
public static UILayer WithAnchor( this UILayer layer, UIElement? anchor)
```

`Core/Elements/LayerExtensions.cs` L44–49

<a id="m-withvisibility-6"></a>

### `WithVisibility`

```csharp
public static UILayer WithVisibility( this UILayer layer, bool visible)
```

`Core/Elements/LayerExtensions.cs` L51–56

<a id="m-withzindex-7"></a>

### `WithZIndex`

```csharp
public static UILayer WithZIndex( this UILayer layer, int zIndex)
```

`Core/Elements/LayerExtensions.cs` L58–63
