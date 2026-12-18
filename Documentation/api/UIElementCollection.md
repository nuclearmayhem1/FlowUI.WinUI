# `UIElementCollection`

[Index](../Index.md) · [All types](../Glossary.md) · [Represent collections](../topics/collections.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Guards ownership and structural mutation and publishes committed changes.

## Declaration

```csharp
public class UIElementCollection : ObservableCollection<UIElement>
```

`Core/Elements/UIElementCollection.cs` L11–831

**Types named in signatures**  
[`UIContainer`](UIContainer.md) · [`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`UIElementCollection`](UIElementCollection.md#m-uielementcollection-2) · [`CollectionChanged`](UIElementCollection.md#m-collectionchanged-6) · [`PropertyChanged`](UIElementCollection.md#m-propertychanged-7) · [`OnCollectionChanged`](UIElementCollection.md#m-oncollectionchanged-13) · [`OnPropertyChanged`](UIElementCollection.md#m-onpropertychanged-14) · [`InsertItem`](UIElementCollection.md#m-insertitem-16) · [`SetItem`](UIElementCollection.md#m-setitem-18) · [`RemoveItem`](UIElementCollection.md#m-removeitem-19) · [`ClearItems`](UIElementCollection.md#m-clearitems-20) · [`MoveItem`](UIElementCollection.md#m-moveitem-21)

**Implementation**  
[`_owner`](UIElementCollection.md#m-owner-1) · [`VerifyStructuralAuthority`](UIElementCollection.md#m-verifystructuralauthority-3) · [`PrevalidateComposition`](UIElementCollection.md#m-prevalidatecomposition-4) · [`SetNamedElement`](UIElementCollection.md#m-setnamedelement-5) · [`_isPublishing`](UIElementCollection.md#m-ispublishing-8) · [`_isReconciling`](UIElementCollection.md#m-isreconciling-9) · [`_isApplyingReconciliation`](UIElementCollection.md#m-isapplyingreconciliation-10) · [`VerifyNotApplyingReconciliation`](UIElementCollection.md#m-verifynotapplyingreconciliation-11) · [`VerifyNotPublishing`](UIElementCollection.md#m-verifynotpublishing-12) · [`PublishMutation`](UIElementCollection.md#m-publishmutation-15) · [`InsertCommitted`](UIElementCollection.md#m-insertcommitted-17) · [`Reconcile`](UIElementCollection.md#m-reconcile-22) · [`ReconcileCore`](UIElementCollection.md#m-reconcilecore-23) · [`Transfer`](UIElementCollection.md#m-transfer-24) · [`Validate`](UIElementCollection.md#m-validate-25) · [`ValidateOwnership`](UIElementCollection.md#m-validateownership-26) · [`ValidateName`](UIElementCollection.md#m-validatename-27)

<a id="m-uielementcollection-2"></a>

### `UIElementCollection`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public UIElementCollection(UIContainer owner)
```

`Core/Elements/UIElementCollection.cs` L15

Local names in the expression or body  
[`_owner`](UIElementCollection.md#m-owner-1)

<a id="m-collectionchanged-6"></a>

### `CollectionChanged`

```csharp
public override event NotifyCollectionChangedEventHandler? CollectionChanged
```

`Core/Elements/UIElementCollection.cs` L140

<a id="m-propertychanged-7"></a>

### `PropertyChanged`

```csharp
protected override event PropertyChangedEventHandler? PropertyChanged
```

`Core/Elements/UIElementCollection.cs` L142

<a id="m-oncollectionchanged-13"></a>

### `OnCollectionChanged`

```csharp
protected override void OnCollectionChanged( NotifyCollectionChangedEventArgs e)
```

`Core/Elements/UIElementCollection.cs` L172–199

Direct throws in source include `AggregateException`.

Local names in the expression or body  
[`CollectionChanged`](UIElementCollection.md#m-collectionchanged-6)

<a id="m-onpropertychanged-14"></a>

### `OnPropertyChanged`

```csharp
protected override void OnPropertyChanged( PropertyChangedEventArgs e)
```

`Core/Elements/UIElementCollection.cs` L201–225

Direct throws in source include `AggregateException`.

Local names in the expression or body  
[`PropertyChanged`](UIElementCollection.md#m-propertychanged-7)

<a id="m-insertitem-16"></a>

### `InsertItem`

```csharp
protected override void InsertItem(int index, UIElement item)
```

`Core/Elements/UIElementCollection.cs` L267

Local names in the expression or body  
[`InsertCommitted`](UIElementCollection.md#m-insertcommitted-17)

<a id="m-setitem-18"></a>

### `SetItem`

```csharp
protected override void SetItem(int index, UIElement item)
```

`Core/Elements/UIElementCollection.cs` L308–355

Direct throws in source include `ArgumentOutOfRangeException`.

Local names in the expression or body  
[`_owner`](UIElementCollection.md#m-owner-1) · [`VerifyStructuralAuthority`](UIElementCollection.md#m-verifystructuralauthority-3) · [`VerifyNotPublishing`](UIElementCollection.md#m-verifynotpublishing-12) · [`PublishMutation`](UIElementCollection.md#m-publishmutation-15) · [`Validate`](UIElementCollection.md#m-validate-25)

<a id="m-removeitem-19"></a>

### `RemoveItem`

```csharp
protected override void RemoveItem(int index)
```

`Core/Elements/UIElementCollection.cs` L357–392

Direct throws in source include `ArgumentOutOfRangeException`.

Local names in the expression or body  
[`_owner`](UIElementCollection.md#m-owner-1) · [`VerifyStructuralAuthority`](UIElementCollection.md#m-verifystructuralauthority-3) · [`VerifyNotPublishing`](UIElementCollection.md#m-verifynotpublishing-12) · [`PublishMutation`](UIElementCollection.md#m-publishmutation-15)

<a id="m-clearitems-20"></a>

### `ClearItems`

```csharp
protected override void ClearItems()
```

`Core/Elements/UIElementCollection.cs` L394–435

Local names in the expression or body  
[`_owner`](UIElementCollection.md#m-owner-1) · [`VerifyStructuralAuthority`](UIElementCollection.md#m-verifystructuralauthority-3) · [`VerifyNotPublishing`](UIElementCollection.md#m-verifynotpublishing-12) · [`PublishMutation`](UIElementCollection.md#m-publishmutation-15)

<a id="m-moveitem-21"></a>

### `MoveItem`

```csharp
protected override void MoveItem(int oldIndex, int newIndex)
```

`Core/Elements/UIElementCollection.cs` L437–474

Direct throws in source include `ArgumentOutOfRangeException`.

Local names in the expression or body  
[`_owner`](UIElementCollection.md#m-owner-1) · [`VerifyStructuralAuthority`](UIElementCollection.md#m-verifystructuralauthority-3) · [`VerifyNotPublishing`](UIElementCollection.md#m-verifynotpublishing-12) · [`PublishMutation`](UIElementCollection.md#m-publishmutation-15)

<a id="m-owner-1"></a>

### `_owner`

```csharp
private readonly UIContainer _owner
```

`Core/Elements/UIElementCollection.cs` L13

<a id="m-verifystructuralauthority-3"></a>

### `VerifyStructuralAuthority`

```csharp
private void VerifyStructuralAuthority(UIElement? authority = null)
```

`Core/Elements/UIElementCollection.cs` L17–23

Direct throws in source include `LogicalContractException`.

Local names in the expression or body  
[`_owner`](UIElementCollection.md#m-owner-1)

<a id="m-prevalidatecomposition-4"></a>

### `PrevalidateComposition`

```csharp
internal void PrevalidateComposition(int? index, string? name)
```

`Core/Elements/UIElementCollection.cs` L25–35

Direct throws in source include `ArgumentOutOfRangeException`.

Local names in the expression or body  
[`_owner`](UIElementCollection.md#m-owner-1) · [`VerifyStructuralAuthority`](UIElementCollection.md#m-verifystructuralauthority-3) · [`VerifyNotPublishing`](UIElementCollection.md#m-verifynotpublishing-12)

<a id="m-setnamedelement-5"></a>

### `SetNamedElement`

```csharp
internal void SetNamedElement(string name, UIElement element, Action? committed = null)
```

`Core/Elements/UIElementCollection.cs` L37–138

Direct throws in source include `AggregateException`.

Local names in the expression or body  
[`_owner`](UIElementCollection.md#m-owner-1) · [`VerifyStructuralAuthority`](UIElementCollection.md#m-verifystructuralauthority-3) · [`VerifyNotPublishing`](UIElementCollection.md#m-verifynotpublishing-12) · [`PublishMutation`](UIElementCollection.md#m-publishmutation-15) · [`ValidateOwnership`](UIElementCollection.md#m-validateownership-26) · [`ValidateName`](UIElementCollection.md#m-validatename-27)

<a id="m-ispublishing-8"></a>

### `_isPublishing`

```csharp
private bool _isPublishing
```

`Core/Elements/UIElementCollection.cs` L144

<a id="m-isreconciling-9"></a>

### `_isReconciling`

```csharp
private bool _isReconciling
```

`Core/Elements/UIElementCollection.cs` L146

<a id="m-isapplyingreconciliation-10"></a>

### `_isApplyingReconciliation`

```csharp
[ThreadStatic] private static bool _isApplyingReconciliation
```

`Core/Elements/UIElementCollection.cs` L148–149

<a id="m-verifynotapplyingreconciliation-11"></a>

### `VerifyNotApplyingReconciliation`

```csharp
internal static void VerifyNotApplyingReconciliation()
```

`Core/Elements/UIElementCollection.cs` L151–156

Direct throws in source include `LogicalContractException`.

Local names in the expression or body  
[`_isApplyingReconciliation`](UIElementCollection.md#m-isapplyingreconciliation-10)

<a id="m-verifynotpublishing-12"></a>

### `VerifyNotPublishing`

```csharp
private void VerifyNotPublishing()
```

`Core/Elements/UIElementCollection.cs` L158–170

Direct throws in source include `LogicalContractException`.

Local names in the expression or body  
[`_isPublishing`](UIElementCollection.md#m-ispublishing-8) · [`_isReconciling`](UIElementCollection.md#m-isreconciling-9) · [`VerifyNotApplyingReconciliation`](UIElementCollection.md#m-verifynotapplyingreconciliation-11)

<a id="m-publishmutation-15"></a>

### `PublishMutation`

```csharp
private void PublishMutation( NotifyCollectionChangedEventArgs args, bool countChanged)
```

`Core/Elements/UIElementCollection.cs` L227–265

Direct throws in source include `AggregateException`.

Local names in the expression or body  
[`_isPublishing`](UIElementCollection.md#m-ispublishing-8) · [`OnCollectionChanged`](UIElementCollection.md#m-oncollectionchanged-13) · [`OnPropertyChanged`](UIElementCollection.md#m-onpropertychanged-14)

<a id="m-insertcommitted-17"></a>

### `InsertCommitted`

```csharp
internal void InsertCommitted(int index, UIElement item, Action? committed = null)
```

`Core/Elements/UIElementCollection.cs` L269–306

Direct throws in source include `ArgumentOutOfRangeException`.

Local names in the expression or body  
[`_owner`](UIElementCollection.md#m-owner-1) · [`VerifyStructuralAuthority`](UIElementCollection.md#m-verifystructuralauthority-3) · [`VerifyNotPublishing`](UIElementCollection.md#m-verifynotpublishing-12) · [`PublishMutation`](UIElementCollection.md#m-publishmutation-15) · [`Validate`](UIElementCollection.md#m-validate-25)

<a id="m-reconcile-22"></a>

### `Reconcile`

```csharp
internal void Reconcile( IReadOnlyList<UIElement> children, Action apply, Action rollback, Action commit, UIElement? namedElement = null, string? assignedName = null, UIElement? authority = null, Action? committed = null)
```

`Core/Elements/UIElementCollection.cs` L476–514

Local names in the expression or body  
[`_owner`](UIElementCollection.md#m-owner-1) · [`VerifyStructuralAuthority`](UIElementCollection.md#m-verifystructuralauthority-3) · [`_isReconciling`](UIElementCollection.md#m-isreconciling-9) · [`_isApplyingReconciliation`](UIElementCollection.md#m-isapplyingreconciliation-10) · [`VerifyNotPublishing`](UIElementCollection.md#m-verifynotpublishing-12) · [`ReconcileCore`](UIElementCollection.md#m-reconcilecore-23)

<a id="m-reconcilecore-23"></a>

### `ReconcileCore`

```csharp
private void ReconcileCore( IReadOnlyList<UIElement> children, Action apply, Action rollback, Action commit, UIElement? namedElement, string? assignedName, Action? committed)
```

`Core/Elements/UIElementCollection.cs` L516–695

Direct throws in source include `LogicalContractException`, `AggregateException`.

Local names in the expression or body  
[`_owner`](UIElementCollection.md#m-owner-1) · [`_isApplyingReconciliation`](UIElementCollection.md#m-isapplyingreconciliation-10) · [`PublishMutation`](UIElementCollection.md#m-publishmutation-15) · [`ValidateOwnership`](UIElementCollection.md#m-validateownership-26)

<a id="m-transfer-24"></a>

### `Transfer`

```csharp
internal void Transfer( UIElement element, UIElementCollection destination, int? index = null)
```

`Core/Elements/UIElementCollection.cs` L697–773

Direct throws in source include `LogicalContractException`, `ArgumentOutOfRangeException`, `AggregateException`.

Local names in the expression or body  
[`_owner`](UIElementCollection.md#m-owner-1) · [`VerifyStructuralAuthority`](UIElementCollection.md#m-verifystructuralauthority-3) · [`VerifyNotPublishing`](UIElementCollection.md#m-verifynotpublishing-12) · [`ValidateOwnership`](UIElementCollection.md#m-validateownership-26) · [`ValidateName`](UIElementCollection.md#m-validatename-27)

<a id="m-validate-25"></a>

### `Validate`

```csharp
internal void Validate(UIElement element, UIElement? replacing = null)
```

`Core/Elements/UIElementCollection.cs` L775–780

Local names in the expression or body  
[`_owner`](UIElementCollection.md#m-owner-1) · [`ValidateOwnership`](UIElementCollection.md#m-validateownership-26) · [`ValidateName`](UIElementCollection.md#m-validatename-27)

<a id="m-validateownership-26"></a>

### `ValidateOwnership`

```csharp
internal void ValidateOwnership(UIElement element, UIContainer? transferringFrom = null)
```

`Core/Elements/UIElementCollection.cs` L782–819

Direct throws in source include `LogicalContractException`.

Local names in the expression or body  
[`_owner`](UIElementCollection.md#m-owner-1)

<a id="m-validatename-27"></a>

### `ValidateName`

```csharp
internal void ValidateName(string? name, UIElement? replacing = null)
```

`Core/Elements/UIElementCollection.cs` L821–830

Direct throws in source include `LogicalContractException`.
