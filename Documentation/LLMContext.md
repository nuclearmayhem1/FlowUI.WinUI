# FlowUI.WinUI 3.0.0 · Application authoring context

Use this document to explain the framework, generate C# interfaces and extend them through supported public contracts. It describes the supplied 3.0.0 source. Earlier 1.0.0 material predates the current solution, field, tree, overlay and layout paths. Treat the user's installed version and declarations as decisive if they differ.

## Answering an application request

1. Identify the host, logical owner of each subtree, source of truth for each changing value, lifetime of every subscription and desired edit commitment. Preserve the user's existing composition style. If a screen already has a root, give the insertable logical subtree and its imports.
2. Generate a readable hierarchy with collection initializers. Keep related children together. Use a local for shared state or a control that will change. Prefer a centralized stylesheet for repeated appearance and Native for targeted integration. Use dedicated components when available.
3. Check overload resolution with the static type of the source. Separate compile-time type, solved logical result, wrapper and actual native control. A declaration cannot be parented twice. Ensure callback closures still address the current declaration.
4. For diagnostics ask first which stage failed. Compilation, logical composition, predicate evaluation, native render, asynchronous completion and process activation have different failure modes. Preserve the first inner exception. State which examples were actually run.
5. Generate only APIs present here or confirmed by the source. There is no assumption of XAML data binding on logical objects, automatic model observation, cross-platform support, a built-in arbitrary object inspector, a general TreeView search engine or a FlowPattern subsystem.

## Imports and host

| Namespace | Responsibilities |
|---|---|
| FlowUI.WinUI.Core | UIElement, UIContainer, UIField, UIState, UIProperty, components base classes, context, child hosting, bounds, styles, tree data, windows and conditional extensions |
| FlowUI.WinUI.Components | Controls including UI<T>, UIStack, grids, wrappers, UITreeView, UIFoldout and UILayer |
| FlowUI.WinUI.Core.Component | Lift, explicit-expression helpers, ExpressionParameters and member geometry |
| FlowUI.WinUI.Core.Component.Solution | SolutionDeclaration, SolutionPattern, SolutionRegistry, SolutionContext and normalized structure |
| FlowUI.WinUI.Core.Component.Field | FieldImplementation, PreparedFieldImplementation, FieldContext and defaults |
| FlowUI.WinUI.Core.Components | NativeBinding<T> with plural Components |
| FlowUI.WinUI.Solutions and FlowUI.WinUI.Templates | Built-in solution declarations and template presets |
| FlowUI.WinUI.Rendering | WinUIRenderer and render error policy |

Alias `using FlowElement = FlowUI.WinUI.Core.UIElement;` if importing Microsoft.UI.Xaml. Use the native type explicitly for WinUI APIs. Source baseline is C# 14, net10.0-windows10.0.19041.0, minimum platform 10.0.17763.0, UseWinUI, Windows App SDK 2.7.0, x64. For the supplied templates change the package from 1.0.0 to 3.0.0, target x64 and disable publishing trims pending validation.

**Deployment constraint.** Normal rendering attempts native layout attachment. The supported profile checks Windows x64 and Microsoft.UI.Xaml.dll image size 0xE83000 and SHA-256 `92F7B9B7FD0A26368C6A28AFB34697A80AB88349032A701C86BCF89009916D76`, followed by target-specific safeguards. A nominal runtime version cannot guarantee compatibility. Never advise bypassing the guard.

Standalone package consumers set FlowUIStandalone true and provide one STA Main. The target injects App.xaml and its code-behind. UIApplication activation defaults to FirstWindow, with Manual and AllWindows available. UIWindow.Content expects a UIContainer. Integrated apps keep their existing WinUI entry point. Mount a parentless logical root on the UI thread and assign the returned host to native content. Detach it and call WinUIRenderer.Unmount with that host on replacement or close. Ordinary layers require an owning FlowUI window. Treat compound controls with private roots as single-presentation declarations. Use a fresh factory per simultaneous surface.

## Decision table

