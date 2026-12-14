using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Input;

namespace FlowUI.WinUI.Components;

internal enum TreeRetryKind { None, Initialize, FirstOpen, Open, Close, More, Selection }

public sealed class TreeContinuationData : INotifyPropertyChanged
{
    internal object? Token;
    internal TreeRetryKind RetryKind;
    internal TreeViewNode? Target;
    internal bool IsAuxiliary;
    public string? ErrorMessage { get; private set; }
    public Visibility ErrorVisibility => ErrorMessage != null && !Loading ? Visibility.Visible : Visibility.Collapsed;
    internal void SetError(string message)
    {
        Loading = false; ErrorMessage = message;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));
    }
    public ICommand Command { get; }
    private readonly TreeInfrastructureStyles _styles;
    internal TreeContinuationData(ICommand command, TreeInfrastructureStyles styles) { Command = command; _styles = styles; }
    public object? LoadMoreStyle => _styles.LoadMore;
    public object? LoadingStyle => _styles.Loading;
    public object? ErrorStyle => _styles.Error;
    public event PropertyChangedEventHandler? PropertyChanged;
    public Visibility ButtonVisibility => Loading || ErrorMessage != null || IsAuxiliary ? Visibility.Collapsed : Visibility.Visible;
    public Visibility ProgressVisibility => Loading ? Visibility.Visible : Visibility.Collapsed;
    public bool Loading { get; private set; }
    public bool IsIndeterminate { get; private set; } = true;
    public double Value { get; private set; }
    internal void SetLoading(bool loading)
    {
        Loading = loading; if (loading) ErrorMessage = null; IsIndeterminate = true; Value = 0;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));
    }
    internal void Report(double value)
    {
        if (!Loading || double.IsNaN(value)) return;
        IsIndeterminate = false; Value = Math.Clamp(value, 0, 100);
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));
    }
}

public partial class UITreeView
{
    private ContinuationCommand? _continuationCommand;
    private sealed class ContinuationCommand : ICommand
    {
        private readonly UITreeView _tree;
        internal ContinuationCommand(UITreeView tree) => _tree = tree;
        public event EventHandler? CanExecuteChanged { add { } remove { } }
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter)
        {
            if (parameter is TreeViewNode node) _tree.DispatchInfrastructure(node);
        }
    }

    private TreeViewNode? FindContinuation(TreeViewNode? parent)
    {
        foreach (var node in Destination(parent))
            if (node.Content is TreeContinuationData { IsAuxiliary: false }) return node;
        return null;
    }

    private TreeViewNode EnsureContinuation(TreeViewNode? parent)
    {
        var existing = FindContinuation(parent);
        if (existing != null) return existing;
        var node = new TreeViewNode { Content = new TreeContinuationData(_continuationCommand ??= new ContinuationCommand(this), _infrastructureStyles) };
        Destination(parent).Add(node);
        return node;
    }

    private void UpdateContinuation(TreeViewNode? parent, TreeLoadResult result)
    {
        var node = FindContinuation(parent);
        if (result.IsFullyLoaded)
        {
            if (node != null) Destination(parent).Remove(node);
            return;
        }
        node ??= EnsureContinuation(parent);
        var data = (TreeContinuationData)node.Content;
        data.Token = result.ContinuationData;
        data.RetryKind = TreeRetryKind.More;
        data.SetLoading(false); RefreshRow(node);
        // Keep the continuation after all ordinary children.
        var nodes = Destination(parent);
        if (nodes.IndexOf(node) != nodes.Count - 1) { nodes.Remove(node); nodes.Add(node); }
    }

    private async Task Populate(TreeOperationContext context, Func<TreeOperationContext, Task<TreeLoadResult>> load, TreeRetryKind kind)
    {
        var parent = context.Node;
        var existing = FindContinuation(parent);
        var node = existing ?? EnsureContinuation(parent);
        var data = (TreeContinuationData)node.Content;
        data.SetLoading(true); RefreshRow(node);
        var dispatcher = GetNative().DispatcherQueue;
        bool completed = false;
        bool failed = false;
        data.RetryKind = kind;
        IProgress<double>? progressMarker = null;
        progressMarker = new Progress<double>(value =>
        {
            if (context.CancellationToken.IsCancellationRequested) return;
            void Apply()
            {
                if (context.CancellationToken.IsCancellationRequested ||
                    !ReferenceEquals(context.Progress, progressMarker) ||
                    !ContainsNode(node))
                    return;

                data.Report(value);

                if (GetNative().ContainerFromNode(node) is TreeViewItem row &&
                    _rowPresentations.TryGetValue(row, out var presentation) &&
                    presentation.Visual is ProgressBar bar)
                {
                    bar.IsIndeterminate = data.IsIndeterminate;
                    bar.Value = data.Value;
                }
            }
            if (dispatcher.HasThreadAccess) Apply(); else dispatcher.TryEnqueue(() => Apply());
        });
        context.Progress = progressMarker;
        void CleanupCancelled()
        {
            if (!ContainsNode(node)) return;
            if (existing == null) Destination(LogicalParent(node)).Remove(node);
            else { data.SetLoading(false); RefreshRow(node); }
        }
        _operationCleanup[context.CancellationToken] = CleanupCancelled;
        try { AcceptLoadResult(context, await load(context)); completed = true; }
        catch (Exception error) when (error is not OperationCanceledException && !context.CancellationToken.IsCancellationRequested && (parent == null || ContainsNode(parent)))
        {
            failed = true;
            data.SetError(error.Message); RefreshRow(node);
            var nodes = Destination(parent);
            if (nodes.Contains(node) && nodes.IndexOf(node) != nodes.Count - 1) { nodes.Remove(node); nodes.Add(node); }
            throw;
        }
        finally
        {
            context.Progress = null;
            _operationCleanup.Remove(context.CancellationToken);
            if (!context.CancellationToken.IsCancellationRequested && !failed && ContainsNode(node))
            {
                data.SetLoading(false); RefreshRow(node);
                if (!completed && existing == null) Destination(parent).Remove(node);
            }
        }
    }

    private void LoadMore(TreeViewNode node)
    {
        if (!_operationsConnected || !ContainsNode(node) || node.Content is not TreeContinuationData data || data.Loading || OnLoadMore == null) return;
        var parent = LogicalParent(node);
        var token = data.Token;
        var load = OnLoadMore;
        _ = RunOperation((object?)parent ?? _rootOperation, parent, context => Populate(context, c => load(c, token), TreeRetryKind.More));
    }
}
