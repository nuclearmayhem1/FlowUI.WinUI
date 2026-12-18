# `UIGridAllocationSolver`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component.GridSolver` · class

Coordinates competition, progression, reconciliation, redistribution and finalization.

Nested declarations  
[`UIGridAllocationSolver.AxisInput`](UIGridAllocationSolver-AxisInput.md) · [`UIGridAllocationSolver.Separation`](UIGridAllocationSolver-Separation.md) · [`UIGridAllocationSolver.Candidate`](UIGridAllocationSolver-Candidate.md) · [`UIGridAllocationSolver.CrossAxisResult`](UIGridAllocationSolver-CrossAxisResult.md) · [`UIGridAllocationSolver.ProgressionResult`](UIGridAllocationSolver-ProgressionResult.md)

## Declaration

```csharp
internal static partial class UIGridAllocationSolver
```

`Core/Component/GridSolver/UIGridAllocationSolver.Competition.cs` L22–113  
`Core/Component/GridSolver/UIGridAllocationSolver.CrossAxis.cs` L22–135  
`Core/Component/GridSolver/UIGridAllocationSolver.Finalization.cs` L22–64  
`Core/Component/GridSolver/UIGridAllocationSolver.Progression.cs` L20–112  
`Core/Component/GridSolver/UIGridAllocationSolver.Reconciliation.cs` L20–32  
`Core/Component/GridSolver/UIGridAllocationSolver.Redistribution.cs` L21–43  
`Core/Component/GridSolver/UIGridAllocationSolver.cs` L20–27

**Types named in signatures**  
[`UIGridAllocatedBounds`](UIGridAllocatedBounds.md) · [`UIGridAllocationInput`](UIGridAllocationInput.md) · [`UIGridAllocationResult`](UIGridAllocationResult.md) · [`UIGridPrecedenceGraph`](UIGridPrecedenceGraph.md)

## Members

