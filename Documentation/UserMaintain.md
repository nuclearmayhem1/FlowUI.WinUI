# Maintaining FlowUI.WinUI 3.0.0

This guide follows work through the framework. Use it when you have a defect report or need to decide which layer should change. Paths start in FlowUI.WinUI. The [source map](SourceMap.md) connects files to declarations and the [review](Review.md) lists risks specific to this snapshot. The original solution also names projects that were intentionally omitted from the upload. Recover those projects from the development checkout for testing.

## Start with a symptom

| Report | First comparison | Inspect next |
|---|---|---|
| The designer's example no longer compiles | Static type and chosen overload | UIContainer.Overloads, CompositionExtensions, UIWindow.Overloads |
| A child is missing | Is it present in Children, eligible and actually mounted? | ConditionalEvaluator, WinUIRenderer.SyncChildren |
| A label stops following a value | Where was the value read? | UIElement.ApplyNativeConfigurations, ReactiveEffect |
| A control fires twice | Does the second mount add another handler? | ComponentContext.Subscribe and cleanup |
| An edit reverts or appears twice | Compare draft, accepted value and callback timing | StandardFieldImplementations, UIField, control Connect |
| An entire array looks blank | Determine shape and whether this is a field or a collection | UIField.Rebuild, CompositionResolver |
| Grid borders disagree with cells | Compare structural occupancy, allocation, effective geometry and layout | UIFlexGrid partials and GridLayout |
| A tree selection opens the wrong document | Compare node membership and cancellation after the await | UITreeView.Interaction, Operations and Recovery |
| A plain control shows a render error on another computer | Compare native fingerprint, activation and architecture | NativeCoreCompatibility and RenderTransactional |

## Follow one button from source to screen

Consider a UIStack initialized with a UIButton. C# calls the stack's inherited Add overload. UIContainer.Compose prevalidates the destination, resolves the source, checks the promised representation type and inserts or assigns the result. For the usual element case, the button itself enters the tree. A name is part of the parent's lookup contract. The child collection owns the relationship. A constructor alone cannot tell you where a button will appear.

A standalone window obtains its root through UIWindow. An integrated app calls WinUIRenderer.Mount. Both paths converge on MountCore. It checks the UI dispatcher, subtree access, ownership and authority. It creates a Border host, acquires a root mount and evaluates participation. The stable host can exist even while the root has no current native child.

During rendering, RenderTransactional installs a presentation scope and records a checkpoint. Render prepares the resolved stylesheet and dispatches to IComponent or INativeElement. The exact base UIElement has a blank Border path. Unsupported derived objects do not gain a renderer merely by inheriting UIElement.

For the stack, ComponentPipeline.RenderContainer creates the native control, checks availability, obtains an IChildHost and synchronizes children. The button can therefore be configured and connected before the parent's Configure runs. Each component normally receives Configure, template scopes, native configurations and Connect, in that order. NativeBoundsController attaches after the representation returns. Layer presentation and affinity cleanup are then registered. If a late step fails, even already-connected children must be unwound.

**Debugging habit.** Put breakpoints on Compose, MountCore, RenderTransactional, the specific Configure and Connect, then the first exception. Inspect the logical object and native object separately. One successful return from Mount does not prove that the intended component rendered. ErrorMode can substitute an error surface.

## Structural edits and conditions

An in-place edit to a property leaves the child list intact. A structural edit passes through UIElementCollection, which validates destination, names, ownership, structural authority and reentrancy. Specialized containers can intercept direct insertion, removal, replacement or movement. UIFlexGrid manages a private composition. Changing an array without updating that composition leaves several views of identity inconsistent.

The collection has distinct validation, application, rollback, commit and publication work. Reconciliation can let a specialized owner change its own data alongside the logical list. An invalid incoming child should fail before anyone observes it. If a subscriber throws after commit, inspect the resulting list before attempting recovery. Replaying an insertion can produce a second failure because the first insertion succeeded.

ConditionalEvaluator uses a thread-local stack of frames. It visits descendants, evaluates the element predicate and applies container constraints to direct child eligibility. It keeps prior values for rollback. On evaluation failure, eligibility changes are reversed and the supplied rollback is attempted. During publication, commit and notification errors are collected. The narrow nested case permits an authorized different subroot while all enclosing frames are publishing. A public request to reevaluate the same tree from inside a predicate is invalid.

WinUIRenderer.SyncChildren maps logical references to native representations, tracks eligibility handlers and maintains a native order. A logical index can differ from a visible index because a preceding child is ineligible or skipped after an error. A move should preserve the active representation when possible. IChildHost's default move attempts removal, insertion and recovery. Inspect whether recovery left a child attached before deciding what to dispose.

