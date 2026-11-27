# FlowUI.WinUI 1.0.0 — LLM consumer context

This document is a version-specific contract for generating and modifying applications using FlowUI.WinUI. Treat the API and constraints below as authoritative for this version; do not invent fluent methods, components, binding syntax or lifecycle features. Native WinUI APIs remain available where explicitly exposed. This is a consumer guide, not a framework implementation guide.

## 1. Environment and mental model

FlowUI is a C# declarative logical UI composition framework backed by WinUI 3. The logical object tree owns identity, composition, properties and declarations; native controls are temporary representations. Construct logical objects, declare their behavior and presentation, then mount them. Modify logical objects rather than rebuilding native controls unnecessarily. Use native configuration for presentation or native capabilities not represented by the logical API.

Package: `FlowUI.WinUI`, version `1.0.0`; target `net10.0-windows10.0.19041.0`, minimum platform `10.0.17763.0`, C# 14, Windows App SDK 2.7.0. Requires a correctly configured WinUI executable and UI thread. This is not a cross-platform renderer or a replacement for the Windows App SDK.

Common imports (select those needed):

```csharp
using System;
using System.Linq;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Rendering;
using FlowUI.WinUI.Templates;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using FlowElement = FlowUI.WinUI.Core.UIElement;
```

`UIElement` is ambiguous with `Microsoft.UI.Xaml.UIElement`; use the alias or fully qualified name. Core contains all composition, conditional, presentation and cloning extensions. Built-in components are in Components; built-in template keys in Templates; renderer in Rendering. There is no implicit requirement to use a logical application or window: a detached logical element can be mounted into an existing WinUI host.

## 2. Composition and identity

`UIElement` is the logical base, implements `INotifyPropertyChanged`, derives from `DynamicObject`. Public members: `string? Name`, `UIContainer? Parent` (read-only to consumers), `UIWindow? Window`, `UIApplication? Application`, `bool IsMounted`, `bool IsEligible`, `Func<bool>? Predicate`, `IReadOnlyCollection<string> Tags`, `PropertyChanged`, `Remove()`, `InvalidateConditions()`, `EvaluatePredicate()`, `AddTag(string): bool`, `RemoveTag(string): bool`, `ClearTags()`. `.Tag("role")` adds a tag and returns the original concrete element. Tags are case-sensitive, unique, nonblank; names are optional and sibling names must be unique (ordinal comparison). Names are not global IDs. Tags describe semantic roles, not native control types.

`UIContainer(string? name = null)` extends UIElement and implements `IEnumerable<UIElement>`. `Children` is a `UIElementCollection` (observable collection with ownership enforcement). `Add(UIElement)` returns the container; concrete container components return their own type. `Remove(UIElement)` returns bool; `Clear()` returns void. Use `Children.Insert`, `RemoveAt`, `Move`, index replacement and enumeration for ordered operations. String indexer `container["name"]` finds a direct child or returns null; assignment inserts or replaces by name, naming the assigned element accordingly. Null assignment is not removal. Replacement preserves the existing position. Dynamic member access has the same named-child scope; missing dynamic members fail binding, and real CLR member names take precedence. Cast indexer results to their actual component type before accessing component-specific properties.

```csharp
var heading = new UIText("Initial", name: "Heading");
var root = new UIStack(name: "Root")
    .Add(heading)
    .Add(new UIButton("Change", () => heading.Text.Value = "Updated"));
root["Status"] = new UIText("Ready");
dynamic named = root;
named.Status = new UIText("Running");
((UIText)root["Status"]!).Text.Value = "Done";
```

Collection initializers are also supported: `new UIStack { new UIText("A"), new UIText("B") }`. Mix fluent, indexed, dynamic and initializer syntax as useful; they operate on the same tree. There is no recursive name search built into the indexer.

