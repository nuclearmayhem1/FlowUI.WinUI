# `UIElement.TagCollection`

[Index](../Index.md) · [All types](../Glossary.md) · [Compose, name and replace](../topics/composition.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core` · class

Nested class used by `UIElement`. Base logical identity with ownership, naming, properties, eligibility, bounds and rendering declarations.

Containing type [`UIElement`](UIElement.md)

## Declaration

```csharp
private sealed class TagCollection : IReadOnlyCollection<string>
```

`Core/Elements/UIElement.cs` L105–118

## Members

**Implementation**  
[`_owner`](UIElement-TagCollection.md#m-owner-1) · [`TagCollection`](UIElement-TagCollection.md#m-tagcollection-2) · [`Count`](UIElement-TagCollection.md#m-count-3) · [`GetEnumerator`](UIElement-TagCollection.md#m-getenumerator-4)

<a id="m-owner-1"></a>

### `_owner`

```csharp
private readonly UIElement _owner
```

`Core/Elements/UIElement.cs` L107

<a id="m-tagcollection-2"></a>

### `TagCollection`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public TagCollection(UIElement owner)
```

`Core/Elements/UIElement.cs` L109

Local names in the expression or body  
[`_owner`](UIElement-TagCollection.md#m-owner-1)

<a id="m-count-3"></a>

### `Count`

```csharp
public int Count { get; }
```

`Core/Elements/UIElement.cs` L111

Local names in the expression or body  
[`_owner`](UIElement-TagCollection.md#m-owner-1)

Expression  `_owner._tags?.Count ?? 0`

<a id="m-getenumerator-4"></a>

### `GetEnumerator`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public IEnumerator<string> GetEnumerator()
```

`Core/Elements/UIElement.cs` L113–115

Local names in the expression or body  
[`_owner`](UIElement-TagCollection.md#m-owner-1)

```csharp
IEnumerator IEnumerable.GetEnumerator()
```

`Core/Elements/UIElement.cs` L117
