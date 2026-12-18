# `ComponentConstruction`

[Index](../Index.md) · [All types](../Glossary.md) · [Write a component](../topics/components.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component` · class

Reflects and caches the unique shortest public unconfigured constructor for a logical type.

## Declaration

```csharp
internal static class ComponentConstruction
```

`Core/Component/ComponentConstruction.cs` L9–43

**Types named in signatures**  
[`UIElement`](UIElement.md)

## Members

**Implementation**  
[`_constructors`](ComponentConstruction.md#m-constructors-1) · [`Validate`](ComponentConstruction.md#m-validate-2) · [`GetConstructor`](ComponentConstruction.md#m-getconstructor-3) · [`Create`](ComponentConstruction.md#m-create-4)

<a id="m-constructors-1"></a>

### `_constructors`

```csharp
private static readonly ConcurrentDictionary<Type, ConstructorInfo> _constructors
```

`Core/Component/ComponentConstruction.cs` L11

<a id="m-validate-2"></a>

### `Validate`

```csharp
internal static void Validate(Type type)
```

`Core/Component/ComponentConstruction.cs` L13–16

Local names in the expression or body  
[`GetConstructor`](ComponentConstruction.md#m-getconstructor-3)

<a id="m-getconstructor-3"></a>

### `GetConstructor`

```csharp
private static ConstructorInfo GetConstructor(Type type)
```

`Core/Component/ComponentConstruction.cs` L18–26

Direct throws in source include `LogicalContractException`.

<a id="m-create-4"></a>

### `Create`

Creates or supplies the native representation for this mount.

```csharp
internal static UIElement Create(Type type)
```

`Core/Component/ComponentConstruction.cs` L28–42

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`GetConstructor`](ComponentConstruction.md#m-getconstructor-3)