| Need | Correct starting point |
|---|---|
| Label | UIText.Text.Value. A raw string composed by Add creates a display snapshot. |
| Button | UIButton(string, Action, …). OnClick is a callback property. |
| Boolean | UIToggle.IsOn.Value and OnToggled(bool) for input. UIIndicator.IsOn is a direct bool for display. |
| Input | UITextBox.Text.Value, OnTextChanged, OnTextCommitted. UINumberBox and UISlider expose doubles. |
| Choice | UIComboBox<T> with a stable IReadOnlyList, SelectedIndex.Value, -1 for none, ItemFormatter and OnSelectionCommitted. |
| Image or progress | UIImage.Source.Value is a native ImageSource. UIProgress.Value.Value is a percentage. |
| Dynamic scalar editor | UIField<T>.Value, CanEdit and OnEdited are direct properties. Keep a reference to the field. |
| Group | UIStack, UIWrap, UIScrollViewer or UIExpander. Orientation defaults to vertical. |
| Table or volume | UIGrid for distinct cells, UIFlexGrid for spans, UIGrid3D for independent depth planes. |
| Async hierarchy | UITreeView with TreeOperationContext and TreeLoadResult. |
| Overlay | UIFoldout for a button and panel. UILayer for custom anchored behavior. |
| Reuse | Fresh tree factory, typed solution, field implementation, native wrapper or component as appropriate. |

## Invariants when generating code

**Composition.** Add returns the composed child, Insert accepts index first, With keeps the receiver, Finish adds then ascends to a required parent. WithLayer, AddLayer and layer Finalize are separate. A string indexer assigns named slots, Get retrieves a direct child and dynamic member assignment creates a named slot. Reserve dynamic syntax for intentional runtime lookup. Use `source.Move(child, destination)` for transfers. Changing an existing property preserves identity. Cloning can copy names, delegates and references to mutable values. Use two declarations reading one shared state when two parents need a view.

**State.** Read UIState<T>.Value or UIProperty<T>.Value inside a tracked Native or React action. An interpolated string outside it is a snapshot. Do not mutate logical state during reactive execution. Use event handlers for writes. Native actions may rerun, so avoid subscribing to events there. UIProperty validates then coerces. Notifications can fail after the new value is stored. Run native work and mounted logical mutations on the owning dispatcher. Keep asynchronous work cancellable.

**Conditions.** When combines predicates by AND. Require, RequireAny, RequireAll, RequireNone, RequireExactly, RequireAtLeast and RequireAtMost constrain direct participation. Explicitly call InvalidateConditions after changing external predicate input. Hidden logical elements retain ownership. Evaluate predicates without side effects. Queue structural reactions beyond evaluation and recheck the current owner. Avoid rebuilding the whole root for a change in scalar data.

**Styles.** Declare one stylesheet on an unmounted root container, window or application. A root sheet takes precedence. A private root can inherit from its owner. Rule<TNative> targets exact native projections. Rule<TComponent,TNative> supports logical polymorphism and native styling. Pass a meaningful explanation to documented rules. NativeTagRule is for component-exposed infrastructure tags. Tag marks logical elements. Use scoped templates for inherited passive actions, Template for fixed presentation and ReactiveTemplate for an observed selector. Set both sides of a reversible visual change. Use unique prefixed template names.

**Layout.** UIStack.Expansion scales preceding visible contributions from overlap to ordinary stacking. UIGrid indices are [row,column]. Use distinct non-null logical elements. Repeated references in UIFlexGrid form a single rectangular span. GetGeometry(member) overrides nullable WeightX/Y, ExtentX/Y, OffsetX/Y and GreedyX/Y, without .Value. UIGrid3D indices are [row,column,depth]. Its DepthPosition.Value is clamped. Its retention policy trades native memory for remount cost.

**Bounds.** Start with BoundsConfiguration.Auto or an anchored preset and assign using WithBounds. Implicit numeric extents are relative. Specify BoundsExtent.Pixels for absolute lengths. Anchor coordinates range conceptually from -1 to 1. Move and Extend use anchored configurations. Relinquish changes measure contribution. Movement alone does not reclaim space. Preserve the natural baseline. Avoid competing ownership of native clipping. Lerp requires progress from the caller. FoldoutAnimation supports None, FlowOut, MoveOut, Materialize and Fade. Content belongs to the layer, so never insert that same object into the ordinary tree.

**Solutions.** Composition normally maps primitive numbers, characters and strings to UIText and bool to UIIndicator. Enum, image, duration, date and identifier solutions also exist. A concrete element is retained by identity. An untyped null without an explicit solution can materialize a blank element, a typed null element can trigger unconfigured construction and a null collection contract can throw. Unknown types have no guaranteed ToString fallback. Explicitly handle unfamiliar input if displaying arbitrary data. Typed resolution failures may return null while inserting a diagnostic.

