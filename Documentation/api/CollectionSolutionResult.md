# `CollectionSolutionResult`

[Index](../Index.md) · [All types](../Glossary.md) · [Represent collections](../topics/collections.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component.Collection` · class

Couples a solved presentation with the resources needed to release it.

## Declaration

```csharp
internal sealed class CollectionSolutionResult
```

`Core/Component/Collection/CollectionSolutionResult.cs` L4–33

**Types named in signatures**  
[`CollectionAcquisitions`](CollectionAcquisitions.md) · [`CollectionMaterialization`](CollectionMaterialization.md) · [`UIElement`](UIElement.md)

## Members

**Implementation**  
[`Presentation`](CollectionSolutionResult.md#m-presentation-1) · [`Acquisitions`](CollectionSolutionResult.md#m-acquisitions-2) · [`_materialization`](CollectionSolutionResult.md#m-materialization-3) · [`CollectionSolutionResult`](CollectionSolutionResult.md#m-collectionsolutionresult-4) · [`Commit`](CollectionSolutionResult.md#m-commit-5) · [`Release`](CollectionSolutionResult.md#m-release-6)

<a id="m-presentation-1"></a>

### `Presentation`

```csharp
internal UIElement Presentation { get; }
```

`Core/Component/Collection/CollectionSolutionResult.cs` L6

<a id="m-acquisitions-2"></a>

### `Acquisitions`

```csharp
internal CollectionAcquisitions Acquisitions { get; }
```

`Core/Component/Collection/CollectionSolutionResult.cs` L8

<a id="m-materialization-3"></a>

### `_materialization`

```csharp
private CollectionMaterialization? _materialization
```

`Core/Component/Collection/CollectionSolutionResult.cs` L10

<a id="m-collectionsolutionresult-4"></a>

### `CollectionSolutionResult`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal CollectionSolutionResult( UIElement presentation, CollectionAcquisitions acquisitions, CollectionMaterialization? materialization)
```

`Core/Component/Collection/CollectionSolutionResult.cs` L12–20

Local names in the expression or body  
[`Presentation`](CollectionSolutionResult.md#m-presentation-1) · [`Acquisitions`](CollectionSolutionResult.md#m-acquisitions-2) · [`_materialization`](CollectionSolutionResult.md#m-materialization-3)

<a id="m-commit-5"></a>

### `Commit`

```csharp
internal void Commit()
```

`Core/Component/Collection/CollectionSolutionResult.cs` L22–26

Local names in the expression or body  
[`_materialization`](CollectionSolutionResult.md#m-materialization-3)

<a id="m-release-6"></a>

### `Release`

```csharp
internal void Release()
```

`Core/Component/Collection/CollectionSolutionResult.cs` L28–32

Local names in the expression or body  
[`Acquisitions`](CollectionSolutionResult.md#m-acquisitions-2) · [`_materialization`](CollectionSolutionResult.md#m-materialization-3)
