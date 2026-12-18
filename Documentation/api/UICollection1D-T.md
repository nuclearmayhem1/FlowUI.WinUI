# `UICollection1D<T>`

[Index](../Index.md) · [All types](../Glossary.md) · [Represent collections](../topics/collections.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Components` · class

Fixed-length vector with write-through indexed replacement.

## Declaration

```csharp
public class UICollection1D<T> : UICollection<T[]>, IEnumerable<T>
```

`Components/UICollection1D.cs` L11–44

**Types named in signatures**  
[`ExpressionParameters`](ExpressionParameters.md) · [`SolutionDeclaration`](SolutionDeclaration.md) · [`SolutionDeclaration<TResult>`](SolutionDeclaration-TResult.md) · [`SolutionDeclaration<TSource, TResult>`](SolutionDeclaration-TSource-TResult.md) · [`UICollection`](UICollection.md) · [`UICollection<TSource>`](UICollection-TSource.md) · [`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`Count`](UICollection1D-T.md#m-count-1) · [`this[]`](UICollection1D-T.md#m-this-2) · [`UICollection1D`](UICollection1D-T.md#m-uicollection1d-3) · [`GetEnumerator`](UICollection1D-T.md#m-getenumerator-4) · [`Clone`](UICollection1D-T.md#m-clone-5) · [`Native`](UICollection1D-T.md#m-native-6) · [`CreateClone`](UICollection1D-T.md#m-createclone-7)

<a id="m-count-1"></a>

### `Count`

```csharp
public int Count { get; }
```

`Components/UICollection1D.cs` L14

Expression  `Source.Length`

<a id="m-this-2"></a>

### `this[]`

Indexed access. The declaration gives the index order and the available accessors.

```csharp
public T this[int index] { get; set; }
```

`Components/UICollection1D.cs` L16–20

<a id="m-uicollection1d-3"></a>

### `UICollection1D`

Construction options. Check the defaults and any delegation to another constructor below.

3 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public UICollection1D() : this(Array.Empty<T>())
```

`Components/UICollection1D.cs` L22

```csharp
public UICollection1D( T[] source, SolutionDeclaration? solution = null, string? name = null) : base(source, solution, name)
```

`Components/UICollection1D.cs` L24–29

```csharp
internal UICollection1D(T[] source, SolutionDeclaration? solution, string? name, ExpressionParameters? parameters) : base(source, solution, name, parameters)
```

`Components/UICollection1D.cs` L38–39

<a id="m-getenumerator-4"></a>

### `GetEnumerator`

```csharp
public new IEnumerator<T> GetEnumerator()
```

`Components/UICollection1D.cs` L31–32

<a id="m-clone-5"></a>

### `Clone`

```csharp
public new UICollection1D<T> Clone()
```

`Components/UICollection1D.cs` L34

Local names in the expression or body  
[`UICollection1D`](UICollection1D-T.md#m-uicollection1d-3)

<a id="m-native-6"></a>

### `Native`

Registers native configuration while retaining the fluent logical receiver. Keep callbacks safe to repeat.

```csharp
public new UICollection1D<T> Native(Action<ContentControl> configure, params string[] properties)
```

`Components/UICollection1D.cs` L36

<a id="m-createclone-7"></a>

### `CreateClone`

Component-specific construction step of logical cloning. Check copied values and captured references.

```csharp
protected override UIElement CreateClone()
```

`Components/UICollection1D.cs` L41–43

Local names in the expression or body  
[`UICollection1D`](UICollection1D-T.md#m-uicollection1d-3)