Ownership: one logical parent per element; no cycles, duplicate sibling names, independently mounted roots as children, or window-owned roots as children. An element cannot be added to a second owner without explicit removal or transfer. A stylesheet-declaring root cannot become a child. Native representation is not ownership. Ineligible children remain in the logical collection. Do not assume `IsMounted` means a native control currently exists: descendants of a mounted root can be ineligible or have failed rendering.

Transfer: `source.Move(element, destination, int? index = null)` on UIContainer returns source; moves within the same container or across containers. Default destination position is the end. The element must belong directly to source. Cross-container moves preserve logical identity but may recreate native representation. Failures are not guaranteed atomic across both containers; rollback is best effort. Do not use transfer as a transaction mechanism.

## 3. Built-in components

Constructor signatures below omit the common `public` modifier. All listed logical properties are `UIProperty<T>` unless stated otherwise; read/write through `.Value`. Native types identify the argument to `.Native` and the exact template/stylesheet matching type.

| Component / constructor | Native type | Logical properties and callbacks |
|---|---|---|
| `UIText(string text, string? name = null)` | TextBlock | `Text: string` |
| `UIButton(string text, Action? onClick = null, string? name = null)` | Button | `Text: string`; `Action? OnClick` |
| `UIToggle(bool isOn = false, Action<bool>? onToggled = null, Action? onToggledOn = null, Action? onToggledOff = null, string? name = null)` | ToggleSwitch | `IsOn: bool`; callbacks `OnToggled`, `OnToggledOn`, `OnToggledOff`; `SetFromUI(bool)` |
| `UIProgress(double value = 0, bool isIndeterminate = false, string? name = null)` | ProgressBar | `Value: double` (clamped 0–100), `IsIndeterminate: bool` |
| `UISlider(double value = 0, double minimum = 0, double maximum = 100, Action<double>? onEdited = null, string? name = null)` | Slider | `Value`, `Minimum`, `Maximum: double`; `Action<double>? OnEdited`; `SetFromUI(double)` |
| `UIStack(UIOrientation orientation = UIOrientation.Vertical, string? name = null)` | StackPanel | `Orientation: UIOrientation` (`Vertical`, `Horizontal`); container |
| `UIExpander(string header = "", string? name = null)` | Expander | `Header: string`, `IsExpanded: bool` (initially true); container |
| `UIScrollViewer(string? name = null)` | ScrollViewer | container; vertical auto, horizontal disabled by default |
| `UI<T>(string? name = null)` where `T : FrameworkElement, new()` | T | native wrapper, no logical child host or built-in logical properties |

Callbacks are ordinary assignable delegates, not UIProperty values. Slider bounds must satisfy minimum <= maximum; values are coerced into range. Update bounds in an order that preserves the invariant. Toggle and slider user-edit callbacks are invoked by their `SetFromUI` paths on actual logical value changes; programmatic property assignments are not a substitute for user-edit callbacks. Expander synchronizes native expanding/collapsing with its logical property. Expander and ScrollViewer host children in an internal StackPanel; their native Content is framework-managed. UIStack owns its native Children. Do not overwrite these hosts through Native.

`UIField` exists but is unfinished: it has logical `object? Value`, `bool IsReadOnly`, `Action<object?>? OnEdited`, `SetFromUI(object?)`, but no renderer. Do not generate UIField for production UI. Use native wrappers or custom components instead. There are no built-in UIGrid, UITextBox, UIImage, UIComboBox, UIList or generic layout DSL in this version.

```csharp
var input = new UI<TextBox>().Native(x => x.Header = "Search");
var progress = new UIProgress();
var slider = new UISlider(onEdited: value => progress.Value.Value = value);
var section = new UIExpander("Settings") { IsExpanded = { Value = false } };
section.Add(input).Add(slider).Add(progress);
```

## 4. Reactivity and native configuration

`UIState<T>(T value)` is independent shared reactive state. `UIProperty<T>` is component-owned logical state, created by protected `Property<T>(string name, T value, Func<T,bool>? validate = null, Func<T,T>? coerce = null, Action<T>? onChanged = null)`. Property names must be unique per owner. `UIProperty<T>` exposes `Name`, `Value`, `Coerce()`. Validation precedes coercion; invalid values throw. Equality suppresses redundant updates. Assignments notify synchronously; notification failures can aggregate and do not roll back committed values.

