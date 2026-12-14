using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace FlowUI.WinUI.Components;

public partial class UITreeView
{
    public Func<TreeOperationContext, Task<TreeLoadResult>>? OnInitialize { get; set; }
    public Func<TreeOperationContext, Task<TreeLoadResult>>? OnFolderOpenedFirst { get; set; }
    public Func<TreeOperationContext, Task>? OnFolderOpened { get; set; }
    public Func<TreeOperationContext, Task>? OnFolderClosed { get; set; }
    public Func<TreeOperationContext, Task>? OnSelectionChanged { get; set; }
    public Action<TreeViewNode>? OnItemAdded { get; set; }
    public Func<TreeOperationContext, object?, Task<TreeLoadResult>>? OnLoadMore { get; set; }

    private readonly object _rootOperation = new();
    private readonly object _selectionOperation = new();
    private readonly Dictionary<object, CancellationTokenSource> _activeOperations = new();
    private readonly Dictionary<CancellationToken, Action> _operationCleanup = new();
    private bool _operationsConnected;
    private bool _initialized;

    private void InitializeOperations()
    {
        _operationsConnected = true;
        if (_initialized) return;
        _ = RunOperation(_rootOperation, null, async context =>
        {
            if (OnInitialize != null)
                await Populate(context, OnInitialize, TreeRetryKind.Initialize);
            context.CancellationToken.ThrowIfCancellationRequested();
            _initialized = true;
        });
    }

    private void DisconnectOperations()
    {
        _operationsConnected = false;
        var active = new List<CancellationTokenSource>(_activeOperations.Values);
        _activeOperations.Clear();
        foreach (var source in active)
        {
            if (_operationCleanup.Remove(source.Token, out var cleanup)) cleanup();
            CancelSource(source);
        }
    }

    private static void CancelSource(CancellationTokenSource source)
    {
        try { source.Cancel(); }
        catch (AggregateException error) { System.Diagnostics.Debug.WriteLine(error); }
    }

    private async Task RunOperation(object key, TreeViewNode? node, Func<TreeOperationContext, Task> action)
    {
        if (!_operationsConnected || _activeOperations.ContainsKey(key)) return;
        var source = new CancellationTokenSource();
        _activeOperations.Add(key, source);
        try
        {
            var context = new TreeOperationContext(this, node, source.Token);
            await action(context);
        }
        catch (OperationCanceledException) when (source.IsCancellationRequested || (node != null && !ContainsNode(node))) { }
        catch (Exception error) { System.Diagnostics.Debug.WriteLine(error); }
        finally
        {
            if (_activeOperations.TryGetValue(key, out var current) && ReferenceEquals(current, source))
                _activeOperations.Remove(key);
            source.Dispose();
        }
    }

    private void AcceptLoadResult(TreeOperationContext context, TreeLoadResult result)
    {
        context.CancellationToken.ThrowIfCancellationRequested();
        if (context.Node != null && !ContainsNode(context.Node)) throw new OperationCanceledException();
        UpdateContinuation(context.Node, result);
        if (context.Node != null) context.Node.HasUnrealizedChildren = false;
    }

    private void HandleExpanding(TreeView sender, TreeViewExpandingEventArgs args)
    {
        var node = args.Node;
        RefreshRow(node);
        if (node.Content is not TreeItemData { IsFolder: true } data) return;
        _ = RunOperation(node, node, async context =>
        {
            if (!data.HasBeenOpened)
            {
                if (OnFolderOpenedFirst != null)
                    await Populate(context, OnFolderOpenedFirst, TreeRetryKind.FirstOpen);
                context.CancellationToken.ThrowIfCancellationRequested();
                if (!ContainsNode(node)) throw new OperationCanceledException();
                data.HasBeenOpened = true;
            }
            if (OnFolderOpened != null) await ExecuteRecoverable(context, OnFolderOpened, TreeRetryKind.Open);
        });
    }

    private void HandleCollapsed(TreeView sender, TreeViewCollapsedEventArgs args)
    {
        var node = args.Node;
        RefreshRow(node);
        if (node.Content is not TreeItemData { IsFolder: true } || OnFolderClosed == null) return;
        // Closure notification is independent of an in-flight population.
        _ = RunOperation(new object(), node, context => ExecuteRecoverable(context, OnFolderClosed, TreeRetryKind.Close));
    }

    private void NotifySelection(TreeViewNode? node)
    {
        if (_activeOperations.Remove(_selectionOperation, out var previous)) CancelSource(previous);
        ClearSelectionFailure();
        if (OnSelectionChanged != null) _ = RunOperation(_selectionOperation, node, context => ExecuteRecoverable(context, OnSelectionChanged, TreeRetryKind.Selection));
    }
}
