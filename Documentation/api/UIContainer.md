# `UIContainer`

[Index](../Index.md) · [All types](../Glossary.md) · [Compose, name and replace](../topics/composition.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Ordered logical parent with named slots, composition overloads and a participation constraint.

## Declaration

```csharp
public partial class UIContainer
```

```csharp
public partial class UIContainer : UIElement, IEnumerable<UIElement>
```

`Core/Elements/UIContainer.Composition.cs` L7–47  
`Core/Elements/UIContainer.Overloads.cs` L10–110  
`Core/Elements/UIContainer.cs` L14–211

**Types named in signatures**  
[`CompositionResult`](CompositionResult.md) · [`ExplicitExpression<TSource, TResult>`](ExplicitExpression-TSource-TResult.md) · [`ExplicitExpression<TSource>`](ExplicitExpression-TSource.md) · [`UICollection1D<T>`](UICollection1D-T.md) · [`UICollection2D<T>`](UICollection2D-T.md) · [`UICollection3D<T>`](UICollection3D-T.md) · [`UICollectionEnumerable<T>`](UICollectionEnumerable-T.md) · [`UICollectionList<T>`](UICollectionList-T.md) · [`UICollectionReadOnlyList<T>`](UICollectionReadOnlyList-T.md) · [`UIElement`](UIElement.md) · [`UIElementCollection`](UIElementCollection.md) · [`UIIndicator`](UIIndicator.md) · [`UIText`](UIText.md)

## Members

**Public and protected**  
[`Add`](UIContainer.md#m-add-4) · [`Insert`](UIContainer.md#m-insert-5) · [`Children`](UIContainer.md#m-children-6) · [`Remove`](UIContainer.md#m-remove-7) · [`Clear`](UIContainer.md#m-clear-8) · [`GetEnumerator`](UIContainer.md#m-getenumerator-9) · [`this[]`](UIContainer.md#m-this-10) · [`Get`](UIContainer.md#m-get-11) · [`UIContainer`](UIContainer.md#m-uicontainer-12) · [`ValidateChild`](UIContainer.md#m-validatechild-13) · [`ValidateDirectChildMutation`](UIContainer.md#m-validatedirectchildmutation-14) · [`ValidateCompositionDestination`](UIContainer.md#m-validatecompositiondestination-15) · [`HandleNamedAssignment`](UIContainer.md#m-handlenamedassignment-16) · [`HandleChildInsertion`](UIContainer.md#m-handlechildinsertion-17) · [`HandleChildReplacement`](UIContainer.md#m-handlechildreplacement-18) · [`HandleChildRemoval`](UIContainer.md#m-handlechildremoval-19) · [`HandleChildClear`](UIContainer.md#m-handlechildclear-20) · [`HandleChildMove`](UIContainer.md#m-handlechildmove-21) · [`ReconcileChildren`](UIContainer.md#m-reconcilechildren-22) · [`ValidateChildOwnership`](UIContainer.md#m-validatechildownership-23) · [`CreateClone`](UIContainer.md#m-createclone-24) · [`CloneCompositionTo`](UIContainer.md#m-clonecompositionto-25) · [`TryGetMember`](UIContainer.md#m-trygetmember-26) · [`TrySetMember`](UIContainer.md#m-trysetmember-27) · [`TryInvokeMember`](UIContainer.md#m-tryinvokemember-28) · [`Constraint`](UIContainer.md#m-constraint-30) · [`EvaluateConstraint`](UIContainer.md#m-evaluateconstraint-31)

**Implementation**  
[`Compose`](UIContainer.md#m-compose-1) · [`SetNamed`](UIContainer.md#m-setnamed-2) · [`TypedResult`](UIContainer.md#m-typedresult-3) · [`_constraint`](UIContainer.md#m-constraint-29)

<a id="m-add-4"></a>

### `Add`

The overload determines the return type. A logical child enters by identity. A scalar can generate a component. A typed failure can return null even when an error row exists.

49 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
[OverloadResolutionPriority(7)] public T? Add<T>(T? source) where T : UIElement
```

`Core/Elements/UIContainer.Overloads.cs` L12

```csharp
[OverloadResolutionPriority(6)] public UIElement? Add(UIElement? source)
```

`Core/Elements/UIContainer.Overloads.cs` L13

```csharp
[OverloadResolutionPriority(0)] public UIElement? Add(object? source)
```

`Core/Elements/UIContainer.Overloads.cs` L14

```csharp
[OverloadResolutionPriority(5)] public UIIndicator? Add(bool source)
```

`Core/Elements/UIContainer.Overloads.cs` L15

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(string? source)
```

`Core/Elements/UIContainer.Overloads.cs` L16

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(char source)
```

`Core/Elements/UIContainer.Overloads.cs` L17

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(byte source)
```

`Core/Elements/UIContainer.Overloads.cs` L18

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(sbyte source)
```

`Core/Elements/UIContainer.Overloads.cs` L19

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(short source)
```

`Core/Elements/UIContainer.Overloads.cs` L20

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(ushort source)
```

`Core/Elements/UIContainer.Overloads.cs` L21

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(int source)
```

`Core/Elements/UIContainer.Overloads.cs` L22

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(uint source)
```

`Core/Elements/UIContainer.Overloads.cs` L23

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(long source)
```

`Core/Elements/UIContainer.Overloads.cs` L24

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(ulong source)
```

`Core/Elements/UIContainer.Overloads.cs` L25

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(nint source)
```

`Core/Elements/UIContainer.Overloads.cs` L26

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(nuint source)
```

`Core/Elements/UIContainer.Overloads.cs` L27

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(Half source)
```

`Core/Elements/UIContainer.Overloads.cs` L28

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(float source)
```

`Core/Elements/UIContainer.Overloads.cs` L29

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(double source)
```

`Core/Elements/UIContainer.Overloads.cs` L30

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(decimal source)
```

`Core/Elements/UIContainer.Overloads.cs` L31

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(Int128 source)
```

`Core/Elements/UIContainer.Overloads.cs` L32

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(UInt128 source)
```

`Core/Elements/UIContainer.Overloads.cs` L33

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(BigInteger source)
```

`Core/Elements/UIContainer.Overloads.cs` L34

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(DateTime source)
```

`Core/Elements/UIContainer.Overloads.cs` L35

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(DateTimeOffset source)
```

`Core/Elements/UIContainer.Overloads.cs` L36

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(DateOnly source)
```

`Core/Elements/UIContainer.Overloads.cs` L37

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(TimeOnly source)
```

`Core/Elements/UIContainer.Overloads.cs` L38

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(TimeSpan source)
```

`Core/Elements/UIContainer.Overloads.cs` L39

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(Guid source)
```

`Core/Elements/UIContainer.Overloads.cs` L40

```csharp
[OverloadResolutionPriority(4)] public UICollection1D<T> Add<T>(T[] source)
```

`Core/Elements/UIContainer.Overloads.cs` L41

```csharp
[OverloadResolutionPriority(8)] public UICollection1D<T> Add<T>(ExplicitExpression<T[]> source)
```

`Core/Elements/UIContainer.Overloads.cs` L42

```csharp
[OverloadResolutionPriority(8)] public UICollection1D<T> Add<T,R>(ExplicitExpression<T[],R> source) where R : UIElement
```

`Core/Elements/UIContainer.Overloads.cs` L43

```csharp
[OverloadResolutionPriority(4)] public UICollection2D<T> Add<T>(T[,] source)
```

`Core/Elements/UIContainer.Overloads.cs` L44

```csharp
[OverloadResolutionPriority(4)] public UICollection3D<T> Add<T>(T[,,] source)
```

`Core/Elements/UIContainer.Overloads.cs` L45

```csharp
[OverloadResolutionPriority(8)] public UICollection2D<T> Add<T>(ExplicitExpression<T[,]> source)
```

`Core/Elements/UIContainer.Overloads.cs` L46

```csharp
[OverloadResolutionPriority(8)] public UICollection3D<T> Add<T>(ExplicitExpression<T[,,]> source)
```

`Core/Elements/UIContainer.Overloads.cs` L47

```csharp
[OverloadResolutionPriority(8)] public UICollection2D<T> Add<T,R>(ExplicitExpression<T[,],R> source) where R : UIElement
```

`Core/Elements/UIContainer.Overloads.cs` L48

```csharp
[OverloadResolutionPriority(8)] public UICollection3D<T> Add<T,R>(ExplicitExpression<T[,,],R> source) where R : UIElement
```

`Core/Elements/UIContainer.Overloads.cs` L49

```csharp
[OverloadResolutionPriority(3)] public UICollectionList<T> Add<T>(IList<T> source)
```

`Core/Elements/UIContainer.Overloads.cs` L50

```csharp
[OverloadResolutionPriority(8)] public UICollectionList<T> Add<T>(ExplicitExpression<IList<T>> source)
```

`Core/Elements/UIContainer.Overloads.cs` L51

```csharp
[OverloadResolutionPriority(8)] public UICollectionList<T> Add<T,R>(ExplicitExpression<IList<T>,R> source) where R : UIElement
```

`Core/Elements/UIContainer.Overloads.cs` L52

```csharp
[OverloadResolutionPriority(2)] public UICollectionReadOnlyList<T> Add<T>(IReadOnlyList<T> source)
```

`Core/Elements/UIContainer.Overloads.cs` L53

```csharp
[OverloadResolutionPriority(8)] public UICollectionReadOnlyList<T> Add<T>(ExplicitExpression<IReadOnlyList<T>> source)
```

`Core/Elements/UIContainer.Overloads.cs` L54

```csharp
[OverloadResolutionPriority(8)] public UICollectionReadOnlyList<T> Add<T,R>(ExplicitExpression<IReadOnlyList<T>,R> source) where R : UIElement
```

`Core/Elements/UIContainer.Overloads.cs` L55

```csharp
[OverloadResolutionPriority(1)] public UICollectionEnumerable<T> Add<T>(IEnumerable<T> source)
```

`Core/Elements/UIContainer.Overloads.cs` L56

```csharp
[OverloadResolutionPriority(8)] public UICollectionEnumerable<T> Add<T>(ExplicitExpression<IEnumerable<T>> source)
```

`Core/Elements/UIContainer.Overloads.cs` L57

```csharp
[OverloadResolutionPriority(8)] public UICollectionEnumerable<T> Add<T,R>(ExplicitExpression<IEnumerable<T>,R> source) where R : UIElement
```

`Core/Elements/UIContainer.Overloads.cs` L58

```csharp
[OverloadResolutionPriority(8)] public UIElement? Add<S>(ExplicitExpression<S> source)
```

`Core/Elements/UIContainer.Overloads.cs` L59

```csharp
[OverloadResolutionPriority(8)] public R? Add<S,R>(ExplicitExpression<S,R> source) where R : UIElement
```

`Core/Elements/UIContainer.Overloads.cs` L60

<a id="m-insert-5"></a>

### `Insert`

Uses a logical child index before eligibility filtering. It shares the resolver and ownership checks with Add.

49 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
[OverloadResolutionPriority(7)] public T? Insert<T>(int index, T? source) where T : UIElement
```

`Core/Elements/UIContainer.Overloads.cs` L61

```csharp
[OverloadResolutionPriority(6)] public UIElement? Insert(int index, UIElement? source)
```

`Core/Elements/UIContainer.Overloads.cs` L62

```csharp
[OverloadResolutionPriority(0)] public UIElement? Insert(int index, object? source)
```

`Core/Elements/UIContainer.Overloads.cs` L63

```csharp
[OverloadResolutionPriority(5)] public UIIndicator? Insert(int index, bool source)
```

`Core/Elements/UIContainer.Overloads.cs` L64

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, string? source)
```

`Core/Elements/UIContainer.Overloads.cs` L65

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, char source)
```

`Core/Elements/UIContainer.Overloads.cs` L66

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, byte source)
```

`Core/Elements/UIContainer.Overloads.cs` L67

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, sbyte source)
```

`Core/Elements/UIContainer.Overloads.cs` L68

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, short source)
```

`Core/Elements/UIContainer.Overloads.cs` L69

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, ushort source)
```

`Core/Elements/UIContainer.Overloads.cs` L70

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, int source)
```

