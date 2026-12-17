using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml.Controls;

namespace FlowUI.WinUI.Components;

public partial class UITreeView : Component<UITreeView, TreeView>
{
    private TreeView? _native;

    public UITreeView(string? name = null) : base(name) { }

    private TreeView GetNative()
    {
        VerifyAccess();

        if (_native != null && !_native.DispatcherQueue.HasThreadAccess)
            throw new System.InvalidOperationException(
                "TreeView must be accessed on its owning UI thread.");

        return _native ??= ComponentPipeline.CreateNative<TreeView>(native =>
        {
            native.SelectionMode = TreeViewSelectionMode.Single;
            native.CanDragItems = false;
            native.CanReorderItems = false;
            native.AllowDrop = false;
        });
    }

    protected override TreeView Create() => GetNative();

    protected override UIElement CreateClone() => new UITreeView
    {
        LoadMoreTag = LoadMoreTag, LoadingTag = LoadingTag, ErrorTag = ErrorTag,
        OnInitialize = OnInitialize, OnFolderOpenedFirst = OnFolderOpenedFirst,
        OnFolderOpened = OnFolderOpened, OnFolderClosed = OnFolderClosed,
        OnSelectionChanged = OnSelectionChanged, OnItemAdded = OnItemAdded, OnLoadMore = OnLoadMore,
        FolderClosedTag = FolderClosedTag,
        FolderOpenTag = FolderOpenTag,
        FileTag = FileTag,
        ItemNameTag = ItemNameTag,
        RetryTag = RetryTag,
        GuideMode = GuideMode,
        GuideStyle = GuideStyle.Clone(),
        Indentation = Indentation,
    };
}
