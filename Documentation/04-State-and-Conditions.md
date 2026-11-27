# State, reactivity and conditions

[Documentation index](README.md)

## Logical properties and shared state

A UIProperty belongs to a component. Changing its Value updates its bindings. UIState is independent shared state, useful when multiple elements depend on one value.

```csharp
var count = new UIState<int>(0);
var root = new UIStack()
    .Add(new UIText("").Native(x => x.Text = $"Count: {count.Value}"))
    .Add(new UIButton("Increment", () => count.Value++))
    .Add(new UIButton("Reset", () => count.Value = 0));
```

Native actions run at render time and track UIState.Value and UIProperty.Value reads. Dependencies are refreshed on subsequent executions. Ordinary fields are not automatically tracked. Native actions can also specify logical property names as explicit notification triggers.

Keep reactive actions synchronous and free of logical mutations. Do not subscribe to events repeatedly inside a reactive action. Prefer a component's logical property for ordinary updates, and use Native for derived presentation or native-specific settings. Avoid two competing writers for the same native property.

Values notify synchronously; equal assignments are suppressed. Validation precedes coercion. Exceptions from notification handlers do not necessarily undo a committed value. Perform UI-affecting work on the owning UI thread; marshal asynchronous results back to it.

## Conditional composition

A condition determines whether a logical element is eligible for native representation. The element remains in the logical tree even when it is ineligible.

```csharp
var visible = new UIState<bool>(true);
var root = new UIStack();
root.Add(new UIText("Details").When(() => visible.Value));
root.Add(new UIButton("Toggle details", () =>
{
    visible.Value = !visible.Value;
    root.InvalidateConditions();
}));
```

Unlike reactive Native actions, structural conditions do not automatically track external state. Explicitly invalidate after changing a dependency. Mounted structural changes and predicate or constraint changes trigger evaluation. Predicates must be synchronous and must not mutate the tree or recursively evaluate conditions.

## Container constraints

Constraints operate on the eligibility of direct logical children, evaluated bottom-up.

```csharp
var results = new UIStack().RequireAtLeast(1);
results.Add(new UIText("Result"));
```

Use RequireAny, RequireAll, RequireNone, RequireExactly, RequireAtLeast or RequireAtMost. Require also accepts a parameterless predicate, an `(eligible, total)` count predicate or a predicate over the read-only child list. Repeated When or Require declarations combine with AND. RequireAll is true for an empty container; use RequireAny as well if emptiness is invalid.

Eligibility is not ownership, and IsMounted does not guarantee a native representation exists. Conditions may not be evaluated before mounting.

Next: [Presentation](05-Presentation.md).
