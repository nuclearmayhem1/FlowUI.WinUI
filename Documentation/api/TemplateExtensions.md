# `TemplateExtensions`

[Index](../Index.md) · [All types](../Glossary.md) · [Apply reusable styles](../topics/styling.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Applies a preset, inherited scope or reactive template selector.

## Declaration

```csharp
public static class TemplateExtensions
```

`Core/Presentation/TemplateExtensions.cs` L5–145

**Types named in signatures**  
[`INativeConfigurable<TElement, TNative>`](INativeConfigurable-TElement-TNative.md) · [`TemplateKey<TNative>`](TemplateKey-TNative.md) · [`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`ReactiveTemplate`](TemplateExtensions.md#m-reactivetemplate-1) · [`Template`](TemplateExtensions.md#m-template-2) · [`TemplateScope`](TemplateExtensions.md#m-templatescope-3)

<a id="m-reactivetemplate-1"></a>

### `ReactiveTemplate`

Read state while selecting the template. Its application is untracked. Set both sides of reversible changes.

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static TElement ReactiveTemplate<TElement, TNative>( this INativeConfigurable<TElement, TNative> element, Func<TemplateKey<TNative>> selector) where TElement : UIElement
```

`Core/Presentation/TemplateExtensions.cs` L7–22

```csharp
public static TElement ReactiveTemplate<TElement, TNative>( this INativeConfigurable<TElement, TNative> element, Func<Action<TNative>> selector) where TElement : UIElement
```

`Core/Presentation/TemplateExtensions.cs` L24–40

<a id="m-template-2"></a>

### `Template`

4 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static TElement Template<TElement, TNative>( this INativeConfigurable<TElement, TNative> element, string name) where TElement : UIElement
```

`Core/Presentation/TemplateExtensions.cs` L41–56

Direct throws in source include `InvalidOperationException`.

```csharp
public static TElement Template<TElement, TNative>( this INativeConfigurable<TElement, TNative> element, TemplateKey<TNative> key) where TElement : UIElement
```

`Core/Presentation/TemplateExtensions.cs` L58–62

```csharp
public static TElement Template<TElement, TNative>( this INativeConfigurable<TElement, TNative> element, string name, Func<UIElement, bool> predicate) where TElement : UIElement
```

`Core/Presentation/TemplateExtensions.cs` L64–82

Direct throws in source include `InvalidOperationException`.

```csharp
public static TElement Template<TElement, TNative>( this INativeConfigurable<TElement, TNative> element, TemplateKey<TNative> key, Func<UIElement, bool> predicate) where TElement : UIElement
```

`Core/Presentation/TemplateExtensions.cs` L84–89

<a id="m-templatescope-3"></a>

### `TemplateScope`

Apply a passive native configuration over a logical scope. Structural predicates do not create reactive dependencies.

4 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public static TElement TemplateScope<TElement, TNative>( this TElement element, Action<TNative> configure) where TElement : UIElement
```

`Core/Presentation/TemplateExtensions.cs` L91–100

```csharp
public static TElement TemplateScope<TElement, TNative>( this TElement element, Action<TNative> configure, Func<UIElement, bool> predicate) where TElement : UIElement
```

`Core/Presentation/TemplateExtensions.cs` L102–113

```csharp
public static TElement TemplateScope<TElement, TNative>( this TElement element, TemplateKey<TNative> key) where TElement : UIElement
```

`Core/Presentation/TemplateExtensions.cs` L115–127

```csharp
public static TElement TemplateScope<TElement, TNative>( this TElement element, TemplateKey<TNative> key, Func<UIElement, bool> predicate) where TElement : UIElement
```

`Core/Presentation/TemplateExtensions.cs` L129–144
