# FlowUI.WinUI 3.0.0 · Framework engineering context

Use this file when modifying the library itself. The snapshot contains the WinUI implementation. Other solution projects were intentionally stripped. Prior context documents target 1.0.0. Read current declarations, implementation and tests from a complete checkout before relying on historical intent. Never report a package or runtime pass from source inspection.

## Working contract

Build a hypothesis from the failing phase. Identify the input, static overload, logical owner, native presentation scope, dispatcher, expected lifecycle and observable consequence. State what is stipulated, what follows from code and what still needs measurement. Preserve the smallest invariant-bearing boundary that solves the problem. When evidence contradicts a foundational assumption, revisit that assumption before compensating in the renderer.

Use current code as evidence of behavior. An existing anomaly is not automatically a design requirement. The source review identifies those ambiguities. Avoid making a global framework change to hide an invalid application ownership pattern. Preserve the C# declarative API, native WinUI destination and existing app conventions unless the task explicitly changes them.

## Entry points and contracts

Paths relative to FlowUI.WinUI. Core files use multiple namespaces. Do not infer a namespace from directory alone. The public component bases, properties, tree models and UIField are in FlowUI.WinUI.Core. Built-in controls and wrappers mostly live in FlowUI.WinUI.Components. Expressions use Core.Component, declarations use Core.Component.Solution, fields use Core.Component.Field and NativeBinding uses Core.Components. Native presentation uses FlowUI.WinUI.Rendering.

| Change | Entry files | Invariants to preserve |
|---|---|---|
| Package or app startup | FlowUI.WinUI.csproj, Build/FlowUI.WinUI.targets, App.xaml(.cs), Core/Applications, Core/Windows | One application definition and entry point, ownership of window root, UI dispatcher and teardown |
| Composition | Core/Elements/UIContainer.Overloads.cs, UIContainer.Composition.cs, Core/Composition/CompositionExtensions.cs, Core/Component/CompositionResolver.cs | Static return contracts across all syntaxes, null materialization, single ownership, temporary release |
| Structure | Core/Elements/UIElement.cs, UIElementCollection.cs, UIContainer.cs | Parent, names, ownership version, authority, logical order, transaction boundaries |
| Eligibility | Core/Composition/ConditionalEvaluator.cs and ConditionalExtensions.cs | Descendants first, rollback before commit, controlled publication, distinct subroot authority |
| State | Core/Reactivity/UIState.cs, UIProperty.cs, ReactiveEffect.cs | Equality, thread access, tracking, write exclusion, subscriber disposal |
| Components | Core/Component/Component.cs, ContainerComponent.cs, ComponentContext.cs, ComponentPipeline.cs, ChildHost.cs | Self type, native availability, bind ownership, setup and teardown symmetry |
| Native wrapper | Components/UI.cs, Core/Component/NativeBinding.cs | Alias uniqueness, dependency property verification, initialization and feedback guard |
| Rendering | Rendering/WinUIRenderer.cs | Root authority, host identity, per-scope state, checkpoint unwinding, native child order |
| Styles | Core/Presentation plus UIElement.cs | Scope resolution, passive versus reactive work, matching and conventions |
| Data | Core/Component/Expression, Solution, Collection and Solutions | Subject type, parameters, shape, recursion, result identity, registration precedence |
| Editing | Components/UIField.cs, UIField_T.cs, Core/Component/Field | Coercion, accepted edits, generation checks, member coordinates |
| Layout | Core/Geometry, Core/Component/GridSolver, GridLayout, UIGridEffectiveGeometry partials, Components/UI*Grid* | Natural measurement, structural occupancy, allocation, effective geometry and painting are separable |
| Native integration | Rendering/NativeCore*, NativeIdentityResolver, NativeLayout, Spatial* | Fail closed, native lifetime, layout ownership, matching cleanup |
| Tree | Components/UITreeView.* and Core/Component/Tree | Central hooks, native rows, cancellation, continuation identity, key and selection invariants |
| Overlay | Components/UILayer.cs, UIFoldout.cs, Core/Elements/UILayerCollection.cs, Rendering/WindowLayerHost.cs | Reserved content, stable ordering, anchor relationship, owner and frame lifecycle |

