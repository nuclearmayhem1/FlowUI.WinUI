# FlowUI.WinUI 3.0.0 source review

**Decision.** I would keep the current build tied to a verified x64 environment and correct the starter projects before recommending it for general deployment. The most important release risk is in the ordinary rendering path. Even an application that never opts into custom bounds depends on an exact native image. The other high-priority concerns are silent collection-field output and failure recovery at the native lifetime boundary.

## Scope and confidence

This is a static review of FlowUIFinalSourceBatch.zip. The [source map](SourceMap.md) records 211 handwritten C# files, 25,015 physical lines, 294 type declarations combined into 257 types, and the archive fingerprint. The [glossary](Glossary.md) covers 2,800 explicit member declarations. I used a C# syntax tree for enumeration and traced the principal contracts, ownership, error handling and state transitions through source. Coverage of declarations does not constitute a line-by-line correctness proof.

I also inspected the library project, package bootstrap, solution references, previous context documents and both formats of starter projects. The root context files describe 1.0.0. Generated outputs, previous packages, binaries and deleted sibling projects are excluded from assurance. No .NET SDK or Windows UI runtime was available here. The test project referenced by the solution was stripped. The checks below are proposed reproductions, with no claim of executed Windows tests. No source or repository README changes are included.

## High priority

### R1 · Ordinary rendering requires an exact native image

**Confirmed constraint, deployment impact depends on the machine.** [WinUIRenderer](api/WinUIRenderer.md) in `Rendering/WinUIRenderer.cs` L101–124 attaches bounds after Render. `Rendering/NativeLayout/NativeBoundsController.cs` L14–20 calls [NativeCoreController](api/NativeCoreController.md) unconditionally. Its L71–92 reject unsupported configurations. `Rendering/NativeCoreCompatibility.cs` L19–22 and L229–258 check Windows x64 and the image fingerprint. The application can encounter render error presentations even with a basic UIText. A matching NuGet version cannot establish native compatibility.

**Check.** Mount one ordinary label on the recorded baseline, a serviced runtime with another hash and a non-x64 process. Inspect actual rendered content and error policy, not merely process survival. See [the fingerprint](topics/hosting.md).

**Recommendation.** Advertise the boundary at startup with a single actionable diagnostic. Evaluate a documented stock WinUI path for cases needing no interception. Keep unsupported images fail-closed. A new profile needs independent native verification.

### R2 · All four starter variants diverge from the reviewed release

**Confirmed configuration mismatch plus trimming risk.** `FlowUI.WinUI.csproj` L28 specifies 3.0.0. Under `ProjectTemplates/DotNet`, Integrated/FlowUIApp.csproj L8 and L60–64 and Standalone/FlowUIApp.csproj L8 and L61–65 select 1.0.0, advertise additional architectures and enable trimming outside Debug. The csproj payloads in both Visual Studio template ZIPs also reference 1.0.0 and enable non-Debug trimming. `Core/Component/ComponentConstruction.cs` L13–35 reflects constructors. CompositionResolver, UI<T> and standard field factories use runtime generic activation or reflective lookup. This establishes risk, not proof that trimming caused any particular prior crash.

**Check.** Generate clean projects from the four templates, print resolved package versions, publish Release x64 and exercise a null typed element, a collection created from object, a nullable enum field and a dynamic native binding. Compare trim settings and inspect linker warnings.

**Recommendation.** Generate all templates from a versioned source, align architectures with support, keep trimming disabled until metadata roots are justified and tested, and gate release on package-consumer smoke tests. The bundled historical nupkg files are unsuitable evidence for the 3.0.0 package.

### R3 · A direct collection field can silently have no presentation

**Confirmed path.** [UIField](api/UIField.md) in `Components/UIField.cs` L42–55 skips preparation for non-string enumerable types without an explicit implementation. Only rank three enters the special builder. Rebuild returns early at L87–90 when neither path applies. Even a default registered for that collection type is bypassed because ordinary preparation never runs.

