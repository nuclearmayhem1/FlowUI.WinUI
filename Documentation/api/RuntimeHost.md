# `RuntimeHost`

[Index](../Index.md) · [All types](../Glossary.md) · [Host an application](../topics/hosting.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Starts the native application loop through a factory and coordinates shutdown.

## Declaration

```csharp
public static class RuntimeHost
```

`Core/Applications/RuntimeHost.cs` L9–57

**Types named in signatures**  
[`UIApplication`](UIApplication.md)

## Members

**Public and protected**  
[`Run`](RuntimeHost.md#m-run-2) · [`Exit`](RuntimeHost.md#m-exit-3)

**Implementation**  
[`_started`](RuntimeHost.md#m-started-1)

<a id="m-run-2"></a>

### `Run`

```csharp
public static void Run( UIApplication application, Func<UIApplication, Application> factory)
```

`Core/Applications/RuntimeHost.cs` L13–47

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_started`](RuntimeHost.md#m-started-1)

<a id="m-exit-3"></a>

### `Exit`

```csharp
public static void Exit()
```

`Core/Applications/RuntimeHost.cs` L49–56

Direct throws in source include `InvalidOperationException`.

<a id="m-started-1"></a>

### `_started`

```csharp
private static int _started
```

`Core/Applications/RuntimeHost.cs` L11
