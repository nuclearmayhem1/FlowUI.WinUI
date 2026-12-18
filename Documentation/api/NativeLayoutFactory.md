# `NativeLayoutFactory`

[Index](../Index.md) · [All types](../Glossary.md) · [Native compatibility and lifetime](../topics/hosting.md#compatibility-gate) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Rendering` · class

Native activation helpers for layout-aware projections.

Nested declarations  
[`NativeLayoutFactory.Activation<TNative>`](NativeLayoutFactory-Activation-TNative.md)

## Declaration

```csharp
internal static class NativeLayoutFactory
```

`Rendering/NativeLayout/NativeLayoutFactory.cs` L13–286

**Types named in signatures**  
[`NativeLayoutController`](NativeLayoutController.md) · [`NativeLayoutController<TNative>`](NativeLayoutController-TNative.md)

## Members

**Implementation**  
[`NativeAssembly`](NativeLayoutFactory.md#m-nativeassembly-1) · [`OverrideInterface`](NativeLayoutFactory.md#m-overrideinterface-2) · [`Controllers`](NativeLayoutFactory.md#m-controllers-3) · [`Supports`](NativeLayoutFactory.md#m-supports-4) · [`Diagnose`](NativeLayoutFactory.md#m-diagnose-5) · [`Create`](NativeLayoutFactory.md#m-create-6) · [`GetController`](NativeLayoutFactory.md#m-getcontroller-7) · [`Disconnect`](NativeLayoutFactory.md#m-disconnect-8) · [`NativeLayoutFactory`](NativeLayoutFactory.md#m-nativelayoutfactory-9) · [`RuntimeClassNames`](NativeLayoutFactory.md#m-runtimeclassnames-10) · [`ProxyAssemblies`](NativeLayoutFactory.md#m-proxyassemblies-11)

<a id="m-nativeassembly-1"></a>

### `NativeAssembly`

```csharp
private static readonly Assembly NativeAssembly
```

`Rendering/NativeLayout/NativeLayoutFactory.cs` L15–16

<a id="m-overrideinterface-2"></a>

### `OverrideInterface`

```csharp
private static readonly Type OverrideInterface
```

`Rendering/NativeLayout/NativeLayoutFactory.cs` L18–21

Local names in the expression or body  
[`NativeAssembly`](NativeLayoutFactory.md#m-nativeassembly-1)

<a id="m-controllers-3"></a>

### `Controllers`

```csharp
private static readonly ConditionalWeakTable< FrameworkElement, NativeLayoutController> Controllers
```

`Rendering/NativeLayout/NativeLayoutFactory.cs` L23–25

<a id="m-supports-4"></a>

### `Supports`

```csharp
internal static bool Supports<TNative>() where TNative : FrameworkElement
```

`Rendering/NativeLayout/NativeLayoutFactory.cs` L74–76

<a id="m-diagnose-5"></a>

### `Diagnose`

```csharp
internal static void Diagnose<TNative>() where TNative : FrameworkElement
```

`Rendering/NativeLayout/NativeLayoutFactory.cs` L78–138

Local names in the expression or body  
[`NativeAssembly`](NativeLayoutFactory.md#m-nativeassembly-1) · [`Supports`](NativeLayoutFactory.md#m-supports-4)

<a id="m-create-6"></a>

### `Create`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static TNative Create<TNative>( Func<Size, Func<Size, Size>, Size>? measure = null, Func<Size, Func<Size, Size>, Size>? arrange = null) where TNative : FrameworkElement
```

`Rendering/NativeLayout/NativeLayoutFactory.cs` L140–149

```csharp
public static TNative Create<TNative>( out NativeLayoutController controller, Func<Size, Func<Size, Size>, Size>? measure = null, Func<Size, Func<Size, Size>, Size>? arrange = null) where TNative : FrameworkElement
```

`Rendering/NativeLayout/NativeLayoutFactory.cs` L151–243

Direct throws in source include `NotSupportedException`, `InvalidOperationException`.

Local names in the expression or body  
[`OverrideInterface`](NativeLayoutFactory.md#m-overrideinterface-2) · [`Controllers`](NativeLayoutFactory.md#m-controllers-3) · [`RuntimeClassNames`](NativeLayoutFactory.md#m-runtimeclassnames-10) · [`ProxyAssemblies`](NativeLayoutFactory.md#m-proxyassemblies-11)

<a id="m-getcontroller-7"></a>

### `GetController`

```csharp
internal static NativeLayoutController? GetController( FrameworkElement native)
```

`Rendering/NativeLayout/NativeLayoutFactory.cs` L245–262

Local names in the expression or body  
[`Controllers`](NativeLayoutFactory.md#m-controllers-3)

<a id="m-disconnect-8"></a>

### `Disconnect`

```csharp
internal static void Disconnect(FrameworkElement native)
```

`Rendering/NativeLayout/NativeLayoutFactory.cs` L264–265

Local names in the expression or body  
[`GetController`](NativeLayoutFactory.md#m-getcontroller-7)

<a id="m-nativelayoutfactory-9"></a>

### `NativeLayoutFactory`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
static NativeLayoutFactory()
```

`Rendering/NativeLayout/NativeLayoutFactory.cs` L267–278

Local names in the expression or body  
[`RuntimeClassNames`](NativeLayoutFactory.md#m-runtimeclassnames-10) · [`ProxyAssemblies`](NativeLayoutFactory.md#m-proxyassemblies-11)

<a id="m-runtimeclassnames-10"></a>

### `RuntimeClassNames`

```csharp
private static readonly ConcurrentDictionary<Type, string> RuntimeClassNames
```

`Rendering/NativeLayout/NativeLayoutFactory.cs` L280–281

<a id="m-proxyassemblies-11"></a>

### `ProxyAssemblies`

```csharp
private static readonly ConcurrentDictionary<string, Assembly> ProxyAssemblies
```

`Rendering/NativeLayout/NativeLayoutFactory.cs` L283–284
