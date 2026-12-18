# `UICollection2D<T>`

[Index](../Index.md) · [All types](../Glossary.md) · [Represent collections](../topics/collections.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Components` · class

Rectangular two-axis array with typed cell access.

## Declaration

```csharp
public class UICollection2D<T> : UICollection<T[,]>, IEnumerable<T>
```

`Components/UICollection2D.cs` L11–51

**Types named in signatures**  
[`ExpressionParameters`](ExpressionParameters.md) · [`SolutionDeclaration`](SolutionDeclaration.md) · [`SolutionDeclaration<TResult>`](SolutionDeclaration-TResult.md) · [`SolutionDeclaration<TSource, TResult>`](SolutionDeclaration-TSource-TResult.md) · [`UICollection`](UICollection.md) · [`UICollection<TSource>`](UICollection-TSource.md) · [`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`Count`](UICollection2D-T.md#m-count-1) · [`RowCount`](UICollection2D-T.md#m-rowcount-2) · [`ColumnCount`](UICollection2D-T.md#m-columncount-3) · [`this[]`](UICollection2D-T.md#m-this-4) · [`UICollection2D`](UICollection2D-T.md#m-uicollection2d-5) · [`GetEnumerator`](UICollection2D-T.md#m-getenumerator-6) · [`Clone`](UICollection2D-T.md#m-clone-7) · [`Native`](UICollection2D-T.md#m-native-8) · [`CreateClone`](UICollection2D-T.md#m-createclone-9)

<a id="m-count-1"></a>

### `Count`

```csharp
public int Count { get; }
```

`Components/UICollection2D.cs` L14

Expression  `Source.Length`

<a id="m-rowcount-2"></a>

### `RowCount`

```csharp
public int RowCount { get; }
```

`Components/UICollection2D.cs` L15

Expression  `Source.GetLength(0)`

<a id="m-columncount-3"></a>

### `ColumnCount`

```csharp
public int ColumnCount { get; }
```

`Components/UICollection2D.cs` L16

Expression  `Source.GetLength(1)`

<a id="m-this-4"></a>

### `this[]`

Indexed access. The declaration gives the index order and the available accessors.

```csharp
public T this[int row, int column] { get; set; }
```

`Components/UICollection2D.cs` L18–22

<a id="m-uicollection2d-5"></a>

### `UICollection2D`

Construction options. Check the defaults and any delegation to another constructor below.

3 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public UICollection2D() : this(new T[0, 0])
```

`Components/UICollection2D.cs` L24

```csharp
public UICollection2D( T[,] source, SolutionDeclaration? solution = null, string? name = null) : base(source, solution, name)
```

`Components/UICollection2D.cs` L26–31

```csharp
internal UICollection2D(T[,] source, SolutionDeclaration? solution, string? name, ExpressionParameters? parameters) : base(source, solution, name, parameters)
```

`Components/UICollection2D.cs` L45–46

<a id="m-getenumerator-6"></a>

### `GetEnumerator`

```csharp
public new IEnumerator<T> GetEnumerator()
```

`Components/UICollection2D.cs` L33–39

<a id="m-clone-7"></a>

### `Clone`

```csharp
public new UICollection2D<T> Clone()
```

`Components/UICollection2D.cs` L41

Local names in the expression or body  
[`UICollection2D`](UICollection2D-T.md#m-uicollection2d-5)

<a id="m-native-8"></a>

### `Native`

Registers native configuration while retaining the fluent logical receiver. Keep callbacks safe to repeat.

```csharp
public new UICollection2D<T> Native(Action<ContentControl> configure, params string[] properties)
```

`Components/UICollection2D.cs` L43

<a id="m-createclone-9"></a>

### `CreateClone`

Component-specific construction step of logical cloning. Check copied values and captured references.

```csharp
protected override UIElement CreateClone()
```

`Components/UICollection2D.cs` L48–50

Local names in the expression or body  
[`UICollection2D`](UICollection2D-T.md#m-uicollection2d-5)
