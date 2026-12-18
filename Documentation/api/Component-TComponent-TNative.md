# `Component<TComponent, TNative>`

[Index](../Index.md) · [All types](../Glossary.md) · [Write a component](../topics/components.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Base for a typed logical component that presents one native FrameworkElement.

## Declaration

```csharp
public abstract class Component<TComponent, TNative> : UIElement, IComponent, INativeConfigurable<TComponent, TNative> where TComponent : Component<TComponent, TNative> where TNative : FrameworkElement
```

`Core/Component/Component.cs` L6–48

**Types named in signatures**  
[`ComponentContext<TNative>`](ComponentContext-TNative.md) · [`IComponent`](IComponent.md) · [`INativeConfigurable<TElement, TNative>`](INativeConfigurable-TElement-TNative.md) · [`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`Component`](Component-TComponent-TNative.md#m-component-1) · [`Native`](Component-TComponent-TNative.md#m-native-2) · [`Create`](Component-TComponent-TNative.md#m-create-3) · [`Configure`](Component-TComponent-TNative.md#m-configure-4) · [`Connect`](Component-TComponent-TNative.md#m-connect-5) · [`ConfigureNativeRepresentation`](Component-TComponent-TNative.md#m-configurenativerepresentation-6)

**Implementation**  
[`RenderComponent`](Component-TComponent-TNative.md#m-rendercomponent-7)

<a id="m-component-1"></a>

### `Component`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
protected Component(string? name = null) : base(name)
```

`Core/Component/Component.cs` L13–18

Direct throws in source include `InvalidOperationException`.

<a id="m-native-2"></a>

### `Native`

Declare native configuration on the logical component. State read inside the callback can cause it to run again.

```csharp
public TComponent Native( Action<TNative> configure, params string[] properties)
```

`Core/Component/Component.cs` L20–27

<a id="m-create-3"></a>

### `Create`

Supply a suitable detached native instance. Never return a control already hosted elsewhere.

Creates the actual native representation; the renderer manages interception and cleanup.

```csharp
protected virtual TNative Create()
```

`Core/Component/Component.cs` L30–31

<a id="m-configure-4"></a>

### `Configure`

Configure properties and establish bindings before consumer native actions and event connection.

```csharp
protected virtual void Configure( ComponentContext<TNative> context)
```

`Core/Component/Component.cs` L33–35

<a id="m-connect-5"></a>

### `Connect`

Attach after configuration. Record symmetric cleanup in the context so remounts do not duplicate callbacks.

```csharp
protected virtual void Connect( ComponentContext<TNative> context)
```

`Core/Component/Component.cs` L37–39

<a id="m-configurenativerepresentation-6"></a>

### `ConfigureNativeRepresentation`

```csharp
protected virtual bool ConfigureNativeRepresentation { get; }
```

`Core/Component/Component.cs` L43

Expression  `true`

<a id="m-rendercomponent-7"></a>

### `RenderComponent`

```csharp
FrameworkElement IComponent.RenderComponent()
```

`Core/Component/Component.cs` L45–47

Local names in the expression or body  
[`Create`](Component-TComponent-TNative.md#m-create-3) · [`Configure`](Component-TComponent-TNative.md#m-configure-4) · [`Connect`](Component-TComponent-TNative.md#m-connect-5) · [`ConfigureNativeRepresentation`](Component-TComponent-TNative.md#m-configurenativerepresentation-6)
