# Building interfaces with FlowUI.WinUI 3.0.0

Start with a tree of C# objects. A `UIStack` remembers which children you added. A `UIText` remembers its text. When FlowUI mounts the tree it creates WinUI controls, connects their events and keeps them synchronized. An event can change a single value without rebuilding the tree. This is the useful distinction behind almost every API in this guide.

**Try this first.** Build the counter below, type a new label, press Enter, then hide and show the details. The count belongs to the screen. The native controls showing it may come and go.

## Choose a host

Use an existing WinUI 3 project targeting `net10.0-windows10.0.19041.0` with C# 14 and a Windows x64 process. The library specifies minimum platform 10.0.17763.0. In the supplied .NET templates, update the existing FlowUI package reference to `3.0.0` and set `PublishTrimmed` to `false` for release publishing. Use the Windows App SDK version in the library project (2.7.0) as the baseline. Treat these as source-based setup instructions. The build was not rerun here.

**Before troubleshooting your first screen**, check the runtime. This source verifies the loaded Microsoft.UI.Xaml.dll before attaching layout support, even for ordinary controls. A package version alone cannot establish compatibility. The tested development configuration used Windows App Runtime 2.7.2.0 x64. See [the runtime check](topics/hosting.md) for the exact fingerprint and failure path.

### Standalone application

Use the Standalone template or a WinUI executable project with `<FlowUIStandalone>true</FlowUIStandalone>` and one entry point. The package target contributes the application definition. Remove a competing application definition and generated entry point. Put the following in Program.cs.

```csharp
using System;
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;

public static class Program
{
    [STAThread]
    public static void Main()
    {
        var window = new UIWindow()
            .Content(CounterScreen.Build())
            .Native(w => w.Title = "Review queue");
        var app = new UIApplication();
        app.Add(window);
        UIRuntime.Run(app);
    }
}
```

Add CounterScreen.cs in the same project.

```csharp
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;

public static class CounterScreen
{
    public static UIStack Build()
    {
        var count = new UIState<int>(0);
        var title = new UIState<string>("Reviewed");
        var root = new UIStack();
        var showDetails = new UIToggle(true);
        showDetails.OnToggled = _ => root.InvalidateConditions();

        root.Add(new UITextBox(title.Value)
        {
            OnTextCommitted = text => title.Value = text
        });
        root.Add(new UIText().Native(t =>
            t.Text = $"{title.Value} · {count.Value}"));
        root.Add(new UIStack(UIOrientation.Horizontal)
        {
            new UIButton("Review one", () => count.Value++),
            new UIButton("Reset", () => count.Value = 0)
        });
        root.Add(new UIText("Show details"));
        root.Add(showDetails);
        root.Add(new UIText("Enter commits the label. Escape cancels the edit.")
            .When(() => showDetails.IsOn.Value));
        return root.Native(panel => panel.Spacing = 8);
    }
}
```

The text callback reads two states, so either can refresh the text. The toggle changes eligibility through a separate evaluation pass. A changed value captured by `When` may need `InvalidateConditions()`. Call it after changing the value in an event. Keep predicates free of mutations. `UITextBox` updates its own text as you type. Its commit callback runs on focus loss or Enter in single-line mode when the baseline changed.

### Inside an existing window

Keep your application startup. Leave `FlowUIStandalone` off. In the window's XAML give a `ContentControl` the name `RootHost` and stretch both content alignments. After `InitializeComponent()` in the window constructor, use the same screen.

```csharp
var mounted = FlowUI.WinUI.Rendering.WinUIRenderer.Mount(CounterScreen.Build());
RootHost.Content = mounted;
Closed += (_, _) =>
{
    RootHost.Content = null;
    FlowUI.WinUI.Rendering.WinUIRenderer.Unmount(mounted);
};
```

Keep the returned host. Unmount it once, including when replacing a screen earlier than window close. An ordinary integrated mount lacks a FlowUI window layer host. Choose a FlowUI-managed window for ordinary window layers and foldouts.

