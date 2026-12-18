# `UI<T>`

[Index](../Index.md) · [All types](../Glossary.md) · [Write a component](../topics/components.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Components` · class

Wraps a constructible native FrameworkElement as a leaf. Dynamic aliases connect dependency properties.

Nested declarations  
[`UI<T>.IBinding`](UI-T-IBinding.md) · [`UI<T>.Binding<TValue>`](UI-T-Binding-TValue.md)

## Declaration

```csharp
public class UI<T> : FlowElement, INativeElement, INativeConfigurable<UI<T>, T> where T : FrameworkElement, new()
```

`Components/UI.cs` L40–322

**Types named in signatures**  
[`ComponentContext<TNative>`](ComponentContext-TNative.md) · [`INativeConfigurable<TElement, TNative>`](INativeConfigurable-TElement-TNative.md) · [`INativeElement`](INativeElement.md) · [`NativeBinding<T>`](NativeBinding-T.md)

## Members

**Public and protected**  
[`TryGetMember`](UI-T.md#m-trygetmember-2) · [`Native`](UI-T.md#m-native-7) · [`UI`](UI-T.md#m-ui-9) · [`RenderNative`](UI-T.md#m-rendernative-11) · [`CreateClone`](UI-T.md#m-createclone-12)

**Implementation**  
[`_bindings`](UI-T.md#m-bindings-1) · [`ResolveMember`](UI-T.md#m-resolvemember-3) · [`ResolveDependencyProperty`](UI-T.md#m-resolvedependencyproperty-4) · [`AddBinding`](UI-T.md#m-addbinding-5) · [`CreateBinding`](UI-T.md#m-createbinding-6) · [`ApplyNative`](UI-T.md#m-applynative-8) · [`ConnectBindings`](UI-T.md#m-connectbindings-10)

<a id="m-trygetmember-2"></a>

### `TryGetMember`

```csharp
public override bool TryGetMember( GetMemberBinder binder, out object? result)
```

`Components/UI.cs` L127–140

Local names in the expression or body  
[`_bindings`](UI-T.md#m-bindings-1)

<a id="m-native-7"></a>

### `Native`

Registers native configuration while retaining the fluent logical receiver. Keep callbacks safe to repeat.

```csharp
public UI<T> Native(Action<T> configure, params string[] properties)
```

`Components/UI.cs` L237–241

<a id="m-ui-9"></a>

### `UI`

Construction options. Check the defaults and any delegation to another constructor below.

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public UI() : this(null, Array.Empty<NativeBinding<T>>())
```

`Components/UI.cs` L249

```csharp
public UI( string? name = null, params NativeBinding<T>[] bindings) : base(name)
```

`Components/UI.cs` L251–259

Local names in the expression or body  
[`AddBinding`](UI-T.md#m-addbinding-5)

<a id="m-rendernative-11"></a>

### `RenderNative`

```csharp
public FrameworkElement RenderNative()
```

`Components/UI.cs` L298–311

Local names in the expression or body  
[`_bindings`](UI-T.md#m-bindings-1) · [`ApplyNative`](UI-T.md#m-applynative-8) · [`ConnectBindings`](UI-T.md#m-connectbindings-10)

<a id="m-createclone-12"></a>

### `CreateClone`

Component-specific construction step of logical cloning. Check copied values and captured references.

```csharp
protected override FlowElement CreateClone()
```

`Components/UI.cs` L313–321

Local names in the expression or body  
[`_bindings`](UI-T.md#m-bindings-1)

<a id="m-bindings-1"></a>

### `_bindings`

```csharp
private readonly Dictionary<string, IBinding> _bindings
```

`Components/UI.cs` L43–44

<a id="m-resolvemember-3"></a>

### `ResolveMember`

```csharp
private static PropertyInfo ResolveMember( Expression<Func<T, object?>> selector)
```

`Components/UI.cs` L142–167

Direct throws in source include `ArgumentException`.

<a id="m-resolvedependencyproperty-4"></a>

### `ResolveDependencyProperty`

```csharp
private static DependencyProperty ResolveDependencyProperty( PropertyInfo property)
```

`Components/UI.cs` L169–193

Direct throws in source include `NotSupportedException`.

Local names in the expression or body  
[`Native`](UI-T.md#m-native-7)

<a id="m-addbinding-5"></a>

### `AddBinding`

```csharp
private void AddBinding(NativeBinding<T> declaration)
```

`Components/UI.cs` L195–219

Direct throws in source include `ArgumentException`.

Local names in the expression or body  
[`_bindings`](UI-T.md#m-bindings-1) · [`ResolveMember`](UI-T.md#m-resolvemember-3) · [`CreateBinding`](UI-T.md#m-createbinding-6)

<a id="m-createbinding-6"></a>

### `CreateBinding`

```csharp
private IBinding CreateBinding<TValue>( NativeBinding<T> declaration, PropertyInfo member)
```

`Components/UI.cs` L221–235

<a id="m-applynative-8"></a>

### `ApplyNative`

```csharp
internal void ApplyNative(T control)
```

`Components/UI.cs` L243–247

<a id="m-connectbindings-10"></a>

### `ConnectBindings`

```csharp
private void ConnectBindings(ComponentContext<T> context)
```

`Components/UI.cs` L261–296

Local names in the expression or body  
[`_bindings`](UI-T.md#m-bindings-1) · [`Native`](UI-T.md#m-native-7)
