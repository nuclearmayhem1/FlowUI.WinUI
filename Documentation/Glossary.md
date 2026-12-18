# Complete glossary

[Home](Index.md) · [Practical glossary](UserGlossary.md) · [Source map](SourceMap.md)

All 257 distinct types, including nested and private declarations. Partial types are joined. Each link leads to the exact member group. Overloads share one entry. Record parameters are in the type declaration. Inherited members live on their declaring type. For extension syntax also check the extension classes.

## Concepts

* [Host an application](topics/hosting.md)
* [Compose, name and replace](topics/composition.md)
* [Update state and commit input](topics/state.md)
* [Size and arrange elements](topics/layout.md)
* [Place an overlay](topics/layers.md)
* [Apply reusable styles](topics/styling.md)
* [Choose a representation](topics/solutions.md)
* [Build an editor](topics/fields.md)
* [Represent collections](topics/collections.md)
* [Write a component](topics/components.md)
* [Load a tree in pages](topics/tree.md)
* [Native compatibility and lifetime](topics/hosting.md#compatibility-gate)
* [Common operations and conventions](UserGlossary.md)
* [Renderer and lifecycle contracts](UserMaintain.md)
* [Release risks](Review.md)

[A](#letter-a) · [B](#letter-b) · [C](#letter-c) · [E](#letter-e) · [F](#letter-f) · [G](#letter-g) · [I](#letter-i) · [L](#letter-l) · [N](#letter-n) · [P](#letter-p) · [R](#letter-r) · [S](#letter-s) · [T](#letter-t) · [U](#letter-u) · [W](#letter-w)

## Letter A

### [`Anchor`](api/Anchor.md) · public

Normalized two-axis point resolved against a rectangle.

[`Bottom`](api/Anchor.md#m-bottom-8) · [`BottomLeft`](api/Anchor.md#m-bottomleft-7) · [`BottomRight`](api/Anchor.md#m-bottomright-9) · [`Center`](api/Anchor.md#m-center-5) · [`convert to Anchor`](api/Anchor.md#m-convert-to-anchor-12) · [`IsFinite`](api/Anchor.md#m-isfinite-10) · [`Left`](api/Anchor.md#m-left-4) · [`operator *`](api/Anchor.md#m-operator-15) · [`operator +`](api/Anchor.md#m-operator-13) · [`operator -`](api/Anchor.md#m-operator-14) · [`operator /`](api/Anchor.md#m-operator-16) · [`Resolve`](api/Anchor.md#m-resolve-11) · [`Right`](api/Anchor.md#m-right-6) · [`Top`](api/Anchor.md#m-top-2) · [`TopLeft`](api/Anchor.md#m-topleft-1) · [`TopRight`](api/Anchor.md#m-topright-3)

### [`ApplicationExtensions`](api/ApplicationExtensions.md) · public

Fluent application composition and window configuration.

[`Activation`](api/ApplicationExtensions.md#m-activation-1) · [`Move`](api/ApplicationExtensions.md#m-move-2)

## Letter B

### [`Bound<T>`](api/Bound-T.md) · implementation

Concrete typed endpoint used during numeric constraint interpretation.

### [`BoundsConfiguration`](api/BoundsConfiguration.md) · public

Immutable sizing, anchors, overflow and ordered spatial operations.

[`AltersAxis`](api/BoundsConfiguration.md#m-altersaxis-12) · [`Append`](api/BoundsConfiguration.md#m-append-8) · [`Auto`](api/BoundsConfiguration.md#m-auto-13) · [`BottomEdge`](api/BoundsConfiguration.md#m-bottomedge-16) · [`BottomLeft`](api/BoundsConfiguration.md#m-bottomleft-22) · [`BottomRight`](api/BoundsConfiguration.md#m-bottomright-23) · [`Center`](api/BoundsConfiguration.md#m-center-19) · [`ControlsHeight`](api/BoundsConfiguration.md#m-controlsheight-11) · [`ControlsWidth`](api/BoundsConfiguration.md#m-controlswidth-10) · [`Extent`](api/BoundsConfiguration.md#m-extent-6) · [`Fill`](api/BoundsConfiguration.md#m-fill-14) · [`FromAnchors`](api/BoundsConfiguration.md#m-fromanchors-24) · [`Height`](api/BoundsConfiguration.md#m-height-2) · [`IsAnchored`](api/BoundsConfiguration.md#m-isanchored-4) · [`IsFullAuto`](api/BoundsConfiguration.md#m-isfullauto-9) · [`LeftEdge`](api/BoundsConfiguration.md#m-leftedge-17) · [`Operations`](api/BoundsConfiguration.md#m-operations-7) · [`Overflow`](api/BoundsConfiguration.md#m-overflow-3) · [`Position`](api/BoundsConfiguration.md#m-position-5) · [`RightEdge`](api/BoundsConfiguration.md#m-rightedge-18) · [`TopEdge`](api/BoundsConfiguration.md#m-topedge-15) · [`TopLeft`](api/BoundsConfiguration.md#m-topleft-20) · [`TopRight`](api/BoundsConfiguration.md#m-topright-21) · [`Width`](api/BoundsConfiguration.md#m-width-1)

### [`BoundsDeclaration`](api/BoundsDeclaration.md) · public

Assignable representation of a configuration or interpolation.

[`BoundsDeclaration`](api/BoundsDeclaration.md#m-boundsdeclaration-9) · [`Configuration`](api/BoundsDeclaration.md#m-configuration-1) · [`ControlsHeight`](api/BoundsDeclaration.md#m-controlsheight-6) · [`ControlsWidth`](api/BoundsDeclaration.md#m-controlswidth-5) · [`convert to BoundsDeclaration`](api/BoundsDeclaration.md#m-convert-to-boundsdeclaration-11) · [`Interpolation`](api/BoundsDeclaration.md#m-interpolation-2) · [`IsFullAuto`](api/BoundsDeclaration.md#m-isfullauto-7) · [`IsGeometryAuto`](api/BoundsDeclaration.md#m-isgeometryauto-4) · [`IsInterpolated`](api/BoundsDeclaration.md#m-isinterpolated-3) · [`Overflow`](api/BoundsDeclaration.md#m-overflow-8) · [`Resolve`](api/BoundsDeclaration.md#m-resolve-10)

### [`BoundsDirection`](api/BoundsDirection.md) · public

Directional choice used by bounds operations.

[`All`](api/BoundsDirection.md#m-all-12) · [`Bottom`](api/BoundsDirection.md#m-bottom-5) · [`BottomLeft`](api/BoundsDirection.md#m-bottomleft-8) · [`BottomRight`](api/BoundsDirection.md#m-bottomright-9) · [`Horizontal`](api/BoundsDirection.md#m-horizontal-10) · [`Left`](api/BoundsDirection.md#m-left-2) · [`None`](api/BoundsDirection.md#m-none-1) · [`Right`](api/BoundsDirection.md#m-right-4) · [`Top`](api/BoundsDirection.md#m-top-3) · [`TopLeft`](api/BoundsDirection.md#m-topleft-6) · [`TopRight`](api/BoundsDirection.md#m-topright-7) · [`Vertical`](api/BoundsDirection.md#m-vertical-11)

### [`BoundsExtensions`](api/BoundsExtensions.md) · public

Builds new sizing, translation, relinquishment and interpolation declarations.

[`Extend`](api/BoundsExtensions.md#m-extend-5) · [`Has`](api/BoundsExtensions.md#m-has-8) · [`Lerp`](api/BoundsExtensions.md#m-lerp-13) · [`Move`](api/BoundsExtensions.md#m-move-6) · [`Relinquish`](api/BoundsExtensions.md#m-relinquish-7) · [`RequireAnchored`](api/BoundsExtensions.md#m-requireanchored-9) · [`ValidateAuto`](api/BoundsExtensions.md#m-validateauto-12) · [`ValidateDirection`](api/BoundsExtensions.md#m-validatedirection-10) · [`ValidateSize`](api/BoundsExtensions.md#m-validatesize-11) · [`WithHeight`](api/BoundsExtensions.md#m-withheight-2) · [`WithOverflow`](api/BoundsExtensions.md#m-withoverflow-4) · [`WithSize`](api/BoundsExtensions.md#m-withsize-3) · [`WithWidth`](api/BoundsExtensions.md#m-withwidth-1)

### [`BoundsExtent`](api/BoundsExtent.md) · public

Axis amount expressed as automatic, absolute pixels or a relative factor.

[`Auto`](api/BoundsExtent.md#m-auto-5) · [`BoundsExtent`](api/BoundsExtent.md#m-boundsextent-4) · [`convert to BoundsExtent`](api/BoundsExtent.md#m-convert-to-boundsextent-8) · [`IsAuto`](api/BoundsExtent.md#m-isauto-3) · [`Kind`](api/BoundsExtent.md#m-kind-1) · [`Pixels`](api/BoundsExtent.md#m-pixels-7) · [`Relative`](api/BoundsExtent.md#m-relative-6) · [`Value`](api/BoundsExtent.md#m-value-2)

### [`BoundsExtentKind`](api/BoundsExtentKind.md) · public

Distinguishes the units and automatic mode of an extent.

[`Auto`](api/BoundsExtentKind.md#m-auto-1) · [`Pixels`](api/BoundsExtentKind.md#m-pixels-3) · [`Relative`](api/BoundsExtentKind.md#m-relative-2)

### [`BoundsGeometry`](api/BoundsGeometry.md) · implementation

Intermediate geometry used to separate contribution from presentation.

[`Normalize`](api/BoundsGeometry.md#m-normalize-1) · [`Resolve`](api/BoundsGeometry.md#m-resolve-2)

### [`BoundsInterpolation`](api/BoundsInterpolation.md) · public

Stores endpoints and progress for resolving intermediate bounds.

[`Resolve`](api/BoundsInterpolation.md#m-resolve-1)

### [`BoundsOperation`](api/BoundsOperation.md) · implementation

One ordered instruction in a bounds configuration.

### [`BoundsOperationKind`](api/BoundsOperationKind.md) · implementation

Classifies a spatial transformation.

[`Extend`](api/BoundsOperationKind.md#m-extend-1) · [`Move`](api/BoundsOperationKind.md#m-move-2) · [`Relinquish`](api/BoundsOperationKind.md#m-relinquish-3)

### [`BoundsOverflow`](api/BoundsOverflow.md) · public

Determines whether overflow is displayed or clipped.

[`Auto`](api/BoundsOverflow.md#m-auto-1) · [`Hide`](api/BoundsOverflow.md#m-hide-3) · [`Show`](api/BoundsOverflow.md#m-show-2)

### [`BoundsResolver`](api/BoundsResolver.md) · implementation

Evaluates size and placement operations against measured and available space.

[`Extend`](api/BoundsResolver.md#m-extend-3) · [`Has`](api/BoundsResolver.md#m-has-7) · [`Move`](api/BoundsResolver.md#m-move-4) · [`Resolve`](api/BoundsResolver.md#m-resolve-2) · [`ResolveContribution`](api/BoundsResolver.md#m-resolvecontribution-5) · [`ResolveDimension`](api/BoundsResolver.md#m-resolvedimension-1) · [`ResolveDistance`](api/BoundsResolver.md#m-resolvedistance-6) · [`Union`](api/BoundsResolver.md#m-union-8) · [`Validate`](api/BoundsResolver.md#m-validate-9)

## Letter C

### [`ChildHost`](api/ChildHost.md) · public

Adapts a native Panel to the renderer's ordered child protocol.

[`Panel`](api/ChildHost.md#m-panel-1)

### [`ChildHost.PanelChildHost`](api/ChildHost-PanelChildHost.md) · implementation

Nested class used by `ChildHost`. Adapts a native Panel to the renderer's ordered child protocol.

[`_panel`](api/ChildHost-PanelChildHost.md#m-panel-1) · [`Insert`](api/ChildHost-PanelChildHost.md#m-insert-3) · [`PanelChildHost`](api/ChildHost-PanelChildHost.md#m-panelchildhost-2) · [`Remove`](api/ChildHost-PanelChildHost.md#m-remove-4)

### [`ChildHostMoveException`](api/ChildHostMoveException.md) · public

Communicates whether a failed native move left the child detached.

[`ChildHostMoveException`](api/ChildHostMoveException.md#m-childhostmoveexception-2) · [`IsRestored`](api/ChildHostMoveException.md#m-isrestored-1)

### [`CloningExtensions`](api/CloningExtensions.md) · public

Requests logical copies using the framework clone protocol.

[`Clone`](api/CloningExtensions.md#m-clone-1)

### [`CollectionAcquisitions`](api/CollectionAcquisitions.md) · implementation

Tracks acquired elements against their parent and ownership version for safe release.

[`_acquired`](api/CollectionAcquisitions.md#m-acquired-3) · [`_generated`](api/CollectionAcquisitions.md#m-generated-2) · [`_sources`](api/CollectionAcquisitions.md#m-sources-1) · [`ObserveAcquisition`](api/CollectionAcquisitions.md#m-observeacquisition-8) · [`Register`](api/CollectionAcquisitions.md#m-register-4) · [`RegisterGenerated`](api/CollectionAcquisitions.md#m-registergenerated-5) · [`Release`](api/CollectionAcquisitions.md#m-release-10) · [`ValidateAcquisition`](api/CollectionAcquisitions.md#m-validateacquisition-6) · [`ValidatePresentation`](api/CollectionAcquisitions.md#m-validatepresentation-9) · [`ValidateSubrootAcquisition`](api/CollectionAcquisitions.md#m-validatesubrootacquisition-7)

### [`CollectionAcquisitions.Acquisition`](api/CollectionAcquisitions-Acquisition.md) · implementation

Nested record used by `CollectionAcquisitions`. Tracks acquired elements against their parent and ownership version for safe release.

### [`CollectionAcquisitionScope`](api/CollectionAcquisitionScope.md) · implementation

Carries ownership bookkeeping while resolving a collection.

[`_current`](api/CollectionAcquisitionScope.md#m-current-1) · [`_previous`](api/CollectionAcquisitionScope.md#m-previous-2) · [`CollectionAcquisitionScope`](api/CollectionAcquisitionScope.md#m-collectionacquisitionscope-3) · [`Dispose`](api/CollectionAcquisitionScope.md#m-dispose-8) · [`Observe`](api/CollectionAcquisitionScope.md#m-observe-7) · [`ObserveConstruction`](api/CollectionAcquisitionScope.md#m-observeconstruction-4) · [`ValidateAcquisition`](api/CollectionAcquisitionScope.md#m-validateacquisition-5) · [`ValidateSubrootAcquisition`](api/CollectionAcquisitionScope.md#m-validatesubrootacquisition-6)

### [`CollectionMaterialization`](api/CollectionMaterialization.md) · implementation

Stages writable source-slot assignments during unconfigured element materialization.

[`_assignments`](api/CollectionMaterialization.md#m-assignments-1) · [`_materialized`](api/CollectionMaterialization.md#m-materialized-2) · [`Commit`](api/CollectionMaterialization.md#m-commit-6) · [`Find`](api/CollectionMaterialization.md#m-find-4) · [`GetKey`](api/CollectionMaterialization.md#m-getkey-3) · [`Stage`](api/CollectionMaterialization.md#m-stage-5)

### [`CollectionMaterialization.Assignment`](api/CollectionMaterialization-Assignment.md) · implementation

Nested record used by `CollectionMaterialization`. Stages writable source-slot assignments during unconfigured element materialization.

### [`CollectionSolutionResult`](api/CollectionSolutionResult.md) · implementation

Couples a solved presentation with the resources needed to release it.

[`_materialization`](api/CollectionSolutionResult.md#m-materialization-3) · [`Acquisitions`](api/CollectionSolutionResult.md#m-acquisitions-2) · [`CollectionSolutionResult`](api/CollectionSolutionResult.md#m-collectionsolutionresult-4) · [`Commit`](api/CollectionSolutionResult.md#m-commit-5) · [`Presentation`](api/CollectionSolutionResult.md#m-presentation-1) · [`Release`](api/CollectionSolutionResult.md#m-release-6)

### [`CollectionSource`](api/CollectionSource.md) · implementation

Checks collection source compatibility and shape.

[`GetArraySlot`](api/CollectionSource.md#m-getarrayslot-4) · [`GetGenericListSlot`](api/CollectionSource.md#m-getgenericlistslot-5) · [`GetWritableSlot`](api/CollectionSource.md#m-getwritableslot-3) · [`IsCollection`](api/CollectionSource.md#m-iscollection-1) · [`Validate`](api/CollectionSource.md#m-validate-2)

### [`CollectionSourceCloner`](api/CollectionSourceCloner.md) · implementation

Applies collection-specific cloning and member handling.

[`_active`](api/CollectionSourceCloner.md#m-active-2) · [`_clones`](api/CollectionSourceCloner.md#m-clones-1) · [`Clone`](api/CollectionSourceCloner.md#m-clone-3) · [`CloneArray`](api/CollectionSourceCloner.md#m-clonearray-5) · [`CloneList`](api/CollectionSourceCloner.md#m-clonelist-6) · [`CloneValue`](api/CollectionSourceCloner.md#m-clonevalue-4)

### [`CollectionSourceSlot`](api/CollectionSourceSlot.md) · implementation

Identifies a source position for access and possible materialization.

[`_read`](api/CollectionSourceSlot.md#m-read-1) · [`_write`](api/CollectionSourceSlot.md#m-write-2) · [`CollectionSourceSlot`](api/CollectionSourceSlot.md#m-collectionsourceslot-3) · [`Read`](api/CollectionSourceSlot.md#m-read-4) · [`Write`](api/CollectionSourceSlot.md#m-write-5)

### [`Component<TComponent, TNative>`](api/Component-TComponent-TNative.md) · public

Base for a typed logical component that presents one native FrameworkElement.

[`Component`](api/Component-TComponent-TNative.md#m-component-1) · [`Configure`](api/Component-TComponent-TNative.md#m-configure-4) · [`ConfigureNativeRepresentation`](api/Component-TComponent-TNative.md#m-configurenativerepresentation-6) · [`Connect`](api/Component-TComponent-TNative.md#m-connect-5) · [`Create`](api/Component-TComponent-TNative.md#m-create-3) · [`Native`](api/Component-TComponent-TNative.md#m-native-2) · [`RenderComponent`](api/Component-TComponent-TNative.md#m-rendercomponent-7)

### [`ComponentConstruction`](api/ComponentConstruction.md) · implementation

Reflects and caches the unique shortest public unconfigured constructor for a logical type.

[`_constructors`](api/ComponentConstruction.md#m-constructors-1) · [`Create`](api/ComponentConstruction.md#m-create-4) · [`GetConstructor`](api/ComponentConstruction.md#m-getconstructor-3) · [`Validate`](api/ComponentConstruction.md#m-validate-2)

### [`ComponentContext<TNative>`](api/ComponentContext-TNative.md) · public

Mount-scoped native access, owned bindings, reactive effects, subscriptions and subroots.

[`_disposed`](api/ComponentContext-TNative.md#m-disposed-3) · [`_owner`](api/ComponentContext-TNative.md#m-owner-1) · [`_presentationScope`](api/ComponentContext-TNative.md#m-presentationscope-2) · [`_subroots`](api/ComponentContext-TNative.md#m-subroots-5) · [`_synchronizationDepth`](api/ComponentContext-TNative.md#m-synchronizationdepth-4) · [`Bind`](api/ComponentContext-TNative.md#m-bind-13) · [`CleanupSubroots`](api/ComponentContext-TNative.md#m-cleanupsubroots-12) · [`ComponentContext`](api/ComponentContext-TNative.md#m-componentcontext-8) · [`IsSynchronizing`](api/ComponentContext-TNative.md#m-issynchronizing-7) · [`MountSubroot`](api/ComponentContext-TNative.md#m-mountsubroot-10) · [`Native`](api/ComponentContext-TNative.md#m-native-6) · [`OnCleanup`](api/ComponentContext-TNative.md#m-oncleanup-16) · [`React`](api/ComponentContext-TNative.md#m-react-14) · [`Subscribe`](api/ComponentContext-TNative.md#m-subscribe-15) · [`UnmountSubroot`](api/ComponentContext-TNative.md#m-unmountsubroot-11) · [`VerifyAccess`](api/ComponentContext-TNative.md#m-verifyaccess-9)

### [`ComponentPipeline`](api/ComponentPipeline.md) · public

Creates and checks native instances, synchronizes children and orders configuration and connection.

[`Complete`](api/ComponentPipeline.md#m-complete-3) · [`CreateNative`](api/ComponentPipeline.md#m-createnative-4) · [`Render`](api/ComponentPipeline.md#m-render-1) · [`RenderContainer`](api/ComponentPipeline.md#m-rendercontainer-2)

### [`ComponentPipeline.NativeConstruction<TNative>`](api/ComponentPipeline-NativeConstruction-TNative.md) · implementation

Nested class used by `ComponentPipeline`. Creates and checks native instances, synchronizes children and orders configuration and connection.

[`Create`](api/ComponentPipeline-NativeConstruction-TNative.md#m-create-1)

### [`CompositionExtensions`](api/CompositionExtensions.md) · public

Fluent sibling composition, ascent and transfer between parents.

[`Finish`](api/CompositionExtensions.md#m-finish-4) · [`Move`](api/CompositionExtensions.md#m-move-1) · [`RequireFinishParent`](api/CompositionExtensions.md#m-requirefinishparent-3) · [`With`](api/CompositionExtensions.md#m-with-2)

### [`CompositionResolver`](api/CompositionResolver.md) · implementation

Routes source values, nulls, lifted expressions, existing elements and collections into presentation.

[`CreateAlternate`](api/CompositionResolver.md#m-createalternate-10) · [`CreateCollection`](api/CompositionResolver.md#m-createcollection-11) · [`GetAlternateCollectionSolution`](api/CompositionResolver.md#m-getalternatecollectionsolution-9) · [`IsCollectionContract`](api/CompositionResolver.md#m-iscollectioncontract-7) · [`Resolve`](api/CompositionResolver.md#m-resolve-1) · [`ResolveArray`](api/CompositionResolver.md#m-resolvearray-2) · [`ResolveEnumerable`](api/CompositionResolver.md#m-resolveenumerable-5) · [`ResolveList`](api/CompositionResolver.md#m-resolvelist-3) · [`ResolveReadOnlyList`](api/CompositionResolver.md#m-resolvereadonlylist-4) · [`Temporary`](api/CompositionResolver.md#m-temporary-6) · [`WrapperDefinition`](api/CompositionResolver.md#m-wrapperdefinition-8)

### [`CompositionResult`](api/CompositionResult.md) · implementation

Carries the resulting element, success status and materialization information across insertion.

[`CompositionResult`](api/CompositionResult.md#m-compositionresult-7) · [`Element`](api/CompositionResult.md#m-element-1) · [`Failed`](api/CompositionResult.md#m-failed-9) · [`Failure`](api/CompositionResult.md#m-failure-2) · [`IsNullMaterialization`](api/CompositionResult.md#m-isnullmaterialization-4) · [`IsSkipped`](api/CompositionResult.md#m-isskipped-6) · [`IsSuccessful`](api/CompositionResult.md#m-issuccessful-5) · [`IsTemporaryCollection`](api/CompositionResult.md#m-istemporarycollection-3) · [`Success`](api/CompositionResult.md#m-success-8)

### [`ConditionalEvaluator`](api/ConditionalEvaluator.md) · public

Evaluates descendants before parents and publishes eligibility under a reentrancy guard.

[`_evaluations`](api/ConditionalEvaluator.md#m-evaluations-1) · [`Evaluate`](api/ConditionalEvaluator.md#m-evaluate-4) · [`EvaluateRecursive`](api/ConditionalEvaluator.md#m-evaluaterecursive-5) · [`IsEvaluating`](api/ConditionalEvaluator.md#m-isevaluating-2) · [`VerifyNotEvaluating`](api/ConditionalEvaluator.md#m-verifynotevaluating-3)

### [`ConditionalEvaluator.EvaluationFrame`](api/ConditionalEvaluator-EvaluationFrame.md) · implementation

Nested class used by `ConditionalEvaluator`. Evaluates descendants before parents and publishes eligibility under a reentrancy guard.

[`EvaluationFrame`](api/ConditionalEvaluator-EvaluationFrame.md#m-evaluationframe-3) · [`Phase`](api/ConditionalEvaluator-EvaluationFrame.md#m-phase-2) · [`Root`](api/ConditionalEvaluator-EvaluationFrame.md#m-root-1)

### [`ConditionalEvaluator.EvaluationPhase`](api/ConditionalEvaluator-EvaluationPhase.md) · implementation

Nested enum used by `ConditionalEvaluator`. Evaluates descendants before parents and publishes eligibility under a reentrancy guard.

[`Evaluating`](api/ConditionalEvaluator-EvaluationPhase.md#m-evaluating-1) · [`Publishing`](api/ConditionalEvaluator-EvaluationPhase.md#m-publishing-3) · [`RollingBack`](api/ConditionalEvaluator-EvaluationPhase.md#m-rollingback-2)

### [`ConditionalExtensions`](api/ConditionalExtensions.md) · public

Combines predicates and child-count requirements into participation rules.

[`AddConstraint`](api/ConditionalExtensions.md#m-addconstraint-2) · [`Require`](api/ConditionalExtensions.md#m-require-3) · [`RequireAll`](api/ConditionalExtensions.md#m-requireall-5) · [`RequireAny`](api/ConditionalExtensions.md#m-requireany-4) · [`RequireAtLeast`](api/ConditionalExtensions.md#m-requireatleast-8) · [`RequireAtMost`](api/ConditionalExtensions.md#m-requireatmost-9) · [`RequireExactly`](api/ConditionalExtensions.md#m-requireexactly-7) · [`RequireNone`](api/ConditionalExtensions.md#m-requirenone-6) · [`When`](api/ConditionalExtensions.md#m-when-1)

### [`ContainerComponent<TComponent, TNative>`](api/ContainerComponent-TComponent-TNative.md) · public

Component variant exposing logical children and a native child host.

[`Configure`](api/ContainerComponent-TComponent-TNative.md#m-configure-5) · [`Connect`](api/ContainerComponent-TComponent-TNative.md#m-connect-6) · [`ContainerComponent`](api/ContainerComponent-TComponent-TNative.md#m-containercomponent-1) · [`Create`](api/ContainerComponent-TComponent-TNative.md#m-create-3) · [`CreateChildHost`](api/ContainerComponent-TComponent-TNative.md#m-createchildhost-4) · [`Native`](api/ContainerComponent-TComponent-TNative.md#m-native-2) · [`RenderComponent`](api/ContainerComponent-TComponent-TNative.md#m-rendercomponent-7)

### [`Convention`](api/Convention.md) · public

Descriptive metadata recorded for a stylesheet rule.

[`_data`](api/Convention.md#m-data-10) · [`AddData`](api/Convention.md#m-adddata-13) · [`ComponentType`](api/Convention.md#m-componenttype-2) · [`Convention`](api/Convention.md#m-convention-12) · [`Data`](api/Convention.md#m-data-11) · [`Explanation`](api/Convention.md#m-explanation-9) · [`HasLogicalConfiguration`](api/Convention.md#m-haslogicalconfiguration-4) · [`HasNativeConfiguration`](api/Convention.md#m-hasnativeconfiguration-5) · [`HasPredicate`](api/Convention.md#m-haspredicate-8) · [`NativeTag`](api/Convention.md#m-nativetag-7) · [`NativeType`](api/Convention.md#m-nativetype-3) · [`Order`](api/Convention.md#m-order-1) · [`TemplateName`](api/Convention.md#m-templatename-6)

### [`ConventionDocumentation`](api/ConventionDocumentation.md) · public

Produces readable documentation from a sheet's recorded conventions.

[`Generate`](api/ConventionDocumentation.md#m-generate-1)

## Letter E

### [`Easing`](api/Easing.md) · public

Functions mapping animation progress to a curve. They do not schedule frames.

[`EaseIn`](api/Easing.md#m-easein-2) · [`EaseInCubic`](api/Easing.md#m-easeincubic-7) · [`EaseInOut`](api/Easing.md#m-easeinout-4) · [`EaseInOutCubic`](api/Easing.md#m-easeinoutcubic-9) · [`EaseOut`](api/Easing.md#m-easeout-3) · [`EaseOutBack`](api/Easing.md#m-easeoutback-10) · [`EaseOutCubic`](api/Easing.md#m-easeoutcubic-8) · [`Linear`](api/Easing.md#m-linear-1) · [`SmootherStep`](api/Easing.md#m-smootherstep-6) · [`SmoothStep`](api/Easing.md#m-smoothstep-5)

### [`ExplicitExpression<TSource, TResult>`](api/ExplicitExpression-TSource-TResult.md) · public

Pairs a source with a deferred solution choice. A second generic parameter preserves result typing.

[`_solution`](api/ExplicitExpression-TSource-TResult.md#m-solution-1) · [`ExplicitExpression`](api/ExplicitExpression-TSource-TResult.md#m-explicitexpression-5) · [`Solution`](api/ExplicitExpression-TSource-TResult.md#m-solution-3) · [`Source`](api/ExplicitExpression-TSource-TResult.md#m-source-2) · [`SourceType`](api/ExplicitExpression-TSource-TResult.md#m-sourcetype-4)

### [`ExplicitExpression<TSource>`](api/ExplicitExpression-TSource.md) · public

Pairs a source with a deferred solution choice. A second generic parameter preserves result typing.

[`_solution`](api/ExplicitExpression-TSource.md#m-solution-1) · [`_sourceType`](api/ExplicitExpression-TSource.md#m-sourcetype-2) · [`ExplicitExpression`](api/ExplicitExpression-TSource.md#m-explicitexpression-6) · [`Solution`](api/ExplicitExpression-TSource.md#m-solution-4) · [`Source`](api/ExplicitExpression-TSource.md#m-source-3) · [`SourceType`](api/ExplicitExpression-TSource.md#m-sourcetype-5)

### [`ExpressionExtensions`](api/ExpressionExtensions.md) · public

Static and fluent construction of immutable expression parameters and alternate choices.

[`Alt`](api/ExpressionExtensions.md#m-alt-4) · [`AltCommit`](api/ExpressionExtensions.md#m-altcommit-6) · [`Alternate`](api/ExpressionExtensions.md#m-alternate-3) · [`AlternateCommitment`](api/ExpressionExtensions.md#m-alternatecommitment-5) · [`EqualTo`](api/ExpressionExtensions.md#m-equalto-11) · [`GreaterThan`](api/ExpressionExtensions.md#m-greaterthan-9) · [`GreaterThanOrEqual`](api/ExpressionExtensions.md#m-greaterthanorequal-10) · [`Imp`](api/ExpressionExtensions.md#m-imp-14) · [`Implementation`](api/ExpressionExtensions.md#m-implementation-13) · [`L`](api/ExpressionExtensions.md#m-l-2) · [`LessThan`](api/ExpressionExtensions.md#m-lessthan-7) · [`LessThanOrEqual`](api/ExpressionExtensions.md#m-lessthanorequal-8) · [`Lift`](api/ExpressionExtensions.md#m-lift-1) · [`NotEqualTo`](api/ExpressionExtensions.md#m-notequalto-12)

### [`ExpressionParameters`](api/ExpressionParameters.md) · public

Shared empty or enriched metadata for value comparisons and commitment preferences.

[`_values`](api/ExpressionParameters.md#m-values-2) · [`Add`](api/ExpressionParameters.md#m-add-8) · [`Empty`](api/ExpressionParameters.md#m-empty-1) · [`ExpressionParameters`](api/ExpressionParameters.md#m-expressionparameters-3) · [`Get`](api/ExpressionParameters.md#m-get-9) · [`Implementation`](api/ExpressionParameters.md#m-implementation-5) · [`IsAlternateCommitment`](api/ExpressionParameters.md#m-isalternatecommitment-4) · [`ValueEqual`](api/ExpressionParameters.md#m-valueequal-14) · [`ValueGreaterThan`](api/ExpressionParameters.md#m-valuegreaterthan-12) · [`ValueGreaterThanOrEqual`](api/ExpressionParameters.md#m-valuegreaterthanorequal-13) · [`ValueLessThan`](api/ExpressionParameters.md#m-valuelessthan-10) · [`ValueLessThanOrEqual`](api/ExpressionParameters.md#m-valuelessthanorequal-11) · [`ValueNotEqual`](api/ExpressionParameters.md#m-valuenotequal-15) · [`WithAlternateCommitment`](api/ExpressionParameters.md#m-withalternatecommitment-7) · [`WithImplementation`](api/ExpressionParameters.md#m-withimplementation-6)

## Letter F

### [`FieldContext<T>`](api/FieldContext-T.md) · public

Typed interface to read accepted state, request edits and register presentation synchronization.

[`_canEdit`](api/FieldContext-T.md#m-canedit-3) · [`_edit`](api/FieldContext-T.md#m-edit-4) · [`_read`](api/FieldContext-T.md#m-read-2) · [`_registerSynchronization`](api/FieldContext-T.md#m-registersynchronization-5) · [`CanEdit`](api/FieldContext-T.md#m-canedit-9) · [`Edit`](api/FieldContext-T.md#m-edit-10) · [`FieldContext`](api/FieldContext-T.md#m-fieldcontext-6) · [`Parameters`](api/FieldContext-T.md#m-parameters-1) · [`Synchronize`](api/FieldContext-T.md#m-synchronize-7) · [`Value`](api/FieldContext-T.md#m-value-8)

### [`FieldImplementation`](api/FieldImplementation.md) · public

Factory for the read-only and editable presentations of one declared field type.

[`FieldImplementation`](api/FieldImplementation.md#m-fieldimplementation-2) · [`Prepare`](api/FieldImplementation.md#m-prepare-3) · [`ValueType`](api/FieldImplementation.md#m-valuetype-1)

### [`FieldImplementation<T>`](api/FieldImplementation-T.md) · public

Factory for the read-only and editable presentations of one declared field type.

[`_prepare`](api/FieldImplementation-T.md#m-prepare-1) · [`FieldImplementation`](api/FieldImplementation-T.md#m-fieldimplementation-2) · [`Prepare`](api/FieldImplementation-T.md#m-prepare-3)

### [`FieldImplementationPipeline`](api/FieldImplementationPipeline.md) · implementation

Selects, checks and prepares a field implementation and applies its coercion strategy.

[`Coerce`](api/FieldImplementationPipeline.md#m-coerce-2) · [`Execute`](api/FieldImplementationPipeline.md#m-execute-4) · [`Prepare`](api/FieldImplementationPipeline.md#m-prepare-1) · [`ValidateValue`](api/FieldImplementationPipeline.md#m-validatevalue-3)

### [`FieldImplementationRegistry`](api/FieldImplementationRegistry.md) · public

Type-indexed application defaults for field factories.

[`_defaults`](api/FieldImplementationRegistry.md#m-defaults-2) · [`_sync`](api/FieldImplementationRegistry.md#m-sync-1) · [`GetDefault`](api/FieldImplementationRegistry.md#m-getdefault-4) · [`RemoveDefault`](api/FieldImplementationRegistry.md#m-removedefault-5) · [`SetDefault`](api/FieldImplementationRegistry.md#m-setdefault-3)

### [`FlexGridSolution`](api/FlexGridSolution.md) · public

Builds a flexible occupancy grid from a two-dimensional source.

[`Declaration`](api/FlexGridSolution.md#m-declaration-1) · [`Execute`](api/FlexGridSolution.md#m-execute-2)

### [`FoldoutAnimation`](api/FoldoutAnimation.md) · public

Selects the transition used to present a foldout.

[`Fade`](api/FoldoutAnimation.md#m-fade-5) · [`FlowOut`](api/FoldoutAnimation.md#m-flowout-2) · [`Materialize`](api/FoldoutAnimation.md#m-materialize-4) · [`MoveOut`](api/FoldoutAnimation.md#m-moveout-3) · [`None`](api/FoldoutAnimation.md#m-none-1)

## Letter G

### [`Grid3DSolution`](api/Grid3DSolution.md) · public

Resolves three-dimensional sources into depth planes.

[`Declaration`](api/Grid3DSolution.md#m-declaration-1) · [`Execute`](api/Grid3DSolution.md#m-execute-2)

### [`GridBoundaryGeometry`](api/GridBoundaryGeometry.md) · implementation

Builds boundary paths from participant geometry.

[`Bounds`](api/GridBoundaryGeometry.md#m-bounds-1) · [`CellBorders`](api/GridBoundaryGeometry.md#m-cellborders-3) · [`Direction`](api/GridBoundaryGeometry.md#m-direction-6) · [`HasArea`](api/GridBoundaryGeometry.md#m-hasarea-2) · [`Perimeter`](api/GridBoundaryGeometry.md#m-perimeter-5) · [`StructuralGrid`](api/GridBoundaryGeometry.md#m-structuralgrid-4) · [`TurnPriority`](api/GridBoundaryGeometry.md#m-turnpriority-7)

### [`GridBoundaryGeometry.Vertex`](api/GridBoundaryGeometry-Vertex.md) · implementation

Nested record used by `GridBoundaryGeometry`. Builds boundary paths from participant geometry.

### [`GridBoundaryMember`](api/GridBoundaryMember.md) · implementation

Participant information used to derive the boundaries.

### [`GridBoundaryOverlay`](api/GridBoundaryOverlay.md) · implementation

Native decorative surface for grid outlines.

[`_bounds`](api/GridBoundaryOverlay.md#m-bounds-5) · [`_cellBorders`](api/GridBoundaryOverlay.md#m-cellborders-3) · [`_internalGrid`](api/GridBoundaryOverlay.md#m-internalgrid-1) · [`_occupancyGrid`](api/GridBoundaryOverlay.md#m-occupancygrid-2) · [`_perimeter`](api/GridBoundaryOverlay.md#m-perimeter-4) · [`AddContour`](api/GridBoundaryOverlay.md#m-addcontour-17) · [`Clear`](api/GridBoundaryOverlay.md#m-clear-11) · [`Contours`](api/GridBoundaryOverlay.md#m-contours-16) · [`CreatePath`](api/GridBoundaryOverlay.md#m-createpath-7) · [`Distance`](api/GridBoundaryOverlay.md#m-distance-18) · [`GridBoundaryOverlay`](api/GridBoundaryOverlay.md#m-gridboundaryoverlay-6) · [`MeasureOverride`](api/GridBoundaryOverlay.md#m-measureoverride-12) · [`Rectangles`](api/GridBoundaryOverlay.md#m-rectangles-15) · [`Render`](api/GridBoundaryOverlay.md#m-render-8) · [`RenderPath`](api/GridBoundaryOverlay.md#m-renderpath-9) · [`ResolveDefaultBrush`](api/GridBoundaryOverlay.md#m-resolvedefaultbrush-10) · [`Scale`](api/GridBoundaryOverlay.md#m-scale-13) · [`Segments`](api/GridBoundaryOverlay.md#m-segments-14) · [`Toward`](api/GridBoundaryOverlay.md#m-toward-19)

### [`GridBoundaryPoint`](api/GridBoundaryPoint.md) · implementation

A vertex coordinate used while constructing outlines.

### [`GridBoundarySegment`](api/GridBoundarySegment.md) · implementation

A line segment in a computed grid outline.

### [`GridChildHost`](api/GridChildHost.md) · implementation

Bridges logical grid membership to native child hosting.

[`_hosts`](api/GridChildHost.md#m-hosts-2) · [`_panel`](api/GridChildHost.md#m-panel-1) · [`GridChildHost`](api/GridChildHost.md#m-gridchildhost-3) · [`Insert`](api/GridChildHost.md#m-insert-4) · [`Move`](api/GridChildHost.md#m-move-6) · [`Remove`](api/GridChildHost.md#m-remove-5) · [`VerifyRepresentation`](api/GridChildHost.md#m-verifyrepresentation-7)

### [`GridLayoutPanel`](api/GridLayoutPanel.md) · implementation

Measures and arranges the flexible grid's member hosts.

[`_resolveGeometry`](api/GridLayoutPanel.md#m-resolvegeometry-2) · [`ArrangeOverride`](api/GridLayoutPanel.md#m-arrangeoverride-10) · [`GridLayoutPanel`](api/GridLayoutPanel.md#m-gridlayoutpanel-3) · [`HasArea`](api/GridLayoutPanel.md#m-hasarea-4) · [`HasPhysicalArea`](api/GridLayoutPanel.md#m-hasphysicalarea-8) · [`MaxIntrinsicDimension`](api/GridLayoutPanel.md#m-maxintrinsicdimension-1) · [`MeasureDimension`](api/GridLayoutPanel.md#m-measuredimension-6) · [`MeasureOverride`](api/GridLayoutPanel.md#m-measureoverride-9) · [`ResolveIntrinsicDimension`](api/GridLayoutPanel.md#m-resolveintrinsicdimension-7) · [`Scale`](api/GridLayoutPanel.md#m-scale-5) · [`SnapshotHosts`](api/GridLayoutPanel.md#m-snapshothosts-11)

### [`GridMemberHost`](api/GridMemberHost.md) · implementation

Native slot for one logical grid participant.

[`_clip`](api/GridMemberHost.md#m-clip-1) · [`ArrangeOverride`](api/GridMemberHost.md#m-arrangeoverride-8) · [`GridMemberHost`](api/GridMemberHost.md#m-gridmemberhost-4) · [`MeasureOverride`](api/GridMemberHost.md#m-measureoverride-7) · [`Member`](api/GridMemberHost.md#m-member-2) · [`ReleaseRepresentation`](api/GridMemberHost.md#m-releaserepresentation-6) · [`Representation`](api/GridMemberHost.md#m-representation-3) · [`SetSpatialVisibility`](api/GridMemberHost.md#m-setspatialvisibility-5)

### [`GridPresentationSurface`](api/GridPresentationSurface.md) · implementation

Coordinates native grid content and decorative layers.

[`ArrangedSize`](api/GridPresentationSurface.md#m-arrangedsize-3) · [`ArrangedSizeChanged`](api/GridPresentationSurface.md#m-arrangedsizechanged-4) · [`ArrangeOverride`](api/GridPresentationSurface.md#m-arrangeoverride-7) · [`Content`](api/GridPresentationSurface.md#m-content-1) · [`GridPresentationSurface`](api/GridPresentationSurface.md#m-gridpresentationsurface-5) · [`MeasureOverride`](api/GridPresentationSurface.md#m-measureoverride-6) · [`Overlay`](api/GridPresentationSurface.md#m-overlay-2)

### [`GridSolution`](api/GridSolution.md) · public

Builds an ordinary grid from a rectangular two-dimensional source.

[`Declaration`](api/GridSolution.md#m-declaration-1) · [`Execute`](api/GridSolution.md#m-execute-2)

## Letter I

### [`IChildHost`](api/IChildHost.md) · public

Insertion, removal and relocation contract between the renderer and a native container.

[`Insert`](api/IChildHost.md#m-insert-1) · [`Move`](api/IChildHost.md#m-move-3) · [`Remove`](api/IChildHost.md#m-remove-2)

### [`IComponent`](api/IComponent.md) · public

Rendering entry for a component through the common pipeline.

[`RenderComponent`](api/IComponent.md#m-rendercomponent-1)

### [`IdentitySolution`](api/IdentitySolution.md) · public

Preserves a supplied logical element by reference.

[`Declaration`](api/IdentitySolution.md#m-declaration-1)

### [`IExplicitExpression`](api/IExplicitExpression.md) · implementation

Erased access to an explicit source and solution at composition time.

[`Solution`](api/IExplicitExpression.md#m-solution-3) · [`Source`](api/IExplicitExpression.md#m-source-1) · [`SourceType`](api/IExplicitExpression.md#m-sourcetype-2)

### [`ILiftedExpression`](api/ILiftedExpression.md) · implementation

Type-erased view of a subject and its interpretation parameters.

[`IsAlternate`](api/ILiftedExpression.md#m-isalternate-4) · [`Parameters`](api/ILiftedExpression.md#m-parameters-3) · [`Value`](api/ILiftedExpression.md#m-value-1) · [`ValueType`](api/ILiftedExpression.md#m-valuetype-2)

### [`ImageSolution`](api/ImageSolution.md) · public

Recognizes supported image sources for UIImage presentation.

[`Declaration`](api/ImageSolution.md#m-declaration-1)

### [`INativeConfigurable<TElement, TNative>`](api/INativeConfigurable-TElement-TNative.md) · public

Preserves fluent self type and native type for templates and configuration.

[`Native`](api/INativeConfigurable-TElement-TNative.md#m-native-1)

### [`INativeElement`](api/INativeElement.md) · public

Rendering bridge used by the generic native wrapper.

[`RenderNative`](api/INativeElement.md#m-rendernative-1)

### [`Interpolation`](api/Interpolation.md) · public

Numerical blending helpers for intermediate presentation values.

[`Lerp`](api/Interpolation.md#m-lerp-1)

## Letter L

### [`LayerExtensions`](api/LayerExtensions.md) · public

Fluent owner and layer configuration.

[`AddLayer`](api/LayerExtensions.md#m-addlayer-1) · [`Finalize`](api/LayerExtensions.md#m-finalize-3) · [`WithAnchor`](api/LayerExtensions.md#m-withanchor-5) · [`WithContent`](api/LayerExtensions.md#m-withcontent-4) · [`WithLayer`](api/LayerExtensions.md#m-withlayer-2) · [`WithVisibility`](api/LayerExtensions.md#m-withvisibility-6) · [`WithZIndex`](api/LayerExtensions.md#m-withzindex-7)

### [`LayerPresentation`](api/LayerPresentation.md) · implementation

Carries the geometry and appearance for an overlay presentation.

### [`LayoutBoundsExtensions`](api/LayoutBoundsExtensions.md) · public

Fluent assignment of a bounds declaration to a logical element.

[`WithBounds`](api/LayoutBoundsExtensions.md#m-withbounds-1)

### [`LayoutOverrideProxy`](api/LayoutOverrideProxy.md) · public

Global experimental projection type. Its public modifier does not establish a supported extension contract.

[`Arrange`](api/LayoutOverrideProxy.md#m-arrange-2) · [`GetInterface`](api/LayoutOverrideProxy.md#m-getinterface-6) · [`Inner`](api/LayoutOverrideProxy.md#m-inner-5) · [`Invoke`](api/LayoutOverrideProxy.md#m-invoke-4) · [`InvokeOriginal`](api/LayoutOverrideProxy.md#m-invokeoriginal-3) · [`Measure`](api/LayoutOverrideProxy.md#m-measure-1)

### [`LiftedExpression<T>`](api/LiftedExpression-T.md) · public

Keeps the subject type while comparisons and unary operators add presentation instructions.

[`Equals`](api/LiftedExpression-T.md#m-equals-14) · [`GetHashCode`](api/LiftedExpression-T.md#m-gethashcode-15) · [`IsAlternate`](api/LiftedExpression-T.md#m-isalternate-4) · [`LiftedExpression`](api/LiftedExpression-T.md#m-liftedexpression-5) · [`operator !`](api/LiftedExpression-T.md#m-operator-6) · [`operator !=`](api/LiftedExpression-T.md#m-operator-13) · [`operator <`](api/LiftedExpression-T.md#m-operator-8) · [`operator <=`](api/LiftedExpression-T.md#m-operator-9) · [`operator ==`](api/LiftedExpression-T.md#m-operator-12) · [`operator >`](api/LiftedExpression-T.md#m-operator-10) · [`operator >=`](api/LiftedExpression-T.md#m-operator-11) · [`operator ~`](api/LiftedExpression-T.md#m-operator-7) · [`Parameters`](api/LiftedExpression-T.md#m-parameters-3) · [`Value`](api/LiftedExpression-T.md#m-value-1) · [`ValueType`](api/LiftedExpression-T.md#m-valuetype-2)

### [`LiftExtensions`](api/LiftExtensions.md) · public

Extension entry points for value lifting, including the C# 14 L property.

[`L`](api/LiftExtensions.md#m-l-2) · [`Lift`](api/LiftExtensions.md#m-lift-1)

### [`LogicalContractException`](api/LogicalContractException.md) · public

Structural or ownership contract violation. Diagnose the invalid operation before retrying.

[`IsPresent`](api/LogicalContractException.md#m-ispresent-2) · [`LogicalContractException`](api/LogicalContractException.md#m-logicalcontractexception-1)

### [`LogicalErrorMode`](api/LogicalErrorMode.md) · public

Selects presentation or omission of recoverable logical errors.

[`Closable`](api/LogicalErrorMode.md#m-closable-2) · [`Hide`](api/LogicalErrorMode.md#m-hide-3) · [`Show`](api/LogicalErrorMode.md#m-show-1) · [`Skip`](api/LogicalErrorMode.md#m-skip-4)

### [`LogicalErrorPolicy`](api/LogicalErrorPolicy.md) · public

Maps a recoverable composition failure to an error representation or omission.

[`ErrorMode`](api/LogicalErrorPolicy.md#m-errormode-1) · [`Resolve`](api/LogicalErrorPolicy.md#m-resolve-2)

## Letter N

### [`NativeBinding<T>`](api/NativeBinding-T.md) · public

Associates a logical alias with a native dependency property and optional initial value.

[`convert to NativeBinding<T>`](api/NativeBinding-T.md#m-convert-to-nativebinding-t-6) · [`HasInitialValue`](api/NativeBinding-T.md#m-hasinitialvalue-3) · [`InitialValue`](api/NativeBinding-T.md#m-initialvalue-4) · [`Member`](api/NativeBinding-T.md#m-member-2) · [`Name`](api/NativeBinding-T.md#m-name-1) · [`NativeBinding`](api/NativeBinding-T.md#m-nativebinding-5)

### [`NativeBoundsController`](api/NativeBoundsController.md) · implementation

Integrates natural measurement, placement, clipping and displacement with native layout.

[`Attach`](api/NativeBoundsController.md#m-attach-1) · [`MeasureConfigured`](api/NativeBoundsController.md#m-measureconfigured-2)

### [`NativeBoundsController.OffsetBinding`](api/NativeBoundsController-OffsetBinding.md) · implementation

Nested class used by `NativeBoundsController`. Integrates natural measurement, placement, clipping and displacement with native layout.

[`_controller`](api/NativeBoundsController-OffsetBinding.md#m-controller-2) · [`_disposed`](api/NativeBoundsController-OffsetBinding.md#m-disposed-5) · [`_listening`](api/NativeBoundsController-OffsetBinding.md#m-listening-4) · [`_native`](api/NativeBoundsController-OffsetBinding.md#m-native-1) · [`_requested`](api/NativeBoundsController-OffsetBinding.md#m-requested-3) · [`_waitingForLoad`](api/NativeBoundsController-OffsetBinding.md#m-waitingforload-6) · [`Apply`](api/NativeBoundsController-OffsetBinding.md#m-apply-10) · [`Detach`](api/NativeBoundsController-OffsetBinding.md#m-detach-13) · [`Dispose`](api/NativeBoundsController-OffsetBinding.md#m-dispose-16) · [`OffsetBinding`](api/NativeBoundsController-OffsetBinding.md#m-offsetbinding-7) · [`OnLoaded`](api/NativeBoundsController-OffsetBinding.md#m-onloaded-11) · [`OnUnloaded`](api/NativeBoundsController-OffsetBinding.md#m-onunloaded-12) · [`SetDisplacement`](api/NativeBoundsController-OffsetBinding.md#m-setdisplacement-8) · [`StopListening`](api/NativeBoundsController-OffsetBinding.md#m-stoplistening-15) · [`StopWaitingForLoad`](api/NativeBoundsController-OffsetBinding.md#m-stopwaitingforload-14) · [`WaitForLoad`](api/NativeBoundsController-OffsetBinding.md#m-waitforload-9)

### [`NativeBoundsController.OverflowBinding`](api/NativeBoundsController-OverflowBinding.md) · implementation

Nested class used by `NativeBoundsController`. Integrates natural measurement, placement, clipping and displacement with native layout.

[`_applying`](api/NativeBoundsController-OverflowBinding.md#m-applying-6) · [`_clip`](api/NativeBoundsController-OverflowBinding.md#m-clip-3) · [`_disposed`](api/NativeBoundsController-OverflowBinding.md#m-disposed-7) · [`_hadLocalClip`](api/NativeBoundsController-OverflowBinding.md#m-hadlocalclip-5) · [`_native`](api/NativeBoundsController-OverflowBinding.md#m-native-2) · [`_previousClip`](api/NativeBoundsController-OverflowBinding.md#m-previousclip-4) · [`_propertyToken`](api/NativeBoundsController-OverflowBinding.md#m-propertytoken-8) · [`CaptureNativeClip`](api/NativeBoundsController-OverflowBinding.md#m-capturenativeclip-10) · [`ClipProperty`](api/NativeBoundsController-OverflowBinding.md#m-clipproperty-1) · [`Dispose`](api/NativeBoundsController-OverflowBinding.md#m-dispose-14) · [`OnClipChanged`](api/NativeBoundsController-OverflowBinding.md#m-onclipchanged-13) · [`OnSizeChanged`](api/NativeBoundsController-OverflowBinding.md#m-onsizechanged-12) · [`OverflowBinding`](api/NativeBoundsController-OverflowBinding.md#m-overflowbinding-9) · [`Update`](api/NativeBoundsController-OverflowBinding.md#m-update-11)

### [`NativeCoreCompatibility`](api/NativeCoreCompatibility.md) · implementation

Verifies platform and native module identity and records supported native layouts.

[`_runtimeStatus`](api/NativeCoreCompatibility.md#m-runtimestatus-10) · [`ArrangeOverrideSlot`](api/NativeCoreCompatibility.md#m-arrangeoverrideslot-3) · [`ArrangeSlot`](api/NativeCoreCompatibility.md#m-arrangeslot-2) · [`BaseAddress`](api/NativeCoreCompatibility.md#m-baseaddress-13) · [`CompatibilityGate`](api/NativeCoreCompatibility.md#m-compatibilitygate-9) · [`ExpectedHash`](api/NativeCoreCompatibility.md#m-expectedhash-7) · [`ImageSize`](api/NativeCoreCompatibility.md#m-imagesize-6) · [`IsModuleAddress`](api/NativeCoreCompatibility.md#m-ismoduleaddress-15) · [`IsSupported`](api/NativeCoreCompatibility.md#m-issupported-12) · [`ManagedCoreOffset`](api/NativeCoreCompatibility.md#m-managedcoreoffset-5) · [`MeasureSlot`](api/NativeCoreCompatibility.md#m-measureslot-1) · [`OrdinaryCoreOffset`](api/NativeCoreCompatibility.md#m-ordinarycoreoffset-4) · [`Profiles`](api/NativeCoreCompatibility.md#m-profiles-8) · [`ResolveModuleBase`](api/NativeCoreCompatibility.md#m-resolvemodulebase-17) · [`Status`](api/NativeCoreCompatibility.md#m-status-11) · [`TryResolve`](api/NativeCoreCompatibility.md#m-tryresolve-16) · [`UnsupportedReason`](api/NativeCoreCompatibility.md#m-unsupportedreason-14)

### [`NativeCoreCompatibility.RuntimeStatus`](api/NativeCoreCompatibility-RuntimeStatus.md) · implementation

Nested record used by `NativeCoreCompatibility`. Verifies platform and native module identity and records supported native layouts.

### [`NativeCoreCompatibility.VtableProfile`](api/NativeCoreCompatibility-VtableProfile.md) · implementation

Nested record used by `NativeCoreCompatibility`. Verifies platform and native module identity and records supported native layouts.

### [`NativeCoreController`](api/NativeCoreController.md) · implementation

Owns attachment, native lifetime and restoration for one verified core.

[`_core`](api/NativeCoreController.md#m-core-4) · [`_disposed`](api/NativeCoreController.md#m-disposed-6) · [`_identity`](api/NativeCoreController.md#m-identity-5) · [`_native`](api/NativeCoreController.md#m-native-2) · [`_table`](api/NativeCoreController.md#m-table-3) · [`Active`](api/NativeCoreController.md#m-active-1) · [`ActiveCount`](api/NativeCoreController.md#m-activecount-15) · [`Arrange`](api/NativeCoreController.md#m-arrange-8) · [`Attach`](api/NativeCoreController.md#m-attach-17) · [`Core`](api/NativeCoreController.md#m-core-12) · [`Dispose`](api/NativeCoreController.md#m-dispose-18) · [`Find`](api/NativeCoreController.md#m-find-10) · [`GetController`](api/NativeCoreController.md#m-getcontroller-11) · [`IsAttached`](api/NativeCoreController.md#m-isattached-14) · [`Measure`](api/NativeCoreController.md#m-measure-7) · [`NativeCoreController`](api/NativeCoreController.md#m-nativecorecontroller-16) · [`PresentationOverride`](api/NativeCoreController.md#m-presentationoverride-9) · [`Table`](api/NativeCoreController.md#m-table-13)

### [`NativeCoreResolver`](api/NativeCoreResolver.md) · implementation

Checks whether a native target can participate in the supported layout path.

[`Address`](api/NativeCoreResolver.md#m-address-17) · [`CoreToPeer`](api/NativeCoreResolver.md#m-coretopeer-4) · [`FrameworkElementId`](api/NativeCoreResolver.md#m-frameworkelementid-5) · [`FrameworkToPeer`](api/NativeCoreResolver.md#m-frameworktopeer-2) · [`HasIdentity`](api/NativeCoreResolver.md#m-hasidentity-12) · [`IsNativeModuleAddress`](api/NativeCoreResolver.md#m-isnativemoduleaddress-16) · [`PeerCoreOffset`](api/NativeCoreResolver.md#m-peercoreoffset-1) · [`Rva`](api/NativeCoreResolver.md#m-rva-18) · [`TryAcquireInterfaces`](api/NativeCoreResolver.md#m-tryacquireinterfaces-13) · [`TryReadNativeTable`](api/NativeCoreResolver.md#m-tryreadnativetable-14) · [`TryResolve`](api/NativeCoreResolver.md#m-tryresolve-7) · [`TryResolveCandidate`](api/NativeCoreResolver.md#m-tryresolvecandidate-15) · [`TryResolveDirect`](api/NativeCoreResolver.md#m-tryresolvedirect-8) · [`TryResolveInterfaces`](api/NativeCoreResolver.md#m-tryresolveinterfaces-9) · [`TryResolvePeer`](api/NativeCoreResolver.md#m-tryresolvepeer-10) · [`UIElementId`](api/NativeCoreResolver.md#m-uielementid-6) · [`UIToPeer`](api/NativeCoreResolver.md#m-uitopeer-3) · [`UntagPeer`](api/NativeCoreResolver.md#m-untagpeer-11)

### [`NativeCoreResolver.InterfacePair`](api/NativeCoreResolver-InterfacePair.md) · implementation

Nested record used by `NativeCoreResolver`. Checks whether a native target can participate in the supported layout path.

[`Dispose`](api/NativeCoreResolver-InterfacePair.md#m-dispose-1)

### [`NativeCoreResolver.Resolution`](api/NativeCoreResolver-Resolution.md) · implementation

Nested record used by `NativeCoreResolver`. Checks whether a native target can participate in the supported layout path.

[`Route`](api/NativeCoreResolver-Resolution.md#m-route-1)

### [`NativeCoreShadowTable`](api/NativeCoreShadowTable.md) · implementation

Stores verified native layout callback routing and original dispatch information.

[`_allocation`](api/NativeCoreShadowTable.md#m-allocation-10) · [`_arrangeCallback`](api/NativeCoreShadowTable.md#m-arrangecallback-18) · [`_arrangeCallbackPointer`](api/NativeCoreShadowTable.md#m-arrangecallbackpointer-20) · [`_arrangeCount`](api/NativeCoreShadowTable.md#m-arrangecount-22) · [`_arrangeOverrideCallback`](api/NativeCoreShadowTable.md#m-arrangeoverridecallback-13) · [`_arrangeOverrideCallbackPointer`](api/NativeCoreShadowTable.md#m-arrangeoverridecallbackpointer-14) · [`_measureCallback`](api/NativeCoreShadowTable.md#m-measurecallback-17) · [`_measureCallbackPointer`](api/NativeCoreShadowTable.md#m-measurecallbackpointer-19) · [`_measureCount`](api/NativeCoreShadowTable.md#m-measurecount-21) · [`_originalArrange`](api/NativeCoreShadowTable.md#m-originalarrange-16) · [`_originalArrangeOverride`](api/NativeCoreShadowTable.md#m-originalarrangeoverride-12) · [`_originalArrangeOverridePointer`](api/NativeCoreShadowTable.md#m-originalarrangeoverridepointer-11) · [`_originalMeasure`](api/NativeCoreShadowTable.md#m-originalmeasure-15) · [`ArrangeCount`](api/NativeCoreShadowTable.md#m-arrangecount-24) · [`ArrangeOverrideSlot`](api/NativeCoreShadowTable.md#m-arrangeoverrideslot-2) · [`EntryCount`](api/NativeCoreShadowTable.md#m-entrycount-7) · [`Gate`](api/NativeCoreShadowTable.md#m-gate-3) · [`GetOrCreate`](api/NativeCoreShadowTable.md#m-getorcreate-26) · [`MeasureCount`](api/NativeCoreShadowTable.md#m-measurecount-23) · [`NativeCoreShadowTable`](api/NativeCoreShadowTable.md#m-nativecoreshadowtable-25) · [`OnArrange`](api/NativeCoreShadowTable.md#m-onarrange-30) · [`OnArrangeOverride`](api/NativeCoreShadowTable.md#m-onarrangeoverride-31) · [`OnMeasure`](api/NativeCoreShadowTable.md#m-onmeasure-29) · [`Original`](api/NativeCoreShadowTable.md#m-original-5) · [`OriginalArrange`](api/NativeCoreShadowTable.md#m-originalarrange-9) · [`OriginalMeasure`](api/NativeCoreShadowTable.md#m-originalmeasure-8) · [`PackSize`](api/NativeCoreShadowTable.md#m-packsize-33) · [`PrefixCount`](api/NativeCoreShadowTable.md#m-prefixcount-1) · [`ReadSize`](api/NativeCoreShadowTable.md#m-readsize-34) · [`Shadow`](api/NativeCoreShadowTable.md#m-shadow-6) · [`TableCount`](api/NativeCoreShadowTable.md#m-tablecount-28) · [`Tables`](api/NativeCoreShadowTable.md#m-tables-4) · [`UnpackSize`](api/NativeCoreShadowTable.md#m-unpacksize-32) · [`VerifyCopy`](api/NativeCoreShadowTable.md#m-verifycopy-27) · [`WriteSize`](api/NativeCoreShadowTable.md#m-writesize-35)

### [`NativeCoreShadowTable.ArrangeCoreCallback`](api/NativeCoreShadowTable-ArrangeCoreCallback.md) · implementation

Nested delegate used by `NativeCoreShadowTable`. Stores verified native layout callback routing and original dispatch information.

### [`NativeCoreShadowTable.MeasureCoreCallback`](api/NativeCoreShadowTable-MeasureCoreCallback.md) · implementation

Nested delegate used by `NativeCoreShadowTable`. Stores verified native layout callback routing and original dispatch information.

### [`NativeIdentityResolver`](api/NativeIdentityResolver.md) · implementation

Obtains native identity for lifetime management.

[`AcquireIdentity`](api/NativeIdentityResolver.md#m-acquireidentity-2) · [`AliasCount`](api/NativeIdentityResolver.md#m-aliascount-3) · [`Aliases`](api/NativeIdentityResolver.md#m-aliases-4) · [`RegisterAlias`](api/NativeIdentityResolver.md#m-registeralias-5) · [`RemoveAlias`](api/NativeIdentityResolver.md#m-removealias-7) · [`ResolveAlias`](api/NativeIdentityResolver.md#m-resolvealias-6) · [`UnknownId`](api/NativeIdentityResolver.md#m-unknownid-1)

### [`NativeLayoutController`](api/NativeLayoutController.md) · public

Projection support for native layout overrides. Check call sites before using this as an entry point.

[`_arrangeOriginal`](api/NativeLayoutController.md#m-arrangeoriginal-14) · [`_inner`](api/NativeLayoutController.md#m-inner-9) · [`_innerIdentity`](api/NativeLayoutController.md#m-inneridentity-12) · [`_innerOwner`](api/NativeLayoutController.md#m-innerowner-10) · [`_measureOriginal`](api/NativeLayoutController.md#m-measureoriginal-13) · [`_outerIdentity`](api/NativeLayoutController.md#m-outeridentity-11) · [`AcquireInnerIdentity`](api/NativeLayoutController.md#m-acquireinneridentity-20) · [`Arrange`](api/NativeLayoutController.md#m-arrange-17) · [`ArrangeCore`](api/NativeLayoutController.md#m-arrangecore-32) · [`ArrangeOriginal`](api/NativeLayoutController.md#m-arrangeoriginal-30) · [`CreateSizeForwarder`](api/NativeLayoutController.md#m-createsizeforwarder-27) · [`Disconnect`](api/NativeLayoutController.md#m-disconnect-23) · [`ForwardSize`](api/NativeLayoutController.md#m-forwardsize-28) · [`GetInterface`](api/NativeLayoutController.md#m-getinterface-34) · [`GetOriginalMethod`](api/NativeLayoutController.md#m-getoriginalmethod-25) · [`Initialize`](api/NativeLayoutController.md#m-initialize-18) · [`InnerPointer`](api/NativeLayoutController.md#m-innerpointer-19) · [`InspectableId`](api/NativeLayoutController.md#m-inspectableid-2) · [`Invoke`](api/NativeLayoutController.md#m-invoke-33) · [`InvokeOriginal`](api/NativeLayoutController.md#m-invokeoriginal-26) · [`Measure`](api/NativeLayoutController.md#m-measure-16) · [`MeasureCore`](api/NativeLayoutController.md#m-measurecore-31) · [`MeasureOriginal`](api/NativeLayoutController.md#m-measureoriginal-29) · [`NativeLayoutController`](api/NativeLayoutController.md#m-nativelayoutcontroller-15) · [`OriginalApplyTemplate`](api/NativeLayoutController.md#m-originalapplytemplate-7) · [`OriginalArrange`](api/NativeLayoutController.md#m-originalarrange-6) · [`OriginalGoToElementState`](api/NativeLayoutController.md#m-originalgotoelementstate-8) · [`OriginalMeasure`](api/NativeLayoutController.md#m-originalmeasure-5) · [`OverrideMethods`](api/NativeLayoutController.md#m-overridemethods-4) · [`OverridesId`](api/NativeLayoutController.md#m-overridesid-3) · [`RegisterIdentities`](api/NativeLayoutController.md#m-registeridentities-21) · [`ReleaseIdentities`](api/NativeLayoutController.md#m-releaseidentities-22) · [`ReleaseInner`](api/NativeLayoutController.md#m-releaseinner-24) · [`UnknownId`](api/NativeLayoutController.md#m-unknownid-1)

### [`NativeLayoutController<TNative>`](api/NativeLayoutController-TNative.md) · public

Projection support for native layout overrides. Check call sites before using this as an entry point.

### [`NativeLayoutFactory`](api/NativeLayoutFactory.md) · implementation

Native activation helpers for layout-aware projections.

[`Controllers`](api/NativeLayoutFactory.md#m-controllers-3) · [`Create`](api/NativeLayoutFactory.md#m-create-6) · [`Diagnose`](api/NativeLayoutFactory.md#m-diagnose-5) · [`Disconnect`](api/NativeLayoutFactory.md#m-disconnect-8) · [`GetController`](api/NativeLayoutFactory.md#m-getcontroller-7) · [`NativeAssembly`](api/NativeLayoutFactory.md#m-nativeassembly-1) · [`NativeLayoutFactory`](api/NativeLayoutFactory.md#m-nativelayoutfactory-9) · [`OverrideInterface`](api/NativeLayoutFactory.md#m-overrideinterface-2) · [`ProxyAssemblies`](api/NativeLayoutFactory.md#m-proxyassemblies-11) · [`RuntimeClassNames`](api/NativeLayoutFactory.md#m-runtimeclassnames-10) · [`Supports`](api/NativeLayoutFactory.md#m-supports-4)

### [`NativeLayoutFactory.Activation<TNative>`](api/NativeLayoutFactory-Activation-TNative.md) · implementation

Nested class used by `NativeLayoutFactory`. Native activation helpers for layout-aware projections.

[`Activation`](api/NativeLayoutFactory-Activation-TNative.md#m-activation-3) · [`CreateInstance`](api/NativeLayoutFactory-Activation-TNative.md#m-createinstance-2) · [`FactoryId`](api/NativeLayoutFactory-Activation-TNative.md#m-factoryid-1)

### [`NativeMemoryAccess`](api/NativeMemoryAccess.md) · implementation

Defensive native region checks for platform-specific layout code.

[`IsExecutable`](api/NativeMemoryAccess.md#m-isexecutable-5) · [`IsReadable`](api/NativeMemoryAccess.md#m-isreadable-3) · [`IsWritable`](api/NativeMemoryAccess.md#m-iswritable-4) · [`TryQuery`](api/NativeMemoryAccess.md#m-tryquery-2) · [`TryReadPointer`](api/NativeMemoryAccess.md#m-tryreadpointer-6) · [`VirtualQuery`](api/NativeMemoryAccess.md#m-virtualquery-1)

### [`NativeMemoryAccess.MemoryRegion`](api/NativeMemoryAccess-MemoryRegion.md) · implementation

Nested struct used by `NativeMemoryAccess`. Defensive native region checks for platform-specific layout code.

[`AllocationBase`](api/NativeMemoryAccess-MemoryRegion.md#m-allocationbase-2) · [`AllocationProtect`](api/NativeMemoryAccess-MemoryRegion.md#m-allocationprotect-3) · [`BaseAddress`](api/NativeMemoryAccess-MemoryRegion.md#m-baseaddress-1) · [`PartitionId`](api/NativeMemoryAccess-MemoryRegion.md#m-partitionid-4) · [`Protect`](api/NativeMemoryAccess-MemoryRegion.md#m-protect-7) · [`RegionSize`](api/NativeMemoryAccess-MemoryRegion.md#m-regionsize-5) · [`State`](api/NativeMemoryAccess-MemoryRegion.md#m-state-6) · [`Type`](api/NativeMemoryAccess-MemoryRegion.md#m-type-8)

### [`NativeOffsetController`](api/NativeOffsetController.md) · implementation

Tracks native positioning independently of the logical bounds declaration.

[`_attached`](api/NativeOffsetController.md#m-attached-12) · [`_displacement`](api/NativeOffsetController.md#m-displacement-11) · [`_gate`](api/NativeOffsetController.md#m-gate-7) · [`_interface`](api/NativeOffsetController.md#m-interface-9) · [`_nativeOffset`](api/NativeOffsetController.md#m-nativeoffset-10) · [`_table`](api/NativeOffsetController.md#m-table-8) · [`Attach`](api/NativeOffsetController.md#m-attach-15) · [`Dispose`](api/NativeOffsetController.md#m-dispose-19) · [`Forward`](api/NativeOffsetController.md#m-forward-17) · [`GetTable`](api/NativeOffsetController.md#m-gettable-16) · [`IsAttached`](api/NativeOffsetController.md#m-isattached-13) · [`IsWritable`](api/NativeOffsetController.md#m-iswritable-22) · [`NativeOffsetController`](api/NativeOffsetController.md#m-nativeoffsetcontroller-14) · [`OffsetSlot`](api/NativeOffsetController.md#m-offsetslot-2) · [`SetDisplacement`](api/NativeOffsetController.md#m-setdisplacement-18) · [`ShadowAddresses`](api/NativeOffsetController.md#m-shadowaddresses-6) · [`SlotCount`](api/NativeOffsetController.md#m-slotcount-3) · [`Tables`](api/NativeOffsetController.md#m-tables-5) · [`TablesGate`](api/NativeOffsetController.md#m-tablesgate-4) · [`Validate`](api/NativeOffsetController.md#m-validate-20) · [`VerifyProjection`](api/NativeOffsetController.md#m-verifyprojection-21) · [`VisualId`](api/NativeOffsetController.md#m-visualid-1)

### [`NativeOffsetController.OffsetSetter`](api/NativeOffsetController-OffsetSetter.md) · implementation

Nested delegate used by `NativeOffsetController`. Tracks native positioning independently of the logical bounds declaration.

### [`NativeOffsetController.ShadowTable`](api/NativeOffsetController-ShadowTable.md) · implementation

Nested class used by `NativeOffsetController`. Tracks native positioning independently of the logical bounds declaration.

[`_callback`](api/NativeOffsetController-ShadowTable.md#m-callback-4) · [`Active`](api/NativeOffsetController-ShadowTable.md#m-active-5) · [`OnOffset`](api/NativeOffsetController-ShadowTable.md#m-onoffset-7) · [`Original`](api/NativeOffsetController-ShadowTable.md#m-original-1) · [`SetOriginal`](api/NativeOffsetController-ShadowTable.md#m-setoriginal-3) · [`Shadow`](api/NativeOffsetController-ShadowTable.md#m-shadow-2) · [`ShadowTable`](api/NativeOffsetController-ShadowTable.md#m-shadowtable-6)

### [`NativeTagTemplate<TNative>`](api/NativeTagTemplate-TNative.md) · public

A named configuration for a native-only infrastructure target.

[`Configure`](api/NativeTagTemplate-TNative.md#m-configure-2) · [`Name`](api/NativeTagTemplate-TNative.md#m-name-1) · [`NativeTagTemplate`](api/NativeTagTemplate-TNative.md#m-nativetagtemplate-3)

### [`NaturalBoundsContext`](api/NaturalBoundsContext.md) · public

Component-facing natural measurement operations available during DefineBounds.

[`_height`](api/NaturalBoundsContext.md#m-height-4) · [`_owner`](api/NaturalBoundsContext.md#m-owner-1) · [`_scope`](api/NaturalBoundsContext.md#m-scope-2) · [`_width`](api/NaturalBoundsContext.md#m-width-3) · [`AvailableHeight`](api/NaturalBoundsContext.md#m-availableheight-6) · [`AvailableWidth`](api/NaturalBoundsContext.md#m-availablewidth-5) · [`Height`](api/NaturalBoundsContext.md#m-height-8) · [`IsComplete`](api/NaturalBoundsContext.md#m-iscomplete-10) · [`Measure`](api/NaturalBoundsContext.md#m-measure-17) · [`MeasureExtent`](api/NaturalBoundsContext.md#m-measureextent-21) · [`MeasureHeight`](api/NaturalBoundsContext.md#m-measureheight-16) · [`MeasureHorizontal`](api/NaturalBoundsContext.md#m-measurehorizontal-19) · [`MeasureOverlay`](api/NaturalBoundsContext.md#m-measureoverlay-20) · [`MeasureSize`](api/NaturalBoundsContext.md#m-measuresize-14) · [`MeasureVertical`](api/NaturalBoundsContext.md#m-measurevertical-18) · [`MeasureWidth`](api/NaturalBoundsContext.md#m-measurewidth-15) · [`NaturalBoundsContext`](api/NaturalBoundsContext.md#m-naturalboundscontext-9) · [`Resolve`](api/NaturalBoundsContext.md#m-resolve-11) · [`SetSize`](api/NaturalBoundsContext.md#m-setsize-12) · [`Validate`](api/NaturalBoundsContext.md#m-validate-13) · [`Width`](api/NaturalBoundsContext.md#m-width-7)

### [`NullSolution`](api/NullSolution.md) · public

Fallback declaration for a null source.

[`Declaration`](api/NullSolution.md#m-declaration-1) · [`Execute`](api/NullSolution.md#m-execute-2)

### [`NumericConstraintInterpreter`](api/NumericConstraintInterpreter.md) · implementation

Interprets typed limits and exclusions to construct an admissible numeric domain.

[`AdjacentDecimal`](api/NumericConstraintInterpreter.md#m-adjacentdecimal-5) · [`Empty`](api/NumericConstraintInterpreter.md#m-empty-2) · [`Interpret`](api/NumericConstraintInterpreter.md#m-interpret-1) · [`Limits`](api/NumericConstraintInterpreter.md#m-limits-3) · [`Nearest`](api/NumericConstraintInterpreter.md#m-nearest-7) · [`Rational`](api/NumericConstraintInterpreter.md#m-rational-6) · [`TryAdjacent`](api/NumericConstraintInterpreter.md#m-tryadjacent-4)

### [`NumericDomain<T>`](api/NumericDomain-T.md) · implementation

Represents permitted values, coercion and feasibility of double-backed controls.

[`_excluded`](api/NumericDomain-T.md#m-excluded-1) · [`_ordered`](api/NumericDomain-T.md#m-ordered-2) · [`AllowsNaN`](api/NumericDomain-T.md#m-allowsnan-6) · [`Coerce`](api/NumericDomain-T.md#m-coerce-11) · [`HasExplicitBounds`](api/NumericDomain-T.md#m-hasexplicitbounds-9) · [`IsSingleton`](api/NumericDomain-T.md#m-issingleton-5) · [`Maximum`](api/NumericDomain-T.md#m-maximum-4) · [`Minimum`](api/NumericDomain-T.md#m-minimum-3) · [`NumericDomain`](api/NumericDomain-T.md#m-numericdomain-10) · [`SupportsDouble`](api/NumericDomain-T.md#m-supportsdouble-7) · [`SupportsNumberBox`](api/NumericDomain-T.md#m-supportsnumberbox-8) · [`TryGetSlider`](api/NumericDomain-T.md#m-trygetslider-12)

## Letter P

### [`PreparedFieldImplementation`](api/PreparedFieldImplementation.md) · public

Per-expression factories and value coercion after interpreting field parameters.

[`CoerceValue`](api/PreparedFieldImplementation.md#m-coercevalue-3) · [`Execute`](api/PreparedFieldImplementation.md#m-execute-4) · [`PreparedFieldImplementation`](api/PreparedFieldImplementation.md#m-preparedfieldimplementation-2) · [`ValueType`](api/PreparedFieldImplementation.md#m-valuetype-1)

### [`PreparedFieldImplementation<T>`](api/PreparedFieldImplementation-T.md) · public

Per-expression factories and value coercion after interpreting field parameters.

[`Coerce`](api/PreparedFieldImplementation-T.md#m-coerce-3) · [`CoerceValue`](api/PreparedFieldImplementation-T.md#m-coercevalue-5) · [`Editable`](api/PreparedFieldImplementation-T.md#m-editable-2) · [`Execute`](api/PreparedFieldImplementation-T.md#m-execute-6) · [`NonEditable`](api/PreparedFieldImplementation-T.md#m-noneditable-1) · [`PreparedFieldImplementation`](api/PreparedFieldImplementation-T.md#m-preparedfieldimplementation-4)

### [`PrimitiveSolutions`](api/PrimitiveSolutions.md) · public

Built-in scalar displays and the declared result types expected by public overloads.

[`BigInteger`](api/PrimitiveSolutions.md#m-biginteger-20) · [`Boolean`](api/PrimitiveSolutions.md#m-boolean-1) · [`Byte`](api/PrimitiveSolutions.md#m-byte-4) · [`Char`](api/PrimitiveSolutions.md#m-char-3) · [`DateOnly`](api/PrimitiveSolutions.md#m-dateonly-24) · [`DateTime`](api/PrimitiveSolutions.md#m-datetime-22) · [`DateTimeOffset`](api/PrimitiveSolutions.md#m-datetimeoffset-23) · [`Decimal`](api/PrimitiveSolutions.md#m-decimal-16) · [`Double`](api/PrimitiveSolutions.md#m-double-15) · [`Enum`](api/PrimitiveSolutions.md#m-enum-21) · [`Guid`](api/PrimitiveSolutions.md#m-guid-27) · [`Half`](api/PrimitiveSolutions.md#m-half-17) · [`Int128`](api/PrimitiveSolutions.md#m-int128-18) · [`Int16`](api/PrimitiveSolutions.md#m-int16-6) · [`Int32`](api/PrimitiveSolutions.md#m-int32-8) · [`Int64`](api/PrimitiveSolutions.md#m-int64-10) · [`IntPtr`](api/PrimitiveSolutions.md#m-intptr-12) · [`Numeric`](api/PrimitiveSolutions.md#m-numeric-29) · [`SByte`](api/PrimitiveSolutions.md#m-sbyte-5) · [`Single`](api/PrimitiveSolutions.md#m-single-14) · [`String`](api/PrimitiveSolutions.md#m-string-2) · [`Textual`](api/PrimitiveSolutions.md#m-textual-28) · [`TimeOnly`](api/PrimitiveSolutions.md#m-timeonly-25) · [`TimeSpan`](api/PrimitiveSolutions.md#m-timespan-26) · [`UInt128`](api/PrimitiveSolutions.md#m-uint128-19) · [`UInt16`](api/PrimitiveSolutions.md#m-uint16-7) · [`UInt32`](api/PrimitiveSolutions.md#m-uint32-9) · [`UInt64`](api/PrimitiveSolutions.md#m-uint64-11) · [`UIntPtr`](api/PrimitiveSolutions.md#m-uintptr-13)

## Letter R

### [`ReactiveEffect`](api/ReactiveEffect.md) · public

Runs a dependency-tracked action, reconciles its subscriptions and releases them on disposal.

[`_action`](api/ReactiveEffect.md#m-action-3) · [`_current`](api/ReactiveEffect.md#m-current-1) · [`_dependencies`](api/ReactiveEffect.md#m-dependencies-5) · [`_disposed`](api/ReactiveEffect.md#m-disposed-7) · [`_executionDepth`](api/ReactiveEffect.md#m-executiondepth-2) · [`_running`](api/ReactiveEffect.md#m-running-6) · [`_subscriptions`](api/ReactiveEffect.md#m-subscriptions-4) · [`Dispose`](api/ReactiveEffect.md#m-dispose-13) · [`ReactiveEffect`](api/ReactiveEffect.md#m-reactiveeffect-8) · [`Run`](api/ReactiveEffect.md#m-run-12) · [`Track`](api/ReactiveEffect.md#m-track-9) · [`Untracked`](api/ReactiveEffect.md#m-untracked-11) · [`VerifyWriteAccess`](api/ReactiveEffect.md#m-verifywriteaccess-10)

### [`RenderErrorMode`](api/RenderErrorMode.md) · public

Chooses how native rendering failures appear or whether a member should be removed later.

[`Closable`](api/RenderErrorMode.md#m-closable-2) · [`DeferredDelete`](api/RenderErrorMode.md#m-deferreddelete-5) · [`Hide`](api/RenderErrorMode.md#m-hide-3) · [`Show`](api/RenderErrorMode.md#m-show-1) · [`Skip`](api/RenderErrorMode.md#m-skip-4)

### [`RuntimeApplication`](api/RuntimeApplication.md) · public

WinUI application created by the packaged standalone bootstrap. Launch forwards to UIApplication.

[`_flowApplication`](api/RuntimeApplication.md#m-flowapplication-1) · [`OnLaunched`](api/RuntimeApplication.md#m-onlaunched-3) · [`RuntimeApplication`](api/RuntimeApplication.md#m-runtimeapplication-2)

### [`RuntimeHost`](api/RuntimeHost.md) · public

Starts the native application loop through a factory and coordinates shutdown.

[`_started`](api/RuntimeHost.md#m-started-1) · [`Exit`](api/RuntimeHost.md#m-exit-3) · [`Run`](api/RuntimeHost.md#m-run-2)

## Letter S

### [`SolutionContext`](api/SolutionContext.md) · public

Execution context for one normalized source and delegated member resolution.

[`_resolveMember`](api/SolutionContext.md#m-resolvemember-1) · [`Depth`](api/SolutionContext.md#m-depth-5) · [`Edit`](api/SolutionContext.md#m-edit-7) · [`IsReadOnly`](api/SolutionContext.md#m-isreadonly-6) · [`Parameters`](api/SolutionContext.md#m-parameters-3) · [`ResolveMember`](api/SolutionContext.md#m-resolvemember-9) · [`SolutionContext`](api/SolutionContext.md#m-solutioncontext-8) · [`Source`](api/SolutionContext.md#m-source-4) · [`Structure`](api/SolutionContext.md#m-structure-2)

### [`SolutionDeclaration`](api/SolutionDeclaration.md) · public

Bundles a name, matching pattern and representation factory. Generic forms constrain results or both source and result.

[`_execute`](api/SolutionDeclaration.md#m-execute-1) · [`AcceptsNull`](api/SolutionDeclaration.md#m-acceptsnull-5) · [`Create`](api/SolutionDeclaration.md#m-create-9) · [`Execute`](api/SolutionDeclaration.md#m-execute-8) · [`Matches`](api/SolutionDeclaration.md#m-matches-7) · [`Name`](api/SolutionDeclaration.md#m-name-2) · [`Pattern`](api/SolutionDeclaration.md#m-pattern-3) · [`ResultType`](api/SolutionDeclaration.md#m-resulttype-4) · [`SolutionDeclaration`](api/SolutionDeclaration.md#m-solutiondeclaration-6)

### [`SolutionDeclaration<TResult>`](api/SolutionDeclaration-TResult.md) · public

Bundles a name, matching pattern and representation factory. Generic forms constrain results or both source and result.

[`SolutionDeclaration`](api/SolutionDeclaration-TResult.md#m-solutiondeclaration-1)

### [`SolutionDeclaration<TSource, TResult>`](api/SolutionDeclaration-TSource-TResult.md) · public

Bundles a name, matching pattern and representation factory. Generic forms constrain results or both source and result.

[`Adapt`](api/SolutionDeclaration-TSource-TResult.md#m-adapt-2) · [`AdaptContext`](api/SolutionDeclaration-TSource-TResult.md#m-adaptcontext-3) · [`SolutionDeclaration`](api/SolutionDeclaration-TSource-TResult.md#m-solutiondeclaration-1)

### [`SolutionExtensions`](api/SolutionExtensions.md) · public

Associates or clears explicit solutions and constructs deferred expressions for plain values.

[`Associate`](api/SolutionExtensions.md#m-associate-1) · [`CheckedSource`](api/SolutionExtensions.md#m-checkedsource-2) · [`Clear`](api/SolutionExtensions.md#m-clear-3) · [`ClearExplicit`](api/SolutionExtensions.md#m-clearexplicit-6) · [`Reassociate`](api/SolutionExtensions.md#m-reassociate-4) · [`SetExplicit`](api/SolutionExtensions.md#m-setexplicit-5)

### [`SolutionMember`](api/SolutionMember.md) · public

One member of a normalized structure, including its source coordinates and type.

[`Coordinates`](api/SolutionMember.md#m-coordinates-4) · [`DeclaredType`](api/SolutionMember.md#m-declaredtype-2) · [`RuntimeType`](api/SolutionMember.md#m-runtimetype-3) · [`SolutionMember`](api/SolutionMember.md#m-solutionmember-5) · [`Value`](api/SolutionMember.md#m-value-1)

### [`SolutionNormalizer`](api/SolutionNormalizer.md) · implementation

Classifies input shape and enumerates its members with type information.

[`AdvanceCoordinates`](api/SolutionNormalizer.md#m-advancecoordinates-5) · [`FindEnumerableMemberType`](api/SolutionNormalizer.md#m-findenumerablemembertype-7) · [`Normalize`](api/SolutionNormalizer.md#m-normalize-2) · [`NormalizeArray`](api/SolutionNormalizer.md#m-normalizearray-4) · [`NormalizeEnumerable`](api/SolutionNormalizer.md#m-normalizeenumerable-6) · [`NormalizeSingular`](api/SolutionNormalizer.md#m-normalizesingular-3) · [`Recognize`](api/SolutionNormalizer.md#m-recognize-1)

### [`SolutionPattern`](api/SolutionPattern.md) · public

Predicate over normalized structure. Exact is concrete and Singular uses assignability.

[`_arrayPatterns`](api/SolutionPattern.md#m-arraypatterns-3) · [`_collectionPatterns`](api/SolutionPattern.md#m-collectionpatterns-2) · [`_matches`](api/SolutionPattern.md#m-matches-1) · [`Array`](api/SolutionPattern.md#m-array-10) · [`Collection`](api/SolutionPattern.md#m-collection-9) · [`Exact`](api/SolutionPattern.md#m-exact-11) · [`ExactSourceType`](api/SolutionPattern.md#m-exactsourcetype-5) · [`Kind`](api/SolutionPattern.md#m-kind-4) · [`Matches`](api/SolutionPattern.md#m-matches-7) · [`Singular`](api/SolutionPattern.md#m-singular-8) · [`SolutionPattern`](api/SolutionPattern.md#m-solutionpattern-6)

### [`SolutionPattern.TypedPatterns<T>`](api/SolutionPattern-TypedPatterns-T.md) · implementation

Nested class used by `SolutionPattern`. Predicate over normalized structure. Exact is concrete and Singular uses assignability.

[`Exact`](api/SolutionPattern-TypedPatterns-T.md#m-exact-2) · [`Singular`](api/SolutionPattern-TypedPatterns-T.md#m-singular-1)

### [`SolutionPatternKind`](api/SolutionPatternKind.md) · public

Distinguishes concrete default patterns from general category matches.

[`Concrete`](api/SolutionPatternKind.md#m-concrete-2) · [`General`](api/SolutionPatternKind.md#m-general-1)

### [`SolutionPipeline`](api/SolutionPipeline.md) · implementation

Checks recursion, executes declarations and protects result and identity contracts.

[`_acquisitions`](api/SolutionPipeline.md#m-acquisitions-2) · [`_activeSources`](api/SolutionPipeline.md#m-activesources-1) · [`_materialization`](api/SolutionPipeline.md#m-materialization-3) · [`Execute`](api/SolutionPipeline.md#m-execute-7) · [`RegisterMembers`](api/SolutionPipeline.md#m-registermembers-8) · [`ResolveMember`](api/SolutionPipeline.md#m-resolvemember-9) · [`SolutionPipeline`](api/SolutionPipeline.md#m-solutionpipeline-4) · [`Solve`](api/SolutionPipeline.md#m-solve-5) · [`SolveCollection`](api/SolutionPipeline.md#m-solvecollection-6)

### [`SolutionRegistration`](api/SolutionRegistration.md) · public

Handle for removing a specific default or general rule.

[`Pattern`](api/SolutionRegistration.md#m-pattern-1) · [`Solution`](api/SolutionRegistration.md#m-solution-2) · [`SolutionRegistration`](api/SolutionRegistration.md#m-solutionregistration-3)

### [`SolutionRegistry`](api/SolutionRegistry.md) · public

Name lookup and two distinct automatic-selection tiers for solutions.

[`_canUseIdentityFastPath`](api/SolutionRegistry.md#m-canuseidentityfastpath-8) · [`_defaults`](api/SolutionRegistry.md#m-defaults-3) · [`_generals`](api/SolutionRegistry.md#m-generals-4) · [`_protectedContracts`](api/SolutionRegistry.md#m-protectedcontracts-5) · [`_solutions`](api/SolutionRegistry.md#m-solutions-2) · [`_sync`](api/SolutionRegistry.md#m-sync-1) · [`CanUseIdentityFastPath`](api/SolutionRegistry.md#m-canuseidentityfastpath-9) · [`FindDefault`](api/SolutionRegistry.md#m-finddefault-18) · [`FindGeneral`](api/SolutionRegistry.md#m-findgeneral-19) · [`FindRegistration`](api/SolutionRegistry.md#m-findregistration-23) · [`Get`](api/SolutionRegistry.md#m-get-12) · [`IsImplicitResultCompatible`](api/SolutionRegistry.md#m-isimplicitresultcompatible-7) · [`RefreshIdentityFastPath`](api/SolutionRegistry.md#m-refreshidentityfastpath-22) · [`Register`](api/SolutionRegistry.md#m-register-11) · [`RegisterProtectedContract`](api/SolutionRegistry.md#m-registerprotectedcontract-6) · [`RemoveDefault`](api/SolutionRegistry.md#m-removedefault-16) · [`RemoveGeneral`](api/SolutionRegistry.md#m-removegeneral-17) · [`RemoveRegistration`](api/SolutionRegistry.md#m-removeregistration-21) · [`SetDefault`](api/SolutionRegistry.md#m-setdefault-14) · [`SetGeneral`](api/SolutionRegistry.md#m-setgeneral-15) · [`SetRegistration`](api/SolutionRegistry.md#m-setregistration-20) · [`SolutionRegistry`](api/SolutionRegistry.md#m-solutionregistry-10) · [`Unregister`](api/SolutionRegistry.md#m-unregister-13)

### [`SolutionResolver`](api/SolutionResolver.md) · implementation

Selects an explicit declaration, default, general match or null fallback and validates compatibility.

[`Resolve`](api/SolutionResolver.md#m-resolve-1)

### [`SolutionShape`](api/SolutionShape.md) · public

Category of the normalized source, used together with rank.

[`Array`](api/SolutionShape.md#m-array-2) · [`Enumerable`](api/SolutionShape.md#m-enumerable-3) · [`Singular`](api/SolutionShape.md#m-singular-1)

### [`SolutionStructure`](api/SolutionStructure.md) · public

Snapshot of type, shape, dimensions, source and member data supplied to a solution.

[`DeclaredType`](api/SolutionStructure.md#m-declaredtype-2) · [`Dimensions`](api/SolutionStructure.md#m-dimensions-7) · [`IsCollection`](api/SolutionStructure.md#m-iscollection-9) · [`Members`](api/SolutionStructure.md#m-members-8) · [`MemberType`](api/SolutionStructure.md#m-membertype-4) · [`Rank`](api/SolutionStructure.md#m-rank-6) · [`RuntimeType`](api/SolutionStructure.md#m-runtimetype-3) · [`Shape`](api/SolutionStructure.md#m-shape-5) · [`SolutionStructure`](api/SolutionStructure.md#m-solutionstructure-10) · [`Source`](api/SolutionStructure.md#m-source-1)

### [`SpatialAggregation`](api/SpatialAggregation.md) · implementation

Groups spatial measurements by the intended arrangement.

[`Horizontal`](api/SpatialAggregation.md#m-horizontal-1) · [`Overlay`](api/SpatialAggregation.md#m-overlay-3) · [`Vertical`](api/SpatialAggregation.md#m-vertical-2)

### [`SpatialLayout`](api/SpatialLayout.md) · implementation

Computes spatial layout results for logical participants.

[`Measure`](api/SpatialLayout.md#m-measure-2) · [`Resolve`](api/SpatialLayout.md#m-resolve-1) · [`ResolveAvailable`](api/SpatialLayout.md#m-resolveavailable-3)

### [`SpatialLayoutContext`](api/SpatialLayoutContext.md) · implementation

Supplies spatial layout with the current reference and participant data.

[`AvailableHeight`](api/SpatialLayoutContext.md#m-availableheight-2) · [`AvailableWidth`](api/SpatialLayoutContext.md#m-availablewidth-1)

### [`SpatialLayoutResult`](api/SpatialLayoutResult.md) · implementation

Result of spatial layout evaluation.

### [`SpatialMeasureContext`](api/SpatialMeasureContext.md) · public

Describes available dimensions, children and subroots for spatial measurement.

[`AutoHeight`](api/SpatialMeasureContext.md#m-autoheight-3) · [`AutoWidth`](api/SpatialMeasureContext.md#m-autowidth-2) · [`AvailableSize`](api/SpatialMeasureContext.md#m-availablesize-1) · [`Children`](api/SpatialMeasureContext.md#m-children-4) · [`Find`](api/SpatialMeasureContext.md#m-find-12) · [`MeasureChild`](api/SpatialMeasureContext.md#m-measurechild-7) · [`MeasureHorizontal`](api/SpatialMeasureContext.md#m-measurehorizontal-10) · [`MeasureOverlay`](api/SpatialMeasureContext.md#m-measureoverlay-11) · [`MeasureSubroot`](api/SpatialMeasureContext.md#m-measuresubroot-8) · [`MeasureVertical`](api/SpatialMeasureContext.md#m-measurevertical-9) · [`SpatialMeasureContext`](api/SpatialMeasureContext.md#m-spatialmeasurecontext-6) · [`Subroots`](api/SpatialMeasureContext.md#m-subroots-5)

### [`SpatialMeasureMember`](api/SpatialMeasureMember.md) · public

One measurable logical participant and its available size.

[`_hasMeasurement`](api/SpatialMeasureMember.md#m-hasmeasurement-4) · [`_lastConstraint`](api/SpatialMeasureMember.md#m-lastconstraint-2) · [`_lastMeasurement`](api/SpatialMeasureMember.md#m-lastmeasurement-3) · [`_measure`](api/SpatialMeasureMember.md#m-measure-1) · [`AvailableSize`](api/SpatialMeasureMember.md#m-availablesize-6) · [`Element`](api/SpatialMeasureMember.md#m-element-5) · [`Measure`](api/SpatialMeasureMember.md#m-measure-8) · [`MeasureHeight`](api/SpatialMeasureMember.md#m-measureheight-10) · [`MeasureWidth`](api/SpatialMeasureMember.md#m-measurewidth-9) · [`SpatialMeasureMember`](api/SpatialMeasureMember.md#m-spatialmeasuremember-7)

### [`SpatialMeasurement`](api/SpatialMeasurement.md) · implementation

Natural size and spatial measurement support.

[`Displacement`](api/SpatialMeasurement.md#m-displacement-1)

### [`StackSolution`](api/StackSolution.md) · public

Default linear collection presentation in a stack.

[`Declaration`](api/StackSolution.md#m-declaration-1) · [`Execute`](api/StackSolution.md#m-execute-2)

### [`StackTemplates`](api/StackTemplates.md) · public

Built-in StackPanel presets.

[`Compact`](api/StackTemplates.md#m-compact-1) · [`Indented`](api/StackTemplates.md#m-indented-2) · [`Inline`](api/StackTemplates.md#m-inline-3)

### [`StandardFieldImplementations`](api/StandardFieldImplementations.md) · implementation

Built-in editor families, including text, numbers, enum, bool, temporal and nullable values.

[`BooleanImplementation`](api/StandardFieldImplementations.md#m-booleanimplementation-1) · [`EnumImplementation`](api/StandardFieldImplementations.md#m-enumimplementation-2) · [`Numeric`](api/StandardFieldImplementations.md#m-numeric-6) · [`NumericImplementation`](api/StandardFieldImplementations.md#m-numericimplementation-7) · [`NumericRepresentation`](api/StandardFieldImplementations.md#m-numericrepresentation-9) · [`Prepared`](api/StandardFieldImplementations.md#m-prepared-11) · [`Presence`](api/StandardFieldImplementations.md#m-presence-5) · [`Resolve`](api/StandardFieldImplementations.md#m-resolve-10) · [`Temporal`](api/StandardFieldImplementations.md#m-temporal-12) · [`TextImplementation`](api/StandardFieldImplementations.md#m-textimplementation-13) · [`TextRepresentation`](api/StandardFieldImplementations.md#m-textrepresentation-14) · [`TryConvertNumericEdit`](api/StandardFieldImplementations.md#m-tryconvertnumericedit-8) · [`WrapNullable`](api/StandardFieldImplementations.md#m-wrapnullable-3) · [`WrapReference`](api/StandardFieldImplementations.md#m-wrapreference-4)

### [`StandardFieldImplementations.Parser<T>`](api/StandardFieldImplementations-Parser-T.md) · implementation

Nested delegate used by `StandardFieldImplementations`. Built-in editor families, including text, numbers, enum, bool, temporal and nullable values.

### [`StandardSolutions`](api/StandardSolutions.md) · implementation

Registers built-in declarations and tracks which ones are standard.

[`_standardDeclarations`](api/StandardSolutions.md#m-standarddeclarations-1) · [`IsStandard`](api/StandardSolutions.md#m-isstandard-2) · [`IsStandardRegistration`](api/StandardSolutions.md#m-isstandardregistration-3) · [`Register`](api/StandardSolutions.md#m-register-4) · [`RegisterAvailable`](api/StandardSolutions.md#m-registeravailable-5) · [`RegisterDefault`](api/StandardSolutions.md#m-registerdefault-7) · [`RegisterGeneral`](api/StandardSolutions.md#m-registergeneral-6)

### [`Stylesheet`](api/Stylesheet.md) · public

Passive type, tag and predicate rules for component and native presentation.

[`_applicationDepth`](api/Stylesheet.md#m-applicationdepth-16) · [`_conventions`](api/Stylesheet.md#m-conventions-6) · [`_nativeTagRules`](api/Stylesheet.md#m-nativetagrules-1) · [`_rules`](api/Stylesheet.md#m-rules-5) · [`ConventionException`](api/Stylesheet.md#m-conventionexception-12) · [`Conventions`](api/Stylesheet.md#m-conventions-8) · [`ConventionsEnabled`](api/Stylesheet.md#m-conventionsenabled-7) · [`CreateCombinedRule`](api/Stylesheet.md#m-createcombinedrule-11) · [`CreateRule`](api/Stylesheet.md#m-createrule-13) · [`ExecuteConfiguration`](api/Stylesheet.md#m-executeconfiguration-18) · [`NativeTagRule`](api/Stylesheet.md#m-nativetagrule-2) · [`Prepare`](api/Stylesheet.md#m-prepare-19) · [`PrepareNative`](api/Stylesheet.md#m-preparenative-4) · [`RegisterNativeTag`](api/Stylesheet.md#m-registernativetag-3) · [`RegisterRule`](api/Stylesheet.md#m-registerrule-14) · [`RegisterUndocumentedRule`](api/Stylesheet.md#m-registerundocumentedrule-15) · [`Rule`](api/Stylesheet.md#m-rule-10) · [`Stylesheet`](api/Stylesheet.md#m-stylesheet-9) · [`VerifyNotApplying`](api/Stylesheet.md#m-verifynotapplying-17)

### [`Stylesheet.NativeTagEntry`](api/Stylesheet-NativeTagEntry.md) · implementation

Nested record used by `Stylesheet`. Passive type, tag and predicate rules for component and native presentation.

### [`Stylesheet.StylesheetRule`](api/Stylesheet-StylesheetRule.md) · implementation

Nested record used by `Stylesheet`. Passive type, tag and predicate rules for component and native presentation.

### [`StylesheetExtensions`](api/StylesheetExtensions.md) · public

Attaches a stylesheet at application, window or container scope.

[`Stylesheet`](api/StylesheetExtensions.md#m-stylesheet-1)

## Letter T

### [`TagExtensions`](api/TagExtensions.md) · public

Marks logical elements for structural style matching.

[`Tag`](api/TagExtensions.md#m-tag-1)

### [`TemplateExtensions`](api/TemplateExtensions.md) · public

Applies a preset, inherited scope or reactive template selector.

[`ReactiveTemplate`](api/TemplateExtensions.md#m-reactivetemplate-1) · [`Template`](api/TemplateExtensions.md#m-template-2) · [`TemplateScope`](api/TemplateExtensions.md#m-templatescope-3)

### [`TemplateKey<TNative>`](api/TemplateKey-TNative.md) · public

Typed name of a registered native configuration.

### [`TemplateRegistry`](api/TemplateRegistry.md) · public

Global template lookup by native type and name.

[`_templates`](api/TemplateRegistry.md#m-templates-1) · [`Get`](api/TemplateRegistry.md#m-get-3) · [`Register`](api/TemplateRegistry.md#m-register-2)

### [`TextTemplates`](api/TextTemplates.md) · public

Built-in TextBlock presets for text hierarchy.

[`Caption`](api/TextTemplates.md#m-caption-3) · [`Heading`](api/TextTemplates.md#m-heading-1) · [`Subheading`](api/TextTemplates.md#m-subheading-2)

### [`TreeContinuationData`](api/TreeContinuationData.md) · public

Native row state for paging, progress and recoverable errors. Treat as infrastructure.

[`_styles`](api/TreeContinuationData.md#m-styles-9) · [`ButtonVisibility`](api/TreeContinuationData.md#m-buttonvisibility-15) · [`Command`](api/TreeContinuationData.md#m-command-8) · [`ErrorMessage`](api/TreeContinuationData.md#m-errormessage-5) · [`ErrorStyle`](api/TreeContinuationData.md#m-errorstyle-13) · [`ErrorVisibility`](api/TreeContinuationData.md#m-errorvisibility-6) · [`IsAuxiliary`](api/TreeContinuationData.md#m-isauxiliary-4) · [`IsIndeterminate`](api/TreeContinuationData.md#m-isindeterminate-18) · [`Loading`](api/TreeContinuationData.md#m-loading-17) · [`LoadingStyle`](api/TreeContinuationData.md#m-loadingstyle-12) · [`LoadMoreStyle`](api/TreeContinuationData.md#m-loadmorestyle-11) · [`ProgressVisibility`](api/TreeContinuationData.md#m-progressvisibility-16) · [`PropertyChanged`](api/TreeContinuationData.md#m-propertychanged-14) · [`Report`](api/TreeContinuationData.md#m-report-21) · [`RetryKind`](api/TreeContinuationData.md#m-retrykind-2) · [`SetError`](api/TreeContinuationData.md#m-seterror-7) · [`SetLoading`](api/TreeContinuationData.md#m-setloading-20) · [`Target`](api/TreeContinuationData.md#m-target-3) · [`Token`](api/TreeContinuationData.md#m-token-1) · [`TreeContinuationData`](api/TreeContinuationData.md#m-treecontinuationdata-10) · [`Value`](api/TreeContinuationData.md#m-value-19)

### [`TreeGuideMode`](api/TreeGuideMode.md) · public

Selects no guides, indentation or branch connectors.

[`Branches`](api/TreeGuideMode.md#m-branches-3) · [`Indentation`](api/TreeGuideMode.md#m-indentation-2) · [`None`](api/TreeGuideMode.md#m-none-1)

### [`TreeGuideStyle`](api/TreeGuideStyle.md) · public

Controls the brush, thickness, opacity and dash appearance of guide lines.

[`Brush`](api/TreeGuideStyle.md#m-brush-1) · [`Clone`](api/TreeGuideStyle.md#m-clone-5) · [`Opacity`](api/TreeGuideStyle.md#m-opacity-3) · [`StrokeDashArray`](api/TreeGuideStyle.md#m-strokedasharray-4) · [`Thickness`](api/TreeGuideStyle.md#m-thickness-2)

### [`TreeInfrastructureStyles`](api/TreeInfrastructureStyles.md) · implementation

Carries prepared native rules for infrastructure rows.

[`Error`](api/TreeInfrastructureStyles.md#m-error-8) · [`File`](api/TreeInfrastructureStyles.md#m-file-3) · [`FolderClosed`](api/TreeInfrastructureStyles.md#m-folderclosed-1) · [`FolderOpen`](api/TreeInfrastructureStyles.md#m-folderopen-2) · [`ItemName`](api/TreeInfrastructureStyles.md#m-itemname-4) · [`Loading`](api/TreeInfrastructureStyles.md#m-loading-7) · [`LoadMore`](api/TreeInfrastructureStyles.md#m-loadmore-6) · [`Retry`](api/TreeInfrastructureStyles.md#m-retry-5)

### [`TreeItemData`](api/TreeItemData.md) · public

Mutable data attached to one node. Key identifies a sibling and Name supplies its label.

[`HasBeenOpened`](api/TreeItemData.md#m-hasbeenopened-4) · [`IsFolder`](api/TreeItemData.md#m-isfolder-3) · [`Key`](api/TreeItemData.md#m-key-1) · [`Name`](api/TreeItemData.md#m-name-2)

### [`TreeLoadResult`](api/TreeLoadResult.md) · public

Returns completion and an optional application-owned token to a population hook.

### [`TreeOperationContext`](api/TreeOperationContext.md) · public

An operation's scoped access to a node, checked child methods, progress and cancellation.

[`AddFile`](api/TreeOperationContext.md#m-addfile-13) · [`AddFolder`](api/TreeOperationContext.md#m-addfolder-12) · [`CancellationToken`](api/TreeOperationContext.md#m-cancellationtoken-7) · [`Checked`](api/TreeOperationContext.md#m-checked-10) · [`GetItem`](api/TreeOperationContext.md#m-getitem-14) · [`Items`](api/TreeOperationContext.md#m-items-11) · [`Key`](api/TreeOperationContext.md#m-key-4) · [`Name`](api/TreeOperationContext.md#m-name-5) · [`Node`](api/TreeOperationContext.md#m-node-3) · [`Path`](api/TreeOperationContext.md#m-path-6) · [`Progress`](api/TreeOperationContext.md#m-progress-8) · [`Tree`](api/TreeOperationContext.md#m-tree-2) · [`TreeOperationContext`](api/TreeOperationContext.md#m-treeoperationcontext-1) · [`TryGetItem`](api/TreeOperationContext.md#m-trygetitem-15) · [`Validate`](api/TreeOperationContext.md#m-validate-9)

### [`TreeRetryKind`](api/TreeRetryKind.md) · implementation

Identifies which failed operation a retry action must replay.

[`Close`](api/TreeRetryKind.md#m-close-5) · [`FirstOpen`](api/TreeRetryKind.md#m-firstopen-3) · [`Initialize`](api/TreeRetryKind.md#m-initialize-2) · [`More`](api/TreeRetryKind.md#m-more-6) · [`None`](api/TreeRetryKind.md#m-none-1) · [`Open`](api/TreeRetryKind.md#m-open-4) · [`Selection`](api/TreeRetryKind.md#m-selection-7)

## Letter U

### [`UI<T>`](api/UI-T.md) · public

Wraps a constructible native FrameworkElement as a leaf. Dynamic aliases connect dependency properties.

[`_bindings`](api/UI-T.md#m-bindings-1) · [`AddBinding`](api/UI-T.md#m-addbinding-5) · [`ApplyNative`](api/UI-T.md#m-applynative-8) · [`ConnectBindings`](api/UI-T.md#m-connectbindings-10) · [`CreateBinding`](api/UI-T.md#m-createbinding-6) · [`CreateClone`](api/UI-T.md#m-createclone-12) · [`Native`](api/UI-T.md#m-native-7) · [`RenderNative`](api/UI-T.md#m-rendernative-11) · [`ResolveDependencyProperty`](api/UI-T.md#m-resolvedependencyproperty-4) · [`ResolveMember`](api/UI-T.md#m-resolvemember-3) · [`TryGetMember`](api/UI-T.md#m-trygetmember-2) · [`UI`](api/UI-T.md#m-ui-9)

### [`UI<T>.Binding<TValue>`](api/UI-T-Binding-TValue.md) · implementation

Nested class used by `UI<T>`. Wraps a constructible native FrameworkElement as a leaf. Dynamic aliases connect dependency properties.

[`_initialized`](api/UI-T-Binding-TValue.md#m-initialized-3) · [`_member`](api/UI-T-Binding-TValue.md#m-member-1) · [`_property`](api/UI-T-Binding-TValue.md#m-property-2) · [`Binding`](api/UI-T-Binding-TValue.md#m-binding-6) · [`CloneTo`](api/UI-T-Binding-TValue.md#m-cloneto-10) · [`Connect`](api/UI-T-Binding-TValue.md#m-connect-9) · [`Initialize`](api/UI-T-Binding-TValue.md#m-initialize-7) · [`Name`](api/UI-T-Binding-TValue.md#m-name-4) · [`Property`](api/UI-T-Binding-TValue.md#m-property-5) · [`Reconcile`](api/UI-T-Binding-TValue.md#m-reconcile-8)

### [`UI<T>.IBinding`](api/UI-T-IBinding.md) · implementation

Nested interface used by `UI<T>`. Wraps a constructible native FrameworkElement as a leaf. Dynamic aliases connect dependency properties.

[`CloneTo`](api/UI-T-IBinding.md#m-cloneto-6) · [`Connect`](api/UI-T-IBinding.md#m-connect-5) · [`Initialize`](api/UI-T-IBinding.md#m-initialize-3) · [`Name`](api/UI-T-IBinding.md#m-name-1) · [`Property`](api/UI-T-IBinding.md#m-property-2) · [`Reconcile`](api/UI-T-IBinding.md#m-reconcile-4)

### [`UIApplication`](api/UIApplication.md) · public

Owns logical windows, their names and the activation policy. FirstWindow is the initial policy.

[`_activationPolicy`](api/UIApplication.md#m-activationpolicy-9) · [`_lifecycleBusy`](api/UIApplication.md#m-lifecyclebusy-3) · [`_name`](api/UIApplication.md#m-name-7) · [`_owningThread`](api/UIApplication.md#m-owningthread-2) · [`_stylesheet`](api/UIApplication.md#m-stylesheet-14) · [`_windows`](api/UIApplication.md#m-windows-1) · [`AcquireThreadAffinity`](api/UIApplication.md#m-acquirethreadaffinity-13) · [`Activate`](api/UIApplication.md#m-activate-28) · [`ActivateCore`](api/UIApplication.md#m-activatecore-29) · [`ActivationPolicy`](api/UIApplication.md#m-activationpolicy-10) · [`Add`](api/UIApplication.md#m-add-19) · [`Clear`](api/UIApplication.md#m-clear-23) · [`CloneCore`](api/UIApplication.md#m-clonecore-22) · [`Close`](api/UIApplication.md#m-close-30) · [`CloseCore`](api/UIApplication.md#m-closecore-31) · [`DeclaredStylesheet`](api/UIApplication.md#m-declaredstylesheet-15) · [`ExecuteLifecycle`](api/UIApplication.md#m-executelifecycle-5) · [`GetEnumerator`](api/UIApplication.md#m-getenumerator-32) · [`Name`](api/UIApplication.md#m-name-8) · [`Remove`](api/UIApplication.md#m-remove-20) · [`SetNamedWindow`](api/UIApplication.md#m-setnamedwindow-25) · [`SetStylesheet`](api/UIApplication.md#m-setstylesheet-16) · [`this[]`](api/UIApplication.md#m-this-24) · [`Transfer`](api/UIApplication.md#m-transfer-21) · [`TryGetMember`](api/UIApplication.md#m-trygetmember-26) · [`TrySetMember`](api/UIApplication.md#m-trysetmember-27) · [`UIApplication`](api/UIApplication.md#m-uiapplication-11) · [`ValidateName`](api/UIApplication.md#m-validatename-17) · [`ValidateOwnership`](api/UIApplication.md#m-validateownership-18) · [`VerifyAccess`](api/UIApplication.md#m-verifyaccess-12) · [`VerifyLifecycleIdle`](api/UIApplication.md#m-verifylifecycleidle-4) · [`Windows`](api/UIApplication.md#m-windows-6)

### [`UIButton`](api/UIButton.md) · public

Invokes an Action from a native Button. Change the label through Text.Value.

[`Configure`](api/UIButton.md#m-configure-4) · [`Connect`](api/UIButton.md#m-connect-5) · [`CreateClone`](api/UIButton.md#m-createclone-6) · [`OnClick`](api/UIButton.md#m-onclick-2) · [`Text`](api/UIButton.md#m-text-1) · [`UIButton`](api/UIButton.md#m-uibutton-3)

### [`UICollection`](api/UICollection.md) · public

Retains a source and presents the current solution through a private root.

[`_context`](api/UICollection.md#m-context-6) · [`_mutating`](api/UICollection.md#m-mutating-7) · [`_presentation`](api/UICollection.md#m-presentation-4) · [`_result`](api/UICollection.md#m-result-5) · [`_source`](api/UICollection.md#m-source-1) · [`_sourceType`](api/UICollection.md#m-sourcetype-2) · [`AcceptPresentation`](api/UICollection.md#m-acceptpresentation-16) · [`Clone`](api/UICollection.md#m-clone-25) · [`CloneSource`](api/UICollection.md#m-clonesource-24) · [`Configure`](api/UICollection.md#m-configure-22) · [`Create`](api/UICollection.md#m-create-21) · [`CreateClone`](api/UICollection.md#m-createclone-26) · [`ExecuteMutation`](api/UICollection.md#m-executemutation-12) · [`GetEnumerator`](api/UICollection.md#m-getenumerator-23) · [`MountPresentation`](api/UICollection.md#m-mountpresentation-19) · [`Mutate`](api/UICollection.md#m-mutate-15) · [`Parameters`](api/UICollection.md#m-parameters-3) · [`ReleasePresentation`](api/UICollection.md#m-releasepresentation-18) · [`ReleaseTemporaryPresentation`](api/UICollection.md#m-releasetemporarypresentation-17) · [`Resolve`](api/UICollection.md#m-resolve-13) · [`ResolveCore`](api/UICollection.md#m-resolvecore-14) · [`Solution`](api/UICollection.md#m-solution-9) · [`Source`](api/UICollection.md#m-source-8) · [`UICollection`](api/UICollection.md#m-uicollection-10) · [`UnmountPresentation`](api/UICollection.md#m-unmountpresentation-20) · [`VerifyMutation`](api/UICollection.md#m-verifymutation-11)

### [`UICollection1D<T>`](api/UICollection1D-T.md) · public

Fixed-length vector with write-through indexed replacement.

[`Clone`](api/UICollection1D-T.md#m-clone-5) · [`Count`](api/UICollection1D-T.md#m-count-1) · [`CreateClone`](api/UICollection1D-T.md#m-createclone-7) · [`GetEnumerator`](api/UICollection1D-T.md#m-getenumerator-4) · [`Native`](api/UICollection1D-T.md#m-native-6) · [`this[]`](api/UICollection1D-T.md#m-this-2) · [`UICollection1D`](api/UICollection1D-T.md#m-uicollection1d-3)

### [`UICollection2D<T>`](api/UICollection2D-T.md) · public

Rectangular two-axis array with typed cell access.

[`Clone`](api/UICollection2D-T.md#m-clone-7) · [`ColumnCount`](api/UICollection2D-T.md#m-columncount-3) · [`Count`](api/UICollection2D-T.md#m-count-1) · [`CreateClone`](api/UICollection2D-T.md#m-createclone-9) · [`GetEnumerator`](api/UICollection2D-T.md#m-getenumerator-6) · [`Native`](api/UICollection2D-T.md#m-native-8) · [`RowCount`](api/UICollection2D-T.md#m-rowcount-2) · [`this[]`](api/UICollection2D-T.md#m-this-4) · [`UICollection2D`](api/UICollection2D-T.md#m-uicollection2d-5)

### [`UICollection3D<T>`](api/UICollection3D-T.md) · public

Three-axis array wrapper with typed spatial indexing.

[`Clone`](api/UICollection3D-T.md#m-clone-8) · [`ColumnCount`](api/UICollection3D-T.md#m-columncount-3) · [`Count`](api/UICollection3D-T.md#m-count-1) · [`CreateClone`](api/UICollection3D-T.md#m-createclone-10) · [`DepthCount`](api/UICollection3D-T.md#m-depthcount-4) · [`GetEnumerator`](api/UICollection3D-T.md#m-getenumerator-7) · [`Native`](api/UICollection3D-T.md#m-native-9) · [`RowCount`](api/UICollection3D-T.md#m-rowcount-2) · [`this[]`](api/UICollection3D-T.md#m-this-5) · [`UICollection3D`](api/UICollection3D-T.md#m-uicollection3d-6)

### [`UICollection<TSource>`](api/UICollection-TSource.md) · public

Retains a source and presents the current solution through a private root.

[`Clone`](api/UICollection-TSource.md#m-clone-3) · [`Native`](api/UICollection-TSource.md#m-native-4) · [`Source`](api/UICollection-TSource.md#m-source-1) · [`UICollection`](api/UICollection-TSource.md#m-uicollection-2)

### [`UICollectionEnumerable<T>`](api/UICollectionEnumerable-T.md) · public

Enumerable-backed representation. Re-enumeration can have cost or side effects.

[`Clone`](api/UICollectionEnumerable-T.md#m-clone-3) · [`CreateClone`](api/UICollectionEnumerable-T.md#m-createclone-5) · [`GetEnumerator`](api/UICollectionEnumerable-T.md#m-getenumerator-2) · [`Native`](api/UICollectionEnumerable-T.md#m-native-4) · [`UICollectionEnumerable`](api/UICollectionEnumerable-T.md#m-uicollectionenumerable-1)

### [`UICollectionList<T>`](api/UICollectionList-T.md) · public

List wrapper exposing the mutation capabilities of its underlying list.

[`Add`](api/UICollectionList-T.md#m-add-5) · [`Clear`](api/UICollectionList-T.md#m-clear-9) · [`Clone`](api/UICollectionList-T.md#m-clone-13) · [`Contains`](api/UICollectionList-T.md#m-contains-10) · [`Count`](api/UICollectionList-T.md#m-count-1) · [`CreateClone`](api/UICollectionList-T.md#m-createclone-15) · [`GetEnumerator`](api/UICollectionList-T.md#m-getenumerator-12) · [`IndexOf`](api/UICollectionList-T.md#m-indexof-11) · [`Insert`](api/UICollectionList-T.md#m-insert-6) · [`IsReadOnly`](api/UICollectionList-T.md#m-isreadonly-2) · [`Native`](api/UICollectionList-T.md#m-native-14) · [`Remove`](api/UICollectionList-T.md#m-remove-7) · [`RemoveAt`](api/UICollectionList-T.md#m-removeat-8) · [`this[]`](api/UICollectionList-T.md#m-this-3) · [`UICollectionList`](api/UICollectionList-T.md#m-uicollectionlist-4)

### [`UICollectionReadOnlyList<T>`](api/UICollectionReadOnlyList-T.md) · public

Read-only indexed access to a list whose owner may still replace or mutate it.

[`Clone`](api/UICollectionReadOnlyList-T.md#m-clone-5) · [`Count`](api/UICollectionReadOnlyList-T.md#m-count-1) · [`CreateClone`](api/UICollectionReadOnlyList-T.md#m-createclone-7) · [`GetEnumerator`](api/UICollectionReadOnlyList-T.md#m-getenumerator-4) · [`Native`](api/UICollectionReadOnlyList-T.md#m-native-6) · [`this[]`](api/UICollectionReadOnlyList-T.md#m-this-2) · [`UICollectionReadOnlyList`](api/UICollectionReadOnlyList-T.md#m-uicollectionreadonlylist-3)

### [`UIComboBox<T>`](api/UIComboBox-T.md) · public

Single selection over a stable list, with custom formatting and commit handling.

[`_previous`](api/UIComboBox-T.md#m-previous-9) · [`CanEdit`](api/UIComboBox-T.md#m-canedit-3) · [`Configure`](api/UIComboBox-T.md#m-configure-12) · [`Connect`](api/UIComboBox-T.md#m-connect-13) · [`CreateClone`](api/UIComboBox-T.md#m-createclone-14) · [`HasSelection`](api/UIComboBox-T.md#m-hasselection-5) · [`ItemFormatter`](api/UIComboBox-T.md#m-itemformatter-7) · [`Items`](api/UIComboBox-T.md#m-items-1) · [`OnSelectionCommitted`](api/UIComboBox-T.md#m-onselectioncommitted-8) · [`PlaceholderText`](api/UIComboBox-T.md#m-placeholdertext-4) · [`Reconcile`](api/UIComboBox-T.md#m-reconcile-11) · [`SelectedIndex`](api/UIComboBox-T.md#m-selectedindex-2) · [`SelectedItem`](api/UIComboBox-T.md#m-selecteditem-6) · [`UIComboBox`](api/UIComboBox-T.md#m-uicombobox-10)

### [`UIContainer`](api/UIContainer.md) · public

Ordered logical parent with named slots, composition overloads and a participation constraint.

[`_constraint`](api/UIContainer.md#m-constraint-29) · [`Add`](api/UIContainer.md#m-add-4) · [`Children`](api/UIContainer.md#m-children-6) · [`Clear`](api/UIContainer.md#m-clear-8) · [`CloneCompositionTo`](api/UIContainer.md#m-clonecompositionto-25) · [`Compose`](api/UIContainer.md#m-compose-1) · [`Constraint`](api/UIContainer.md#m-constraint-30) · [`CreateClone`](api/UIContainer.md#m-createclone-24) · [`EvaluateConstraint`](api/UIContainer.md#m-evaluateconstraint-31) · [`Get`](api/UIContainer.md#m-get-11) · [`GetEnumerator`](api/UIContainer.md#m-getenumerator-9) · [`HandleChildClear`](api/UIContainer.md#m-handlechildclear-20) · [`HandleChildInsertion`](api/UIContainer.md#m-handlechildinsertion-17) · [`HandleChildMove`](api/UIContainer.md#m-handlechildmove-21) · [`HandleChildRemoval`](api/UIContainer.md#m-handlechildremoval-19) · [`HandleChildReplacement`](api/UIContainer.md#m-handlechildreplacement-18) · [`HandleNamedAssignment`](api/UIContainer.md#m-handlenamedassignment-16) · [`Insert`](api/UIContainer.md#m-insert-5) · [`ReconcileChildren`](api/UIContainer.md#m-reconcilechildren-22) · [`Remove`](api/UIContainer.md#m-remove-7) · [`SetNamed`](api/UIContainer.md#m-setnamed-2) · [`this[]`](api/UIContainer.md#m-this-10) · [`TryGetMember`](api/UIContainer.md#m-trygetmember-26) · [`TryInvokeMember`](api/UIContainer.md#m-tryinvokemember-28) · [`TrySetMember`](api/UIContainer.md#m-trysetmember-27) · [`TypedResult`](api/UIContainer.md#m-typedresult-3) · [`UIContainer`](api/UIContainer.md#m-uicontainer-12) · [`ValidateChild`](api/UIContainer.md#m-validatechild-13) · [`ValidateChildOwnership`](api/UIContainer.md#m-validatechildownership-23) · [`ValidateCompositionDestination`](api/UIContainer.md#m-validatecompositiondestination-15) · [`ValidateDirectChildMutation`](api/UIContainer.md#m-validatedirectchildmutation-14)

### [`UIElement`](api/UIElement.md) · public

Base logical identity with ownership, naming, properties, eligibility, bounds and rendering declarations.

[`_affinityLock`](api/UIElement.md#m-affinitylock-57) · [`_cloneContainsLayers`](api/UIElement.md#m-clonecontainslayers-79) · [`_cloneDepth`](api/UIElement.md#m-clonedepth-78) · [`_isDefiningBounds`](api/UIElement.md#m-isdefiningbounds-101) · [`_isEligible`](api/UIElement.md#m-iseligible-94) · [`_layers`](api/UIElement.md#m-layers-105) · [`_layoutBounds`](api/UIElement.md#m-layoutbounds-2) · [`_mountCount`](api/UIElement.md#m-mountcount-59) · [`_name`](api/UIElement.md#m-name-83) · [`_nativeConfigurations`](api/UIElement.md#m-nativeconfigurations-11) · [`_nativeRepresentations`](api/UIElement.md#m-nativerepresentations-51) · [`_naturalBoundsAvailable`](api/UIElement.md#m-naturalboundsavailable-99) · [`_naturalBoundsContext`](api/UIElement.md#m-naturalboundscontext-98) · [`_naturalBoundsScope`](api/UIElement.md#m-naturalboundsscope-100) · [`_ownedRoots`](api/UIElement.md#m-ownedroots-27) · [`_owningThread`](api/UIElement.md#m-owningthread-58) · [`_parent`](api/UIElement.md#m-parent-26) · [`_predicate`](api/UIElement.md#m-predicate-91) · [`_preparedStylesheet`](api/UIElement.md#m-preparedstylesheet-21) · [`_propertyNames`](api/UIElement.md#m-propertynames-87) · [`_rootMountCount`](api/UIElement.md#m-rootmountcount-60) · [`_stylesheet`](api/UIElement.md#m-stylesheet-15) · [`_tagCollection`](api/UIElement.md#m-tagcollection-6) · [`_tags`](api/UIElement.md#m-tags-5) · [`_templateScopes`](api/UIElement.md#m-templatescopes-19) · [`AcquireLayerSubroot`](api/UIElement.md#m-acquirelayersubroot-42) · [`AcquireRootMount`](api/UIElement.md#m-acquirerootmount-69) · [`AcquireSubroot`](api/UIElement.md#m-acquiresubroot-41) · [`AcquireSubrootCore`](api/UIElement.md#m-acquiresubrootcore-43) · [`AcquireThreadAffinity`](api/UIElement.md#m-acquirethreadaffinity-71) · [`AddNativeConfiguration`](api/UIElement.md#m-addnativeconfiguration-12) · [`AddTag`](api/UIElement.md#m-addtag-8) · [`AddTemplateConfiguration`](api/UIElement.md#m-addtemplateconfiguration-13) · [`AddTemplateScope`](api/UIElement.md#m-addtemplatescope-20) · [`Application`](api/UIElement.md#m-application-66) · [`ApplyNativeConfigurations`](api/UIElement.md#m-applynativeconfigurations-14) · [`ApplyTemplateScopes`](api/UIElement.md#m-applytemplatescopes-24) · [`AttachExistingLayerPresentation`](api/UIElement.md#m-attachexistinglayerpresentation-109) · [`AttachLayerPresentation`](api/UIElement.md#m-attachlayerpresentation-108) · [`Bounds`](api/UIElement.md#m-bounds-55) · [`CaptureTemplateScopes`](api/UIElement.md#m-capturetemplatescopes-25) · [`ClearTags`](api/UIElement.md#m-cleartags-10) · [`CloneCore`](api/UIElement.md#m-clonecore-80) · [`CopyDeclarationsTo`](api/UIElement.md#m-copydeclarationsto-82) · [`CreateClone`](api/UIElement.md#m-createclone-77) · [`DeclaredStylesheet`](api/UIElement.md#m-declaredstylesheet-16) · [`DefineBounds`](api/UIElement.md#m-definebounds-104) · [`EvaluateIfMounted`](api/UIElement.md#m-evaluateifmounted-68) · [`EvaluatePredicate`](api/UIElement.md#m-evaluatepredicate-93) · [`ExistingLayers`](api/UIElement.md#m-existinglayers-107) · [`ExplicitSolution`](api/UIElement.md#m-explicitsolution-4) · [`FindLoadedNative`](api/UIElement.md#m-findloadednative-56) · [`GetRoot`](api/UIElement.md#m-getroot-63) · [`InvalidateConditions`](api/UIElement.md#m-invalidateconditions-67) · [`IsEligible`](api/UIElement.md#m-iseligible-95) · [`IsMounted`](api/UIElement.md#m-ismounted-62) · [`IsRootMounted`](api/UIElement.md#m-isrootmounted-61) · [`LayerReservation`](api/UIElement.md#m-layerreservation-29) · [`Layers`](api/UIElement.md#m-layers-106) · [`LayoutBounds`](api/UIElement.md#m-layoutbounds-3) · [`LogicalParent`](api/UIElement.md#m-logicalparent-36) · [`MeasureContribution`](api/UIElement.md#m-measurecontribution-54) · [`MeasureNaturalBounds`](api/UIElement.md#m-measurenaturalbounds-103) · [`Name`](api/UIElement.md#m-name-84) · [`NaturalBounds`](api/UIElement.md#m-naturalbounds-102) · [`NotifyEligibilityChanged`](api/UIElement.md#m-notifyeligibilitychanged-97) · [`NotifyNameChanged`](api/UIElement.md#m-notifynamechanged-86) · [`NotifyPropertyChanged`](api/UIElement.md#m-notifypropertychanged-89) · [`OnPropertyChanged`](api/UIElement.md#m-onpropertychanged-90) · [`OnSubrootAcquisitionRelease`](api/UIElement.md#m-onsubrootacquisitionrelease-49) · [`OnSubrootDeferredDelete`](api/UIElement.md#m-onsubrootdeferreddelete-47) · [`OwnedRoots`](api/UIElement.md#m-ownedroots-28) · [`OwnershipParent`](api/UIElement.md#m-ownershipparent-33) · [`OwnershipVersion`](api/UIElement.md#m-ownershipversion-34) · [`OwningWindow`](api/UIElement.md#m-owningwindow-64) · [`Parent`](api/UIElement.md#m-parent-35) · [`Predicate`](api/UIElement.md#m-predicate-92) · [`PrepareStylesheet`](api/UIElement.md#m-preparestylesheet-22) · [`Property`](api/UIElement.md#m-property-88) · [`PropertyChanged`](api/UIElement.md#m-propertychanged-1) · [`ReconcileSubroot`](api/UIElement.md#m-reconcilesubroot-46) · [`RegisterNativeRepresentation`](api/UIElement.md#m-registernativerepresentation-52) · [`ReleaseLayerRoot`](api/UIElement.md#m-releaselayerroot-31) · [`ReleaseLayerSubroot`](api/UIElement.md#m-releaselayersubroot-110) · [`ReleaseRootMount`](api/UIElement.md#m-releaserootmount-70) · [`ReleaseStylesheet`](api/UIElement.md#m-releasestylesheet-23) · [`ReleaseSubroot`](api/UIElement.md#m-releasesubroot-44) · [`ReleaseThreadAffinity`](api/UIElement.md#m-releasethreadaffinity-72) · [`Remove`](api/UIElement.md#m-remove-75) · [`RemoveTag`](api/UIElement.md#m-removetag-9) · [`ReplaceSubroot`](api/UIElement.md#m-replacesubroot-45) · [`RequestSubrootAcquisitionRelease`](api/UIElement.md#m-requestsubrootacquisitionrelease-50) · [`RequestSubrootDeferredDelete`](api/UIElement.md#m-requestsubrootdeferreddelete-48) · [`ReserveLayerRoot`](api/UIElement.md#m-reservelayerroot-30) · [`ResolveStylesheet`](api/UIElement.md#m-resolvestylesheet-18) · [`RestoreOwnership`](api/UIElement.md#m-restoreownership-37) · [`SetEligibility`](api/UIElement.md#m-seteligibility-96) · [`SetNameSilently`](api/UIElement.md#m-setnamesilently-85) · [`SetStylesheet`](api/UIElement.md#m-setstylesheet-17) · [`SubrootOwner`](api/UIElement.md#m-subrootowner-32) · [`Tags`](api/UIElement.md#m-tags-7) · [`UIElement`](api/UIElement.md#m-uielement-76) · [`UnregisterNativeRepresentation`](api/UIElement.md#m-unregisternativerepresentation-53) · [`ValidateClone`](api/UIElement.md#m-validateclone-81) · [`ValidateIncomingRoot`](api/UIElement.md#m-validateincomingroot-39) · [`ValidateOutgoingRoot`](api/UIElement.md#m-validateoutgoingroot-40) · [`VerifyAccess`](api/UIElement.md#m-verifyaccess-74) · [`VerifyOwnershipMutation`](api/UIElement.md#m-verifyownershipmutation-38) · [`VerifySubtreeAccess`](api/UIElement.md#m-verifysubtreeaccess-73) · [`Window`](api/UIElement.md#m-window-65)

### [`UIElement.NativeConfiguration`](api/UIElement-NativeConfiguration.md) · implementation

Nested record used by `UIElement`. Base logical identity with ownership, naming, properties, eligibility, bounds and rendering declarations.

### [`UIElement.NativePresentation`](api/UIElement-NativePresentation.md) · implementation

Nested record used by `UIElement`. Base logical identity with ownership, naming, properties, eligibility, bounds and rendering declarations.

### [`UIElement.TagCollection`](api/UIElement-TagCollection.md) · implementation

Nested class used by `UIElement`. Base logical identity with ownership, naming, properties, eligibility, bounds and rendering declarations.

[`_owner`](api/UIElement-TagCollection.md#m-owner-1) · [`Count`](api/UIElement-TagCollection.md#m-count-3) · [`GetEnumerator`](api/UIElement-TagCollection.md#m-getenumerator-4) · [`TagCollection`](api/UIElement-TagCollection.md#m-tagcollection-2)

### [`UIElement.TemplateScopeConfiguration`](api/UIElement-TemplateScopeConfiguration.md) · implementation

Nested record used by `UIElement`. Base logical identity with ownership, naming, properties, eligibility, bounds and rendering declarations.

### [`UIElementCollection`](api/UIElementCollection.md) · public

Guards ownership and structural mutation and publishes committed changes.

[`_isApplyingReconciliation`](api/UIElementCollection.md#m-isapplyingreconciliation-10) · [`_isPublishing`](api/UIElementCollection.md#m-ispublishing-8) · [`_isReconciling`](api/UIElementCollection.md#m-isreconciling-9) · [`_owner`](api/UIElementCollection.md#m-owner-1) · [`ClearItems`](api/UIElementCollection.md#m-clearitems-20) · [`CollectionChanged`](api/UIElementCollection.md#m-collectionchanged-6) · [`InsertCommitted`](api/UIElementCollection.md#m-insertcommitted-17) · [`InsertItem`](api/UIElementCollection.md#m-insertitem-16) · [`MoveItem`](api/UIElementCollection.md#m-moveitem-21) · [`OnCollectionChanged`](api/UIElementCollection.md#m-oncollectionchanged-13) · [`OnPropertyChanged`](api/UIElementCollection.md#m-onpropertychanged-14) · [`PrevalidateComposition`](api/UIElementCollection.md#m-prevalidatecomposition-4) · [`PropertyChanged`](api/UIElementCollection.md#m-propertychanged-7) · [`PublishMutation`](api/UIElementCollection.md#m-publishmutation-15) · [`Reconcile`](api/UIElementCollection.md#m-reconcile-22) · [`ReconcileCore`](api/UIElementCollection.md#m-reconcilecore-23) · [`RemoveItem`](api/UIElementCollection.md#m-removeitem-19) · [`SetItem`](api/UIElementCollection.md#m-setitem-18) · [`SetNamedElement`](api/UIElementCollection.md#m-setnamedelement-5) · [`Transfer`](api/UIElementCollection.md#m-transfer-24) · [`UIElementCollection`](api/UIElementCollection.md#m-uielementcollection-2) · [`Validate`](api/UIElementCollection.md#m-validate-25) · [`ValidateName`](api/UIElementCollection.md#m-validatename-27) · [`ValidateOwnership`](api/UIElementCollection.md#m-validateownership-26) · [`VerifyNotApplyingReconciliation`](api/UIElementCollection.md#m-verifynotapplyingreconciliation-11) · [`VerifyNotPublishing`](api/UIElementCollection.md#m-verifynotpublishing-12) · [`VerifyStructuralAuthority`](api/UIElementCollection.md#m-verifystructuralauthority-3)

### [`UIError`](api/UIError.md) · public

An InfoBar presentation for an error title and message with optional dismissal.

[`_isClosable`](api/UIError.md#m-isclosable-5) · [`_message`](api/UIError.md#m-message-3) · [`_title`](api/UIError.md#m-title-1) · [`Configure`](api/UIError.md#m-configure-9) · [`Create`](api/UIError.md#m-create-8) · [`CreateClone`](api/UIError.md#m-createclone-10) · [`IsClosable`](api/UIError.md#m-isclosable-6) · [`Message`](api/UIError.md#m-message-4) · [`Title`](api/UIError.md#m-title-2) · [`UIError`](api/UIError.md#m-uierror-7)

### [`UIExpander`](api/UIExpander.md) · public

A header and collapsible stack of children with a logical expansion property.

[`Configure`](api/UIExpander.md#m-configure-5) · [`Connect`](api/UIExpander.md#m-connect-6) · [`CreateChildHost`](api/UIExpander.md#m-createchildhost-4) · [`CreateClone`](api/UIExpander.md#m-createclone-7) · [`Header`](api/UIExpander.md#m-header-1) · [`IsExpanded`](api/UIExpander.md#m-isexpanded-2) · [`UIExpander`](api/UIExpander.md#m-uiexpander-3)

### [`UIField`](api/UIField.md) · public

Owns a value, its editability and a replaceable private presentation. The typed form exposes T directly.

[`_canEdit`](api/UIField.md#m-canedit-6) · [`_context`](api/UIField.md#m-context-8) · [`_generation`](api/UIField.md#m-generation-10) · [`_prepared`](api/UIField.md#m-prepared-4) · [`_presentation`](api/UIField.md#m-presentation-7) · [`_rankThree`](api/UIField.md#m-rankthree-11) · [`_representedArray`](api/UIField.md#m-representedarray-12) · [`_synchronizers`](api/UIField.md#m-synchronizers-9) · [`_value`](api/UIField.md#m-value-5) · [`AcceptsValue`](api/UIField.md#m-acceptsvalue-18) · [`BuildRankThree`](api/UIField.md#m-buildrankthree-23) · [`CanEdit`](api/UIField.md#m-canedit-14) · [`Configure`](api/UIField.md#m-configure-26) · [`Create`](api/UIField.md#m-create-25) · [`CreateClone`](api/UIField.md#m-createclone-27) · [`Implementation`](api/UIField.md#m-implementation-3) · [`IsCollectionType`](api/UIField.md#m-iscollectiontype-17) · [`MountPresentation`](api/UIField.md#m-mountpresentation-24) · [`NotifyValueChanged`](api/UIField.md#m-notifyvaluechanged-19) · [`OnEdited`](api/UIField.md#m-onedited-15) · [`Parameters`](api/UIField.md#m-parameters-2) · [`Rebuild`](api/UIField.md#m-rebuild-22) · [`SetFromUI`](api/UIField.md#m-setfromui-20) · [`Synchronize`](api/UIField.md#m-synchronize-21) · [`UIField`](api/UIField.md#m-uifield-16) · [`Value`](api/UIField.md#m-value-13) · [`ValueType`](api/UIField.md#m-valuetype-1)

### [`UIField<T>`](api/UIField-T.md) · public

Owns a value, its editability and a replaceable private presentation. The typed form exposes T directly.

[`CreateClone`](api/UIField-T.md#m-createclone-3) · [`UIField`](api/UIField-T.md#m-uifield-2) · [`Value`](api/UIField-T.md#m-value-1)

### [`UIFlexGrid`](api/UIFlexGrid.md) · public

Rectangular occupancy with spans, competitive allocation, effective geometry and boundary rendering.

[`_allocationCache`](api/UIFlexGrid.md#m-allocationcache-16) · [`_composition`](api/UIFlexGrid.md#m-composition-34) · [`_effectiveGeometryCache`](api/UIFlexGrid.md#m-effectivegeometrycache-17) · [`_geometry`](api/UIFlexGrid.md#m-geometry-37) · [`_occupancy`](api/UIFlexGrid.md#m-occupancy-35) · [`_presentationGeometry`](api/UIFlexGrid.md#m-presentationgeometry-29) · [`_presentationGeometrySource`](api/UIFlexGrid.md#m-presentationgeometrysource-28) · [`_structure`](api/UIFlexGrid.md#m-structure-36) · [`Add`](api/UIFlexGrid.md#m-add-55) · [`AddRow`](api/UIFlexGrid.md#m-addrow-54) · [`AppearanceInvalidated`](api/UIFlexGrid.md#m-appearanceinvalidated-11) · [`CellBorderStyle`](api/UIFlexGrid.md#m-cellborderstyle-8) · [`Clear`](api/UIFlexGrid.md#m-clear-52) · [`ClearAllocationCache`](api/UIFlexGrid.md#m-clearallocationcache-19) · [`ClearPresentationGeometry`](api/UIFlexGrid.md#m-clearpresentationgeometry-33) · [`ColumnCount`](api/UIFlexGrid.md#m-columncount-40) · [`CopyAppearanceTo`](api/UIFlexGrid.md#m-copyappearanceto-14) · [`CreateAppendOccupancy`](api/UIFlexGrid.md#m-createappendoccupancy-56) · [`CreateClone`](api/UIFlexGrid.md#m-createclone-59) · [`CreateGeometryMap`](api/UIFlexGrid.md#m-creategeometrymap-47) · [`DefaultGeometry`](api/UIFlexGrid.md#m-defaultgeometry-38) · [`GeometryInvalidated`](api/UIFlexGrid.md#m-geometryinvalidated-18) · [`GetGeometry`](api/UIFlexGrid.md#m-getgeometry-43) · [`GetOccupancy`](api/UIFlexGrid.md#m-getoccupancy-42) · [`GridBoundsStyle`](api/UIFlexGrid.md#m-gridboundsstyle-6) · [`GridPerimeterStyle`](api/UIFlexGrid.md#m-gridperimeterstyle-7) · [`HasVisibleBoundaries`](api/UIFlexGrid.md#m-hasvisibleboundaries-13) · [`InternalGridStyle`](api/UIFlexGrid.md#m-internalgridstyle-9) · [`InvalidateAllocation`](api/UIFlexGrid.md#m-invalidateallocation-20) · [`InvalidateAppearance`](api/UIFlexGrid.md#m-invalidateappearance-12) · [`InvalidateEffectiveGeometry`](api/UIFlexGrid.md#m-invalidateeffectivegeometry-21) · [`Native`](api/UIFlexGrid.md#m-native-30) · [`NormalizeOccupancy`](api/UIFlexGrid.md#m-normalizeoccupancy-45) · [`OccupancyGridStyle`](api/UIFlexGrid.md#m-occupancygridstyle-10) · [`OnMemberGeometryChanged`](api/UIFlexGrid.md#m-onmembergeometrychanged-23) · [`OnSubrootAcquisitionRelease`](api/UIFlexGrid.md#m-onsubrootacquisitionrelease-61) · [`OnSubrootDeferredDelete`](api/UIFlexGrid.md#m-onsubrootdeferreddelete-60) · [`PublishGeometryCommit`](api/UIFlexGrid.md#m-publishgeometrycommit-24) · [`PublishOccupancyChanged`](api/UIFlexGrid.md#m-publishoccupancychanged-49) · [`ReconcileGeometrySubscriptions`](api/UIFlexGrid.md#m-reconcilegeometrysubscriptions-22) · [`Remove`](api/UIFlexGrid.md#m-remove-51) · [`RemoveRow`](api/UIFlexGrid.md#m-removerow-53) · [`RenderComponent`](api/UIFlexGrid.md#m-rendercomponent-31) · [`ResolveAllocation`](api/UIFlexGrid.md#m-resolveallocation-25) · [`ResolveBoundaryMembers`](api/UIFlexGrid.md#m-resolveboundarymembers-15) · [`ResolveGeometry`](api/UIFlexGrid.md#m-resolvegeometry-26) · [`ResolveGeometryCore`](api/UIFlexGrid.md#m-resolvegeometrycore-27) · [`ResolvePreferences`](api/UIFlexGrid.md#m-resolvepreferences-44) · [`ResolvePresentationGeometry`](api/UIFlexGrid.md#m-resolvepresentationgeometry-32) · [`RowCount`](api/UIFlexGrid.md#m-rowcount-39) · [`SetOccupancy`](api/UIFlexGrid.md#m-setoccupancy-48) · [`ShowCellBorders`](api/UIFlexGrid.md#m-showcellborders-3) · [`ShowGridBounds`](api/UIFlexGrid.md#m-showgridbounds-1) · [`ShowGridPerimeter`](api/UIFlexGrid.md#m-showgridperimeter-2) · [`ShowInternalGrid`](api/UIFlexGrid.md#m-showinternalgrid-4) · [`ShowOccupancyGrid`](api/UIFlexGrid.md#m-showoccupancygrid-5) · [`this[]`](api/UIFlexGrid.md#m-this-50) · [`TryGetMember`](api/UIFlexGrid.md#m-trygetmember-57) · [`TrySetMember`](api/UIFlexGrid.md#m-trysetmember-58) · [`UIFlexGrid`](api/UIFlexGrid.md#m-uiflexgrid-41) · [`ValidateOccupancy`](api/UIFlexGrid.md#m-validateoccupancy-46)

### [`UIFlexGrid.AllocationCache`](api/UIFlexGrid-AllocationCache.md) · implementation

Nested record used by `UIFlexGrid`. Rectangular occupancy with spans, competitive allocation, effective geometry and boundary rendering.

### [`UIFlexGrid.EffectiveGeometryCache`](api/UIFlexGrid-EffectiveGeometryCache.md) · implementation

Nested record used by `UIFlexGrid`. Rectangular occupancy with spans, competitive allocation, effective geometry and boundary rendering.

### [`UIFlexGrid.GridComposition`](api/UIFlexGrid-GridComposition.md) · implementation

Nested class used by `UIFlexGrid`. Rectangular occupancy with spans, competitive allocation, effective geometry and boundary rendering.

[`_owner`](api/UIFlexGrid-GridComposition.md#m-owner-1) · [`GridComposition`](api/UIFlexGrid-GridComposition.md#m-gridcomposition-2) · [`RenderComponent`](api/UIFlexGrid-GridComposition.md#m-rendercomponent-3)

### [`UIFoldout`](api/UIFoldout.md) · public

Button controlling an anchored layer with reversible progress and dismissal settings.

[`_clockWrite`](api/UIFoldout.md#m-clockwrite-12) · [`_connected`](api/UIFoldout.md#m-connected-13) · [`_lastTick`](api/UIFoldout.md#m-lasttick-15) · [`_resumeOnMount`](api/UIFoldout.md#m-resumeonmount-14) · [`_running`](api/UIFoldout.md#m-running-11) · [`Animation`](api/UIFoldout.md#m-animation-3) · [`AnimationDuration`](api/UIFoldout.md#m-animationduration-4) · [`AnimationEasing`](api/UIFoldout.md#m-animationeasing-5) · [`AnimationProgress`](api/UIFoldout.md#m-animationprogress-6) · [`Close`](api/UIFoldout.md#m-close-24) · [`Configure`](api/UIFoldout.md#m-configure-27) · [`Connect`](api/UIFoldout.md#m-connect-28) · [`Content`](api/UIFoldout.md#m-content-17) · [`CreateClone`](api/UIFoldout.md#m-createclone-30) · [`DismissOnEscape`](api/UIFoldout.md#m-dismissonescape-9) · [`DismissOnOutsideClick`](api/UIFoldout.md#m-dismissonoutsideclick-8) · [`FoldoutAnchor`](api/UIFoldout.md#m-foldoutanchor-18) · [`FoldoutBounds`](api/UIFoldout.md#m-foldoutbounds-19) · [`FoldoutDirection`](api/UIFoldout.md#m-foldoutdirection-7) · [`IsOpen`](api/UIFoldout.md#m-isopen-2) · [`OnClick`](api/UIFoldout.md#m-onclick-10) · [`Open`](api/UIFoldout.md#m-open-23) · [`PanelLayer`](api/UIFoldout.md#m-panellayer-16) · [`Present`](api/UIFoldout.md#m-present-29) · [`ProgressChanged`](api/UIFoldout.md#m-progresschanged-21) · [`SetProgress`](api/UIFoldout.md#m-setprogress-22) · [`Start`](api/UIFoldout.md#m-start-25) · [`Text`](api/UIFoldout.md#m-text-1) · [`Tick`](api/UIFoldout.md#m-tick-26) · [`UIFoldout`](api/UIFoldout.md#m-uifoldout-20)

### [`UIGrid`](api/UIGrid.md) · public

An ordinary rectangular grid with a distinct logical child for each coordinate.

[`_coordinates`](api/UIGrid.md#m-coordinates-2) · [`_elements`](api/UIGrid.md#m-elements-1) · [`CloneCompositionTo`](api/UIGrid.md#m-clonecompositionto-19) · [`ColumnCount`](api/UIGrid.md#m-columncount-6) · [`CompositionChanged`](api/UIGrid.md#m-compositionchanged-3) · [`ConfigureOwnerNative`](api/UIGrid.md#m-configureownernative-4) · [`CreateClone`](api/UIGrid.md#m-createclone-18) · [`GetElements`](api/UIGrid.md#m-getelements-8) · [`HandleChildClear`](api/UIGrid.md#m-handlechildclear-15) · [`HandleChildRemoval`](api/UIGrid.md#m-handlechildremoval-14) · [`HandleChildReplacement`](api/UIGrid.md#m-handlechildreplacement-13) · [`HandleNamedAssignment`](api/UIGrid.md#m-handlenamedassignment-16) · [`Native`](api/UIGrid.md#m-native-20) · [`PublishCompositionChanged`](api/UIGrid.md#m-publishcompositionchanged-17) · [`RefreshDefinitions`](api/UIGrid.md#m-refreshdefinitions-22) · [`RenderComponent`](api/UIGrid.md#m-rendercomponent-21) · [`RowCount`](api/UIGrid.md#m-rowcount-5) · [`SetElements`](api/UIGrid.md#m-setelements-9) · [`this[]`](api/UIGrid.md#m-this-10) · [`UIGrid`](api/UIGrid.md#m-uigrid-7) · [`ValidateCompositionDestination`](api/UIGrid.md#m-validatecompositiondestination-11) · [`ValidateDirectChildMutation`](api/UIGrid.md#m-validatedirectchildmutation-12)

### [`UIGrid.NativeGridHost`](api/UIGrid-NativeGridHost.md) · implementation

Nested class used by `UIGrid`. An ordinary rectangular grid with a distinct logical child for each coordinate.

[`_children`](api/UIGrid-NativeGridHost.md#m-children-3) · [`_grid`](api/UIGrid-NativeGridHost.md#m-grid-2) · [`_owner`](api/UIGrid-NativeGridHost.md#m-owner-1) · [`Insert`](api/UIGrid-NativeGridHost.md#m-insert-8) · [`NativeGridHost`](api/UIGrid-NativeGridHost.md#m-nativegridhost-4) · [`Place`](api/UIGrid-NativeGridHost.md#m-place-6) · [`Refresh`](api/UIGrid-NativeGridHost.md#m-refresh-7) · [`RefreshDefinitions`](api/UIGrid-NativeGridHost.md#m-refreshdefinitions-5) · [`Remove`](api/UIGrid-NativeGridHost.md#m-remove-9)

### [`UIGrid3D`](api/UIGrid3D.md) · public

Independent ordinary grids arranged by depth with local interactive presentation.

[`_elements`](api/UIGrid3D.md#m-elements-7) · [`_presentation`](api/UIGrid3D.md#m-presentation-10) · [`_reconciling`](api/UIGrid3D.md#m-reconciling-9) · [`_restoreFromClone`](api/UIGrid3D.md#m-restorefromclone-8) · [`ColumnCount`](api/UIGrid3D.md#m-columncount-21) · [`ConfigureNativeRepresentation`](api/UIGrid3D.md#m-configurenativerepresentation-29) · [`Connect`](api/UIGrid3D.md#m-connect-30) · [`CreateClone`](api/UIGrid3D.md#m-createclone-33) · [`DepthCount`](api/UIGrid3D.md#m-depthcount-22) · [`DepthIndicatorTag`](api/UIGrid3D.md#m-depthindicatortag-6) · [`DepthOffset`](api/UIGrid3D.md#m-depthoffset-14) · [`DepthPosition`](api/UIGrid3D.md#m-depthposition-15) · [`DepthSliderTag`](api/UIGrid3D.md#m-depthslidertag-5) · [`GetElements`](api/UIGrid3D.md#m-getelements-23) · [`HeaderTag`](api/UIGrid3D.md#m-headertag-2) · [`OnSubrootAcquisitionRelease`](api/UIGrid3D.md#m-onsubrootacquisitionrelease-27) · [`OnSubrootDeferredDelete`](api/UIGrid3D.md#m-onsubrootdeferreddelete-28) · [`PanelTag`](api/UIGrid3D.md#m-paneltag-1) · [`Planes`](api/UIGrid3D.md#m-planes-18) · [`RefreshPresentation`](api/UIGrid3D.md#m-refreshpresentation-31) · [`RenderLayerContent`](api/UIGrid3D.md#m-renderlayercontent-12) · [`RenderLayerContentTag`](api/UIGrid3D.md#m-renderlayercontenttag-4) · [`RenderLayers`](api/UIGrid3D.md#m-renderlayers-11) · [`RenderLayersTag`](api/UIGrid3D.md#m-renderlayerstag-3) · [`RestoreClone`](api/UIGrid3D.md#m-restoreclone-19) · [`RetainNativeContent`](api/UIGrid3D.md#m-retainnativecontent-13) · [`RowCount`](api/UIGrid3D.md#m-rowcount-20) · [`SetElements`](api/UIGrid3D.md#m-setelements-26) · [`Shadows`](api/UIGrid3D.md#m-shadows-16) · [`Slice`](api/UIGrid3D.md#m-slice-25) · [`this[]`](api/UIGrid3D.md#m-this-24) · [`UIGrid3D`](api/UIGrid3D.md#m-uigrid3d-17) · [`UpdatePresentation`](api/UIGrid3D.md#m-updatepresentation-32)

### [`UIGrid3D.LocalPresentation`](api/UIGrid3D-LocalPresentation.md) · implementation

Nested class used by `UIGrid3D`. Independent ordinary grids arranged by depth with local interactive presentation.

[`_body`](api/UIGrid3D-LocalPresentation.md#m-body-6) · [`_contentPlanes`](api/UIGrid3D-LocalPresentation.md#m-contentplanes-11) · [`_context`](api/UIGrid3D-LocalPresentation.md#m-context-2) · [`_defaultPanelBackground`](api/UIGrid3D-LocalPresentation.md#m-defaultpanelbackground-5) · [`_depth`](api/UIGrid3D-LocalPresentation.md#m-depth-9) · [`_disposed`](api/UIGrid3D-LocalPresentation.md#m-disposed-14) · [`_indicator`](api/UIGrid3D-LocalPresentation.md#m-indicator-10) · [`_owner`](api/UIGrid3D-LocalPresentation.md#m-owner-1) · [`_panelStyle`](api/UIGrid3D-LocalPresentation.md#m-panelstyle-4) · [`_probeLayer`](api/UIGrid3D-LocalPresentation.md#m-probelayer-15) · [`_renderContent`](api/UIGrid3D-LocalPresentation.md#m-rendercontent-8) · [`_renderLayers`](api/UIGrid3D-LocalPresentation.md#m-renderlayers-7) · [`_shellPlanes`](api/UIGrid3D-LocalPresentation.md#m-shellplanes-12) · [`_syncing`](api/UIGrid3D-LocalPresentation.md#m-syncing-13) · [`_templates`](api/UIGrid3D-LocalPresentation.md#m-templates-3) · [`ContentChanged`](api/UIGrid3D-LocalPresentation.md#m-contentchanged-20) · [`Create`](api/UIGrid3D-LocalPresentation.md#m-create-25) · [`CreateDefaultPanelBackground`](api/UIGrid3D-LocalPresentation.md#m-createdefaultpanelbackground-18) · [`DepthChanged`](api/UIGrid3D-LocalPresentation.md#m-depthchanged-21) · [`Dispose`](api/UIGrid3D-LocalPresentation.md#m-dispose-29) · [`DisposeConfigurations`](api/UIGrid3D-LocalPresentation.md#m-disposeconfigurations-26) · [`GetPlane`](api/UIGrid3D-LocalPresentation.md#m-getplane-24) · [`InvalidateBaseline`](api/UIGrid3D-LocalPresentation.md#m-invalidatebaseline-22) · [`LayersChanged`](api/UIGrid3D-LocalPresentation.md#m-layerschanged-19) · [`LocalPresentation`](api/UIGrid3D-LocalPresentation.md#m-localpresentation-16) · [`Release`](api/UIGrid3D-LocalPresentation.md#m-release-27) · [`ReleasePlane`](api/UIGrid3D-LocalPresentation.md#m-releaseplane-28) · [`StylePanel`](api/UIGrid3D-LocalPresentation.md#m-stylepanel-17) · [`Update`](api/UIGrid3D-LocalPresentation.md#m-update-23)

### [`UIGrid3D.Plane`](api/UIGrid3D-Plane.md) · implementation

Nested class used by `UIGrid3D`. Independent ordinary grids arranged by depth with local interactive presentation.

[`_lastSize`](api/UIGrid3D-Plane.md#m-lastsize-2) · [`_rectangleClip`](api/UIGrid3D-Plane.md#m-rectangleclip-1) · [`Cleanups`](api/UIGrid3D-Plane.md#m-cleanups-8) · [`Clip`](api/UIGrid3D-Plane.md#m-clip-3) · [`Dispose`](api/UIGrid3D-Plane.md#m-dispose-14) · [`First`](api/UIGrid3D-Plane.md#m-first-9) · [`HasContent`](api/UIGrid3D-Plane.md#m-hascontent-7) · [`Native`](api/UIGrid3D-Plane.md#m-native-5) · [`Plane`](api/UIGrid3D-Plane.md#m-plane-12) · [`ReleaseClip`](api/UIGrid3D-Plane.md#m-releaseclip-4) · [`SetInteraction`](api/UIGrid3D-Plane.md#m-setinteraction-13) · [`Surface`](api/UIGrid3D-Plane.md#m-surface-6) · [`X`](api/UIGrid3D-Plane.md#m-x-10) · [`Y`](api/UIGrid3D-Plane.md#m-y-11)

### [`UIGrid3D.PlaneHost`](api/UIGrid3D-PlaneHost.md) · implementation

Nested class used by `UIGrid3D`. Independent ordinary grids arranged by depth with local interactive presentation.

[`_firstDesired`](api/UIGrid3D-PlaneHost.md#m-firstdesired-2) · [`_ordered`](api/UIGrid3D-PlaneHost.md#m-ordered-1) · [`_probe`](api/UIGrid3D-PlaneHost.md#m-probe-3) · [`_probeMeasured`](api/UIGrid3D-PlaneHost.md#m-probemeasured-4) · [`ArrangeOverride`](api/UIGrid3D-PlaneHost.md#m-arrangeoverride-11) · [`HasBaseline`](api/UIGrid3D-PlaneHost.md#m-hasbaseline-5) · [`InvalidateBaseline`](api/UIGrid3D-PlaneHost.md#m-invalidatebaseline-7) · [`MeasureOverride`](api/UIGrid3D-PlaneHost.md#m-measureoverride-10) · [`Remove`](api/UIGrid3D-PlaneHost.md#m-remove-8) · [`SetPlanes`](api/UIGrid3D-PlaneHost.md#m-setplanes-9) · [`SetProbe`](api/UIGrid3D-PlaneHost.md#m-setprobe-6)

### [`UIGridAllocatedBounds`](api/UIGridAllocatedBounds.md) · implementation

Allocated rectangle for a participant before effective geometry.

[`Height`](api/UIGridAllocatedBounds.md#m-height-2) · [`Width`](api/UIGridAllocatedBounds.md#m-width-1)

### [`UIGridAllocationInput`](api/UIGridAllocationInput.md) · implementation

Structural and numerical inputs to competitive grid sizing.

### [`UIGridAllocationOutcome`](api/UIGridAllocationOutcome.md) · implementation

Solver completion status for the allocation pass.

[`Completed`](api/UIGridAllocationOutcome.md#m-completed-1) · [`NumericallyLimited`](api/UIGridAllocationOutcome.md#m-numericallylimited-3) · [`SearchBudgetExhausted`](api/UIGridAllocationOutcome.md#m-searchbudgetexhausted-2)

### [`UIGridAllocationResult`](api/UIGridAllocationResult.md) · implementation

Carries allocation output and status into later geometry work.

[`Bounds`](api/UIGridAllocationResult.md#m-bounds-1) · [`Outcome`](api/UIGridAllocationResult.md#m-outcome-2) · [`UIGridAllocationResult`](api/UIGridAllocationResult.md#m-uigridallocationresult-3)

### [`UIGridAllocationSolver`](api/UIGridAllocationSolver.md) · implementation

Coordinates competition, progression, reconciliation, redistribution and finalization.

[`BuildAxis`](api/UIGridAllocationSolver.md#m-buildaxis-2) · [`CompareScore`](api/UIGridAllocationSolver.md#m-comparescore-8) · [`DiagonalPairs`](api/UIGridAllocationSolver.md#m-diagonalpairs-3) · [`EvaluateCandidate`](api/UIGridAllocationSolver.md#m-evaluatecandidate-7) · [`GrowthTolerance`](api/UIGridAllocationSolver.md#m-growthtolerance-16) · [`MaxBisectionIterations`](api/UIGridAllocationSolver.md#m-maxbisectioniterations-18) · [`MaxCandidateEvaluations`](api/UIGridAllocationSolver.md#m-maxcandidateevaluations-19) · [`Progress`](api/UIGridAllocationSolver.md#m-progress-12) · [`Reconcile`](api/UIGridAllocationSolver.md#m-reconcile-13) · [`ReconcileCrossAxis`](api/UIGridAllocationSolver.md#m-reconcilecrossaxis-9) · [`ReconstructCandidate`](api/UIGridAllocationSolver.md#m-reconstructcandidate-4) · [`Redistribute`](api/UIGridAllocationSolver.md#m-redistribute-14) · [`SatisfactionTolerance`](api/UIGridAllocationSolver.md#m-satisfactiontolerance-17) · [`SaturationTolerance`](api/UIGridAllocationSolver.md#m-saturationtolerance-15) · [`Solve`](api/UIGridAllocationSolver.md#m-solve-10) · [`ValidateFinal`](api/UIGridAllocationSolver.md#m-validatefinal-11) · [`ValidateInput`](api/UIGridAllocationSolver.md#m-validateinput-1) · [`XSeparated`](api/UIGridAllocationSolver.md#m-xseparated-5) · [`YSeparated`](api/UIGridAllocationSolver.md#m-yseparated-6)

### [`UIGridAllocationSolver.AxisInput`](api/UIGridAllocationSolver-AxisInput.md) · implementation

Nested record used by `UIGridAllocationSolver`. Coordinates competition, progression, reconciliation, redistribution and finalization.

### [`UIGridAllocationSolver.Candidate`](api/UIGridAllocationSolver-Candidate.md) · implementation

Nested record used by `UIGridAllocationSolver`. Coordinates competition, progression, reconciliation, redistribution and finalization.

### [`UIGridAllocationSolver.CrossAxisResult`](api/UIGridAllocationSolver-CrossAxisResult.md) · implementation

Nested record used by `UIGridAllocationSolver`. Coordinates competition, progression, reconciliation, redistribution and finalization.

### [`UIGridAllocationSolver.ProgressionResult`](api/UIGridAllocationSolver-ProgressionResult.md) · implementation

Nested record used by `UIGridAllocationSolver`. Coordinates competition, progression, reconciliation, redistribution and finalization.

### [`UIGridAllocationSolver.Separation`](api/UIGridAllocationSolver-Separation.md) · implementation

Nested record used by `UIGridAllocationSolver`. Coordinates competition, progression, reconciliation, redistribution and finalization.

### [`UIGridBoundaryStyle`](api/UIGridBoundaryStyle.md) · public

Independent brush, thickness, corner radius and stroke properties for one boundary overlay.

[`Brush`](api/UIGridBoundaryStyle.md#m-brush-1) · [`CopyFrom`](api/UIGridBoundaryStyle.md#m-copyfrom-6) · [`CornerRadius`](api/UIGridBoundaryStyle.md#m-cornerradius-3) · [`IsNonNegative`](api/UIGridBoundaryStyle.md#m-isnonnegative-7) · [`StrokePattern`](api/UIGridBoundaryStyle.md#m-strokepattern-4) · [`Thickness`](api/UIGridBoundaryStyle.md#m-thickness-2) · [`UIGridBoundaryStyle`](api/UIGridBoundaryStyle.md#m-uigridboundarystyle-5)

### [`UIGridEffectiveGeometry`](api/UIGridEffectiveGeometry.md) · implementation

Applies effective placement, coverage, released space and expansion rules after allocation.

[`AddRegion`](api/UIGridEffectiveGeometry.md#m-addregion-24) · [`AxisEnd`](api/UIGridEffectiveGeometry.md#m-axisend-2) · [`AxisStart`](api/UIGridEffectiveGeometry.md#m-axisstart-1) · [`CollectRelinquishedRegions`](api/UIGridEffectiveGeometry.md#m-collectrelinquishedregions-23) · [`CollisionTime`](api/UIGridEffectiveGeometry.md#m-collisiontime-13) · [`Contains`](api/UIGridEffectiveGeometry.md#m-contains-7) · [`CrossEnd`](api/UIGridEffectiveGeometry.md#m-crossend-4) · [`CrossStart`](api/UIGridEffectiveGeometry.md#m-crossstart-3) · [`ExpandAxis`](api/UIGridEffectiveGeometry.md#m-expandaxis-12) · [`FindExpansionLimit`](api/UIGridEffectiveGeometry.md#m-findexpansionlimit-10) · [`HasArea`](api/UIGridEffectiveGeometry.md#m-hasarea-28) · [`HasCrossCoverage`](api/UIGridEffectiveGeometry.md#m-hascrosscoverage-9) · [`Interpolate`](api/UIGridEffectiveGeometry.md#m-interpolate-27) · [`IntervalsOverlap`](api/UIGridEffectiveGeometry.md#m-intervalsoverlap-5) · [`IsCovered`](api/UIGridEffectiveGeometry.md#m-iscovered-11) · [`IsExpansionValid`](api/UIGridEffectiveGeometry.md#m-isexpansionvalid-14) · [`IsValidBounds`](api/UIGridEffectiveGeometry.md#m-isvalidbounds-19) · [`Overlaps`](api/UIGridEffectiveGeometry.md#m-overlaps-6) · [`ProgressExpansion`](api/UIGridEffectiveGeometry.md#m-progressexpansion-15) · [`ReclaimAxis`](api/UIGridEffectiveGeometry.md#m-reclaimaxis-18) · [`Resolve`](api/UIGridEffectiveGeometry.md#m-resolve-17) · [`RestoreExpansion`](api/UIGridEffectiveGeometry.md#m-restoreexpansion-16) · [`Transform`](api/UIGridEffectiveGeometry.md#m-transform-25) · [`TransformAxis`](api/UIGridEffectiveGeometry.md#m-transformaxis-26) · [`ValidateAllocations`](api/UIGridEffectiveGeometry.md#m-validateallocations-20) · [`ValidateEffective`](api/UIGridEffectiveGeometry.md#m-validateeffective-21) · [`ValidateReclaimedSpace`](api/UIGridEffectiveGeometry.md#m-validatereclaimedspace-22) · [`WithAxis`](api/UIGridEffectiveGeometry.md#m-withaxis-8)

### [`UIGridEffectiveGeometry.ExpansionCollision`](api/UIGridEffectiveGeometry-ExpansionCollision.md) · implementation

Nested record used by `UIGridEffectiveGeometry`. Applies effective placement, coverage, released space and expansion rules after allocation.

### [`UIGridEffectiveGeometry.ExpansionEdge`](api/UIGridEffectiveGeometry-ExpansionEdge.md) · implementation

Nested class used by `UIGridEffectiveGeometry`. Applies effective placement, coverage, released space and expansion rules after allocation.

[`Active`](api/UIGridEffectiveGeometry-ExpansionEdge.md#m-active-4) · [`Advance`](api/UIGridEffectiveGeometry-ExpansionEdge.md#m-advance-7) · [`ExpansionEdge`](api/UIGridEffectiveGeometry-ExpansionEdge.md#m-expansionedge-5) · [`Limit`](api/UIGridEffectiveGeometry-ExpansionEdge.md#m-limit-2) · [`Position`](api/UIGridEffectiveGeometry-ExpansionEdge.md#m-position-1) · [`Positive`](api/UIGridEffectiveGeometry-ExpansionEdge.md#m-positive-3) · [`Remaining`](api/UIGridEffectiveGeometry-ExpansionEdge.md#m-remaining-6)

### [`UIGridMemberGeometry`](api/UIGridMemberGeometry.md) · public

Nullable horizontal and vertical overrides for one participant's geometry.

[`_extentX`](api/UIGridMemberGeometry.md#m-extentx-5) · [`_extentY`](api/UIGridMemberGeometry.md#m-extenty-6) · [`_greedyX`](api/UIGridMemberGeometry.md#m-greedyx-9) · [`_greedyY`](api/UIGridMemberGeometry.md#m-greedyy-10) · [`_isDetached`](api/UIGridMemberGeometry.md#m-isdetached-2) · [`_offsetX`](api/UIGridMemberGeometry.md#m-offsetx-7) · [`_offsetY`](api/UIGridMemberGeometry.md#m-offsety-8) · [`_owner`](api/UIGridMemberGeometry.md#m-owner-1) · [`_weightX`](api/UIGridMemberGeometry.md#m-weightx-3) · [`_weightY`](api/UIGridMemberGeometry.md#m-weighty-4) · [`CopyFrom`](api/UIGridMemberGeometry.md#m-copyfrom-22) · [`Detach`](api/UIGridMemberGeometry.md#m-detach-21) · [`ExtentX`](api/UIGridMemberGeometry.md#m-extentx-13) · [`ExtentY`](api/UIGridMemberGeometry.md#m-extenty-14) · [`GreedyX`](api/UIGridMemberGeometry.md#m-greedyx-17) · [`GreedyY`](api/UIGridMemberGeometry.md#m-greedyy-18) · [`IsFinite`](api/UIGridMemberGeometry.md#m-isfinite-23) · [`IsNonNegative`](api/UIGridMemberGeometry.md#m-isnonnegative-24) · [`OffsetX`](api/UIGridMemberGeometry.md#m-offsetx-15) · [`OffsetY`](api/UIGridMemberGeometry.md#m-offsety-16) · [`SetValue`](api/UIGridMemberGeometry.md#m-setvalue-20) · [`UIGridMemberGeometry`](api/UIGridMemberGeometry.md#m-uigridmembergeometry-19) · [`WeightX`](api/UIGridMemberGeometry.md#m-weightx-11) · [`WeightY`](api/UIGridMemberGeometry.md#m-weighty-12)

### [`UIGridMemberPreferences`](api/UIGridMemberPreferences.md) · implementation

Resolved per-member preferences used as layout input.

### [`UIGridMemberStructure`](api/UIGridMemberStructure.md) · implementation

Structural occupancy data for a distinct grid participant.

[`ColumnEnd`](api/UIGridMemberStructure.md#m-columnend-2) · [`RowEnd`](api/UIGridMemberStructure.md#m-rowend-1)

### [`UIGridPrecedenceGraph`](api/UIGridPrecedenceGraph.md) · implementation

Tracks ordering constraints used by allocation.

[`_edges`](api/UIGridPrecedenceGraph.md#m-edges-5) · [`_order`](api/UIGridPrecedenceGraph.md#m-order-1) · [`_predecessors`](api/UIGridPrecedenceGraph.md#m-predecessors-3) · [`_rank`](api/UIGridPrecedenceGraph.md#m-rank-2) · [`_successors`](api/UIGridPrecedenceGraph.md#m-successors-4) · [`Backward`](api/UIGridPrecedenceGraph.md#m-backward-11) · [`Count`](api/UIGridPrecedenceGraph.md#m-count-6) · [`Forward`](api/UIGridPrecedenceGraph.md#m-forward-10) · [`Implies`](api/UIGridPrecedenceGraph.md#m-implies-9) · [`SatisfiesEdges`](api/UIGridPrecedenceGraph.md#m-satisfiesedges-12) · [`UIGridPrecedenceGraph`](api/UIGridPrecedenceGraph.md#m-uigridprecedencegraph-7) · [`WithEdges`](api/UIGridPrecedenceGraph.md#m-withedges-8)

### [`UIGridRelinquishedRegion`](api/UIGridRelinquishedRegion.md) · implementation

Space released during effective geometry processing.

### [`UIGridStrokePattern`](api/UIGridStrokePattern.md) · public

Line pattern used for grid boundaries.

[`Dashed`](api/UIGridStrokePattern.md#m-dashed-2) · [`Solid`](api/UIGridStrokePattern.md#m-solid-1)

### [`UIImage`](api/UIImage.md) · public

Projects an ImageSource with stretch, diagnostics and decode callbacks.

[`Configure`](api/UIImage.md#m-configure-10) · [`CreateClone`](api/UIImage.md#m-createclone-17) · [`CreateErrorIcon`](api/UIImage.md#m-createerroricon-16) · [`ErrorBounds`](api/UIImage.md#m-errorbounds-15) · [`ErrorHeight`](api/UIImage.md#m-errorheight-13) · [`ErrorLayer`](api/UIImage.md#m-errorlayer-5) · [`ErrorLayerKey`](api/UIImage.md#m-errorlayerkey-4) · [`ErrorOffset`](api/UIImage.md#m-erroroffset-11) · [`ErrorWidth`](api/UIImage.md#m-errorwidth-12) · [`GetDecodedPixelSize`](api/UIImage.md#m-getdecodedpixelsize-9) · [`NativeRectangle`](api/UIImage.md#m-nativerectangle-14) · [`OnFailed`](api/UIImage.md#m-onfailed-7) · [`OnOpened`](api/UIImage.md#m-onopened-6) · [`ShowError`](api/UIImage.md#m-showerror-3) · [`Source`](api/UIImage.md#m-source-1) · [`Stretch`](api/UIImage.md#m-stretch-2) · [`UIImage`](api/UIImage.md#m-uiimage-8)

### [`UIImage.ImageFailure`](api/UIImage-ImageFailure.md) · implementation

Nested class used by `UIImage`. Projects an ImageSource with stretch, diagnostics and decode callbacks.

[`Configure`](api/UIImage-ImageFailure.md#m-configure-2) · [`Connect`](api/UIImage-ImageFailure.md#m-connect-3) · [`CreateClone`](api/UIImage-ImageFailure.md#m-createclone-4) · [`ImageFailure`](api/UIImage-ImageFailure.md#m-imagefailure-1)

### [`UIIndicator`](api/UIIndicator.md) · public

An ellipse reflecting a boolean value. IsOn is a direct bool.

[`_isOn`](api/UIIndicator.md#m-ison-1) · [`Configure`](api/UIIndicator.md#m-configure-5) · [`Create`](api/UIIndicator.md#m-create-4) · [`CreateClone`](api/UIIndicator.md#m-createclone-6) · [`IsOn`](api/UIIndicator.md#m-ison-2) · [`UIIndicator`](api/UIIndicator.md#m-uiindicator-3)

### [`UILayer`](api/UILayer.md) · public

Owner-relative overlay declaration. Its content is independently owned and mounted.

[`_anchor`](api/UILayer.md#m-anchor-9) · [`_content`](api/UILayer.md#m-content-8) · [`_layout`](api/UILayer.md#m-layout-10) · [`_nativeConfigurations`](api/UILayer.md#m-nativeconfigurations-13) · [`_visible`](api/UILayer.md#m-visible-11) · [`_zIndex`](api/UILayer.md#m-zindex-12) · [`Anchor`](api/UILayer.md#m-anchor-20) · [`Changed`](api/UILayer.md#m-changed-15) · [`CloneLayer`](api/UILayer.md#m-clonelayer-28) · [`CommitContent`](api/UILayer.md#m-commitcontent-19) · [`ConfigureOwnerSurface`](api/UILayer.md#m-configureownersurface-1) · [`Content`](api/UILayer.md#m-content-18) · [`Inline`](api/UILayer.md#m-inline-4) · [`IsVisible`](api/UILayer.md#m-isvisible-23) · [`LayoutBounds`](api/UILayer.md#m-layoutbounds-21) · [`LocalHost`](api/UILayer.md#m-localhost-2) · [`MaximumZIndex`](api/UILayer.md#m-maximumzindex-7) · [`Native`](api/UILayer.md#m-native-25) · [`NativeConfigurations`](api/UILayer.md#m-nativeconfigurations-16) · [`Owner`](api/UILayer.md#m-owner-14) · [`OwnerManagedPresentation`](api/UILayer.md#m-ownermanagedpresentation-3) · [`Presentation`](api/UILayer.md#m-presentation-6) · [`PresentationKey`](api/UILayer.md#m-presentationkey-5) · [`Set`](api/UILayer.md#m-set-27) · [`UILayer`](api/UILayer.md#m-uilayer-17) · [`VerifyMutation`](api/UILayer.md#m-verifymutation-26) · [`WithBounds`](api/UILayer.md#m-withbounds-22) · [`ZIndex`](api/UILayer.md#m-zindex-24)

### [`UILayerCollection`](api/UILayerCollection.md) · public

Maintains owned layers and connects visible presentations to a window.

[`_layers`](api/UILayerCollection.md#m-layers-2) · [`_mutating`](api/UILayerCollection.md#m-mutating-4) · [`_owner`](api/UILayerCollection.md#m-owner-1) · [`_presentation`](api/UILayerCollection.md#m-presentation-3) · [`Add`](api/UILayerCollection.md#m-add-9) · [`Attach`](api/UILayerCollection.md#m-attach-18) · [`Cleanup`](api/UILayerCollection.md#m-cleanup-21) · [`Clear`](api/UILayerCollection.md#m-clear-15) · [`Count`](api/UILayerCollection.md#m-count-6) · [`GetEnumerator`](api/UILayerCollection.md#m-getenumerator-8) · [`Insert`](api/UILayerCollection.md#m-insert-10) · [`MountLayer`](api/UILayerCollection.md#m-mountlayer-19) · [`Move`](api/UILayerCollection.md#m-move-13) · [`Mutate`](api/UILayerCollection.md#m-mutate-16) · [`Pair`](api/UILayerCollection.md#m-pair-24) · [`RemapClonedAnchors`](api/UILayerCollection.md#m-remapclonedanchors-23) · [`Remove`](api/UILayerCollection.md#m-remove-11) · [`RemoveCore`](api/UILayerCollection.md#m-removecore-12) · [`Replace`](api/UILayerCollection.md#m-replace-14) · [`ReplaceContent`](api/UILayerCollection.md#m-replacecontent-17) · [`this[]`](api/UILayerCollection.md#m-this-7) · [`UILayerCollection`](api/UILayerCollection.md#m-uilayercollection-5) · [`UnmountLayer`](api/UILayerCollection.md#m-unmountlayer-20) · [`UpdateOrder`](api/UILayerCollection.md#m-updateorder-22)

### [`UILayerCollection.MountedLayer`](api/UILayerCollection-MountedLayer.md) · implementation

Nested record used by `UILayerCollection`. Maintains owned layers and connects visible presentations to a window.

### [`UILayerCollection.Presentation`](api/UILayerCollection-Presentation.md) · implementation

Nested class used by `UILayerCollection`. Maintains owned layers and connects visible presentations to a window.

[`Entries`](api/UILayerCollection-Presentation.md#m-entries-3) · [`Native`](api/UILayerCollection-Presentation.md#m-native-1) · [`Scope`](api/UILayerCollection-Presentation.md#m-scope-2)

### [`UINumberBox`](api/UINumberBox.md) · public

A double input with range, steps, change and commitment callbacks.

[`CanEdit`](api/UINumberBox.md#m-canedit-6) · [`Configure`](api/UINumberBox.md#m-configure-12) · [`Connect`](api/UINumberBox.md#m-connect-13) · [`Create`](api/UINumberBox.md#m-create-11) · [`CreateClone`](api/UINumberBox.md#m-createclone-14) · [`LargeChange`](api/UINumberBox.md#m-largechange-5) · [`Maximum`](api/UINumberBox.md#m-maximum-3) · [`Minimum`](api/UINumberBox.md#m-minimum-2) · [`OnValueChanged`](api/UINumberBox.md#m-onvaluechanged-8) · [`OnValueCommitted`](api/UINumberBox.md#m-onvaluecommitted-9) · [`PlaceholderText`](api/UINumberBox.md#m-placeholdertext-7) · [`SmallChange`](api/UINumberBox.md#m-smallchange-4) · [`UINumberBox`](api/UINumberBox.md#m-uinumberbox-10) · [`Value`](api/UINumberBox.md#m-value-1)

### [`UIOrientation`](api/UIOrientation.md) · public

Selects the primary direction of a stack or wrap.

[`Horizontal`](api/UIOrientation.md#m-horizontal-2) · [`Vertical`](api/UIOrientation.md#m-vertical-1)

### [`UIProgress`](api/UIProgress.md) · public

A ProgressBar with a clamped percentage and an indeterminate mode.

[`Configure`](api/UIProgress.md#m-configure-5) · [`Create`](api/UIProgress.md#m-create-4) · [`CreateClone`](api/UIProgress.md#m-createclone-6) · [`IsIndeterminate`](api/UIProgress.md#m-isindeterminate-2) · [`UIProgress`](api/UIProgress.md#m-uiprogress-3) · [`Value`](api/UIProgress.md#m-value-1)

### [`UIProperty<T>`](api/UIProperty-T.md) · public

Validated and optionally coerced observable state owned by a logical element.

[`_coerce`](api/UIProperty-T.md#m-coerce-3) · [`_onChanged`](api/UIProperty-T.md#m-onchanged-4) · [`_owner`](api/UIProperty-T.md#m-owner-1) · [`_validate`](api/UIProperty-T.md#m-validate-2) · [`_value`](api/UIProperty-T.md#m-value-5) · [`Changed`](api/UIProperty-T.md#m-changed-6) · [`Coerce`](api/UIProperty-T.md#m-coerce-12) · [`Name`](api/UIProperty-T.md#m-name-7) · [`NotifyChanged`](api/UIProperty-T.md#m-notifychanged-15) · [`NotifyValueChanged`](api/UIProperty-T.md#m-notifyvaluechanged-13) · [`Owner`](api/UIProperty-T.md#m-owner-8) · [`PrepareValue`](api/UIProperty-T.md#m-preparevalue-11) · [`Subscribe`](api/UIProperty-T.md#m-subscribe-14) · [`UIProperty`](api/UIProperty-T.md#m-uiproperty-9) · [`Value`](api/UIProperty-T.md#m-value-10)

### [`UIRuntime`](api/UIRuntime.md) · public

Standalone entry and exit helpers contributed by the application bootstrap.

[`Exit`](api/UIRuntime.md#m-exit-2) · [`Run`](api/UIRuntime.md#m-run-1)

### [`UIScrollViewer`](api/UIScrollViewer.md) · public

Scrollable vertical child stack. Give it a finite viewport in the scroll direction.

[`Create`](api/UIScrollViewer.md#m-create-2) · [`CreateChildHost`](api/UIScrollViewer.md#m-createchildhost-3) · [`CreateClone`](api/UIScrollViewer.md#m-createclone-4) · [`UIScrollViewer`](api/UIScrollViewer.md#m-uiscrollviewer-1)

### [`UISlider`](api/UISlider.md) · public

A bounded double input with separate edit and commit paths and optional release commitment.

[`CommitOnRelease`](api/UISlider.md#m-commitonrelease-4) · [`Configure`](api/UISlider.md#m-configure-10) · [`Connect`](api/UISlider.md#m-connect-11) · [`Create`](api/UISlider.md#m-create-9) · [`CreateClone`](api/UISlider.md#m-createclone-12) · [`Maximum`](api/UISlider.md#m-maximum-3) · [`Minimum`](api/UISlider.md#m-minimum-2) · [`OnEdited`](api/UISlider.md#m-onedited-6) · [`OnValueCommitted`](api/UISlider.md#m-onvaluecommitted-5) · [`SetFromUI`](api/UISlider.md#m-setfromui-8) · [`UISlider`](api/UISlider.md#m-uislider-7) · [`Value`](api/UISlider.md#m-value-1)

### [`UIStack`](api/UIStack.md) · public

Sequential children with orientation and controllable overlap.

[`Configure`](api/UIStack.md#m-configure-6) · [`Create`](api/UIStack.md#m-create-4) · [`CreateChildHost`](api/UIStack.md#m-createchildhost-5) · [`CreateClone`](api/UIStack.md#m-createclone-7) · [`Expansion`](api/UIStack.md#m-expansion-2) · [`Orientation`](api/UIStack.md#m-orientation-1) · [`UIStack`](api/UIStack.md#m-uistack-3)

### [`UIStack.ExpandingStackPanel`](api/UIStack-ExpandingStackPanel.md) · implementation

Nested class used by `UIStack`. Sequential children with orientation and controllable overlap.

[`_expansion`](api/UIStack-ExpandingStackPanel.md#m-expansion-1) · [`Along`](api/UIStack-ExpandingStackPanel.md#m-along-4) · [`ArrangeOverride`](api/UIStack-ExpandingStackPanel.md#m-arrangeoverride-6) · [`IsHorizontal`](api/UIStack-ExpandingStackPanel.md#m-ishorizontal-3) · [`MeasureOverride`](api/UIStack-ExpandingStackPanel.md#m-measureoverride-5) · [`SetExpansion`](api/UIStack-ExpandingStackPanel.md#m-setexpansion-2)

### [`UIState<T>`](api/UIState-T.md) · public

Shared value tracked by reactive reads and notified on unequal writes.

[`_owningThread`](api/UIState-T.md#m-owningthread-3) · [`_value`](api/UIState-T.md#m-value-1) · [`Changed`](api/UIState-T.md#m-changed-2) · [`NotifyChanged`](api/UIState-T.md#m-notifychanged-8) · [`Subscribe`](api/UIState-T.md#m-subscribe-7) · [`UIState`](api/UIState-T.md#m-uistate-4) · [`Value`](api/UIState-T.md#m-value-5) · [`VerifyAccess`](api/UIState-T.md#m-verifyaccess-6)

### [`UIText`](api/UIText.md) · public

Projects a string onto a TextBlock. Set Text.Value to replace it in place.

[`Configure`](api/UIText.md#m-configure-3) · [`CreateClone`](api/UIText.md#m-createclone-4) · [`Text`](api/UIText.md#m-text-1) · [`UIText`](api/UIText.md#m-uitext-2)

### [`UITextBox`](api/UITextBox.md) · public

Text draft, constraints, changed and committed events. Escape can restore the baseline.

[`_baseline`](api/UITextBox.md#m-baseline-8) · [`_editing`](api/UITextBox.md#m-editing-9) · [`AcceptsReturn`](api/UITextBox.md#m-acceptsreturn-4) · [`CanEdit`](api/UITextBox.md#m-canedit-3) · [`Configure`](api/UITextBox.md#m-configure-12) · [`Connect`](api/UITextBox.md#m-connect-13) · [`CreateClone`](api/UITextBox.md#m-createclone-14) · [`MaxLength`](api/UITextBox.md#m-maxlength-5) · [`OnTextChanged`](api/UITextBox.md#m-ontextchanged-6) · [`OnTextCommitted`](api/UITextBox.md#m-ontextcommitted-7) · [`PlaceholderText`](api/UITextBox.md#m-placeholdertext-2) · [`SetCommitBaseline`](api/UITextBox.md#m-setcommitbaseline-11) · [`Text`](api/UITextBox.md#m-text-1) · [`UITextBox`](api/UITextBox.md#m-uitextbox-10)

### [`UIToggle`](api/UIToggle.md) · public

Logical on/off state and callbacks for transitions reported through SetFromUI.

[`Configure`](api/UIToggle.md#m-configure-7) · [`Connect`](api/UIToggle.md#m-connect-8) · [`CreateClone`](api/UIToggle.md#m-createclone-9) · [`IsOn`](api/UIToggle.md#m-ison-1) · [`OnToggled`](api/UIToggle.md#m-ontoggled-2) · [`OnToggledOff`](api/UIToggle.md#m-ontoggledoff-4) · [`OnToggledOn`](api/UIToggle.md#m-ontoggledon-3) · [`SetFromUI`](api/UIToggle.md#m-setfromui-6) · [`UIToggle`](api/UIToggle.md#m-uitoggle-5)

### [`UITreeView`](api/UITreeView.md) · public

Native hierarchical data, centralized events, lazy async population and retryable paging.

[`_activeOperations`](api/UITreeView.md#m-activeoperations-60) · [`_continuationCommand`](api/UITreeView.md#m-continuationcommand-45) · [`_guideList`](api/UITreeView.md#m-guidelist-14) · [`_guideTree`](api/UITreeView.md#m-guidetree-15) · [`_guideVisual`](api/UITreeView.md#m-guidevisual-16) · [`_infrastructureStyles`](api/UITreeView.md#m-infrastructurestyles-9) · [`_initialized`](api/UITreeView.md#m-initialized-63) · [`_native`](api/UITreeView.md#m-native-100) · [`_operationCleanup`](api/UITreeView.md#m-operationcleanup-61) · [`_operationsConnected`](api/UITreeView.md#m-operationsconnected-62) · [`_pendingRows`](api/UITreeView.md#m-pendingrows-86) · [`_previousSegments`](api/UITreeView.md#m-previoussegments-17) · [`_previousStyle`](api/UITreeView.md#m-previousstyle-18) · [`_realizationGeneration`](api/UITreeView.md#m-realizationgeneration-85) · [`_realizationList`](api/UITreeView.md#m-realizationlist-84) · [`_rootOperation`](api/UITreeView.md#m-rootoperation-58) · [`_rowPresentations`](api/UITreeView.md#m-rowpresentations-87) · [`_selectedItem`](api/UITreeView.md#m-selecteditem-26) · [`_selectionFailure`](api/UITreeView.md#m-selectionfailure-80) · [`_selectionGeneration`](api/UITreeView.md#m-selectiongeneration-28) · [`_selectionOperation`](api/UITreeView.md#m-selectionoperation-59) · [`_synchronizingSelection`](api/UITreeView.md#m-synchronizingselection-27) · [`_updatingGuides`](api/UITreeView.md#m-updatingguides-19) · [`AcceptLoadResult`](api/UITreeView.md#m-acceptloadresult-68) · [`AddData`](api/UITreeView.md#m-adddata-42) · [`AddFile`](api/UITreeView.md#m-addfile-37) · [`AddFolder`](api/UITreeView.md#m-addfolder-36) · [`AddKeys`](api/UITreeView.md#m-addkeys-43) · [`AddMany`](api/UITreeView.md#m-addmany-44) · [`AddPath`](api/UITreeView.md#m-addpath-73) · [`ApplyIndentation`](api/UITreeView.md#m-applyindentation-23) · [`AttachRealization`](api/UITreeView.md#m-attachrealization-91) · [`CancelSource`](api/UITreeView.md#m-cancelsource-66) · [`ClearSelectionFailure`](api/UITreeView.md#m-clearselectionfailure-81) · [`Configure`](api/UITreeView.md#m-configure-88) · [`ConfigureRow`](api/UITreeView.md#m-configurerow-98) · [`Connect`](api/UITreeView.md#m-connect-32) · [`ConnectGuides`](api/UITreeView.md#m-connectguides-20) · [`ConnectRealization`](api/UITreeView.md#m-connectrealization-89) · [`ContainsNode`](api/UITreeView.md#m-containsnode-77) · [`Create`](api/UITreeView.md#m-create-103) · [`CreateClone`](api/UITreeView.md#m-createclone-104) · [`CreateInfrastructureRow`](api/UITreeView.md#m-createinfrastructurerow-99) · [`Destination`](api/UITreeView.md#m-destination-38) · [`DetachRealization`](api/UITreeView.md#m-detachrealization-92) · [`DisconnectGuides`](api/UITreeView.md#m-disconnectguides-21) · [`DisconnectOperations`](api/UITreeView.md#m-disconnectoperations-65) · [`DispatchInfrastructure`](api/UITreeView.md#m-dispatchinfrastructure-83) · [`EnsureContinuation`](api/UITreeView.md#m-ensurecontinuation-47) · [`ErrorTag`](api/UITreeView.md#m-errortag-3) · [`ExecuteRecoverable`](api/UITreeView.md#m-executerecoverable-82) · [`FileTag`](api/UITreeView.md#m-filetag-6) · [`FindChild`](api/UITreeView.md#m-findchild-39) · [`FindContinuation`](api/UITreeView.md#m-findcontinuation-46) · [`FindVisual`](api/UITreeView.md#m-findvisual-90) · [`FolderClosedTag`](api/UITreeView.md#m-folderclosedtag-4) · [`FolderOpenTag`](api/UITreeView.md#m-folderopentag-5) · [`GetContext`](api/UITreeView.md#m-getcontext-79) · [`GetGuideDepth`](api/UITreeView.md#m-getguidedepth-22) · [`GetItem`](api/UITreeView.md#m-getitem-74) · [`GetNative`](api/UITreeView.md#m-getnative-102) · [`GetPath`](api/UITreeView.md#m-getpath-78) · [`GuideMode`](api/UITreeView.md#m-guidemode-11) · [`GuideStyle`](api/UITreeView.md#m-guidestyle-12) · [`HandleCollapsed`](api/UITreeView.md#m-handlecollapsed-70) · [`HandleExpanding`](api/UITreeView.md#m-handleexpanding-69) · [`HandleItemInvoked`](api/UITreeView.md#m-handleiteminvoked-33) · [`HandleSelectionChanged`](api/UITreeView.md#m-handleselectionchanged-34) · [`Indentation`](api/UITreeView.md#m-indentation-13) · [`InitializeOperations`](api/UITreeView.md#m-initializeoperations-64) · [`Insert`](api/UITreeView.md#m-insert-41) · [`ItemNameTag`](api/UITreeView.md#m-itemnametag-7) · [`Items`](api/UITreeView.md#m-items-35) · [`LoadingTag`](api/UITreeView.md#m-loadingtag-2) · [`LoadMore`](api/UITreeView.md#m-loadmore-50) · [`LoadMoreTag`](api/UITreeView.md#m-loadmoretag-1) · [`LogicalParent`](api/UITreeView.md#m-logicalparent-76) · [`NotifySelection`](api/UITreeView.md#m-notifyselection-71) · [`OnFolderClosed`](api/UITreeView.md#m-onfolderclosed-54) · [`OnFolderOpened`](api/UITreeView.md#m-onfolderopened-53) · [`OnFolderOpenedFirst`](api/UITreeView.md#m-onfolderopenedfirst-52) · [`OnInitialize`](api/UITreeView.md#m-oninitialize-51) · [`OnItemAdded`](api/UITreeView.md#m-onitemadded-56) · [`OnLoadMore`](api/UITreeView.md#m-onloadmore-57) · [`OnSelectionChanged`](api/UITreeView.md#m-onselectionchanged-55) · [`Populate`](api/UITreeView.md#m-populate-49) · [`PrepareInfrastructureStyles`](api/UITreeView.md#m-prepareinfrastructurestyles-10) · [`QueueRow`](api/UITreeView.md#m-queuerow-96) · [`RealizeRow`](api/UITreeView.md#m-realizerow-94) · [`RebuildGuideGeometry`](api/UITreeView.md#m-rebuildguidegeometry-25) · [`RefreshRealizedRows`](api/UITreeView.md#m-refreshrealizedrows-93) · [`RefreshRow`](api/UITreeView.md#m-refreshrow-95) · [`RemovePresentation`](api/UITreeView.md#m-removepresentation-97) · [`RetryTag`](api/UITreeView.md#m-retrytag-8) · [`RunOperation`](api/UITreeView.md#m-runoperation-67) · [`Segments`](api/UITreeView.md#m-segments-72) · [`Select`](api/UITreeView.md#m-select-30) · [`SelectedItem`](api/UITreeView.md#m-selecteditem-29) · [`SynchronizeSelection`](api/UITreeView.md#m-synchronizeselection-31) · [`TryGetItem`](api/UITreeView.md#m-trygetitem-75) · [`UITreeView`](api/UITreeView.md#m-uitreeview-101) · [`UpdateContinuation`](api/UITreeView.md#m-updatecontinuation-48) · [`UpdateGuides`](api/UITreeView.md#m-updateguides-24) · [`ValidateKey`](api/UITreeView.md#m-validatekey-40)

### [`UITreeView.ContinuationCommand`](api/UITreeView-ContinuationCommand.md) · implementation

Nested class used by `UITreeView`. Native hierarchical data, centralized events, lazy async population and retryable paging.

[`_tree`](api/UITreeView-ContinuationCommand.md#m-tree-1) · [`CanExecute`](api/UITreeView-ContinuationCommand.md#m-canexecute-4) · [`CanExecuteChanged`](api/UITreeView-ContinuationCommand.md#m-canexecutechanged-3) · [`ContinuationCommand`](api/UITreeView-ContinuationCommand.md#m-continuationcommand-2) · [`Execute`](api/UITreeView-ContinuationCommand.md#m-execute-5)

### [`UITreeView.GuideRow`](api/UITreeView-GuideRow.md) · implementation

Nested record used by `UITreeView`. Native hierarchical data, centralized events, lazy async population and retryable paging.

### [`UITreeView.GuideSegment`](api/UITreeView-GuideSegment.md) · implementation

Nested record used by `UITreeView`. Native hierarchical data, centralized events, lazy async population and retryable paging.

### [`UITreeView.RowPresentation`](api/UITreeView-RowPresentation.md) · implementation

Nested record used by `UITreeView`. Native hierarchical data, centralized events, lazy async population and retryable paging.

### [`UIWindow`](api/UIWindow.md) · public

Connects one logical root to a native window. Coordinates activation, content replacement and close.

[`_dispatcher`](api/UIWindow.md#m-dispatcher-13) · [`_factory`](api/UIWindow.md#m-factory-18) · [`_layerHost`](api/UIWindow.md#m-layerhost-10) · [`_lifecycleBusy`](api/UIWindow.md#m-lifecyclebusy-15) · [`_mountedContent`](api/UIWindow.md#m-mountedcontent-9) · [`_name`](api/UIWindow.md#m-name-5) · [`_nativeConfigurations`](api/UIWindow.md#m-nativeconfigurations-19) · [`_nativeEffects`](api/UIWindow.md#m-nativeeffects-20) · [`_nativeWindow`](api/UIWindow.md#m-nativewindow-8) · [`_owningThread`](api/UIWindow.md#m-owningthread-14) · [`_root`](api/UIWindow.md#m-root-24) · [`_stylesheet`](api/UIWindow.md#m-stylesheet-29) · [`Activate`](api/UIWindow.md#m-activate-45) · [`Add`](api/UIWindow.md#m-add-1) · [`AddNativeConfiguration`](api/UIWindow.md#m-addnativeconfiguration-35) · [`Application`](api/UIWindow.md#m-application-4) · [`ApplyNativeConfigurations`](api/UIWindow.md#m-applynativeconfigurations-36) · [`Attach`](api/UIWindow.md#m-attach-41) · [`AttachCore`](api/UIWindow.md#m-attachcore-42) · [`ClearNativeEffects`](api/UIWindow.md#m-clearnativeeffects-37) · [`CloneCore`](api/UIWindow.md#m-clonecore-38) · [`Close`](api/UIWindow.md#m-close-46) · [`CurrentLayerHost`](api/UIWindow.md#m-currentlayerhost-11) · [`DeclaredStylesheet`](api/UIWindow.md#m-declaredstylesheet-30) · [`EnsureLayerHost`](api/UIWindow.md#m-ensurelayerhost-12) · [`ExecuteLifecycle`](api/UIWindow.md#m-executelifecycle-17) · [`Get`](api/UIWindow.md#m-get-50) · [`HasThreadAffinity`](api/UIWindow.md#m-hasthreadaffinity-23) · [`Insert`](api/UIWindow.md#m-insert-2) · [`IsOpen`](api/UIWindow.md#m-isopen-22) · [`MountContent`](api/UIWindow.md#m-mountcontent-39) · [`Name`](api/UIWindow.md#m-name-6) · [`NativeOwners`](api/UIWindow.md#m-nativeowners-7) · [`NativeWindow`](api/UIWindow.md#m-nativewindow-21) · [`NativeWindow_Closed`](api/UIWindow.md#m-nativewindow-closed-47) · [`Open`](api/UIWindow.md#m-open-43) · [`OpenCore`](api/UIWindow.md#m-opencore-44) · [`RequireCompositionRoot`](api/UIWindow.md#m-requirecompositionroot-48) · [`ResolveStylesheet`](api/UIWindow.md#m-resolvestylesheet-32) · [`Root`](api/UIWindow.md#m-root-25) · [`SetFactory`](api/UIWindow.md#m-setfactory-34) · [`SetRoot`](api/UIWindow.md#m-setroot-26) · [`SetStylesheet`](api/UIWindow.md#m-setstylesheet-31) · [`this[]`](api/UIWindow.md#m-this-49) · [`TryGetMember`](api/UIWindow.md#m-trygetmember-51) · [`TryInvokeMember`](api/UIWindow.md#m-tryinvokemember-53) · [`TrySetMember`](api/UIWindow.md#m-trysetmember-52) · [`UIWindow`](api/UIWindow.md#m-uiwindow-27) · [`UnmountContent`](api/UIWindow.md#m-unmountcontent-40) · [`ValidateStylesheetTransition`](api/UIWindow.md#m-validatestylesheettransition-33) · [`VerifyAccess`](api/UIWindow.md#m-verifyaccess-28) · [`VerifyLifecycleIdle`](api/UIWindow.md#m-verifylifecycleidle-16) · [`With`](api/UIWindow.md#m-with-3)

### [`UIWrap`](api/UIWrap.md) · public

Wraps ordered children into additional runs when space is constrained.

[`Configure`](api/UIWrap.md#m-configure-4) · [`CreateChildHost`](api/UIWrap.md#m-createchildhost-3) · [`CreateClone`](api/UIWrap.md#m-createclone-5) · [`Orientation`](api/UIWrap.md#m-orientation-1) · [`UIWrap`](api/UIWrap.md#m-uiwrap-2)

## Letter W

### [`WindowActivationPolicy`](api/WindowActivationPolicy.md) · public

Selects manual, first-window or all-window activation.

[`AllWindows`](api/WindowActivationPolicy.md#m-allwindows-3) · [`FirstWindow`](api/WindowActivationPolicy.md#m-firstwindow-2) · [`Manual`](api/WindowActivationPolicy.md#m-manual-1)

### [`WindowExtensions`](api/WindowExtensions.md) · public

Fluent root selection, factory creation, existing window attachment and native configuration.

[`Content`](api/WindowExtensions.md#m-content-1) · [`Factory`](api/WindowExtensions.md#m-factory-2) · [`Move`](api/WindowExtensions.md#m-move-5) · [`Native`](api/WindowExtensions.md#m-native-4) · [`Wrap`](api/WindowExtensions.md#m-wrap-3)

### [`WindowLayerHost`](api/WindowLayerHost.md) · implementation

Coordinates anchored presentations within a FlowUI-managed native window.

[`_disposed`](api/WindowLayerHost.md#m-disposed-6) · [`_entries`](api/WindowLayerHost.md#m-entries-3) · [`_listening`](api/WindowLayerHost.md#m-listening-5) · [`_orderDirty`](api/WindowLayerHost.md#m-orderdirty-8) · [`_overlay`](api/WindowLayerHost.md#m-overlay-2) · [`_primary`](api/WindowLayerHost.md#m-primary-4) · [`_refreshing`](api/WindowLayerHost.md#m-refreshing-7) · [`_sequence`](api/WindowLayerHost.md#m-sequence-9) · [`_window`](api/WindowLayerHost.md#m-window-1) · [`ArrangeOverride`](api/WindowLayerHost.md#m-arrangeoverride-15) · [`AttachPrimary`](api/WindowLayerHost.md#m-attachprimary-12) · [`DetachPrimary`](api/WindowLayerHost.md#m-detachprimary-13) · [`Dispose`](api/WindowLayerHost.md#m-dispose-26) · [`FindSurface`](api/WindowLayerHost.md#m-findsurface-17) · [`IsInsideLayer`](api/WindowLayerHost.md#m-isinsidelayer-18) · [`MeasureOverride`](api/WindowLayerHost.md#m-measureoverride-14) · [`OnLayoutUpdated`](api/WindowLayerHost.md#m-onlayoutupdated-22) · [`OnRendering`](api/WindowLayerHost.md#m-onrendering-23) · [`Refresh`](api/WindowLayerHost.md#m-refresh-24) · [`Register`](api/WindowLayerHost.md#m-register-16) · [`Reorder`](api/WindowLayerHost.md#m-reorder-19) · [`ReserveOrder`](api/WindowLayerHost.md#m-reserveorder-11) · [`StartListening`](api/WindowLayerHost.md#m-startlistening-20) · [`StopListening`](api/WindowLayerHost.md#m-stoplistening-21) · [`Visible`](api/WindowLayerHost.md#m-visible-25) · [`WindowLayerHost`](api/WindowLayerHost.md#m-windowlayerhost-10)

### [`WindowLayerHost.Entry`](api/WindowLayerHost-Entry.md) · implementation

Nested class used by `WindowLayerHost`. Coordinates anchored presentations within a FlowUI-managed native window.

[`_disposed`](api/WindowLayerHost-Entry.md#m-disposed-3) · [`_effects`](api/WindowLayerHost-Entry.md#m-effects-2) · [`_host`](api/WindowLayerHost-Entry.md#m-host-1) · [`Available`](api/WindowLayerHost-Entry.md#m-available-11) · [`Changed`](api/WindowLayerHost-Entry.md#m-changed-13) · [`Dispose`](api/WindowLayerHost-Entry.md#m-dispose-15) · [`Entry`](api/WindowLayerHost-Entry.md#m-entry-12) · [`Layer`](api/WindowLayerHost-Entry.md#m-layer-6) · [`Owner`](api/WindowLayerHost-Entry.md#m-owner-4) · [`OwnerNative`](api/WindowLayerHost-Entry.md#m-ownernative-5) · [`Replace`](api/WindowLayerHost-Entry.md#m-replace-14) · [`Root`](api/WindowLayerHost-Entry.md#m-root-7) · [`Sequence`](api/WindowLayerHost-Entry.md#m-sequence-9) · [`Surface`](api/WindowLayerHost-Entry.md#m-surface-8) · [`Visit`](api/WindowLayerHost-Entry.md#m-visit-10)

### [`WindowLayerHost.LayerSurface`](api/WindowLayerHost-LayerSurface.md) · implementation

Nested class used by `WindowLayerHost`. Coordinates anchored presentations within a FlowUI-managed native window.

[`_boundsClip`](api/WindowLayerHost-LayerSurface.md#m-boundsclip-6) · [`_declaration`](api/WindowLayerHost-LayerSurface.md#m-declaration-5) · [`_inlineHost`](api/WindowLayerHost-LayerSurface.md#m-inlinehost-2) · [`_lastPresentation`](api/WindowLayerHost-LayerSurface.md#m-lastpresentation-13) · [`_motion`](api/WindowLayerHost-LayerSurface.md#m-motion-10) · [`_presentation`](api/WindowLayerHost-LayerSurface.md#m-presentation-8) · [`_presentationClip`](api/WindowLayerHost-LayerSurface.md#m-presentationclip-11) · [`_presentationTransform`](api/WindowLayerHost-LayerSurface.md#m-presentationtransform-12) · [`_previousClip`](api/WindowLayerHost-LayerSurface.md#m-previousclip-7) · [`_reference`](api/WindowLayerHost-LayerSurface.md#m-reference-4) · [`_rootHost`](api/WindowLayerHost-LayerSurface.md#m-roothost-1) · [`_viewport`](api/WindowLayerHost-LayerSurface.md#m-viewport-9) · [`ApplyPresentation`](api/WindowLayerHost-LayerSurface.md#m-applypresentation-15) · [`ArrangeOverride`](api/WindowLayerHost-LayerSurface.md#m-arrangeoverride-23) · [`DetachContent`](api/WindowLayerHost-LayerSurface.md#m-detachcontent-18) · [`LayerSurface`](api/WindowLayerHost-LayerSurface.md#m-layersurface-16) · [`MeasureOverride`](api/WindowLayerHost-LayerSurface.md#m-measureoverride-22) · [`RefreshPresentation`](api/WindowLayerHost-LayerSurface.md#m-refreshpresentation-14) · [`Replace`](api/WindowLayerHost-LayerSurface.md#m-replace-17) · [`ResolveMeasurementConstraints`](api/WindowLayerHost-LayerSurface.md#m-resolvemeasurementconstraints-21) · [`SetDeclaration`](api/WindowLayerHost-LayerSurface.md#m-setdeclaration-19) · [`SetInlineHost`](api/WindowLayerHost-LayerSurface.md#m-setinlinehost-3) · [`SetReference`](api/WindowLayerHost-LayerSurface.md#m-setreference-20)

### [`WinRTLayoutExperiment`](api/WinRTLayoutExperiment.md) · implementation

Experimental layout investigation in the source tree. Exclude from consumer design.

[`Inspect`](api/WinRTLayoutExperiment.md#m-inspect-3) · [`IsRelevant`](api/WinRTLayoutExperiment.md#m-isrelevant-2) · [`ProbeInterface`](api/WinRTLayoutExperiment.md#m-probeinterface-6) · [`Run`](api/WinRTLayoutExperiment.md#m-run-1) · [`TryComposition`](api/WinRTLayoutExperiment.md#m-trycomposition-5) · [`TryDisplacement`](api/WinRTLayoutExperiment.md#m-trydisplacement-4)

### [`WinUIRenderer`](api/WinUIRenderer.md) · public

Mounts logical roots, tracks native lifetimes and keeps eligible children in order.

[`_cleanup`](api/WinUIRenderer.md#m-cleanup-18) · [`_presentationScope`](api/WinUIRenderer.md#m-presentationscope-14) · [`_subrootHosts`](api/WinUIRenderer.md#m-subroothosts-13) · [`_threadCleanup`](api/WinUIRenderer.md#m-threadcleanup-17) · [`_transaction`](api/WinUIRenderer.md#m-transaction-16) · [`Cleanup`](api/WinUIRenderer.md#m-cleanup-22) · [`CurrentPresentationScope`](api/WinUIRenderer.md#m-currentpresentationscope-15) · [`DeferDelete`](api/WinUIRenderer.md#m-deferdelete-3) · [`ErrorMode`](api/WinUIRenderer.md#m-errormode-1) · [`ExecuteCleanup`](api/WinUIRenderer.md#m-executecleanup-23) · [`Mount`](api/WinUIRenderer.md#m-mount-6) · [`MountCore`](api/WinUIRenderer.md#m-mountcore-9) · [`MountSubroot`](api/WinUIRenderer.md#m-mountsubroot-8) · [`MountWindowRoot`](api/WinUIRenderer.md#m-mountwindowroot-7) · [`RegisterCleanup`](api/WinUIRenderer.md#m-registercleanup-21) · [`RegisterNativeCleanup`](api/WinUIRenderer.md#m-registernativecleanup-20) · [`Render`](api/WinUIRenderer.md#m-render-24) · [`RenderError`](api/WinUIRenderer.md#m-rendererror-2) · [`RenderSafe`](api/WinUIRenderer.md#m-rendersafe-4) · [`RenderTransactional`](api/WinUIRenderer.md#m-rendertransactional-5) · [`SyncChildren`](api/WinUIRenderer.md#m-syncchildren-25) · [`Unmount`](api/WinUIRenderer.md#m-unmount-10) · [`UnmountCore`](api/WinUIRenderer.md#m-unmountcore-12) · [`UnmountSubroot`](api/WinUIRenderer.md#m-unmountsubroot-11) · [`VerifyNativeAvailable`](api/WinUIRenderer.md#m-verifynativeavailable-19)

### [`WrapSolution`](api/WrapSolution.md) · public

Alternate linear collection presentation with line wrapping.

[`Declaration`](api/WrapSolution.md#m-declaration-1) · [`Execute`](api/WrapSolution.md#m-execute-2)
