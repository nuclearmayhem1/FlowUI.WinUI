# `UIElement`

[Index](../Index.md) · [All types](../Glossary.md) · [Compose, name and replace](../topics/composition.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Base logical identity with ownership, naming, properties, eligibility, bounds and rendering declarations.

Nested declarations  
[`UIElement.TagCollection`](UIElement-TagCollection.md) · [`UIElement.NativeConfiguration`](UIElement-NativeConfiguration.md) · [`UIElement.TemplateScopeConfiguration`](UIElement-TemplateScopeConfiguration.md) · [`UIElement.NativePresentation`](UIElement-NativePresentation.md)

## Declaration

```csharp
public partial class UIElement : DynamicObject, INotifyPropertyChanged
```

```csharp
public partial class UIElement
```

`Core/Elements/UIElement.cs` L18–1121  
`Core/Elements/UILayerCollection.cs` L11–50

**Types named in signatures**  
[`BoundsDeclaration`](BoundsDeclaration.md) · [`NaturalBoundsContext`](NaturalBoundsContext.md) · [`SolutionDeclaration`](SolutionDeclaration.md) · [`SolutionDeclaration<TResult>`](SolutionDeclaration-TResult.md) · [`SolutionDeclaration<TSource, TResult>`](SolutionDeclaration-TSource-TResult.md) · [`Stylesheet`](Stylesheet.md) · [`UIApplication`](UIApplication.md) · [`UIContainer`](UIContainer.md) · [`UILayer`](UILayer.md) · [`UILayerCollection`](UILayerCollection.md) · [`UIProperty<T>`](UIProperty-T.md) · [`UIWindow`](UIWindow.md)

## Members

**Public and protected**  
[`PropertyChanged`](UIElement.md#m-propertychanged-1) · [`LayoutBounds`](UIElement.md#m-layoutbounds-3) · [`Tags`](UIElement.md#m-tags-7) · [`AddTag`](UIElement.md#m-addtag-8) · [`RemoveTag`](UIElement.md#m-removetag-9) · [`ClearTags`](UIElement.md#m-cleartags-10) · [`AddNativeConfiguration`](UIElement.md#m-addnativeconfiguration-12) · [`Parent`](UIElement.md#m-parent-35) · [`AcquireSubroot`](UIElement.md#m-acquiresubroot-41) · [`ReleaseSubroot`](UIElement.md#m-releasesubroot-44) · [`ReplaceSubroot`](UIElement.md#m-replacesubroot-45) · [`ReconcileSubroot`](UIElement.md#m-reconcilesubroot-46) · [`OnSubrootDeferredDelete`](UIElement.md#m-onsubrootdeferreddelete-47) · [`OnSubrootAcquisitionRelease`](UIElement.md#m-onsubrootacquisitionrelease-49) · [`Bounds`](UIElement.md#m-bounds-55) · [`IsMounted`](UIElement.md#m-ismounted-62) · [`Window`](UIElement.md#m-window-65) · [`Application`](UIElement.md#m-application-66) · [`InvalidateConditions`](UIElement.md#m-invalidateconditions-67) · [`VerifyAccess`](UIElement.md#m-verifyaccess-74) · [`Remove`](UIElement.md#m-remove-75) · [`UIElement`](UIElement.md#m-uielement-76) · [`CreateClone`](UIElement.md#m-createclone-77) · [`Name`](UIElement.md#m-name-84) · [`Property`](UIElement.md#m-property-88) · [`OnPropertyChanged`](UIElement.md#m-onpropertychanged-90) · [`Predicate`](UIElement.md#m-predicate-92) · [`EvaluatePredicate`](UIElement.md#m-evaluatepredicate-93) · [`IsEligible`](UIElement.md#m-iseligible-95) · [`NaturalBounds`](UIElement.md#m-naturalbounds-102) · [`DefineBounds`](UIElement.md#m-definebounds-104) · [`Layers`](UIElement.md#m-layers-106)

**Implementation**  
[`_layoutBounds`](UIElement.md#m-layoutbounds-2) · [`ExplicitSolution`](UIElement.md#m-explicitsolution-4) · [`_tags`](UIElement.md#m-tags-5) · [`_tagCollection`](UIElement.md#m-tagcollection-6) · [`_nativeConfigurations`](UIElement.md#m-nativeconfigurations-11) · [`AddTemplateConfiguration`](UIElement.md#m-addtemplateconfiguration-13) · [`ApplyNativeConfigurations`](UIElement.md#m-applynativeconfigurations-14) · [`_stylesheet`](UIElement.md#m-stylesheet-15) · [`DeclaredStylesheet`](UIElement.md#m-declaredstylesheet-16) · [`SetStylesheet`](UIElement.md#m-setstylesheet-17) · [`ResolveStylesheet`](UIElement.md#m-resolvestylesheet-18) · [`_templateScopes`](UIElement.md#m-templatescopes-19) · [`AddTemplateScope`](UIElement.md#m-addtemplatescope-20) · [`_preparedStylesheet`](UIElement.md#m-preparedstylesheet-21) · [`PrepareStylesheet`](UIElement.md#m-preparestylesheet-22) · [`ReleaseStylesheet`](UIElement.md#m-releasestylesheet-23) · [`ApplyTemplateScopes`](UIElement.md#m-applytemplatescopes-24) · [`CaptureTemplateScopes`](UIElement.md#m-capturetemplatescopes-25) · [`_parent`](UIElement.md#m-parent-26) · [`_ownedRoots`](UIElement.md#m-ownedroots-27) · [`OwnedRoots`](UIElement.md#m-ownedroots-28) · [`LayerReservation`](UIElement.md#m-layerreservation-29) · [`ReserveLayerRoot`](UIElement.md#m-reservelayerroot-30) · [`ReleaseLayerRoot`](UIElement.md#m-releaselayerroot-31) · [`SubrootOwner`](UIElement.md#m-subrootowner-32) · [`OwnershipParent`](UIElement.md#m-ownershipparent-33) · [`OwnershipVersion`](UIElement.md#m-ownershipversion-34) · [`LogicalParent`](UIElement.md#m-logicalparent-36) · [`RestoreOwnership`](UIElement.md#m-restoreownership-37) · [`VerifyOwnershipMutation`](UIElement.md#m-verifyownershipmutation-38) · [`ValidateIncomingRoot`](UIElement.md#m-validateincomingroot-39) · [`ValidateOutgoingRoot`](UIElement.md#m-validateoutgoingroot-40) · [`AcquireLayerSubroot`](UIElement.md#m-acquirelayersubroot-42) · [`AcquireSubrootCore`](UIElement.md#m-acquiresubrootcore-43) · [`RequestSubrootDeferredDelete`](UIElement.md#m-requestsubrootdeferreddelete-48) · [`RequestSubrootAcquisitionRelease`](UIElement.md#m-requestsubrootacquisitionrelease-50) · [`_nativeRepresentations`](UIElement.md#m-nativerepresentations-51) · [`RegisterNativeRepresentation`](UIElement.md#m-registernativerepresentation-52) · [`UnregisterNativeRepresentation`](UIElement.md#m-unregisternativerepresentation-53) · [`MeasureContribution`](UIElement.md#m-measurecontribution-54) · [`FindLoadedNative`](UIElement.md#m-findloadednative-56) · [`_affinityLock`](UIElement.md#m-affinitylock-57) · [`_owningThread`](UIElement.md#m-owningthread-58) · [`_mountCount`](UIElement.md#m-mountcount-59) · [`_rootMountCount`](UIElement.md#m-rootmountcount-60) · [`IsRootMounted`](UIElement.md#m-isrootmounted-61) · [`GetRoot`](UIElement.md#m-getroot-63) · [`OwningWindow`](UIElement.md#m-owningwindow-64) · [`EvaluateIfMounted`](UIElement.md#m-evaluateifmounted-68) · [`AcquireRootMount`](UIElement.md#m-acquirerootmount-69) · [`ReleaseRootMount`](UIElement.md#m-releaserootmount-70) · [`AcquireThreadAffinity`](UIElement.md#m-acquirethreadaffinity-71) · [`ReleaseThreadAffinity`](UIElement.md#m-releasethreadaffinity-72) · [`VerifySubtreeAccess`](UIElement.md#m-verifysubtreeaccess-73) · [`_cloneDepth`](UIElement.md#m-clonedepth-78) · [`_cloneContainsLayers`](UIElement.md#m-clonecontainslayers-79) · [`CloneCore`](UIElement.md#m-clonecore-80) · [`ValidateClone`](UIElement.md#m-validateclone-81) · [`CopyDeclarationsTo`](UIElement.md#m-copydeclarationsto-82) · [`_name`](UIElement.md#m-name-83) · [`SetNameSilently`](UIElement.md#m-setnamesilently-85) · [`NotifyNameChanged`](UIElement.md#m-notifynamechanged-86) · [`_propertyNames`](UIElement.md#m-propertynames-87) · [`NotifyPropertyChanged`](UIElement.md#m-notifypropertychanged-89) · [`_predicate`](UIElement.md#m-predicate-91) · [`_isEligible`](UIElement.md#m-iseligible-94) · [`SetEligibility`](UIElement.md#m-seteligibility-96) · [`NotifyEligibilityChanged`](UIElement.md#m-notifyeligibilitychanged-97) · [`_naturalBoundsContext`](UIElement.md#m-naturalboundscontext-98) · [`_naturalBoundsAvailable`](UIElement.md#m-naturalboundsavailable-99) · [`_naturalBoundsScope`](UIElement.md#m-naturalboundsscope-100) · [`_isDefiningBounds`](UIElement.md#m-isdefiningbounds-101) · [`MeasureNaturalBounds`](UIElement.md#m-measurenaturalbounds-103) · [`_layers`](UIElement.md#m-layers-105) · [`ExistingLayers`](UIElement.md#m-existinglayers-107) · [`AttachLayerPresentation`](UIElement.md#m-attachlayerpresentation-108) · [`AttachExistingLayerPresentation`](UIElement.md#m-attachexistinglayerpresentation-109) · [`ReleaseLayerSubroot`](UIElement.md#m-releaselayersubroot-110)

<a id="m-propertychanged-1"></a>

### `PropertyChanged`

```csharp
public event PropertyChangedEventHandler? PropertyChanged
```

`Core/Elements/UIElement.cs` L20

<a id="m-layoutbounds-3"></a>

### `LayoutBounds`

Set a configuration or interpolation. Start with Auto and declare only necessary spatial changes.

Declares geometry relative to the natural native measurement. Movement changes presentation only; relinquishment changes layout contribution only. Changes are applied to every mounted presentation of this element.

```csharp
public BoundsDeclaration LayoutBounds { get; set; }
```

`Core/Elements/UIElement.cs` L29–61

Direct throws in source include `AggregateException`.

Local names in the expression or body  
[`_layoutBounds`](UIElement.md#m-layoutbounds-2) · [`_nativeRepresentations`](UIElement.md#m-nativerepresentations-51) · [`VerifyAccess`](UIElement.md#m-verifyaccess-74) · [`OnPropertyChanged`](UIElement.md#m-onpropertychanged-90)

<a id="m-tags-7"></a>

### `Tags`

Match stable semantic roles in a passive stylesheet predicate. Use AddTag, RemoveTag or ClearTags to change the set.

```csharp
public IReadOnlyCollection<string> Tags { get; }
```

`Core/Elements/UIElement.cs` L68–69

Local names in the expression or body  
[`_tagCollection`](UIElement.md#m-tagcollection-6)

Expression  `_tagCollection ??= new TagCollection(this)`

<a id="m-addtag-8"></a>

### `AddTag`

```csharp
public bool AddTag(string tag)
```

`Core/Elements/UIElement.cs` L71–82

Local names in the expression or body  
[`_tags`](UIElement.md#m-tags-5) · [`Tags`](UIElement.md#m-tags-7) · [`VerifyAccess`](UIElement.md#m-verifyaccess-74) · [`OnPropertyChanged`](UIElement.md#m-onpropertychanged-90)

<a id="m-removetag-9"></a>

### `RemoveTag`

```csharp
public bool RemoveTag(string tag)
```

`Core/Elements/UIElement.cs` L84–93

Local names in the expression or body  
[`_tags`](UIElement.md#m-tags-5) · [`Tags`](UIElement.md#m-tags-7) · [`VerifyAccess`](UIElement.md#m-verifyaccess-74) · [`Remove`](UIElement.md#m-remove-75) · [`OnPropertyChanged`](UIElement.md#m-onpropertychanged-90)

<a id="m-cleartags-10"></a>

### `ClearTags`

```csharp
public void ClearTags()
```

`Core/Elements/UIElement.cs` L95–103

Local names in the expression or body  
[`_tags`](UIElement.md#m-tags-5) · [`Tags`](UIElement.md#m-tags-7) · [`VerifyAccess`](UIElement.md#m-verifyaccess-74) · [`OnPropertyChanged`](UIElement.md#m-onpropertychanged-90)

<a id="m-addnativeconfiguration-12"></a>

### `AddNativeConfiguration`

```csharp
protected internal void AddNativeConfiguration<T>( Action<T> configure, params string[] properties)
```

`Core/Elements/UIElement.cs` L128–143

Local names in the expression or body  
[`_nativeConfigurations`](UIElement.md#m-nativeconfigurations-11) · [`VerifyAccess`](UIElement.md#m-verifyaccess-74)

<a id="m-parent-35"></a>

### `Parent`

An ordinary parent is only one form of ownership. A window root or a private subroot can also be unavailable for insertion.

```csharp
public UIContainer? Parent { get; }
```

`Core/Elements/UIElement.cs` L355–358

Local names in the expression or body  
[`_parent`](UIElement.md#m-parent-26) · [`SubrootOwner`](UIElement.md#m-subrootowner-32)

Expression  `_parent?.SubrootOwner != null
            ? null
            : _parent`

<a id="m-acquiresubroot-41"></a>

### `AcquireSubroot`

Claim an independently owned logical root before presenting it through the component context.

```csharp
protected void AcquireSubroot(UIElement root)
```

`Core/Elements/UIElement.cs` L433

Local names in the expression or body  
[`AcquireSubrootCore`](UIElement.md#m-acquiresubrootcore-43)

<a id="m-releasesubroot-44"></a>

### `ReleaseSubroot`

```csharp
protected void ReleaseSubroot(UIElement root)
```

`Core/Elements/UIElement.cs` L450–460

Local names in the expression or body  
[`_ownedRoots`](UIElement.md#m-ownedroots-27) · [`SubrootOwner`](UIElement.md#m-subrootowner-32) · [`OwnershipVersion`](UIElement.md#m-ownershipversion-34) · [`VerifyOwnershipMutation`](UIElement.md#m-verifyownershipmutation-38) · [`ValidateOutgoingRoot`](UIElement.md#m-validateoutgoingroot-40)

<a id="m-replacesubroot-45"></a>

### `ReplaceSubroot`

```csharp
protected void ReplaceSubroot( UIElement previous, UIElement replacement)
```

`Core/Elements/UIElement.cs` L462–483

Local names in the expression or body  
[`_ownedRoots`](UIElement.md#m-ownedroots-27) · [`SubrootOwner`](UIElement.md#m-subrootowner-32) · [`OwnershipVersion`](UIElement.md#m-ownershipversion-34) · [`VerifyOwnershipMutation`](UIElement.md#m-verifyownershipmutation-38) · [`ValidateIncomingRoot`](UIElement.md#m-validateincomingroot-39) · [`ValidateOutgoingRoot`](UIElement.md#m-validateoutgoingroot-40)

<a id="m-reconcilesubroot-46"></a>

### `ReconcileSubroot`

```csharp
protected void ReconcileSubroot( UIContainer root, IReadOnlyList<UIElement> children, Action apply, Action rollback, Action commit, UIElement? namedElement = null, string? assignedName = null)
```

`Core/Elements/UIElement.cs` L485–510

Direct throws in source include `LogicalContractException`.

Local names in the expression or body  
[`SubrootOwner`](UIElement.md#m-subrootowner-32) · [`VerifyOwnershipMutation`](UIElement.md#m-verifyownershipmutation-38)

<a id="m-onsubrootdeferreddelete-47"></a>

### `OnSubrootDeferredDelete`

```csharp
protected virtual void OnSubrootDeferredDelete( UIContainer root, UIElement element)
```

`Core/Elements/UIElement.cs` L512–515

<a id="m-onsubrootacquisitionrelease-49"></a>

### `OnSubrootAcquisitionRelease`

```csharp
protected virtual void OnSubrootAcquisitionRelease( UIContainer root, UIElement element)
```

`Core/Elements/UIElement.cs` L539–546

Direct throws in source include `LogicalContractException`.

<a id="m-bounds-55"></a>

### `Bounds`

Nullable measured presentation information. Use LayoutBounds to declare intended layout.

The render rectangle transformed into XAML-root coordinates, or null when no representation is loaded. With simultaneous mounts, returns the most recently attached loaded representation.

```csharp
public Rect? Bounds { get; }
```

`Core/Elements/UIElement.cs` L633–655

Local names in the expression or body  
[`_nativeRepresentations`](UIElement.md#m-nativerepresentations-51) · [`VerifyAccess`](UIElement.md#m-verifyaccess-74)

<a id="m-ismounted-62"></a>

### `IsMounted`

A logical owner, an eligible node and a mounted presentation are different states. Check eligibility and native lifetime separately.

```csharp
public bool IsMounted { get; }
```

`Core/Elements/UIElement.cs` L678–679

Local names in the expression or body  
[`LogicalParent`](UIElement.md#m-logicalparent-36) · [`IsRootMounted`](UIElement.md#m-isrootmounted-61)

Expression  `IsRootMounted
        || LogicalParent?.IsMounted == true`

<a id="m-window-65"></a>

### `Window`

A FlowUI window can be absent for an integrated renderer root. Ordinary window layers need this association.

```csharp
public UIWindow? Window { get; }
```

`Core/Elements/UIElement.cs` L686–696

Local names in the expression or body  
[`SubrootOwner`](UIElement.md#m-subrootowner-32) · [`GetRoot`](UIElement.md#m-getroot-63) · [`OwningWindow`](UIElement.md#m-owningwindow-64)

<a id="m-application-66"></a>

### `Application`

```csharp
public UIApplication? Application { get; }
```

`Core/Elements/UIElement.cs` L698

Local names in the expression or body  
[`Window`](UIElement.md#m-window-65)

Expression  `Window?.Application`

<a id="m-invalidateconditions-67"></a>

### `InvalidateConditions`

Request reevaluation after changing external predicate inputs. Call outside evaluation.

```csharp
public void InvalidateConditions()
```

`Core/Elements/UIElement.cs` L700–706

Local names in the expression or body  
[`EvaluateIfMounted`](UIElement.md#m-evaluateifmounted-68) · [`VerifyAccess`](UIElement.md#m-verifyaccess-74)

<a id="m-verifyaccess-74"></a>

### `VerifyAccess`

```csharp
protected internal void VerifyAccess()
```

`Core/Elements/UIElement.cs` L775–788

Direct throws in source include `LogicalContractException`.

Local names in the expression or body  
[`OwnershipParent`](UIElement.md#m-ownershipparent-33) · [`_affinityLock`](UIElement.md#m-affinitylock-57) · [`_owningThread`](UIElement.md#m-owningthread-58)

<a id="m-remove-75"></a>

### `Remove`

Ask the owning container to remove the declaration. Check private-root and grid ownership before using it.

```csharp
public void Remove()
```

`Core/Elements/UIElement.cs` L790–799

Direct throws in source include `LogicalContractException`.

Local names in the expression or body  
[`SubrootOwner`](UIElement.md#m-subrootowner-32) · [`LogicalParent`](UIElement.md#m-logicalparent-36) · [`VerifyAccess`](UIElement.md#m-verifyaccess-74)

<a id="m-uielement-76"></a>

### `UIElement`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public UIElement(string? name = null)
```

`Core/Elements/UIElement.cs` L801–807

Local names in the expression or body  
[`Name`](UIElement.md#m-name-84)

<a id="m-createclone-77"></a>

### `CreateClone`

Return a fresh instance of the correct runtime type. Copy component state and leave shared framework metadata to the clone path.

```csharp
protected virtual UIElement CreateClone()
```

`Core/Elements/UIElement.cs` L809–813

Direct throws in source include `NotSupportedException`.

Local names in the expression or body  
[`Name`](UIElement.md#m-name-84)

<a id="m-name-84"></a>

### `Name`

Names identify slots within a parent. Prefer a name for structural replacement and a reference for value changes.

```csharp
public string? Name { get; set; }
```

`Core/Elements/UIElement.cs` L935–953

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`SubrootOwner`](UIElement.md#m-subrootowner-32) · [`LogicalParent`](UIElement.md#m-logicalparent-36) · [`VerifyAccess`](UIElement.md#m-verifyaccess-74) · [`_name`](UIElement.md#m-name-83) · [`OnPropertyChanged`](UIElement.md#m-onpropertychanged-90)

<a id="m-property-88"></a>

### `Property`

```csharp
protected UIProperty<T> Property<T>( string name, T value, Func<T, bool>? validate = null, Func<T, T>? coerce = null, Action<T>? onChanged = null)
```

`Core/Elements/UIElement.cs` L962–985

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`VerifyAccess`](UIElement.md#m-verifyaccess-74) · [`_propertyNames`](UIElement.md#m-propertynames-87)

<a id="m-onpropertychanged-90"></a>

### `OnPropertyChanged`

```csharp
protected void OnPropertyChanged( [CallerMemberName] string? propertyName = null)
```

`Core/Elements/UIElement.cs` L990–1015

Direct throws in source include `AggregateException`.

Local names in the expression or body  
[`PropertyChanged`](UIElement.md#m-propertychanged-1)

<a id="m-predicate-92"></a>

### `Predicate`

Assigning this property replaces the predicate. Use When to combine requirements.

Determines whether this element is eligible for rendering. A null predicate defaults to true.

```csharp
public Func<bool>? Predicate { get; set; }
```

`Core/Elements/UIElement.cs` L1028–1045

Local names in the expression or body  
[`EvaluateIfMounted`](UIElement.md#m-evaluateifmounted-68) · [`VerifyAccess`](UIElement.md#m-verifyaccess-74) · [`OnPropertyChanged`](UIElement.md#m-onpropertychanged-90) · [`_predicate`](UIElement.md#m-predicate-91)

<a id="m-evaluatepredicate-93"></a>

### `EvaluatePredicate`

```csharp
public bool EvaluatePredicate()
```

`Core/Elements/UIElement.cs` L1047

Local names in the expression or body  
[`Predicate`](UIElement.md#m-predicate-92)

<a id="m-iseligible-95"></a>

### `IsEligible`

Logical evaluation determines eligibility. An eligible element can still have no visual representation because an ancestor is absent.

```csharp
public bool IsEligible { get; }
```

`Core/Elements/UIElement.cs` L1051

Local names in the expression or body  
[`_isEligible`](UIElement.md#m-iseligible-94)

Expression  `_isEligible`

<a id="m-naturalbounds-102"></a>

### `NaturalBounds`

Accesses the natural-size definition for the current measurement pass.

```csharp
protected NaturalBoundsContext NaturalBounds { get; }
```

`Core/Elements/UIElement.cs` L1070–1081

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_naturalBoundsContext`](UIElement.md#m-naturalboundscontext-98) · [`_naturalBoundsAvailable`](UIElement.md#m-naturalboundsavailable-99) · [`_naturalBoundsScope`](UIElement.md#m-naturalboundsscope-100) · [`_isDefiningBounds`](UIElement.md#m-isdefiningbounds-101) · [`DefineBounds`](UIElement.md#m-definebounds-104)

<a id="m-definebounds-104"></a>

### `DefineBounds`

Override when the native natural baseline needs component knowledge. Use NaturalBounds during this callback only.

Optionally defines natural size before explicit spatial geometry is resolved.

```csharp
protected virtual void DefineBounds()
```

`Core/Elements/UIElement.cs` L1119–1120

<a id="m-layers-106"></a>

### `Layers`

Independent presentation roots owned by this component, outside its ordinary child layout.

```csharp
public UILayerCollection Layers { get; }
```

`Core/Elements/UILayerCollection.cs` L16–23

Local names in the expression or body  
[`VerifyAccess`](UIElement.md#m-verifyaccess-74) · [`_layers`](UIElement.md#m-layers-105)

<a id="m-layoutbounds-2"></a>

### `_layoutBounds`

```csharp
private BoundsDeclaration _layoutBounds
```

`Core/Elements/UIElement.cs` L22

<a id="m-explicitsolution-4"></a>

### `ExplicitSolution`

```csharp
internal SolutionDeclaration? ExplicitSolution { get; set; }
```

`Core/Elements/UIElement.cs` L63

<a id="m-tags-5"></a>

### `_tags`

```csharp
private HashSet<string>? _tags
```

`Core/Elements/UIElement.cs` L65

<a id="m-tagcollection-6"></a>

### `_tagCollection`

```csharp
private TagCollection? _tagCollection
```

`Core/Elements/UIElement.cs` L66

<a id="m-nativeconfigurations-11"></a>

### `_nativeConfigurations`

```csharp
private List<NativeConfiguration>? _nativeConfigurations
```

`Core/Elements/UIElement.cs` L126

<a id="m-addtemplateconfiguration-13"></a>

### `AddTemplateConfiguration`

```csharp
internal void AddTemplateConfiguration<T>( Action<T> configure, Func<UIElement, bool>? predicate = null)
```

`Core/Elements/UIElement.cs` L145–160

Local names in the expression or body  
[`_nativeConfigurations`](UIElement.md#m-nativeconfigurations-11) · [`VerifyAccess`](UIElement.md#m-verifyaccess-74) · [`Predicate`](UIElement.md#m-predicate-92)

<a id="m-applynativeconfigurations-14"></a>

### `ApplyNativeConfigurations`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
internal void ApplyNativeConfigurations(object control)
```

`Core/Elements/UIElement.cs` L162–164

```csharp
internal void ApplyNativeConfigurations(object control, Action<Action> registerCleanup)
```

`Core/Elements/UIElement.cs` L168–204

Local names in the expression or body  
[`PropertyChanged`](UIElement.md#m-propertychanged-1) · [`_nativeConfigurations`](UIElement.md#m-nativeconfigurations-11) · [`Predicate`](UIElement.md#m-predicate-92)

<a id="m-stylesheet-15"></a>

### `_stylesheet`

```csharp
private Stylesheet? _stylesheet
```

`Core/Elements/UIElement.cs` L206

<a id="m-declaredstylesheet-16"></a>

### `DeclaredStylesheet`

```csharp
internal Stylesheet? DeclaredStylesheet { get; }
```

`Core/Elements/UIElement.cs` L208

Local names in the expression or body  
[`_stylesheet`](UIElement.md#m-stylesheet-15)

Expression  `_stylesheet`

<a id="m-setstylesheet-17"></a>

### `SetStylesheet`

```csharp
internal void SetStylesheet(Stylesheet stylesheet)
```

`Core/Elements/UIElement.cs` L210–234

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_stylesheet`](UIElement.md#m-stylesheet-15) · [`LogicalParent`](UIElement.md#m-logicalparent-36) · [`IsMounted`](UIElement.md#m-ismounted-62) · [`VerifyAccess`](UIElement.md#m-verifyaccess-74)

<a id="m-resolvestylesheet-18"></a>

### `ResolveStylesheet`

```csharp
internal Stylesheet? ResolveStylesheet()
```

`Core/Elements/UIElement.cs` L236–249

Local names in the expression or body  
[`DeclaredStylesheet`](UIElement.md#m-declaredstylesheet-16) · [`SubrootOwner`](UIElement.md#m-subrootowner-32) · [`GetRoot`](UIElement.md#m-getroot-63) · [`OwningWindow`](UIElement.md#m-owningwindow-64) · [`Application`](UIElement.md#m-application-66)

<a id="m-templatescopes-19"></a>

### `_templateScopes`

```csharp
private Dictionary<Type, List<TemplateScopeConfiguration>>? _templateScopes
```

`Core/Elements/UIElement.cs` L256

<a id="m-addtemplatescope-20"></a>

### `AddTemplateScope`

```csharp
internal void AddTemplateScope<T>( Action<T> configure, Func<UIElement, bool>? predicate = null, string? templateName = null)
```

`Core/Elements/UIElement.cs` L258–276

Local names in the expression or body  
[`_templateScopes`](UIElement.md#m-templatescopes-19) · [`VerifyAccess`](UIElement.md#m-verifyaccess-74)

<a id="m-preparedstylesheet-21"></a>

### `_preparedStylesheet`

```csharp
private Action<object, Type>? _preparedStylesheet
```

`Core/Elements/UIElement.cs` L278

<a id="m-preparestylesheet-22"></a>

### `PrepareStylesheet`

```csharp
internal void PrepareStylesheet()
```

`Core/Elements/UIElement.cs` L280–281

Local names in the expression or body  
[`ResolveStylesheet`](UIElement.md#m-resolvestylesheet-18) · [`_preparedStylesheet`](UIElement.md#m-preparedstylesheet-21)

<a id="m-releasestylesheet-23"></a>

### `ReleaseStylesheet`

```csharp
internal void ReleaseStylesheet()
```

`Core/Elements/UIElement.cs` L283–284

Local names in the expression or body  
[`_preparedStylesheet`](UIElement.md#m-preparedstylesheet-21)

<a id="m-applytemplatescopes-24"></a>

### `ApplyTemplateScopes`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
internal void ApplyTemplateScopes<T>(T control)
```

`Core/Elements/UIElement.cs` L286–291

Local names in the expression or body  
[`_preparedStylesheet`](UIElement.md#m-preparedstylesheet-21)

```csharp
private void ApplyTemplateScopes<T>(T control, UIElement target)
```

`Core/Elements/UIElement.cs` L305–321

Local names in the expression or body  
[`_templateScopes`](UIElement.md#m-templatescopes-19) · [`OwnershipParent`](UIElement.md#m-ownershipparent-33) · [`Predicate`](UIElement.md#m-predicate-92)

<a id="m-capturetemplatescopes-25"></a>

### `CaptureTemplateScopes`

```csharp
internal Action<T> CaptureTemplateScopes<T>()
```

`Core/Elements/UIElement.cs` L295–303

Local names in the expression or body  
[`_preparedStylesheet`](UIElement.md#m-preparedstylesheet-21) · [`ApplyTemplateScopes`](UIElement.md#m-applytemplatescopes-24)

<a id="m-parent-26"></a>

### `_parent`

```csharp
private UIContainer? _parent
```

`Core/Elements/UIElement.cs` L323

<a id="m-ownedroots-27"></a>

### `_ownedRoots`

```csharp
private List<UIElement>? _ownedRoots
```

`Core/Elements/UIElement.cs` L325

Local names in the expression or body  
[`UIElement`](UIElement.md#m-uielement-76)

<a id="m-ownedroots-28"></a>

### `OwnedRoots`

```csharp
internal IReadOnlyList<UIElement> OwnedRoots { get; }
```

`Core/Elements/UIElement.cs` L326–327

Local names in the expression or body  
[`UIElement`](UIElement.md#m-uielement-76)

<a id="m-layerreservation-29"></a>

### `LayerReservation`

```csharp
internal UILayer? LayerReservation { get; private set; }
```

`Core/Elements/UIElement.cs` L328

<a id="m-reservelayerroot-30"></a>

### `ReserveLayerRoot`

```csharp
internal void ReserveLayerRoot(UILayer layer)
```

`Core/Elements/UIElement.cs` L330–338

Direct throws in source include `LogicalContractException`.

Local names in the expression or body  
[`LayerReservation`](UIElement.md#m-layerreservation-29) · [`SubrootOwner`](UIElement.md#m-subrootowner-32) · [`LogicalParent`](UIElement.md#m-logicalparent-36) · [`VerifyOwnershipMutation`](UIElement.md#m-verifyownershipmutation-38) · [`_mountCount`](UIElement.md#m-mountcount-59) · [`IsMounted`](UIElement.md#m-ismounted-62) · [`OwningWindow`](UIElement.md#m-owningwindow-64) · [`VerifySubtreeAccess`](UIElement.md#m-verifysubtreeaccess-73)

<a id="m-releaselayerroot-31"></a>

### `ReleaseLayerRoot`

```csharp
internal void ReleaseLayerRoot(UILayer layer)
```

`Core/Elements/UIElement.cs` L340–346

Direct throws in source include `LogicalContractException`.

Local names in the expression or body  
[`LayerReservation`](UIElement.md#m-layerreservation-29) · [`SubrootOwner`](UIElement.md#m-subrootowner-32) · [`IsMounted`](UIElement.md#m-ismounted-62) · [`VerifyAccess`](UIElement.md#m-verifyaccess-74)

<a id="m-subrootowner-32"></a>

### `SubrootOwner`

```csharp
internal UIElement? SubrootOwner { get; private set; }
```

`Core/Elements/UIElement.cs` L348

<a id="m-ownershipparent-33"></a>

### `OwnershipParent`

```csharp
internal UIElement? OwnershipParent { get; }
```

`Core/Elements/UIElement.cs` L350–351

Local names in the expression or body  
[`SubrootOwner`](UIElement.md#m-subrootowner-32) · [`LogicalParent`](UIElement.md#m-logicalparent-36)

Expression  `LogicalParent ?? SubrootOwner`

<a id="m-ownershipversion-34"></a>

### `OwnershipVersion`

```csharp
internal long OwnershipVersion { get; private set; }
```

`Core/Elements/UIElement.cs` L353

<a id="m-logicalparent-36"></a>

### `LogicalParent`

```csharp
internal UIContainer? LogicalParent { get; set; }
```

`Core/Elements/UIElement.cs` L360–373

Local names in the expression or body  
[`_parent`](UIElement.md#m-parent-26) · [`OwnershipVersion`](UIElement.md#m-ownershipversion-34)

<a id="m-restoreownership-37"></a>

### `RestoreOwnership`

```csharp
internal void RestoreOwnership(UIContainer? parent, long ownershipVersion)
```

`Core/Elements/UIElement.cs` L375–379

Local names in the expression or body  
[`_parent`](UIElement.md#m-parent-26) · [`OwnershipVersion`](UIElement.md#m-ownershipversion-34)

<a id="m-verifyownershipmutation-38"></a>

### `VerifyOwnershipMutation`

```csharp
private void VerifyOwnershipMutation()
```

`Core/Elements/UIElement.cs` L381–387

Local names in the expression or body  
[`VerifyAccess`](UIElement.md#m-verifyaccess-74)

<a id="m-validateincomingroot-39"></a>

### `ValidateIncomingRoot`

```csharp
private void ValidateIncomingRoot(UIElement root, UILayer? layer = null)
```

`Core/Elements/UIElement.cs` L389–416

Direct throws in source include `LogicalContractException`.

Local names in the expression or body  
[`LayerReservation`](UIElement.md#m-layerreservation-29) · [`SubrootOwner`](UIElement.md#m-subrootowner-32) · [`OwnershipParent`](UIElement.md#m-ownershipparent-33) · [`LogicalParent`](UIElement.md#m-logicalparent-36) · [`_mountCount`](UIElement.md#m-mountcount-59) · [`IsMounted`](UIElement.md#m-ismounted-62) · [`OwningWindow`](UIElement.md#m-owningwindow-64) · [`VerifySubtreeAccess`](UIElement.md#m-verifysubtreeaccess-73) · [`UIElement`](UIElement.md#m-uielement-76)

<a id="m-validateoutgoingroot-40"></a>

### `ValidateOutgoingRoot`

```csharp
private void ValidateOutgoingRoot(UIElement root)
```

`Core/Elements/UIElement.cs` L418–431

Direct throws in source include `LogicalContractException`.

Local names in the expression or body  
[`SubrootOwner`](UIElement.md#m-subrootowner-32) · [`_mountCount`](UIElement.md#m-mountcount-59) · [`IsMounted`](UIElement.md#m-ismounted-62) · [`VerifySubtreeAccess`](UIElement.md#m-verifysubtreeaccess-73)

<a id="m-acquirelayersubroot-42"></a>

### `AcquireLayerSubroot`

```csharp
internal void AcquireLayerSubroot(UIElement root, UILayer layer)
```

`Core/Elements/UIElement.cs` L435–436

Local names in the expression or body  
[`AcquireSubrootCore`](UIElement.md#m-acquiresubrootcore-43)

<a id="m-acquiresubrootcore-43"></a>

### `AcquireSubrootCore`

```csharp
private void AcquireSubrootCore(UIElement root, UILayer? layer)
```

`Core/Elements/UIElement.cs` L438–448

Local names in the expression or body  
[`_ownedRoots`](UIElement.md#m-ownedroots-27) · [`SubrootOwner`](UIElement.md#m-subrootowner-32) · [`OwnershipVersion`](UIElement.md#m-ownershipversion-34) · [`VerifyOwnershipMutation`](UIElement.md#m-verifyownershipmutation-38) · [`ValidateIncomingRoot`](UIElement.md#m-validateincomingroot-39)

<a id="m-requestsubrootdeferreddelete-48"></a>

### `RequestSubrootDeferredDelete`

```csharp
internal void RequestSubrootDeferredDelete( UIContainer root, UIElement element)
```

`Core/Elements/UIElement.cs` L517–537

Local names in the expression or body  
[`LayerReservation`](UIElement.md#m-layerreservation-29) · [`SubrootOwner`](UIElement.md#m-subrootowner-32) · [`LogicalParent`](UIElement.md#m-logicalparent-36) · [`ReconcileSubroot`](UIElement.md#m-reconcilesubroot-46) · [`OnSubrootDeferredDelete`](UIElement.md#m-onsubrootdeferreddelete-47) · [`VerifyAccess`](UIElement.md#m-verifyaccess-74) · [`Remove`](UIElement.md#m-remove-75) · [`UIElement`](UIElement.md#m-uielement-76)

<a id="m-requestsubrootacquisitionrelease-50"></a>

### `RequestSubrootAcquisitionRelease`

```csharp
internal void RequestSubrootAcquisitionRelease( UIContainer root, UIElement element)
```

`Core/Elements/UIElement.cs` L548–563

Direct throws in source include `LogicalContractException`.

Local names in the expression or body  
[`SubrootOwner`](UIElement.md#m-subrootowner-32) · [`LogicalParent`](UIElement.md#m-logicalparent-36) · [`VerifyOwnershipMutation`](UIElement.md#m-verifyownershipmutation-38) · [`OnSubrootAcquisitionRelease`](UIElement.md#m-onsubrootacquisitionrelease-49)

<a id="m-nativerepresentations-51"></a>

### `_nativeRepresentations`

```csharp
private List<NativePresentation>? _nativeRepresentations
```

`Core/Elements/UIElement.cs` L568

<a id="m-registernativerepresentation-52"></a>

### `RegisterNativeRepresentation`

```csharp
internal void RegisterNativeRepresentation( FrameworkElement native, object scope, Action invalidateBounds)
```

`Core/Elements/UIElement.cs` L570–583

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_nativeRepresentations`](UIElement.md#m-nativerepresentations-51) · [`VerifyAccess`](UIElement.md#m-verifyaccess-74)

<a id="m-unregisternativerepresentation-53"></a>

### `UnregisterNativeRepresentation`

```csharp
internal void UnregisterNativeRepresentation(FrameworkElement native, object scope)
```

`Core/Elements/UIElement.cs` L585–594

Local names in the expression or body  
[`_nativeRepresentations`](UIElement.md#m-nativerepresentations-51) · [`VerifyAccess`](UIElement.md#m-verifyaccess-74)

<a id="m-measurecontribution-54"></a>

### `MeasureContribution`

```csharp
internal Size MeasureContribution(Size available, object? scope = null)
```

`Core/Elements/UIElement.cs` L596–621

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_nativeRepresentations`](UIElement.md#m-nativerepresentations-51) · [`VerifyAccess`](UIElement.md#m-verifyaccess-74)

<a id="m-findloadednative-56"></a>

### `FindLoadedNative`

```csharp
internal FrameworkElement? FindLoadedNative(XamlRoot root)
```

`Core/Elements/UIElement.cs` L657–668

Local names in the expression or body  
[`_nativeRepresentations`](UIElement.md#m-nativerepresentations-51) · [`VerifyAccess`](UIElement.md#m-verifyaccess-74)

<a id="m-affinitylock-57"></a>

### `_affinityLock`

```csharp
private readonly object _affinityLock
```

`Core/Elements/UIElement.cs` L670

<a id="m-owningthread-58"></a>

### `_owningThread`

```csharp
private int? _owningThread
```

`Core/Elements/UIElement.cs` L672

<a id="m-mountcount-59"></a>

### `_mountCount`

```csharp
private int _mountCount
```

`Core/Elements/UIElement.cs` L673

<a id="m-rootmountcount-60"></a>

### `_rootMountCount`

```csharp
private int _rootMountCount
```

`Core/Elements/UIElement.cs` L674

<a id="m-isrootmounted-61"></a>

### `IsRootMounted`

```csharp
internal bool IsRootMounted { get; }
```

`Core/Elements/UIElement.cs` L676

Local names in the expression or body  
[`_rootMountCount`](UIElement.md#m-rootmountcount-60)

Expression  `_rootMountCount > 0`

<a id="m-getroot-63"></a>

### `GetRoot`

```csharp
internal UIElement GetRoot()
```

`Core/Elements/UIElement.cs` L681–682

Local names in the expression or body  
[`LogicalParent`](UIElement.md#m-logicalparent-36)

<a id="m-owningwindow-64"></a>

### `OwningWindow`

```csharp
internal UIWindow? OwningWindow { get; set; }
```

`Core/Elements/UIElement.cs` L684

<a id="m-evaluateifmounted-68"></a>

### `EvaluateIfMounted`

```csharp
internal void EvaluateIfMounted(Action? rollback = null, Action? commit = null)
```

`Core/Elements/UIElement.cs` L708–714

Local names in the expression or body  
[`IsMounted`](UIElement.md#m-ismounted-62) · [`GetRoot`](UIElement.md#m-getroot-63)

<a id="m-acquirerootmount-69"></a>

### `AcquireRootMount`

```csharp
internal void AcquireRootMount()
```

`Core/Elements/UIElement.cs` L716–720

Local names in the expression or body  
[`_rootMountCount`](UIElement.md#m-rootmountcount-60) · [`AcquireThreadAffinity`](UIElement.md#m-acquirethreadaffinity-71)

<a id="m-releaserootmount-70"></a>

### `ReleaseRootMount`

```csharp
internal void ReleaseRootMount()
```

`Core/Elements/UIElement.cs` L722–730

Local names in the expression or body  
[`_rootMountCount`](UIElement.md#m-rootmountcount-60) · [`ReleaseThreadAffinity`](UIElement.md#m-releasethreadaffinity-72) · [`VerifyAccess`](UIElement.md#m-verifyaccess-74)

<a id="m-acquirethreadaffinity-71"></a>

### `AcquireThreadAffinity`

```csharp
internal void AcquireThreadAffinity()
```

`Core/Elements/UIElement.cs` L732–741

Local names in the expression or body  
[`_affinityLock`](UIElement.md#m-affinitylock-57) · [`_owningThread`](UIElement.md#m-owningthread-58) · [`_mountCount`](UIElement.md#m-mountcount-59) · [`VerifyAccess`](UIElement.md#m-verifyaccess-74)

<a id="m-releasethreadaffinity-72"></a>

### `ReleaseThreadAffinity`

```csharp
internal void ReleaseThreadAffinity()
```

`Core/Elements/UIElement.cs` L743–756

Local names in the expression or body  
[`_affinityLock`](UIElement.md#m-affinitylock-57) · [`_owningThread`](UIElement.md#m-owningthread-58) · [`_mountCount`](UIElement.md#m-mountcount-59) · [`VerifyAccess`](UIElement.md#m-verifyaccess-74)

<a id="m-verifysubtreeaccess-73"></a>

### `VerifySubtreeAccess`

```csharp
internal void VerifySubtreeAccess()
```

`Core/Elements/UIElement.cs` L758–773

Local names in the expression or body  
[`_ownedRoots`](UIElement.md#m-ownedroots-27) · [`VerifyAccess`](UIElement.md#m-verifyaccess-74) · [`UIElement`](UIElement.md#m-uielement-76)

<a id="m-clonedepth-78"></a>

### `_cloneDepth`

```csharp
[ThreadStatic] private static int _cloneDepth
```

`Core/Elements/UIElement.cs` L815

<a id="m-clonecontainslayers-79"></a>

### `_cloneContainsLayers`

```csharp
[ThreadStatic] private static bool _cloneContainsLayers
```

`Core/Elements/UIElement.cs` L816

<a id="m-clonecore-80"></a>

### `CloneCore`

```csharp
internal UIElement CloneCore()
```

`Core/Elements/UIElement.cs` L818–855

Local names in the expression or body  
[`VerifySubtreeAccess`](UIElement.md#m-verifysubtreeaccess-73) · [`CreateClone`](UIElement.md#m-createclone-77) · [`_cloneDepth`](UIElement.md#m-clonedepth-78) · [`_cloneContainsLayers`](UIElement.md#m-clonecontainslayers-79) · [`ValidateClone`](UIElement.md#m-validateclone-81) · [`CopyDeclarationsTo`](UIElement.md#m-copydeclarationsto-82) · [`_layers`](UIElement.md#m-layers-105) · [`Layers`](UIElement.md#m-layers-106)

<a id="m-validateclone-81"></a>

### `ValidateClone`

```csharp
private void ValidateClone(UIElement clone)
```

`Core/Elements/UIElement.cs` L857–888

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`LayerReservation`](UIElement.md#m-layerreservation-29) · [`SubrootOwner`](UIElement.md#m-subrootowner-32) · [`LogicalParent`](UIElement.md#m-logicalparent-36) · [`_owningThread`](UIElement.md#m-owningthread-58) · [`_mountCount`](UIElement.md#m-mountcount-59) · [`IsMounted`](UIElement.md#m-ismounted-62) · [`OwningWindow`](UIElement.md#m-owningwindow-64) · [`VerifyAccess`](UIElement.md#m-verifyaccess-74)

<a id="m-copydeclarationsto-82"></a>

### `CopyDeclarationsTo`

```csharp
private void CopyDeclarationsTo(UIElement clone)
```

`Core/Elements/UIElement.cs` L890–932

Local names in the expression or body  
[`_layoutBounds`](UIElement.md#m-layoutbounds-2) · [`ExplicitSolution`](UIElement.md#m-explicitsolution-4) · [`_tags`](UIElement.md#m-tags-5) · [`_nativeConfigurations`](UIElement.md#m-nativeconfigurations-11) · [`_stylesheet`](UIElement.md#m-stylesheet-15) · [`_templateScopes`](UIElement.md#m-templatescopes-19) · [`_name`](UIElement.md#m-name-83) · [`_predicate`](UIElement.md#m-predicate-91)

<a id="m-name-83"></a>

### `_name`

```csharp
private string? _name
```

`Core/Elements/UIElement.cs` L934

<a id="m-setnamesilently-85"></a>

### `SetNameSilently`

```csharp
internal void SetNameSilently(string? name)
```

`Core/Elements/UIElement.cs` L955

Local names in the expression or body  
[`_name`](UIElement.md#m-name-83)

<a id="m-notifynamechanged-86"></a>

### `NotifyNameChanged`

```csharp
internal void NotifyNameChanged()
```

`Core/Elements/UIElement.cs` L957–958

Local names in the expression or body  
[`Name`](UIElement.md#m-name-84) · [`OnPropertyChanged`](UIElement.md#m-onpropertychanged-90)

<a id="m-propertynames-87"></a>

### `_propertyNames`

```csharp
private HashSet<string>? _propertyNames
```

`Core/Elements/UIElement.cs` L960

<a id="m-notifypropertychanged-89"></a>

### `NotifyPropertyChanged`

```csharp
internal void NotifyPropertyChanged(string propertyName)
```

`Core/Elements/UIElement.cs` L987–988

Local names in the expression or body  
[`OnPropertyChanged`](UIElement.md#m-onpropertychanged-90)

<a id="m-predicate-91"></a>

### `_predicate`

```csharp
private Func<bool>? _predicate
```

`Core/Elements/UIElement.cs` L1017

<a id="m-iseligible-94"></a>

### `_isEligible`

```csharp
private bool _isEligible
```

`Core/Elements/UIElement.cs` L1049

<a id="m-seteligibility-96"></a>

### `SetEligibility`

```csharp
internal void SetEligibility(bool value)
```

`Core/Elements/UIElement.cs` L1053–1057

Local names in the expression or body  
[`VerifyAccess`](UIElement.md#m-verifyaccess-74) · [`_isEligible`](UIElement.md#m-iseligible-94)

<a id="m-notifyeligibilitychanged-97"></a>

### `NotifyEligibilityChanged`

```csharp
internal void NotifyEligibilityChanged()
```

`Core/Elements/UIElement.cs` L1059–1060

Local names in the expression or body  
[`OnPropertyChanged`](UIElement.md#m-onpropertychanged-90) · [`IsEligible`](UIElement.md#m-iseligible-95)

<a id="m-naturalboundscontext-98"></a>

### `_naturalBoundsContext`

```csharp
private NaturalBoundsContext? _naturalBoundsContext
```

`Core/Elements/UIElement.cs` L1062

<a id="m-naturalboundsavailable-99"></a>

### `_naturalBoundsAvailable`

```csharp
private Size _naturalBoundsAvailable
```

`Core/Elements/UIElement.cs` L1064

<a id="m-naturalboundsscope-100"></a>

### `_naturalBoundsScope`

```csharp
private object? _naturalBoundsScope
```

`Core/Elements/UIElement.cs` L1065

<a id="m-isdefiningbounds-101"></a>

### `_isDefiningBounds`

```csharp
private bool _isDefiningBounds
```

`Core/Elements/UIElement.cs` L1067

<a id="m-measurenaturalbounds-103"></a>

### `MeasureNaturalBounds`

```csharp
internal Size MeasureNaturalBounds( Size available, Func<Size, Size> original, object? scope = null)
```

`Core/Elements/UIElement.cs` L1083–1115

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_naturalBoundsContext`](UIElement.md#m-naturalboundscontext-98) · [`_naturalBoundsAvailable`](UIElement.md#m-naturalboundsavailable-99) · [`_naturalBoundsScope`](UIElement.md#m-naturalboundsscope-100) · [`_isDefiningBounds`](UIElement.md#m-isdefiningbounds-101) · [`DefineBounds`](UIElement.md#m-definebounds-104)

<a id="m-layers-105"></a>

### `_layers`

```csharp
private UILayerCollection? _layers
```

`Core/Elements/UILayerCollection.cs` L13

<a id="m-existinglayers-107"></a>

### `ExistingLayers`

```csharp
internal UILayerCollection? ExistingLayers { get; }
```

`Core/Elements/UILayerCollection.cs` L25

Local names in the expression or body  
[`_layers`](UIElement.md#m-layers-105)

Expression  `_layers`

<a id="m-attachlayerpresentation-108"></a>

### `AttachLayerPresentation`

```csharp
internal void AttachLayerPresentation(FrameworkElement native, object scope)
```

`Core/Elements/UILayerCollection.cs` L27–33

Direct throws in source include `LogicalContractException`.

Local names in the expression or body  
[`_nativeRepresentations`](UIElement.md#m-nativerepresentations-51) · [`Window`](UIElement.md#m-window-65) · [`_layers`](UIElement.md#m-layers-105)

<a id="m-attachexistinglayerpresentation-109"></a>

### `AttachExistingLayerPresentation`

```csharp
internal void AttachExistingLayerPresentation()
```

`Core/Elements/UILayerCollection.cs` L35–42

Direct throws in source include `LogicalContractException`.

Local names in the expression or body  
[`_nativeRepresentations`](UIElement.md#m-nativerepresentations-51) · [`Window`](UIElement.md#m-window-65) · [`AttachLayerPresentation`](UIElement.md#m-attachlayerpresentation-108)

<a id="m-releaselayersubroot-110"></a>

### `ReleaseLayerSubroot`

```csharp
internal void ReleaseLayerSubroot(UIElement root, UILayer layer)
```

`Core/Elements/UILayerCollection.cs` L44–49

Direct throws in source include `LogicalContractException`.

Local names in the expression or body  
[`LayerReservation`](UIElement.md#m-layerreservation-29) · [`ReleaseSubroot`](UIElement.md#m-releasesubroot-44)