`Native(Action<TNative> configure, params string[] properties)` returns the concrete logical component. The action runs at render time and is reactive: reads of UIState.Value and UIProperty.Value establish dependencies automatically. Dependencies are refreshed on each execution. Optional property names refer to explicit logical PropertyChanged triggers on the target, not native dependency property names. Ordinary fields and arbitrary INotifyPropertyChanged objects are not automatically tracked. Use logical state for changing values; keep presentation actions synchronous and free of logical mutations.

```csharp
var count = new UIState<int>(0);
var view = new UIStack()
    .Add(new UIText("").Native(x => x.Text = $"Count: {count.Value}"))
    .Add(new UIButton("Increment", () => count.Value++));
```

For ordinary component text, prefer `text.Text.Value = ...` to writing native Text; the above illustrates derived presentation. Native actions and logical bindings can both write a native property; avoid competing writers unless intentional. Native actions may execute repeatedly; do not attach events, allocate accumulating resources, or append children in them. Use component lifecycle subscriptions for event wiring. No automatic undo of previous native assignments.

`ReactiveEffect(Action)` implements IDisposable; call `Run()` for initial execution, `Dispose()` to unsubscribe when finished. `ReactiveEffect.Untracked(Action)` and `Untracked<T>(Func<T>)` suppress dependency tracking, not write restrictions. Actual state changes during reactive execution and recursive effect execution are unsupported and throw. Perform state changes from event handlers or explicit application operations, not effects. Effects are synchronous, not a dispatcher or async scheduler. Use the UI dispatcher for background results; mounted elements enforce thread affinity, and subscribed UIState writes are restricted to the owning thread. Do not rely on untracked reads as thread-safety guarantees.

## 5. Conditional composition

`.When(Func<bool>)` adds a predicate; repeated calls combine with AND. Containers additionally support:

- `.Require(Func<bool>)`
- `.Require(Func<int,int,bool>)` (eligible count, total count)
- `.Require(Func<IReadOnlyList<UIElement>,bool>)` (logical children)
- `.RequireAny()`, `.RequireAll()`, `.RequireNone()`, `.RequireExactly(int)`, `.RequireAtLeast(int)`, `.RequireAtMost(int)`; counts must be nonnegative.

Repeated requirements combine with AND. Direct `Predicate` and `Constraint` assignment replaces the declaration; Constraint type is `Func<IReadOnlyList<UIElement>,int,int,bool>?`. Evaluation is bottom-up; child eligibility is determined before container constraints, and constraints run only if the container predicate succeeds. Empty RequireAll and RequireNone are true; RequireAny is false. Eligibility is not native Visibility and does not delete logical children. Ineligible subtrees have no active native representation. Becoming eligible recreates representation with current logical values.

Predicates/constraints must be synchronous, pure, and must not mutate composition or recursively evaluate conditions. Mounted structural changes and predicate/constraint changes trigger evaluation; changing external UIState does NOT automatically invalidate conditions. Explicitly call `InvalidateConditions()` on a mounted element/root after changing relevant external state. `ConditionalEvaluator.Evaluate(UIElement)` is the explicit evaluator; do not invoke inside predicates. Before mounting, eligibility may not yet reflect declarations.

```csharp
var show = new UIState<bool>(true);
var root = new UIStack();
root.Add(new UIText("Details").When(() => show.Value));
root.Add(new UIButton("Toggle", () =>
{
    show.Value = !show.Value;
    root.InvalidateConditions();
}));
```

## 6. Presentation: templates, scopes, stylesheets

Presentation is separate from logical composition. Prefer semantic tags and centralized stylesheet conventions over repeating local styling. All matching rules execute in declaration order; no CSS specificity, inheritance by native base type, or automatic reversal. Matching uses exact declared native type. Order at render: component Configure/bindings, effective stylesheet, ancestor-first template scopes (including target), local Native/Template declarations in declaration order, component Connect. Container child synchronization precedes container Configure. Later reactive updates may overwrite earlier presentation values.

