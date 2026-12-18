# `WinRTLayoutExperiment`

[Index](../Index.md) · [All types](../Glossary.md) · [Native compatibility and lifetime](../topics/hosting.md#compatibility-gate) · [Source map](../SourceMap.md)

**Implementation detail** · `global` · class

Experimental layout investigation in the source tree. Exclude from consumer design.

See [the review](../Review.md) before considering this experimental code.

## Declaration

```csharp
internal static class WinRTLayoutExperiment
```

`WinRTLayoutExperiment.cs` L13–438

## Members

**Implementation**  
[`Run`](WinRTLayoutExperiment.md#m-run-1) · [`IsRelevant`](WinRTLayoutExperiment.md#m-isrelevant-2) · [`Inspect`](WinRTLayoutExperiment.md#m-inspect-3) · [`TryDisplacement`](WinRTLayoutExperiment.md#m-trydisplacement-4) · [`TryComposition`](WinRTLayoutExperiment.md#m-trycomposition-5) · [`ProbeInterface`](WinRTLayoutExperiment.md#m-probeinterface-6)

<a id="m-run-1"></a>

### `Run`

```csharp
public static void Run()
```

`WinRTLayoutExperiment.cs` L15–42

Local names in the expression or body  
[`IsRelevant`](WinRTLayoutExperiment.md#m-isrelevant-2)

<a id="m-isrelevant-2"></a>

### `IsRelevant`

```csharp
private static bool IsRelevant(Type type)
```

`WinRTLayoutExperiment.cs` L44–51

<a id="m-inspect-3"></a>

### `Inspect`

```csharp
public static void Inspect(StackPanel panel)
```

`WinRTLayoutExperiment.cs` L53–62

<a id="m-trydisplacement-4"></a>

### `TryDisplacement`

```csharp
public static void TryDisplacement()
```

`WinRTLayoutExperiment.cs` L64–156

<a id="m-trycomposition-5"></a>

### `TryComposition`

```csharp
public static void TryComposition()
```

`WinRTLayoutExperiment.cs` L158–419

Local names in the expression or body  
[`ProbeInterface`](WinRTLayoutExperiment.md#m-probeinterface-6)

<a id="m-probeinterface-6"></a>

### `ProbeInterface`

```csharp
private static void ProbeInterface( string name, IntPtr instance, Guid iid)
```

`WinRTLayoutExperiment.cs` L421–436
