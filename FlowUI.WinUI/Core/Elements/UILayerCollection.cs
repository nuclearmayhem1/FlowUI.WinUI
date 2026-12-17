using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Rendering;
using Microsoft.UI.Xaml;

namespace FlowUI.WinUI.Core;

public partial class UIElement
{
    private UILayerCollection? _layers;

    /// <summary>Independent presentation roots owned by this component, outside its ordinary child layout.</summary>
    public UILayerCollection Layers
    {
        get
        {
            VerifyAccess();
            return _layers ??= new UILayerCollection(this);
        }
    }

    internal UILayerCollection? ExistingLayers => _layers;

    internal void AttachLayerPresentation(FrameworkElement native, object scope)
    {
        if (_layers is not { Count: > 0 } layers || Window == null) return;
        if (_nativeRepresentations?.Count != 1)
            throw new LogicalContractException("A window-layer owner requires a single native presentation.");
        layers.Attach(native, scope);
    }

    internal void AttachExistingLayerPresentation()
    {
        if (Window == null || _nativeRepresentations == null) return;
        if (_nativeRepresentations.Count != 1)
            throw new LogicalContractException("A window-layer owner requires a single native presentation.");
        var presentation = _nativeRepresentations[0];
        AttachLayerPresentation(presentation.Native, presentation.Scope);
    }

    internal void ReleaseLayerSubroot(UIElement root, UILayer layer)
    {
        if (!ReferenceEquals(root.LayerReservation, layer))
            throw new LogicalContractException("The root is not reserved by this layer.");
        ReleaseSubroot(root);
    }
}

/// <summary>Layers have logical ownership but no contribution to the owner's ordinary layout.</summary>
public sealed class UILayerCollection : IReadOnlyList<UILayer>
{
    private readonly UIElement _owner;
    private readonly List<UILayer> _layers = new();
    private Presentation? _presentation;
    private bool _mutating;

    internal UILayerCollection(UIElement owner) => _owner = owner;

    public int Count => _layers.Count;
    public UILayer this[int index] => _layers[index];
    public IEnumerator<UILayer> GetEnumerator() => _layers.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public void Add(UILayer layer) => Insert(Count, layer);

    public void Insert(int index, UILayer layer)
    {
        ArgumentNullException.ThrowIfNull(layer);
        Mutate(() =>
        {
            if ((uint)index > (uint)_layers.Count) throw new ArgumentOutOfRangeException(nameof(index));
            if (layer.Owner != null) throw new LogicalContractException("The layer already belongs to a component.");

            _owner.AcquireLayerSubroot(layer.Content, layer);
            layer.Owner = _owner;
            _layers.Insert(index, layer);
            try
            {
                // Late additions use the existing native representation, without
                // inserting any wrapper into the owner's normal visual tree.
                if (_presentation == null) _owner.AttachExistingLayerPresentation();
                else MountLayer(_presentation, layer);
                UpdateOrder();
            }
            catch
            {
                try { if (_presentation is { } p) UnmountLayer(p, layer, false); }
                finally
                {
                    _layers.Remove(layer);
                    layer.Owner = null;
                    _owner.ReleaseLayerSubroot(layer.Content, layer);
                }
                throw;
            }
        });
    }

    public bool Remove(UILayer layer) => RemoveCore(layer, null);

    internal bool Remove(UILayer layer, UIElement authority)
        => RemoveCore(layer, authority);

    private bool RemoveCore(UILayer layer, UIElement? authority)
    {
        bool removed = false;
        Mutate(() =>
        {
            if (!_layers.Contains(layer)) return;
            if (layer.OwnerManagedPresentation && !ReferenceEquals(authority, _owner))
                throw new LogicalContractException("The component owns this layer.");
            if (layer.OwnerManagedPresentation && layer.Content.IsRootMounted)
                throw new LogicalContractException("The component must unmount this layer before removal.");
            try { if (_presentation is { } p) UnmountLayer(p, layer, false); }
            finally
            {
                _layers.Remove(layer);
                layer.Owner = null;
                _owner.ReleaseLayerSubroot(layer.Content, layer);
                removed = true;
            }
            UpdateOrder();
        });
        return removed;
    }

