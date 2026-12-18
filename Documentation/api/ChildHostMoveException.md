# `ChildHostMoveException`

[Index](../Index.md) · [All types](../Glossary.md) · [Write a component](../topics/components.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Communicates whether a failed native move left the child detached.

## Declaration

```csharp
public sealed class ChildHostMoveException : Exception
```

`Core/ChildHostMoveException.cs` L5–20

## Members

**Public and protected**  
[`IsRestored`](ChildHostMoveException.md#m-isrestored-1) · [`ChildHostMoveException`](ChildHostMoveException.md#m-childhostmoveexception-2)

<a id="m-isrestored-1"></a>

### `IsRestored`

```csharp
public bool IsRestored { get; }
```

`Core/ChildHostMoveException.cs` L7

<a id="m-childhostmoveexception-2"></a>

### `ChildHostMoveException`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public ChildHostMoveException( bool isRestored, Exception innerException) : base( isRestored ? "Child movement failed. Previous placement restored." : "Child movement failed. Previous placement not restored.", innerException)
```

`Core/ChildHostMoveException.cs` L9–19

Local names in the expression or body  
[`IsRestored`](ChildHostMoveException.md#m-isrestored-1)