Use SolutionDeclaration<TSource,TResult> for an exact type or SolutionDeclaration<TResult> with a SolutionPattern and context factory. For a deferred value use `SolutionExtensions.SetExplicit(value, (SolutionDeclaration)display, deferred: true)`. Existing element overloads attach the choice. Register gives name lookup. SetDefault takes a concrete pattern and SetGeneral takes a general one. Save the returned token for matching removal. Ordinary resolution tries explicit, default, general and null fallback. Avoid ambiguous predicates. A custom collection solution sees Structure.Members and can call ResolveMember on each. Respect coordinates, recursion, read-only status, omission and result type.

**Fields.** Plain composition displays a primitive. Lift().Alt() requests an alternate. The .L extension property and static ExpressionExtensions.L are alternate spellings. Operators on lifted values build parameters. Use bounds of the subject's type. Unary ~ requests alternate representation and ! requests alternate commitment. Implementation or Imp supplies a field implementation, then use Alt to request the editor. Suitable bounded values can yield a slider. Other numerics use a NumberBox or text depending on exactness and domain. Standard NumberBox commits through OnValueCommitted. AltCommit can make text live or defer slider edits. Never promise the same timing across implementations.

UIField<T>.Value assignment is programmatic. SetFromUI rejects incompatible or disabled input and reports changed accepted values. OnEdited is inherited as Action<object?>. FieldImplementation<T> takes nonEditable and editable functions or a parameter-based preparation factory. Use c.Synchronize for current and later updates and c.Edit to request a value and obtain the accepted result. Editability changes rebuild the private content. Keep permanent data outside that generation.

**Collections.** Ordinary vector, rectangular matrix and rank-three arrays route through typed wrappers and Stack, Grid or Grid3D solutions. Alternate vectors and linear enumerables wrap, alternate matrices use FlexGrid, alternate rank three follows the special field path. Use ICollection capabilities only when the underlying source supports them. For a lower-rank editable list create fields per member or supply an explicit collection implementation. Direct UIField<int[]> and UIField<int[,]> can otherwise be blank. Use wrapper indexers or call Resolve after changing a source externally or changing Solution. Private presentation can be replaced. In-place CLR writes have no inherent notification. For rank-three member edits OnEdited receives the array.

**Trees.** Single-string AddFile/AddFolder accepts slash paths. Batch calls use nonempty sibling keys with ordinal matching. Use one mutable TreeItemData per node. GetItem, TryGetItem and GetPath provide lookup. Selection accepts a file belonging to the tree or null. OnInitialize and OnFolderOpenedFirst return Task<TreeLoadResult>. OnLoadMore takes an additional object token. OnFolderOpened, OnFolderClosed and OnSelectionChanged return Task. OnItemAdded takes a native node synchronously. Return `new TreeLoadResult(false, next)` for more and `new TreeLoadResult(true)` when complete. Use the scoped context after awaits. Cancellation, detachment and query generations matter. Collapse does not cancel population. Keep cached records separate from paged native nodes. Infrastructure rows can appear in Items. Use GuideMode, Indentation, GuideStyle and explicit native tags.

**Extensions.** A public concrete logical type must have a unique shortest public constructor whose parameters are all optional and non-params. Component<Self,TNative> is a leaf. ContainerComponent<Self,TNative> provides CreateChildHost. Use Property for owned values, Configure for Bind or React, Connect for event subscriptions, Subscribe or OnCleanup for removal and CreateClone for new logical state. AcquireSubroot before c.MountSubroot, and unmount before logical release. UI<T> wraps a constructible FrameworkElement as a leaf and NativeBinding aliases direct public read/write dependency properties. Do not call internal rendering or layout helpers from a consumer.

## Examples ready to adapt

The following independent fragments use the public declarations in this source. Class examples belong in separate files. Method-body examples assume the imports above and an existing host where indicated. They were syntax checked only.

### Standalone Program.cs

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

### Screen with tracked state, commitment and eligibility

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

### Integrated alternative inside a window constructor with a RootHost ContentControl

```csharp
var mounted = FlowUI.WinUI.Rendering.WinUIRenderer.Mount(CounterScreen.Build());
RootHost.Content = mounted;
Closed += (_, _) =>
{
    RootHost.Content = null;
    FlowUI.WinUI.Rendering.WinUIRenderer.Unmount(mounted);
};
```

### Sheet with logical and infrastructure rules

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

### Typed solution and local application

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

### Read-only and editable field factories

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

### Two-way component and cleanup