## Change protocols

### 1. Change composition or add a solution

Trace Add and Insert through UIContainer.Compose. Compare With and Finish, window forwarding, initializer calls, dynamic access, named assignment and explicit expressions. Test static primitive, element, typed-null element, boxed primitive, IList<T>, IReadOnlyList<T>, IEnumerable<T>, jagged, rectangular and lifted variants. OverloadResolutionPriority affects compilation. Changing one overload can alter unrelated consumer code.

Prevalidate destination before resolving. Preserve the identity fast path only when registry state permits it. Unwrap explicit and lifted expression data without losing the declared subject. Alternate representation can return a field before the normal solution path. A declared collection contract with null source differs from an empty collection. Existing UICollection can receive a declaration without immediate re-resolution.

Check SolutionNormalizer → SolutionResolver → SolutionRegistry and SolutionPipeline.Execute. Registration by name differs from automatic selection. Concrete defaults precede general matches. Check pattern reference replacement, ambiguity at a tier and token removal. Keep protected primitive return types compatible with typed overloads. Enforce declared result type, non-null representation, UIElement identity, active-reference cycle detection and coordinate propagation. Distinguish skipped output and a returned UIError from a successful typed value.

For temporary wrappers preserve CollectionAcquisitionScope, CollectionAcquisitions and CollectionMaterialization. Roll back staged writes and release resources according to actual commitment and ownership version. Collection mutation can predate a failed ResolveCore. Do not claim domain rollback without a separate mechanism. A clone must not acquire a live sibling's private presentation.

### 2. Edit an ownership or notification path

Identify ordinary parent, owning window, reserved layer, subroot owner and root mount count. Parent alone cannot establish freedom to reparent. Inspect UIElementCollection.ValidateOwnership, ValidateName, Transfer and ReconcileCore. Check same-parent move and cross-parent transfer independently. Preserve declared structural owner callbacks and authority. A component-specific coordinate model and ordinary Children must commit coherently. Check for structural work during style application, reconciliation, publication and evaluation.

ConditionalEvaluator maintains thread-local frames. Nested evaluation needs authorized distinct subroot and every enclosing phase Publishing. Evaluation failures restore recorded eligibility in reverse before rollback. Commit and publication errors are a different class. Where deferral is necessary, capture ownership generation and recheck on dispatch just as deferred deletion does. An already-detached source should not mutate the replacement.

UIProperty verifies owner, prepares untracked, validates then coerces and compares before write. UIState subscriptions establish thread affinity. ReactiveEffect tracks by read, restores prior ambient context in finally and prunes stale subscriptions. Untracked clears collection of dependencies, leaving the execution-depth guard intact. Check equal value, changed value, reentrant observer, dropped branch and subscriber exception. State can be stored even if notification throws.

### 3. Add a component or change a native lifecycle

ComponentConstruction validates visible concrete logical types. It caches the unique shortest public constructor with only optional non-params arguments. Preserve this constructor in published output. Component<Self,TNative> and ContainerComponent<Self,TNative> validate their self type. CreateClone must return an independent logical instance of the correct type. Shared closures and mutable values deserve explicit policy.

Typical order is creation, VerifyNativeAvailable, optional child host and SyncChildren, Configure, ApplyTemplateScopes, ApplyNativeConfigurations, Connect, native bounds attachment, layer presentation and thread-affinity release registration. Compound controls can redirect native configuration. Bind requires an owned UIProperty and uses untracked immediate synchronization. React owns a tracked effect. Subscribe records removal before attachment. Keep per-mount variables in closures unless the component deliberately retains a single native instance.

