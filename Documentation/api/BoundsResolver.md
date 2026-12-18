# `BoundsResolver`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core` · class

Evaluates size and placement operations against measured and available space.

## Declaration

```csharp
internal static class BoundsResolver
```

`Core/Geometry/BoundsResolver.cs` L6–330

**Types named in signatures**  
[`BoundsConfiguration`](BoundsConfiguration.md) · [`BoundsDeclaration`](BoundsDeclaration.md) · [`BoundsDirection`](BoundsDirection.md) · [`BoundsExtent`](BoundsExtent.md) · [`BoundsOperation`](BoundsOperation.md)

## Members

**Implementation**  
[`ResolveDimension`](BoundsResolver.md#m-resolvedimension-1) · [`Resolve`](BoundsResolver.md#m-resolve-2) · [`Extend`](BoundsResolver.md#m-extend-3) · [`Move`](BoundsResolver.md#m-move-4) · [`ResolveContribution`](BoundsResolver.md#m-resolvecontribution-5) · [`ResolveDistance`](BoundsResolver.md#m-resolvedistance-6) · [`Has`](BoundsResolver.md#m-has-7) · [`Union`](BoundsResolver.md#m-union-8) · [`Validate`](BoundsResolver.md#m-validate-9)

<a id="m-resolvedimension-1"></a>

### `ResolveDimension`

```csharp
public static double? ResolveDimension( BoundsExtent extent, double available)
```

`Core/Geometry/BoundsResolver.cs` L8–36

Direct throws in source include `ArgumentOutOfRangeException`, `InvalidOperationException`.

<a id="m-resolve-2"></a>

### `Resolve`

4 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static Rect Resolve( BoundsDeclaration declaration, Rect reference, Func<BoundsConfiguration, Size> measure)
```

`Core/Geometry/BoundsResolver.cs` L38–46

```csharp
public static Rect Resolve( BoundsDeclaration declaration, Rect reference, Size available, Func<BoundsConfiguration, Size> measure)
```

`Core/Geometry/BoundsResolver.cs` L48–62

Local names in the expression or body  
[`Validate`](BoundsResolver.md#m-validate-9)

```csharp
public static Rect Resolve( BoundsConfiguration configuration, Rect reference, Func<BoundsConfiguration, Size> measure)
```

`Core/Geometry/BoundsResolver.cs` L64–72

```csharp
public static Rect Resolve( BoundsConfiguration configuration, Rect reference, Size available, Func<BoundsConfiguration, Size> measure)
```

`Core/Geometry/BoundsResolver.cs` L74–165

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`ResolveDimension`](BoundsResolver.md#m-resolvedimension-1) · [`Extend`](BoundsResolver.md#m-extend-3) · [`Move`](BoundsResolver.md#m-move-4) · [`Validate`](BoundsResolver.md#m-validate-9)

<a id="m-extend-3"></a>

### `Extend`

```csharp
private static Rect Extend( Rect bounds, Rect reference, BoundsOperation operation, Func<Size> measure)
```

`Core/Geometry/BoundsResolver.cs` L167–206

Local names in the expression or body  
[`ResolveDistance`](BoundsResolver.md#m-resolvedistance-6) · [`Has`](BoundsResolver.md#m-has-7)

<a id="m-move-4"></a>

### `Move`

```csharp
private static Rect Move( Rect bounds, Rect reference, BoundsOperation operation)
```

`Core/Geometry/BoundsResolver.cs` L208–222

Local names in the expression or body  
[`ResolveDistance`](BoundsResolver.md#m-resolvedistance-6)

<a id="m-resolvecontribution-5"></a>

### `ResolveContribution`

```csharp
internal static Size ResolveContribution( BoundsConfiguration configuration, Rect effective)
```

`Core/Geometry/BoundsResolver.cs` L224–274

Local names in the expression or body  
[`ResolveDistance`](BoundsResolver.md#m-resolvedistance-6) · [`Has`](BoundsResolver.md#m-has-7) · [`Validate`](BoundsResolver.md#m-validate-9)

<a id="m-resolvedistance-6"></a>

### `ResolveDistance`

```csharp
private static double ResolveDistance( BoundsExtent extent, double referenceExtent)
```

`Core/Geometry/BoundsResolver.cs` L276–288

Direct throws in source include `InvalidOperationException`.

<a id="m-has-7"></a>

### `Has`

```csharp
private static bool Has( BoundsDirection value, BoundsDirection flag)
```

`Core/Geometry/BoundsResolver.cs` L290–293

<a id="m-union-8"></a>

### `Union`

```csharp
internal static Rect Union(Rect first, Rect second)
```

`Core/Geometry/BoundsResolver.cs` L295–313

Local names in the expression or body  
[`Validate`](BoundsResolver.md#m-validate-9)

<a id="m-validate-9"></a>

### `Validate`

```csharp
internal static void Validate(Rect bounds)
```

`Core/Geometry/BoundsResolver.cs` L315–329

Direct throws in source include `InvalidOperationException`.