`Core/Elements/UIContainer.Overloads.cs` L71

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, uint source)
```

`Core/Elements/UIContainer.Overloads.cs` L72

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, long source)
```

`Core/Elements/UIContainer.Overloads.cs` L73

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, ulong source)
```

`Core/Elements/UIContainer.Overloads.cs` L74

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, nint source)
```

`Core/Elements/UIContainer.Overloads.cs` L75

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, nuint source)
```

`Core/Elements/UIContainer.Overloads.cs` L76

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, Half source)
```

`Core/Elements/UIContainer.Overloads.cs` L77

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, float source)
```

`Core/Elements/UIContainer.Overloads.cs` L78

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, double source)
```

`Core/Elements/UIContainer.Overloads.cs` L79

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, decimal source)
```

`Core/Elements/UIContainer.Overloads.cs` L80

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, Int128 source)
```

`Core/Elements/UIContainer.Overloads.cs` L81

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, UInt128 source)
```

`Core/Elements/UIContainer.Overloads.cs` L82

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, BigInteger source)
```

`Core/Elements/UIContainer.Overloads.cs` L83

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, DateTime source)
```

`Core/Elements/UIContainer.Overloads.cs` L84

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, DateTimeOffset source)
```

`Core/Elements/UIContainer.Overloads.cs` L85

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, DateOnly source)
```

`Core/Elements/UIContainer.Overloads.cs` L86

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, TimeOnly source)
```

