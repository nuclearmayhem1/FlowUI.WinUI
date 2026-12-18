# `NativeBinding<T>`

[Index](../Index.md) · [All types](../Glossary.md) · [Write a component](../topics/components.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core.Components` · class

Associates a logical alias with a native dependency property and optional initial value.

## Declaration

```csharp
public sealed class NativeBinding<T> where T : FrameworkElement
```

`Core/Component/NativeBinding.cs` L7–43

## Members

**Public and protected**  
[`Name`](NativeBinding-T.md#m-name-1) · [`Member`](NativeBinding-T.md#m-member-2) · [`HasInitialValue`](NativeBinding-T.md#m-hasinitialvalue-3) · [`InitialValue`](NativeBinding-T.md#m-initialvalue-4) · [`NativeBinding`](NativeBinding-T.md#m-nativebinding-5) · [`convert to NativeBinding<T>`](NativeBinding-T.md#m-convert-to-nativebinding-t-6)

<a id="m-name-1"></a>

### `Name`

```csharp
public string Name { get; }
```

`Core/Component/NativeBinding.cs` L10

<a id="m-member-2"></a>

### `Member`

```csharp
public Expression<Func<T, object?>> Member { get; }
```

`Core/Component/NativeBinding.cs` L11

<a id="m-hasinitialvalue-3"></a>

### `HasInitialValue`

```csharp
public bool HasInitialValue { get; }
```

`Core/Component/NativeBinding.cs` L13

<a id="m-initialvalue-4"></a>

### `InitialValue`

```csharp
public object? InitialValue { get; }
```

`Core/Component/NativeBinding.cs` L14

<a id="m-nativebinding-5"></a>

### `NativeBinding`

Construction options. Check the defaults and any delegation to another constructor below.

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public NativeBinding( string name, Expression<Func<T, object?>> member)
```

`Core/Component/NativeBinding.cs` L16–25

Local names in the expression or body  
[`Name`](NativeBinding-T.md#m-name-1) · [`Member`](NativeBinding-T.md#m-member-2)

```csharp
public NativeBinding( string name, Expression<Func<T, object?>> member, object? initialValue) : this(name, member)
```

`Core/Component/NativeBinding.cs` L27–34

Local names in the expression or body  
[`HasInitialValue`](NativeBinding-T.md#m-hasinitialvalue-3) · [`InitialValue`](NativeBinding-T.md#m-initialvalue-4)

<a id="m-convert-to-nativebinding-t-6"></a>

### `convert to NativeBinding<T>`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static implicit operator NativeBinding<T>( (string Name, Expression<Func<T, object?>> Member) binding)
```

`Core/Component/NativeBinding.cs` L36–38

Local names in the expression or body  
[`Name`](NativeBinding-T.md#m-name-1) · [`Member`](NativeBinding-T.md#m-member-2)

```csharp
public static implicit operator NativeBinding<T>( (string Name, Expression<Func<T, object?>> Member, object? Value) binding)
```

`Core/Component/NativeBinding.cs` L40–42

Local names in the expression or body  
[`Name`](NativeBinding-T.md#m-name-1) · [`Member`](NativeBinding-T.md#m-member-2)
