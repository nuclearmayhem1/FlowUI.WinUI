# FlowUI.WinUI — Source Context

Version: 1.0.0 (feature-frozen implementation)

Audience: framework maintainers and language models modifying the framework itself. For application development, use `LLMContext.md` instead. This document describes the uploaded 1.0.0 library source; architectural rationale is explanatory, not an additional API guarantee. Where this document and the implementation disagree, inspect the implementation and regression tests before changing either.

## 1. Architectural intent

FlowUI separates persistent logical identity from disposable native representation. A logical element describes composition, properties, presentation and behavior. A renderer realizes that description as WinUI controls. A logical element can outlive its controls, temporarily have no representation, or have multiple independent representations. Do not put per-mount subscriptions or native controls into persistent logical component fields.

The design favors explicit intent and implicit mechanics: developers declare ownership, state, conditions and presentation; the framework handles synchronization, mounting and cleanup. Fluent, indexed, dynamic and initializer-based composition are alternate syntaxes over the same logical model, not separate execution modes. Built-in components should exercise the same component contracts available to consumers. Native escape hatches are intentional, but are not substitutes for coherent framework contracts.

The framework is specifically a WinUI implementation, not a renderer-neutral abstraction. Its native types, dispatchers, event wiring and startup requirements are part of the current architecture. Do not introduce a speculative cross-platform abstraction without an actual port to inform it.

## 2. Source map

All core types use `FlowUI.WinUI.Core` regardless of their physical subdirectory. Most built-in components use `FlowUI.WinUI.Components`; the unfinished UIField uses Core. Renderer types use `FlowUI.WinUI.Rendering`, built-in templates use `FlowUI.WinUI.Templates`.

| Path | Responsibility |
|---|---|
| Core/Elements/UIElement.cs | Identity, declarations, eligibility, ownership, affinity, cloning |
| Core/Elements/UIContainer.cs | Logical children, named composition, constraints |
| Core/Elements/UIElementCollection.cs | Validated structural mutations and notification publication |
| Core/Elements/TagExtensions.cs | Fluent tagging |
| Core/Composition/ConditionalEvaluator.cs | Bottom-up eligibility evaluation and rollback |
| Core/Composition/ConditionalExtensions.cs | Declarative predicate and constraint helpers |
| Core/Composition/CompositionExtensions.cs | Fluent composition and transfers |
| Core/Composition/CloningExtension.cs | Public clone entry points |
| Core/Reactivity/ | UIState, UIProperty and dependency tracking |
| Core/Components/ | Component pipeline, context, native interfaces and child hosts |
| Core/Presentation/ | Templates, stylesheets, conventions and documentation generation |
| Core/Windows/ | Logical windows, native attachment and lifecycle |
| Core/Applications/ | Application composition, activation and native runtime startup |
| Components/ | Concrete logical components and generic native wrapper |
| Rendering/ | Native realization, synchronization, rollback and error policy |
| Templates/ | Built-in typed template registrations |
| App.xaml, App.xaml.cs | Consumer-compiled standalone bootstrap |
| Build/FlowUI.WinUI.targets | Opt-in bootstrap inclusion |
| FlowUI.WinUI.csproj | Library configuration and NuGet packaging |

## 3. Logical ownership and identity

`UIElement` derives from DynamicObject and implements INotifyPropertyChanged. It owns its name, tags, predicate, native declarations and template scopes. `UIContainer` extends it with an observable child collection and a constraint. A child has at most one logical parent; a window root has an owning window instead. Window and application references are derived from logical ownership, not native visual ancestry.

Names are optional and unique among siblings when non-null. Named assignment replaces the existing named child at its position or inserts a new one. Dynamic access forwards to named composition. A name collision with a real CLR member requires indexed access. Names are not global identifiers. Tags are ordinal, unique strings; the read-only view is live. Neither names nor tags automatically rerun passive presentation rules.

`UIElementCollection` is the structural authority. Do not bypass its mutation methods with direct external list manipulation. It validates subtree access, duplicate ownership, cycles, names, independently mounted roots, window-owned roots and root-only stylesheet declarations. Parent changes increment OwnershipVersion; rollback restores the previous version as well as the parent. This version is used to invalidate stale deferred deletion requests.

### Mutation protocol

1. Verify owner access, conditional evaluation guard and publication guard.
2. Validate the proposed operation and affected elements.
3. Mutate backing Items and ownership silently; retain enough previous state for rollback.
4. Evaluate eligibility if mounted, with rollback and commit callbacks.
5. Publish collection/property notifications after successful evaluation.

