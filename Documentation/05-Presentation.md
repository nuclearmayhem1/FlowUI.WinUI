# Presentation and conventions

[Documentation index](README.md)

Keep structure readable by separating reusable presentation from individual components. Use Native for local native settings, templates for reusable configurations, scopes for subtree rules and stylesheets for application-wide conventions.

## Templates and scopes

```csharp
using FlowUI.WinUI.Templates;
using System.Linq;

var root = new UIStack()
    .Template(StackTemplates.Compact)
    .TemplateScope(TextTemplates.Caption, e => e.Tags.Contains("Caption"))
    .Add(new UIText("Title").Template(TextTemplates.Heading))
    .Add(new UIText("Details").Tag("Caption"));
```

Built-in stack templates: Compact (spacing 4), Indented (left padding 12), Inline (horizontal, spacing 12). Text templates: Heading (18, SemiBold), Subheading (SemiBold), Caption (12).

Register your own typed template once:

```csharp
public static class AppTemplates
{
    public static readonly TemplateKey<TextBlock> Title =
        TemplateRegistry.Register<TextBlock>("AppTitle", x => x.FontSize = 32);
}
```

Use `.Template(AppTemplates.Title)` on UIText. String lookup is also supported, but the custom registration must have executed first. Duplicate type/name registrations fail. A scope applies to matching native types in the declaring logical subtree, including its root. Its predicate receives the target element.

Templates and scopes are passive. For state-driven selection use ReactiveTemplate with a selector returning a typed key or native action. Each alternative must set any values it needs to replace; old values are not automatically reset.

## Stylesheets

```csharp
using System.Linq;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Templates;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

public sealed class AppStyles : Stylesheet
{
    public AppStyles()
    {
        Rule<StackPanel>(x => x.Spacing = 8,
            "Give content stacks consistent spacing.");
        Rule(TextTemplates.Heading, e => e.Tags.Contains("Heading"),
            "Use heading typography for section titles.");
        Rule<StackPanel>(x => x.Padding = new Thickness(16),
            e => e.Tags.Contains("Page"), "Inset page content by 16 DIPs.");
    }
}
```

Apply before mounting:

```csharp
var root = new UIStack().Tag("Page").Stylesheet(new AppStyles())
    .Add(new UIText("Settings").Tag("Heading"));
```

A stylesheet can be declared on a detached root container, closed window or application with no open windows. The nearest declaration wins: root, then window, then application. This replaces the entire inherited stylesheet. Only one declaration per owner is supported; there is no replacement or clear API. Rules match exact native types and run in declaration order, not CSS specificity order.

Presentation order is component configuration, effective stylesheet, ancestor-first template scopes, local Native/Template declarations, then component event connection. Reactive updates may subsequently change native properties. Passive rules do not rerun automatically after a tag or name changes.

## Documented conventions

Stylesheets require a nonblank explanation for each rule by default. Describe the rule's applicability and intent, not merely its implementation. Rule returns a Convention that can carry supplementary data through AddData. `ConventionDocumentation.Generate(stylesheet)` generates Markdown describing registered conventions; it does not reconstruct executable predicates or arbitrary supplementary data. An explicit `base(false)` permits undocumented rules, but documented conventions are recommended for consistent human and LLM-generated interfaces.

Next: [Custom components](06-Custom-Components.md).