**Check.** Compare `new UIField<int[]>(new[] { 1 })`, `new UIField<int[,]>(new int[1,1])`, a list field, a rank-three field and `new UICollection1D<int>(new[] { 1 })`. Inspect both Value and the content host. Repeat with a registry default and an explicit implementation.

**Recommendation.** Define which shapes are supported. Route registered implementations through preparation or emit an explicit unsupported-shape diagnostic. Preserve the intentional parameterless placeholder. Until then use [the collection recipes](topics/collections.md).

### R4 · Failed native restoration can outlive the mount

**Conditional lifetime risk.** `Rendering/NativeCoreController.cs` L141–176 checks the dispatcher, writable memory and expected current table before removing the active registration and releasing identity. `Rendering/WinUIRenderer.cs` L481–505 removes the cleanup list before executing it. A failed restoration leaves the controller retained with no normal replay of that list. Continuing to hold identity may be essential to native safety. Blindly releasing it could be worse.

**Check.** In an isolated test host use a controlled failure seam around restoration. Assert that a failed controller is identifiable, other cleanup still runs, the application receives diagnostics and shutdown behavior is defined. Compare ActiveCount against baseline after ordinary rollback and repeated unmount.

**Recommendation.** Explicitly represent restoration failure, retain required ownership, surface a fatal or quarantined state and allow recovery only after revalidation. Never force a write over an unexpected native table.

## Medium priority

### R5 · Reusing a tree model corrupts existing node semantics

**Confirmed aliasing.** `Components/UITreeView.Items.cs` L45–67 updates the supplied TreeItemData and stores the same reference as Content. `Components/UITreeView.Operations.cs` L86–103 keeps first-open state on that data. `Core/Component/Tree/TreeItemData.cs` exposes mutable identity and kind.

**Check.** On the UI thread insert two different parent folders. Call AddFolder(data, first) and AddFile(data, second) with the same data object and key. Inspect the first node's IsFolder and HasUnrealizedChildren. The first flag changes through the shared object while its native node still describes the original folder. Reusing the model twice as folders can also share first-open state.

**Recommendation.** Reject already-owned data, copy it on insertion or separate per-node lifecycle from the supplied model. For now allocate one model per node and preserve its key.

### R6 · Combo selection assumes an immutable previous list

**Confirmed with mutable input.** `Components/UIComboBox.cs` L17–44 retains the original IReadOnlyList reference. A list exposed through this interface can shrink. SelectedItem indexes without an upper-bound check and Reconcile reads old[index] after assigning the replacement to _previous.

**Check.** Construct a combo with a two-item List and index 1. Remove the last entry from that list. Read SelectedItem or assign a fresh one-item list. The old index is out of range. A notification exception can arrive after Items has already changed.

**Recommendation.** Document snapshot semantics, defensively copy or retain a stable selected value, and validate the old index. Test equal duplicates, removed selections and a list reordered in place.

### R7 · A custom template name can break later built-in lookup

**Initialization-order risk.** `Core/Presentation/TemplateRegistry.cs` L9–35 uses Dictionary.Add and forces both built-in static initializers inside Get. `Templates/TextTemplates.cs` registers Heading by its short name. In a fresh process, registering a TextBlock key named Heading before built-in initialization can cause the later static initializer to fail. If built-ins have already run, the duplicate fails at registration instead. Concurrent registry mutation is also unguarded.

**Check.** In separate fresh processes perform both orders, then request an unrelated preset. Record the first exception and whether further lookups work.

**Recommendation.** Initialize built-ins deterministically, reserve their names and define synchronization or startup-only semantics. Prefix application keys meanwhile.

### R8 · Changing a collection solution can leave old visuals

**Confirmed behavior, intent needs a decision.** `Components/UICollection.cs` L35–65 resolves on Source assignment but only stores the Solution. `Core/Component/CompositionResolver.cs` L44–51 can assign the same property and return the existing wrapper. The visual tree can reflect the previous declaration until Resolve or another mutation.

