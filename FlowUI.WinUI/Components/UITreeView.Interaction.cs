using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml.Controls;
using System;

namespace FlowUI.WinUI.Components;

public partial class UITreeView
{
    private TreeViewNode? _selectedItem;
    private bool _synchronizingSelection;
    private int _selectionGeneration;

    public TreeViewNode? SelectedItem
    {
        get
        {
            VerifyAccess();
            if (_selectedItem != null && !ContainsNode(_selectedItem)) Select(null);
            return _selectedItem;
        }
        set => Select(value);
    }

    public void Select(TreeViewNode? node)
    {
        var native = GetNative();
        if (node != null && (!ContainsNode(node) || node.Content is not TreeItemData { IsFolder: false }))
            throw new ArgumentException("Selection must be a file belonging to this tree.", nameof(node));
        if (ReferenceEquals(_selectedItem, node)) return;
        _selectedItem = node;
        SynchronizeSelection(native);
        NotifySelection(node);
    }

    private void SynchronizeSelection(TreeView native)
    {
        if (_synchronizingSelection) return;
        _synchronizingSelection = true;
        try
        {
            if (_selectedItem != null && !ContainsNode(_selectedItem)) _selectedItem = null;
            if (!ReferenceEquals(native.SelectedNode, _selectedItem)) native.SelectedNode = _selectedItem;
        }
        finally { _synchronizingSelection = false; }
    }

    protected override void Connect(ComponentContext<TreeView> context)
    {
        var native = context.Native;
        context.Subscribe(() => native.ItemInvoked += HandleItemInvoked, () => native.ItemInvoked -= HandleItemInvoked);
        context.Subscribe(() => native.SelectionChanged += HandleSelectionChanged, () => native.SelectionChanged -= HandleSelectionChanged);
        context.Subscribe(() => native.Expanding += HandleExpanding, () => native.Expanding -= HandleExpanding);
        context.Subscribe(() => native.Collapsed += HandleCollapsed, () => native.Collapsed -= HandleCollapsed);
        context.OnCleanup(() => { _selectionGeneration++; DisconnectOperations(); });
        ConnectRealization(context);
        SynchronizeSelection(native);
        InitializeOperations();
    }

    private void HandleItemInvoked(TreeView sender, TreeViewItemInvokedEventArgs args)
    {
        if (args.InvokedItem is not TreeViewNode node || node.Content is not TreeItemData data) return;
        if (data.IsFolder)
        {
            if (node.IsExpanded) sender.Collapse(node);
            else sender.Expand(node);
            SynchronizeSelection(sender);
        }
        else Select(node);
    }

    private void HandleSelectionChanged(TreeView sender, TreeViewSelectionChangedEventArgs args)
    {
        if (_synchronizingSelection) return;

        var generation = _selectionGeneration;
        sender.DispatcherQueue.TryEnqueue(() =>
        {
            if (generation != _selectionGeneration || !_operationsConnected) return;
            var node = sender.SelectedNode;

            if (node?.Content is TreeItemData { IsFolder: false } && ContainsNode(node))
                Select(node);
            else
                SynchronizeSelection(sender);
        });
    }
}
