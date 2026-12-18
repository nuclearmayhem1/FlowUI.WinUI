# `UIApplication`

[Index](../Index.md) · [All types](../Glossary.md) · [Host an application](../topics/hosting.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Owns logical windows, their names and the activation policy. FirstWindow is the initial policy.

## Declaration

```csharp
public sealed class UIApplication : DynamicObject, IEnumerable<UIWindow>
```

`Core/Applications/UIApplication.cs` L10–397

**Types named in signatures**  
[`Stylesheet`](Stylesheet.md) · [`UIWindow`](UIWindow.md) · [`WindowActivationPolicy`](WindowActivationPolicy.md)

## Members

**Public and protected**  
[`Windows`](UIApplication.md#m-windows-6) · [`Name`](UIApplication.md#m-name-8) · [`ActivationPolicy`](UIApplication.md#m-activationpolicy-10) · [`UIApplication`](UIApplication.md#m-uiapplication-11) · [`Add`](UIApplication.md#m-add-19) · [`Remove`](UIApplication.md#m-remove-20) · [`Clear`](UIApplication.md#m-clear-23) · [`this[]`](UIApplication.md#m-this-24) · [`TryGetMember`](UIApplication.md#m-trygetmember-26) · [`TrySetMember`](UIApplication.md#m-trysetmember-27) · [`Activate`](UIApplication.md#m-activate-28) · [`Close`](UIApplication.md#m-close-30) · [`GetEnumerator`](UIApplication.md#m-getenumerator-32)

**Implementation**  
[`_windows`](UIApplication.md#m-windows-1) · [`_owningThread`](UIApplication.md#m-owningthread-2) · [`_lifecycleBusy`](UIApplication.md#m-lifecyclebusy-3) · [`VerifyLifecycleIdle`](UIApplication.md#m-verifylifecycleidle-4) · [`ExecuteLifecycle`](UIApplication.md#m-executelifecycle-5) · [`_name`](UIApplication.md#m-name-7) · [`_activationPolicy`](UIApplication.md#m-activationpolicy-9) · [`VerifyAccess`](UIApplication.md#m-verifyaccess-12) · [`AcquireThreadAffinity`](UIApplication.md#m-acquirethreadaffinity-13) · [`_stylesheet`](UIApplication.md#m-stylesheet-14) · [`DeclaredStylesheet`](UIApplication.md#m-declaredstylesheet-15) · [`SetStylesheet`](UIApplication.md#m-setstylesheet-16) · [`ValidateName`](UIApplication.md#m-validatename-17) · [`ValidateOwnership`](UIApplication.md#m-validateownership-18) · [`Transfer`](UIApplication.md#m-transfer-21) · [`CloneCore`](UIApplication.md#m-clonecore-22) · [`SetNamedWindow`](UIApplication.md#m-setnamedwindow-25) · [`ActivateCore`](UIApplication.md#m-activatecore-29) · [`CloseCore`](UIApplication.md#m-closecore-31)

<a id="m-windows-6"></a>

### `Windows`

```csharp
public IReadOnlyList<UIWindow> Windows { get; }
```

`Core/Applications/UIApplication.cs` L43

<a id="m-name-8"></a>

### `Name`

```csharp
public string? Name { get; set; }
```

`Core/Applications/UIApplication.cs` L47–55

Local names in the expression or body  
[`_name`](UIApplication.md#m-name-7) · [`VerifyAccess`](UIApplication.md#m-verifyaccess-12)

<a id="m-activationpolicy-10"></a>

### `ActivationPolicy`

Choose Manual, FirstWindow or AllWindows before application activation.

```csharp
public WindowActivationPolicy ActivationPolicy { get; set; }
```

`Core/Applications/UIApplication.cs` L60–73

Direct throws in source include `ArgumentOutOfRangeException`.

Local names in the expression or body  
[`VerifyLifecycleIdle`](UIApplication.md#m-verifylifecycleidle-4) · [`_activationPolicy`](UIApplication.md#m-activationpolicy-9) · [`VerifyAccess`](UIApplication.md#m-verifyaccess-12)

<a id="m-uiapplication-11"></a>

### `UIApplication`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public UIApplication(string? name = null)
```

`Core/Applications/UIApplication.cs` L75–79

Local names in the expression or body  
[`_windows`](UIApplication.md#m-windows-1) · [`Windows`](UIApplication.md#m-windows-6) · [`Name`](UIApplication.md#m-name-8)

<a id="m-add-19"></a>

### `Add`

Add a logical window to the application's list before activation. Check its ownership and name.

```csharp
public UIApplication Add(UIWindow window)
```

`Core/Applications/UIApplication.cs` L142–162

Local names in the expression or body  
[`_windows`](UIApplication.md#m-windows-1) · [`VerifyLifecycleIdle`](UIApplication.md#m-verifylifecycleidle-4) · [`Name`](UIApplication.md#m-name-8) · [`VerifyAccess`](UIApplication.md#m-verifyaccess-12) · [`AcquireThreadAffinity`](UIApplication.md#m-acquirethreadaffinity-13) · [`ValidateName`](UIApplication.md#m-validatename-17) · [`ValidateOwnership`](UIApplication.md#m-validateownership-18)

<a id="m-remove-20"></a>

### `Remove`

```csharp
public bool Remove(UIWindow window)
```

`Core/Applications/UIApplication.cs` L164–183

Local names in the expression or body  
[`_windows`](UIApplication.md#m-windows-1) · [`VerifyLifecycleIdle`](UIApplication.md#m-verifylifecycleidle-4) · [`VerifyAccess`](UIApplication.md#m-verifyaccess-12)

<a id="m-clear-23"></a>

### `Clear`

```csharp
public void Clear()
```

`Core/Applications/UIApplication.cs` L242–262

Local names in the expression or body  
[`_windows`](UIApplication.md#m-windows-1) · [`VerifyLifecycleIdle`](UIApplication.md#m-verifylifecycleidle-4) · [`VerifyAccess`](UIApplication.md#m-verifyaccess-12)

<a id="m-this-24"></a>

### `this[]`

Indexed access. The declaration gives the index order and the available accessors.

```csharp
public UIWindow? this[string name] { get; set; }
```

`Core/Applications/UIApplication.cs` L264–279

Local names in the expression or body  
[`_windows`](UIApplication.md#m-windows-1) · [`Name`](UIApplication.md#m-name-8) · [`VerifyAccess`](UIApplication.md#m-verifyaccess-12) · [`SetNamedWindow`](UIApplication.md#m-setnamedwindow-25)

<a id="m-trygetmember-26"></a>

### `TryGetMember`

```csharp
public override bool TryGetMember( GetMemberBinder binder, out object? result)
```

`Core/Applications/UIApplication.cs` L323–330

Local names in the expression or body  
[`Name`](UIApplication.md#m-name-8)

<a id="m-trysetmember-27"></a>

### `TrySetMember`

```csharp
public override bool TrySetMember( SetMemberBinder binder, object? value)
```

`Core/Applications/UIApplication.cs` L332–341

Local names in the expression or body  
[`Name`](UIApplication.md#m-name-8) · [`SetNamedWindow`](UIApplication.md#m-setnamedwindow-25)

<a id="m-activate-28"></a>

### `Activate`

```csharp
public void Activate()
```

`Core/Applications/UIApplication.cs` L343

Local names in the expression or body  
[`ExecuteLifecycle`](UIApplication.md#m-executelifecycle-5) · [`ActivateCore`](UIApplication.md#m-activatecore-29)

<a id="m-close-30"></a>

### `Close`

```csharp
public void Close()
```

`Core/Applications/UIApplication.cs` L366

Local names in the expression or body  
[`ExecuteLifecycle`](UIApplication.md#m-executelifecycle-5) · [`CloseCore`](UIApplication.md#m-closecore-31)

<a id="m-getenumerator-32"></a>

### `GetEnumerator`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public IEnumerator<UIWindow> GetEnumerator()
```

`Core/Applications/UIApplication.cs` L392–393

Local names in the expression or body  
[`_windows`](UIApplication.md#m-windows-1)

```csharp
IEnumerator IEnumerable.GetEnumerator()
```

`Core/Applications/UIApplication.cs` L395–396

<a id="m-windows-1"></a>

### `_windows`

```csharp
private readonly List<UIWindow> _windows
```

`Core/Applications/UIApplication.cs` L12

<a id="m-owningthread-2"></a>

### `_owningThread`

```csharp
private int? _owningThread
```

`Core/Applications/UIApplication.cs` L13

<a id="m-lifecyclebusy-3"></a>

### `_lifecycleBusy`

```csharp
private bool _lifecycleBusy
```

`Core/Applications/UIApplication.cs` L14

<a id="m-verifylifecycleidle-4"></a>

### `VerifyLifecycleIdle`

```csharp
private void VerifyLifecycleIdle()
```

`Core/Applications/UIApplication.cs` L16–21

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_lifecycleBusy`](UIApplication.md#m-lifecyclebusy-3)

<a id="m-executelifecycle-5"></a>

### `ExecuteLifecycle`

```csharp
private void ExecuteLifecycle(Action action)
```

`Core/Applications/UIApplication.cs` L23–41

Local names in the expression or body  
[`_lifecycleBusy`](UIApplication.md#m-lifecyclebusy-3) · [`VerifyLifecycleIdle`](UIApplication.md#m-verifylifecycleidle-4) · [`VerifyAccess`](UIApplication.md#m-verifyaccess-12)

<a id="m-name-7"></a>

### `_name`

```csharp
private string? _name
```

`Core/Applications/UIApplication.cs` L45

<a id="m-activationpolicy-9"></a>

### `_activationPolicy`

```csharp
private WindowActivationPolicy _activationPolicy
```

`Core/Applications/UIApplication.cs` L57–58

<a id="m-verifyaccess-12"></a>

### `VerifyAccess`

```csharp
internal void VerifyAccess()
```

`Core/Applications/UIApplication.cs` L81–87

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_owningThread`](UIApplication.md#m-owningthread-2)

<a id="m-acquirethreadaffinity-13"></a>

### `AcquireThreadAffinity`

```csharp
internal void AcquireThreadAffinity()
```

`Core/Applications/UIApplication.cs` L89–94

Local names in the expression or body  
[`_owningThread`](UIApplication.md#m-owningthread-2) · [`VerifyAccess`](UIApplication.md#m-verifyaccess-12)

<a id="m-stylesheet-14"></a>

### `_stylesheet`

```csharp
private Stylesheet? _stylesheet
```

`Core/Applications/UIApplication.cs` L96

<a id="m-declaredstylesheet-15"></a>

### `DeclaredStylesheet`

```csharp
internal Stylesheet? DeclaredStylesheet { get; }
```

`Core/Applications/UIApplication.cs` L98

Local names in the expression or body  
[`_stylesheet`](UIApplication.md#m-stylesheet-14)

Expression  `_stylesheet`

<a id="m-setstylesheet-16"></a>

### `SetStylesheet`

```csharp
internal void SetStylesheet(Stylesheet stylesheet)
```

`Core/Applications/UIApplication.cs` L100–119

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_windows`](UIApplication.md#m-windows-1) · [`VerifyLifecycleIdle`](UIApplication.md#m-verifylifecycleidle-4) · [`VerifyAccess`](UIApplication.md#m-verifyaccess-12) · [`_stylesheet`](UIApplication.md#m-stylesheet-14)

<a id="m-validatename-17"></a>

### `ValidateName`

```csharp
internal void ValidateName(string? name, UIWindow? excluding = null)
```

`Core/Applications/UIApplication.cs` L121–128

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_windows`](UIApplication.md#m-windows-1) · [`Name`](UIApplication.md#m-name-8)

<a id="m-validateownership-18"></a>

### `ValidateOwnership`

```csharp
private void ValidateOwnership(UIWindow window)
```

`Core/Applications/UIApplication.cs` L130–140

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`VerifyLifecycleIdle`](UIApplication.md#m-verifylifecycleidle-4) · [`VerifyAccess`](UIApplication.md#m-verifyaccess-12)

<a id="m-transfer-21"></a>

### `Transfer`

```csharp
internal void Transfer( UIWindow window, UIApplication destination)
```

`Core/Applications/UIApplication.cs` L185–223

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_windows`](UIApplication.md#m-windows-1) · [`VerifyLifecycleIdle`](UIApplication.md#m-verifylifecycleidle-4) · [`Name`](UIApplication.md#m-name-8) · [`VerifyAccess`](UIApplication.md#m-verifyaccess-12) · [`AcquireThreadAffinity`](UIApplication.md#m-acquirethreadaffinity-13) · [`ValidateName`](UIApplication.md#m-validatename-17) · [`Add`](UIApplication.md#m-add-19) · [`Remove`](UIApplication.md#m-remove-20)

<a id="m-clonecore-22"></a>

### `CloneCore`

```csharp
internal UIApplication CloneCore()
```

`Core/Applications/UIApplication.cs` L225–240

Local names in the expression or body  
[`_windows`](UIApplication.md#m-windows-1) · [`VerifyLifecycleIdle`](UIApplication.md#m-verifylifecycleidle-4) · [`Name`](UIApplication.md#m-name-8) · [`ActivationPolicy`](UIApplication.md#m-activationpolicy-10) · [`UIApplication`](UIApplication.md#m-uiapplication-11) · [`VerifyAccess`](UIApplication.md#m-verifyaccess-12) · [`_stylesheet`](UIApplication.md#m-stylesheet-14) · [`Add`](UIApplication.md#m-add-19)

<a id="m-setnamedwindow-25"></a>

### `SetNamedWindow`

```csharp
private void SetNamedWindow(string name, UIWindow window)
```

`Core/Applications/UIApplication.cs` L281–321

Local names in the expression or body  
[`_windows`](UIApplication.md#m-windows-1) · [`VerifyLifecycleIdle`](UIApplication.md#m-verifylifecycleidle-4) · [`Name`](UIApplication.md#m-name-8) · [`VerifyAccess`](UIApplication.md#m-verifyaccess-12) · [`AcquireThreadAffinity`](UIApplication.md#m-acquirethreadaffinity-13) · [`ValidateName`](UIApplication.md#m-validatename-17) · [`ValidateOwnership`](UIApplication.md#m-validateownership-18) · [`Add`](UIApplication.md#m-add-19)

<a id="m-activatecore-29"></a>

### `ActivateCore`

```csharp
private void ActivateCore()
```

`Core/Applications/UIApplication.cs` L345–364

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_windows`](UIApplication.md#m-windows-1) · [`_activationPolicy`](UIApplication.md#m-activationpolicy-9) · [`VerifyAccess`](UIApplication.md#m-verifyaccess-12) · [`Activate`](UIApplication.md#m-activate-28)

<a id="m-closecore-31"></a>

### `CloseCore`

```csharp
private void CloseCore()
```

`Core/Applications/UIApplication.cs` L368–390

Direct throws in source include `AggregateException`.

Local names in the expression or body  
[`_windows`](UIApplication.md#m-windows-1) · [`VerifyAccess`](UIApplication.md#m-verifyaccess-12) · [`Add`](UIApplication.md#m-add-19) · [`Close`](UIApplication.md#m-close-30)
