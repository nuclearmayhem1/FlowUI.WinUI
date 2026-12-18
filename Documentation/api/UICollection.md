# `UICollection`

[Index](../Index.md) · [All types](../Glossary.md) · [Represent collections](../topics/collections.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Components` · class

Retains a source and presents the current solution through a private root.

## Declaration

```csharp
public class UICollection : Component<UICollection, ContentControl>, IEnumerable
```

`Components/UICollection.cs` L15–336

**Types named in signatures**  
[`CollectionSolutionResult`](CollectionSolutionResult.md) · [`Component<TComponent, TNative>`](Component-TComponent-TNative.md) · [`ComponentContext<TNative>`](ComponentContext-TNative.md) · [`ExpressionParameters`](ExpressionParameters.md) · [`SolutionDeclaration`](SolutionDeclaration.md) · [`SolutionDeclaration<TResult>`](SolutionDeclaration-TResult.md) · [`SolutionDeclaration<TSource, TResult>`](SolutionDeclaration-TSource-TResult.md)

## Members

**Public and protected**  
[`Parameters`](UICollection.md#m-parameters-3) · [`Source`](UICollection.md#m-source-8) · [`Solution`](UICollection.md#m-solution-9) · [`UICollection`](UICollection.md#m-uicollection-10) · [`VerifyMutation`](UICollection.md#m-verifymutation-11) · [`Resolve`](UICollection.md#m-resolve-13) · [`Mutate`](UICollection.md#m-mutate-15) · [`Create`](UICollection.md#m-create-21) · [`Configure`](UICollection.md#m-configure-22) · [`GetEnumerator`](UICollection.md#m-getenumerator-23) · [`CloneSource`](UICollection.md#m-clonesource-24) · [`Clone`](UICollection.md#m-clone-25) · [`CreateClone`](UICollection.md#m-createclone-26)

**Implementation**  
[`_source`](UICollection.md#m-source-1) · [`_sourceType`](UICollection.md#m-sourcetype-2) · [`_presentation`](UICollection.md#m-presentation-4) · [`_result`](UICollection.md#m-result-5) · [`_context`](UICollection.md#m-context-6) · [`_mutating`](UICollection.md#m-mutating-7) · [`ExecuteMutation`](UICollection.md#m-executemutation-12) · [`ResolveCore`](UICollection.md#m-resolvecore-14) · [`AcceptPresentation`](UICollection.md#m-acceptpresentation-16) · [`ReleaseTemporaryPresentation`](UICollection.md#m-releasetemporarypresentation-17) · [`ReleasePresentation`](UICollection.md#m-releasepresentation-18) · [`MountPresentation`](UICollection.md#m-mountpresentation-19) · [`UnmountPresentation`](UICollection.md#m-unmountpresentation-20)

<a id="m-parameters-3"></a>

### `Parameters`

```csharp
public ExpressionParameters Parameters { get; }
```

`Components/UICollection.cs` L20

<a id="m-source-8"></a>

### `Source`

A replacement is validated before assignment and triggers resolution. Retain a recovery snapshot for fallible presentations.

```csharp
public object Source { get; set; }
```

`Components/UICollection.cs` L31–47

Local names in the expression or body  
[`_source`](UICollection.md#m-source-1) · [`_sourceType`](UICollection.md#m-sourcetype-2) · [`ExecuteMutation`](UICollection.md#m-executemutation-12) · [`ResolveCore`](UICollection.md#m-resolvecore-14)

<a id="m-solution-9"></a>

### `Solution`

Stores the explicit declaration. Call Resolve to apply it to the current source.

```csharp
public SolutionDeclaration? Solution { get; set; }
```

`Components/UICollection.cs` L51–65

Local names in the expression or body  
[`VerifyMutation`](UICollection.md#m-verifymutation-11)

<a id="m-uicollection-10"></a>

### `UICollection`

Construction options. Check the defaults and any delegation to another constructor below.

5 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public UICollection() : this(Array.Empty<object>())
```

`Components/UICollection.cs` L68

```csharp
public UICollection( object source, SolutionDeclaration? solution = null, string? name = null) : this(source, typeof(object), solution, name)
```

`Components/UICollection.cs` L70–75

```csharp
internal UICollection(object source, SolutionDeclaration? solution, string? name, ExpressionParameters? parameters) : this(source, typeof(object), solution, name, parameters)
```

`Components/UICollection.cs` L77–78

```csharp
protected UICollection( object source, Type sourceType, SolutionDeclaration? solution, string? name) : this(source, sourceType, solution, name, null)
```

`Components/UICollection.cs` L80–84

```csharp
private protected UICollection(object source, Type sourceType, SolutionDeclaration? solution, string? name, ExpressionParameters? parameters) : base(name)
```

`Components/UICollection.cs` L86–97

Local names in the expression or body  
[`_source`](UICollection.md#m-source-1) · [`_sourceType`](UICollection.md#m-sourcetype-2) · [`Parameters`](UICollection.md#m-parameters-3) · [`Resolve`](UICollection.md#m-resolve-13)

<a id="m-verifymutation-11"></a>

### `VerifyMutation`

```csharp
protected void VerifyMutation()
```

`Components/UICollection.cs` L100–111

Direct throws in source include `LogicalContractException`.

Local names in the expression or body  
[`_mutating`](UICollection.md#m-mutating-7)

<a id="m-resolve-13"></a>

### `Resolve`

Refresh after changes outside the wrapper. The previous private presentation can be released before the next solution finishes.

```csharp
public void Resolve()
```

`Components/UICollection.cs` L129

Local names in the expression or body  
[`ExecuteMutation`](UICollection.md#m-executemutation-12) · [`ResolveCore`](UICollection.md#m-resolvecore-14)

<a id="m-mutate-15"></a>

### `Mutate`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
protected void Mutate(Action mutation)
```

`Components/UICollection.cs` L167–177

Local names in the expression or body  
[`ExecuteMutation`](UICollection.md#m-executemutation-12) · [`ResolveCore`](UICollection.md#m-resolvecore-14)

```csharp
protected bool Mutate(Func<bool> mutation)
```

`Components/UICollection.cs` L179–194

Local names in the expression or body  
[`ExecuteMutation`](UICollection.md#m-executemutation-12) · [`ResolveCore`](UICollection.md#m-resolvecore-14)

<a id="m-create-21"></a>

### `Create`

Creates or supplies the native representation for this mount.

```csharp
protected override ContentControl Create()
```

`Components/UICollection.cs` L291–298

<a id="m-configure-22"></a>

### `Configure`

Component configuration hook. Runs before the connection phase for this native mount.

```csharp
protected override void Configure( ComponentContext<ContentControl> context)
```

`Components/UICollection.cs` L300–314

Local names in the expression or body  
[`_context`](UICollection.md#m-context-6) · [`MountPresentation`](UICollection.md#m-mountpresentation-19)

<a id="m-getenumerator-23"></a>

### `GetEnumerator`

```csharp
public IEnumerator GetEnumerator()
```

`Components/UICollection.cs` L316–321

Local names in the expression or body  
[`_source`](UICollection.md#m-source-1)

<a id="m-clonesource-24"></a>

### `CloneSource`

```csharp
protected object CloneSource()
```

`Components/UICollection.cs` L323–329

Local names in the expression or body  
[`_source`](UICollection.md#m-source-1) · [`_sourceType`](UICollection.md#m-sourcetype-2) · [`Clone`](UICollection.md#m-clone-25)

<a id="m-clone-25"></a>

### `Clone`

```csharp
public UICollection Clone()
```

`Components/UICollection.cs` L331

Local names in the expression or body  
[`UICollection`](UICollection.md#m-uicollection-10)

<a id="m-createclone-26"></a>

### `CreateClone`

Component-specific construction step of logical cloning. Check copied values and captured references.

```csharp
protected override FlowElement CreateClone()
```

`Components/UICollection.cs` L333–335

Local names in the expression or body  
[`Parameters`](UICollection.md#m-parameters-3) · [`Solution`](UICollection.md#m-solution-9) · [`UICollection`](UICollection.md#m-uicollection-10) · [`CloneSource`](UICollection.md#m-clonesource-24)

<a id="m-source-1"></a>

### `_source`

```csharp
private object _source
```

`Components/UICollection.cs` L18

<a id="m-sourcetype-2"></a>

### `_sourceType`

```csharp
private readonly Type _sourceType
```

`Components/UICollection.cs` L19

<a id="m-presentation-4"></a>

### `_presentation`

```csharp
private FlowElement? _presentation
```

`Components/UICollection.cs` L23

<a id="m-result-5"></a>

### `_result`

```csharp
private CollectionSolutionResult? _result
```

`Components/UICollection.cs` L24

<a id="m-context-6"></a>

### `_context`

```csharp
private ComponentContext<ContentControl>? _context
```

`Components/UICollection.cs` L26

<a id="m-mutating-7"></a>

### `_mutating`

```csharp
private bool _mutating
```

`Components/UICollection.cs` L28

<a id="m-executemutation-12"></a>

### `ExecuteMutation`

```csharp
private void ExecuteMutation(Action operation)
```

`Components/UICollection.cs` L113–127

Local names in the expression or body  
[`_mutating`](UICollection.md#m-mutating-7) · [`VerifyMutation`](UICollection.md#m-verifymutation-11)

<a id="m-resolvecore-14"></a>

### `ResolveCore`

```csharp
private void ResolveCore()
```

`Components/UICollection.cs` L132–164

Local names in the expression or body  
[`_source`](UICollection.md#m-source-1) · [`_sourceType`](UICollection.md#m-sourcetype-2) · [`Parameters`](UICollection.md#m-parameters-3) · [`_presentation`](UICollection.md#m-presentation-4) · [`_result`](UICollection.md#m-result-5) · [`Resolve`](UICollection.md#m-resolve-13) · [`AcceptPresentation`](UICollection.md#m-acceptpresentation-16) · [`ReleasePresentation`](UICollection.md#m-releasepresentation-18) · [`MountPresentation`](UICollection.md#m-mountpresentation-19)

<a id="m-acceptpresentation-16"></a>

### `AcceptPresentation`

```csharp
private void AcceptPresentation( CollectionSolutionResult result)
```

`Components/UICollection.cs` L198–225

Direct throws in source include `AggregateException`.

Local names in the expression or body  
[`_presentation`](UICollection.md#m-presentation-4) · [`_result`](UICollection.md#m-result-5) · [`ReleasePresentation`](UICollection.md#m-releasepresentation-18)

<a id="m-releasetemporarypresentation-17"></a>

### `ReleaseTemporaryPresentation`

```csharp
internal void ReleaseTemporaryPresentation()
```

`Components/UICollection.cs` L229

Local names in the expression or body  
[`ExecuteMutation`](UICollection.md#m-executemutation-12) · [`ReleasePresentation`](UICollection.md#m-releasepresentation-18)

<a id="m-releasepresentation-18"></a>

### `ReleasePresentation`

```csharp
private void ReleasePresentation()
```

`Components/UICollection.cs` L231–248

Local names in the expression or body  
[`_presentation`](UICollection.md#m-presentation-4) · [`_result`](UICollection.md#m-result-5) · [`UnmountPresentation`](UICollection.md#m-unmountpresentation-20)

<a id="m-mountpresentation-19"></a>

### `MountPresentation`

```csharp
private void MountPresentation()
```

`Components/UICollection.cs` L251–268

Local names in the expression or body  
[`_presentation`](UICollection.md#m-presentation-4) · [`_context`](UICollection.md#m-context-6)

<a id="m-unmountpresentation-20"></a>

### `UnmountPresentation`

```csharp
private void UnmountPresentation()
```

`Components/UICollection.cs` L271–288

Local names in the expression or body  
[`_presentation`](UICollection.md#m-presentation-4) · [`_context`](UICollection.md#m-context-6)
