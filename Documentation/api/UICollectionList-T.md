# `UICollectionList<T>`

[Index](../Index.md) · [All types](../Glossary.md) · [Represent collections](../topics/collections.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Components` · class

List wrapper exposing the mutation capabilities of its underlying list.

## Declaration

```csharp
public class UICollectionList<T> : UICollection<IList<T>>, IEnumerable<T>
```

`Components/UICollectionList.cs` L11–59

**Types named in signatures**  
[`ExpressionParameters`](ExpressionParameters.md) · [`SolutionDeclaration`](SolutionDeclaration.md) · [`SolutionDeclaration<TResult>`](SolutionDeclaration-TResult.md) · [`SolutionDeclaration<TSource, TResult>`](SolutionDeclaration-TSource-TResult.md) · [`UICollection`](UICollection.md) · [`UICollection<TSource>`](UICollection-TSource.md) · [`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`Count`](UICollectionList-T.md#m-count-1) · [`IsReadOnly`](UICollectionList-T.md#m-isreadonly-2) · [`this[]`](UICollectionList-T.md#m-this-3) · [`UICollectionList`](UICollectionList-T.md#m-uicollectionlist-4) · [`Add`](UICollectionList-T.md#m-add-5) · [`Insert`](UICollectionList-T.md#m-insert-6) · [`Remove`](UICollectionList-T.md#m-remove-7) · [`RemoveAt`](UICollectionList-T.md#m-removeat-8) · [`Clear`](UICollectionList-T.md#m-clear-9) · [`Contains`](UICollectionList-T.md#m-contains-10) · [`IndexOf`](UICollectionList-T.md#m-indexof-11) · [`GetEnumerator`](UICollectionList-T.md#m-getenumerator-12) · [`Clone`](UICollectionList-T.md#m-clone-13) · [`Native`](UICollectionList-T.md#m-native-14) · [`CreateClone`](UICollectionList-T.md#m-createclone-15)

<a id="m-count-1"></a>

### `Count`

```csharp
public int Count { get; }
```

`Components/UICollectionList.cs` L14

Expression  `Source.Count`

<a id="m-isreadonly-2"></a>

### `IsReadOnly`

```csharp
public bool IsReadOnly { get; }
```

`Components/UICollectionList.cs` L15

Expression  `Source.IsReadOnly`

<a id="m-this-3"></a>

### `this[]`

Indexed access. The declaration gives the index order and the available accessors.

```csharp
public T this[int index] { get; set; }
```

`Components/UICollectionList.cs` L17–21

<a id="m-uicollectionlist-4"></a>

### `UICollectionList`

Construction options. Check the defaults and any delegation to another constructor below.

3 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public UICollectionList() : this(new List<T>())
```

`Components/UICollectionList.cs` L23

```csharp
public UICollectionList( IList<T> source, SolutionDeclaration? solution = null, string? name = null) : base(source, solution, name)
```

`Components/UICollectionList.cs` L25–30

```csharp
internal UICollectionList(IList<T> source, SolutionDeclaration? solution, string? name, ExpressionParameters? parameters) : base(source, solution, name, parameters)
```

`Components/UICollectionList.cs` L53–54

<a id="m-add-5"></a>

### `Add`

```csharp
public void Add(T item)
```

`Components/UICollectionList.cs` L32

<a id="m-insert-6"></a>

### `Insert`

```csharp
public void Insert(int index, T item)
```

`Components/UICollectionList.cs` L34

<a id="m-remove-7"></a>

### `Remove`

```csharp
public bool Remove(T item)
```

`Components/UICollectionList.cs` L36

<a id="m-removeat-8"></a>

### `RemoveAt`

```csharp
public void RemoveAt(int index)
```

`Components/UICollectionList.cs` L38

<a id="m-clear-9"></a>

### `Clear`

```csharp
public void Clear()
```

`Components/UICollectionList.cs` L40

<a id="m-contains-10"></a>

### `Contains`

```csharp
public bool Contains(T item)
```

`Components/UICollectionList.cs` L42

<a id="m-indexof-11"></a>

### `IndexOf`

```csharp
public int IndexOf(T item)
```

`Components/UICollectionList.cs` L44

<a id="m-getenumerator-12"></a>

### `GetEnumerator`

```csharp
public new IEnumerator<T> GetEnumerator()
```

`Components/UICollectionList.cs` L46–47

<a id="m-clone-13"></a>

### `Clone`

```csharp
public new UICollectionList<T> Clone()
```

`Components/UICollectionList.cs` L49

Local names in the expression or body  
[`UICollectionList`](UICollectionList-T.md#m-uicollectionlist-4)

<a id="m-native-14"></a>

### `Native`

Registers native configuration while retaining the fluent logical receiver. Keep callbacks safe to repeat.

```csharp
public new UICollectionList<T> Native(Action<ContentControl> configure, params string[] properties)
```

`Components/UICollectionList.cs` L51

<a id="m-createclone-15"></a>

### `CreateClone`

Component-specific construction step of logical cloning. Check copied values and captured references.

```csharp
protected override UIElement CreateClone()
```

`Components/UICollectionList.cs` L56–58

Local names in the expression or body  
[`UICollectionList`](UICollectionList-T.md#m-uicollectionlist-4)
