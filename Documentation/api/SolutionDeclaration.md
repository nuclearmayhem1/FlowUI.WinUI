# `SolutionDeclaration`

[Index](../Index.md) · [All types](../Glossary.md) · [Choose a representation](../topics/solutions.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core.Component.Solution` · class

Bundles a name, matching pattern and representation factory. Generic forms constrain results or both source and result.

## Declaration

```csharp
public class SolutionDeclaration
```

`Core/Component/Solution/SolutionDeclaration.cs` L5–37

**Types named in signatures**  
[`SolutionContext`](SolutionContext.md) · [`SolutionPattern`](SolutionPattern.md) · [`SolutionStructure`](SolutionStructure.md) · [`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`Name`](SolutionDeclaration.md#m-name-2) · [`Pattern`](SolutionDeclaration.md#m-pattern-3) · [`ResultType`](SolutionDeclaration.md#m-resulttype-4) · [`AcceptsNull`](SolutionDeclaration.md#m-acceptsnull-5) · [`SolutionDeclaration`](SolutionDeclaration.md#m-solutiondeclaration-6) · [`Matches`](SolutionDeclaration.md#m-matches-7) · [`Create`](SolutionDeclaration.md#m-create-9)

**Implementation**  
[`_execute`](SolutionDeclaration.md#m-execute-1) · [`Execute`](SolutionDeclaration.md#m-execute-8)

<a id="m-name-2"></a>

### `Name`

```csharp
public string Name { get; }
```

`Core/Component/Solution/SolutionDeclaration.cs` L8

<a id="m-pattern-3"></a>

### `Pattern`

```csharp
public SolutionPattern Pattern { get; }
```

`Core/Component/Solution/SolutionDeclaration.cs` L9

<a id="m-resulttype-4"></a>

### `ResultType`

```csharp
public Type ResultType { get; }
```

`Core/Component/Solution/SolutionDeclaration.cs` L10

<a id="m-acceptsnull-5"></a>

### `AcceptsNull`

```csharp
internal bool AcceptsNull { get; private protected init; }
```

`Core/Component/Solution/SolutionDeclaration.cs` L11

<a id="m-solutiondeclaration-6"></a>

### `SolutionDeclaration`

Construction options. Check the defaults and any delegation to another constructor below.

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public SolutionDeclaration(string name, SolutionPattern pattern, Func<SolutionContext, UIElement> execute) : this(name, pattern, typeof(UIElement), execute)
```

`Core/Component/Solution/SolutionDeclaration.cs` L13–14

```csharp
internal SolutionDeclaration(string name, SolutionPattern pattern, Type resultType, Func<SolutionContext, UIElement> execute)
```

`Core/Component/Solution/SolutionDeclaration.cs` L16–25

Local names in the expression or body  
[`_execute`](SolutionDeclaration.md#m-execute-1) · [`Name`](SolutionDeclaration.md#m-name-2) · [`Pattern`](SolutionDeclaration.md#m-pattern-3) · [`ResultType`](SolutionDeclaration.md#m-resulttype-4)

<a id="m-matches-7"></a>

### `Matches`

```csharp
public bool Matches(SolutionStructure structure)
```

`Core/Component/Solution/SolutionDeclaration.cs` L27–28

Local names in the expression or body  
[`Pattern`](SolutionDeclaration.md#m-pattern-3) · [`AcceptsNull`](SolutionDeclaration.md#m-acceptsnull-5)

<a id="m-create-9"></a>

### `Create`

```csharp
public static SolutionDeclaration Create<T>(string name, Func<T, UIElement> execute)
```

`Core/Component/Solution/SolutionDeclaration.cs` L32–36

Local names in the expression or body  
[`AcceptsNull`](SolutionDeclaration.md#m-acceptsnull-5) · [`SolutionDeclaration`](SolutionDeclaration.md#m-solutiondeclaration-6)

<a id="m-execute-1"></a>

### `_execute`

```csharp
private readonly Func<SolutionContext, UIElement> _execute
```

`Core/Component/Solution/SolutionDeclaration.cs` L7

<a id="m-execute-8"></a>

### `Execute`

```csharp
internal UIElement Execute(SolutionContext context)
```

`Core/Component/Solution/SolutionDeclaration.cs` L30

Local names in the expression or body  
[`_execute`](SolutionDeclaration.md#m-execute-1)
