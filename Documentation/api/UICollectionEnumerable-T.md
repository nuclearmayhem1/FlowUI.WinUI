# `UICollectionEnumerable<T>`

[Index](../Index.md) · [All types](../Glossary.md) · [Represent collections](../topics/collections.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Components` · class

Enumerable-backed representation. Re-enumeration can have cost or side effects.

## Declaration

```csharp
public class UICollectionEnumerable<T> : UICollection<IEnumerable<T>>, IEnumerable<T>
```

`Components/UICollectionEnumerable.cs` L11–36

**Types named in signatures**  
[`ExpressionParameters`](ExpressionParameters.md) · [`SolutionDeclaration`](SolutionDeclaration.md) · [`SolutionDeclaration<TResult>`](SolutionDeclaration-TResult.md) · [`SolutionDeclaration<TSource, TResult>`](SolutionDeclaration-TSource-TResult.md) · [`UICollection`](UICollection.md) · [`UICollection<TSource>`](UICollection-TSource.md) · [`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`UICollectionEnumerable`](UICollectionEnumerable-T.md#m-uicollectionenumerable-1) · [`GetEnumerator`](UICollectionEnumerable-T.md#m-getenumerator-2) · [`Clone`](UICollectionEnumerable-T.md#m-clone-3) · [`Native`](UICollectionEnumerable-T.md#m-native-4) · [`CreateClone`](UICollectionEnumerable-T.md#m-createclone-5)

<a id="m-uicollectionenumerable-1"></a>

### `UICollectionEnumerable`

Construction options. Check the defaults and any delegation to another constructor below.

3 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public UICollectionEnumerable() : this(System.Linq.Enumerable.Empty<T>())
```

`Components/UICollectionEnumerable.cs` L14

```csharp
public UICollectionEnumerable( IEnumerable<T> source, SolutionDeclaration? solution = null, string? name = null) : base(source, solution, name)
```

`Components/UICollectionEnumerable.cs` L16–21

```csharp
internal UICollectionEnumerable(IEnumerable<T> source, SolutionDeclaration? solution, string? name, ExpressionParameters? parameters) : base(source, solution, name, parameters)
```

`Components/UICollectionEnumerable.cs` L30–31

<a id="m-getenumerator-2"></a>

### `GetEnumerator`

```csharp
public new IEnumerator<T> GetEnumerator()
```

`Components/UICollectionEnumerable.cs` L23–24

<a id="m-clone-3"></a>

### `Clone`

```csharp
public new UICollectionEnumerable<T> Clone()
```

`Components/UICollectionEnumerable.cs` L26

Local names in the expression or body  
[`UICollectionEnumerable`](UICollectionEnumerable-T.md#m-uicollectionenumerable-1)

<a id="m-native-4"></a>

### `Native`

Registers native configuration while retaining the fluent logical receiver. Keep callbacks safe to repeat.

```csharp
public new UICollectionEnumerable<T> Native(Action<ContentControl> configure, params string[] properties)
```

`Components/UICollectionEnumerable.cs` L28

<a id="m-createclone-5"></a>

### `CreateClone`

Component-specific construction step of logical cloning. Check copied values and captured references.

```csharp
protected override UIElement CreateClone()
```

`Components/UICollectionEnumerable.cs` L33–35

Local names in the expression or body  
[`UICollectionEnumerable`](UICollectionEnumerable-T.md#m-uicollectionenumerable-1)