**Regression case.** Create A, B, C, hide B, move C ahead of A, then reveal B. Compare logical order, native order, selected names, callback counts and ownership. Repeat with a throwing predicate and with a throwing notification listener. Those failures happen on different sides of commitment.

## Property and event propagation

A component constructs UIProperty values through its own Property helper. The property checks owner access, validates and coerces untracked, compares with EqualityComparer, enforces the reactive write guard and stores the value. OnChanged and downstream observers can throw after storage. UIState offers independent tracked data with affinity while subscribed. Neither type supplies automatic background dispatch.

A reactive read records a dependency against the current effect. Run establishes an execution frame, clears the observed set and prunes subscriptions that were not reread, even during unwinding. A conditional read changes the future subscription set. Untracked suspends dependency discovery. The execution-depth write guard is separate. Running another effect recursively or changing tracked state from presentation code can fail.

ComponentContext.Bind validates the property's owner. It registers cleanup and runs an initial untracked application under IsSynchronizing. React creates a tracked effect. Subscribe registers removal before attaching native events. All three belong to a particular native mount. Prefer named local handlers when removal needs the same delegate. A closure over a logical component can outlive the control it once presented.

The generic UI<T> wrapper resolves a selector to a public readable/writable property. A corresponding dependency property enables native notifications. The binding keeps an initialization flag, reconciles with the created control and guards feedback. When diagnosing missing initial text, compare the binding's initial value, the native configuration and reconciliation. Dynamic aliases are resolved by TryGetMember.

## Extending composition safely

A new representation often belongs in a solution. For a new domain value start with a local SolutionDeclaration<TSource,TResult>. For built-ins inspect the following chain.

1. **C# binding.** Add, Insert, With, Finish, window forwarding and explicit-expression forms have overload sets. Check OverloadResolutionPriority and the result type received by the caller. Include a boxed value, a constrained generic and null in compile fixtures.
2. **Routing.** CompositionResolver unwraps explicit and lifted inputs, considers identity, rejects null collection contracts and chooses a wrapper for recognized collections. A lifted alternate may become UIField directly. For ordinary input inspect SolutionNormalizer.
3. **Selection.** StandardSolutions registers named declarations and default or general associations. SolutionResolver chooses explicit, default, general or null fallback. SolutionRegistry maintains the identity shortcut. A new general rule can affect existing sources beyond its intended set.
4. **Execution.** SolutionPipeline tracks active sources by reference. ResolveMember carries declared member types and coordinates through nested work. Validate the declared result, prevent cycles and preserve logical identity. A result violating an ownership contract must not be treated as a harmless missing representation.
5. **Insertion.** Compose checks expectedType and records commitment. A temporary collection's resources must be released if composition fails before commitment. Keep TypedResult's distinction between a failed operation and an inserted diagnostic.

Collection acquisition and materialization address different resources. Acquisition records ownership of supplied logical members so they can be released without removing a subsequently transferred child. Materialization stages changes such as constructing a concrete child for a writable null position. The wrapper owns the private presentation and its solution result. ResolveCore releases the old presentation before solving again. No transaction spans all application data, field callbacks and native state.

## Changing an editor

A field retains a declared ValueType even when the value is null. Explicit implementation, registered default and standard implementation are considered on the normal preparation path. FieldImplementationPipeline checks compatibility and validates input and coerced output. PreparedFieldImplementation chooses the editable or read-only factory. UIField.Rebuild discards the previous generation, clears synchronization callbacks and unmounts and releases old content before acquiring a fresh result.

The generation check prevents a callback from a previous editor from committing into the next editor. Synchronize callbacks run immediately on registration. The field enumerates a snapshot and stops if the active list changes. SetFromUI checks editability and compatibility, then reports changed accepted values. Use separate tests for programmatic assignments and for user commitments.

For numeric changes inspect NumericConstraintInterpreter before the native control. Test open and closed endpoints, singleton intervals, exclusions, representability after double conversion and a rejected draft. For nullable types, inspect how presence constraints and the last usable inner value are combined. For rank-three arrays, a representation is built per coordinate using the prepared member type. The active generation and array identity guard each in-place edit. Coordinate offsets account for CLR lower bounds. The field notifies even though array identity survives. Direct external writes bypass this path. Lower ranks lack that same built-in field branch.

## Layout is several independent decisions

**Basic layout.** UIStack's expanding panel changes contribution along one axis. UIWrap delegates wrapping. UIGrid stores a rectangular array and bridges logical identity to row and column on a native grid. UIFlexGrid solves more complex occupancy. UIGrid3D uses ordinary grid planes, with its own presentation, depth controls, occlusion and retention. A depth plane is distinct from a window overlay.

