# `CloningExtensions`

[Index](../Index.md) · [All types](../Glossary.md) · [Compose, name and replace](../topics/composition.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Requests logical copies using the framework clone protocol.

## Declaration

```csharp
public static class CloningExtensions
```

`Core/Composition/CloningExtension.cs` L5–28

**Types named in signatures**  
[`UIApplication`](UIApplication.md) · [`UIElement`](UIElement.md) · [`UIWindow`](UIWindow.md)

## Members

**Public and protected**  
[`Clone`](CloningExtensions.md#m-clone-1)

<a id="m-clone-1"></a>

### `Clone`

Create another logical instance. Check captured delegates, mutable values and copied names before composing it.

3 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static T Clone<T>(this T element) where T : UIElement
```

`Core/Composition/CloningExtension.cs` L7–13

```csharp
public static UIWindow Clone(this UIWindow window)
```

`Core/Composition/CloningExtension.cs` L15–20

```csharp
public static UIApplication Clone(this UIApplication application)
```

`Core/Composition/CloningExtension.cs` L22–27
