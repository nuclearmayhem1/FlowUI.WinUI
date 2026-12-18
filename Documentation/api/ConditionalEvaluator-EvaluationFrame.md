# `ConditionalEvaluator.EvaluationFrame`

[Index](../Index.md) · [All types](../Glossary.md) · [Update state and commit input](../topics/state.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core` · class

Nested class used by `ConditionalEvaluator`. Evaluates descendants before parents and publishes eligibility under a reentrancy guard.

Containing type [`ConditionalEvaluator`](ConditionalEvaluator.md)

## Declaration

```csharp
private sealed class EvaluationFrame
```

`Core/Composition/ConditionalEvaluator.cs` L16–26

**Types named in signatures**  
[`UIElement`](UIElement.md)

## Members

**Implementation**  
[`Root`](ConditionalEvaluator-EvaluationFrame.md#m-root-1) · [`Phase`](ConditionalEvaluator-EvaluationFrame.md#m-phase-2) · [`EvaluationFrame`](ConditionalEvaluator-EvaluationFrame.md#m-evaluationframe-3)

<a id="m-root-1"></a>

### `Root`

```csharp
public UIElement Root { get; }
```

`Core/Composition/ConditionalEvaluator.cs` L18

<a id="m-phase-2"></a>

### `Phase`

```csharp
public EvaluationPhase Phase { get; set; }
```

`Core/Composition/ConditionalEvaluator.cs` L19

<a id="m-evaluationframe-3"></a>

### `EvaluationFrame`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public EvaluationFrame(UIElement root)
```

`Core/Composition/ConditionalEvaluator.cs` L21–25

Local names in the expression or body  
[`Root`](ConditionalEvaluator-EvaluationFrame.md#m-root-1) · [`Phase`](ConditionalEvaluator-EvaluationFrame.md#m-phase-2)