MountCore verifies window, parent, subroot and layer authority. Save the returned Border host. SyncChildren maintains a map by reference, native order and eligibility handlers. Check ineligible and skipped siblings when calculating a native index. IChildHost.Move can fail before removal, during insertion or during recovery. Preserve detached-state reporting. MountSubroot requires prior acquisition and a matching context. Early unmount, logical release, automatic owner cleanup and deferred deletion are distinct. Test repeated and simultaneous presentation attempts. A single _context field is a warning sign.

RenderTransactional records a checkpoint and presentation scope. Failure unwinds new controls in reverse and releases affinity. Per-control Cleanup removes its list before running actions in registration order, collecting failures. Do not change either order without fault injection. LogicalErrorPolicy handles selected composition failures. WinUIRenderer.ErrorMode handles rendering failures including DeferredDelete. Check contract and aggregate exceptions before converting errors to presentation. Verify owners, counters and live handlers after recovery.

### 4. Add an editor

Use FieldImplementation<T> for independent factories or a preparation function returning PreparedFieldImplementation<T>. Check FieldImplementationPipeline for explicit, registered and standard selection. Preserve accepted type on input and output of coercion. Synchronize runs immediately. SetFromUI only reports changed accepted edits. Programmatic writes do not publish OnEdited. Rebuild replaces the generation, unmounts old content and installs a new factory result. Test a stale captured callback after switching CanEdit.

NumericConstraintInterpreter owns legal-domain semantics. Use typed comparison inputs, neighboring strict bounds, exclusions, empty sets, singleton ranges, nonfinite values and exact double conversion tests. Preserve separate text, NumberBox and slider commitment. A nullable wrapper can impose presence independently from inner constraints. Compare enum missing members and invalid intermediate text.

Rank-three fields normalize the array, choose its solution, prepare one member implementation and close over CLR coordinates with lower-bound offsets. Active requires a current generation, same array and editability. Member writes coerce, compare, mutate, notify and publish the whole array. Lower-rank enumerable fields without explicit implementation skip preparation. Query the desired contract before extending them. Keep separate tests for ordinary collection composition, alternates, field default registration and cloning.

### 5. Change layout

Do not couple numerical allocation to native controls, eligibility or painting. UIGrid is distinct fixed occupancy. UIFlexGrid normalizes spans, preferences and effective geometry. UIGrid3D owns independent ordinary UIGrid planes. Cache invalidation must track the stage affected. Start with a tiny labeled occupancy and compare exact member order across stages.

UIGridAllocationSolver.Solve takes a snapshot, validates, builds independent axes and diagonal pairs, reconciles cross-axis choices, validates, redistributes and validates again. Preserve finite normalized rectangles, separation, convergence and outcome flags. Run symmetry, permutation, extreme weight, zero area, unbounded parent, offset, collision and deterministic repeat fixtures. UIGridEffectiveGeometry transforms, collects relinquished regions, checks coverage and reclaims feasible space. Inspect GridLayoutPanel measurement and GridBoundaryGeometry separately.

Natural layout starts with native original measurement, including concrete extents. DefineBounds is an optional component override. Auto normally passes through. Presentation and measure contribution can diverge. Explicit Relinquish changes contribution. Check reset of displacement and overflow clip, remeasure without arrange, anchor changes, native transforms, hit testing, remount and multiple scopes. Ordinary UILayer needs a FlowUI window. Check stable Z ordering, hidden anchors, external dismissal and folded animation reversal.

### 6. Diagnose native integration

The supplied build targets net10.0-windows10.0.19041.0 and C# 14 with Windows App SDK 2.7.0. NativeCoreCompatibility requires Windows x64, Microsoft.UI.Xaml.dll image size 0xE83000 and hash 92F7B9B7FD0A26368C6A28AFB34697A80AB88349032A701C86BCF89009916D76. The ordinary rendering path attempts attachment. A package version does not prove loaded binary identity or per-object compatibility.

Preserve runtime, native identity, target validation, UI-thread checks, exclusive ownership and restoration ordering. Never relax checks to make a new version appear supported. A failed restoration can retain a controller and native lifetime reference. Keep that state observable. Verify cleanup with isolated failure injection and instrumentation. Separate WinRTLayoutExperiment.cs from evidence about active rendering. Use a Windows debugger and the actual published app to establish runtime behavior.

