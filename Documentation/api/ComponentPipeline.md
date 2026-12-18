# `ComponentPipeline`

[Index](../Index.md) · [All types](../Glossary.md) · [Write a component](../topics/components.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Creates and checks native instances, synchronizes children and orders configuration and connection.

Nested declarations  
[`ComponentPipeline.NativeConstruction<TNative>`](ComponentPipeline-NativeConstruction-TNative.md)

## Declaration

```csharp
public static class ComponentPipeline
```

`Core/Component/ComponentPipeline.cs` L7–132

**Types named in signatures**  
[`ComponentContext<TNative>`](ComponentContext-TNative.md) · [`IChildHost`](IChildHost.md) · [`UIContainer`](UIContainer.md) · [`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`Render`](ComponentPipeline.md#m-render-1) · [`RenderContainer`](ComponentPipeline.md#m-rendercontainer-2) · [`CreateNative`](ComponentPipeline.md#m-createnative-4)

**Implementation**  
[`Complete`](ComponentPipeline.md#m-complete-3)

<a id="m-render-1"></a>

### `Render`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static TNative Render<TNative>( UIElement owner, Func<TNative> create, Action<ComponentContext<TNative>>? configure = null, Action<ComponentContext<TNative>>? connect = null) where TNative : FrameworkElement
```

`Core/Component/ComponentPipeline.cs` L9–15

```csharp
internal static TNative Render<TNative>( UIElement owner, Func<TNative> create, Action<ComponentContext<TNative>>? configure, Action<ComponentContext<TNative>>? connect, bool configureNative) where TNative : FrameworkElement
```

`Core/Component/ComponentPipeline.cs` L17–38

Local names in the expression or body  
[`Complete`](ComponentPipeline.md#m-complete-3)

<a id="m-rendercontainer-2"></a>

### `RenderContainer`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static TNative RenderContainer<TNative>( UIContainer owner, Func<TNative> create, Func<TNative, IChildHost> createChildHost, Action<ComponentContext<TNative>>? configure = null, Action<ComponentContext<TNative>>? connect = null) where TNative : FrameworkElement
```

`Core/Component/ComponentPipeline.cs` L40–47

```csharp
internal static TNative RenderContainer<TNative>( UIContainer owner, Func<TNative> create, Func<TNative, IChildHost> createChildHost, Action<ComponentContext<TNative>>? configure, Action<ComponentContext<TNative>>? connect, bool configureNative) where TNative : FrameworkElement
```

`Core/Component/ComponentPipeline.cs` L49–78

Local names in the expression or body  
[`Complete`](ComponentPipeline.md#m-complete-3)

<a id="m-createnative-4"></a>

### `CreateNative`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

Constructs the actual native control. The renderer attaches verified native core interception after construction and configuration. Ordinary controls require no composable proxy or extra visual wrapper.

```csharp
public static TNative CreateNative<TNative>() where TNative : FrameworkElement
```

`Core/Component/ComponentPipeline.cs` L116–118

Creates and initializes a native representation before the component pipeline begins configuration, child hosting or connection.

```csharp
public static TNative CreateNative<TNative>(Action<TNative> initialize) where TNative : FrameworkElement
```

`Core/Component/ComponentPipeline.cs` L124–131

<a id="m-complete-3"></a>

### `Complete`

```csharp
private static void Complete<TNative>( UIElement owner, ComponentContext<TNative> context, Action<ComponentContext<TNative>>? configure, Action<ComponentContext<TNative>>? connect, bool configureNative) where TNative : FrameworkElement
```

`Core/Component/ComponentPipeline.cs` L80–97
