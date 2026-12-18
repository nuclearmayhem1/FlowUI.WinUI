# `SolutionDeclaration<TSource, TResult>`

[Index](../Index.md) · [All types](../Glossary.md) · [Choose a representation](../topics/solutions.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core.Component.Solution` · class

Bundles a name, matching pattern and representation factory. Generic forms constrain results or both source and result.

## Declaration

```csharp
public sealed class SolutionDeclaration<TSource, TResult> : SolutionDeclaration<TResult> where TResult : UIElement
```

`Core/Component/Solution/SolutionDeclaration.cs` L45–67

**Types named in signatures**  
[`SolutionContext`](SolutionContext.md) · [`SolutionPattern`](SolutionPattern.md) · [`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`SolutionDeclaration`](SolutionDeclaration-TSource-TResult.md#m-solutiondeclaration-1)

**Implementation**  
[`Adapt`](SolutionDeclaration-TSource-TResult.md#m-adapt-2) · [`AdaptContext`](SolutionDeclaration-TSource-TResult.md#m-adaptcontext-3)

<a id="m-solutiondeclaration-1"></a>

### `SolutionDeclaration`

Construction options. Check the defaults and any delegation to another constructor below.

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public SolutionDeclaration(string name, Func<TSource, TResult> execute) : this(name, Adapt(execute))
```

`Core/Component/Solution/SolutionDeclaration.cs` L47–48

```csharp
public SolutionDeclaration(string name, Func<TSource, SolutionContext, TResult> execute) : base(name, SolutionPattern.Exact<TSource>(), AdaptContext(execute))
```

`Core/Component/Solution/SolutionDeclaration.cs` L50–54

<a id="m-adapt-2"></a>

### `Adapt`

```csharp
private static Func<TSource, SolutionContext, TResult> Adapt(Func<TSource, TResult> execute)
```

`Core/Component/Solution/SolutionDeclaration.cs` L56–60

<a id="m-adaptcontext-3"></a>

### `AdaptContext`

```csharp
private static Func<SolutionContext, TResult> AdaptContext(Func<TSource, SolutionContext, TResult> execute)
```

`Core/Component/Solution/SolutionDeclaration.cs` L62–66
