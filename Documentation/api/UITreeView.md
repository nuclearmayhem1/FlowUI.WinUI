# `UITreeView`

[Index](../Index.md) · [All types](../Glossary.md) · [Load a tree in pages](../topics/tree.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Components` · class

Native hierarchical data, centralized events, lazy async population and retryable paging.

Nested declarations  
[`UITreeView.GuideSegment`](UITreeView-GuideSegment.md) · [`UITreeView.GuideRow`](UITreeView-GuideRow.md) · [`UITreeView.ContinuationCommand`](UITreeView-ContinuationCommand.md) · [`UITreeView.RowPresentation`](UITreeView-RowPresentation.md)

## Declaration

```csharp
public partial class UITreeView
```

```csharp
public partial class UITreeView : Component<UITreeView, TreeView>
```

`Components/UITreeView.Appearance.cs` L7–34  
`Components/UITreeView.Guides.cs` L35–223  
`Components/UITreeView.Interaction.cs` L7–88  
`Components/UITreeView.Items.cs` L9–92  
`Components/UITreeView.Loading.cs` L51–171  
`Components/UITreeView.Operations.cs` L10–120  
`Components/UITreeView.Paths.cs` L8–95  
`Components/UITreeView.Recovery.cs` L8–93  
`Components/UITreeView.Rendering.cs` L9–274  
`Components/UITreeView.cs` L6–46

**Types named in signatures**  
[`Component<TComponent, TNative>`](Component-TComponent-TNative.md) · [`ComponentContext<TNative>`](ComponentContext-TNative.md) · [`TreeContinuationData`](TreeContinuationData.md) · [`TreeGuideMode`](TreeGuideMode.md) · [`TreeGuideStyle`](TreeGuideStyle.md) · [`TreeInfrastructureStyles`](TreeInfrastructureStyles.md) · [`TreeItemData`](TreeItemData.md) · [`TreeLoadResult`](TreeLoadResult.md) · [`TreeOperationContext`](TreeOperationContext.md) · [`TreeRetryKind`](TreeRetryKind.md) · [`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`LoadMoreTag`](UITreeView.md#m-loadmoretag-1) · [`LoadingTag`](UITreeView.md#m-loadingtag-2) · [`ErrorTag`](UITreeView.md#m-errortag-3) · [`FolderClosedTag`](UITreeView.md#m-folderclosedtag-4) · [`FolderOpenTag`](UITreeView.md#m-folderopentag-5) · [`FileTag`](UITreeView.md#m-filetag-6) · [`ItemNameTag`](UITreeView.md#m-itemnametag-7) · [`RetryTag`](UITreeView.md#m-retrytag-8) · [`GuideMode`](UITreeView.md#m-guidemode-11) · [`GuideStyle`](UITreeView.md#m-guidestyle-12) · [`Indentation`](UITreeView.md#m-indentation-13) · [`SelectedItem`](UITreeView.md#m-selecteditem-29) · [`Select`](UITreeView.md#m-select-30) · [`Connect`](UITreeView.md#m-connect-32) · [`Items`](UITreeView.md#m-items-35) · [`AddFolder`](UITreeView.md#m-addfolder-36) · [`AddFile`](UITreeView.md#m-addfile-37) · [`OnInitialize`](UITreeView.md#m-oninitialize-51) · [`OnFolderOpenedFirst`](UITreeView.md#m-onfolderopenedfirst-52) · [`OnFolderOpened`](UITreeView.md#m-onfolderopened-53) · [`OnFolderClosed`](UITreeView.md#m-onfolderclosed-54) · [`OnSelectionChanged`](UITreeView.md#m-onselectionchanged-55) · [`OnItemAdded`](UITreeView.md#m-onitemadded-56) · [`OnLoadMore`](UITreeView.md#m-onloadmore-57) · [`GetItem`](UITreeView.md#m-getitem-74) · [`TryGetItem`](UITreeView.md#m-trygetitem-75) · [`GetPath`](UITreeView.md#m-getpath-78) · [`GetContext`](UITreeView.md#m-getcontext-79) · [`Configure`](UITreeView.md#m-configure-88) · [`UITreeView`](UITreeView.md#m-uitreeview-101) · [`Create`](UITreeView.md#m-create-103) · [`CreateClone`](UITreeView.md#m-createclone-104)

**Implementation**  
[`_infrastructureStyles`](UITreeView.md#m-infrastructurestyles-9) · [`PrepareInfrastructureStyles`](UITreeView.md#m-prepareinfrastructurestyles-10) · [`_guideList`](UITreeView.md#m-guidelist-14) · [`_guideTree`](UITreeView.md#m-guidetree-15) · [`_guideVisual`](UITreeView.md#m-guidevisual-16) · [`_previousSegments`](UITreeView.md#m-previoussegments-17) · [`_previousStyle`](UITreeView.md#m-previousstyle-18) · [`_updatingGuides`](UITreeView.md#m-updatingguides-19) · [`ConnectGuides`](UITreeView.md#m-connectguides-20) · [`DisconnectGuides`](UITreeView.md#m-disconnectguides-21) · [`GetGuideDepth`](UITreeView.md#m-getguidedepth-22) · [`ApplyIndentation`](UITreeView.md#m-applyindentation-23) · [`UpdateGuides`](UITreeView.md#m-updateguides-24) · [`RebuildGuideGeometry`](UITreeView.md#m-rebuildguidegeometry-25) · [`_selectedItem`](UITreeView.md#m-selecteditem-26) · [`_synchronizingSelection`](UITreeView.md#m-synchronizingselection-27) · [`_selectionGeneration`](UITreeView.md#m-selectiongeneration-28) · [`SynchronizeSelection`](UITreeView.md#m-synchronizeselection-31) · [`HandleItemInvoked`](UITreeView.md#m-handleiteminvoked-33) · [`HandleSelectionChanged`](UITreeView.md#m-handleselectionchanged-34) · [`Destination`](UITreeView.md#m-destination-38) · [`FindChild`](UITreeView.md#m-findchild-39) · [`ValidateKey`](UITreeView.md#m-validatekey-40) · [`Insert`](UITreeView.md#m-insert-41) · [`AddData`](UITreeView.md#m-adddata-42) · [`AddKeys`](UITreeView.md#m-addkeys-43) · [`AddMany`](UITreeView.md#m-addmany-44) · [`_continuationCommand`](UITreeView.md#m-continuationcommand-45) · [`FindContinuation`](UITreeView.md#m-findcontinuation-46) · [`EnsureContinuation`](UITreeView.md#m-ensurecontinuation-47) · [`UpdateContinuation`](UITreeView.md#m-updatecontinuation-48) · [`Populate`](UITreeView.md#m-populate-49) · [`LoadMore`](UITreeView.md#m-loadmore-50) · [`_rootOperation`](UITreeView.md#m-rootoperation-58) · [`_selectionOperation`](UITreeView.md#m-selectionoperation-59) · [`_activeOperations`](UITreeView.md#m-activeoperations-60) · [`_operationCleanup`](UITreeView.md#m-operationcleanup-61) · [`_operationsConnected`](UITreeView.md#m-operationsconnected-62) · [`_initialized`](UITreeView.md#m-initialized-63) · [`InitializeOperations`](UITreeView.md#m-initializeoperations-64) · [`DisconnectOperations`](UITreeView.md#m-disconnectoperations-65) · [`CancelSource`](UITreeView.md#m-cancelsource-66) · [`RunOperation`](UITreeView.md#m-runoperation-67) · [`AcceptLoadResult`](UITreeView.md#m-acceptloadresult-68) · [`HandleExpanding`](UITreeView.md#m-handleexpanding-69) · [`HandleCollapsed`](UITreeView.md#m-handlecollapsed-70) · [`NotifySelection`](UITreeView.md#m-notifyselection-71) · [`Segments`](UITreeView.md#m-segments-72) · [`AddPath`](UITreeView.md#m-addpath-73) · [`LogicalParent`](UITreeView.md#m-logicalparent-76) · [`ContainsNode`](UITreeView.md#m-containsnode-77) · [`_selectionFailure`](UITreeView.md#m-selectionfailure-80) · [`ClearSelectionFailure`](UITreeView.md#m-clearselectionfailure-81) · [`ExecuteRecoverable`](UITreeView.md#m-executerecoverable-82) · [`DispatchInfrastructure`](UITreeView.md#m-dispatchinfrastructure-83) · [`_realizationList`](UITreeView.md#m-realizationlist-84) · [`_realizationGeneration`](UITreeView.md#m-realizationgeneration-85) · [`_pendingRows`](UITreeView.md#m-pendingrows-86) · [`_rowPresentations`](UITreeView.md#m-rowpresentations-87) · [`ConnectRealization`](UITreeView.md#m-connectrealization-89) · [`FindVisual`](UITreeView.md#m-findvisual-90) · [`AttachRealization`](UITreeView.md#m-attachrealization-91) · [`DetachRealization`](UITreeView.md#m-detachrealization-92) · [`RefreshRealizedRows`](UITreeView.md#m-refreshrealizedrows-93) · [`RealizeRow`](UITreeView.md#m-realizerow-94) · [`RefreshRow`](UITreeView.md#m-refreshrow-95) · [`QueueRow`](UITreeView.md#m-queuerow-96) · [`RemovePresentation`](UITreeView.md#m-removepresentation-97) · [`ConfigureRow`](UITreeView.md#m-configurerow-98) · [`CreateInfrastructureRow`](UITreeView.md#m-createinfrastructurerow-99) · [`_native`](UITreeView.md#m-native-100) · [`GetNative`](UITreeView.md#m-getnative-102)

<a id="m-loadmoretag-1"></a>

### `LoadMoreTag`

```csharp
public string? LoadMoreTag { get; set; }
```

`Components/UITreeView.Appearance.cs` L9

Local names in the expression or body  
[`LoadMore`](UITreeView.md#m-loadmore-50)

<a id="m-loadingtag-2"></a>

### `LoadingTag`

```csharp
public string? LoadingTag { get; set; }
```

`Components/UITreeView.Appearance.cs` L10

<a id="m-errortag-3"></a>

### `ErrorTag`

```csharp
public string? ErrorTag { get; set; }
```

`Components/UITreeView.Appearance.cs` L11

<a id="m-folderclosedtag-4"></a>

### `FolderClosedTag`

```csharp
public string? FolderClosedTag { get; set; }
```

`Components/UITreeView.Appearance.cs` L13

<a id="m-folderopentag-5"></a>

### `FolderOpenTag`

```csharp
public string? FolderOpenTag { get; set; }
```

`Components/UITreeView.Appearance.cs` L14

<a id="m-filetag-6"></a>

### `FileTag`

```csharp
public string? FileTag { get; set; }
```

`Components/UITreeView.Appearance.cs` L15

<a id="m-itemnametag-7"></a>

### `ItemNameTag`

```csharp
public string? ItemNameTag { get; set; }
```

`Components/UITreeView.Appearance.cs` L16

<a id="m-retrytag-8"></a>

### `RetryTag`

```csharp
public string? RetryTag { get; set; }
```

`Components/UITreeView.Appearance.cs` L17

<a id="m-guidemode-11"></a>

### `GuideMode`

Choose None, Indentation or Branches. Branches is the initial mode.

```csharp
public TreeGuideMode GuideMode { get; set; }
```

`Components/UITreeView.Guides.cs` L37

<a id="m-guidestyle-12"></a>

### `GuideStyle`

```csharp
public TreeGuideStyle GuideStyle { get; set; }
```

`Components/UITreeView.Guides.cs` L38

<a id="m-indentation-13"></a>

### `Indentation`

```csharp
public double Indentation { get; set; }
```

`Components/UITreeView.Guides.cs` L39

<a id="m-selecteditem-29"></a>

### `SelectedItem`

Returns a native node or null. Reading the property can clear a selection whose node has left the tree.

```csharp
public TreeViewNode? SelectedItem { get; set; }
```

`Components/UITreeView.Interaction.cs` L13–22

Local names in the expression or body  
[`_selectedItem`](UITreeView.md#m-selecteditem-26) · [`Select`](UITreeView.md#m-select-30) · [`ContainsNode`](UITreeView.md#m-containsnode-77)

<a id="m-select-30"></a>

### `Select`

Select a file from this tree or clear with null. Folder expansion has separate behavior.

```csharp
public void Select(TreeViewNode? node)
```

`Components/UITreeView.Interaction.cs` L24–33

Direct throws in source include `ArgumentException`.

Local names in the expression or body  
[`_selectedItem`](UITreeView.md#m-selecteditem-26) · [`SynchronizeSelection`](UITreeView.md#m-synchronizeselection-31) · [`NotifySelection`](UITreeView.md#m-notifyselection-71) · [`ContainsNode`](UITreeView.md#m-containsnode-77) · [`GetNative`](UITreeView.md#m-getnative-102)

<a id="m-connect-32"></a>

### `Connect`

Connects the current presentation. Track corresponding cleanup when changing this hook.

```csharp
protected override void Connect(ComponentContext<TreeView> context)
```

`Components/UITreeView.Interaction.cs` L47–58

Local names in the expression or body  
[`_selectionGeneration`](UITreeView.md#m-selectiongeneration-28) · [`SynchronizeSelection`](UITreeView.md#m-synchronizeselection-31) · [`HandleItemInvoked`](UITreeView.md#m-handleiteminvoked-33) · [`HandleSelectionChanged`](UITreeView.md#m-handleselectionchanged-34) · [`InitializeOperations`](UITreeView.md#m-initializeoperations-64) · [`DisconnectOperations`](UITreeView.md#m-disconnectoperations-65) · [`HandleExpanding`](UITreeView.md#m-handleexpanding-69) · [`HandleCollapsed`](UITreeView.md#m-handlecollapsed-70) · [`ConnectRealization`](UITreeView.md#m-connectrealization-89)

<a id="m-items-35"></a>

### `Items`

Contains native data and infrastructure rows. Access on the owning thread and check Content before casting.

```csharp
public IList<TreeViewNode> Items { get; }
```

`Components/UITreeView.Items.cs` L11

Local names in the expression or body  
[`GetNative`](UITreeView.md#m-getnative-102)

Expression  `GetNative().RootNodes`

<a id="m-addfolder-36"></a>

### `AddFolder`

Parent must belong to this tree. Folder paths may end with a slash. Pass fresh node data.

6 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public TreeViewNode AddFolder(string path, TreeViewNode? parent = null)
```

`Components/UITreeView.Items.cs` L13

Local names in the expression or body  
[`AddPath`](UITreeView.md#m-addpath-73)

```csharp
public TreeViewNode AddFolder(TreeItemData data, TreeViewNode? parent = null)
```

`Components/UITreeView.Items.cs` L15

Local names in the expression or body  
[`AddData`](UITreeView.md#m-adddata-42)

```csharp
public IReadOnlyList<TreeViewNode> AddFolder(IEnumerable<string> keys, TreeViewNode? parent = null)
```

`Components/UITreeView.Items.cs` L18

Local names in the expression or body  
[`AddKeys`](UITreeView.md#m-addkeys-43)

```csharp
public IReadOnlyList<TreeViewNode> AddFolder(IEnumerable<TreeItemData> items, TreeViewNode? parent = null)
```

`Components/UITreeView.Items.cs` L20

Local names in the expression or body  
[`AddMany`](UITreeView.md#m-addmany-44)

```csharp
public IReadOnlyList<TreeViewNode> AddFolder(Func<IEnumerable<string>> load, TreeViewNode? parent = null)
```

`Components/UITreeView.Items.cs` L22

```csharp
public async Task<IReadOnlyList<TreeViewNode>> AddFolder(Func<Task<IEnumerable<string>>> load, TreeViewNode? parent = null)
```

`Components/UITreeView.Items.cs` L24

<a id="m-addfile-37"></a>

### `AddFile`

Single strings support slash paths. Batch input uses sibling keys. Reuse of a matching key is idempotent for the same kind.

6 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public TreeViewNode AddFile(string path, TreeViewNode? parent = null)
```

`Components/UITreeView.Items.cs` L14

Local names in the expression or body  
[`AddPath`](UITreeView.md#m-addpath-73)

```csharp
public TreeViewNode AddFile(TreeItemData data, TreeViewNode? parent = null)
```

`Components/UITreeView.Items.cs` L16

Local names in the expression or body  
[`AddData`](UITreeView.md#m-adddata-42)

```csharp
public IReadOnlyList<TreeViewNode> AddFile(IEnumerable<string> keys, TreeViewNode? parent = null)
```

`Components/UITreeView.Items.cs` L19

Local names in the expression or body  
[`AddKeys`](UITreeView.md#m-addkeys-43)

```csharp
public IReadOnlyList<TreeViewNode> AddFile(IEnumerable<TreeItemData> items, TreeViewNode? parent = null)
```

`Components/UITreeView.Items.cs` L21

Local names in the expression or body  
[`AddMany`](UITreeView.md#m-addmany-44)

```csharp
public IReadOnlyList<TreeViewNode> AddFile(Func<IEnumerable<string>> load, TreeViewNode? parent = null)
```

`Components/UITreeView.Items.cs` L23

```csharp
public async Task<IReadOnlyList<TreeViewNode>> AddFile(Func<Task<IEnumerable<string>>> load, TreeViewNode? parent = null)
```

`Components/UITreeView.Items.cs` L25

<a id="m-oninitialize-51"></a>

### `OnInitialize`

Supply root children and a TreeLoadResult. Use the operation cancellation token.

```csharp
public Func<TreeOperationContext, Task<TreeLoadResult>>? OnInitialize { get; set; }
```

`Components/UITreeView.Operations.cs` L12

<a id="m-onfolderopenedfirst-52"></a>

### `OnFolderOpenedFirst`

Populate once on successful first expansion. An incomplete result delegates later pages to OnLoadMore.

```csharp
public Func<TreeOperationContext, Task<TreeLoadResult>>? OnFolderOpenedFirst { get; set; }
```

`Components/UITreeView.Operations.cs` L13

<a id="m-onfolderopened-53"></a>

### `OnFolderOpened`

Runs after successful first population and on later accepted opens. A concurrent operation for that node can suppress another open.

```csharp
public Func<TreeOperationContext, Task>? OnFolderOpened { get; set; }
```

`Components/UITreeView.Operations.cs` L14

<a id="m-onfolderclosed-54"></a>

### `OnFolderClosed`

Runs independently of in-flight population. Explicitly handle late data when required.

```csharp
public Func<TreeOperationContext, Task>? OnFolderClosed { get; set; }
```

`Components/UITreeView.Operations.cs` L15

<a id="m-onselectionchanged-55"></a>

### `OnSelectionChanged`

A newer selection requests cancellation of previous work. Handle null for cleared selection.

```csharp
public Func<TreeOperationContext, Task>? OnSelectionChanged { get; set; }
```

`Components/UITreeView.Operations.cs` L16

<a id="m-onitemadded-56"></a>

### `OnItemAdded`

Receives the native node after insertion. An exception here can leave a partially completed batch.

```csharp
public Action<TreeViewNode>? OnItemAdded { get; set; }
```

`Components/UITreeView.Operations.cs` L17

<a id="m-onloadmore-57"></a>

### `OnLoadMore`

Accept the previous opaque token. Return a fully loaded result to remove the continuation row.

```csharp
public Func<TreeOperationContext, object?, Task<TreeLoadResult>>? OnLoadMore { get; set; }
```

`Components/UITreeView.Operations.cs` L18

<a id="m-getitem-74"></a>

### `GetItem`

```csharp
public TreeViewNode? GetItem(string path, TreeViewNode? parent = null)
```

`Components/UITreeView.Paths.cs` L34–47

Local names in the expression or body  
[`Destination`](UITreeView.md#m-destination-38) · [`FindChild`](UITreeView.md#m-findchild-39) · [`Segments`](UITreeView.md#m-segments-72)

<a id="m-trygetitem-75"></a>

### `TryGetItem`

Returns false on missing entries. Path syntax and parent membership must still be valid.

```csharp
public bool TryGetItem(string path, out TreeViewNode? node, TreeViewNode? parent = null)
```

`Components/UITreeView.Paths.cs` L49

Local names in the expression or body  
[`GetItem`](UITreeView.md#m-getitem-74)

<a id="m-getpath-78"></a>

### `GetPath`

Returns the logical key path. A null node denotes the root. Detached nodes cannot be resolved.

```csharp
public string GetPath(TreeViewNode? node)
```

`Components/UITreeView.Paths.cs` L72–92

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`Items`](UITreeView.md#m-items-35) · [`ContainsNode`](UITreeView.md#m-containsnode-77)

<a id="m-getcontext-79"></a>

### `GetContext`

```csharp
public TreeOperationContext GetContext(TreeViewNode? node = null)
```

`Components/UITreeView.Paths.cs` L94

<a id="m-configure-88"></a>

### `Configure`

Component configuration hook. Runs before the connection phase for this native mount.

```csharp
protected override void Configure(ComponentContext<TreeView> context)
```

`Components/UITreeView.Rendering.cs` L20–23

Local names in the expression or body  
[`PrepareInfrastructureStyles`](UITreeView.md#m-prepareinfrastructurestyles-10)

<a id="m-uitreeview-101"></a>

### `UITreeView`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public UITreeView(string? name = null) : base(name)
```

`Components/UITreeView.cs` L10

<a id="m-create-103"></a>

### `Create`

Creates or supplies the native representation for this mount.

```csharp
protected override TreeView Create()
```

`Components/UITreeView.cs` L29

Local names in the expression or body  
[`GetNative`](UITreeView.md#m-getnative-102)

<a id="m-createclone-104"></a>

### `CreateClone`

Component-specific construction step of logical cloning. Check copied values and captured references.

```csharp
protected override UIElement CreateClone()
```

`Components/UITreeView.cs` L31–45

Local names in the expression or body  
[`LoadMoreTag`](UITreeView.md#m-loadmoretag-1) · [`LoadingTag`](UITreeView.md#m-loadingtag-2) · [`ErrorTag`](UITreeView.md#m-errortag-3) · [`FolderClosedTag`](UITreeView.md#m-folderclosedtag-4) · [`FolderOpenTag`](UITreeView.md#m-folderopentag-5) · [`FileTag`](UITreeView.md#m-filetag-6) · [`ItemNameTag`](UITreeView.md#m-itemnametag-7) · [`RetryTag`](UITreeView.md#m-retrytag-8) · [`GuideMode`](UITreeView.md#m-guidemode-11) · [`GuideStyle`](UITreeView.md#m-guidestyle-12) · [`Indentation`](UITreeView.md#m-indentation-13) · [`OnInitialize`](UITreeView.md#m-oninitialize-51) · [`OnFolderOpenedFirst`](UITreeView.md#m-onfolderopenedfirst-52) · [`OnFolderOpened`](UITreeView.md#m-onfolderopened-53) · [`OnFolderClosed`](UITreeView.md#m-onfolderclosed-54) · [`OnSelectionChanged`](UITreeView.md#m-onselectionchanged-55) · [`OnItemAdded`](UITreeView.md#m-onitemadded-56) · [`OnLoadMore`](UITreeView.md#m-onloadmore-57)

<a id="m-infrastructurestyles-9"></a>

### `_infrastructureStyles`

```csharp
private readonly TreeInfrastructureStyles _infrastructureStyles
```

`Components/UITreeView.Appearance.cs` L19

<a id="m-prepareinfrastructurestyles-10"></a>

### `PrepareInfrastructureStyles`

```csharp
private void PrepareInfrastructureStyles()
```

`Components/UITreeView.Appearance.cs` L21–33

Local names in the expression or body  
[`LoadMoreTag`](UITreeView.md#m-loadmoretag-1) · [`LoadingTag`](UITreeView.md#m-loadingtag-2) · [`ErrorTag`](UITreeView.md#m-errortag-3) · [`FolderClosedTag`](UITreeView.md#m-folderclosedtag-4) · [`FolderOpenTag`](UITreeView.md#m-folderopentag-5) · [`FileTag`](UITreeView.md#m-filetag-6) · [`ItemNameTag`](UITreeView.md#m-itemnametag-7) · [`RetryTag`](UITreeView.md#m-retrytag-8) · [`_infrastructureStyles`](UITreeView.md#m-infrastructurestyles-9) · [`LoadMore`](UITreeView.md#m-loadmore-50)

<a id="m-guidelist-14"></a>

### `_guideList`

```csharp
private ListViewBase? _guideList
```

`Components/UITreeView.Guides.cs` L41

<a id="m-guidetree-15"></a>

### `_guideTree`

```csharp
private TreeView? _guideTree
```

`Components/UITreeView.Guides.cs` L42

<a id="m-guidevisual-16"></a>

### `_guideVisual`

```csharp
private ShapeVisual? _guideVisual
```

`Components/UITreeView.Guides.cs` L43

<a id="m-previoussegments-17"></a>

### `_previousSegments`

```csharp
private readonly List<GuideSegment> _previousSegments
```

`Components/UITreeView.Guides.cs` L44

<a id="m-previousstyle-18"></a>

### `_previousStyle`

```csharp
private string? _previousStyle
```

`Components/UITreeView.Guides.cs` L45

<a id="m-updatingguides-19"></a>

### `_updatingGuides`

```csharp
private bool _updatingGuides
```

`Components/UITreeView.Guides.cs` L46

<a id="m-connectguides-20"></a>

### `ConnectGuides`

```csharp
private void ConnectGuides(ListViewBase list)
```

`Components/UITreeView.Guides.cs` L52–66

Local names in the expression or body  
[`GuideMode`](UITreeView.md#m-guidemode-11) · [`_guideList`](UITreeView.md#m-guidelist-14) · [`_guideTree`](UITreeView.md#m-guidetree-15) · [`_guideVisual`](UITreeView.md#m-guidevisual-16) · [`UpdateGuides`](UITreeView.md#m-updateguides-24) · [`GetNative`](UITreeView.md#m-getnative-102)

<a id="m-disconnectguides-21"></a>

### `DisconnectGuides`

```csharp
private void DisconnectGuides()
```

`Components/UITreeView.Guides.cs` L68–81

Local names in the expression or body  
[`_guideList`](UITreeView.md#m-guidelist-14) · [`_guideTree`](UITreeView.md#m-guidetree-15) · [`_guideVisual`](UITreeView.md#m-guidevisual-16) · [`_previousSegments`](UITreeView.md#m-previoussegments-17) · [`_previousStyle`](UITreeView.md#m-previousstyle-18) · [`UpdateGuides`](UITreeView.md#m-updateguides-24)

<a id="m-getguidedepth-22"></a>

### `GetGuideDepth`

```csharp
private int GetGuideDepth(TreeViewNode node)
```

`Components/UITreeView.Guides.cs` L83–89

Local names in the expression or body  
[`Items`](UITreeView.md#m-items-35)

<a id="m-applyindentation-23"></a>

### `ApplyIndentation`

```csharp
private void ApplyIndentation(TreeViewItem row, TreeViewNode node, RowPresentation presentation)
```

`Components/UITreeView.Guides.cs` L91–99

Local names in the expression or body  
[`Indentation`](UITreeView.md#m-indentation-13) · [`GetGuideDepth`](UITreeView.md#m-getguidedepth-22)

<a id="m-updateguides-24"></a>

### `UpdateGuides`

```csharp
private void UpdateGuides(object? sender, object args)
```

`Components/UITreeView.Guides.cs` L101–107

Local names in the expression or body  
[`_guideTree`](UITreeView.md#m-guidetree-15) · [`_guideVisual`](UITreeView.md#m-guidevisual-16) · [`_updatingGuides`](UITreeView.md#m-updatingguides-19) · [`RebuildGuideGeometry`](UITreeView.md#m-rebuildguidegeometry-25)

<a id="m-rebuildguidegeometry-25"></a>

### `RebuildGuideGeometry`

```csharp
private void RebuildGuideGeometry(TreeView tree, ShapeVisual visual)
```

`Components/UITreeView.Guides.cs` L109–222

Local names in the expression or body  
[`GuideMode`](UITreeView.md#m-guidemode-11) · [`GuideStyle`](UITreeView.md#m-guidestyle-12) · [`Indentation`](UITreeView.md#m-indentation-13) · [`_previousSegments`](UITreeView.md#m-previoussegments-17) · [`_previousStyle`](UITreeView.md#m-previousstyle-18) · [`Items`](UITreeView.md#m-items-35) · [`ContainsNode`](UITreeView.md#m-containsnode-77) · [`_rowPresentations`](UITreeView.md#m-rowpresentations-87)

<a id="m-selecteditem-26"></a>

### `_selectedItem`

```csharp
private TreeViewNode? _selectedItem
```

`Components/UITreeView.Interaction.cs` L9

<a id="m-synchronizingselection-27"></a>

### `_synchronizingSelection`

```csharp
private bool _synchronizingSelection
```

`Components/UITreeView.Interaction.cs` L10

<a id="m-selectiongeneration-28"></a>

### `_selectionGeneration`

```csharp
private int _selectionGeneration
```

`Components/UITreeView.Interaction.cs` L11

<a id="m-synchronizeselection-31"></a>

### `SynchronizeSelection`

```csharp
private void SynchronizeSelection(TreeView native)
```

`Components/UITreeView.Interaction.cs` L35–45

Local names in the expression or body  
[`_selectedItem`](UITreeView.md#m-selecteditem-26) · [`_synchronizingSelection`](UITreeView.md#m-synchronizingselection-27) · [`ContainsNode`](UITreeView.md#m-containsnode-77)

<a id="m-handleiteminvoked-33"></a>

### `HandleItemInvoked`

```csharp
private void HandleItemInvoked(TreeView sender, TreeViewItemInvokedEventArgs args)
```

`Components/UITreeView.Interaction.cs` L60–70

Local names in the expression or body  
[`Select`](UITreeView.md#m-select-30) · [`SynchronizeSelection`](UITreeView.md#m-synchronizeselection-31)

<a id="m-handleselectionchanged-34"></a>

### `HandleSelectionChanged`

```csharp
private void HandleSelectionChanged(TreeView sender, TreeViewSelectionChangedEventArgs args)
```

`Components/UITreeView.Interaction.cs` L72–87

Local names in the expression or body  
[`_synchronizingSelection`](UITreeView.md#m-synchronizingselection-27) · [`_selectionGeneration`](UITreeView.md#m-selectiongeneration-28) · [`Select`](UITreeView.md#m-select-30) · [`SynchronizeSelection`](UITreeView.md#m-synchronizeselection-31) · [`_operationsConnected`](UITreeView.md#m-operationsconnected-62) · [`ContainsNode`](UITreeView.md#m-containsnode-77)

<a id="m-destination-38"></a>

### `Destination`

```csharp
private IList<TreeViewNode> Destination(TreeViewNode? parent)
```

`Components/UITreeView.Items.cs` L27–34

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`Items`](UITreeView.md#m-items-35) · [`ContainsNode`](UITreeView.md#m-containsnode-77)

<a id="m-findchild-39"></a>

### `FindChild`

```csharp
private static TreeViewNode? FindChild(IList<TreeViewNode> nodes, string key)
```

`Components/UITreeView.Items.cs` L36–41

<a id="m-validatekey-40"></a>

### `ValidateKey`

```csharp
private static void ValidateKey(string key)
```

`Components/UITreeView.Items.cs` L43–46

Direct throws in source include `ArgumentException`.

<a id="m-insert-41"></a>

### `Insert`

```csharp
private TreeViewNode Insert(IList<TreeViewNode> nodes, TreeItemData data, bool folder, TreeViewNode? existing)
```

`Components/UITreeView.Items.cs` L48–62

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`ValidateKey`](UITreeView.md#m-validatekey-40) · [`OnItemAdded`](UITreeView.md#m-onitemadded-56)

<a id="m-adddata-42"></a>

### `AddData`

```csharp
private TreeViewNode AddData(TreeItemData data, bool folder, TreeViewNode? parent)
```

`Components/UITreeView.Items.cs` L64–68

Local names in the expression or body  
[`Destination`](UITreeView.md#m-destination-38) · [`FindChild`](UITreeView.md#m-findchild-39) · [`Insert`](UITreeView.md#m-insert-41)

<a id="m-addkeys-43"></a>

### `AddKeys`

```csharp
private IReadOnlyList<TreeViewNode> AddKeys(IEnumerable<string> keys, bool folder, TreeViewNode? parent)
```

`Components/UITreeView.Items.cs` L70–74

Local names in the expression or body  
[`AddMany`](UITreeView.md#m-addmany-44)

<a id="m-addmany-44"></a>

### `AddMany`

```csharp
private IReadOnlyList<TreeViewNode> AddMany(IEnumerable<TreeItemData> items, bool folder, TreeViewNode? parent)
```

`Components/UITreeView.Items.cs` L76–91

Local names in the expression or body  
[`Destination`](UITreeView.md#m-destination-38) · [`Insert`](UITreeView.md#m-insert-41)

<a id="m-continuationcommand-45"></a>

### `_continuationCommand`

```csharp
private ContinuationCommand? _continuationCommand
```

`Components/UITreeView.Loading.cs` L53

<a id="m-findcontinuation-46"></a>

### `FindContinuation`

```csharp
private TreeViewNode? FindContinuation(TreeViewNode? parent)
```

`Components/UITreeView.Loading.cs` L66–71

Local names in the expression or body  
[`Destination`](UITreeView.md#m-destination-38)

<a id="m-ensurecontinuation-47"></a>

### `EnsureContinuation`

```csharp
private TreeViewNode EnsureContinuation(TreeViewNode? parent)
```

`Components/UITreeView.Loading.cs` L73–80

Local names in the expression or body  
[`_infrastructureStyles`](UITreeView.md#m-infrastructurestyles-9) · [`Destination`](UITreeView.md#m-destination-38) · [`_continuationCommand`](UITreeView.md#m-continuationcommand-45) · [`FindContinuation`](UITreeView.md#m-findcontinuation-46)

<a id="m-updatecontinuation-48"></a>

### `UpdateContinuation`

```csharp
private void UpdateContinuation(TreeViewNode? parent, TreeLoadResult result)
```

`Components/UITreeView.Loading.cs` L82–98

Local names in the expression or body  
[`Destination`](UITreeView.md#m-destination-38) · [`FindContinuation`](UITreeView.md#m-findcontinuation-46) · [`EnsureContinuation`](UITreeView.md#m-ensurecontinuation-47) · [`RefreshRow`](UITreeView.md#m-refreshrow-95)

<a id="m-populate-49"></a>

### `Populate`

```csharp
private async Task Populate(TreeOperationContext context, Func<TreeOperationContext, Task<TreeLoadResult>> load, TreeRetryKind kind)
```

`Components/UITreeView.Loading.cs` L100–161

Local names in the expression or body  
[`Destination`](UITreeView.md#m-destination-38) · [`FindContinuation`](UITreeView.md#m-findcontinuation-46) · [`EnsureContinuation`](UITreeView.md#m-ensurecontinuation-47) · [`_operationCleanup`](UITreeView.md#m-operationcleanup-61) · [`AcceptLoadResult`](UITreeView.md#m-acceptloadresult-68) · [`LogicalParent`](UITreeView.md#m-logicalparent-76) · [`ContainsNode`](UITreeView.md#m-containsnode-77) · [`_rowPresentations`](UITreeView.md#m-rowpresentations-87) · [`RefreshRow`](UITreeView.md#m-refreshrow-95) · [`GetNative`](UITreeView.md#m-getnative-102)

<a id="m-loadmore-50"></a>

### `LoadMore`

```csharp
private void LoadMore(TreeViewNode node)
```

`Components/UITreeView.Loading.cs` L163–170

Local names in the expression or body  
[`Populate`](UITreeView.md#m-populate-49) · [`OnLoadMore`](UITreeView.md#m-onloadmore-57) · [`_rootOperation`](UITreeView.md#m-rootoperation-58) · [`_operationsConnected`](UITreeView.md#m-operationsconnected-62) · [`RunOperation`](UITreeView.md#m-runoperation-67) · [`LogicalParent`](UITreeView.md#m-logicalparent-76) · [`ContainsNode`](UITreeView.md#m-containsnode-77)

<a id="m-rootoperation-58"></a>

### `_rootOperation`

```csharp
private readonly object _rootOperation
```

`Components/UITreeView.Operations.cs` L20

<a id="m-selectionoperation-59"></a>

### `_selectionOperation`

```csharp
private readonly object _selectionOperation
```

`Components/UITreeView.Operations.cs` L21

<a id="m-activeoperations-60"></a>

### `_activeOperations`

```csharp
private readonly Dictionary<object, CancellationTokenSource> _activeOperations
```

`Components/UITreeView.Operations.cs` L22

<a id="m-operationcleanup-61"></a>

### `_operationCleanup`

```csharp
private readonly Dictionary<CancellationToken, Action> _operationCleanup
```

`Components/UITreeView.Operations.cs` L23

<a id="m-operationsconnected-62"></a>

### `_operationsConnected`

```csharp
private bool _operationsConnected
```

`Components/UITreeView.Operations.cs` L24

<a id="m-initialized-63"></a>

### `_initialized`

```csharp
private bool _initialized
```

`Components/UITreeView.Operations.cs` L25

<a id="m-initializeoperations-64"></a>

### `InitializeOperations`

```csharp
private void InitializeOperations()
```

`Components/UITreeView.Operations.cs` L27–38

Local names in the expression or body  
[`Populate`](UITreeView.md#m-populate-49) · [`OnInitialize`](UITreeView.md#m-oninitialize-51) · [`_rootOperation`](UITreeView.md#m-rootoperation-58) · [`_operationsConnected`](UITreeView.md#m-operationsconnected-62) · [`_initialized`](UITreeView.md#m-initialized-63) · [`RunOperation`](UITreeView.md#m-runoperation-67)

<a id="m-disconnectoperations-65"></a>

### `DisconnectOperations`

```csharp
private void DisconnectOperations()
```

`Components/UITreeView.Operations.cs` L40–50

Local names in the expression or body  
[`_activeOperations`](UITreeView.md#m-activeoperations-60) · [`_operationCleanup`](UITreeView.md#m-operationcleanup-61) · [`_operationsConnected`](UITreeView.md#m-operationsconnected-62) · [`CancelSource`](UITreeView.md#m-cancelsource-66)

<a id="m-cancelsource-66"></a>

### `CancelSource`

```csharp
private static void CancelSource(CancellationTokenSource source)
```

`Components/UITreeView.Operations.cs` L52–56

<a id="m-runoperation-67"></a>

### `RunOperation`

```csharp
private async Task RunOperation(object key, TreeViewNode? node, Func<TreeOperationContext, Task> action)
```

`Components/UITreeView.Operations.cs` L58–76

Local names in the expression or body  
[`_activeOperations`](UITreeView.md#m-activeoperations-60) · [`_operationsConnected`](UITreeView.md#m-operationsconnected-62) · [`ContainsNode`](UITreeView.md#m-containsnode-77)

<a id="m-acceptloadresult-68"></a>

### `AcceptLoadResult`

```csharp
private void AcceptLoadResult(TreeOperationContext context, TreeLoadResult result)
```

`Components/UITreeView.Operations.cs` L78–84

Direct throws in source include `OperationCanceledException`.

Local names in the expression or body  
[`UpdateContinuation`](UITreeView.md#m-updatecontinuation-48) · [`ContainsNode`](UITreeView.md#m-containsnode-77)

<a id="m-handleexpanding-69"></a>

### `HandleExpanding`

```csharp
private void HandleExpanding(TreeView sender, TreeViewExpandingEventArgs args)
```

`Components/UITreeView.Operations.cs` L86–103

Direct throws in source include `OperationCanceledException`.

Local names in the expression or body  
[`Populate`](UITreeView.md#m-populate-49) · [`OnFolderOpenedFirst`](UITreeView.md#m-onfolderopenedfirst-52) · [`OnFolderOpened`](UITreeView.md#m-onfolderopened-53) · [`RunOperation`](UITreeView.md#m-runoperation-67) · [`ContainsNode`](UITreeView.md#m-containsnode-77) · [`ExecuteRecoverable`](UITreeView.md#m-executerecoverable-82) · [`RefreshRow`](UITreeView.md#m-refreshrow-95)

<a id="m-handlecollapsed-70"></a>

### `HandleCollapsed`

```csharp
private void HandleCollapsed(TreeView sender, TreeViewCollapsedEventArgs args)
```

`Components/UITreeView.Operations.cs` L105–112

Local names in the expression or body  
[`OnFolderClosed`](UITreeView.md#m-onfolderclosed-54) · [`RunOperation`](UITreeView.md#m-runoperation-67) · [`ExecuteRecoverable`](UITreeView.md#m-executerecoverable-82) · [`RefreshRow`](UITreeView.md#m-refreshrow-95)

<a id="m-notifyselection-71"></a>

### `NotifySelection`

```csharp
private void NotifySelection(TreeViewNode? node)
```

`Components/UITreeView.Operations.cs` L114–119

Local names in the expression or body  
[`OnSelectionChanged`](UITreeView.md#m-onselectionchanged-55) · [`_selectionOperation`](UITreeView.md#m-selectionoperation-59) · [`_activeOperations`](UITreeView.md#m-activeoperations-60) · [`CancelSource`](UITreeView.md#m-cancelsource-66) · [`RunOperation`](UITreeView.md#m-runoperation-67) · [`ClearSelectionFailure`](UITreeView.md#m-clearselectionfailure-81) · [`ExecuteRecoverable`](UITreeView.md#m-executerecoverable-82)

<a id="m-segments-72"></a>

### `Segments`

```csharp
private static string[] Segments(string path, bool allowTrailingSlash)
```

`Components/UITreeView.Paths.cs` L10–17

Local names in the expression or body  
[`ValidateKey`](UITreeView.md#m-validatekey-40)

<a id="m-addpath-73"></a>

### `AddPath`

```csharp
private TreeViewNode AddPath(string path, bool folder, TreeViewNode? parent)
```

`Components/UITreeView.Paths.cs` L19–32

Direct throws in source include `ArgumentException`.

Local names in the expression or body  
[`Destination`](UITreeView.md#m-destination-38) · [`FindChild`](UITreeView.md#m-findchild-39) · [`Insert`](UITreeView.md#m-insert-41) · [`Segments`](UITreeView.md#m-segments-72)

<a id="m-logicalparent-76"></a>

### `LogicalParent`

```csharp
private TreeViewNode? LogicalParent(TreeViewNode node)
```

`Components/UITreeView.Paths.cs` L52–53

Local names in the expression or body  
[`Items`](UITreeView.md#m-items-35)

<a id="m-containsnode-77"></a>

### `ContainsNode`

```csharp
internal bool ContainsNode(TreeViewNode node)
```

`Components/UITreeView.Paths.cs` L55–70

Local names in the expression or body  
[`Items`](UITreeView.md#m-items-35)

<a id="m-selectionfailure-80"></a>

### `_selectionFailure`

```csharp
private TreeViewNode? _selectionFailure
```

`Components/UITreeView.Recovery.cs` L10

<a id="m-clearselectionfailure-81"></a>

### `ClearSelectionFailure`

```csharp
private void ClearSelectionFailure()
```

`Components/UITreeView.Recovery.cs` L12–17

Local names in the expression or body  
[`Destination`](UITreeView.md#m-destination-38) · [`LogicalParent`](UITreeView.md#m-logicalparent-76) · [`ContainsNode`](UITreeView.md#m-containsnode-77) · [`_selectionFailure`](UITreeView.md#m-selectionfailure-80)

<a id="m-executerecoverable-82"></a>

### `ExecuteRecoverable`

```csharp
private async Task ExecuteRecoverable(TreeOperationContext context, Func<TreeOperationContext, Task> action, TreeRetryKind kind, TreeViewNode? row = null)
```

`Components/UITreeView.Recovery.cs` L19–57

Local names in the expression or body  
[`_infrastructureStyles`](UITreeView.md#m-infrastructurestyles-9) · [`Destination`](UITreeView.md#m-destination-38) · [`Insert`](UITreeView.md#m-insert-41) · [`_continuationCommand`](UITreeView.md#m-continuationcommand-45) · [`_operationCleanup`](UITreeView.md#m-operationcleanup-61) · [`LogicalParent`](UITreeView.md#m-logicalparent-76) · [`ContainsNode`](UITreeView.md#m-containsnode-77) · [`_selectionFailure`](UITreeView.md#m-selectionfailure-80) · [`RefreshRow`](UITreeView.md#m-refreshrow-95)

<a id="m-dispatchinfrastructure-83"></a>

### `DispatchInfrastructure`

```csharp
private void DispatchInfrastructure(TreeViewNode row)
```

`Components/UITreeView.Recovery.cs` L59–92

Local names in the expression or body  
[`SelectedItem`](UITreeView.md#m-selecteditem-29) · [`Destination`](UITreeView.md#m-destination-38) · [`Populate`](UITreeView.md#m-populate-49) · [`LoadMore`](UITreeView.md#m-loadmore-50) · [`OnFolderOpenedFirst`](UITreeView.md#m-onfolderopenedfirst-52) · [`OnFolderOpened`](UITreeView.md#m-onfolderopened-53) · [`OnFolderClosed`](UITreeView.md#m-onfolderclosed-54) · [`OnSelectionChanged`](UITreeView.md#m-onselectionchanged-55) · [`_selectionOperation`](UITreeView.md#m-selectionoperation-59) · [`_operationsConnected`](UITreeView.md#m-operationsconnected-62) · [`InitializeOperations`](UITreeView.md#m-initializeoperations-64) · [`RunOperation`](UITreeView.md#m-runoperation-67) · [`LogicalParent`](UITreeView.md#m-logicalparent-76) · [`ContainsNode`](UITreeView.md#m-containsnode-77) · [`ExecuteRecoverable`](UITreeView.md#m-executerecoverable-82)

<a id="m-realizationlist-84"></a>

### `_realizationList`

```csharp
private ListViewBase? _realizationList
```

`Components/UITreeView.Rendering.cs` L11

<a id="m-realizationgeneration-85"></a>

### `_realizationGeneration`

```csharp
private int _realizationGeneration
```

`Components/UITreeView.Rendering.cs` L12

<a id="m-pendingrows-86"></a>

### `_pendingRows`

```csharp
private readonly HashSet<TreeViewItem> _pendingRows
```

`Components/UITreeView.Rendering.cs` L13

<a id="m-rowpresentations-87"></a>

### `_rowPresentations`

```csharp
private readonly Dictionary<TreeViewItem, RowPresentation> _rowPresentations
```

`Components/UITreeView.Rendering.cs` L14

<a id="m-connectrealization-89"></a>

### `ConnectRealization`

```csharp
private void ConnectRealization(ComponentContext<TreeView> context)
```

`Components/UITreeView.Rendering.cs` L25–32

Local names in the expression or body  
[`AttachRealization`](UITreeView.md#m-attachrealization-91) · [`DetachRealization`](UITreeView.md#m-detachrealization-92)

<a id="m-findvisual-90"></a>

### `FindVisual`

```csharp
private static T? FindVisual<T>(DependencyObject root, string? name = null) where T : FrameworkElement
```

`Components/UITreeView.Rendering.cs` L34–44

<a id="m-attachrealization-91"></a>

### `AttachRealization`

```csharp
private void AttachRealization(TreeView tree)
```

`Components/UITreeView.Rendering.cs` L46–55

Local names in the expression or body  
[`ConnectGuides`](UITreeView.md#m-connectguides-20) · [`_realizationList`](UITreeView.md#m-realizationlist-84) · [`FindVisual`](UITreeView.md#m-findvisual-90) · [`DetachRealization`](UITreeView.md#m-detachrealization-92) · [`RefreshRealizedRows`](UITreeView.md#m-refreshrealizedrows-93) · [`RealizeRow`](UITreeView.md#m-realizerow-94)

<a id="m-detachrealization-92"></a>

### `DetachRealization`

```csharp
private void DetachRealization()
```

`Components/UITreeView.Rendering.cs` L57–65

Local names in the expression or body  
[`DisconnectGuides`](UITreeView.md#m-disconnectguides-21) · [`_realizationList`](UITreeView.md#m-realizationlist-84) · [`_realizationGeneration`](UITreeView.md#m-realizationgeneration-85) · [`_pendingRows`](UITreeView.md#m-pendingrows-86) · [`_rowPresentations`](UITreeView.md#m-rowpresentations-87) · [`RealizeRow`](UITreeView.md#m-realizerow-94) · [`RemovePresentation`](UITreeView.md#m-removepresentation-97)

<a id="m-refreshrealizedrows-93"></a>

### `RefreshRealizedRows`

```csharp
private void RefreshRealizedRows(DependencyObject root, TreeView tree)
```

`Components/UITreeView.Rendering.cs` L67–75

Local names in the expression or body  
[`QueueRow`](UITreeView.md#m-queuerow-96)

<a id="m-realizerow-94"></a>

### `RealizeRow`

```csharp
private void RealizeRow(ListViewBase sender, ContainerContentChangingEventArgs args)
```

`Components/UITreeView.Rendering.cs` L77–82

Local names in the expression or body  
[`QueueRow`](UITreeView.md#m-queuerow-96) · [`RemovePresentation`](UITreeView.md#m-removepresentation-97)

<a id="m-refreshrow-95"></a>

### `RefreshRow`

```csharp
private void RefreshRow(TreeViewNode node)
```

`Components/UITreeView.Rendering.cs` L84–87

Local names in the expression or body  
[`QueueRow`](UITreeView.md#m-queuerow-96) · [`GetNative`](UITreeView.md#m-getnative-102)

<a id="m-queuerow-96"></a>

### `QueueRow`

```csharp
private void QueueRow(TreeViewItem row)
```

`Components/UITreeView.Rendering.cs` L89–104

Local names in the expression or body  
[`ContainsNode`](UITreeView.md#m-containsnode-77) · [`_realizationList`](UITreeView.md#m-realizationlist-84) · [`_realizationGeneration`](UITreeView.md#m-realizationgeneration-85) · [`_pendingRows`](UITreeView.md#m-pendingrows-86) · [`RemovePresentation`](UITreeView.md#m-removepresentation-97) · [`ConfigureRow`](UITreeView.md#m-configurerow-98) · [`GetNative`](UITreeView.md#m-getnative-102)

<a id="m-removepresentation-97"></a>

### `RemovePresentation`

```csharp
private void RemovePresentation(TreeViewItem row)
```

`Components/UITreeView.Rendering.cs` L106–113

Local names in the expression or body  
[`_rowPresentations`](UITreeView.md#m-rowpresentations-87)

<a id="m-configurerow-98"></a>

### `ConfigureRow`

```csharp
private void ConfigureRow(TreeViewItem row, TreeViewNode node)
```

`Components/UITreeView.Rendering.cs` L115–165

Local names in the expression or body  
[`_infrastructureStyles`](UITreeView.md#m-infrastructurestyles-9) · [`ApplyIndentation`](UITreeView.md#m-applyindentation-23) · [`_rowPresentations`](UITreeView.md#m-rowpresentations-87) · [`FindVisual`](UITreeView.md#m-findvisual-90) · [`RemovePresentation`](UITreeView.md#m-removepresentation-97) · [`CreateInfrastructureRow`](UITreeView.md#m-createinfrastructurerow-99)

<a id="m-createinfrastructurerow-99"></a>

### `CreateInfrastructureRow`

```csharp
private FrameworkElement CreateInfrastructureRow(TreeViewNode node, TreeContinuationData data)
```

`Components/UITreeView.Rendering.cs` L167–273

Local names in the expression or body  
[`_infrastructureStyles`](UITreeView.md#m-infrastructurestyles-9) · [`LoadMore`](UITreeView.md#m-loadmore-50)

<a id="m-native-100"></a>

### `_native`

```csharp
private TreeView? _native
```

`Components/UITreeView.cs` L8

<a id="m-getnative-102"></a>

### `GetNative`

```csharp
private TreeView GetNative()
```

`Components/UITreeView.cs` L12–27

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_native`](UITreeView.md#m-native-100)
