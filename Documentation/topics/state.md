# State, eligibility and events

## Which change should the user see?

| Intent | Mechanism | Lifetime |
|---|---|---|
| New label on one control | `label.Text.Value = value` | Logical element |
| Data shared between readers | `UIState<T>` read in a tracked callback | Your references |
| Validated component property | `Property(nameof(X), initial, …)` and Bind | Component |
| Different children | Change the owning container | Logical tree |
| Temporarily omit an entry | When and a conditions pass | Declaration persists |
| Hide a section interactively | UIExpander.IsExpanded | Native expansion bound to logical property |

## Read in the right place

```csharp
var active = new UIState<bool>(false);
var count = new UIState<int>(0);
var summary = new UIText().Native(t =>
    t.Text = active.Value ? $"Count {count.Value}" : "Paused");
var toggle = new UIButton("Pause or resume", () => active.Value = !active.Value);
```

While paused, the callback does not read count. Changing count alone should not cause this effect to run. Resuming reads the current value and reestablishes the dependency. Capturing a formatted string before creating the callback freezes that string. Keep tracked callbacks idempotent and free of writes to logical inputs. Use one-off Connect subscriptions for events. External I/O can finish after a mount ends. Cancel it and verify ownership before applying the result on the UI thread.

## Eligibility

```csharp
var show = false;
var section = new UIStack { new UIText("Diagnostics").When(() => show) };
section.RequireAny();
var screen = new UIStack
{
    new UIButton("Details", () =>
    {
        show = !show;
        section.InvalidateConditions();
    }),
    section
};
```

Keep the button outside the section so it remains reachable. When adds a predicate. Require tests the container. RequireAny, All, None, Exactly, AtLeast and AtMost use eligible direct children. An empty set can satisfy All and None at once. An ineligible parent can hide an otherwise eligible child. Evaluation visits descendants before parents, including descendants whose parent will disappear. Avoid adding children, opening windows or writing observed state from predicates. Explicit invalidation is appropriate when an external variable changes.

## Input and commit

UITextBox exposes Text, PlaceholderText, MaxLength, AcceptsReturn and CanEdit as properties. Use OnTextChanged for live feedback and OnTextCommitted for saves. Escape can restore an edit baseline, so live side effects require a cancellation policy. UIToggle updates IsOn before invoking the shared and direction-specific handlers. UIComboBox uses -1 for no selection, reconciles a replaced list by equality and formats with ItemFormatter. Assign fresh stable lists. UIProgress uses 0–100 plus IsIndeterminate. UIImage accepts a native ImageSource, exposes decode size when available and reports opening or failure. For numeric editing see [fields](fields.md).

[Implementing bindings](components.md) · [Styling](styling.md)