    public void Move(int oldIndex, int newIndex)
    {
        Mutate(() =>
        {
            if ((uint)oldIndex >= (uint)Count || (uint)newIndex >= (uint)Count)
                throw new ArgumentOutOfRangeException();
            if (oldIndex == newIndex) return;
            var layer = _layers[oldIndex];
            if (layer.OwnerManagedPresentation ||
                _layers.Skip(Math.Min(oldIndex, newIndex)).Take(Math.Abs(oldIndex - newIndex) + 1)
                    .Any(item => item.OwnerManagedPresentation))
                throw new LogicalContractException("The component owns the order of its layers.");
            _layers.RemoveAt(oldIndex);
            _layers.Insert(newIndex, layer);
            UpdateOrder();
        });
    }

    public void Replace(int index, UILayer layer)
    {
        ArgumentNullException.ThrowIfNull(layer);
        _owner.VerifyAccess();
        var previous = _layers[index];
        if (ReferenceEquals(previous, layer)) return;
        if (previous.OwnerManagedPresentation)
            throw new LogicalContractException("The component owns this layer.");
        Insert(index, layer);
        Remove(previous);
    }

    public void Clear()
    {
        _owner.VerifyAccess();
        if (_layers.Any(layer => layer.OwnerManagedPresentation))
            throw new LogicalContractException("The component owns its layers.");
        List<Exception>? errors = null;
        foreach (var layer in _layers.ToArray())
            try { Remove(layer); }
            catch (Exception e) { (errors ??= new()).Add(e); }
        if (errors != null) throw new AggregateException(errors).Flatten();
    }

    private void Mutate(Action action)
    {
        _owner.VerifyAccess();
        ConditionalEvaluator.VerifyNotEvaluating();
        Stylesheet.VerifyNotApplying();
        UIElementCollection.VerifyNotApplyingReconciliation();
        ReactiveEffect.VerifyWriteAccess();
        if (_mutating) throw new LogicalContractException("Recursive layer mutation is not supported.");
        _mutating = true;
        try { action(); }
        finally { _mutating = false; }
    }

    internal void ReplaceContent(UILayer layer, UIElement next)
    {
        Mutate(() =>
        {
            if (!ReferenceEquals(layer.Owner, _owner))
                throw new LogicalContractException("The layer does not belong to this component.");
            var previous = layer.Content;
            _owner.AcquireLayerSubroot(next, layer);
            var p = _presentation;
            FrameworkElement? mounted = null;
            FrameworkElement? previousHost = null;
            try
            {
                if (p != null && p.Entries.TryGetValue(layer, out var entry))
                {
                    previousHost = entry.RootHost;
                    mounted = WinUIRenderer.MountSubroot(next, _owner, p.Scope);
                    entry.SurfaceEntry.Replace(next, mounted);
                    p.Entries[layer] = new MountedLayer(entry.SurfaceEntry, mounted);
                }
            }
            catch
            {
                try { if (mounted != null) WinUIRenderer.UnmountSubroot(mounted, _owner); }
                finally { _owner.ReleaseLayerSubroot(next, layer); }
                throw;
            }

            // Capture the previous root host before replacing its registration.
            // Its logical ownership remains valid until renderer cleanup finishes.
            layer.CommitContent(next);
            try
            {
                if (p != null && mounted != null)
                    WinUIRenderer.UnmountSubroot(previousHost!, _owner);
            }
            finally
            {
                _owner.ReleaseLayerSubroot(previous, layer);
                previous.ReleaseLayerRoot(layer);
            }
        });
    }

    private sealed record MountedLayer(WindowLayerHost.Entry SurfaceEntry, FrameworkElement RootHost);

    private sealed class Presentation(FrameworkElement native, object scope)
    {
        internal FrameworkElement Native { get; } = native;
        internal object Scope { get; } = scope;
        internal Dictionary<UILayer, MountedLayer> Entries { get; } = new(ReferenceEqualityComparer.Instance);
    }