```csharp
using System;
using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml.Controls;

public sealed class ArmedSwitch : Component<ArmedSwitch, ToggleSwitch>
{
    public UIProperty<bool> Armed { get; }
    public Action<bool>? Changed { get; set; }

    public ArmedSwitch(bool armed = false, string? name = null) : base(name)
        => Armed = Property(nameof(Armed), armed);

    protected override void Configure(ComponentContext<ToggleSwitch> c)
        => c.Bind(Armed, (control, value) => control.IsOn = value);

    protected override void Connect(ComponentContext<ToggleSwitch> c)
    {
        void Toggle(object sender, Microsoft.UI.Xaml.RoutedEventArgs args)
        {
            if (c.IsSynchronizing || Armed.Value == c.Native.IsOn) return;
            Armed.Value = c.Native.IsOn;
            Changed?.Invoke(Armed.Value);
        }
        c.Subscribe(() => c.Native.Toggled += Toggle,
                    () => c.Native.Toggled -= Toggle);
    }

    protected override UIElement CreateClone()
        => new ArmedSwitch(Armed.Value) { Changed = Changed };
}
```

### Ordered container

```csharp
using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml.Controls;

public sealed class Toolbar : ContainerComponent<Toolbar, StackPanel>
{
    public Toolbar(string? name = null) : base(name) { }

    protected override IChildHost CreateChildHost(StackPanel native)
        => ChildHost.Panel(native);

    protected override void Configure(ComponentContext<StackPanel> c)
    {
        c.Native.Orientation = Orientation.Horizontal;
        c.Native.Spacing = 6;
    }

    protected override UIElement CreateClone() => new Toolbar();
}
```

### Component-owned subroot

```csharp
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml.Controls;

public sealed class Notice : Component<Notice, ContentControl>
{
    private readonly UIText message;
    public Notice(string text = "", string? name = null) : base(name)
    {
        message = new UIText(text);
        AcquireSubroot(message);
    }

    protected override void Connect(ComponentContext<ContentControl> c)
    {
        var host = c.MountSubroot(message);
        c.OnCleanup(() => c.Native.Content = null);
        c.Native.Content = host;
    }

    protected override UIElement CreateClone() => new Notice(message.Text.Value);
}
```

### Paged tree with file selection

```csharp
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using System.Threading.Tasks;

public static class Catalog
{
    public static UIStack Build()
    {
        var selected = new UIText("Select a file");
        var tree = new UITreeView
        {
            OnInitialize = ctx =>
            {
                ctx.AddFolder("Reports");
                return Task.FromResult(new TreeLoadResult(true));
            },
            OnFolderOpenedFirst = ctx => Load(ctx, 0),
            OnLoadMore = (ctx, token) => Load(ctx, (int)token!),
            OnSelectionChanged = ctx =>
            {
                selected.Text.Value = ctx.Node == null ? "Select a file" : ctx.Path;
                return Task.CompletedTask;
            }
        };
        return new UIStack { selected, tree };
    }

    private static async Task<TreeLoadResult> Load(TreeOperationContext ctx, int offset)
    {
        await Task.Delay(100, ctx.CancellationToken);
        ctx.CancellationToken.ThrowIfCancellationRequested();
        ctx.AddFile(new[] { $"report-{offset}.txt", $"report-{offset + 1}.txt" });
        ctx.Progress?.Report(100);
        return offset == 0 ? new TreeLoadResult(false, 2) : new TreeLoadResult(true);
    }
}
```

### Rectangular span in a method body

```csharp
var title = new UIText("Queued");
var left = new UIText("Folder");
var right = new UIText("Details");
var split = new UIFlexGrid(new UIElement[,]
{
    { title, title },
    { left, right }
});
split.GetGeometry(right).WeightX = 2;
split.ShowCellBorders.Value = true;
split.CellBorderStyle.Thickness.Value = 1;
```

### Foldout in a managed window

```csharp
var details = new UIStack { new UIText("Current selection"), new UIToggle() };
var menu = new UIFoldout("Options", details);
menu.Animation.Value = FoldoutAnimation.Fade;
menu.AnimationDuration.Value = System.TimeSpan.FromMilliseconds(140);
menu.AnimationEasing.Value = Easing.EaseOut;
menu.DismissOnEscape.Value = true;
menu.DismissOnOutsideClick.Value = true;
```

## A custom collection solution

When order and presentation matter more than a default stack, resolve each member in the current pipeline. This example uses a local pattern matching exactly a vector of strings. It returns a wrapping run and keeps the collection wrapper as the stable public object.

