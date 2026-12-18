# `NativeLayoutFactory.Activation<TNative>`

[Index](../Index.md) · [All types](../Glossary.md) · [Native compatibility and lifetime](../topics/hosting.md#compatibility-gate) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Rendering` · class

Nested class used by `NativeLayoutFactory`. Native activation helpers for layout-aware projections.

Containing type [`NativeLayoutFactory`](NativeLayoutFactory.md)

## Declaration

```csharp
private static class Activation<TNative> where TNative : FrameworkElement
```

`Rendering/NativeLayout/NativeLayoutFactory.cs` L29–72

## Members

**Implementation**  
[`FactoryId`](NativeLayoutFactory-Activation-TNative.md#m-factoryid-1) · [`CreateInstance`](NativeLayoutFactory-Activation-TNative.md#m-createinstance-2) · [`Activation`](NativeLayoutFactory-Activation-TNative.md#m-activation-3)

<a id="m-factoryid-1"></a>

### `FactoryId`

```csharp
internal static readonly Guid FactoryId
```

`Rendering/NativeLayout/NativeLayoutFactory.cs` L31

<a id="m-createinstance-2"></a>

### `CreateInstance`

```csharp
internal static readonly MethodInfo? CreateInstance
```

`Rendering/NativeLayout/NativeLayoutFactory.cs` L32

<a id="m-activation-3"></a>

### `Activation`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
static Activation()
```

`Rendering/NativeLayout/NativeLayoutFactory.cs` L34–71

Local names in the expression or body  
[`FactoryId`](NativeLayoutFactory-Activation-TNative.md#m-factoryid-1) · [`CreateInstance`](NativeLayoutFactory-Activation-TNative.md#m-createinstance-2)
