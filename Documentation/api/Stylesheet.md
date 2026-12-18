# `Stylesheet`

[Index](../Index.md) · [All types](../Glossary.md) · [Apply reusable styles](../topics/styling.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Passive type, tag and predicate rules for component and native presentation.

Nested declarations  
[`Stylesheet.NativeTagEntry`](Stylesheet-NativeTagEntry.md) · [`Stylesheet.StylesheetRule`](Stylesheet-StylesheetRule.md)

## Declaration

```csharp
public abstract partial class Stylesheet
```

`Core/Presentation/Stylesheet.NativeTags.cs` L7–69  
`Core/Presentation/Stylesheet.cs` L8–319

**Types named in signatures**  
[`Convention`](Convention.md) · [`NativeTagTemplate<TNative>`](NativeTagTemplate-TNative.md) · [`TemplateKey<TNative>`](TemplateKey-TNative.md) · [`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`NativeTagRule`](Stylesheet.md#m-nativetagrule-2) · [`PrepareNative`](Stylesheet.md#m-preparenative-4) · [`ConventionsEnabled`](Stylesheet.md#m-conventionsenabled-7) · [`Conventions`](Stylesheet.md#m-conventions-8) · [`Stylesheet`](Stylesheet.md#m-stylesheet-9) · [`Rule`](Stylesheet.md#m-rule-10)

**Implementation**  
[`_nativeTagRules`](Stylesheet.md#m-nativetagrules-1) · [`RegisterNativeTag`](Stylesheet.md#m-registernativetag-3) · [`_rules`](Stylesheet.md#m-rules-5) · [`_conventions`](Stylesheet.md#m-conventions-6) · [`CreateCombinedRule`](Stylesheet.md#m-createcombinedrule-11) · [`ConventionException`](Stylesheet.md#m-conventionexception-12) · [`CreateRule`](Stylesheet.md#m-createrule-13) · [`RegisterRule`](Stylesheet.md#m-registerrule-14) · [`RegisterUndocumentedRule`](Stylesheet.md#m-registerundocumentedrule-15) · [`_applicationDepth`](Stylesheet.md#m-applicationdepth-16) · [`VerifyNotApplying`](Stylesheet.md#m-verifynotapplying-17) · [`ExecuteConfiguration`](Stylesheet.md#m-executeconfiguration-18) · [`Prepare`](Stylesheet.md#m-prepare-19)

<a id="m-nativetagrule-2"></a>

### `NativeTagRule`

Match the exact exposed native type and tag. Configure the corresponding role tag on the compound component.

4 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
protected Convention NativeTagRule<TNative>(string tag, Action<TNative> configure, string explanation) where TNative : FrameworkElement
```

`Core/Presentation/Stylesheet.NativeTags.cs` L12–14

Local names in the expression or body  
[`RegisterNativeTag`](Stylesheet.md#m-registernativetag-3)

```csharp
protected Convention NativeTagRule<TNative>(string tag, NativeTagTemplate<TNative> template, string explanation) where TNative : FrameworkElement
```

`Core/Presentation/Stylesheet.NativeTags.cs` L16–21

Local names in the expression or body  
[`RegisterNativeTag`](Stylesheet.md#m-registernativetag-3)

```csharp
protected void NativeTagRule<TNative>(string tag, Action<TNative> configure) where TNative : FrameworkElement
```

`Core/Presentation/Stylesheet.NativeTags.cs` L23–25

Local names in the expression or body  
[`RegisterNativeTag`](Stylesheet.md#m-registernativetag-3)

```csharp
protected void NativeTagRule<TNative>(string tag, NativeTagTemplate<TNative> template) where TNative : FrameworkElement
```

`Core/Presentation/Stylesheet.NativeTags.cs` L27–32

Local names in the expression or body  
[`RegisterNativeTag`](Stylesheet.md#m-registernativetag-3)

<a id="m-preparenative-4"></a>

### `PrepareNative`

```csharp
public Action<TNative> PrepareNative<TNative>(string? tag) where TNative : FrameworkElement
```

`Core/Presentation/Stylesheet.NativeTags.cs` L54–68

Local names in the expression or body  
[`_nativeTagRules`](Stylesheet.md#m-nativetagrules-1) · [`ExecuteConfiguration`](Stylesheet.md#m-executeconfiguration-18)

<a id="m-conventionsenabled-7"></a>

### `ConventionsEnabled`

```csharp
public bool ConventionsEnabled { get; }
```

`Core/Presentation/Stylesheet.cs` L20

<a id="m-conventions-8"></a>

### `Conventions`

Use the recorded rules to explain application-wide visual conventions or generate documentation.

```csharp
public IReadOnlyList<Convention> Conventions { get; }
```

`Core/Presentation/Stylesheet.cs` L22

<a id="m-stylesheet-9"></a>

### `Stylesheet`

Construction options. Check the defaults and any delegation to another constructor below.

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
protected Stylesheet() : this(true)
```

`Core/Presentation/Stylesheet.cs` L24

```csharp
protected Stylesheet(bool conventionsEnabled)
```

`Core/Presentation/Stylesheet.cs` L26–30

Local names in the expression or body  
[`_conventions`](Stylesheet.md#m-conventions-6) · [`ConventionsEnabled`](Stylesheet.md#m-conventionsenabled-7) · [`Conventions`](Stylesheet.md#m-conventions-8)

<a id="m-rule-10"></a>

### `Rule`

Use documented overloads with a nonempty explanation by default. Conditions are passive structural matches.

10 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
protected Convention Rule<TNative>( Action<TNative> configure, string explanation)
```

`Core/Presentation/Stylesheet.cs` L34–37

Local names in the expression or body  
[`RegisterRule`](Stylesheet.md#m-registerrule-14)

```csharp
protected Convention Rule<TNative>( Action<TNative> configure, Func<UIElement, bool> predicate, string explanation)
```

`Core/Presentation/Stylesheet.cs` L39–48

Local names in the expression or body  
[`RegisterRule`](Stylesheet.md#m-registerrule-14)

```csharp
protected Convention Rule<TNative>( TemplateKey<TNative> key, string explanation)
```

`Core/Presentation/Stylesheet.cs` L50–55

Local names in the expression or body  
[`RegisterRule`](Stylesheet.md#m-registerrule-14)

```csharp
protected Convention Rule<TNative>( TemplateKey<TNative> key, Func<UIElement, bool> predicate, string explanation)
```

`Core/Presentation/Stylesheet.cs` L57–67

Local names in the expression or body  
[`RegisterRule`](Stylesheet.md#m-registerrule-14)

```csharp
protected void Rule<TNative>( Action<TNative> configure)
```

`Core/Presentation/Stylesheet.cs` L71–73

Local names in the expression or body  
[`RegisterUndocumentedRule`](Stylesheet.md#m-registerundocumentedrule-15)

```csharp
protected void Rule<TNative>( Action<TNative> configure, Func<UIElement, bool> predicate)
```

`Core/Presentation/Stylesheet.cs` L75–82

Local names in the expression or body  
[`RegisterUndocumentedRule`](Stylesheet.md#m-registerundocumentedrule-15)

```csharp
protected void Rule<TNative>( TemplateKey<TNative> key)
```

`Core/Presentation/Stylesheet.cs` L84–87

Local names in the expression or body  
[`RegisterUndocumentedRule`](Stylesheet.md#m-registerundocumentedrule-15)

```csharp
protected void Rule<TNative>( TemplateKey<TNative> key, Func<UIElement, bool> predicate)
```

`Core/Presentation/Stylesheet.cs` L89–97

Local names in the expression or body  
[`RegisterUndocumentedRule`](Stylesheet.md#m-registerundocumentedrule-15)

```csharp
protected Convention Rule<TComponent, TNative>( string explanation, Action<TComponent>? configure = null, Action<TNative>? native = null, Func<UIElement, bool>? predicate = null) where TComponent : UIElement where TNative : Microsoft.UI.Xaml.FrameworkElement
```

`Core/Presentation/Stylesheet.cs` L101–130

Local names in the expression or body  
[`_nativeTagRules`](Stylesheet.md#m-nativetagrules-1) · [`_rules`](Stylesheet.md#m-rules-5) · [`_conventions`](Stylesheet.md#m-conventions-6) · [`CreateCombinedRule`](Stylesheet.md#m-createcombinedrule-11) · [`ConventionException`](Stylesheet.md#m-conventionexception-12)

```csharp
protected void Rule<TComponent, TNative>( Action<TComponent>? configure = null, Action<TNative>? native = null, Func<UIElement, bool>? predicate = null) where TComponent : UIElement where TNative : Microsoft.UI.Xaml.FrameworkElement
```

`Core/Presentation/Stylesheet.cs` L132–145

Local names in the expression or body  
[`_rules`](Stylesheet.md#m-rules-5) · [`ConventionsEnabled`](Stylesheet.md#m-conventionsenabled-7) · [`CreateCombinedRule`](Stylesheet.md#m-createcombinedrule-11) · [`ConventionException`](Stylesheet.md#m-conventionexception-12)

<a id="m-nativetagrules-1"></a>

### `_nativeTagRules`

```csharp
private readonly List<NativeTagEntry> _nativeTagRules
```

`Core/Presentation/Stylesheet.NativeTags.cs` L10

<a id="m-registernativetag-3"></a>

### `RegisterNativeTag`

```csharp
private Convention? RegisterNativeTag<TNative>(string tag, Action<TNative> configure, string? templateName, string? explanation, bool documented) where TNative : FrameworkElement
```

`Core/Presentation/Stylesheet.NativeTags.cs` L34–52

Local names in the expression or body  
[`_nativeTagRules`](Stylesheet.md#m-nativetagrules-1) · [`_rules`](Stylesheet.md#m-rules-5) · [`_conventions`](Stylesheet.md#m-conventions-6) · [`ConventionsEnabled`](Stylesheet.md#m-conventionsenabled-7) · [`ConventionException`](Stylesheet.md#m-conventionexception-12)

<a id="m-rules-5"></a>

### `_rules`

```csharp
private readonly List<StylesheetRule> _rules
```

`Core/Presentation/Stylesheet.cs` L17

<a id="m-conventions-6"></a>

### `_conventions`

```csharp
private readonly List<Convention> _conventions
```

`Core/Presentation/Stylesheet.cs` L18

<a id="m-createcombinedrule-11"></a>

### `CreateCombinedRule`

```csharp
private static StylesheetRule CreateCombinedRule<TComponent, TNative>( Action<TComponent>? configure, Action<TNative>? native, Func<UIElement, bool>? predicate) where TComponent : UIElement where TNative : Microsoft.UI.Xaml.FrameworkElement
```

`Core/Presentation/Stylesheet.cs` L147–164

Direct throws in source include `ArgumentException`.

<a id="m-conventionexception-12"></a>

### `ConventionException`

```csharp
private InvalidOperationException ConventionException<TNative>( Func<UIElement, bool>? predicate, string? templateName, string reason)
```

`Core/Presentation/Stylesheet.cs` L168–180

Local names in the expression or body  
[`_nativeTagRules`](Stylesheet.md#m-nativetagrules-1) · [`_rules`](Stylesheet.md#m-rules-5) · [`Stylesheet`](Stylesheet.md#m-stylesheet-9) · [`Rule`](Stylesheet.md#m-rule-10)

<a id="m-createrule-13"></a>

### `CreateRule`

```csharp
private static StylesheetRule CreateRule<T>( Action<T> configure, Func<UIElement, bool>? predicate)
```

`Core/Presentation/Stylesheet.cs` L184–200

<a id="m-registerrule-14"></a>

### `RegisterRule`

```csharp
private Convention RegisterRule<TNative>( Action<TNative> configure, Func<UIElement, bool>? predicate, string? templateName, string explanation)
```

`Core/Presentation/Stylesheet.cs` L202–232

Local names in the expression or body  
[`_nativeTagRules`](Stylesheet.md#m-nativetagrules-1) · [`_rules`](Stylesheet.md#m-rules-5) · [`_conventions`](Stylesheet.md#m-conventions-6) · [`ConventionException`](Stylesheet.md#m-conventionexception-12) · [`CreateRule`](Stylesheet.md#m-createrule-13)

<a id="m-registerundocumentedrule-15"></a>

### `RegisterUndocumentedRule`

```csharp
private void RegisterUndocumentedRule<TNative>( Action<TNative> configure, Func<UIElement, bool>? predicate, string? templateName)
```

`Core/Presentation/Stylesheet.cs` L234–247

Local names in the expression or body  
[`_rules`](Stylesheet.md#m-rules-5) · [`ConventionsEnabled`](Stylesheet.md#m-conventionsenabled-7) · [`ConventionException`](Stylesheet.md#m-conventionexception-12) · [`CreateRule`](Stylesheet.md#m-createrule-13)

<a id="m-applicationdepth-16"></a>

### `_applicationDepth`

```csharp
[ThreadStatic] private static int _applicationDepth
```

`Core/Presentation/Stylesheet.cs` L249–250

<a id="m-verifynotapplying-17"></a>

### `VerifyNotApplying`

```csharp
internal static void VerifyNotApplying()
```

`Core/Presentation/Stylesheet.cs` L252–257

Direct throws in source include `LogicalContractException`.

Local names in the expression or body  
[`_applicationDepth`](Stylesheet.md#m-applicationdepth-16)

<a id="m-executeconfiguration-18"></a>

### `ExecuteConfiguration`

```csharp
private static void ExecuteConfiguration(Action action)
```

`Core/Presentation/Stylesheet.cs` L259–271

Local names in the expression or body  
[`_applicationDepth`](Stylesheet.md#m-applicationdepth-16)

<a id="m-prepare-19"></a>

### `Prepare`

```csharp
internal Action<object, Type> Prepare(UIElement target)
```

`Core/Presentation/Stylesheet.cs` L275–318

Local names in the expression or body  
[`_rules`](Stylesheet.md#m-rules-5) · [`ExecuteConfiguration`](Stylesheet.md#m-executeconfiguration-18)