**Flexible grid.** Begin with the occupancy and member structure, then inspect effective preferences. UIGridAllocationSolver.Solve snapshots inputs, validates them, builds both axes and diagonal separation choices, reconciles the axes, validates the candidate, redistributes and validates again. The result combines outcome flags. Keep normalized finite bounds, ordering and separation checks independent of native space. The numerical solver is deliberately isolated from eligibility, reactive state and painting.

UIGridEffectiveGeometry transforms allocations, considers coverage and released regions, and handles greedy expansion and conflict checks. GridLayoutPanel and member hosts map the result to native size. GridBoundaryGeometry and GridBoundaryOverlay derive decorative geometry. An incorrect perimeter can be a boundary extraction defect even when allocation is correct. Compare cached allocation and effective geometry separately when an eligibility or preference change appears stale.

**Universal bounds.** NativeBoundsController supplies measure and arrange behavior to the verified native controller. Natural measurement is the baseline even under concrete extents. UIElement.MeasureNaturalBounds can enter DefineBounds with a valid NaturalBoundsContext. Auto preserves ordinary measurement where no override applies. Configured bounds resolve through SpatialLayout. Distinguish natural size, contribution to the parent, presentation dimensions, displacement and clipping. Relinquish reduces contribution. Visual movement by itself does not. Verify hit testing after parent relayout, rotation, clipping and reset to Auto.

**Layers.** UILayerCollection reserves owned subroots and tracks native presentations. WindowLayerHost tracks ordering, visibility and geometry relative to native anchors. UIFoldout owns a specific layer and transition state. Test reversal, owner removal, lost anchors and cleanup during a frame. Verify the path in a managed window before diagnosing a missing overlay on an integrated root.

## Trees, native rows and asynchronous work

UITreeView retains its native TreeView. Creation disables native reordering and dragging. The Items and Paths partials own key handling. Interaction synchronizes file selection, installs event handlers and connects row realization. Rendering and Guides work with recycled native visuals. Follow node identity across scrolling rather than assuming the container still represents the item it displayed earlier.

Operations assigns separate keys to initialization, selection and each folder. Concurrent work on one key can be dropped. A new selection cancels the old one. Collapse has independent notification. Population owns a continuation row, progress marker and cancellation cleanup. A late progress report must still match that operation and a live node. Recovery distinguishes initial, first-open, more and notification failures. Errors can be displayed in a row while the outer operation logs the exception. A retry can encounter data already appended earlier.

Maintain two budgets for large inputs. The application can cache many domain records. Native TreeViewNode count still grows with each materialized page. The one-item path scans siblings repeatedly. Use the batch overload with local keys and measure UI-thread time, outstanding operations and retained nodes after disconnect.

## Cleanup, errors and release

| Boundary | What survives failure |
|---|---|
| Predicate evaluation before commit | Prior eligibility is restored and structural rollback attempted |
| Property subscriber after storage | The accepted value may remain changed |
| Collection re-resolution | The new source may remain while content becomes an error or disappears |
| Native construction | Render transaction unwinds controls since the current checkpoint |
| Scheduled deletion | The queued operation checks parent and ownership versions again |
| Native restoration guard | A failed attachment teardown can deliberately retain lifetime resources |

Within a native control, Cleanup removes its registered list and executes actions in registration order, collecting exceptions. Transaction rollback traverses newly recorded controls in reverse. Never assume those two orders coincide. Inspect flattened exceptions as well as the original error.

The native layer has an unusually narrow compatibility boundary. Verify Windows x64, the exact Microsoft.UI.Xaml.dll image and the control-specific checks before drawing conclusions from a failure. Preserve UI-thread attachment and disposal, lifetime references, live-instance registration and restoration guards. A matching package version or a passing screenshot cannot validate native memory safety. See [review R1 and R4](Review.md).

## Verification plan

From a full Windows checkout build the library first, then use the original tests and a separate app restored from a newly packed local package. Example commands run from the repository root in a configured Windows development shell.

```powershell
dotnet build .\FlowUI.WinUI\FlowUI.WinUI.csproj -c Debug -p:Platform=x64
dotnet build .\FlowUI.WinUI\FlowUI.WinUI.csproj -c Release -p:Platform=x64
dotnet pack .\FlowUI.WinUI\FlowUI.WinUI.csproj -c Release -p:Platform=x64 -o .\artifacts
```

Confirm the nupkg contains the intended assembly, package README, target and both bootstrap assets. Use an isolated package cache or a unique test package version. Verify the actual resolved assembly in both startup modes. A source reference can hide a packaging defect.

Run the same scenario under Debug, Release and published output. Include hide/show, move, clone, repeated mounts, cleanup following injected failure, active async work at shutdown, and both matching and unsupported runtimes. Record observed event order, rendered result, exception chain, active controller counts and any memory trend. The supplied archive does not contain the test harness needed to report a pass count.
