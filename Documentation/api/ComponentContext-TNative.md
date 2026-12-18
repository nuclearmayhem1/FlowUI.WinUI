# `ComponentContext<TNative>`

[Index](../Index.md) · [All types](../Glossary.md) · [Write a component](../topics/components.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Mount-scoped native access, owned bindings, reactive effects, subscriptions and subroots.

## Declaration

```csharp
public sealed class ComponentContext<TNative> where TNative : FrameworkElement
```

`Core/Component/ComponentContext.cs` L8–222

**Types named in signatures**  
[`UIElement`](UIElement.md) · [`UIProperty<T>`](UIProperty-T.md)

## Members

**Public and protected**  
[`Native`](ComponentContext-TNative.md#m-native-6) · [`IsSynchronizing`](ComponentContext-TNative.md#m-issynchronizing-7) · [`MountSubroot`](ComponentContext-TNative.md#m-mountsubroot-10) · [`UnmountSubroot`](ComponentContext-TNative.md#m-unmountsubroot-11) · [`Bind`](ComponentContext-TNative.md#m-bind-13) · [`React`](ComponentContext-TNative.md#m-react-14) · [`Subscribe`](ComponentContext-TNative.md#m-subscribe-15) · [`OnCleanup`](ComponentContext-TNative.md#m-oncleanup-16)

**Implementation**  
[`_owner`](ComponentContext-TNative.md#m-owner-1) · [`_presentationScope`](ComponentContext-TNative.md#m-presentationscope-2) · [`_disposed`](ComponentContext-TNative.md#m-disposed-3) · [`_synchronizationDepth`](ComponentContext-TNative.md#m-synchronizationdepth-4) · [`_subroots`](ComponentContext-TNative.md#m-subroots-5) · [`ComponentContext`](ComponentContext-TNative.md#m-componentcontext-8) · [`VerifyAccess`](ComponentContext-TNative.md#m-verifyaccess-9) · [`CleanupSubroots`](ComponentContext-TNative.md#m-cleanupsubroots-12)

<a id="m-native-6"></a>

### `Native`

Registers native configuration while retaining the fluent logical receiver. Keep callbacks safe to repeat.

```csharp
public TNative Native { get; }
```

`Core/Component/ComponentContext.cs` L18

<a id="m-issynchronizing-7"></a>

### `IsSynchronizing`

True inside Bind updates. Check this flag before treating a native event as user input.

```csharp
public bool IsSynchronizing { get; }
```

`Core/Component/ComponentContext.cs` L20

Local names in the expression or body  
[`_synchronizationDepth`](ComponentContext-TNative.md#m-synchronizationdepth-4)

Expression  `_synchronizationDepth > 0`

<a id="m-mountsubroot-10"></a>

### `MountSubroot`

Returns a host for an authorized subroot. The owning context manages automatic cleanup.

```csharp
public FrameworkElement MountSubroot(UIElement root)
```

`Core/Component/ComponentContext.cs` L48–98

Direct throws in source include `InvalidOperationException`, `AggregateException`.

Local names in the expression or body  
[`_owner`](ComponentContext-TNative.md#m-owner-1) · [`_presentationScope`](ComponentContext-TNative.md#m-presentationscope-2) · [`_disposed`](ComponentContext-TNative.md#m-disposed-3) · [`_subroots`](ComponentContext-TNative.md#m-subroots-5) · [`ComponentContext`](ComponentContext-TNative.md#m-componentcontext-8) · [`VerifyAccess`](ComponentContext-TNative.md#m-verifyaccess-9) · [`UnmountSubroot`](ComponentContext-TNative.md#m-unmountsubroot-11)

<a id="m-unmountsubroot-11"></a>

### `UnmountSubroot`

Detach the native host first and use the matching owner context. Logical release is a separate operation.

```csharp
public void UnmountSubroot(UIElement root)
```

`Core/Component/ComponentContext.cs` L100–124

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_owner`](ComponentContext-TNative.md#m-owner-1) · [`_subroots`](ComponentContext-TNative.md#m-subroots-5) · [`VerifyAccess`](ComponentContext-TNative.md#m-verifyaccess-9)

<a id="m-bind-13"></a>

### `Bind`

Subscribes to a property owned by this component and applies it immediately. Other reads in this callback are untracked.

```csharp
public void Bind<T>( UIProperty<T> property, Action<TNative, T> configure)
```

`Core/Component/ComponentContext.cs` L156–189

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_owner`](ComponentContext-TNative.md#m-owner-1) · [`_synchronizationDepth`](ComponentContext-TNative.md#m-synchronizationdepth-4) · [`Native`](ComponentContext-TNative.md#m-native-6) · [`VerifyAccess`](ComponentContext-TNative.md#m-verifyaccess-9) · [`Subscribe`](ComponentContext-TNative.md#m-subscribe-15) · [`OnCleanup`](ComponentContext-TNative.md#m-oncleanup-16)

<a id="m-react-14"></a>

### `React`

Runs immediately, records observed dependencies and disposes the effect with the native representation.

```csharp
public void React(Action<TNative> configure)
```

`Core/Component/ComponentContext.cs` L191–202

Local names in the expression or body  
[`Native`](ComponentContext-TNative.md#m-native-6) · [`VerifyAccess`](ComponentContext-TNative.md#m-verifyaccess-9) · [`OnCleanup`](ComponentContext-TNative.md#m-oncleanup-16)

<a id="m-subscribe-15"></a>

### `Subscribe`

Registers the unsubscribe action before running subscribe. Make removal safe even if setup fails.

```csharp
public void Subscribe(Action subscribe, Action unsubscribe)
```

`Core/Component/ComponentContext.cs` L204–212

Local names in the expression or body  
[`OnCleanup`](ComponentContext-TNative.md#m-oncleanup-16)

<a id="m-oncleanup-16"></a>

### `OnCleanup`

Register work for this native mount. Per-control actions run in registration order.

```csharp
public void OnCleanup(Action cleanup)
```

`Core/Component/ComponentContext.cs` L214–221

Local names in the expression or body  
[`Native`](ComponentContext-TNative.md#m-native-6) · [`VerifyAccess`](ComponentContext-TNative.md#m-verifyaccess-9)

<a id="m-owner-1"></a>

### `_owner`

```csharp
private readonly UIElement _owner
```

`Core/Component/ComponentContext.cs` L11

<a id="m-presentationscope-2"></a>

### `_presentationScope`

```csharp
private readonly object? _presentationScope
```

`Core/Component/ComponentContext.cs` L12

<a id="m-disposed-3"></a>

### `_disposed`

```csharp
private bool _disposed
```

`Core/Component/ComponentContext.cs` L13

<a id="m-synchronizationdepth-4"></a>

### `_synchronizationDepth`

```csharp
private int _synchronizationDepth
```

`Core/Component/ComponentContext.cs` L14

<a id="m-subroots-5"></a>

### `_subroots`

```csharp
private Dictionary<UIElement, FrameworkElement?>? _subroots
```

`Core/Component/ComponentContext.cs` L16

<a id="m-componentcontext-8"></a>

### `ComponentContext`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal ComponentContext(UIElement owner, TNative native)
```

`Core/Component/ComponentContext.cs` L22–33

Local names in the expression or body  
[`_owner`](ComponentContext-TNative.md#m-owner-1) · [`_presentationScope`](ComponentContext-TNative.md#m-presentationscope-2) · [`_disposed`](ComponentContext-TNative.md#m-disposed-3) · [`Native`](ComponentContext-TNative.md#m-native-6) · [`CleanupSubroots`](ComponentContext-TNative.md#m-cleanupsubroots-12)

<a id="m-verifyaccess-9"></a>

### `VerifyAccess`

```csharp
private void VerifyAccess()
```

`Core/Component/ComponentContext.cs` L35–46

Direct throws in source include `ObjectDisposedException`, `InvalidOperationException`.

Local names in the expression or body  
[`_owner`](ComponentContext-TNative.md#m-owner-1) · [`_disposed`](ComponentContext-TNative.md#m-disposed-3) · [`Native`](ComponentContext-TNative.md#m-native-6) · [`ComponentContext`](ComponentContext-TNative.md#m-componentcontext-8)

<a id="m-cleanupsubroots-12"></a>

### `CleanupSubroots`

```csharp
private void CleanupSubroots()
```

`Core/Component/ComponentContext.cs` L126–154

Direct throws in source include `AggregateException`.

Local names in the expression or body  
[`_owner`](ComponentContext-TNative.md#m-owner-1) · [`_subroots`](ComponentContext-TNative.md#m-subroots-5) · [`UnmountSubroot`](ComponentContext-TNative.md#m-unmountsubroot-11)