The collection overrides notification delivery to attempt subscribers independently and aggregate errors. Count and indexer notifications accompany the appropriate structural changes. Named replacement also coordinates name notifications. Notification failure is not equivalent to mutation failure: once committed, logical state is not rolled back merely because an observer threw. Preserve this distinction when adding operations.

Transfers within one collection use Move. Cross-container transfer prevalidates the destination, removes from the source and inserts into the destination. On failure it attempts restoration only if the element is detached. This is best-effort recovery, not an atomic multi-tree transaction. An insertion that committed before a subscriber threw remains committed. Window-scoped transfer requires compatible application ownership and moves a non-root element to the destination root. Application transfer moves a window without implicitly opening or closing it.

## 4. Thread affinity

Logical elements acquire affinity through native lifetimes. UIElement maintains mount and root-mount counts, an owning thread and an affinity lock. Each successful native representation owns one affinity acquisition; each independent root host owns another. Release the matching acquisition exactly once. Multiple mounts on the same thread are valid. The last release clears element affinity. Descendants inherit access restrictions through Parent.VerifyAccess even when their own representation is absent.

IsMounted describes logical participation in a mounted tree, not existence of a native control. Hidden and skipped elements can still be mounted logically. Root mounting is tracked separately to prevent independently mounted roots from being inserted into containers.

UIState acquires thread affinity when its first reactive subscriber attaches and releases it when its last subscriber detaches. Its setter and subscription path verify access; its getter does not independently verify access outside tracking. UIProperty reads and writes verify their owner's access. Neither mechanism is a general-purpose thread-safe data store.

Window and application affinity persists after native closure or removal of the last window. UIWindow.VerifyAccess checks its application, stored thread, dispatcher and root. UIElement.VerifyAccess follows parents, not OwningWindow; consequently detached native lifetimes under a closed affine window do not inherit the window restriction through that method. Do not claim universal enforcement across every logical getter or every ownership edge.

## 5. Reactive engine

`ReactiveEffect` uses thread-static current effect and execution depth. Each run clears the discovered dependency set, executes the action, then removes obsolete subscriptions in finally. Track uses reference identity and subscribes at most once per source per effect. Branch-dependent reads therefore change subscriptions on each execution. Nested effects restore the previous current effect. A running effect rejects recursive Run; a disposed effect ignores Run.

Untracked temporarily clears the current effect, restoring it in finally. It does not clear execution depth and therefore does not authorize writes inside reactive execution. VerifyWriteAccess rejects changed UIState/UIProperty assignments during an effect. Equal assignments return before that guard. This is a synchronous dependency system, not a scheduler, async signal graph or batching engine.

UIProperty is created through the owner's Property helper with a unique property name. Initial and subsequent values pass through validation followed by coercion, untracked. Validation failure throws ArgumentException. Equality compares the effective value. A successful write commits the value, invokes the optional onChanged callback, delivers direct subscribers, then publishes the owner's named PropertyChanged notification. Errors are collected and flattened; committed values are not reverted. Coerce reassigns the current effective value through the same pipeline.

UIState has a simpler value/subscriber contract without owner, validation or coercion. It also commits before notifying and attempts all subscribers. Do not change either notification sequence casually: native binding precedes explicit named-property configuration in ordinary component usage.

Native declarations may use automatic tracked reads, explicit property names, or both. Each reactive declaration creates a separate effect per representation. Explicit property-name notifications call that same effect. Mixing automatic and explicit dependencies on the same logical property can cause redundant execution; use Untracked when an explicit dependency should be the sole trigger. Passive templates and scopes deliberately do not track state.

## 6. Conditional composition

ConditionalEvaluator uses a thread-static evaluation guard. It recursively evaluates descendants before their parent, counts eligible direct children, and combines the element predicate with the container constraint using short-circuit AND. It records prior eligibility before silent updates. If evaluation fails, it restores recorded values in reverse order and invokes the structural rollback callback. On success it invokes commit and publishes eligibility changes, aggregating notification failures. The guard remains active through publication.

Structural mutations and recursive evaluation during this process are rejected. Predicates and constraints should be synchronous and side-effect-free. They are not reactive effects: changing external state does not itself invalidate conditions. Explicit InvalidateConditions evaluates the mounted logical root. Structural changes and predicate/constraint assignments also evaluate when mounted. Detached declarations are evaluated at mounting time.

Eligibility is local to an element's predicate and constraint; an eligible descendant may still be invisible because an ancestor is ineligible. Rendering errors are not eligibility failures. Do not conflate logical child counts, eligible counts and native representation counts.

## 7. Component pipeline