### 7. Change native tree behavior

UITreeView.GetNative caches one TreeView. The clone copies settings and handlers but starts with fresh native data. Use native model rows, native continuation rows and scoped operation contexts. Avoid per-node logical subscriptions. Validate local keys and node membership before modifying a destination. Item data can alias across parents. Batch overloads avoid repeated sibling scanning within a page.

RunOperation suppresses active duplicate keys. Initialization and selection have independent keys, expansion and load-more can share a node key, collapse uses an independent key. Selection requests cancel previous work. Disconnect cancels active sources and invokes registered cleanup. A progress callback must match the current marker, token and node. Retry routing depends on TreeRetryKind. Test duplicate key, partial append then failure, first-open retry, rapid reopen, query replacement, cancellation after await, recycled native rows, lost selection, guide geometry, pending continuation and remount. Keep full-cache and visible-node counts distinct.

## Evidence to request before approving a change

* Exact commit or archive, target, architecture, selected package and runtime hash, Debug or published Release, host mode and trim settings.
* A minimal failing sequence with initial state, expected and actual result, the first inner exception and a trace of ownership, lifecycle and event order.
* Compile fixtures for source compatibility, deterministic logical tests, actual WinUI dispatcher integration tests and a clean package consumer. Compare resource counts before and after a failed mount and normal teardown.
* Scope of remaining uncertainty. The supplied snapshot excludes sibling tests. Historical totals do not certify current behavior. See Review.md for the specific unverified reproductions.

## Implementation lookup

The following compact routing index maps the source areas to their explicitly declared types. Partial types can appear on multiple paths. Refer to the exact source for private signatures and to the complete glossary for overloads.

### Library root

* `App.xaml.cs` — `RuntimeApplication`, `UIRuntime`
* `WinRTLayoutExperiment.cs` — `WinRTLayoutExperiment`, `LayoutOverrideProxy`

### Components

* `UI.cs` — `UI<T>`, `UI<T>.IBinding`, `UI<T>.Binding<TValue>`
* `UIButton.cs` — `UIButton`
* `UICollection.Generic.cs` — `UICollection<TSource>`
* `UICollection.cs` — `UICollection`
* `UICollection1D.cs` — `UICollection1D<T>`
* `UICollection2D.cs` — `UICollection2D<T>`
* `UICollection3D.cs` — `UICollection3D<T>`
* `UICollectionEnumerable.cs` — `UICollectionEnumerable<T>`
* `UICollectionList.cs` — `UICollectionList<T>`
* `UICollectionReadOnlyList.cs` — `UICollectionReadOnlyList<T>`
* `UIComboBox.cs` — `UIComboBox<T>`
* `UIError.cs` — `UIError`
* `UIExpander.cs` — `UIExpander`
* `UIField.cs` — `UIField`
* `UIField_T.cs` — `UIField<T>`
* `UIFlexGrid.Appearance.cs` — `UIFlexGrid`
* `UIFlexGrid.BoundaryGeometry.cs` — `UIFlexGrid`
* `UIFlexGrid.Geometry.cs` — `UIFlexGrid`, `UIFlexGrid.AllocationCache`, `UIFlexGrid.EffectiveGeometryCache`
* `UIFlexGrid.Rendering.cs` — `UIFlexGrid`, `UIFlexGrid.GridComposition`
* `UIFlexGrid.cs` — `UIFlexGrid`
* `UIFoldout.cs` — `FoldoutAnimation`, `UIFoldout`
* `UIGrid.cs` — `UIGrid`, `UIGrid.NativeGridHost`
* `UIGrid3D.Occlusion.cs` — `UIGrid3D`, `UIGrid3D.Plane`
* `UIGrid3D.Presentation.cs` — `UIGrid3D`, `UIGrid3D.LocalPresentation`, `UIGrid3D.PlaneHost`, `UIGrid3D.Plane`
* `UIGrid3D.cs` — `UIGrid3D`
* `UIImage.cs` — `UIImage`, `UIImage.ImageFailure`
* `UIIndicator.cs` — `UIIndicator`
* `UILayer.cs` — `UILayer`
* `UINumberBox.cs` — `UINumberBox`
* `UIProgress.cs` — `UIProgress`
* `UIScrollViewer.cs` — `UIScrollViewer`
* `UISlider.cs` — `UISlider`
* `UIStack.cs` — `UIOrientation`, `UIStack`, `UIStack.ExpandingStackPanel`
* `UIText.cs` — `UIText`
* `UITextBox.cs` — `UITextBox`
* `UIToggle.cs` — `UIToggle`
* `UITreeView.Appearance.cs` — `UITreeView`, `TreeInfrastructureStyles`
* `UITreeView.Guides.cs` — `TreeGuideMode`, `TreeGuideStyle`, `UITreeView`, `UITreeView.GuideSegment`, `UITreeView.GuideRow`
* `UITreeView.Interaction.cs` — `UITreeView`
* `UITreeView.Items.cs` — `UITreeView`
* `UITreeView.Loading.cs` — `TreeRetryKind`, `TreeContinuationData`, `UITreeView`, `UITreeView.ContinuationCommand`
* `UITreeView.Operations.cs` — `UITreeView`
* `UITreeView.Paths.cs` — `UITreeView`
* `UITreeView.Recovery.cs` — `UITreeView`
* `UITreeView.Rendering.cs` — `UITreeView`, `UITreeView.RowPresentation`
* `UITreeView.cs` — `UITreeView`
* `UIWrap.cs` — `UIWrap`

