# `LiftExtensions`

[Index](../Index.md) · [All types](../Glossary.md) · [Choose a representation](../topics/solutions.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core.Component` · class

Extension entry points for value lifting, including the C# 14 L property.

## Declaration

```csharp
public static class LiftExtensions
```

`Core/Component/Expression/ExpressionExtensions.cs` L8–27

**Types named in signatures**  
[`LiftedExpression<T>`](LiftedExpression-T.md)

## Members

**Public and protected**  
[`Lift`](LiftExtensions.md#m-lift-1) · [`L`](LiftExtensions.md#m-l-2)

<a id="m-lift-1"></a>

### `Lift`

Preserve the subject type and attach typed representation metadata before composition.

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static LiftedExpression<T> Lift<T>(this T value)
```

`Core/Component/Expression/ExpressionExtensions.cs` L10–11

```csharp
[OverloadResolutionPriority(1)] public static LiftedExpression<T> Lift<T>( this LiftedExpression<T> expression)
```

`Core/Component/Expression/ExpressionExtensions.cs` L13–16

<a id="m-l-2"></a>

### `L`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
extension<T>(T value) { public LiftedExpression<T> L { get; } }
```

`Core/Component/Expression/ExpressionExtensions.cs` L20

Local names in the expression or body  
[`Lift`](LiftExtensions.md#m-lift-1)

Expression  `value.Lift()`

```csharp
extension<T>(LiftedExpression<T> expression) { public LiftedExpression<T> L { get; } }
```

`Core/Component/Expression/ExpressionExtensions.cs` L25

Expression  `expression`