`Core/Elements/UIContainer.Overloads.cs` L87

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, TimeSpan source)
```

`Core/Elements/UIContainer.Overloads.cs` L88

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, Guid source)
```

`Core/Elements/UIContainer.Overloads.cs` L89

```csharp
[OverloadResolutionPriority(4)] public UICollection1D<T> Insert<T>(int index, T[] source)
```

`Core/Elements/UIContainer.Overloads.cs` L90

```csharp
[OverloadResolutionPriority(8)] public UICollection1D<T> Insert<T>(int index, ExplicitExpression<T[]> source)
```

`Core/Elements/UIContainer.Overloads.cs` L91

```csharp
[OverloadResolutionPriority(8)] public UICollection1D<T> Insert<T,R>(int index, ExplicitExpression<T[],R> source) where R : UIElement
```

`Core/Elements/UIContainer.Overloads.cs` L92

```csharp
[OverloadResolutionPriority(4)] public UICollection2D<T> Insert<T>(int index, T[,] source)
```

`Core/Elements/UIContainer.Overloads.cs` L93

```csharp
[OverloadResolutionPriority(4)] public UICollection3D<T> Insert<T>(int index, T[,,] source)
```

`Core/Elements/UIContainer.Overloads.cs` L94

```csharp
[OverloadResolutionPriority(8)] public UICollection2D<T> Insert<T>(int index, ExplicitExpression<T[,]> source)
```