### Templates

`TemplateKey<TNative>(string Name)` is a typed key. `TemplateRegistry.Register<TNative>(string name, Action<TNative> configure)` registers and returns a key; `Get<TNative>(string)` or `Get(key)` returns the action. Registry is global; duplicate type/name registrations fail. Register once, preferably static readonly fields. Initialize custom template classes before string lookup. Built-ins:

- `StackTemplates.Compact`: spacing 4; `Indented`: left padding 12; `Inline`: horizontal, spacing 12.
- `TextTemplates.Heading`: font size 18, SemiBold; `Subheading`: SemiBold; `Caption`: font size 12.

`.Template(key)` or `.Template("Name")`, optionally followed by `Func<FlowElement,bool> predicate`, applies a passive local template. `.TemplateScope(key)` or `.TemplateScope((TNative native) => ...)`, optionally with a logical predicate, applies passive rules to matching representations within that logical subtree, including the declaring element. Scope predicates receive the target, not the scope owner. `.ReactiveTemplate(() => key)` or `.ReactiveTemplate(() => Action<TNative>)` tracks the selector, executes selected action untracked. No reset when selection changes: each alternative should set all properties it needs to replace. Ordinary templates/scopes are passive, not re-evaluated on state/tag/name changes; remount to reapply them. No automatic restyling of existing native controls when adding declarations.

```csharp
var root = new UIStack()
    .Template(StackTemplates.Compact)
    .TemplateScope(TextTemplates.Caption, e => e.Tags.Contains("Caption"))
    .Add(new UIText("Title").Template(TextTemplates.Heading))
    .Add(new UIText("Details").Tag("Caption"));
```

### Stylesheets and conventions

Subclass `Stylesheet`. Register rules in its constructor using protected overloads:

```
Rule<TNative>(Action<TNative> configure, string explanation)
Rule<TNative>(Action<TNative> configure, Func<UIElement,bool> predicate, string explanation)
Rule<TNative>(TemplateKey<TNative> key, string explanation)
Rule<TNative>(TemplateKey<TNative> key, Func<UIElement,bool> predicate, string explanation)
```

Each returns `Convention`. Nonblank explanations required by default; `base(false)` explicitly disables mandatory convention documentation and permits corresponding overloads without explanation (return void). Prefer documented rules. `Convention` exposes Order, NativeType, TemplateName, HasPredicate, Explanation, Data; `.AddData(object)` appends supplementary data. `Stylesheet.ConventionsEnabled`, `.Conventions` expose metadata; `ConventionDocumentation.Generate(stylesheet)` produces Markdown from recorded conventions (not arbitrary Data or executable predicate details). Explanations should state applicability and design intent accurately enough for another developer or LLM to follow.

```csharp
public sealed class AppStyles : Stylesheet
{
    public AppStyles()
    {
        Rule<StackPanel>(x => x.Spacing = 8,
            "Use consistent vertical spacing for content stacks.");
        Rule(TextTemplates.Heading, e => e.Tags.Contains("Heading"),
            "Use heading typography for section titles.");
        Rule<StackPanel>(x => x.Padding = new Thickness(16),
            e => e.Tags.Contains("Page"), "Inset page content by 16 DIPs.");
    }
}
```

Apply `.Stylesheet(instance)` to a detached logical root container, closed UIWindow, or UIApplication with no open windows. One declaration per owner, no replacement/clear API. Root declaration wins over window declaration, which wins over application declaration; nearest stylesheet replaces the entire inherited stylesheet, not individual rules. Stylesheet identity is reference identity. Open windows cannot be transferred/attached/detached between logical applications if the effective stylesheet reference would change. A root declaring a stylesheet cannot become a child. Rules are passive; predicates receive logical targets and can inspect Parent, Name, Tags, Children, etc. Do not mutate state/tree in rules or predicates. Use shared stylesheet instances deliberately; do not assume two instances of the same class are equivalent.

