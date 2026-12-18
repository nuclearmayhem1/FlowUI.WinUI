# `UI<T>.Binding<TValue>`

[Index](../Index.md) · [All types](../Glossary.md) · [Write a component](../topics/components.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Components` · class

Nested class used by `UI<T>`. Wraps a constructible native FrameworkElement as a leaf. Dynamic aliases connect dependency properties.

Containing type [`UI<T>`](UI-T.md)

## Declaration

```csharp
private sealed class Binding<TValue> : IBinding
```

`Components/UI.cs` L57–125

**Types named in signatures**  
[`ComponentContext<TNative>`](ComponentContext-TNative.md) · [`UIProperty<T>`](UIProperty-T.md)

## Members

**Implementation**  
[`_member`](UI-T-Binding-TValue.md#m-member-1) · [`_property`](UI-T-Binding-TValue.md#m-property-2) · [`_initialized`](UI-T-Binding-TValue.md#m-initialized-3) · [`Name`](UI-T-Binding-TValue.md#m-name-4) · [`Property`](UI-T-Binding-TValue.md#m-property-5) · [`Binding`](UI-T-Binding-TValue.md#m-binding-6) · [`Initialize`](UI-T-Binding-TValue.md#m-initialize-7) · [`Reconcile`](UI-T-Binding-TValue.md#m-reconcile-8) · [`Connect`](UI-T-Binding-TValue.md#m-connect-9) · [`CloneTo`](UI-T-Binding-TValue.md#m-cloneto-10)

<a id="m-member-1"></a>

### `_member`

```csharp
private readonly PropertyInfo _member
```

`Components/UI.cs` L59

<a id="m-property-2"></a>

### `_property`

```csharp
private readonly UIProperty<TValue> _property
```

`Components/UI.cs` L60

<a id="m-initialized-3"></a>

### `_initialized`

```csharp
private bool _initialized
```

`Components/UI.cs` L61

<a id="m-name-4"></a>

### `Name`

```csharp
public string Name { get; }
```

`Components/UI.cs` L63

Local names in the expression or body  
[`_property`](UI-T-Binding-TValue.md#m-property-2)

Expression  `_property.Name`

<a id="m-property-5"></a>

### `Property`

```csharp
public object Property { get; }
```

`Components/UI.cs` L64

Local names in the expression or body  
[`_property`](UI-T-Binding-TValue.md#m-property-2)

Expression  `_property`

<a id="m-binding-6"></a>

### `Binding`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public Binding( UI<T> owner, string name, PropertyInfo member, bool initialized, TValue value)
```

`Components/UI.cs` L66–80

Local names in the expression or body  
[`_member`](UI-T-Binding-TValue.md#m-member-1) · [`_property`](UI-T-Binding-TValue.md#m-property-2) · [`_initialized`](UI-T-Binding-TValue.md#m-initialized-3) · [`Property`](UI-T-Binding-TValue.md#m-property-5)

<a id="m-initialize-7"></a>

### `Initialize`

```csharp
public void Initialize(T native)
```

`Components/UI.cs` L82–86

Local names in the expression or body  
[`_member`](UI-T-Binding-TValue.md#m-member-1) · [`_property`](UI-T-Binding-TValue.md#m-property-2) · [`_initialized`](UI-T-Binding-TValue.md#m-initialized-3)

<a id="m-reconcile-8"></a>

### `Reconcile`

```csharp
public void Reconcile(T native)
```

`Components/UI.cs` L88–92

Local names in the expression or body  
[`_member`](UI-T-Binding-TValue.md#m-member-1) · [`_property`](UI-T-Binding-TValue.md#m-property-2) · [`_initialized`](UI-T-Binding-TValue.md#m-initialized-3)

<a id="m-connect-9"></a>

### `Connect`

Connects the current presentation. Track corresponding cleanup when changing this hook.

```csharp
public void Connect( ComponentContext<T> context, Action<Action> synchronize)
```

`Components/UI.cs` L94–114

Local names in the expression or body  
[`_member`](UI-T-Binding-TValue.md#m-member-1) · [`_property`](UI-T-Binding-TValue.md#m-property-2)

<a id="m-cloneto-10"></a>

### `CloneTo`

```csharp
public void CloneTo(UI<T> owner)
```

`Components/UI.cs` L116–124

Local names in the expression or body  
[`_member`](UI-T-Binding-TValue.md#m-member-1) · [`_property`](UI-T-Binding-TValue.md#m-property-2) · [`_initialized`](UI-T-Binding-TValue.md#m-initialized-3) · [`Name`](UI-T-Binding-TValue.md#m-name-4) · [`Binding`](UI-T-Binding-TValue.md#m-binding-6)
