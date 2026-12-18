# `NativeTagTemplate<TNative>`

[Index](../Index.md) · [All types](../Glossary.md) · [Apply reusable styles](../topics/styling.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

A named configuration for a native-only infrastructure target.

## Declaration

```csharp
public sealed class NativeTagTemplate<TNative> where TNative : FrameworkElement
```

`Core/Presentation/NativeTagTemplate.cs` L6–18

## Members

**Public and protected**  
[`Name`](NativeTagTemplate-TNative.md#m-name-1) · [`NativeTagTemplate`](NativeTagTemplate-TNative.md#m-nativetagtemplate-3)

**Implementation**  
[`Configure`](NativeTagTemplate-TNative.md#m-configure-2)

<a id="m-name-1"></a>

### `Name`

```csharp
public string Name { get; }
```

`Core/Presentation/NativeTagTemplate.cs` L8

<a id="m-nativetagtemplate-3"></a>

### `NativeTagTemplate`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public NativeTagTemplate(string name, Action<TNative> configure)
```

`Core/Presentation/NativeTagTemplate.cs` L11–17

Local names in the expression or body  
[`Name`](NativeTagTemplate-TNative.md#m-name-1) · [`Configure`](NativeTagTemplate-TNative.md#m-configure-2)

<a id="m-configure-2"></a>

### `Configure`

Component configuration hook. Runs before the connection phase for this native mount.

```csharp
internal Action<TNative> Configure { get; }
```

`Core/Presentation/NativeTagTemplate.cs` L9
