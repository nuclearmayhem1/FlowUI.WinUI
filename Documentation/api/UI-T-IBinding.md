# `UI<T>.IBinding`

[Index](../Index.md) · [All types](../Glossary.md) · [Write a component](../topics/components.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Components` · interface

Nested interface used by `UI<T>`. Wraps a constructible native FrameworkElement as a leaf. Dynamic aliases connect dependency properties.

Containing type [`UI<T>`](UI-T.md)

## Declaration

```csharp
private interface IBinding
```

`Components/UI.cs` L46–55

**Types named in signatures**  
[`ComponentContext<TNative>`](ComponentContext-TNative.md)

## Members

**Implementation**  
[`Name`](UI-T-IBinding.md#m-name-1) · [`Property`](UI-T-IBinding.md#m-property-2) · [`Initialize`](UI-T-IBinding.md#m-initialize-3) · [`Reconcile`](UI-T-IBinding.md#m-reconcile-4) · [`Connect`](UI-T-IBinding.md#m-connect-5) · [`CloneTo`](UI-T-IBinding.md#m-cloneto-6)

<a id="m-name-1"></a>

### `Name`

```csharp
string Name { get; }
```

`Components/UI.cs` L48

<a id="m-property-2"></a>

### `Property`

```csharp
object Property { get; }
```

`Components/UI.cs` L49

<a id="m-initialize-3"></a>

### `Initialize`

```csharp
void Initialize(T native)
```

`Components/UI.cs` L51

<a id="m-reconcile-4"></a>

### `Reconcile`

```csharp
void Reconcile(T native)
```

`Components/UI.cs` L52

<a id="m-connect-5"></a>

### `Connect`

Connects the current presentation. Track corresponding cleanup when changing this hook.

```csharp
void Connect(ComponentContext<T> context, Action<Action> synchronize)
```

`Components/UI.cs` L53

<a id="m-cloneto-6"></a>

### `CloneTo`

```csharp
void CloneTo(UI<T> owner)
```

`Components/UI.cs` L54
