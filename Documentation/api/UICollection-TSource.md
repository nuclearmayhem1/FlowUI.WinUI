# `UICollection<TSource>`

[Index](../Index.md) · [All types](../Glossary.md) · [Represent collections](../topics/collections.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Components` · class

Retains a source and presents the current solution through a private root.

## Declaration

```csharp
public abstract class UICollection<TSource> : UICollection where TSource : class
```

`Components/UICollection.Generic.cs` L10–33

**Types named in signatures**  
[`ExpressionParameters`](ExpressionParameters.md) · [`SolutionDeclaration`](SolutionDeclaration.md) · [`SolutionDeclaration<TResult>`](SolutionDeclaration-TResult.md) · [`SolutionDeclaration<TSource, TResult>`](SolutionDeclaration-TSource-TResult.md)

## Members

**Public and protected**  
[`Source`](UICollection-TSource.md#m-source-1) · [`UICollection`](UICollection-TSource.md#m-uicollection-2) · [`Clone`](UICollection-TSource.md#m-clone-3) · [`Native`](UICollection-TSource.md#m-native-4)

<a id="m-source-1"></a>

### `Source`

A replacement is validated before assignment and triggers resolution. Retain a recovery snapshot for fallible presentations.

```csharp
public new TSource Source { get; set; }
```

`Components/UICollection.Generic.cs` L13–17

<a id="m-uicollection-2"></a>

### `UICollection`

Construction options. Check the defaults and any delegation to another constructor below.

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
protected UICollection( TSource source, SolutionDeclaration? solution = null, string? name = null) : base(source, typeof(TSource), solution, name)
```

`Components/UICollection.Generic.cs` L19–24

```csharp
private protected UICollection(TSource source, SolutionDeclaration? solution, string? name, ExpressionParameters? parameters) : base(source, typeof(TSource), solution, name, parameters)
```

`Components/UICollection.Generic.cs` L26–27

<a id="m-clone-3"></a>

### `Clone`

```csharp
public new UICollection<TSource> Clone()
```

`Components/UICollection.Generic.cs` L29

Local names in the expression or body  
[`UICollection`](UICollection-TSource.md#m-uicollection-2)

<a id="m-native-4"></a>

### `Native`

Registers native configuration while retaining the fluent logical receiver. Keep callbacks safe to repeat.

```csharp
public new UICollection<TSource> Native(Action<ContentControl> configure, params string[] properties)
```

`Components/UICollection.Generic.cs` L31
