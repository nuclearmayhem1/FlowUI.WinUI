# `LayoutOverrideProxy`

[Index](../Index.md) · [All types](../Glossary.md) · [Native compatibility and lifetime](../topics/hosting.md#compatibility-gate) · [Source map](../SourceMap.md)

**Public declaration** · `global` · class

Global experimental projection type. Its public modifier does not establish a supported extension contract.

See [the review](../Review.md) before considering this experimental code.

## Declaration

```csharp
public class LayoutOverrideProxy : DispatchProxy, ICustomQueryInterface
```

`WinRTLayoutExperiment.cs` L440–535

## Members

**Public and protected**  
[`Measure`](LayoutOverrideProxy.md#m-measure-1) · [`Arrange`](LayoutOverrideProxy.md#m-arrange-2) · [`InvokeOriginal`](LayoutOverrideProxy.md#m-invokeoriginal-3) · [`Invoke`](LayoutOverrideProxy.md#m-invoke-4) · [`Inner`](LayoutOverrideProxy.md#m-inner-5) · [`GetInterface`](LayoutOverrideProxy.md#m-getinterface-6)

<a id="m-measure-1"></a>

### `Measure`

```csharp
public Func<Size, Size>? Measure { get; set; }
```

`WinRTLayoutExperiment.cs` L442

<a id="m-arrange-2"></a>

### `Arrange`

```csharp
public Func<Size, Size>? Arrange { get; set; }
```

`WinRTLayoutExperiment.cs` L443

<a id="m-invokeoriginal-3"></a>

### `InvokeOriginal`

```csharp
public Size InvokeOriginal(string methodName, Size size)
```

`WinRTLayoutExperiment.cs` L445–483

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`Invoke`](LayoutOverrideProxy.md#m-invoke-4) · [`Inner`](LayoutOverrideProxy.md#m-inner-5)

<a id="m-invoke-4"></a>

### `Invoke`

```csharp
protected override object? Invoke( MethodInfo? targetMethod, object?[]? args)
```

`WinRTLayoutExperiment.cs` L485–502

Direct throws in source include `NotSupportedException`.

Local names in the expression or body  
[`Measure`](LayoutOverrideProxy.md#m-measure-1) · [`Arrange`](LayoutOverrideProxy.md#m-arrange-2)

<a id="m-inner-5"></a>

### `Inner`

```csharp
public IntPtr Inner { get; set; }
```

`WinRTLayoutExperiment.cs` L503

<a id="m-getinterface-6"></a>

### `GetInterface`

```csharp
public CustomQueryInterfaceResult GetInterface( ref Guid iid, out IntPtr pointer)
```

`WinRTLayoutExperiment.cs` L505–534

Local names in the expression or body  
[`Inner`](LayoutOverrideProxy.md#m-inner-5)