## Read the tree as the layout

```csharp
var status = new UIText("Idle", name: "status");
var actions = new UIStack(UIOrientation.Horizontal);
var page = new UIStack
{
    new UIText("Batch review"),
    status,
    actions
};
actions.With(new UIButton("Start", () => status.Text.Value = "Running"))
       .With(new UIButton("Stop", () => status.Text.Value = "Stopped"));
```

The three direct children appear in declaration order. `With` returns the receiving container. `Add` returns the composed child and can return null. `Finish(child)` adds to the current container and returns its parent, which must exist. `page.Get("status")` retrieves a named child. Use `page["status"] = new UIText("Ready")` for structural replacement. The callbacks above still reference the original status object after a replacement. Prefer a property update when the logical role stays the same.

Each element can have one owner. To show the same number in two places, create two text elements reading one state. To relocate a child, use `source.Move(child, destination)`. To duplicate a declaration, use `Clone()` and check names and closure captures. Cloned callbacks can still update the original screen.

## Choose the smallest useful extension

| You need | Start with | Example |
|---|---|---|
| A few controls that always travel together | A function returning a fresh tree | CounterScreen.Build |
| A property on a WinUI control | `Native` or `UI<T>` | Set text wrapping or use a ProgressRing |
| Common presentation across descendants | A tagged stylesheet rule | Section headings |
| A domain value rendered in several screens | A solution | A reading with units |
| An editable domain value | A field implementation | Enabled or paused |
| A reusable control with its own state or subscriptions | Component or ContainerComponent | A compact status label |
| A large external hierarchy | UITreeView and paged operations | Files loaded on first open |

### A consistent visual style

```csharp
using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml.Controls;
using System.Linq;

public sealed class ReviewStyle : Stylesheet
{
    public ReviewStyle()
    {
        Rule<StackPanel>(s => s.Spacing = 6, "Separate review entries.");
        Rule<TextBlock>(t => t.FontSize = 20,
            e => e.Tags.Contains("heading"), "Identify section headings.");
    }
}
```

Apply it before mounting with `page.Stylesheet(new ReviewStyle())`. Mark a logical text element with `.Tag("heading")` before mounting. For a single preconfigured heading, use `new UIText("Results").Template(FlowUI.WinUI.Templates.TextTemplates.Heading)`. For a changing property read state inside `Native`. A stylesheet predicate is a structural filter. It does not observe every change to application data.

### A solution for a measurement

Suppose you have a temperature and a unit. A solution says what to build from that pair. This example keeps the choice local to one expression.

```csharp
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core.Component;
using FlowUI.WinUI.Core.Component.Solution;

public sealed record Reading(double Degrees, string Unit);

public static class ReadingView
{
    public static readonly SolutionDeclaration<Reading, UIText> Display =
        new("Review.Reading", r => new UIText($"{r.Degrees:0.0} {r.Unit}"));

    public static UIStack Build(Reading value)
    {
        var panel = new UIStack();
        panel.Add(SolutionExtensions.SetExplicit(value,
            (SolutionDeclaration)Display, deferred: true));
        return panel;
    }
}
```

With `FlowUI.WinUI.Core.Component.Solution` imported, set the application default with `SolutionRegistry.SetDefault(ReadingView.Display.Pattern, ReadingView.Display)` once during startup. Save the returned registration if you intend to remove it. `Register` alone gives a solution a name. Normal composition of a primitive produces a display, for example a string becomes a UIText and a bool becomes a UIIndicator.

### Editing values

```csharp
var quantity = new UIField<int>(2);
quantity.OnEdited = _ => SaveQuantity(quantity.Value);
quantity.Value = 3;
quantity.CanEdit = false;
```

Supply your own `SaveQuantity(int)`. A programmatic assignment updates the field. The callback is for changed edits through the UI path. `CanEdit` is a bool. Compare this with `UITextBox.CanEdit.Value`, which is backed by a UIProperty.

