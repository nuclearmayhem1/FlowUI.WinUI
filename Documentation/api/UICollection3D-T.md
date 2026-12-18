# `UICollection3D<T>`

[Index](../Index.md) · [All types](../Glossary.md) · [Represent collections](../topics/collections.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Components` · class

Three-axis array wrapper with typed spatial indexing.

## Declaration

```csharp
public class UICollection3D<T> : UICollection<T[,,]>, IEnumerable<T>
```

`Components/UICollection3D.cs` L11–52

**Types named in signatures**  
[`ExpressionParameters`](ExpressionParameters.md) · [`SolutionDeclaration`](SolutionDeclaration.md) · [`SolutionDeclaration<TResult>`](SolutionDeclaration-TResult.md) · [`SolutionDeclaration<TSource, TResult>`](SolutionDeclaration-TSource-TResult.md) · [`UICollection`](UICollection.md) · [`UICollection<TSource>`](UICollection-TSource.md) · [`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`Count`](UICollection3D-T.md#m-count-1) · [`RowCount`](UICollection3D-T.md#m-rowcount-2) · [`ColumnCount`](UICollection3D-T.md#m-columncount-3) · [`DepthCount`](UICollection3D-T.md#m-depthcount-4) · [`this[]`](UICollection3D-T.md#m-this-5) · [`UICollection3D`](UICollection3D-T.md#m-uicollection3d-6) · [`GetEnumerator`](UICollection3D-T.md#m-getenumerator-7) · [`Clone`](UICollection3D-T.md#m-clone-8) · [`Native`](UICollection3D-T.md#m-native-9) · [`CreateClone`](UICollection3D-T.md#m-createclone-10)

<a id="m-count-1"></a>

### `Count`

```csharp
public int Count { get; }
```

`Components/UICollection3D.cs` L14

Expression  `Source.Length`

<a id="m-rowcount-2"></a>

### `RowCount`

```csharp
public int RowCount { get; }
```

`Components/UICollection3D.cs` L15

Expression  `Source.GetLength(0)`

<a id="m-columncount-3"></a>

### `ColumnCount`

```csharp
public int ColumnCount { get; }
```

`Components/UICollection3D.cs` L16

Expression  `Source.GetLength(1)`

<a id="m-depthcount-4"></a>

### `DepthCount`

```csharp
public int DepthCount { get; }
```

`Components/UICollection3D.cs` L17

Expression  `Source.GetLength(2)`

<a id="m-this-5"></a>

### `this[]`

Indexed access. The declaration gives the index order and the available accessors.

```csharp
public T this[int row, int column, int depth] { get; set; }
```

`Components/UICollection3D.cs` L19–23

<a id="m-uicollection3d-6"></a>

### `UICollection3D`

Construction options. Check the defaults and any delegation to another constructor below.

3 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public UICollection3D() : this(new T[0, 0, 0])
```

`Components/UICollection3D.cs` L25

```csharp
public UICollection3D( T[,,] source, SolutionDeclaration? solution = null, string? name = null) : base(source, solution, name)
```

`Components/UICollection3D.cs` L27–32

```csharp
internal UICollection3D(T[,,] source, SolutionDeclaration? solution, string? name, ExpressionParameters? parameters) : base(source, solution, name, parameters)
```

`Components/UICollection3D.cs` L46–47

<a id="m-getenumerator-7"></a>

### `GetEnumerator`

```csharp
public new IEnumerator<T> GetEnumerator()
```

`Components/UICollection3D.cs` L34–40

<a id="m-clone-8"></a>

### `Clone`

```csharp
public new UICollection3D<T> Clone()
```

`Components/UICollection3D.cs` L42

Local names in the expression or body  
[`UICollection3D`](UICollection3D-T.md#m-uicollection3d-6)

<a id="m-native-9"></a>

### `Native`

Registers native configuration while retaining the fluent logical receiver. Keep callbacks safe to repeat.

```csharp
public new UICollection3D<T> Native(Action<ContentControl> configure, params string[] properties)
```

`Components/UICollection3D.cs` L44

<a id="m-createclone-10"></a>

### `CreateClone`

Component-specific construction step of logical cloning. Check copied values and captured references.

```csharp
protected override UIElement CreateClone()
```

`Components/UICollection3D.cs` L49–51

Local names in the expression or body  
[`UICollection3D`](UICollection3D-T.md#m-uicollection3d-6)
