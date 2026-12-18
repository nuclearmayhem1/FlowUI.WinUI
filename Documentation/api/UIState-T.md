# `UIState<T>`

[Index](../Index.md) · [All types](../Glossary.md) · [Update state and commit input](../topics/state.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Shared value tracked by reactive reads and notified on unequal writes.

## Declaration

```csharp
public class UIState<T>
```

`Core/Reactivity/UIState.cs` L6–86

## Members

**Public and protected**  
[`UIState`](UIState-T.md#m-uistate-4) · [`Value`](UIState-T.md#m-value-5)

**Implementation**  
[`_value`](UIState-T.md#m-value-1) · [`Changed`](UIState-T.md#m-changed-2) · [`_owningThread`](UIState-T.md#m-owningthread-3) · [`VerifyAccess`](UIState-T.md#m-verifyaccess-6) · [`Subscribe`](UIState-T.md#m-subscribe-7) · [`NotifyChanged`](UIState-T.md#m-notifychanged-8)

<a id="m-uistate-4"></a>

### `UIState`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public UIState(T value)
```

`Core/Reactivity/UIState.cs` L14

Local names in the expression or body  
[`_value`](UIState-T.md#m-value-1)

<a id="m-value-5"></a>

### `Value`

Read inside Native or React for dependency tracking. Write in events on the owning thread.

```csharp
public T Value { get; set; }
```

`Core/Reactivity/UIState.cs` L16–36

Local names in the expression or body  
[`_value`](UIState-T.md#m-value-1) · [`VerifyAccess`](UIState-T.md#m-verifyaccess-6) · [`Subscribe`](UIState-T.md#m-subscribe-7) · [`NotifyChanged`](UIState-T.md#m-notifychanged-8)

<a id="m-value-1"></a>

### `_value`

```csharp
private T _value
```

`Core/Reactivity/UIState.cs` L8

<a id="m-changed-2"></a>

### `Changed`

```csharp
private event Action? Changed
```

`Core/Reactivity/UIState.cs` L10

<a id="m-owningthread-3"></a>

### `_owningThread`

```csharp
private int? _owningThread
```

`Core/Reactivity/UIState.cs` L12

<a id="m-verifyaccess-6"></a>

### `VerifyAccess`

```csharp
private void VerifyAccess()
```

`Core/Reactivity/UIState.cs` L38–44

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_owningThread`](UIState-T.md#m-owningthread-3) · [`UIState`](UIState-T.md#m-uistate-4)

<a id="m-subscribe-7"></a>

### `Subscribe`

```csharp
private Action Subscribe(Action callback)
```

`Core/Reactivity/UIState.cs` L46–61

Local names in the expression or body  
[`Changed`](UIState-T.md#m-changed-2) · [`_owningThread`](UIState-T.md#m-owningthread-3) · [`VerifyAccess`](UIState-T.md#m-verifyaccess-6)

<a id="m-notifychanged-8"></a>

### `NotifyChanged`

```csharp
private void NotifyChanged()
```

`Core/Reactivity/UIState.cs` L63–85

Direct throws in source include `AggregateException`.

Local names in the expression or body  
[`Changed`](UIState-T.md#m-changed-2)
