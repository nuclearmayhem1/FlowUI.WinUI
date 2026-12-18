# `CompositionResolver`

[Index](../Index.md) · [All types](../Glossary.md) · [Compose, name and replace](../topics/composition.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component` · class

Routes source values, nulls, lifted expressions, existing elements and collections into presentation.

## Declaration

```csharp
internal static class CompositionResolver
```

`Core/Component/CompositionResolver.cs` L12–171

**Types named in signatures**  
[`CompositionResult`](CompositionResult.md) · [`ExpressionParameters`](ExpressionParameters.md) · [`ILiftedExpression`](ILiftedExpression.md) · [`SolutionDeclaration`](SolutionDeclaration.md) · [`SolutionDeclaration<TResult>`](SolutionDeclaration-TResult.md) · [`SolutionDeclaration<TSource, TResult>`](SolutionDeclaration-TSource-TResult.md) · [`UICollection`](UICollection.md) · [`UICollection<TSource>`](UICollection-TSource.md) · [`UIField`](UIField.md) · [`UIField<T>`](UIField-T.md)

## Members

**Implementation**  
[`Resolve`](CompositionResolver.md#m-resolve-1) · [`ResolveArray`](CompositionResolver.md#m-resolvearray-2) · [`ResolveList`](CompositionResolver.md#m-resolvelist-3) · [`ResolveReadOnlyList`](CompositionResolver.md#m-resolvereadonlylist-4) · [`ResolveEnumerable`](CompositionResolver.md#m-resolveenumerable-5) · [`Temporary`](CompositionResolver.md#m-temporary-6) · [`IsCollectionContract`](CompositionResolver.md#m-iscollectioncontract-7) · [`WrapperDefinition`](CompositionResolver.md#m-wrapperdefinition-8) · [`GetAlternateCollectionSolution`](CompositionResolver.md#m-getalternatecollectionsolution-9) · [`CreateAlternate`](CompositionResolver.md#m-createalternate-10) · [`CreateCollection`](CompositionResolver.md#m-createcollection-11)

<a id="m-resolve-1"></a>

### `Resolve`

```csharp
internal static CompositionResult Resolve(object? source, Type? declaredType = null, SolutionDeclaration? explicitSolution = null)
```

`Core/Component/CompositionResolver.cs` L14–76

Direct throws in source include `ArgumentNullException`.

Local names in the expression or body  
[`IsCollectionContract`](CompositionResolver.md#m-iscollectioncontract-7) · [`GetAlternateCollectionSolution`](CompositionResolver.md#m-getalternatecollectionsolution-9) · [`CreateAlternate`](CompositionResolver.md#m-createalternate-10) · [`CreateCollection`](CompositionResolver.md#m-createcollection-11)

<a id="m-resolvearray-2"></a>

### `ResolveArray`

3 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
internal static CompositionResult ResolveArray<T>(T[] source, SolutionDeclaration? solution = null)
```

`Core/Component/CompositionResolver.cs` L78–79

```csharp
internal static CompositionResult ResolveArray<T>(T[,] source, SolutionDeclaration? solution = null)
```

`Core/Component/CompositionResolver.cs` L80–81

```csharp
internal static CompositionResult ResolveArray<T>(T[,,] source, SolutionDeclaration? solution = null)
```

`Core/Component/CompositionResolver.cs` L82–83

<a id="m-resolvelist-3"></a>

### `ResolveList`

```csharp
internal static CompositionResult ResolveList<T>(IList<T> source, SolutionDeclaration? solution = null)
```

`Core/Component/CompositionResolver.cs` L84–85

<a id="m-resolvereadonlylist-4"></a>

### `ResolveReadOnlyList`

```csharp
internal static CompositionResult ResolveReadOnlyList<T>(IReadOnlyList<T> source, SolutionDeclaration? solution = null)
```

`Core/Component/CompositionResolver.cs` L86–87

<a id="m-resolveenumerable-5"></a>

### `ResolveEnumerable`

```csharp
internal static CompositionResult ResolveEnumerable<T>(IEnumerable<T> source, SolutionDeclaration? solution = null)
```

`Core/Component/CompositionResolver.cs` L88–89

<a id="m-temporary-6"></a>

### `Temporary`

```csharp
private static CompositionResult Temporary(object? source, Func<UICollection> create)
```

`Core/Component/CompositionResolver.cs` L91–95

<a id="m-iscollectioncontract-7"></a>

### `IsCollectionContract`

```csharp
private static bool IsCollectionContract(Type? type)
```

`Core/Component/CompositionResolver.cs` L97–98

Local names in the expression or body  
[`WrapperDefinition`](CompositionResolver.md#m-wrapperdefinition-8)

<a id="m-wrapperdefinition-8"></a>

### `WrapperDefinition`

```csharp
private static Type? WrapperDefinition(Type definition)
```

`Core/Component/CompositionResolver.cs` L100–103

<a id="m-getalternatecollectionsolution-9"></a>

### `GetAlternateCollectionSolution`

```csharp
internal static SolutionDeclaration? GetAlternateCollectionSolution( ILiftedExpression expression)
```

`Core/Component/CompositionResolver.cs` L105–118

<a id="m-createalternate-10"></a>

### `CreateAlternate`

```csharp
internal static UIField CreateAlternate(ILiftedExpression expression)
```

`Core/Component/CompositionResolver.cs` L120–126

<a id="m-createcollection-11"></a>

### `CreateCollection`

```csharp
private static UICollection CreateCollection(object source, Type? declaredType, SolutionDeclaration? solution, ExpressionParameters? parameters)
```

`Core/Component/CompositionResolver.cs` L128–170

Local names in the expression or body  
[`WrapperDefinition`](CompositionResolver.md#m-wrapperdefinition-8)