**Implementation**  
[`ValidateInput`](UIGridAllocationSolver.md#m-validateinput-1) · [`BuildAxis`](UIGridAllocationSolver.md#m-buildaxis-2) · [`DiagonalPairs`](UIGridAllocationSolver.md#m-diagonalpairs-3) · [`ReconstructCandidate`](UIGridAllocationSolver.md#m-reconstructcandidate-4) · [`XSeparated`](UIGridAllocationSolver.md#m-xseparated-5) · [`YSeparated`](UIGridAllocationSolver.md#m-yseparated-6) · [`EvaluateCandidate`](UIGridAllocationSolver.md#m-evaluatecandidate-7) · [`CompareScore`](UIGridAllocationSolver.md#m-comparescore-8) · [`ReconcileCrossAxis`](UIGridAllocationSolver.md#m-reconcilecrossaxis-9) · [`Solve`](UIGridAllocationSolver.md#m-solve-10) · [`ValidateFinal`](UIGridAllocationSolver.md#m-validatefinal-11) · [`Progress`](UIGridAllocationSolver.md#m-progress-12) · [`Reconcile`](UIGridAllocationSolver.md#m-reconcile-13) · [`Redistribute`](UIGridAllocationSolver.md#m-redistribute-14) · [`SaturationTolerance`](UIGridAllocationSolver.md#m-saturationtolerance-15) · [`GrowthTolerance`](UIGridAllocationSolver.md#m-growthtolerance-16) · [`SatisfactionTolerance`](UIGridAllocationSolver.md#m-satisfactiontolerance-17) · [`MaxBisectionIterations`](UIGridAllocationSolver.md#m-maxbisectioniterations-18) · [`MaxCandidateEvaluations`](UIGridAllocationSolver.md#m-maxcandidateevaluations-19)

<a id="m-validateinput-1"></a>

### `ValidateInput`

```csharp
private static void ValidateInput(IReadOnlyList<UIGridAllocationInput> members)
```

`Core/Component/GridSolver/UIGridAllocationSolver.Competition.cs` L26–40

Direct throws in source include `ArgumentException`.

<a id="m-buildaxis-2"></a>

### `BuildAxis`

```csharp
private static AxisInput BuildAxis(IReadOnlyList<UIGridAllocationInput> members, bool horizontal)
```

`Core/Component/GridSolver/UIGridAllocationSolver.Competition.cs` L42–112

Direct throws in source include `ArgumentException`.

<a id="m-diagonalpairs-3"></a>

### `DiagonalPairs`

```csharp
private static Separation[] DiagonalPairs(IReadOnlyList<UIGridAllocationInput> members)
```

`Core/Component/GridSolver/UIGridAllocationSolver.CrossAxis.cs` L29–44

<a id="m-reconstructcandidate-4"></a>

### `ReconstructCandidate`

```csharp
private static UIGridAllocatedBounds[] ReconstructCandidate(UIGridPrecedenceGraph xGraph, UIGridPrecedenceGraph yGraph, double[] x, double[] y)
```

`Core/Component/GridSolver/UIGridAllocationSolver.CrossAxis.cs` L46–57

Direct throws in source include `InvalidOperationException`.

<a id="m-xseparated-5"></a>

### `XSeparated`

```csharp
private static bool XSeparated(Separation p, UIGridAllocatedBounds[] b)
```

`Core/Component/GridSolver/UIGridAllocationSolver.CrossAxis.cs` L59–60

<a id="m-yseparated-6"></a>

### `YSeparated`

```csharp
private static bool YSeparated(Separation p, UIGridAllocatedBounds[] b)
```

`Core/Component/GridSolver/UIGridAllocationSolver.CrossAxis.cs` L61–62

<a id="m-evaluatecandidate-7"></a>

### `EvaluateCandidate`

```csharp
private static Candidate EvaluateCandidate(AxisInput x, AxisInput y, UIGridPrecedenceGraph xGraph, UIGridPrecedenceGraph yGraph)
```

`Core/Component/GridSolver/UIGridAllocationSolver.CrossAxis.cs` L64–77

Local names in the expression or body  
[`ReconstructCandidate`](UIGridAllocationSolver.md#m-reconstructcandidate-4) · [`Reconcile`](UIGridAllocationSolver.md#m-reconcile-13)

<a id="m-comparescore-8"></a>

### `CompareScore`

```csharp
private static int CompareScore(Candidate a, Candidate b)
```

`Core/Component/GridSolver/UIGridAllocationSolver.CrossAxis.cs` L79–87

Local names in the expression or body  
[`SatisfactionTolerance`](UIGridAllocationSolver.md#m-satisfactiontolerance-17)

<a id="m-reconcilecrossaxis-9"></a>

### `ReconcileCrossAxis`

```csharp
private static CrossAxisResult ReconcileCrossAxis(AxisInput x, AxisInput y, Separation[] pairs)
```

`Core/Component/GridSolver/UIGridAllocationSolver.CrossAxis.cs` L89–134

Local names in the expression or body  
[`XSeparated`](UIGridAllocationSolver.md#m-xseparated-5) · [`YSeparated`](UIGridAllocationSolver.md#m-yseparated-6) · [`EvaluateCandidate`](UIGridAllocationSolver.md#m-evaluatecandidate-7) · [`CompareScore`](UIGridAllocationSolver.md#m-comparescore-8) · [`MaxCandidateEvaluations`](UIGridAllocationSolver.md#m-maxcandidateevaluations-19)

<a id="m-solve-10"></a>

### `Solve`

```csharp
internal static UIGridAllocationResult Solve(IReadOnlyList<UIGridAllocationInput> members)
```

`Core/Component/GridSolver/UIGridAllocationSolver.Finalization.cs` L24–37

Local names in the expression or body  
[`ValidateInput`](UIGridAllocationSolver.md#m-validateinput-1) · [`BuildAxis`](UIGridAllocationSolver.md#m-buildaxis-2) · [`DiagonalPairs`](UIGridAllocationSolver.md#m-diagonalpairs-3) · [`ReconcileCrossAxis`](UIGridAllocationSolver.md#m-reconcilecrossaxis-9) · [`ValidateFinal`](UIGridAllocationSolver.md#m-validatefinal-11) · [`Redistribute`](UIGridAllocationSolver.md#m-redistribute-14)

<a id="m-validatefinal-11"></a>

### `ValidateFinal`

```csharp
private static void ValidateFinal(UIGridAllocationInput[] members, Candidate candidate, Separation[] pairs)
```

`Core/Component/GridSolver/UIGridAllocationSolver.Finalization.cs` L39–63

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`XSeparated`](UIGridAllocationSolver.md#m-xseparated-5) · [`YSeparated`](UIGridAllocationSolver.md#m-yseparated-6)

<a id="m-progress-12"></a>

### `Progress`

```csharp
private static ProgressionResult Progress( UIGridPrecedenceGraph graph, double[] initial, double[] weights, double[]? ceilings)
```

`Core/Component/GridSolver/UIGridAllocationSolver.Progression.cs` L25–111

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`SaturationTolerance`](UIGridAllocationSolver.md#m-saturationtolerance-15) · [`MaxBisectionIterations`](UIGridAllocationSolver.md#m-maxbisectioniterations-18)

<a id="m-reconcile-13"></a>

### `Reconcile`

```csharp
private static ProgressionResult Reconcile(AxisInput axis, UIGridPrecedenceGraph graph)
```

`Core/Component/GridSolver/UIGridAllocationSolver.Reconciliation.cs` L22–31

Local names in the expression or body  
[`Progress`](UIGridAllocationSolver.md#m-progress-12)

<a id="m-redistribute-14"></a>

### `Redistribute`

```csharp
private static Candidate Redistribute(AxisInput x, AxisInput y, Candidate candidate, Separation[] pairs)
```

`Core/Component/GridSolver/UIGridAllocationSolver.Redistribution.cs` L23–42

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`ReconstructCandidate`](UIGridAllocationSolver.md#m-reconstructcandidate-4) · [`XSeparated`](UIGridAllocationSolver.md#m-xseparated-5) · [`YSeparated`](UIGridAllocationSolver.md#m-yseparated-6) · [`Progress`](UIGridAllocationSolver.md#m-progress-12)

<a id="m-saturationtolerance-15"></a>

### `SaturationTolerance`

```csharp
private const double SaturationTolerance = 1e-12
```

`Core/Component/GridSolver/UIGridAllocationSolver.cs` L22

<a id="m-growthtolerance-16"></a>

### `GrowthTolerance`

```csharp
private const double GrowthTolerance = 1e-15
```

`Core/Component/GridSolver/UIGridAllocationSolver.cs` L23

<a id="m-satisfactiontolerance-17"></a>

### `SatisfactionTolerance`

```csharp
private const double SatisfactionTolerance = 1e-12
```

`Core/Component/GridSolver/UIGridAllocationSolver.cs` L24

<a id="m-maxbisectioniterations-18"></a>

### `MaxBisectionIterations`

```csharp
private const int MaxBisectionIterations = 64
```

`Core/Component/GridSolver/UIGridAllocationSolver.cs` L25

<a id="m-maxcandidateevaluations-19"></a>

### `MaxCandidateEvaluations`

```csharp
private const int MaxCandidateEvaluations = 64
```

`Core/Component/GridSolver/UIGridAllocationSolver.cs` L26
