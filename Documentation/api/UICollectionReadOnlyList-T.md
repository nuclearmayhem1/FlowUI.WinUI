# `UICollectionReadOnlyList<T>`

[Index](../Index.md) · [All types](../Glossary.md) · [Represent collections](../topics/collections.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Components` · class

Read-only indexed access to a list whose owner may still replace or mutate it.

## Declaration

```csharp
public class UICollectionReadOnlyList<T> : UICollection<IReadOnlyList<T>>, IEnumerable<T>
```

`Components/UICollectionReadOnlyList.cs` L11–43

**Types named in signatures**  
[`ExpressionParameters`](ExpressionParameters.md) · [`SolutionDeclaration`](SolutionDeclaration.md) · [`SolutionDeclaration<TResult>`](SolutionDeclaration-TResult.md) · [`SolutionDeclaration<TSource, TResult>`](SolutionDeclaration-TSource-TResult.md) · [`UICollection`](UICollection.md) · [`UICollection<TSource>`](UICollection-TSource.md) · [`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`Count`](UICollectionReadOnlyList-T.md#m-count-1) · [`this[]`](UICollectionReadOnlyList-T.md#m-this-2) · [`UICollectionReadOnlyList`](UICollectionReadOnlyList-T.md#m-uicollectionreadonlylist-3) · [`GetEnumerator`](UICollectionReadOnlyList-T.md#m-getenumerator-4) · [`Clone`](UICollectionReadOnlyList-T.md#m-clone-5) · [`Native`](UICollectionReadOnlyList-T.md#m-native-6) · [`CreateClone`](UICollectionReadOnlyList-T.md#m-createclone-7)

<a id="m-count-1"></a>

### `Count`

```csharp
public int Count { get; }
```

`Components/UICollectionReadOnlyList.cs` L14

Expression  `Source.Count`

<a id="m-this-2"></a>

### `this[]`

Indexed access. The declaration gives the index order and the available accessors.

```csharp
public T this[int index] { get; }
```

`Components/UICollectionReadOnlyList.cs` L16–19

<a id="m-uicollectionreadonlylist-3"></a>

### `UICollectionReadOnlyList`

Construction options. Check the defaults and any delegation to another constructor below.

3 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public UICollectionReadOnlyList() : this(Array.Empty<T>())
```

`Components/UICollectionReadOnlyList.cs` L21

```csharp
public UICollectionReadOnlyList( IReadOnlyList<T> source, SolutionDeclaration? solution = null, string? name = null) : base(source, solution, name)
```

`Components/UICollectionReadOnlyList.cs` L23–28

```csharp
internal UICollectionReadOnlyList(IReadOnlyList<T> source, SolutionDeclaration? solution, string? name, ExpressionParameters? parameters) : base(source, solution, name, parameters)
```

`Components/UICollectionReadOnlyList.cs` L37–38

<a id="m-getenumerator-4"></a>

### `GetEnumerator`

```csharp
public new IEnumerator<T> GetEnumerator()
```

`Components/UICollectionReadOnlyList.cs` L30–31

<a id="m-clone-5"></a>

### `Clone`

```csharp
public new UICollectionReadOnlyList<T> Clone()
```

`Components/UICollectionReadOnlyList.cs` L33

Local names in the expression or body  
[`UICollectionReadOnlyList`](UICollectionReadOnlyList-T.md#m-uicollectionreadonlylist-3)

<a id="m-native-6"></a>

### `Native`

Registers native configuration while retaining the fluent logical receiver. Keep callbacks safe to repeat.

```csharp
public new UICollectionReadOnlyList<T> Native(Action<ContentControl> configure, params string[] properties)
```

`Components/UICollectionReadOnlyList.cs` L35

<a id="m-createclone-7"></a>

### `CreateClone`

Component-specific construction step of logical cloning. Check copied values and captured references.

```csharp
protected override UIElement CreateClone()
```

`Components/UICollectionReadOnlyList.cs` L40–42

Local names in the expression or body  
[`UICollectionReadOnlyList`](UICollectionReadOnlyList-T.md#m-uicollectionreadonlylist-3)
