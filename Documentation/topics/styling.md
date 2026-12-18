# Styling without scattering Native calls

## Choose a scope

| Tool | Good use |
|---|---|
| Template | Apply one named or typed native preset |
| TemplateScope | Pass a passive typed native configuration down the tree |
| ReactiveTemplate | Select a template based on observed state |
| Stylesheet | Describe a collection of rules at application, window or container level |
| NativeTagRule | Reach specially exposed native infrastructure such as tree retry buttons |
| Native | Local configuration or a tracked read that cannot be expressed more simply |

## A sheet with two audiences

```csharp
using System.Linq;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Components;
using Microsoft.UI.Xaml.Controls;

public sealed class CatalogStyle : Stylesheet
{
    public CatalogStyle()
    {
        Rule<TextBlock>(t => t.TextWrapping = Microsoft.UI.Xaml.TextWrapping.Wrap,
            e => e.Tags.Contains("description"), "Wrap long descriptions.");
        Rule<UIButton, Button>("Give action buttons room.",
            native: b => b.MinWidth = 90);
        NativeTagRule<Button>("catalog.more", b => b.MinHeight = 36,
            "Keep the paging action reachable.");
    }
}
```

A container stylesheet belongs on an unmounted logical root and can be declared only once. A root declaration takes precedence. Otherwise an owned subroot follows its owner, then the window and application provide the surrounding context. Use TemplateScope for local descendant presets. `ConventionDocumentation.Generate(sheet)` produces a description of recorded rules.

Set `tree.LoadMoreTag = "catalog.more"` and `description.Tag("description")`, then attach the sheet with `screen.Stylesheet(new CatalogStyle())`. The first name routes a native infrastructure role. The second belongs to a logical element. A button nested inside an arbitrary WinUI template does not gain a native tag automatically.

Rules match logical components polymorphically and native projected types exactly. Combined rules can also configure a logical component's LayoutBounds. Keep predicates stable, cheap and side-effect free. Supply explanations by default. These form the sheet's Conventions and can be inspected. The protected base constructor can disable the requirement for documented rules. Do not mutate structure during rule application.

## Reactive appearance

```csharp
var large = new UIState<bool>(false);
var title = new UIText("Results").ReactiveTemplate(() =>
    large.Value ? FlowUI.WinUI.Templates.TextTemplates.Heading
                : FlowUI.WinUI.Templates.TextTemplates.Caption);
```

The selector is observed. Template application is untracked. When switching between templates, specify both states of every property that must be reset. A template setting only FontSize cannot undo a previous foreground assignment. Use globally unique, prefixed custom registry keys and register once. Built-in presets include TextTemplates and StackTemplates. Avoid collisions with lazy built-ins.

Component Configure runs before passive template scopes and native configurations in the regular pipeline. A later binding update can write a property again. Keep functional bindings separate from visual presets. Use [the component guide](components.md) when a style starts attaching handlers or owning state.