### Core

* `ChildHostMoveException.cs` — `ChildHostMoveException`
* `LogicalContractException.cs` — `LogicalContractException`
* `LogicalErrorMode.cs` — `LogicalErrorMode`
* `LogicalErrorPolicy.cs` — `LogicalErrorPolicy`

### Core/Applications

* `ApplicationExtensions.cs` — `ApplicationExtensions`
* `RuntimeHost.cs` — `RuntimeHost`
* `UIApplication.cs` — `UIApplication`
* `WindowActivationPolicy.cs` — `WindowActivationPolicy`

### Core/Component

* `ChildHost.cs` — `ChildHost`, `ChildHost.PanelChildHost`
* `Component.cs` — `Component<TComponent, TNative>`
* `ComponentConstruction.cs` — `ComponentConstruction`
* `ComponentContext.cs` — `ComponentContext<TNative>`
* `ComponentPipeline.cs` — `ComponentPipeline`, `ComponentPipeline.NativeConstruction<TNative>`
* `CompositionResolver.cs` — `CompositionResolver`
* `CompositionResult.cs` — `CompositionResult`
* `ContainerComponent.cs` — `ContainerComponent<TComponent, TNative>`
* `ExplicitExpression.cs` — `IExplicitExpression`, `ExplicitExpression<TSource>`, `ExplicitExpression<TSource, TResult>`
* `IChildHost.cs` — `IChildHost`
* `IComponent.cs` — `IComponent`
* `INativeConfigurable.cs` — `INativeConfigurable<TElement, TNative>`
* `INativeElement.cs` — `INativeElement`
* `NativeBinding.cs` — `NativeBinding<T>`
* `NaturalBoundsContext.cs` — `NaturalBoundsContext`
* `SolutionExtensions.cs` — `SolutionExtensions`
* `SpatialMeasureContext.cs` — `SpatialMeasureContext`
* `SpatialMeasureMember.cs` — `SpatialMeasureMember`
* `UIGridBoundaryStyle.cs` — `UIGridStrokePattern`, `UIGridBoundaryStyle`
* `UIGridEffectiveGeometry.Coverage.cs` — `UIGridEffectiveGeometry`
* `UIGridEffectiveGeometry.Expansion.cs` — `UIGridEffectiveGeometry`, `UIGridEffectiveGeometry.ExpansionEdge`, `UIGridEffectiveGeometry.ExpansionCollision`
* `UIGridEffectiveGeometry.Processing.cs` — `UIGridEffectiveGeometry`
* `UIGridEffectiveGeometry.Regions.cs` — `UIGridEffectiveGeometry`
* `UIGridEffectiveGeometry.cs` — `UIGridEffectiveGeometry`
* `UIGridMemberGeometry.cs` — `UIGridMemberGeometry`
* `UIGridMemberPreferences.cs` — `UIGridMemberPreferences`
* `UIGridMemberStructure.cs` — `UIGridMemberStructure`
* `UIGridRelinquishedRegion.cs` — `UIGridRelinquishedRegion`

