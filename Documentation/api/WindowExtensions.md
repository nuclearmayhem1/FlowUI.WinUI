# `WindowExtensions`

[Index](../Index.md) · [All types](../Glossary.md) · [Host an application](../topics/hosting.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Fluent root selection, factory creation, existing window attachment and native configuration.

## Declaration

```csharp
public static class WindowExtensions
```

`Core/Windows/WindowExtensions.cs` L6–89

**Types named in signatures**  
[`UIContainer`](UIContainer.md) · [`UIElement`](UIElement.md) · [`UIWindow`](UIWindow.md)

## Members

**Public and protected**  
[`Content`](WindowExtensions.md#m-content-1) · [`Factory`](WindowExtensions.md#m-factory-2) · [`Wrap`](WindowExtensions.md#m-wrap-3) · [`Native`](WindowExtensions.md#m-native-4) · [`Move`](WindowExtensions.md#m-move-5)

<a id="m-content-1"></a>

### `Content`

```csharp
public static UIWindow Content( this UIWindow window, UIContainer root)
```

`Core/Windows/WindowExtensions.cs` L8–18

<a id="m-factory-2"></a>

### `Factory`

```csharp
public static UIWindow Factory( this UIWindow window, Func<Window> factory)
```

`Core/Windows/WindowExtensions.cs` L20–29

<a id="m-wrap-3"></a>

### `Wrap`

```csharp
public static UIWindow Wrap( this UIWindow window, Window nativeWindow)
```

`Core/Windows/WindowExtensions.cs` L31–40

<a id="m-native-4"></a>

### `Native`

Registers native configuration while retaining the fluent logical receiver. Keep callbacks safe to repeat.

```csharp
public static UIWindow Native( this UIWindow window, Action<Window> configure)
```

`Core/Windows/WindowExtensions.cs` L42–51

<a id="m-move-5"></a>

### `Move`

```csharp
public static UIWindow Move( this UIWindow source, UIElement element, UIWindow destination, int? index = null)
```

`Core/Windows/WindowExtensions.cs` L53–88

Direct throws in source include `InvalidOperationException`.
