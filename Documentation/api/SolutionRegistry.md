# `SolutionRegistry`

[Index](../Index.md) · [All types](../Glossary.md) · [Choose a representation](../topics/solutions.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core.Component.Solution` · class

Name lookup and two distinct automatic-selection tiers for solutions.

## Declaration

```csharp
public static class SolutionRegistry
```

`Core/Component/Solution/SolutionRegistry.cs` L7–255

**Types named in signatures**  
[`SolutionDeclaration`](SolutionDeclaration.md) · [`SolutionDeclaration<TResult>`](SolutionDeclaration-TResult.md) · [`SolutionDeclaration<TSource, TResult>`](SolutionDeclaration-TSource-TResult.md) · [`SolutionPattern`](SolutionPattern.md) · [`SolutionRegistration`](SolutionRegistration.md) · [`SolutionStructure`](SolutionStructure.md)

## Members

**Public and protected**  
[`Register`](SolutionRegistry.md#m-register-11) · [`Get`](SolutionRegistry.md#m-get-12) · [`Unregister`](SolutionRegistry.md#m-unregister-13) · [`SetDefault`](SolutionRegistry.md#m-setdefault-14) · [`SetGeneral`](SolutionRegistry.md#m-setgeneral-15) · [`RemoveDefault`](SolutionRegistry.md#m-removedefault-16) · [`RemoveGeneral`](SolutionRegistry.md#m-removegeneral-17)

**Implementation**  
[`_sync`](SolutionRegistry.md#m-sync-1) · [`_solutions`](SolutionRegistry.md#m-solutions-2) · [`_defaults`](SolutionRegistry.md#m-defaults-3) · [`_generals`](SolutionRegistry.md#m-generals-4) · [`_protectedContracts`](SolutionRegistry.md#m-protectedcontracts-5) · [`RegisterProtectedContract`](SolutionRegistry.md#m-registerprotectedcontract-6) · [`IsImplicitResultCompatible`](SolutionRegistry.md#m-isimplicitresultcompatible-7) · [`_canUseIdentityFastPath`](SolutionRegistry.md#m-canuseidentityfastpath-8) · [`CanUseIdentityFastPath`](SolutionRegistry.md#m-canuseidentityfastpath-9) · [`SolutionRegistry`](SolutionRegistry.md#m-solutionregistry-10) · [`FindDefault`](SolutionRegistry.md#m-finddefault-18) · [`FindGeneral`](SolutionRegistry.md#m-findgeneral-19) · [`SetRegistration`](SolutionRegistry.md#m-setregistration-20) · [`RemoveRegistration`](SolutionRegistry.md#m-removeregistration-21) · [`RefreshIdentityFastPath`](SolutionRegistry.md#m-refreshidentityfastpath-22) · [`FindRegistration`](SolutionRegistry.md#m-findregistration-23)

<a id="m-register-11"></a>

### `Register`

Adds a named declaration. Automatic selection uses a separate pattern registration.

```csharp
public static void Register(SolutionDeclaration solution)
```

`Core/Component/Solution/SolutionRegistry.cs` L38–48

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_sync`](SolutionRegistry.md#m-sync-1) · [`_solutions`](SolutionRegistry.md#m-solutions-2)

<a id="m-get-12"></a>

### `Get`

```csharp
public static SolutionDeclaration Get(string name)
```

`Core/Component/Solution/SolutionRegistry.cs` L50–62

Direct throws in source include `KeyNotFoundException`.

Local names in the expression or body  
[`_sync`](SolutionRegistry.md#m-sync-1) · [`_solutions`](SolutionRegistry.md#m-solutions-2)

<a id="m-unregister-13"></a>

### `Unregister`

Also removes automatic rules referring to the same declaration. Retain specific registration handles for narrower changes.

```csharp
public static bool Unregister(string name)
```

`Core/Component/Solution/SolutionRegistry.cs` L64–85

Local names in the expression or body  
[`_sync`](SolutionRegistry.md#m-sync-1) · [`_solutions`](SolutionRegistry.md#m-solutions-2) · [`_defaults`](SolutionRegistry.md#m-defaults-3) · [`_generals`](SolutionRegistry.md#m-generals-4) · [`_canUseIdentityFastPath`](SolutionRegistry.md#m-canuseidentityfastpath-8) · [`RefreshIdentityFastPath`](SolutionRegistry.md#m-refreshidentityfastpath-22)

<a id="m-setdefault-14"></a>

### `SetDefault`

Use a concrete pattern. Retain the returned registration for removal. Preserve any required primitive result type.

```csharp
public static SolutionRegistration SetDefault( SolutionPattern pattern, SolutionDeclaration solution)
```

`Core/Component/Solution/SolutionRegistry.cs` L87–105

Direct throws in source include `ArgumentException`, `LogicalContractException`.

Local names in the expression or body  
[`_defaults`](SolutionRegistry.md#m-defaults-3) · [`_protectedContracts`](SolutionRegistry.md#m-protectedcontracts-5) · [`SetRegistration`](SolutionRegistry.md#m-setregistration-20)

<a id="m-setgeneral-15"></a>

### `SetGeneral`

Use a general category pattern. Avoid ambiguous intersections with other general rules.

```csharp
public static SolutionRegistration SetGeneral( SolutionPattern pattern, SolutionDeclaration solution)
```

`Core/Component/Solution/SolutionRegistry.cs` L107–119

Direct throws in source include `ArgumentException`.

Local names in the expression or body  
[`_generals`](SolutionRegistry.md#m-generals-4) · [`SetRegistration`](SolutionRegistry.md#m-setregistration-20)

<a id="m-removedefault-16"></a>

### `RemoveDefault`

```csharp
public static bool RemoveDefault( SolutionRegistration registration)
```

`Core/Component/Solution/SolutionRegistry.cs` L121–123

Local names in the expression or body  
[`_defaults`](SolutionRegistry.md#m-defaults-3) · [`RemoveRegistration`](SolutionRegistry.md#m-removeregistration-21)

<a id="m-removegeneral-17"></a>

### `RemoveGeneral`

```csharp
public static bool RemoveGeneral( SolutionRegistration registration)
```

`Core/Component/Solution/SolutionRegistry.cs` L125–127

Local names in the expression or body  
[`_generals`](SolutionRegistry.md#m-generals-4) · [`RemoveRegistration`](SolutionRegistry.md#m-removeregistration-21)

<a id="m-sync-1"></a>

### `_sync`

```csharp
private static readonly object _sync
```

`Core/Component/Solution/SolutionRegistry.cs` L9

<a id="m-solutions-2"></a>

### `_solutions`

```csharp
private static readonly Dictionary< string, SolutionDeclaration> _solutions
```

`Core/Component/Solution/SolutionRegistry.cs` L11–13

<a id="m-defaults-3"></a>

### `_defaults`

```csharp
private static readonly List<SolutionRegistration> _defaults
```

`Core/Component/Solution/SolutionRegistry.cs` L15

<a id="m-generals-4"></a>

### `_generals`

```csharp
private static readonly List<SolutionRegistration> _generals
```

`Core/Component/Solution/SolutionRegistry.cs` L16

<a id="m-protectedcontracts-5"></a>

### `_protectedContracts`

```csharp
private static readonly Dictionary<Type, Type> _protectedContracts
```

`Core/Component/Solution/SolutionRegistry.cs` L18

<a id="m-registerprotectedcontract-6"></a>

### `RegisterProtectedContract`

```csharp
internal static void RegisterProtectedContract(Type source, Type result)
```

`Core/Component/Solution/SolutionRegistry.cs` L20–21

Local names in the expression or body  
[`_protectedContracts`](SolutionRegistry.md#m-protectedcontracts-5)

<a id="m-isimplicitresultcompatible-7"></a>

### `IsImplicitResultCompatible`

```csharp
internal static bool IsImplicitResultCompatible(SolutionStructure structure, SolutionDeclaration solution)
```

`Core/Component/Solution/SolutionRegistry.cs` L23–25

Local names in the expression or body  
[`_protectedContracts`](SolutionRegistry.md#m-protectedcontracts-5)

<a id="m-canuseidentityfastpath-8"></a>

### `_canUseIdentityFastPath`

```csharp
private static volatile bool _canUseIdentityFastPath
```

`Core/Component/Solution/SolutionRegistry.cs` L27

<a id="m-canuseidentityfastpath-9"></a>

### `CanUseIdentityFastPath`

```csharp
internal static bool CanUseIdentityFastPath { get; }
```

`Core/Component/Solution/SolutionRegistry.cs` L29–30

Local names in the expression or body  
[`_canUseIdentityFastPath`](SolutionRegistry.md#m-canuseidentityfastpath-8)

Expression  `_canUseIdentityFastPath`

<a id="m-solutionregistry-10"></a>

### `SolutionRegistry`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
static SolutionRegistry()
```

`Core/Component/Solution/SolutionRegistry.cs` L32–36

Local names in the expression or body  
[`Register`](SolutionRegistry.md#m-register-11) · [`RefreshIdentityFastPath`](SolutionRegistry.md#m-refreshidentityfastpath-22)

<a id="m-finddefault-18"></a>

### `FindDefault`

```csharp
internal static SolutionDeclaration? FindDefault( SolutionStructure structure)
```

`Core/Component/Solution/SolutionRegistry.cs` L129–131

Local names in the expression or body  
[`_defaults`](SolutionRegistry.md#m-defaults-3) · [`FindRegistration`](SolutionRegistry.md#m-findregistration-23)

<a id="m-findgeneral-19"></a>

### `FindGeneral`

```csharp
internal static SolutionDeclaration? FindGeneral( SolutionStructure structure)
```

`Core/Component/Solution/SolutionRegistry.cs` L133–135

Local names in the expression or body  
[`_generals`](SolutionRegistry.md#m-generals-4) · [`FindRegistration`](SolutionRegistry.md#m-findregistration-23)

<a id="m-setregistration-20"></a>

### `SetRegistration`

```csharp
private static SolutionRegistration SetRegistration( List<SolutionRegistration> registrations, SolutionPattern pattern, SolutionDeclaration solution)
```

`Core/Component/Solution/SolutionRegistry.cs` L137–161

Local names in the expression or body  
[`_sync`](SolutionRegistry.md#m-sync-1) · [`_canUseIdentityFastPath`](SolutionRegistry.md#m-canuseidentityfastpath-8) · [`RefreshIdentityFastPath`](SolutionRegistry.md#m-refreshidentityfastpath-22)

<a id="m-removeregistration-21"></a>

### `RemoveRegistration`

```csharp
private static bool RemoveRegistration( List<SolutionRegistration> registrations, SolutionRegistration registration)
```

`Core/Component/Solution/SolutionRegistry.cs` L163–179

Local names in the expression or body  
[`_sync`](SolutionRegistry.md#m-sync-1) · [`_canUseIdentityFastPath`](SolutionRegistry.md#m-canuseidentityfastpath-8) · [`RefreshIdentityFastPath`](SolutionRegistry.md#m-refreshidentityfastpath-22)

<a id="m-refreshidentityfastpath-22"></a>

### `RefreshIdentityFastPath`

```csharp
private static void RefreshIdentityFastPath()
```

`Core/Component/Solution/SolutionRegistry.cs` L181–207

Local names in the expression or body  
[`_defaults`](SolutionRegistry.md#m-defaults-3) · [`_generals`](SolutionRegistry.md#m-generals-4) · [`_canUseIdentityFastPath`](SolutionRegistry.md#m-canuseidentityfastpath-8)

<a id="m-findregistration-23"></a>

### `FindRegistration`

```csharp
private static SolutionDeclaration? FindRegistration( List<SolutionRegistration> registrations, SolutionStructure structure, string level)
```

`Core/Component/Solution/SolutionRegistry.cs` L209–254

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_sync`](SolutionRegistry.md#m-sync-1) · [`IsImplicitResultCompatible`](SolutionRegistry.md#m-isimplicitresultcompatible-7)
