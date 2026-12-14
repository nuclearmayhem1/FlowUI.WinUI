using Microsoft.UI.Xaml.Controls;
using FlowUI.WinUI.Core;
using System;
using System.Collections.Generic;

namespace FlowUI.WinUI.Components;

public partial class UITreeView
{
    private static string[] Segments(string path, bool allowTrailingSlash)
    {
        if (allowTrailingSlash && path.EndsWith("/", StringComparison.Ordinal)) path = path.Substring(0, path.Length - 1);
        if (path.Length == 0) return Array.Empty<string>();
        var parts = path.Split('/');
        foreach (var part in parts) ValidateKey(part);
        return parts;
    }

    private TreeViewNode AddPath(string path, bool folder, TreeViewNode? parent)
    {
        var parts = Segments(path, folder);
        if (parts.Length == 0) throw new ArgumentException("Cannot insert the root.", nameof(path));
        var nodes = Destination(parent);
        TreeViewNode? node = null;
        for (int i = 0; i < parts.Length; i++)
        {
            var key = parts[i];
            node = Insert(nodes, new TreeItemData { Key = key }, i < parts.Length - 1 || folder, FindChild(nodes, key));
            nodes = node.Children;
        }
        return node!;
    }

    public TreeViewNode? GetItem(string path, TreeViewNode? parent = null)
    {
        var nodes = Destination(parent);
        var parts = Segments(path, true);
        TreeViewNode? node = parent;
        foreach (var part in parts)
        {
            node = FindChild(nodes, part);
            if (node == null) return null;
            nodes = node.Children;
        }
        if (path.EndsWith("/", StringComparison.Ordinal) && node?.Content is TreeItemData { IsFolder: false }) return null;
        return node;
    }

    public bool TryGetItem(string path, out TreeViewNode? node, TreeViewNode? parent = null) => (node = GetItem(path, parent)) != null;

    // WinUI may expose a synthetic parent for root nodes.
    private TreeViewNode? LogicalParent(TreeViewNode node)
        => Items.Contains(node) ? null : node.Parent;

    internal bool ContainsNode(TreeViewNode node)
    {
        var roots = Items;

        while (true)
        {
            if (roots.Contains(node)) return true;

            var parent = node.Parent;

            if (parent == null || !parent.Children.Contains(node))
                return false;

            node = parent;
        }
    }

    public string GetPath(TreeViewNode? node)
    {
        if (node == null) return "";

        if (!ContainsNode(node))
            throw new InvalidOperationException("Node does not belong to this tree.");

        var parts = new Stack<string>();

        for (var current = node; current != null; current = current.Parent)
        {
            if (current.Content is not TreeItemData data)
                throw new InvalidOperationException("Unmanaged node in path.");

            parts.Push(data.Key);

            if (Items.Contains(current)) break;
        }

        return string.Join("/", parts);
    }

    public TreeOperationContext GetContext(TreeViewNode? node = null) => new(this, node);
}
