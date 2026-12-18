# `ConditionalEvaluator`

[Index](../Index.md) · [All types](../Glossary.md) · [Update state and commit input](../topics/state.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Evaluates descendants before parents and publishes eligibility under a reentrancy guard.

Nested declarations  
[`ConditionalEvaluator.EvaluationPhase`](ConditionalEvaluator-EvaluationPhase.md) · [`ConditionalEvaluator.EvaluationFrame`](ConditionalEvaluator-EvaluationFrame.md)

## Declaration

```csharp
public static class ConditionalEvaluator
```

`Core/Composition/ConditionalEvaluator.cs` L6–203

**Types named in signatures**  
[`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`IsEvaluating`](ConditionalEvaluator.md#m-isevaluating-2) · [`Evaluate`](ConditionalEvaluator.md#m-evaluate-4)

**Implementation**  
[`_evaluations`](ConditionalEvaluator.md#m-evaluations-1) · [`VerifyNotEvaluating`](ConditionalEvaluator.md#m-verifynotevaluating-3) · [`EvaluateRecursive`](ConditionalEvaluator.md#m-evaluaterecursive-5)

<a id="m-isevaluating-2"></a>

### `IsEvaluating`

Indicates an active evaluation frame on the current thread. Defer structural work to a later dispatcher turn and recheck ownership.

```csharp
public static bool IsEvaluating { get; }
```

`Core/Composition/ConditionalEvaluator.cs` L31–32

Local names in the expression or body  
[`_evaluations`](ConditionalEvaluator.md#m-evaluations-1)

Expression  `_evaluations?.Count > 0`

<a id="m-evaluate-4"></a>

### `Evaluate`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static bool Evaluate(UIElement element)
```

`Core/Composition/ConditionalEvaluator.cs` L41–42

```csharp
internal static bool Evaluate( UIElement element, Action? rollback, Action? commit = null, UIElement? subrootAuthority = null)
```

`Core/Composition/ConditionalEvaluator.cs` L44–166

Direct throws in source include `AggregateException`.

Local names in the expression or body  
[`_evaluations`](ConditionalEvaluator.md#m-evaluations-1) · [`EvaluateRecursive`](ConditionalEvaluator.md#m-evaluaterecursive-5)

<a id="m-evaluations-1"></a>

### `_evaluations`

```csharp
[ThreadStatic] private static Stack<EvaluationFrame>? _evaluations
```

`Core/Composition/ConditionalEvaluator.cs` L28–29

<a id="m-verifynotevaluating-3"></a>

### `VerifyNotEvaluating`

```csharp
internal static void VerifyNotEvaluating()
```

`Core/Composition/ConditionalEvaluator.cs` L34–39

Direct throws in source include `LogicalContractException`.

Local names in the expression or body  
[`IsEvaluating`](ConditionalEvaluator.md#m-isevaluating-2)

<a id="m-evaluaterecursive-5"></a>

### `EvaluateRecursive`

```csharp
private static bool EvaluateRecursive( UIElement element, List<(UIElement Element, bool Previous)> changes)
```

`Core/Composition/ConditionalEvaluator.cs` L168–202
