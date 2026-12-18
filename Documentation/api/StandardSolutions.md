# `StandardSolutions`

[Index](../Index.md) · [All types](../Glossary.md) · [Choose a representation](../topics/solutions.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Solutions` · class

Registers built-in declarations and tracks which ones are standard.

## Declaration

```csharp
internal static class StandardSolutions
```

`Solutions/StandardSolutions.cs` L7–98

**Types named in signatures**  
[`SolutionDeclaration`](SolutionDeclaration.md) · [`SolutionDeclaration<TResult>`](SolutionDeclaration-TResult.md) · [`SolutionDeclaration<TSource, TResult>`](SolutionDeclaration-TSource-TResult.md) · [`SolutionRegistration`](SolutionRegistration.md) · [`UIElement`](UIElement.md)

## Members

**Implementation**  
[`_standardDeclarations`](StandardSolutions.md#m-standarddeclarations-1) · [`IsStandard`](StandardSolutions.md#m-isstandard-2) · [`IsStandardRegistration`](StandardSolutions.md#m-isstandardregistration-3) · [`Register`](StandardSolutions.md#m-register-4) · [`RegisterAvailable`](StandardSolutions.md#m-registeravailable-5) · [`RegisterGeneral`](StandardSolutions.md#m-registergeneral-6) · [`RegisterDefault`](StandardSolutions.md#m-registerdefault-7)

<a id="m-standarddeclarations-1"></a>

### `_standardDeclarations`

```csharp
private static readonly HashSet<SolutionDeclaration> _standardDeclarations
```

`Solutions/StandardSolutions.cs` L10–11

<a id="m-isstandard-2"></a>

### `IsStandard`

```csharp
internal static bool IsStandard( SolutionDeclaration solution)
```

`Solutions/StandardSolutions.cs` L13–15

Local names in the expression or body  
[`_standardDeclarations`](StandardSolutions.md#m-standarddeclarations-1)

<a id="m-isstandardregistration-3"></a>

### `IsStandardRegistration`

```csharp
internal static bool IsStandardRegistration( SolutionRegistration registration)
```

`Solutions/StandardSolutions.cs` L17–22

Local names in the expression or body  
[`IsStandard`](StandardSolutions.md#m-isstandard-2)

<a id="m-register-4"></a>

### `Register`

```csharp
internal static void Register()
```

`Solutions/StandardSolutions.cs` L24–68

Local names in the expression or body  
[`RegisterAvailable`](StandardSolutions.md#m-registeravailable-5) · [`RegisterGeneral`](StandardSolutions.md#m-registergeneral-6) · [`RegisterDefault`](StandardSolutions.md#m-registerdefault-7)

<a id="m-registeravailable-5"></a>

### `RegisterAvailable`

```csharp
private static void RegisterAvailable( SolutionDeclaration solution)
```

`Solutions/StandardSolutions.cs` L70–76

Local names in the expression or body  
[`_standardDeclarations`](StandardSolutions.md#m-standarddeclarations-1) · [`Register`](StandardSolutions.md#m-register-4)

<a id="m-registergeneral-6"></a>

### `RegisterGeneral`

```csharp
private static void RegisterGeneral( SolutionDeclaration solution)
```

`Solutions/StandardSolutions.cs` L78–85

Local names in the expression or body  
[`RegisterAvailable`](StandardSolutions.md#m-registeravailable-5)

<a id="m-registerdefault-7"></a>

### `RegisterDefault`

```csharp
private static void RegisterDefault<TSource, TResult>( SolutionDeclaration<TSource, TResult> solution) where TResult : UIElement
```

`Solutions/StandardSolutions.cs` L87–97

Local names in the expression or body  
[`_standardDeclarations`](StandardSolutions.md#m-standarddeclarations-1) · [`Register`](StandardSolutions.md#m-register-4)
