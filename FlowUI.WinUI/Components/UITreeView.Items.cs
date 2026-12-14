using Microsoft.UI.Xaml.Controls;
using FlowUI.WinUI.Core;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FlowUI.WinUI.Components;

public partial class UITreeView
{
    public IList<TreeViewNode> Items => GetNative().RootNodes;

    public TreeViewNode AddFolder(string path, TreeViewNode? parent = null) => AddPath(path, true, parent);
    public TreeViewNode AddFile(string path, TreeViewNode? parent = null) => AddPath(path, false, parent);
    public TreeViewNode AddFolder(TreeItemData data, TreeViewNode? parent = null) => AddData(data, true, parent);
    public TreeViewNode AddFile(TreeItemData data, TreeViewNode? parent = null) => AddData(data, false, parent);

    public IReadOnlyList<TreeViewNode> AddFolder(IEnumerable<string> keys, TreeViewNode? parent = null) => AddKeys(keys, true, parent);
    public IReadOnlyList<TreeViewNode> AddFile(IEnumerable<string> keys, TreeViewNode? parent = null) => AddKeys(keys, false, parent);
    public IReadOnlyList<TreeViewNode> AddFolder(IEnumerable<TreeItemData> items, TreeViewNode? parent = null) => AddMany(items, true, parent);
    public IReadOnlyList<TreeViewNode> AddFile(IEnumerable<TreeItemData> items, TreeViewNode? parent = null) => AddMany(items, false, parent);
    public IReadOnlyList<TreeViewNode> AddFolder(Func<IEnumerable<string>> load, TreeViewNode? parent = null) => AddFolder(load(), parent);
    public IReadOnlyList<TreeViewNode> AddFile(Func<IEnumerable<string>> load, TreeViewNode? parent = null) => AddFile(load(), parent);
    public async Task<IReadOnlyList<TreeViewNode>> AddFolder(Func<Task<IEnumerable<string>>> load, TreeViewNode? parent = null) => AddFolder(await load(), parent);
    public async Task<IReadOnlyList<TreeViewNode>> AddFile(Func<Task<IEnumerable<string>>> load, TreeViewNode? parent = null) => AddFile(await load(), parent);

    private IList<TreeViewNode> Destination(TreeViewNode? parent)
    {
        var roots = Items;
        if (parent == null) return roots;
        if (!ContainsNode(parent) || parent.Content is not TreeItemData { IsFolder: true })
            throw new InvalidOperationException("Destination must be a folder belonging to this tree.");
        return parent.Children;
    }

    private static TreeViewNode? FindChild(IList<TreeViewNode> nodes, string key)
    {
        foreach (var node in nodes)
            if (node.Content is TreeItemData data && string.Equals(data.Key, key, StringComparison.Ordinal)) return node;
        return null;
    }

    private static void ValidateKey(string key)
    {
        if (string.IsNullOrEmpty(key) || key.Contains('/')) throw new ArgumentException("Expected a nonempty local key without '/'.", nameof(key));
    }

    private TreeViewNode Insert(IList<TreeViewNode> nodes, TreeItemData data, bool folder, TreeViewNode? existing)
    {
        ValidateKey(data.Key);
        if (existing != null)
        {
            if (((TreeItemData)existing.Content).IsFolder != folder) throw new InvalidOperationException("Conflicting item type: " + data.Key);
            return existing;
        }
        data.IsFolder = folder;
        if (string.IsNullOrEmpty(data.Name)) data.Name = data.Key;
        var node = new TreeViewNode { Content = data, HasUnrealizedChildren = folder };
        nodes.Add(node);
        OnItemAdded?.Invoke(node);
        return node;
    }

    private TreeViewNode AddData(TreeItemData data, bool folder, TreeViewNode? parent)
    {
        var nodes = Destination(parent);
        return Insert(nodes, data, folder, FindChild(nodes, data.Key));
    }

    private IReadOnlyList<TreeViewNode> AddKeys(IEnumerable<string> keys, bool folder, TreeViewNode? parent)
    {
        IEnumerable<TreeItemData> Models() { foreach (var key in keys) yield return new TreeItemData { Key = key }; }
        return AddMany(Models(), folder, parent);
    }

    private IReadOnlyList<TreeViewNode> AddMany(IEnumerable<TreeItemData> items, bool folder, TreeViewNode? parent)
    {
        var nodes = Destination(parent);
        var index = new Dictionary<string, TreeViewNode>(StringComparer.Ordinal);
        foreach (var node in nodes)
            if (node.Content is TreeItemData data) index.TryAdd(data.Key, node);
        var result = new List<TreeViewNode>();
        foreach (var data in items)
        {
            index.TryGetValue(data.Key, out var existing);
            var node = Insert(nodes, data, folder, existing);
            index[data.Key] = node;
            result.Add(node);
        }
        return result;
    }
}
