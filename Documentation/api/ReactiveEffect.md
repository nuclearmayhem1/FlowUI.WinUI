# `ReactiveEffect`

[Index](../Index.md) · [All types](../Glossary.md) · [Update state and commit input](../topics/state.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Runs a dependency-tracked action, reconciles its subscriptions and releases them on disposal.

## Declaration

```csharp
public sealed class ReactiveEffect : IDisposable
```

`Core/Reactivity/ReactiveEffect.cs` L6–129

## Members

**Public and protected**  
[`ReactiveEffect`](ReactiveEffect.md#m-reactiveeffect-8) · [`Untracked`](ReactiveEffect.md#m-untracked-11) · [`Run`](ReactiveEffect.md#m-run-12) · [`Dispose`](ReactiveEffect.md#m-dispose-13)

**Implementation**  
[`_current`](ReactiveEffect.md#m-current-1) · [`_executionDepth`](ReactiveEffect.md#m-executiondepth-2) · [`_action`](ReactiveEffect.md#m-action-3) · [`_subscriptions`](ReactiveEffect.md#m-subscriptions-4) · [`_dependencies`](ReactiveEffect.md#m-dependencies-5) · [`_running`](ReactiveEffect.md#m-running-6) · [`_disposed`](ReactiveEffect.md#m-disposed-7) · [`Track`](ReactiveEffect.md#m-track-9) · [`VerifyWriteAccess`](ReactiveEffect.md#m-verifywriteaccess-10)

<a id="m-reactiveeffect-8"></a>

### `ReactiveEffect`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public ReactiveEffect(Action action)
```

`Core/Reactivity/ReactiveEffect.cs` L25

Local names in the expression or body  
[`_action`](ReactiveEffect.md#m-action-3)

<a id="m-untracked-11"></a>

### `Untracked`

Suppress dependency recording for a callback. It does not authorize state changes during reactive execution.

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static void Untracked(Action action)
```

`Core/Reactivity/ReactiveEffect.cs` L48–63

Local names in the expression or body  
[`_current`](ReactiveEffect.md#m-current-1)

```csharp
public static T Untracked<T>(Func<T> action)
```

`Core/Reactivity/ReactiveEffect.cs` L65–80

Local names in the expression or body  
[`_current`](ReactiveEffect.md#m-current-1)

<a id="m-run-12"></a>

### `Run`

```csharp
public void Run()
```

`Core/Reactivity/ReactiveEffect.cs` L82–115

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_current`](ReactiveEffect.md#m-current-1) · [`_executionDepth`](ReactiveEffect.md#m-executiondepth-2) · [`_action`](ReactiveEffect.md#m-action-3) · [`_subscriptions`](ReactiveEffect.md#m-subscriptions-4) · [`_dependencies`](ReactiveEffect.md#m-dependencies-5) · [`_running`](ReactiveEffect.md#m-running-6) · [`_disposed`](ReactiveEffect.md#m-disposed-7)

<a id="m-dispose-13"></a>

### `Dispose`

```csharp
public void Dispose()
```

`Core/Reactivity/ReactiveEffect.cs` L117–128

Local names in the expression or body  
[`_subscriptions`](ReactiveEffect.md#m-subscriptions-4) · [`_dependencies`](ReactiveEffect.md#m-dependencies-5) · [`_disposed`](ReactiveEffect.md#m-disposed-7)

<a id="m-current-1"></a>

### `_current`

```csharp
[ThreadStatic] private static ReactiveEffect? _current
```

`Core/Reactivity/ReactiveEffect.cs` L8–9

Local names in the expression or body  
[`ReactiveEffect`](ReactiveEffect.md#m-reactiveeffect-8)

<a id="m-executiondepth-2"></a>

### `_executionDepth`

```csharp
[ThreadStatic] private static int _executionDepth
```

`Core/Reactivity/ReactiveEffect.cs` L11–12

<a id="m-action-3"></a>

### `_action`

```csharp
private readonly Action _action
```

`Core/Reactivity/ReactiveEffect.cs` L14

<a id="m-subscriptions-4"></a>

### `_subscriptions`

```csharp
private readonly Dictionary<object, Action> _subscriptions
```

`Core/Reactivity/ReactiveEffect.cs` L16–17

<a id="m-dependencies-5"></a>

### `_dependencies`

```csharp
private readonly HashSet<object> _dependencies
```

`Core/Reactivity/ReactiveEffect.cs` L19–20

<a id="m-running-6"></a>

### `_running`

```csharp
private bool _running
```

`Core/Reactivity/ReactiveEffect.cs` L22

<a id="m-disposed-7"></a>

### `_disposed`

```csharp
private bool _disposed
```

`Core/Reactivity/ReactiveEffect.cs` L23

<a id="m-track-9"></a>

### `Track`

```csharp
internal static void Track( object source, Func<Action, Action> subscribe)
```

`Core/Reactivity/ReactiveEffect.cs` L27–39

Local names in the expression or body  
[`_current`](ReactiveEffect.md#m-current-1) · [`_subscriptions`](ReactiveEffect.md#m-subscriptions-4) · [`_dependencies`](ReactiveEffect.md#m-dependencies-5) · [`_disposed`](ReactiveEffect.md#m-disposed-7) · [`Run`](ReactiveEffect.md#m-run-12)

<a id="m-verifywriteaccess-10"></a>

### `VerifyWriteAccess`

```csharp
internal static void VerifyWriteAccess()
```

`Core/Reactivity/ReactiveEffect.cs` L41–46

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_executionDepth`](ReactiveEffect.md#m-executiondepth-2)
