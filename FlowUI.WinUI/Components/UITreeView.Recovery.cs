using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Threading.Tasks;

namespace FlowUI.WinUI.Components;

public partial class UITreeView
{
    private TreeViewNode? _selectionFailure;

    private void ClearSelectionFailure()
    {
        var row = _selectionFailure;
        _selectionFailure = null;
        if (row != null && ContainsNode(row)) Destination(LogicalParent(row)).Remove(row);
    }

    private async Task ExecuteRecoverable(TreeOperationContext context, Func<TreeOperationContext, Task> action, TreeRetryKind kind, TreeViewNode? row = null)
    {
        try
        {
            if (row?.Content is TreeContinuationData loading)
            {
                var previousError = loading.ErrorMessage;
                loading.SetLoading(true); RefreshRow(row);
                _operationCleanup[context.CancellationToken] = () =>
                {
                    if (row != null && ContainsNode(row)) { loading.SetError(previousError ?? "Loading failed"); RefreshRow(row); }
                };
            }
            await action(context);
            context.CancellationToken.ThrowIfCancellationRequested();
            if (row != null && ContainsNode(row)) Destination(LogicalParent(row)).Remove(row);
            if (ReferenceEquals(_selectionFailure, row)) _selectionFailure = null;
        }
        catch (Exception error) when (error is not OperationCanceledException && !context.CancellationToken.IsCancellationRequested && (context.Node == null || ContainsNode(context.Node)))
        {
            var parent = kind == TreeRetryKind.Selection ? (context.Node == null ? null : LogicalParent(context.Node)) : context.Node;
            if (row == null || !ContainsNode(row))
            {
                var data = new TreeContinuationData(_continuationCommand ??= new ContinuationCommand(this), _infrastructureStyles)
                { IsAuxiliary = true, RetryKind = kind, Target = context.Node };
                data.SetError(error.Message);
                row = new TreeViewNode { Content = data };
                var nodes = Destination(parent);
                if (kind == TreeRetryKind.Selection && context.Node != null) nodes.Insert(nodes.IndexOf(context.Node) + 1, row);
                else nodes.Add(row);
            }
            else { ((TreeContinuationData)row.Content).SetError(error.Message); RefreshRow(row); }
            if (kind == TreeRetryKind.Selection) _selectionFailure = row;
        }
        finally
        {
            _operationCleanup.Remove(context.CancellationToken);
        }
    }

    private void DispatchInfrastructure(TreeViewNode row)
    {
        if (!_operationsConnected || !ContainsNode(row) || row.Content is not TreeContinuationData data || data.Loading) return;
        var target = data.IsAuxiliary ? data.Target : LogicalParent(row);
        if (target != null && !ContainsNode(target)) { Destination(LogicalParent(row)).Remove(row); return; }
        switch (data.RetryKind)
        {
            case TreeRetryKind.Initialize:
                InitializeOperations();
                break;
            case TreeRetryKind.FirstOpen:
                if (target?.Content is not TreeItemData item) return;
                _ = RunOperation(target, target, async context =>
                {
                    if (OnFolderOpenedFirst != null) await Populate(context, OnFolderOpenedFirst, TreeRetryKind.FirstOpen);
                    context.CancellationToken.ThrowIfCancellationRequested();
                    item.HasBeenOpened = true;
                    if (OnFolderOpened != null) await ExecuteRecoverable(context, OnFolderOpened, TreeRetryKind.Open);
                });
                break;
            case TreeRetryKind.Open:
                if (target != null && OnFolderOpened != null) _ = RunOperation(target, target, c => ExecuteRecoverable(c, OnFolderOpened, TreeRetryKind.Open, row));
                break;
            case TreeRetryKind.Close:
                if (target != null && OnFolderClosed != null) _ = RunOperation(target, target, c => ExecuteRecoverable(c, OnFolderClosed, TreeRetryKind.Close, row));
                break;
            case TreeRetryKind.Selection:
                if (ReferenceEquals(SelectedItem, target) && OnSelectionChanged != null) _ = RunOperation(_selectionOperation, target, c => ExecuteRecoverable(c, OnSelectionChanged, TreeRetryKind.Selection, row));
                break;
            case TreeRetryKind.More:
                LoadMore(row);
                break;
        }
    }
}