Component<TComponent,TNative> and ContainerComponent<TComponent,TNative> use self-referential generic constraints for typed fluent returns and validate the self type at construction. Native type is a FrameworkElement. IComponent exposes the internal rendering entry point. INativeConfigurable supports typed native configuration; INativeElement supports the generic native wrapper.

Leaf pipeline: Create -> context -> Configure -> stylesheet and scopes -> local native/template declarations -> Connect.

Container pipeline: Create -> CreateChildHost -> context -> SyncChildren -> Configure -> stylesheet and scopes -> local declarations -> Connect.

Children therefore render before container Configure. Configure establishes logical-to-native bindings. Connect installs native-to-logical event handlers after initial configuration so initialization does not accidentally behave as a user edit. Preserve this ordering. `UI<T>` is the native wrapper, not a substitute for a logical container with synchronized children.

ComponentContext is representation-local. It validates disposal, owner access and dispatcher access. Bind accepts only properties belonging to the component, subscribes and registers cleanup before the initial update, and uses untracked execution with synchronization depth. React creates a tracked effect, registers disposal and runs it. Subscribe registers the unsubscribe action before calling subscribe. OnCleanup delegates to the renderer's cleanup registry. Custom unsubscribe actions must tolerate partial initialization. IsSynchronizing is useful when native changes can echo back into logical state.

IChildHost exposes indexed insertion and removal. ChildHost.Panel adapts a Panel. Hosts must maintain the renderer's managed order and should not mix unmanaged children into that index space. Native host mutation failure is not guaranteed to be transactionally reversible.

### Built-in implementation patterns

- UIText and UIButton bind Text; UIButton connects a routed click to the current logical callback.
- UIToggle binds IsOn and handles native edits with logical equality checks and callbacks.
- UIProgress coerces its value into 0–100 and binds indeterminate state.
- UISlider validates range relationships, coerces Value, synchronizes native range/value and guards feedback using IsSynchronizing. Range changes can coerce the existing value. User edits and programmatic assignments have distinct callback semantics.
- UIStack binds logical orientation and hosts children directly in its StackPanel.
- UIExpander binds Header and IsExpanded, uses an internal StackPanel and connects expansion events.
- UIScrollViewer uses an internal StackPanel, enables automatic vertical scrolling and disables horizontal scrolling by default. It has no independent logical scrolling state.
- UIField is unfinished: it has plain logical Value/IsReadOnly fields and an editing callback, but no supported native renderer, UIProperty binding or consistent affinity enforcement. Do not advertise it as complete.

## 8. Renderer and cleanup

WinUIRenderer.Mount returns a Border host rather than the representation directly. MountCore verifies subtree access, root ownership, parentlessness and availability of a dispatcher; evaluates eligibility; acquires root lifetime; and subscribes to root eligibility changes. The host can remain mounted while its Child is absent. When eligibility returns, a fresh native representation is rendered. Independent mounts of the same logical root maintain separate hosts and subscriptions.

RenderTransactional acquires element affinity and establishes or joins a thread-static transaction list. Each nested render records a checkpoint. Cleanup registration records a control in the transaction when its first cleanup entry is created. Successful rendering registers the matching affinity release. On failure, cleanup runs in reverse control-registration order from the checkpoint, removes that transaction suffix and releases the failed element acquisition. Original and cleanup errors are preserved through aggregation. This is a resource rollback mechanism, not a general undo mechanism for arbitrary native side effects.

Cleanup registry is thread-static and maps native FrameworkElements to ordered cleanup actions. Cleanup removes the entry before executing actions, making repeated cleanup harmless for registered entries. Actions execute in registration order, attempting all and aggregating failures. Unmount checks dispatcher access and invokes cleanup; it does not promise to detach a host from its external visual parent or erase its visual contents. The caller owns that attachment. Do not rely on garbage collection or native Unloaded events as a substitute for explicit unmounting.

### Child synchronization

Each mounted container owns a representation map and eligibility-handler map. Native insertion index counts represented preceding logical children, not raw logical index. Add subscribes eligibility then synchronizes; removal unsubscribes and cleans/removes the native representation. Eligibility changes remove or recreate controls without removing logical children. Move preserves the existing representation and its subscriptions. Replace performs removal and insertion; Reset clears maps and cleans native children. Parent cleanup marks synchronization disposed, unsubscribes collection and eligibility handlers and recursively cleans represented controls.

The renderer intentionally supports divergence between logical and native collections. Maintain this invariant for hidden, skipped and failed children. A new child host or collection operation must be tested with such divergence, not only with all children visible.

### Error policies

