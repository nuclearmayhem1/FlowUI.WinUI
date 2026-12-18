# `IChildHost`

[Index](../Index.md) · [All types](../Glossary.md) · [Write a component](../topics/components.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · interface

Insertion, removal and relocation contract between the renderer and a native container.

## Declaration

```csharp
public interface IChildHost
```

`Core/Component/IChildHost.cs` L5–52

**Types named in signatures**  
[`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`Insert`](IChildHost.md#m-insert-1) · [`Remove`](IChildHost.md#m-remove-2) · [`Move`](IChildHost.md#m-move-3)

<a id="m-insert-1"></a>

### `Insert`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
void Insert(int index, FrameworkElement child)
```

`Core/Component/IChildHost.cs` L7

```csharp
void Insert(int index, UIElement element, FrameworkElement child)
```

`Core/Component/IChildHost.cs` L10–11

<a id="m-remove-2"></a>

### `Remove`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
void Remove(FrameworkElement child)
```

`Core/Component/IChildHost.cs` L8

```csharp
void Remove(UIElement element, FrameworkElement child)
```

`Core/Component/IChildHost.cs` L13–14

<a id="m-move-3"></a>

### `Move`

```csharp
void Move( int previousIndex, int targetIndex, UIElement element, FrameworkElement child)
```

`Core/Component/IChildHost.cs` L16–51

Direct throws in source include `ChildHostMoveException`.

Local names in the expression or body  
[`Insert`](IChildHost.md#m-insert-1) · [`Remove`](IChildHost.md#m-remove-2)