`Core/Elements/UIContainer.Overloads.cs` L95

```csharp
[OverloadResolutionPriority(8)] public UICollection3D<T> Insert<T>(int index, ExplicitExpression<T[,,]> source)
```

`Core/Elements/UIContainer.Overloads.cs` L96

```csharp
[OverloadResolutionPriority(8)] public UICollection2D<T> Insert<T,R>(int index, ExplicitExpression<T[,],R> source) where R : UIElement
```

`Core/Elements/UIContainer.Overloads.cs` L97

```csharp
[OverloadResolutionPriority(8)] public UICollection3D<T> Insert<T,R>(int index, ExplicitExpression<T[,,],R> source) where R : UIElement
```

`Core/Elements/UIContainer.Overloads.cs` L98

```csharp
[OverloadResolutionPriority(3)] public UICollectionList<T> Insert<T>(int index, IList<T> source)
```

`Core/Elements/UIContainer.Overloads.cs` L99

```csharp
[OverloadResolutionPriority(8)] public UICollectionList<T> Insert<T>(int index, ExplicitExpression<IList<T>> source)
```

`Core/Elements/UIContainer.Overloads.cs` L100

```csharp
[OverloadResolutionPriority(8)] public UICollectionList<T> Insert<T,R>(int index, ExplicitExpression<IList<T>,R> source) where R : UIElement
```

