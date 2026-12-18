# `NativeIdentityResolver`

[Index](../Index.md) · [All types](../Glossary.md) · [Native compatibility and lifetime](../topics/hosting.md#compatibility-gate) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Rendering` · class

Obtains native identity for lifetime management.

## Declaration

```csharp
internal static class NativeIdentityResolver
```

`Rendering/NativeIdentityResolver.cs` L10–92

**Types named in signatures**  
[`NativeLayoutController`](NativeLayoutController.md) · [`NativeLayoutController<TNative>`](NativeLayoutController-TNative.md)

## Members

**Implementation**  
[`UnknownId`](NativeIdentityResolver.md#m-unknownid-1) · [`AcquireIdentity`](NativeIdentityResolver.md#m-acquireidentity-2) · [`AliasCount`](NativeIdentityResolver.md#m-aliascount-3) · [`Aliases`](NativeIdentityResolver.md#m-aliases-4) · [`RegisterAlias`](NativeIdentityResolver.md#m-registeralias-5) · [`ResolveAlias`](NativeIdentityResolver.md#m-resolvealias-6) · [`RemoveAlias`](NativeIdentityResolver.md#m-removealias-7)

<a id="m-unknownid-1"></a>

### `UnknownId`

```csharp
private static readonly Guid UnknownId
```

`Rendering/NativeIdentityResolver.cs` L12–13

<a id="m-acquireidentity-2"></a>

### `AcquireIdentity`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
internal static IntPtr AcquireIdentity(IntPtr pointer)
```

`Rendering/NativeIdentityResolver.cs` L15–27

Local names in the expression or body  
[`UnknownId`](NativeIdentityResolver.md#m-unknownid-1)

```csharp
internal static IntPtr AcquireIdentity(FrameworkElement native)
```

`Rendering/NativeIdentityResolver.cs` L29–45

<a id="m-aliascount-3"></a>

### `AliasCount`

```csharp
internal static int AliasCount { get; }
```

`Rendering/NativeIdentityResolver.cs` L47

Local names in the expression or body  
[`Aliases`](NativeIdentityResolver.md#m-aliases-4)

Expression  `Aliases.Count`

<a id="m-aliases-4"></a>

### `Aliases`

```csharp
private static readonly ConcurrentDictionary< IntPtr, WeakReference<NativeLayoutController>> Aliases
```

`Rendering/NativeIdentityResolver.cs` L49–50

<a id="m-registeralias-5"></a>

### `RegisterAlias`

```csharp
internal static void RegisterAlias( IntPtr identity, NativeLayoutController controller)
```

`Rendering/NativeIdentityResolver.cs` L52–60

Local names in the expression or body  
[`Aliases`](NativeIdentityResolver.md#m-aliases-4)

<a id="m-resolvealias-6"></a>

### `ResolveAlias`

```csharp
internal static NativeLayoutController? ResolveAlias(IntPtr identity)
```

`Rendering/NativeIdentityResolver.cs` L62–76

Local names in the expression or body  
[`Aliases`](NativeIdentityResolver.md#m-aliases-4)

<a id="m-removealias-7"></a>

### `RemoveAlias`

```csharp
internal static void RemoveAlias( IntPtr identity, NativeLayoutController controller)
```

`Rendering/NativeIdentityResolver.cs` L78–90

Local names in the expression or body  
[`Aliases`](NativeIdentityResolver.md#m-aliases-4)