## 7. Custom components

Use `Component<TSelf,TNative>` for leaves and `ContainerComponent<TSelf,TNative>` for logical child hosts. TSelf must match the component type; TNative derives from FrameworkElement. Override `protected TNative Create()`, optionally `protected void Configure(ComponentContext<TNative> context)` and `protected void Connect(ComponentContext<TNative> context)`. Create returns a fresh native control. Configure establishes logical bindings and reactive behavior; Connect wires native events after initial presentation. Use `Property` for logical state and ordinary delegates for callbacks.

`ComponentContext<TNative>` exposes `Native`, `IsSynchronizing`, `Bind<T>(UIProperty<T>, Action<TNative,T>)`, `React(Action<TNative>)`, `Subscribe(Action subscribe, Action unsubscribe)`, `OnCleanup(Action cleanup)`. Bind only properties owned by this component; it immediately applies value and synchronously follows changes, untracked. IsSynchronizing is true during binding updates, useful to suppress native event feedback. React tracks shared or component state. Subscribe registers cleanup before attaching; always use matching handlers for attach/detach. Context is valid only during its native lifetime and on owning UI thread. Do not retain it for later use after unmount.

```csharp
public sealed class UICounter : Component<UICounter, Button>
{
    public UIProperty<int> Count { get; }
    public UICounter(int count = 0, string? name = null) : base(name)
        => Count = Property(nameof(Count), count);

    protected override Button Create() => new();
    protected override void Configure(ComponentContext<Button> context)
        => context.Bind(Count, (native, value) => native.Content = $"Count: {value}");
    protected override void Connect(ComponentContext<Button> context)
    {
        RoutedEventHandler handler = (_, _) => Count.Value++;
        context.Subscribe(() => context.Native.Click += handler,
                          () => context.Native.Click -= handler);
    }
    protected override FlowElement CreateClone() => new UICounter(Count.Value);
}
```

Container components additionally override `protected IChildHost CreateChildHost(TNative native)`. `ChildHost.Panel(Panel panel)` adapts a panel whose children are exclusively framework-managed. Custom `IChildHost` implements `void Insert(int index, FrameworkElement child)` and `void Remove(FrameworkElement child)`; indices refer to represented children, not all logical children. Do not create or render logical children manually in Configure. Example:

```csharp
public sealed class UIHorizontal : ContainerComponent<UIHorizontal, StackPanel>
{
    public UIHorizontal(string? name = null) : base(name) { }
    protected override StackPanel Create() => new() { Orientation = Orientation.Horizontal };
    protected override IChildHost CreateChildHost(StackPanel native) => ChildHost.Panel(native);
    protected override FlowElement CreateClone() => new UIHorizontal();
}
```

## 8. Cloning

`.Clone()` preserves concrete logical type for elements, windows and applications. Creates independent logical objects and child collections, copies names/tags, predicates/constraints, local native/template declarations, scopes and stylesheet references. Built-in logical property values are copied into fresh property objects; native controls, active subscriptions, mount state and thread affinity are not copied. Delegates, captured state, stylesheet instances and reference-valued property contents may remain shared. Cloning is not arbitrary deep object graph duplication or callback rebinding.

Custom components must override `protected FlowElement CreateClone()` returning a fresh detached object of exactly the same concrete type, with component-specific property values and callbacks copied as desired. Do not copy children yourself: framework clones container composition. Default implementation throws NotSupportedException. A cloned window is closed, retains factory/declarations and cloned root, not the existing native window. Cloned applications contain cloned windows and activation policy.

## 9. Hosting and lifecycle

### Integrated WinUI application