**Check.** Mount a linear wrapper, change to the compatible wrap declaration, inspect the presentation, then call Resolve and inspect again. Repeat through SetExplicit. Verify the same wrapper remains owned and the old private content is released once.

**Recommendation.** Document deferred application as a contract or expose one explicit change-and-resolve operation. Avoid silent behavior changes to existing users relying on batching.

### R9 · Current-generation checks stop stale editors but do not isolate cloned arrays

**Confirmed sharing, policy dependent.** `Components/UIField_T.cs` forwards Value to the clone. `Components/UIField.cs` L125–150 writes the same rank-three array in place and notifies only the acting field. Two fields can observe the same mutated object with one presentation still displaying an earlier value. Captured OnEdited handlers can also still target the first screen.

**Check.** Clone a rank-three field, mount both, edit a cell in one and compare array identity, displayed cell values and event counts.

**Recommendation.** Decide whether mutable values are shared by design. Demonstrate a factory with an array copy for independent editing or supply shared change notification for intentionally linked editors.

### R10 · A reopen during population can lose its notification

**Confirmed scheduling behavior, application effect depends on hook semantics.** `Components/UITreeView.Operations.cs` L57–74 ignores an already active key. Expansion uses the node key, while collapse uses a new key. Closing and reopening while the first request is pending does not enqueue a second open. When the initial request finishes, its OnFolderOpened can also run after a close.

**Check.** Hold first load with TaskCompletionSource, collapse and optionally reopen, then complete. Record callback order, native expansion and cancellation. Also exercise an active continuation.

**Recommendation.** Specify whether these callbacks describe physical transitions or successful load cycles. If transition-exact delivery is required, separate transition notifications from deduplicated work or track a desired-state generation.

### R11 · A failed second mount can disturb the first field or collection

**Static failure trace requiring a WinUI reproduction.** `Rendering/WinUIRenderer.cs` L194–229 distinguishes a parentless root from a private subroot. It rejects a second live mount of a private subroot. In `Components/UIField.cs` L169–179 and `Components/UICollection.cs` L301–314, Configure stores a single _context before calling MountPresentation. A second root presentation can overwrite the first context, fail the private mount, then clear the new context in rollback without restoring its predecessor. The first live editor can lose the path used to replace private content.

**Check.** On the same dispatcher mount a field with a nonempty presentation twice, retaining both host handles. Inspect render diagnostics and the first host after toggling CanEdit. Repeat with a collection and Resolve. Compare active mounts, content and ownership before and after each teardown.

**Recommendation.** Decide whether these compound components allow simultaneous presentations. Reject a second live context before mutating the first, or design per-scope private presentations. Use a factory per surface until verified.

## Additional maintenance observations

* `Components/UITreeView.Items.cs` FindChild scans siblings on every single insert. AddMany indexes siblings once per batch. Loading N distinct siblings one at a time has quadratic lookup cost. Repeated large batches still revisit existing nodes. Profile elapsed time, memory and retained native node count separately from row virtualization.
* `Components/UICollection.cs` L129–191 releases the previous presentation before resolution and mutates source data before rebuilding. A recoverable error presentation is a valid outcome even after data changes. Define recovery semantics before promising atomic edits.
* `WinRTLayoutExperiment.cs` includes a global public LayoutOverrideProxy at L440. No other handwritten file references that type by name. The project shows no source exclusion for it. Inspect the published assembly, then consider moving the experiment to a separate project. Check compatibility before removing a published type.
* Previous context files claim 1.0.0 and a narrower namespace model. Keep the version label, operator inventory, template projects and supported runtime matrix synchronized with future releases.

## What to preserve

The renderer differentiates cleanup of a failed render transaction from cleanup of a single control. Field editing validates generation before write-back. Deferred deletion checks ownership versions. Tree progress callbacks verify session identity. These protections warrant regression tests before simplification. The [maintainer guide](UserMaintain.md) gives the test sequence I would run next.
