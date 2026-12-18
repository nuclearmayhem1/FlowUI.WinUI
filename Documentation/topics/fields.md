# Designing an editor

A field owns a value of a declared type. `new UIField<int>(2)` creates the typed facade. `new UIField(typeof(int), 2)` exposes object-based access. The parameterless non-generic constructor is a placeholder. `Value` and `CanEdit` are direct properties. The implementation supplies private visual content.

## Commit rules

| Action | Consequence |
|---|---|
| Assign Value | Validate and coerce against the prepared implementation. Synchronize when changed. |
| SetFromUI(value) | Ignore incompatible or read-only attempts. Compare before and after coercion. Fire OnEdited for a change. |
| Change CanEdit | Rebuild the current mode. Do not keep references to the previous editor. |
| FieldContext.Edit | Request an edit and read the accepted value back. |
| FieldContext.Synchronize | Run immediately, then on synchronization while the presentation lives. |

Separate draft input, accepted field state and durable storage. Persist the accepted value. UIField<T> inherits the object callback, so reading `field.Value` in it often avoids a cast. For an external change to a source model, assign the field again, or explicitly synchronize through your component. A lifted primitive is not a reference to the local variable.

## Built-in choices

* Bool uses a toggle for editing. Strings and characters have text paths. Nullable value types add presence handling. Enum choices include a current value that is absent from named constants. Treat composite flag values with care.
* Numeric expressions are interpreted in the original domain. Strict bounds move to an admissible neighbor. Equality can narrow the interval, exclusions remove points and contradictory domains can fail. Test boundary and excluded values after coercion, including cases with no remaining candidate.
* A suitable bounded non-singleton range can become a slider. NumberBox needs a compatible double domain. Exact values such as decimal use the text path where the numeric domain disallows double. A display fraction and an integer step are different constraints.
* Standard numeric NumberBox wiring uses commitment. A slider can commit continuously or on release. The alternate text path attempts changes during input. Invalid intermediate text need not be an accepted field value. Test Enter, Escape, focus loss and pointer capture independently.
* Date, time, duration and identifier paths use parsing and formatting. Do not infer local date conventions, unit conversion or timezone policy. Supply a custom implementation for a localized editor.
* For array ranks and silent empty cases see [collection fields](collections.md).

## Implement both modes

Use the complete ReviewSwitch example in [the user guide](../UserContext.md). Pass a `FieldImplementation<T>` to the constructor for local behavior. A registered default via FieldImplementationRegistry applies by value type when the ordinary preparation path runs. An explicit implementation takes priority. A preparation function can inspect ExpressionParameters once, select a coercion strategy and provide prepared factories for the two modes. Keep mutable input state per presentation. With FlowUI.WinUI.Core.Component imported, `value.Lift().Implementation(implementation).Alt()` associates a custom editor with a lifted source. `Imp` is the short form.

When the accepted value differs from a native draft, restore it without firing a second user edit. Use Synchronize for label or input updates, especially for controls created by a factory. In non-editable mode provide a useful textual representation. Verify clone, replacement, disable during an edit, programmatic change and re-enable before relying on the editor.

## Prepare a constrained editor

This application-specific editor accepts percentages from 0 through 100. It deliberately uses two buttons for direct changes. The preparation step chooses one coercion rule shared by the read-only and editable modes. A domain that consumes additional lifted constraints should interpret those in the preparation callback.

```csharp
using System;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core.Component.Field;

public static class PercentEditor
{
    public static readonly FieldImplementation<int> Implementation =
        new(parameters => new PreparedFieldImplementation<int>(
            nonEditable: c => new UIText().Native(t => t.Text = $"{c.Value}%"),
            editable: c =>
            {
                var label = new UIText();
                c.Synchronize(() => label.Text.Value = $"{c.Value}%");
                return new UIStack(UIOrientation.Horizontal)
                {
                    new UIButton("Decrease", () => c.Edit(c.Value - 1)),
                    label,
                    new UIButton("Increase", () => c.Edit(c.Value + 1))
                };
            },
            coerce: value => Math.Clamp(value, 0, 100)));

    public static UIField<int> Build(int initial)
        => new UIField<int>(initial, implementation: Implementation);
}
```

Try 99, then Increase twice. The accepted values should be 100 and 100, with only one changed edit. Assigning -5 in code should produce zero without invoking OnEdited. Disable editing and verify the current percentage is still displayed.