### Core/Component/Collection

* `CollectionAcquisitionScope.cs` — `CollectionAcquisitionScope`
* `CollectionAcquisitions.cs` — `CollectionAcquisitions`, `CollectionAcquisitions.Acquisition`
* `CollectionMaterialization.cs` — `CollectionMaterialization`, `CollectionMaterialization.Assignment`
* `CollectionSolutionResult.cs` — `CollectionSolutionResult`
* `CollectionSource.cs` — `CollectionSource`
* `CollectionSourceCloner.cs` — `CollectionSourceCloner`
* `CollectionSourceSlot.cs` — `CollectionSourceSlot`

### Core/Component/Expression

* `ExpressionExtensions.cs` — `LiftExtensions`, `ExpressionExtensions`
* `ExpressionParameters.cs` — `ExpressionParameters`
* `LiftedExpression.cs` — `ILiftedExpression`, `LiftedExpression<T>`

### Core/Component/Field

* `FieldContext.cs` — `FieldContext<T>`
* `FieldImplementation.Generic.cs` — `FieldImplementation<T>`
* `FieldImplementation.cs` — `FieldImplementation`
* `FieldImplementationPipeline.cs` — `FieldImplementationPipeline`
* `FieldImplementationRegistry.cs` — `FieldImplementationRegistry`
* `PreparedFieldImplementation.cs` — `PreparedFieldImplementation`, `PreparedFieldImplementation<T>`

### Core/Component/Field/Numeric

* `NumericConstraintInterpreter.cs` — `NumericConstraintInterpreter`, `Bound<T>`, `NumericDomain<T>`

### Core/Component/Field/Standard

* `BooleanFieldImplementations.cs` — `StandardFieldImplementations`
* `EnumFieldImplementations.cs` — `StandardFieldImplementations`
* `NullableFieldImplementations.cs` — `StandardFieldImplementations`
* `NumericFieldImplementations.cs` — `StandardFieldImplementations`
* `StandardFieldImplementations.cs` — `StandardFieldImplementations`
* `TemporalFieldImplementations.cs` — `StandardFieldImplementations`
* `TextualFieldImplementations.cs` — `StandardFieldImplementations`, `StandardFieldImplementations.Parser<T>`

### Core/Component/GridLayout

* `GridBoundaryGeometry.cs` — `GridBoundaryPoint`, `GridBoundarySegment`, `GridBoundaryMember`, `GridBoundaryGeometry`, `GridBoundaryGeometry.Vertex`
* `GridBoundaryOverlay.cs` — `GridBoundaryOverlay`
* `GridChildHost.cs` — `GridChildHost`
* `GridLayoutPanel.cs` — `GridLayoutPanel`
* `GridMemberHost.cs` — `GridMemberHost`
* `GridPresentationSurface.cs` — `GridPresentationSurface`

### Core/Component/GridSolver