    internal void Attach(FrameworkElement native, object scope)
    {
        if (_presentation is { } current)
        {
            if (ReferenceEquals(current.Native, native) && ReferenceEquals(current.Scope, scope)) return;
            throw new LogicalContractException("The component already owns a layer presentation.");
        }

        var p = new Presentation(native, scope);
        _presentation = p;
        var alreadyMutating = _mutating;
        _mutating = true;
        WinUIRenderer.RegisterNativeCleanup(native, () => Cleanup(p));
        try
        {
            foreach (var layer in _layers) MountLayer(p, layer);
            UpdateOrder();
        }
        catch
        {
            Cleanup(p);
            throw;
        }
        finally { _mutating = alreadyMutating; }
    }

    private void MountLayer(Presentation p, UILayer layer)
    {
        if (layer.OwnerManagedPresentation || _owner.Window is not { } window) return;
        var host = window.EnsureLayerHost();
        var sequence = host.ReserveOrder();
        var native = WinUIRenderer.MountSubroot(layer.Content, _owner, p.Scope);
        try
        {
            var entry = host.Register(_owner, p.Native, layer, layer.Content, native, sequence);
            p.Entries.Add(layer, new MountedLayer(entry, native));
        }
        catch
        {
            WinUIRenderer.UnmountSubroot(native, _owner);
            throw;
        }
    }

    private void UnmountLayer(Presentation p, UILayer layer, bool automatic)
    {
        if (!p.Entries.Remove(layer, out var entry)) return;
        try { entry.SurfaceEntry.Dispose(); }
        finally { WinUIRenderer.UnmountSubroot(entry.RootHost, _owner, automatic); }
    }

    private void Cleanup(Presentation p)
    {
        if (!ReferenceEquals(_presentation, p)) return;
        var alreadyMutating = _mutating;
        _mutating = true;
        List<Exception>? errors = null;
        try
        {
            foreach (var layer in p.Entries.Keys.ToArray())
                try { UnmountLayer(p, layer, true); }
                catch (Exception e) { (errors ??= new()).Add(e); }
        }
        finally
        {
            _presentation = null;
            _mutating = alreadyMutating;
        }
        if (errors != null) throw new AggregateException(errors).Flatten();
    }

    private void UpdateOrder()
    {
        if (_presentation is { Entries.Count: > 0 })
            _owner.Window?.CurrentLayerHost?.Reorder(_owner, _layers);
    }

    internal static void RemapClonedAnchors(UIElement original, UIElement clone)
    {
        var mapping = new Dictionary<UIElement, UIElement>(ReferenceEqualityComparer.Instance);
        Pair(original, clone, mapping);
        foreach (var pair in mapping)
        {
            if (pair.Key.ExistingLayers is not { } source || pair.Value.ExistingLayers is not { } target)
                continue;
            for (int i = 0; i < source.Count; i++)
                if (source[i].Anchor is { } anchor && mapping.TryGetValue(anchor, out var remapped))
                    target[i].Anchor = remapped;
        }
    }

    private static void Pair(UIElement original, UIElement clone, Dictionary<UIElement, UIElement> map)
    {
        if (!map.TryAdd(original, clone)) return;
        if (original is UIContainer a && clone is UIContainer b && a.Children.Count == b.Children.Count)
            for (int i = 0; i < a.Children.Count; i++) Pair(a.Children[i], b.Children[i], map);
        if (original.ExistingLayers is { } source && clone.ExistingLayers is { } target)
            for (int i = 0; i < source.Count; i++) Pair(source[i].Content, target[i].Content, map);

        var originalRoots = original.OwnedRoots.Where(root => root.LayerReservation == null).ToArray();
        var cloneRoots = clone.OwnedRoots.Where(root => root.LayerReservation == null).ToArray();
        if (originalRoots.Length == cloneRoots.Length)
            for (int i = 0; i < originalRoots.Length; i++) Pair(originalRoots[i], cloneRoots[i], map);
    }
}
