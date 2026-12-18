# `ContainerComponent<TComponent, TNative>`

[Index](../Index.md) · [All types](../Glossary.md) · [Write a component](../topics/components.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Component variant exposing logical children and a native child host.

## Declaration

```csharp
public abstract class ContainerComponent<TComponent, TNative> : UIContainer, IComponent, INativeConfigurable<TComponent, TNative> where TComponent : ContainerComponent<TComponent, TNative> where TNative : FrameworkElement
```

`Core/Component/ContainerComponent.cs` L7–48

**Types named in signatures**  
[`ComponentContext<TNative>`](ComponentContext-TNative.md) · [`IChildHost`](IChildHost.md) · [`IComponent`](IComponent.md) · [`INativeConfigurable<TElement, TNative>`](INativeConfigurable-TElement-TNative.md) · [`UIContainer`](UIContainer.md)

## Members

**Public and protected**  
[`ContainerComponent`](ContainerComponent-TComponent-TNative.md#m-containercomponent-1) · [`Native`](ContainerComponent-TComponent-TNative.md#m-native-2) · [`Create`](ContainerComponent-TComponent-TNative.md#m-create-3) · [`CreateChildHost`](ContainerComponent-TComponent-TNative.md#m-createchildhost-4) · [`Configure`](ContainerComponent-TComponent-TNative.md#m-configure-5) · [`Connect`](ContainerComponent-TComponent-TNative.md#m-connect-6)

**Implementation**  
[`RenderComponent`](ContainerComponent-TComponent-TNative.md#m-rendercomponent-7)

<a id="m-containercomponent-1"></a>

### `ContainerComponent`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
protected ContainerComponent(string? name = null) : base(name)
```

`Core/Component/ContainerComponent.cs` L14–19

Direct throws in source include `InvalidOperationException`.

<a id="m-native-2"></a>

### `Native`

Registers native configuration while retaining the fluent logical receiver. Keep callbacks safe to repeat.

```csharp
public TComponent Native( Action<TNative> configure, params string[] properties)
```

`Core/Component/ContainerComponent.cs` L22–29

<a id="m-create-3"></a>

### `Create`

Creates or supplies the native representation for this mount.

Creates the native container without altering its normal child-host layout algorithm.

```csharp
protected virtual TNative Create()
```

`Core/Component/ContainerComponent.cs` L32–33

<a id="m-createchildhost-4"></a>

### `CreateChildHost`

Return an adapter for the destination of eligible native children. ChildHost.Panel works for a normal panel.

```csharp
protected abstract IChildHost CreateChildHost(TNative native)
```

`Core/Component/ContainerComponent.cs` L35

<a id="m-configure-5"></a>

### `Configure`

Component configuration hook. Runs before the connection phase for this native mount.

```csharp
protected virtual void Configure( ComponentContext<TNative> context)
```

`Core/Component/ContainerComponent.cs` L37–39

<a id="m-connect-6"></a>

### `Connect`

Connects the current presentation. Track corresponding cleanup when changing this hook.

```csharp
protected virtual void Connect( ComponentContext<TNative> context)
```

`Core/Component/ContainerComponent.cs` L41–43

<a id="m-rendercomponent-7"></a>

### `RenderComponent`

```csharp
FrameworkElement IComponent.RenderComponent()
```

`Core/Component/ContainerComponent.cs` L45–47

Local names in the expression or body  
[`Create`](ContainerComponent-TComponent-TNative.md#m-create-3) · [`CreateChildHost`](ContainerComponent-TComponent-TNative.md#m-createchildhost-4) · [`Configure`](ContainerComponent-TComponent-TNative.md#m-configure-5) · [`Connect`](ContainerComponent-TComponent-TNative.md#m-connect-6)