* `UIGridAllocationInput.cs` — `UIGridAllocationInput`
* `UIGridAllocationResult.cs` — `UIGridAllocatedBounds`, `UIGridAllocationOutcome`, `UIGridAllocationResult`
* `UIGridAllocationSolver.Competition.cs` — `UIGridAllocationSolver`, `UIGridAllocationSolver.AxisInput`
* `UIGridAllocationSolver.CrossAxis.cs` — `UIGridAllocationSolver`, `UIGridAllocationSolver.Separation`, `UIGridAllocationSolver.Candidate`, `UIGridAllocationSolver.CrossAxisResult`
* `UIGridAllocationSolver.Finalization.cs` — `UIGridAllocationSolver`
* `UIGridAllocationSolver.Progression.cs` — `UIGridAllocationSolver`, `UIGridAllocationSolver.ProgressionResult`
* `UIGridAllocationSolver.Reconciliation.cs` — `UIGridAllocationSolver`
* `UIGridAllocationSolver.Redistribution.cs` — `UIGridAllocationSolver`
* `UIGridAllocationSolver.cs` — `UIGridAllocationSolver`
* `UIGridPrecedenceGraph.cs` — `UIGridPrecedenceGraph`

### Core/Component/Solution

* `SolutionContext.cs` — `SolutionContext`
* `SolutionDeclaration.cs` — `SolutionDeclaration`, `SolutionDeclaration<TResult>`, `SolutionDeclaration<TSource, TResult>`
* `SolutionMember.cs` — `SolutionMember`
* `SolutionNormalizer.cs` — `SolutionNormalizer`
* `SolutionPattern.cs` — `SolutionPattern`, `SolutionPattern.TypedPatterns<T>`
* `SolutionPatternKind.cs` — `SolutionPatternKind`
* `SolutionPipeline.cs` — `SolutionPipeline`
* `SolutionRegistration.cs` — `SolutionRegistration`
* `SolutionRegistry.cs` — `SolutionRegistry`
* `SolutionResolver.cs` — `SolutionResolver`
* `SolutionShape.cs` — `SolutionShape`
* `SolutionStructure.cs` — `SolutionStructure`

### Core/Component/Tree

* `TreeItemData.cs` — `TreeItemData`
* `TreeLoadResult.cs` — `TreeLoadResult`
* `TreeOperationContext.cs` — `TreeOperationContext`

### Core/Composition

* `CloningExtension.cs` — `CloningExtensions`
* `CompositionExtensions.cs` — `CompositionExtensions`
* `ConditionalEvaluator.cs` — `ConditionalEvaluator`, `ConditionalEvaluator.EvaluationPhase`, `ConditionalEvaluator.EvaluationFrame`
* `ConditionalExtensions.cs` — `ConditionalExtensions`

### Core/Elements

* `LayerExtensions.cs` — `LayerExtensions`
* `TagExtensions.cs` — `TagExtensions`
* `UIContainer.Composition.cs` — `UIContainer`
* `UIContainer.Overloads.cs` — `UIContainer`
* `UIContainer.cs` — `UIContainer`
* `UIElement.cs` — `UIElement`, `UIElement.TagCollection`, `UIElement.NativeConfiguration`, `UIElement.TemplateScopeConfiguration`, `UIElement.NativePresentation`
* `UIElementCollection.cs` — `UIElementCollection`
* `UILayerCollection.cs` — `UIElement`, `UILayerCollection`, `UILayerCollection.MountedLayer`, `UILayerCollection.Presentation`

### Core/Geometry

* `Anchor.cs` — `Anchor`
* `BoundsConfiguration.cs` — `BoundsConfiguration`
* `BoundsDeclaration.cs` — `BoundsDeclaration`
* `BoundsDirection.cs` — `BoundsDirection`
* `BoundsExtensions.cs` — `BoundsExtensions`
* `BoundsExtent.cs` — `BoundsExtentKind`, `BoundsExtent`
* `BoundsGeometry.cs` — `BoundsGeometry`
* `BoundsInterpolation.cs` — `BoundsInterpolation`
* `BoundsOperation.cs` — `BoundsOperationKind`, `BoundsOperation`
* `BoundsOverflow.cs` — `BoundsOverflow`
* `BoundsResolver.cs` — `BoundsResolver`
* `Easing.cs` — `Easing`
* `Interpolation.cs` — `Interpolation`
* `LayoutBoundsExtensions.cs` — `LayoutBoundsExtensions`

