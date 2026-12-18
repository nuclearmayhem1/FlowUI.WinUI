# `ConditionalExtensions`

[Index](../Index.md) · [All types](../Glossary.md) · [Update state and commit input](../topics/state.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Combines predicates and child-count requirements into participation rules.

## Declaration

```csharp
public static class ConditionalExtensions
```

`Core/Composition/ConditionalExtensions.cs` L6–103

**Types named in signatures**  
[`UIContainer`](UIContainer.md) · [`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`When`](ConditionalExtensions.md#m-when-1) · [`Require`](ConditionalExtensions.md#m-require-3) · [`RequireAny`](ConditionalExtensions.md#m-requireany-4) · [`RequireAll`](ConditionalExtensions.md#m-requireall-5) · [`RequireNone`](ConditionalExtensions.md#m-requirenone-6) · [`RequireExactly`](ConditionalExtensions.md#m-requireexactly-7) · [`RequireAtLeast`](ConditionalExtensions.md#m-requireatleast-8) · [`RequireAtMost`](ConditionalExtensions.md#m-requireatmost-9)

**Implementation**  
[`AddConstraint`](ConditionalExtensions.md#m-addconstraint-2)

<a id="m-when-1"></a>

### `When`

Attach a predicate to the element. Keep it synchronous and free of writes. Multiple conditions combine.

```csharp
public static T When<T>(this T element, Func<bool> predicate) where T : UIElement
```

`Core/Composition/ConditionalExtensions.cs` L8–20

<a id="m-require-3"></a>

### `Require`

3 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static T Require<T>(this T container, Func<bool> constraint) where T : UIContainer
```

`Core/Composition/ConditionalExtensions.cs` L36–43

Local names in the expression or body  
[`AddConstraint`](ConditionalExtensions.md#m-addconstraint-2)

```csharp
public static T Require<T>( this T container, Func<int, int, bool> constraint) where T : UIContainer
```

`Core/Composition/ConditionalExtensions.cs` L46–54

Local names in the expression or body  
[`AddConstraint`](ConditionalExtensions.md#m-addconstraint-2)

```csharp
public static T Require<T>( this T container, Func<IReadOnlyList<UIElement>, bool> constraint) where T : UIContainer
```

`Core/Composition/ConditionalExtensions.cs` L57–65

Local names in the expression or body  
[`AddConstraint`](ConditionalExtensions.md#m-addconstraint-2)

<a id="m-requireany-4"></a>

### `RequireAny`

Require at least one eligible direct child. Place the action that can restore the group outside it.

```csharp
public static T RequireAny<T>(this T container) where T : UIContainer
```

`Core/Composition/ConditionalExtensions.cs` L68–70

<a id="m-requireall-5"></a>

### `RequireAll`

```csharp
public static T RequireAll<T>(this T container) where T : UIContainer
```

`Core/Composition/ConditionalExtensions.cs` L72–74

<a id="m-requirenone-6"></a>

### `RequireNone`

```csharp
public static T RequireNone<T>(this T container) where T : UIContainer
```

`Core/Composition/ConditionalExtensions.cs` L76–78

<a id="m-requireexactly-7"></a>

### `RequireExactly`

```csharp
public static T RequireExactly<T>(this T container, int count) where T : UIContainer
```

`Core/Composition/ConditionalExtensions.cs` L80–86

Local names in the expression or body  
[`Require`](ConditionalExtensions.md#m-require-3)

<a id="m-requireatleast-8"></a>

### `RequireAtLeast`

```csharp
public static T RequireAtLeast<T>(this T container, int count) where T : UIContainer
```

`Core/Composition/ConditionalExtensions.cs` L88–94

Local names in the expression or body  
[`Require`](ConditionalExtensions.md#m-require-3)

<a id="m-requireatmost-9"></a>

### `RequireAtMost`

```csharp
public static T RequireAtMost<T>(this T container, int count) where T : UIContainer
```

`Core/Composition/ConditionalExtensions.cs` L96–102

Local names in the expression or body  
[`Require`](ConditionalExtensions.md#m-require-3)

<a id="m-addconstraint-2"></a>

### `AddConstraint`

```csharp
private static T AddConstraint<T>(T container, Func<IReadOnlyList<UIElement>, int, int, bool> constraint) where T : UIContainer
```

`Core/Composition/ConditionalExtensions.cs` L22–33