Use normal WinUI App.xaml with XamlControlsResources and existing Window/Page/UserControl. Add package reference without FlowUIStandalone. On UI thread mount a detached root using `WinUIRenderer.Mount(FlowElement): FrameworkElement`. Assign returned host to native content. Retain that returned host for `WinUIRenderer.Unmount(FrameworkElement)`. Explicitly unmount when the host lifetime ends; merely removing native content does not guarantee FlowUI cleanup. Do not mount a child or a window-owned root independently. Mount returns a host even when logical root is ineligible. Mount and unmount require the UI thread.

```csharp
var root = new UIStack().Add(new UIText("Integrated FlowUI"));
var mounted = WinUIRenderer.Mount(root);
RootHost.Content = mounted; // existing native ContentControl
// On host teardown, once:
WinUIRenderer.Unmount(mounted);
RootHost.Content = null;
```

For reloadable controls pair Loaded/Unloaded carefully; prevent duplicate mounts, release the previous host, and remount when appropriate. Do not use UIRuntime.Run in an already running WinUI application.

### Standalone application

Use a correctly configured WinUI executable project or FlowUI standalone template. Package reference and opt-in:

```xml
<PropertyGroup>
  <FlowUIStandalone>true</FlowUIStandalone>
</PropertyGroup>
<ItemGroup>
  <PackageReference Include="FlowUI.WinUI" Version="1.0.0" />
</ItemGroup>
```

The package's buildTransitive targets link the bootstrap App.xaml and App.xaml.cs into the consumer and disable generated Main. Do not also define a competing App.xaml/application entry point. UIRuntime is compiled into standalone consumer, not a normal library type available to integrated consumers. The bootstrap supplies XamlControlsResources. A complete entry point (with standard imports above and `using Microsoft.UI.Xaml.Media;`):

```csharp
public static class Program
{
    [STAThread]
    public static void Main()
    {
        var app = new UIApplication("Example")
            .Add(new UIWindow("Main")
                .Content(new UIStack().Add(new UIText("Hello FlowUI")))
                .Native(w => { w.Title = "Example"; w.SystemBackdrop = new MicaBackdrop(); }));
        UIRuntime.Run(app);
    }
}
```

Run starts native application once per process, on STA, and activates logical app on launch. Do not call again or from an existing native application. `UIRuntime.Exit()` delegates to `RuntimeHost.Exit()` (native application exit, not guaranteed graceful logical cleanup). `RuntimeHost.Run(UIApplication, Func<UIApplication, Microsoft.UI.Xaml.Application>)` is the lower-level bootstrap hook; ordinary consumers should use provided standalone bootstrap or integrated mounting instead. RuntimeHost.Exit requires existing native application; invoke on UI thread.

### Logical windows

`UIWindow(string? name = null)` has Name, Root (`UIContainer?`), NativeWindow (`Window?`, read-only), IsOpen, Application (ownership managed by UIApplication). `.Content(UIContainer)` assigns singular root; Root can be set null to clear. `.Factory(Func<Window>)` configures native creation; `.Native(Action<Window>)` declares reactive native configuration; `.Wrap(Window)` immediately attaches an existing native window. Configure factory/native declarations while closed, before Wrap. Existing native window must be on UI thread, unowned and have no competing content when mounting root. Use fresh windows from factory. `Open(bool activate = true)`, `Activate()`, `Close()` manage native lifecycle. Open/activate an already open window does not create a second representation. Closing releases native representation but preserves logical root; reopening creates a new native window using factory. Wrapping does not automatically set a factory for reopening the same native object. NativeWindow may be null before opening/after close. Do not directly replace NativeWindow.Content; use Root/Content. Root replacement can remount and has best-effort recovery on failure.

`window["Name"]` and dynamic member access forward to the direct children of Root. Missing root yields null on indexed lookup; indexed assignment without root throws. No window collection initializer or window.Add API: use Content or Root. `sourceWindow.Move(element, destinationWindow, int? index = null)` moves a non-root element into destination root; both windows must belong to the same logical application (or both unowned). Returns source. A root is not movable as an ordinary child.

### Logical applications