### Core/Presentation

* `Convention.cs` — `Convention`
* `ConventionDocumentation.cs` — `ConventionDocumentation`
* `NativeTagTemplate.cs` — `NativeTagTemplate<TNative>`
* `Stylesheet.NativeTags.cs` — `Stylesheet`, `Stylesheet.NativeTagEntry`
* `Stylesheet.cs` — `Stylesheet`, `Stylesheet.StylesheetRule`
* `StylesheetExtensions.cs` — `StylesheetExtensions`
* `TemplateExtensions.cs` — `TemplateExtensions`
* `TemplateKey.cs` — `TemplateKey<TNative>`
* `TemplateRegistry.cs` — `TemplateRegistry`

### Core/Reactivity

* `ReactiveEffect.cs` — `ReactiveEffect`
* `UIProperty.cs` — `UIProperty<T>`
* `UIState.cs` — `UIState<T>`

### Core/Windows

* `UIWindow.Overloads.cs` — `UIWindow`
* `UIWindow.cs` — `UIWindow`
* `WindowExtensions.cs` — `WindowExtensions`

### Rendering

* `NativeCoreCompatibility.cs` — `NativeCoreCompatibility`, `NativeCoreCompatibility.VtableProfile`, `NativeCoreCompatibility.RuntimeStatus`
* `NativeCoreController.cs` — `NativeCoreController`
* `NativeCoreResolver.cs` — `NativeCoreResolver`, `NativeCoreResolver.Resolution`, `NativeCoreResolver.InterfacePair`
* `NativeCoreShadowTable.cs` — `NativeCoreShadowTable`, `NativeCoreShadowTable.MeasureCoreCallback`, `NativeCoreShadowTable.ArrangeCoreCallback`
* `NativeIdentityResolver.cs` — `NativeIdentityResolver`
* `NativeMemoryAccess.cs` — `NativeMemoryAccess`, `NativeMemoryAccess.MemoryRegion`
* `RenderErrorMode.cs` — `RenderErrorMode`
* `SpatialAggregation.cs` — `SpatialAggregation`
* `SpatialLayout.cs` — `SpatialLayout`
* `SpatialLayoutContext.cs` — `SpatialLayoutContext`
* `SpatialLayoutResult.cs` — `SpatialLayoutResult`
* `SpatialMeasurement.cs` — `SpatialMeasurement`
* `WinUIRenderer.cs` — `WinUIRenderer`
* `WindowLayerHost.cs` — `LayerPresentation`, `WindowLayerHost`, `WindowLayerHost.Entry`, `WindowLayerHost.LayerSurface`

### Rendering/NativeLayout

* `NativeBoundsController.cs` — `NativeBoundsController`, `NativeBoundsController.OverflowBinding`, `NativeBoundsController.OffsetBinding`
* `NativeLayoutController.cs` — `NativeLayoutController<TNative>`, `NativeLayoutController`
* `NativeLayoutFactory.cs` — `NativeLayoutFactory`, `NativeLayoutFactory.Activation<TNative>`
* `NativeOffsetController.cs` — `NativeOffsetController`, `NativeOffsetController.OffsetSetter`, `NativeOffsetController.ShadowTable`

### Solutions

* `FlexGridSolution.cs` — `FlexGridSolution`
* `Grid3DSolution.cs` — `Grid3DSolution`
* `GridSolution.cs` — `GridSolution`
* `IdentitySolution.cs` — `IdentitySolution`
* `ImageSolution.cs` — `ImageSolution`
* `NullSolution.cs` — `NullSolution`
* `PrimitiveSolutions.cs` — `PrimitiveSolutions`
* `StackSolution.cs` — `StackSolution`
* `StandardSolutions.cs` — `StandardSolutions`
* `WrapSolution.cs` — `WrapSolution`

### Templates

* `StackTemplates.cs` — `StackTemplates`
* `TextTemplates.cs` — `TextTemplates`
