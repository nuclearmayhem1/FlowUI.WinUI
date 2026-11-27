# Built-in components

[Documentation index](README.md)

Import `FlowUI.WinUI.Components` and `FlowUI.WinUI.Core`. Logical properties are accessed through `.Value`; callbacks are ordinary delegates.

| Component | Native control | Main logical properties |
|---|---|---|
| UIText | TextBlock | Text |
| UIButton | Button | Text; OnClick callback |
| UIToggle | ToggleSwitch | IsOn; OnToggled, OnToggledOn, OnToggledOff callbacks |
| UIProgress | ProgressBar | Value, IsIndeterminate |
| UISlider | Slider | Value, Minimum, Maximum; OnEdited callback |
| UIStack | StackPanel | Orientation |
| UIExpander | Expander | Header, IsExpanded |
| UIScrollViewer | ScrollViewer | Logical children |
| UI<T> | T | Native configuration only |

## Interactive controls

```csharp
var status = new UIText("Disabled");
var progress = new UIProgress();
var root = new UIStack()
    .Add(status)
    .Add(new UIToggle(onToggled: enabled =>
        status.Text.Value = enabled ? "Enabled" : "Disabled"))
    .Add(new UISlider(value: 0, minimum: 0, maximum: 100,
        onEdited: value => progress.Value.Value = value))
    .Add(progress);
```

Progress values are clamped to 0–100. Slider values are coerced into the declared range; minimum must not exceed maximum. Change bounds in an order that preserves that invariant. Programmatic property updates do not invoke user-edit callbacks.

## Containers

```csharp
var section = new UIExpander("Options");
section.IsExpanded.Value = false;
section.Add(new UIStack(UIOrientation.Horizontal)
    .Add(new UIButton("Apply"))
    .Add(new UIButton("Cancel")));
var page = new UIScrollViewer().Add(section);
```

Stacks default to vertical; expanders default to expanded; scroll viewers default to vertical automatic scrolling with horizontal scrolling disabled. Expanders and scroll viewers use an internal StackPanel for children. Do not replace their native Content or manually manipulate a managed StackPanel.Children collection.

## Native controls

Use a wrapper for native controls that do not have a built-in logical component:

```csharp
using Microsoft.UI.Xaml.Controls;

var search = new UI<TextBox>().Native(x => x.Header = "Search");
```

UI<T> requires a FrameworkElement with a public parameterless constructor. It is not a logical child container. For reusable logical state, events and child hosting, implement a custom component.

UIField is unfinished and has no renderer in 1.0.0. There is no built-in UIGrid, UITextBox or UIImage. Do not rely on those names as framework APIs.

Next: [State and conditions](04-State-and-Conditions.md).
