using FlowUI.WinUI.Components;
using Microsoft.UI.Xaml.Controls;
using System.Collections.Generic;
using System.Threading;

namespace FlowUI.WinUI.Core;

public class TreeOperationContext
{
    internal TreeOperationContext(UITreeView tree, TreeViewNode? node, CancellationToken cancellationToken = default)
    {
        Tree = tree;
        Node = node;
        Path = tree.GetPath(node);
        CancellationToken = cancellationToken;
    }

    public UITreeView Tree { get; }
    public TreeViewNode? Node { get; }
    public string Key => (Node?.Content as TreeItemData)?.Key ?? "";
    public string Name => (Node?.Content as TreeItemData)?.Name ?? "";
    public string Path { get; }
    public CancellationToken CancellationToken { get; }
    public System.IProgress<double>? Progress { get; internal set; }
    private void Validate()
    {
        CancellationToken.ThrowIfCancellationRequested();
        if (Node != null && !Tree.ContainsNode(Node))
            throw new System.OperationCanceledException();
    }

    private T Checked<T>(System.Func<T> action) { Validate(); return action(); }
    public IList<TreeViewNode> Items => Checked(() => Node?.Children ?? Tree.Items);
    public TreeViewNode AddFolder(string path) => Checked(() => Tree.AddFolder(path, Node));
    public TreeViewNode AddFile(string path) => Checked(() => Tree.AddFile(path, Node));
    public TreeViewNode AddFolder(TreeItemData data) => Checked(() => Tree.AddFolder(data, Node));
    public TreeViewNode AddFile(TreeItemData data) => Checked(() => Tree.AddFile(data, Node));
    public IReadOnlyList<TreeViewNode> AddFolder(IEnumerable<string> keys) => Checked(() => Tree.AddFolder(keys, Node));
    public IReadOnlyList<TreeViewNode> AddFile(IEnumerable<string> keys) => Checked(() => Tree.AddFile(keys, Node));
    public IReadOnlyList<TreeViewNode> AddFolder(IEnumerable<TreeItemData> items) => Checked(() => Tree.AddFolder(items, Node));
    public IReadOnlyList<TreeViewNode> AddFile(IEnumerable<TreeItemData> items) => Checked(() => Tree.AddFile(items, Node));
    public TreeViewNode? GetItem(string path) => Checked(() => Tree.GetItem(path, Node));
    public bool TryGetItem(string path, out TreeViewNode? node) { Validate(); return Tree.TryGetItem(path, out node, Node); }
}