`Core/Elements/UIContainer.Overloads.cs` L101

```csharp
[OverloadResolutionPriority(2)] public UICollectionReadOnlyList<T> Insert<T>(int index, IReadOnlyList<T> source)
```

`Core/Elements/UIContainer.Overloads.cs` L102

```csharp
[OverloadResolutionPriority(8)] public UICollectionReadOnlyList<T> Insert<T>(int index, ExplicitExpression<IReadOnlyList<T>> source)
```

`Core/Elements/UIContainer.Overloads.cs` L103

```csharp
[OverloadResolutionPriority(8)] public UICollectionReadOnlyList<T> Insert<T,R>(int index, ExplicitExpression<IReadOnlyList<T>,R> source) where R : UIElement
```

`Core/Elements/UIContainer.Overloads.cs` L104

```csharp
[OverloadResolutionPriority(1)] public UICollectionEnumerable<T> Insert<T>(int index, IEnumerable<T> source)
```

`Core/Elements/UIContainer.Overloads.cs` L105

```csharp
[OverloadResolutionPriority(8)] public UICollectionEnumerable<T> Insert<T>(int index, ExplicitExpression<IEnumerable<T>> source)
```

`Core/Elements/UIContainer.Overloads.cs` L106

```csharp
[OverloadResolutionPriority(8)] public UICollectionEnumerable<T> Insert<T,R>(int index, ExplicitExpression<IEnumerable<T>,R> source) where R : UIElement
```

`Core/Elements/UIContainer.Overloads.cs` L107

```csharp
[OverloadResolutionPriority(8)] public UIElement? Insert<S>(int index, ExplicitExpression<S> source)
```

`Core/Elements/UIContainer.Overloads.cs` L108

```csharp
[OverloadResolutionPriority(8)] public R? Insert<S,R>(int index, ExplicitExpression<S,R> source) where R : UIElement
```

`Core/Elements/UIContainer.Overloads.cs` L109

<a id="m-children-6"></a>

### `Children`

Logical order includes currently ineligible children. Mutations pass through ownership checks and can be constrained by the container.

```csharp
public UIElementCollection Children { get; }
```

`Core/Elements/UIContainer.cs` L16

<a id="m-remove-7"></a>

### `Remove`

```csharp
public virtual bool Remove(UIElement element)
```

`Core/Elements/UIContainer.cs` L18

