# `ConditionalEvaluator.EvaluationPhase`

[Index](../Index.md) · [All types](../Glossary.md) · [Update state and commit input](../topics/state.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core` · enum

Nested enum used by `ConditionalEvaluator`. Evaluates descendants before parents and publishes eligibility under a reentrancy guard.

Containing type [`ConditionalEvaluator`](ConditionalEvaluator.md)

## Declaration

```csharp
private enum EvaluationPhase
```

`Core/Composition/ConditionalEvaluator.cs` L9–14

## Members

**Implementation**  
[`Evaluating`](ConditionalEvaluator-EvaluationPhase.md#m-evaluating-1) · [`RollingBack`](ConditionalEvaluator-EvaluationPhase.md#m-rollingback-2) · [`Publishing`](ConditionalEvaluator-EvaluationPhase.md#m-publishing-3)

<a id="m-evaluating-1"></a>

### `Evaluating`

```csharp
Evaluating
```

`Core/Composition/ConditionalEvaluator.cs` L11

<a id="m-rollingback-2"></a>

### `RollingBack`

```csharp
RollingBack
```

`Core/Composition/ConditionalEvaluator.cs` L12

<a id="m-publishing-3"></a>

### `Publishing`

```csharp
Publishing
```

`Core/Composition/ConditionalEvaluator.cs` L13
