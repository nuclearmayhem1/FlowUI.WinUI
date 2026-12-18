# `SolutionDeclaration<TResult>`

[Index](../Index.md) · [All types](../Glossary.md) · [Choose a representation](../topics/solutions.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core.Component.Solution` · class

Bundles a name, matching pattern and representation factory. Generic forms constrain results or both source and result.

## Declaration

```csharp
public class SolutionDeclaration<TResult> : SolutionDeclaration where TResult : UIElement
```

`Core/Component/Solution/SolutionDeclaration.cs` L39–43

**Types named in signatures**  
[`SolutionContext`](SolutionContext.md) · [`SolutionPattern`](SolutionPattern.md) · [`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`SolutionDeclaration`](SolutionDeclaration-TResult.md#m-solutiondeclaration-1)

<a id="m-solutiondeclaration-1"></a>

### `SolutionDeclaration`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public SolutionDeclaration(string name, SolutionPattern pattern, Func<SolutionContext, TResult> execute) : base(name, pattern, typeof(TResult), execute)
```

`Core/Component/Solution/SolutionDeclaration.cs` L41–42
