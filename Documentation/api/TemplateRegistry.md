# `TemplateRegistry`

[Index](../Index.md) · [All types](../Glossary.md) · [Apply reusable styles](../topics/styling.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Global template lookup by native type and name.

## Declaration

```csharp
public static class TemplateRegistry
```

`Core/Presentation/TemplateRegistry.cs` L8–36

**Types named in signatures**  
[`TemplateKey<TNative>`](TemplateKey-TNative.md)

## Members

**Public and protected**  
[`Register`](TemplateRegistry.md#m-register-2) · [`Get`](TemplateRegistry.md#m-get-3)

**Implementation**  
[`_templates`](TemplateRegistry.md#m-templates-1)

<a id="m-register-2"></a>

### `Register`

Register a unique type and name pair once. Avoid names reserved by lazy built-ins.

```csharp
public static TemplateKey<T> Register<T>(string name, Action<T> configure)
```

`Core/Presentation/TemplateRegistry.cs` L12–20

Local names in the expression or body  
[`_templates`](TemplateRegistry.md#m-templates-1)

<a id="m-get-3"></a>

### `Get`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static Action<T> Get<T>(TemplateKey<T> key)
```

`Core/Presentation/TemplateRegistry.cs` L22–23

```csharp
public static Action<T> Get<T>(string name)
```

`Core/Presentation/TemplateRegistry.cs` L25–35

Direct throws in source include `KeyNotFoundException`.

Local names in the expression or body  
[`_templates`](TemplateRegistry.md#m-templates-1)

<a id="m-templates-1"></a>

### `_templates`

```csharp
private static readonly Dictionary<(Type, string), Delegate> _templates
```

`Core/Presentation/TemplateRegistry.cs` L10