For a bounded numeric editor, import `FlowUI.WinUI.Core.Component` and add `(5).Lift().GreaterThanOrEqual(0).LessThanOrEqual(10).Alt()` to a stack. The numeric implementation uses a slider for this domain. `AltCommit()` changes submission timing when supported. It does not select an editor by itself.

A custom boolean presentation can use a button. The field owns the accepted value and chooses a factory for each mode.

```csharp
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Core.Component.Field;

public static class ReviewSwitch
{
    public static UIField<bool> Build()
    {
        var implementation = new FieldImplementation<bool>(
            nonEditable: c => new UIText().Native(t =>
                t.Text = c.Value ? "Enabled" : "Paused"),
            editable: c =>
            {
                var button = new UIButton();
                c.Synchronize(() => button.Text.Value =
                    c.Value ? "Pause" : "Enable");
                button.OnClick = () => c.Edit(!c.Value);
                return button;
            });
        return new UIField<bool>(true, implementation: implementation);
    }
}
```

`Synchronize` runs immediately and on field synchronization. `Edit` returns the value the field accepted. Use that value to correct a rejected or coerced edit. Changing editability can replace the entire presentation, so keep durable state outside the temporary control.

### A reusable component

```csharp
using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml.Controls;

public sealed class ReviewLabel : Component<ReviewLabel, TextBlock>
{
    public UIProperty<int> Count { get; }

    public ReviewLabel(int count = 0, string? name = null) : base(name)
        => Count = Property(nameof(Count), count, validate: n => n >= 0);

    protected override void Configure(ComponentContext<TextBlock> context)
        => context.Bind(Count, (text, n) => text.Text = $"{n} reviewed");

    protected override UIElement CreateClone() => new ReviewLabel(Count.Value);
}
```

Add a ReviewLabel like any other element. Update it with `label.Count.Value++`. Its public constructor works with no arguments. A component that observes native events also overrides `Connect` and pairs subscriptions with cleanup. See [custom controls and subroots](topics/components.md) for a two-way example.

## Layout and navigation

* A vertical `UIStack` gives each row its natural size. For a toolbar that should break into several lines, use `UIWrap(UIOrientation.Horizontal)`. `UIScrollViewer` supplies a vertical stack inside a scroll viewer.
* A `UIGrid` takes a rectangular array of distinct elements. Use `UIFlexGrid` for rectangular spans and weighted allocation. `UIGrid3D` accepts a third depth index and manages ordinary grid planes. The [layout examples](topics/layout.md) show all three.
* For a tree, put initial work in `OnInitialize`, lazy children in `OnFolderOpenedFirst` and later pages in `OnLoadMore`. Return a continuation only while another page exists. See [a complete paged tree](topics/tree.md).
* For reactive lists, retain the collection wrapper returned by composition. Change values through that wrapper or call `Resolve()` after an external change. A direct array write has no notification. See [collection behavior](topics/collections.md) before using arrays as fields.

## From a counter to a working screen

Imagine an inbox with a list of files, a preview and a panel for editing the selected item. Store the selected key and the accepted domain values outside the controls. Give each visible location its own declaration. The preview and the editor can both observe the same key. When the key changes, cancel the previous load and compare its key again before publishing the result. A late load for the previous item must never overwrite the current preview.

### Let the data choose a view

A solution builds a logical representation for a source. The declaration in ReadingView matches the exact Reading type. Use a pattern and SolutionContext for families of types. The normal lookup order is explicit choice, concrete default, general rule and null fallback. If two general rules both match, do not rely on registration order to settle the ambiguity. A solution returning an existing logical element must respect its identity and ownership. An unknown object can produce a diagnostic. Convert it deliberately to a safe string when that is the presentation you want.

When editing, first decide what Value means. A draft can be temporarily invalid. OnEdited is the boundary for a changed accepted field value. In a number editor the implementation can coerce a value, defer submission until release or use text for a type that cannot be represented precisely as double. A lifted primitive does not write through to its original local variable.