Local names in the expression or body  
[`Children`](UIContainer.md#m-children-6)

<a id="m-clear-8"></a>

### `Clear`

```csharp
public virtual void Clear()
```

`Core/Elements/UIContainer.cs` L19

Local names in the expression or body  
[`Children`](UIContainer.md#m-children-6)

<a id="m-getenumerator-9"></a>

### `GetEnumerator`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public IEnumerator<UIElement> GetEnumerator()
```

`Core/Elements/UIContainer.cs` L21

Local names in the expression or body  
[`Children`](UIContainer.md#m-children-6)

```csharp
IEnumerator IEnumerable.GetEnumerator()
```

`Core/Elements/UIContainer.cs` L22

<a id="m-this-10"></a>

### `this[]`

Assign to a string key to compose or replace a named slot. Avoid retaining callbacks to a replaced object.

```csharp
public dynamic? this[string name] { get; set; }
```

`Core/Elements/UIContainer.cs` L24–28

Local names in the expression or body  
[`SetNamed`](UIContainer.md#m-setnamed-2) · [`Get`](UIContainer.md#m-get-11)

<a id="m-get-11"></a>

### `Get`

Retrieve a direct slot. Check for null and test the runtime type before updating it.

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public UIElement? Get(string name)
```

`Core/Elements/UIContainer.cs` L30–34

Local names in the expression or body  
[`Children`](UIContainer.md#m-children-6)

```csharp
public T? Get<T>(string name) where T : UIElement
```

`Core/Elements/UIContainer.cs` L36

<a id="m-uicontainer-12"></a>

### `UIContainer`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public UIContainer(string? name = null) : base(name)
```

`Core/Elements/UIContainer.cs` L38–41

Local names in the expression or body  
[`Children`](UIContainer.md#m-children-6)

<a id="m-validatechild-13"></a>

### `ValidateChild`

Validates whether a child may be inserted into this container.

```csharp
protected internal virtual void ValidateChild( UIElement child, UIElement? replacing = null)
```

`Core/Elements/UIContainer.cs` L50–53

<a id="m-validatedirectchildmutation-14"></a>

### `ValidateDirectChildMutation`

```csharp
protected internal virtual void ValidateDirectChildMutation()
```

`Core/Elements/UIContainer.cs` L55

<a id="m-validatecompositiondestination-15"></a>

### `ValidateCompositionDestination`

```csharp
protected internal virtual void ValidateCompositionDestination(string? name)
```

`Core/Elements/UIContainer.cs` L57

<a id="m-handlenamedassignment-16"></a>

### `HandleNamedAssignment`

```csharp
protected internal virtual bool HandleNamedAssignment( string name, UIElement element, Action? committed = null)
```

`Core/Elements/UIContainer.cs` L59–60

<a id="m-handlechildinsertion-17"></a>

### `HandleChildInsertion`

```csharp
protected internal virtual bool HandleChildInsertion( int index, UIElement element, Action? committed = null)
```

`Core/Elements/UIContainer.cs` L62–63

<a id="m-handlechildreplacement-18"></a>

### `HandleChildReplacement`

```csharp
protected internal virtual bool HandleChildReplacement( int index, UIElement element)
```

`Core/Elements/UIContainer.cs` L65–66

<a id="m-handlechildremoval-19"></a>

### `HandleChildRemoval`

```csharp
protected internal virtual bool HandleChildRemoval( int index)
```

`Core/Elements/UIContainer.cs` L68–69

<a id="m-handlechildclear-20"></a>

### `HandleChildClear`

```csharp
protected internal virtual bool HandleChildClear()
```

`Core/Elements/UIContainer.cs` L71

<a id="m-handlechildmove-21"></a>

### `HandleChildMove`

```csharp
protected internal virtual bool HandleChildMove( int oldIndex, int newIndex)
```

`Core/Elements/UIContainer.cs` L73–74

<a id="m-reconcilechildren-22"></a>

### `ReconcileChildren`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

Atomically reconciles logical children with component-specific structure.

```csharp
protected void ReconcileChildren( IReadOnlyList<UIElement> children, Action apply, Action rollback, Action commit, UIElement? namedElement = null, string? assignedName = null, Action? committed = null)
```

`Core/Elements/UIContainer.cs` L89–107

```csharp
internal void ReconcileChildren( IReadOnlyList<UIElement> children, Action apply, Action rollback, Action commit, UIElement? namedElement, string? assignedName, Action? committed, UIElement? authority)
```

`Core/Elements/UIContainer.cs` L109–128

Local names in the expression or body  
[`Children`](UIContainer.md#m-children-6)

<a id="m-validatechildownership-23"></a>

### `ValidateChildOwnership`

```csharp
protected void ValidateChildOwnership(UIElement element)
```

`Core/Elements/UIContainer.cs` L130–131

Local names in the expression or body  
[`Children`](UIContainer.md#m-children-6)

<a id="m-createclone-24"></a>

### `CreateClone`

Component-specific construction step of logical cloning. Check copied values and captured references.

```csharp
protected override UIElement CreateClone()
```

`Core/Elements/UIContainer.cs` L133–134

Local names in the expression or body  
[`UIContainer`](UIContainer.md#m-uicontainer-12)

<a id="m-clonecompositionto-25"></a>

### `CloneCompositionTo`

```csharp
protected internal virtual void CloneCompositionTo(UIContainer destination)
```

`Core/Elements/UIContainer.cs` L136–142

Local names in the expression or body  
[`Add`](UIContainer.md#m-add-4) · [`Children`](UIContainer.md#m-children-6) · [`_constraint`](UIContainer.md#m-constraint-29)

<a id="m-trygetmember-26"></a>

### `TryGetMember`

```csharp
public override bool TryGetMember(GetMemberBinder binder, out object? result)
```

`Core/Elements/UIContainer.cs` L144–148

Local names in the expression or body  
[`Get`](UIContainer.md#m-get-11)

<a id="m-trysetmember-27"></a>

### `TrySetMember`

```csharp
public override bool TrySetMember(SetMemberBinder binder, object? value)
```

`Core/Elements/UIContainer.cs` L150–154

Local names in the expression or body  
[`SetNamed`](UIContainer.md#m-setnamed-2)

<a id="m-tryinvokemember-28"></a>

### `TryInvokeMember`

```csharp
public override bool TryInvokeMember(InvokeMemberBinder binder, object?[]? args, out object? result)
```

`Core/Elements/UIContainer.cs` L156–172

Local names in the expression or body  
[`Compose`](UIContainer.md#m-compose-1) · [`Add`](UIContainer.md#m-add-4) · [`Insert`](UIContainer.md#m-insert-5)

<a id="m-constraint-30"></a>

### `Constraint`

The callback receives direct children, eligible count and total count. Use Require overloads to compose conditions.

Determines container eligibility using its logical children, eligible child count and total child count. A null constraint defaults to true.

```csharp
public Func<IReadOnlyList<UIElement>, int, int, bool>? Constraint { get; set; }
```

`Core/Elements/UIContainer.cs` L187–206

Local names in the expression or body  
[`_constraint`](UIContainer.md#m-constraint-29)

<a id="m-evaluateconstraint-31"></a>

### `EvaluateConstraint`

```csharp
public bool EvaluateConstraint(int eligible, int total)
```

`Core/Elements/UIContainer.cs` L208–209

Local names in the expression or body  
[`Children`](UIContainer.md#m-children-6) · [`Constraint`](UIContainer.md#m-constraint-30)

<a id="m-compose-1"></a>

### `Compose`

```csharp
internal CompositionResult Compose(Func<CompositionResult> resolve, int? index = null, string? name = null, Type? expectedType = null)
```

`Core/Elements/UIContainer.Composition.cs` L9–37

Direct throws in source include `LogicalContractException`, `AggregateException`.

Local names in the expression or body  
[`Children`](UIContainer.md#m-children-6)

<a id="m-setnamed-2"></a>

### `SetNamed`

```csharp
internal UIElement? SetNamed(string name, object? source, Type? declaredType = null)
```

`Core/Elements/UIContainer.Composition.cs` L39–43

Local names in the expression or body  
[`Compose`](UIContainer.md#m-compose-1)

<a id="m-typedresult-3"></a>

### `TypedResult`

```csharp
internal static T? TypedResult<T>(CompositionResult result) where T : UIElement
```

`Core/Elements/UIContainer.Composition.cs` L45–46

<a id="m-constraint-29"></a>

### `_constraint`

```csharp
private Func<IReadOnlyList<UIElement>, int, int, bool>? _constraint
```

`Core/Elements/UIContainer.cs` L174