RenderSafe catches representation construction failures. Show and Closable produce error InfoBars; Hide produces a collapsed Border; Skip omits the representation; DeferredDelete omits it and schedules a guarded logical removal. Deferred deletion checks original parent and ownership version so a removed/reinserted or transferred element is not deleted by a stale request. Error policy is global mutable renderer state. Restore it after tests. Conditional evaluation, lifecycle and notification errors outside RenderSafe are not universally converted into error controls.

## 9. Presentation architecture

TemplateRegistry maps (exact native type, string name) to a delegate. Typed TemplateKey identifies that registration; it does not contain the delegate. Duplicate registrations fail. Built-in template initialization is triggered for string lookup. Custom registration classes must be initialized before lookup. There is no registry eviction mechanism in the current implementation.

Stylesheet stores ordered typed rules and optional predicates. Rules match exact native type, not assignable base types. All matching rules execute in declaration order. Documented rules produce Convention objects containing explanatory metadata; undocumented rules require convention enforcement to be disabled. ConventionDocumentation generates Markdown from convention metadata, not from arbitrary delegate behavior. Supplementary convention data is not automatically interpreted as executable presentation.

Effective stylesheet identity is nearest declaration: logical root, then owning window, then owning application. This is replacement, not merging. A stylesheet is applied before ancestor-first template scopes, followed by local native/template declarations in their declared order. Predicates receive the actual target logical element. Passive rules, scopes and local templates run untracked. They are not automatically reapplied after tag, name, state or ownership changes. ReactiveTemplate tracks its selector and applies the selected configuration untracked; it does not reset properties omitted by the next configuration.

Root stylesheet declarations are restricted to detached/unmounted logical containers. Window and application declarations are restricted by open-window state. Duplicate declarations are rejected. Open window ownership transitions must preserve effective stylesheet reference identity. Do not silently remount or merge stylesheets to make such a transition succeed. Stylesheet references are shared by clones; the implementation does not provide deep immutability of arbitrary subclass behavior.

## 10. Cloning

CloneCore verifies subtree access and runs clone construction untracked. CreateClone must produce a distinct instance of the exact concrete type with no parent, window ownership, mount history currently active, affinity or children. The framework copies common declarations, duplicates tag and configuration collections and dependency arrays, then clones container composition recursively. Container constraints and predicates are shared delegates. Built-ins construct fresh logical properties using current values and copy callbacks where applicable.

The framework does not reflectively clone arbitrary component fields. Custom components must implement CreateClone and reconstruct their own logical state. Shared reference-valued properties, delegates, captured external state, stylesheet instances and factories remain shared unless the custom implementation explicitly creates independent objects. Native controls, runtime subscriptions, current eligibility and ownership are not copied. Constructor-created subscriptions are not automatically removed by cloning. Window and application clones reconstruct logical ownership and declarations without opening native windows.

## 11. Windows and applications

UIWindow is a logical owner of one optional UIContainer root. NativeWindow is optional and IsOpen reflects attachment. NativeOwners is a ConditionalWeakTable preventing two FlowUI windows from claiming one native Window. Root assignment validates ownership and independent mounting, unmounts old content, transfers logical root ownership and attempts new mounting. If mounting fails, it attempts restoration of the old root and aggregates restoration failure. Unmount failure before assignment can leave the previous logical root without its former representation; do not describe root replacement as fully atomic.

Window lifecycle operations verify access and reject recursive lifecycle entry. Attach checks native dispatcher access and ownership, records affinity and native reference, subscribes Closed, applies reactive window configurations and mounts content. Failed attachment clears effects and native ownership. Affinity may remain established. Open creates a native window through the factory when needed, attaches it and optionally activates it. An already open window is reused. Failed activation does not imply automatic detachment. Factory and native configuration declarations cannot be changed while open.

Closed handling removes native effects and unmounts logical content without forcibly detaching the closing native Window.Content. It releases the native ownership mapping and clears native/dispatcher references in finally. Logical root and application ownership survive closure. The window's thread affinity persists. Native Close is not a general application shutdown coordinator; external native closure and cancellation require care.

UIApplication owns an ordered collection of logical windows, with optional unique names, indexed and dynamic access and persistent affinity. Add, Remove, Clear and named replacement change ownership only. They do not implicitly activate or close windows. Ownership transfer prevalidates access, lifecycle and effective stylesheet identity. ActivationPolicy supports Manual, FirstWindow (default), AllWindows. Activate snapshots selected windows and activates those still owned; activation is fail-fast. Close snapshots owned windows and attempts all closures, aggregating errors. Neither operation is a transaction across all windows.

## 12. Runtime and packaging