```csharp
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core.Component.Solution;

public static class Keywords
{
    public static readonly SolutionDeclaration<UIWrap> AsChips =
        new("Catalog.Keywords", SolutionPattern.Exact<string[]>(), context =>
        {
            var run = new UIWrap(UIOrientation.Horizontal);
            foreach (var member in context.Structure.Members)
            {
                var entry = context.ResolveMember(member);
                if (entry != null) run.Add(entry);
            }
            return run;
        });

    public static UICollection1D<string> Build()
        => new UICollection1D<string>(new[] { "New", "Reviewed" }, AsChips);
}
```

Change one value through the returned wrapper. A new UIWrap may be created on resolution. Keep any state that must survive the replacement above it. The declaration is local, so other arrays remain unaffected.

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

## Public name lookup

Names below are explicitly declared public member groups for frequently used types, grouped by declaring type. Constructors, inherited members, overload signatures and protected hooks are covered separately in the reference. Confirm parameter order before generating uncommon calls.

* `Anchor` — `TopLeft`, `Top`, `TopRight`, `Left`, `Center`, `Right`, `BottomLeft`, `Bottom`, `BottomRight`, `IsFinite`, `Resolve`, `convert to Anchor`, `operator +`, `operator -`, `operator *`, `operator /`
* `ApplicationExtensions` — `Activation`, `Move`
* `BoundsConfiguration` — `Width`, `Height`, `Overflow`, `IsAnchored`, `Position`, `Extent`, `IsFullAuto`, `Auto`, `Fill`, `TopEdge`, `BottomEdge`, `LeftEdge`, `RightEdge`, `Center`, `TopLeft`, `TopRight`, `BottomLeft`, `BottomRight`, `FromAnchors`
* `BoundsDeclaration` — `Configuration`, `Interpolation`, `IsInterpolated`, `IsGeometryAuto`, `IsFullAuto`, `Overflow`, `Resolve`, `convert to BoundsDeclaration`
* `BoundsExtensions` — `WithWidth`, `WithHeight`, `WithSize`, `WithOverflow`, `Extend`, `Move`, `Relinquish`, `Lerp`
* `BoundsExtent` — `Kind`, `Value`, `IsAuto`, `Auto`, `Relative`, `Pixels`, `convert to BoundsExtent`
* `BoundsExtentKind` — `Auto`, `Relative`, `Pixels`
* `BoundsInterpolation` — `Resolve`
* `BoundsOverflow` — `Auto`, `Show`, `Hide`
* `ChildHost` — `Panel`
* `ChildHostMoveException` — `IsRestored`
* `CloningExtensions` — `Clone`
* `Component<TComponent, TNative>` — `Native`
* `ComponentContext<TNative>` — `Native`, `IsSynchronizing`, `MountSubroot`, `UnmountSubroot`, `Bind`, `React`, `Subscribe`, `OnCleanup`
* `ComponentPipeline` — `Render`, `RenderContainer`, `CreateNative`
* `CompositionExtensions` — `Move`, `With`, `Finish`
* `ConditionalEvaluator` — `IsEvaluating`, `Evaluate`
* `ConditionalExtensions` — `When`, `Require`, `RequireAny`, `RequireAll`, `RequireNone`, `RequireExactly`, `RequireAtLeast`, `RequireAtMost`
* `ContainerComponent<TComponent, TNative>` — `Native`
* `Convention` — `Order`, `ComponentType`, `NativeType`, `HasLogicalConfiguration`, `HasNativeConfiguration`, `TemplateName`, `NativeTag`, `HasPredicate`, `Explanation`, `Data`, `AddData`
* `ConventionDocumentation` — `Generate`
* `Easing` — `Linear`, `EaseIn`, `EaseOut`, `EaseInOut`, `SmoothStep`, `SmootherStep`, `EaseInCubic`, `EaseOutCubic`, `EaseInOutCubic`, `EaseOutBack`
* `ExplicitExpression<TSource, TResult>` — `Source`, `Solution`
* `ExplicitExpression<TSource>` — `Source`, `Solution`
* `ExpressionExtensions` — `Lift`, `L`, `Alternate`, `Alt`, `AlternateCommitment`, `AltCommit`, `LessThan`, `LessThanOrEqual`, `GreaterThan`, `GreaterThanOrEqual`, `EqualTo`, `NotEqualTo`, `Implementation`, `Imp`
* `ExpressionParameters` — `IsAlternateCommitment`, `Implementation`, `ValueLessThan`, `ValueLessThanOrEqual`, `ValueGreaterThan`, `ValueGreaterThanOrEqual`, `ValueEqual`, `ValueNotEqual`
* `FieldContext<T>` — `Parameters`, `Synchronize`, `Value`, `CanEdit`, `Edit`
* `FieldImplementation` — `ValueType`
* `FieldImplementationRegistry` — `SetDefault`, `GetDefault`, `RemoveDefault`
* `FlexGridSolution` — `Declaration`
* `FoldoutAnimation` — `None`, `FlowOut`, `MoveOut`, `Materialize`, `Fade`
* `Grid3DSolution` — `Declaration`
* `GridSolution` — `Declaration`
* `IChildHost` — `Insert`, `Remove`, `Move`
* `IComponent` — `RenderComponent`
* `INativeConfigurable<TElement, TNative>` — `Native`
* `INativeElement` — `RenderNative`
* `IdentitySolution` — `Declaration`
* `ImageSolution` — `Declaration`
* `Interpolation` — `Lerp`
* `LayerExtensions` — `AddLayer`, `WithLayer`, `Finalize`, `WithContent`, `WithAnchor`, `WithVisibility`, `WithZIndex`
* `LayoutBoundsExtensions` — `WithBounds`
* `LiftExtensions` — `Lift`, `L`
* `LiftedExpression<T>` — `Value`, `Parameters`, `IsAlternate`, `operator !`, `operator ~`, `operator <`, `operator <=`, `operator >`, `operator >=`, `operator ==`, `operator !=`, `Equals`, `GetHashCode`
* `LogicalErrorMode` — `Show`, `Closable`, `Hide`, `Skip`
* `LogicalErrorPolicy` — `ErrorMode`, `Resolve`
* `NativeBinding<T>` — `Name`, `Member`, `HasInitialValue`, `InitialValue`, `convert to NativeBinding<T>`
* `NativeTagTemplate<TNative>` — `Name`
* `NaturalBoundsContext` — `AvailableWidth`, `AvailableHeight`, `Width`, `Height`, `SetSize`, `MeasureSize`, `MeasureWidth`, `MeasureHeight`, `Measure`, `MeasureVertical`, `MeasureHorizontal`, `MeasureOverlay`, `MeasureExtent`
* `NullSolution` — `Declaration`
* `PreparedFieldImplementation` — `ValueType`
* `PreparedFieldImplementation<T>` — `NonEditable`, `Editable`, `Coerce`
* `PrimitiveSolutions` — `Boolean`, `String`, `Char`, `Byte`, `SByte`, `Int16`, `UInt16`, `Int32`, `UInt32`, `Int64`, `UInt64`, `IntPtr`, `UIntPtr`, `Single`, `Double`, `Decimal`, `Half`, `Int128`, `UInt128`, `BigInteger`, `Enum`, `DateTime`, `DateTimeOffset`, `DateOnly`, `TimeOnly`, `TimeSpan`, `Guid`
* `ReactiveEffect` — `Untracked`, `Run`, `Dispose`
* `RenderErrorMode` — `Show`, `Closable`, `Hide`, `Skip`, `DeferredDelete`
* `RuntimeHost` — `Run`, `Exit`
* `SolutionContext` — `Structure`, `Parameters`, `Source`, `Depth`, `IsReadOnly`, `Edit`, `ResolveMember`
* `SolutionDeclaration` — `Name`, `Pattern`, `ResultType`, `Matches`, `Create`
* `SolutionExtensions` — `SetExplicit`, `ClearExplicit`
* `SolutionMember` — `Value`, `DeclaredType`, `RuntimeType`, `Coordinates`
* `SolutionPattern` — `Kind`, `Matches`, `Singular`, `Collection`, `Array`, `Exact`
* `SolutionPatternKind` — `General`, `Concrete`
* `SolutionRegistration` — `Pattern`, `Solution`
* `SolutionRegistry` — `Register`, `Get`, `Unregister`, `SetDefault`, `SetGeneral`, `RemoveDefault`, `RemoveGeneral`
* `SolutionShape` — `Singular`, `Array`, `Enumerable`
* `SolutionStructure` — `Source`, `DeclaredType`, `RuntimeType`, `MemberType`, `Shape`, `Rank`, `Dimensions`, `Members`, `IsCollection`
* `SpatialMeasureContext` — `AvailableSize`, `AutoWidth`, `AutoHeight`, `Children`, `Subroots`, `MeasureChild`, `MeasureSubroot`, `MeasureVertical`, `MeasureHorizontal`, `MeasureOverlay`
* `SpatialMeasureMember` — `Element`, `AvailableSize`, `Measure`, `MeasureWidth`, `MeasureHeight`
* `StackSolution` — `Declaration`
* `StackTemplates` — `Compact`, `Indented`, `Inline`
* `Stylesheet` — `PrepareNative`, `ConventionsEnabled`, `Conventions`
* `StylesheetExtensions` — `Stylesheet`
* `TagExtensions` — `Tag`
* `TemplateExtensions` — `ReactiveTemplate`, `Template`, `TemplateScope`
* `TemplateRegistry` — `Register`, `Get`
* `TextTemplates` — `Heading`, `Subheading`, `Caption`
* `TreeGuideMode` — `None`, `Indentation`, `Branches`
* `TreeGuideStyle` — `Brush`, `Thickness`, `Opacity`, `StrokeDashArray`, `Clone`
* `TreeItemData` — `Key`, `Name`, `IsFolder`
* `TreeOperationContext` — `Tree`, `Node`, `Key`, `Name`, `Path`, `CancellationToken`, `Progress`, `Items`, `AddFolder`, `AddFile`, `GetItem`, `TryGetItem`
* `UI<T>` — `TryGetMember`, `Native`, `RenderNative`
* `UIApplication` — `Windows`, `Name`, `ActivationPolicy`, `Add`, `Remove`, `Clear`, `this[]`, `TryGetMember`, `TrySetMember`, `Activate`, `Close`, `GetEnumerator`
* `UIButton` — `Text`, `OnClick`
* `UICollection` — `Parameters`, `Source`, `Solution`, `Resolve`, `GetEnumerator`, `Clone`
* `UICollection1D<T>` — `Count`, `this[]`, `GetEnumerator`, `Clone`, `Native`
* `UICollection2D<T>` — `Count`, `RowCount`, `ColumnCount`, `this[]`, `GetEnumerator`, `Clone`, `Native`
* `UICollection3D<T>` — `Count`, `RowCount`, `ColumnCount`, `DepthCount`, `this[]`, `GetEnumerator`, `Clone`, `Native`
* `UICollection<TSource>` — `Source`, `Clone`, `Native`
* `UICollectionEnumerable<T>` — `GetEnumerator`, `Clone`, `Native`
* `UICollectionList<T>` — `Count`, `IsReadOnly`, `this[]`, `Add`, `Insert`, `Remove`, `RemoveAt`, `Clear`, `Contains`, `IndexOf`, `GetEnumerator`, `Clone`, `Native`
* `UICollectionReadOnlyList<T>` — `Count`, `this[]`, `GetEnumerator`, `Clone`, `Native`
* `UIComboBox<T>` — `Items`, `SelectedIndex`, `CanEdit`, `PlaceholderText`, `HasSelection`, `SelectedItem`, `ItemFormatter`, `OnSelectionCommitted`
* `UIContainer` — `Add`, `Insert`, `Children`, `Remove`, `Clear`, `GetEnumerator`, `this[]`, `Get`, `TryGetMember`, `TrySetMember`, `TryInvokeMember`, `Constraint`, `EvaluateConstraint`
* `UIElement` — `PropertyChanged`, `LayoutBounds`, `Tags`, `AddTag`, `RemoveTag`, `ClearTags`, `Parent`, `Bounds`, `IsMounted`, `Window`, `Application`, `InvalidateConditions`, `Remove`, `Name`, `Predicate`, `EvaluatePredicate`, `IsEligible`, `Layers`
* `UIElementCollection` — `CollectionChanged`
* `UIError` — `Title`, `Message`, `IsClosable`
* `UIExpander` — `Header`, `IsExpanded`
* `UIField` — `ValueType`, `Parameters`, `Implementation`, `Value`, `CanEdit`, `OnEdited`, `SetFromUI`
* `UIField<T>` — `Value`
* `UIFlexGrid` — `ShowGridBounds`, `ShowGridPerimeter`, `ShowCellBorders`, `ShowInternalGrid`, `ShowOccupancyGrid`, `GridBoundsStyle`, `GridPerimeterStyle`, `CellBorderStyle`, `InternalGridStyle`, `OccupancyGridStyle`, `Native`, `DefaultGeometry`, `RowCount`, `ColumnCount`, `GetOccupancy`, `GetGeometry`, `SetOccupancy`, `this[]`, `Remove`, `Clear`, `RemoveRow`, `AddRow`, `Add`, `TryGetMember`, `TrySetMember`
* `UIFoldout` — `Text`, `IsOpen`, `Animation`, `AnimationDuration`, `AnimationEasing`, `AnimationProgress`, `FoldoutDirection`, `DismissOnOutsideClick`, `DismissOnEscape`, `OnClick`, `Content`, `FoldoutAnchor`, `FoldoutBounds`, `Open`, `Close`
* `UIGrid` — `RowCount`, `ColumnCount`, `GetElements`, `SetElements`, `this[]`, `Native`
* `UIGrid3D` — `PanelTag`, `HeaderTag`, `RenderLayersTag`, `RenderLayerContentTag`, `DepthSliderTag`, `DepthIndicatorTag`, `RenderLayers`, `RenderLayerContent`, `RetainNativeContent`, `DepthOffset`, `DepthPosition`, `Shadows`, `RowCount`, `ColumnCount`, `DepthCount`, `GetElements`, `this[]`, `SetElements`
* `UIGridBoundaryStyle` — `Brush`, `Thickness`, `CornerRadius`, `StrokePattern`
* `UIGridMemberGeometry` — `WeightX`, `WeightY`, `ExtentX`, `ExtentY`, `OffsetX`, `OffsetY`, `GreedyX`, `GreedyY`
* `UIGridStrokePattern` — `Solid`, `Dashed`
* `UIImage` — `Source`, `Stretch`, `ShowError`, `OnOpened`, `OnFailed`, `GetDecodedPixelSize`
* `UIIndicator` — `IsOn`
* `UILayer` — `MaximumZIndex`, `Owner`, `Content`, `Anchor`, `LayoutBounds`, `WithBounds`, `IsVisible`, `ZIndex`, `Native`
* `UILayerCollection` — `Count`, `this[]`, `GetEnumerator`, `Add`, `Insert`, `Remove`, `Move`, `Replace`, `Clear`
* `UINumberBox` — `Value`, `Minimum`, `Maximum`, `SmallChange`, `LargeChange`, `CanEdit`, `PlaceholderText`, `OnValueChanged`, `OnValueCommitted`
* `UIOrientation` — `Vertical`, `Horizontal`
* `UIProgress` — `Value`, `IsIndeterminate`
* `UIProperty<T>` — `Name`, `Value`, `Coerce`
* `UIRuntime` — `Run`, `Exit`
* `UISlider` — `Value`, `Minimum`, `Maximum`, `CommitOnRelease`, `OnValueCommitted`, `OnEdited`, `SetFromUI`
* `UIStack` — `Orientation`, `Expansion`
* `UIState<T>` — `Value`
* `UIText` — `Text`
* `UITextBox` — `Text`, `PlaceholderText`, `CanEdit`, `AcceptsReturn`, `MaxLength`, `OnTextChanged`, `OnTextCommitted`
* `UIToggle` — `IsOn`, `OnToggled`, `OnToggledOn`, `OnToggledOff`, `SetFromUI`
* `UITreeView` — `LoadMoreTag`, `LoadingTag`, `ErrorTag`, `FolderClosedTag`, `FolderOpenTag`, `FileTag`, `ItemNameTag`, `RetryTag`, `GuideMode`, `GuideStyle`, `Indentation`, `SelectedItem`, `Select`, `Items`, `AddFolder`, `AddFile`, `OnInitialize`, `OnFolderOpenedFirst`, `OnFolderOpened`, `OnFolderClosed`, `OnSelectionChanged`, `OnItemAdded`, `OnLoadMore`, `GetItem`, `TryGetItem`, `GetPath`, `GetContext`
* `UIWindow` — `Add`, `Insert`, `With`, `Application`, `Name`, `NativeWindow`, `IsOpen`, `Root`, `Open`, `Activate`, `Close`, `this[]`, `Get`, `TryGetMember`, `TrySetMember`, `TryInvokeMember`
* `UIWrap` — `Orientation`
* `WinUIRenderer` — `ErrorMode`, `Mount`, `Unmount`
* `WindowActivationPolicy` — `Manual`, `FirstWindow`, `AllWindows`
* `WindowExtensions` — `Content`, `Factory`, `Wrap`, `Native`, `Move`
* `WrapSolution` — `Declaration`
