# `FieldImplementationRegistry`

[Index](../Index.md) · [All types](../Glossary.md) · [Build an editor](../topics/fields.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core.Component.Field` · class

Type-indexed application defaults for field factories.

## Declaration

```csharp
public static class FieldImplementationRegistry
```

`Core/Component/Field/FieldImplementationRegistry.cs` L6–31

**Types named in signatures**  
[`FieldImplementation`](FieldImplementation.md) · [`FieldImplementation<T>`](FieldImplementation-T.md)

## Members

**Public and protected**  
[`SetDefault`](FieldImplementationRegistry.md#m-setdefault-3) · [`GetDefault`](FieldImplementationRegistry.md#m-getdefault-4) · [`RemoveDefault`](FieldImplementationRegistry.md#m-removedefault-5)

**Implementation**  
[`_sync`](FieldImplementationRegistry.md#m-sync-1) · [`_defaults`](FieldImplementationRegistry.md#m-defaults-2)

<a id="m-setdefault-3"></a>

### `SetDefault`

Register a factory by its declared value type before constructing fields. Existing prepared fields retain their current implementation.

```csharp
public static void SetDefault(FieldImplementation implementation)
```

`Core/Component/Field/FieldImplementationRegistry.cs` L11–16

Local names in the expression or body  
[`_sync`](FieldImplementationRegistry.md#m-sync-1) · [`_defaults`](FieldImplementationRegistry.md#m-defaults-2)

<a id="m-getdefault-4"></a>

### `GetDefault`

```csharp
public static FieldImplementation? GetDefault(Type valueType)
```

`Core/Component/Field/FieldImplementationRegistry.cs` L18–23

Local names in the expression or body  
[`_sync`](FieldImplementationRegistry.md#m-sync-1) · [`_defaults`](FieldImplementationRegistry.md#m-defaults-2)

<a id="m-removedefault-5"></a>

### `RemoveDefault`

```csharp
public static bool RemoveDefault(Type valueType)
```

`Core/Component/Field/FieldImplementationRegistry.cs` L25–30

Local names in the expression or body  
[`_sync`](FieldImplementationRegistry.md#m-sync-1) · [`_defaults`](FieldImplementationRegistry.md#m-defaults-2)

<a id="m-sync-1"></a>

### `_sync`

```csharp
private static readonly object _sync
```

`Core/Component/Field/FieldImplementationRegistry.cs` L8

<a id="m-defaults-2"></a>

### `_defaults`

```csharp
private static readonly Dictionary<Type, FieldImplementation> _defaults
```

`Core/Component/Field/FieldImplementationRegistry.cs` L9
