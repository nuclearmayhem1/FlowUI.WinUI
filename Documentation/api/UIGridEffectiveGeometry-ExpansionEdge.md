# `UIGridEffectiveGeometry.ExpansionEdge`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component` · class

Nested class used by `UIGridEffectiveGeometry`. Applies effective placement, coverage, released space and expansion rules after allocation.

Containing type [`UIGridEffectiveGeometry`](UIGridEffectiveGeometry.md)

## Declaration

```csharp
private sealed class ExpansionEdge
```

`Core/Component/UIGridEffectiveGeometry.Expansion.cs` L10–52

## Members

**Implementation**  
[`Position`](UIGridEffectiveGeometry-ExpansionEdge.md#m-position-1) · [`Limit`](UIGridEffectiveGeometry-ExpansionEdge.md#m-limit-2) · [`Positive`](UIGridEffectiveGeometry-ExpansionEdge.md#m-positive-3) · [`Active`](UIGridEffectiveGeometry-ExpansionEdge.md#m-active-4) · [`ExpansionEdge`](UIGridEffectiveGeometry-ExpansionEdge.md#m-expansionedge-5) · [`Remaining`](UIGridEffectiveGeometry-ExpansionEdge.md#m-remaining-6) · [`Advance`](UIGridEffectiveGeometry-ExpansionEdge.md#m-advance-7)

<a id="m-position-1"></a>

### `Position`

```csharp
internal double Position
```

`Core/Component/UIGridEffectiveGeometry.Expansion.cs` L12

<a id="m-limit-2"></a>

### `Limit`

```csharp
internal readonly double Limit
```

`Core/Component/UIGridEffectiveGeometry.Expansion.cs` L13

<a id="m-positive-3"></a>

### `Positive`

```csharp
internal readonly bool Positive
```

`Core/Component/UIGridEffectiveGeometry.Expansion.cs` L14

<a id="m-active-4"></a>

### `Active`

```csharp
internal bool Active
```

`Core/Component/UIGridEffectiveGeometry.Expansion.cs` L15

<a id="m-expansionedge-5"></a>

### `ExpansionEdge`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal ExpansionEdge( double position, double limit, bool positive)
```

`Core/Component/UIGridEffectiveGeometry.Expansion.cs` L17–29

Local names in the expression or body  
[`Position`](UIGridEffectiveGeometry-ExpansionEdge.md#m-position-1) · [`Limit`](UIGridEffectiveGeometry-ExpansionEdge.md#m-limit-2) · [`Positive`](UIGridEffectiveGeometry-ExpansionEdge.md#m-positive-3) · [`Active`](UIGridEffectiveGeometry-ExpansionEdge.md#m-active-4)

<a id="m-remaining-6"></a>

### `Remaining`

```csharp
internal double Remaining { get; }
```

`Core/Component/UIGridEffectiveGeometry.Expansion.cs` L31–34

Local names in the expression or body  
[`Position`](UIGridEffectiveGeometry-ExpansionEdge.md#m-position-1) · [`Limit`](UIGridEffectiveGeometry-ExpansionEdge.md#m-limit-2) · [`Positive`](UIGridEffectiveGeometry-ExpansionEdge.md#m-positive-3)

Expression  `Positive
                ? Limit - Position
                : Position - Limit`

<a id="m-advance-7"></a>

### `Advance`

```csharp
internal void Advance(double distance)
```

`Core/Component/UIGridEffectiveGeometry.Expansion.cs` L36–51

Local names in the expression or body  
[`Position`](UIGridEffectiveGeometry-ExpansionEdge.md#m-position-1) · [`Limit`](UIGridEffectiveGeometry-ExpansionEdge.md#m-limit-2) · [`Positive`](UIGridEffectiveGeometry-ExpansionEdge.md#m-positive-3) · [`Active`](UIGridEffectiveGeometry-ExpansionEdge.md#m-active-4) · [`Remaining`](UIGridEffectiveGeometry-ExpansionEdge.md#m-remaining-6)