The library targets net10.0-windows10.0.19041.0 with minimum platform 10.0.17763.0, C# 14, nullable enabled, WinUI enabled, Windows App SDK 2.7.0 and SDK BuildTools 10.0.28000.2957. Its declared Platforms are AnyCPU;x64. Package ID and assembly name are FlowUI.WinUI, version 1.0.0, license expression CC0-1.0.

RuntimeHost.Run validates the logical application and factory, requires STA and no existing native Application, and uses Interlocked.Exchange to enforce one startup attempt. It initializes COM wrappers, calls Application.Start, installs DispatcherQueueSynchronizationContext, acquires logical application affinity and invokes the native factory. A failed startup is not retryable through the same process guard. RuntimeHost.Exit forwards to native Application.Exit; it does not guarantee graceful logical cleanup.

Standalone startup uses executable-owned XAML. The library excludes App.xaml and App.xaml.cs from its own compilation and packs them into buildTransitive/Bootstrap. The targets file is packed into buildTransitive/FlowUI.WinUI.targets. With FlowUIStandalone=true, the target defines DISABLE_XAML_GENERATED_MAIN and includes the bootstrap as ApplicationDefinition and Compile items. The bootstrap path resolves to packaged Bootstrap when present or the source project root otherwise. RuntimeApplication merges XamlControlsResources and activates the logical application in OnLaunched. UIRuntime is compiled into the standalone consumer, while RuntimeHost is in the library. Integrated consumers retain their own native application and explicitly mount/unmount FlowUI. Do not include both application bootstraps.

The design rationale for executable-owned bootstrap is to let the consuming executable own its WinUI application resources and startup. Do not replace it with library-owned compiled XAML without verifying resource discovery in actual packaged consumers.

## 13. Maintenance and regression discipline

The reported frozen baseline is 937 passing assertions in Debug x64 and Release x64 (797 Omnibus, 140 Pipeline). This is reported from the development verification, not independently executed while writing this document. Preserve existing assertions and add focused regression cases for fixes. Test public behavior rather than private implementation shape where possible.

For any renderer or component change, verify initial mount, repeated mount, simultaneous representations, dynamic insertion/removal/replacement/movement, conditional recreation, failure rollback, stale subscription cleanup and wrong-thread access. For collection changes, verify ownership and name rollback, native order under omitted representations, subscriber exceptions and reentrancy. For presentation changes, verify exact-type matching, declaration precedence, passive versus reactive behavior and stylesheet identity across transfers. For window changes, verify native attachment, closure, reopening, root replacement and application ownership. Run window tests without the debugger if native XAML debugging instrumentation interferes; this is a development workaround, not proof that all native lifecycle edge cases are solved.

Release verification still needs full solution and Demo checks, architecture compatibility, final package generation and consumer startup checks. IL2104 warnings from Microsoft.Windows.SDK.NET and WinRT.Runtime were reported during Release verification; passing tests do not establish complete trimming or AOT compatibility. Inspect detailed diagnostics before making compatibility claims. Verify the actual package used by consumers rather than relying on a stale local NuGet cache.

## 14. Known boundaries and deferred work

- No general atomic transaction spans arbitrary native callbacks, multiple trees or multiple windows. Distinguish evaluation rollback from committed notification failure and best-effort cleanup.
- Native factories and custom component callbacks can have external side effects that the framework cannot undo. Native direct closure, custom host failures and reentrant native callbacks deserve targeted tests before strengthening guarantees.
- ReactiveEffect has no independent dispatcher/affinity guard and is not an asynchronous effect system. Do not dispose or run it concurrently.
- Passive presentation is not a live CSS engine; no automatic style recomputation, specificity system or restoration of previous native property values is promised.
- Cloning does not deep-copy arbitrary references or closures. Freshness validation cannot prove that an otherwise detached custom object was newly allocated.
- UIField is incomplete. Graceful runtime shutdown, FlowPattern, formatting/refactoring tooling and additional renderer abstractions are deferred design work, not implemented features.
- x86/ARM64, trimming/AOT and package distribution portability are not established by the x64 regression baseline.

## 15. Rules for future maintainers and LLMs

Read the relevant source and tests before modifying a contract. Prefer fixing the responsible layer over adding a parallel mechanism. Keep logical state independent of native representation; register cleanup before operations that can partially succeed; balance affinity acquisitions; preserve notification ordering and distinguish committed state from failed observation. Do not bypass ownership validation, conditional guards or typed component contracts to make an example work. Avoid introducing new public API merely to work around an undocumented existing behavior. Update LLMContext and regression tests when a consumer-visible contract changes. Keep application-specific business logic out of the framework.

The 1.0.0 feature freeze permits bug fixes, compatibility corrections and release blockers, not speculative feature expansion. Any change to these boundaries should be an explicit versioned design decision.