`UIApplication(string? name = null)` is a logical window collection, not Microsoft.UI.Xaml.Application. Public `Name`, read-only `Windows: IReadOnlyList<UIWindow>`, `ActivationPolicy`, `Add(UIWindow): UIApplication`, `Remove(UIWindow): bool`, `Clear()`, enumeration, string indexer and dynamic named-window access. Add/remove/replace manage ownership, not native opening/closing. Close a window explicitly if you intend to dispose its representation. Sibling window names unique, unnamed windows allowed. `.Activation(WindowActivationPolicy)` returns app; enum Manual, FirstWindow (default), AllWindows. `Activate()` applies policy; `Close()` closes owned windows. `sourceApp.Move(window, destinationApp)` transfers ownership and returns source; preserves open state, subject to stylesheet identity and thread/lifecycle checks. No global logical application registry or implicit shutdown coordinator.

```csharp
var app = new UIApplication("Example")
{
    new UIWindow("Main") { Root = new UIStack() },
    new UIWindow("Tools").Content(new UIStack())
};
app.Activation(WindowActivationPolicy.FirstWindow);
app["Main"]!["Heading"] = new UIText("Main window");
// Once native runtime is running, on UI thread:
// app["Tools"]!.Open();
```

Logical window/application thread affinity persists after native close. Lifecycle operations reject reentrant ownership/lifecycle mutations. Do not close or replace windows inside their native configuration callbacks. Activation and multi-window closure are not all-or-nothing transactions. Closing the last native window may terminate the WinUI process. Use native application lifetime policy where needed.

## 10. Rendering errors and practical limits

`WinUIRenderer.ErrorMode` is a global `RenderErrorMode` (default Show): Show displays an error representation, Closable displays a closable error representation, Hide uses a collapsed representation, Skip omits failed representation, DeferredDelete schedules removal of a failed child. Deferred deletion is not immediate and does not provide a general root deletion mechanism. Render failure is not necessarily propagated as an exception to Mount; inspect visible errors and verify intended UI. Structural, ownership, conditional and lifecycle failures can still throw. Cleanup attempts registered actions and may aggregate errors. Do not assume arbitrary custom native hosts or callback failures can be rolled back perfectly.

Use WinUI dispatcher for async results; avoid async void except native event boundaries with explicit error handling. No built-in data virtualization, async condition engine, general two-way binding DSL, automatic collection-to-view mapping, cross-platform backend, universal field renderer, graceful shutdown coordinator, or automatic stylesheet reapplication. Do not claim trimming/AOT compatibility from this API. Native wrappers can use existing WinUI controls but do not automatically become FlowUI containers. Use custom container components for framework-managed child composition.

## 11. Generation and modification checklist

1. Identify hosting mode and preserve existing application lifetime. Use the package/template appropriate to it.
2. Build logical structure with existing components and named children. Prefer typed references for frequently updated components; use tags for presentation roles.
3. Represent mutable values with UIProperty or UIState; update `.Value` from event handlers. Explicitly invalidate structural conditions.
4. Centralize repeated styling in documented stylesheet rules. Use local Native for genuinely local presentation/native capabilities; do not override managed content or create accumulating side effects.
5. Use existing custom components or implement the public component contracts rather than changing framework internals. Register cleanup for every native subscription/resource. Implement cloning only with fresh logical instances.
6. Respect one-owner composition, UI thread affinity, explicit transfers, and mount/unmount symmetry. Do not confuse native and logical elements.
7. Check actual constructor order, generic types, namespaces and nullable lookup results. Use named arguments where positional ambiguity exists. Do not invent API names or promise unsupported behavior.
8. For a modification request, preserve unrelated composition, conventions and behavior; avoid unnecessary rewrites. Ask for missing consumer code or conventions when necessary. Distinguish source-derived guarantees from recommendations and unverified runtime assumptions.

This context describes the frozen 1.0.0 source API, not a claim that every possible application or platform configuration has been tested. Examples are illustrative consumer code; application project configuration and native resource availability must be verified in the actual WinUI environment.