### Keep the right state alive

A stack of value editors can be easier to maintain than a general collection solution for a short list. In the following method body, each field writes back to the correct position.

```csharp
var limits = new[] { 12, 20, 40 };
var editors = new UIStack();
for (int i = 0; i < limits.Length; i++)
{
    int index = i;
    var field = new UIField<int>(limits[index]);
    field.OnEdited = _ => limits[index] = field.Value;
    editors.Add(field);
}
```

Rebuild these bindings when positions change. For ordinary display, adding the array directly produces a collection wrapper. A wrapper indexer change can rebuild its private content. A direct CLR array write cannot notify the wrapper. Call Resolve after external changes. A direct lower-rank collection field can be blank without an explicit implementation. A rank-three field has a specialized member-edit path.

Choose UIGrid for distinct cells, UIFlexGrid when several adjacent cells should belong to a single rectangular member, and UIGrid3D for depth. A layout declared with BoundsConfiguration.Auto respects natural measurement. Specify absolute lengths with BoundsExtent.Pixels. A bare numeric extent is relative. Moving an item changes its presentation. Use Relinquish when the parent should also get space back.

### Add a small command panel

In a FlowUI-managed window, create a fresh subtree for a foldout. Add only the foldout to your toolbar. Its layer already owns the options.

```csharp
var hideCompleted = new UIState<bool>(false);
var options = new UIFoldout("View", new UIStack
{
    new UIText("Hide completed"),
    new UIToggle(false, value => hideCompleted.Value = value)
});
options.Animation.Value = FoldoutAnimation.Fade;
options.AnimationDuration.Value = System.TimeSpan.FromMilliseconds(140);
options.DismissOnEscape.Value = true;
```

Read hideCompleted.Value in a tracked display callback or invalidate conditions after changing it if it controls participation. Use a logical tag and a stylesheet for stable roles. Attach one sheet to the unmounted root, window or application. A parentless root declaration takes precedence. A ReactiveTemplate selector observes state. Its chosen template applies passively. Reset any changed visual properties when switching back.

### Where the reusable part belongs

A wrapper such as `new UI<Microsoft.UI.Xaml.Controls.ProgressRing>()` supplies a native leaf. Use Native for display properties. For repeated user interaction, a custom component can bind its own UIProperty during Configure and attach an event in Connect. Use context.Subscribe with both add and remove operations. Context.Bind applies immediately and marks its synchronization interval. Ignore echoed user events during that interval. Context.React tracks several inputs. ContainerComponent adds CreateChildHost for native child placement. A private subroot requires acquisition and owner-authorized mounting. See [the component patterns](topics/components.md) for complete examples.

Keep asynchronous callbacks and subscribed events tied to the relevant session. For a large tree, return `new TreeLoadResult(false, nextToken)` until finished and `new TreeLoadResult(true)` at the end. Add a page of local keys through the operation context. A single string may be a path, while a batch contains local sibling keys. Read the file selection in OnSelectionChanged and allow a cleared selection. Paging controls how many native nodes are materialized. A cache is the application's responsibility.

## When something goes wrong

| Symptom | First check |
|---|---|
| A label never changes | Read the state inside the native callback. A string created once is a snapshot. |
| A hidden group stays visible | Invalidate conditions after updating external state and check which children count toward the constraint. |
| An element already belongs to a container | Look for reused instances, including content acquired by a collection, field or layer. |
| An empty field appears | Check the declared type and implementation. One- and two-dimensional collection fields need special care. |
| A control works once but fires twice later | Check event cleanup across mount, eligibility changes and remount. |
| A release build fails before the UI appears | Check the loaded native binary, process architecture, bootstrap mode and trimming. |

Continue with the [user glossary](UserGlossary.md) or [complete index](Glossary.md). The [source review](Review.md) documents the limits of this snapshot.
