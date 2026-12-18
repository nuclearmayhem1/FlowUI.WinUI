# `ApplicationExtensions`

[Index](../Index.md) · [All types](../Glossary.md) · [Host an application](../topics/hosting.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Fluent application composition and window configuration.

## Declaration

```csharp
public static class ApplicationExtensions
```

`Core/Applications/ApplicationExtensions.cs` L5–30

**Types named in signatures**  
[`UIApplication`](UIApplication.md) · [`UIWindow`](UIWindow.md) · [`WindowActivationPolicy`](WindowActivationPolicy.md)

## Members

**Public and protected**  
[`Activation`](ApplicationExtensions.md#m-activation-1) · [`Move`](ApplicationExtensions.md#m-move-2)

<a id="m-activation-1"></a>

### `Activation`

```csharp
public static UIApplication Activation( this UIApplication application, WindowActivationPolicy policy)
```

`Core/Applications/ApplicationExtensions.cs` L7–16

<a id="m-move-2"></a>

### `Move`

```csharp
public static UIApplication Move( this UIApplication source, UIWindow window, UIApplication destination)
```

`Core/Applications/ApplicationExtensions.cs` L18–29
