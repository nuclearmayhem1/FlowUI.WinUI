using System;
using System.Collections.Generic;
using System.Linq;
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using FlowElement = FlowUI.WinUI.Core.UIElement;

namespace FlowUI.WinUI.Rendering;

internal readonly record struct LayerPresentation(Rect? Clip, double X, double Y, double Scale, double Opacity, bool HitTestVisible);

// Private window-wide presentation plane. It never participates in the
// primary root's desired size or changes logical ownership.
internal sealed class WindowLayerHost : Panel, IDisposable
{
    private readonly UIWindow _window;
    private readonly Canvas _overlay = new();
    private readonly List<Entry> _entries = new();
    private FrameworkElement? _primary;
    private bool _listening;
    private bool _disposed;
    private bool _refreshing;
    private bool _orderDirty;
    private long _sequence;

    internal WindowLayerHost(UIWindow window)
    {
        _window = window;
        Children.Add(_overlay);
    }

    internal long ReserveOrder() => checked(_sequence++);

    internal void AttachPrimary(FrameworkElement primary)
    {
        if (_primary != null) throw new InvalidOperationException("Primary content already attached.");
        Children.Insert(0, primary);
        _primary = primary;
    }

    internal void DetachPrimary()
    {
        if (_primary == null) return;
        Children.Remove(_primary);
        _primary = null;
    }

    protected override Size MeasureOverride(Size available)
    {
        _primary?.Measure(available);
        _overlay.Measure(available);
        return _primary?.DesiredSize ?? new Size(0, 0);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var rect = new Rect(0, 0, finalSize.Width, finalSize.Height);
        _primary?.Arrange(rect);
        _overlay.Arrange(rect);
        return finalSize;
    }

    internal Entry Register(FlowElement owner, FrameworkElement ownerNative, UILayer layer,
        FlowElement root, FrameworkElement rootHost, long sequence)
    {
        if (_disposed) throw new ObjectDisposedException(nameof(WindowLayerHost));
        var entry = new Entry(this, owner, ownerNative, layer, root, rootHost, sequence);
        try
        {
            (layer.LocalHost?.Invoke(ownerNative) ?? _overlay).Children.Add(entry.Surface);
            _entries.Add(entry);
            _orderDirty = true;
            StartListening();
            return entry;
        }
        catch
        {
            entry.Dispose();
            throw;
        }
    }

    internal FrameworkElement? FindSurface(UILayer layer)
        => _entries.FirstOrDefault(e => ReferenceEquals(e.Layer, layer))?.Surface;

    internal bool IsInsideLayer(DependencyObject native, UILayer layer)
    {
        foreach (var entry in _entries)
        {
            if (!ReferenceEquals(native, entry.Surface)) continue;
            if (ReferenceEquals(entry.Layer, layer)) return true;
            for (FlowElement? owner = entry.Owner; owner != null; owner = owner.OwnershipParent)
                if (ReferenceEquals(owner, layer.Content)) return true;
        }
        return false;
    }

    internal void Reorder(FlowElement owner, IReadOnlyList<UILayer> logicalLayers)
    {
        var current = _entries.Where(e => ReferenceEquals(e.Owner, owner)).ToArray();
        var orders = current.Select(e => e.Sequence).OrderBy(x => x).ToArray();
        int i = 0;
        foreach (var layer in logicalLayers)
        {
            var entry = current.FirstOrDefault(e => ReferenceEquals(e.Layer, layer));
            if (entry != null) entry.Sequence = orders[i++];
        }
        _orderDirty = true;
    }

    private void StartListening()
    {
        if (_listening) return;
        LayoutUpdated += OnLayoutUpdated;
        CompositionTarget.Rendering += OnRendering;
        _listening = true;
    }

    private void StopListening()
    {
        if (!_listening) return;
        CompositionTarget.Rendering -= OnRendering;
        LayoutUpdated -= OnLayoutUpdated;
        _listening = false;
    }

    private void OnLayoutUpdated(object? sender, object args) => Refresh();
    private void OnRendering(object? sender, object args) => Refresh();

    private void Refresh()
    {
        if (_disposed || _refreshing || _entries.Count == 0 ||
            !_overlay.IsLoaded || _overlay.XamlRoot is not { } xamlRoot)
            return;

        _refreshing = true;
        try
        {
            if (_orderDirty)
            {
                // Rank instead of copying potentially enormous logical ZIndex
                // values into the much smaller native Canvas.ZIndex domain.
                int rank = 0;
                foreach (var e in _entries.OrderBy(e => e.Layer.ZIndex).ThenBy(e => e.Sequence))
                {
                    if (Canvas.GetZIndex(e.Surface) != rank)
                        Canvas.SetZIndex(e.Surface, rank);
                    rank++;
                }
                _orderDirty = false;
            }

            var entries = _entries.ToArray();
            foreach (var entry in entries) if (!entry.Layer.Inline) entry.Surface.SetInlineHost(null);
            foreach (var entry in entries) if (entry.Layer.Inline) entry.Surface.SetInlineHost(entry.OwnerNative as Panel);
            foreach (var entry in entries) entry.Visit = 0;
            foreach (var entry in entries) Resolve(entry);

            bool Resolve(Entry entry)
            {
                if (entry.Visit == 2) return entry.Available;
                if (entry.Visit == 1) return false; // cyclic presentation references
                entry.Visit = 1;
                Rect? reference = null;
                if (entry.Layer.Inline)
                {
                    entry.Available = entry.OwnerNative.IsLoaded && entry.Owner.IsEligible && Visible(entry.OwnerNative);
                    entry.Surface.SetReference(null);
                    entry.Visit = 2;
                    return entry.Available;
                }
                var inverse = (entry.Layer.LocalHost?.Invoke(entry.OwnerNative) ?? _overlay).TransformToVisual(null).Inverse;
                if (inverse != null && entry.Layer.IsVisible && entry.Owner.IsEligible &&
                    entry.OwnerNative.IsLoaded && ReferenceEquals(entry.OwnerNative.XamlRoot, xamlRoot) &&
                    DependenciesAvailable(entry.Owner) && Visible(entry.OwnerNative) &&
                    (entry.Layer.Anchor ?? _window.Root) is { } anchor &&
                    ReferenceEquals(anchor.Window, _window) && anchor.IsEligible &&
                    DependenciesAvailable(anchor) && anchor.FindLoadedNative(xamlRoot) is { } native &&
                    Visible(native))
                {
                    var bounds = native.TransformToVisual(null).TransformBounds(
                        new Rect(0, 0, native.RenderSize.Width, native.RenderSize.Height));
                    var local = inverse.TransformBounds(bounds);
                    if (double.IsFinite(local.X) && double.IsFinite(local.Y) &&
                        double.IsFinite(local.Width) && double.IsFinite(local.Height) &&
                        local.Width >= 0 && local.Height >= 0)
                        reference = local;
                }
                entry.Available = reference.HasValue;
                entry.Surface.SetReference(reference);
                entry.Surface.RefreshPresentation();
                entry.Visit = 2;
                return entry.Available;
            }

            bool DependenciesAvailable(FlowElement element)
            {
                for (FlowElement? parent = element; parent != null; parent = parent.OwnershipParent)
                {
                    // Decorative local planes must not leak member overlays
                    // into the window-wide interactive presentation.
                    if (parent.LayerReservation is { OwnerManagedPresentation: true, Inline: false })
                        return false;
                    var dependency = entries.FirstOrDefault(e => ReferenceEquals(e.Root, parent));
                    if (dependency != null && !Resolve(dependency)) return false;
                }
                return true;
            }
        }
        finally { _refreshing = false; }
    }

    private static bool Visible(FrameworkElement element)
    {
        for (DependencyObject? current = element; current != null;
            current = VisualTreeHelper.GetParent(current))
            if (current is Microsoft.UI.Xaml.UIElement ui && ui.Visibility != Visibility.Visible)
                return false;
        return true;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        StopListening();
        var errors = new List<Exception>();
        foreach (var entry in _entries.ToArray())
            try { entry.Dispose(); } catch (Exception e) { errors.Add(e); }
        DetachPrimary();
        Children.Clear();
        if (errors.Count != 0) throw new AggregateException(errors).Flatten();
    }

    internal sealed class Entry : IDisposable
    {
        private readonly WindowLayerHost _host;
        private readonly List<ReactiveEffect> _effects = new();
        private bool _disposed;
        internal FlowElement Owner { get; }
        internal FrameworkElement OwnerNative { get; }
        internal UILayer Layer { get; }
        internal FlowElement Root { get; private set; }
        internal LayerSurface Surface { get; }
        internal long Sequence { get; set; }
        internal int Visit { get; set; }
        internal bool Available { get; set; }

        internal Entry(WindowLayerHost host, FlowElement owner, FrameworkElement ownerNative,
            UILayer layer, FlowElement root, FrameworkElement rootHost, long sequence)
        {
            _host = host;
            Owner = owner;
            OwnerNative = ownerNative;
            Layer = layer;
            Root = root;
            Sequence = sequence;
            Surface = new LayerSurface(rootHost, layer.LayoutBounds, layer.Presentation == null ? null : size => layer.Presentation(owner, size));
            try
            {
                if (layer.ConfigureOwnerSurface is { } configureOwner)
                {
                    var effect = new ReactiveEffect(() => configureOwner(owner, Surface));
                    _effects.Add(effect);
                    effect.Run();
                }
                foreach (var configure in layer.NativeConfigurations)
                {
                    var effect = new ReactiveEffect(() => configure(Surface));
                    _effects.Add(effect);
                    effect.Run();
                }
                layer.Changed += Changed;
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        private void Changed()
        {
            Surface.SetDeclaration(Layer.LayoutBounds);
            _host._orderDirty = true;
        }

        internal void Replace(FlowElement next, FrameworkElement rootHost)
        {
            Surface.Replace(rootHost);
            Root = next;
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            Layer.Changed -= Changed;
            foreach (var effect in _effects) effect.Dispose();
            _effects.Clear();
            (VisualTreeHelper.GetParent(Surface) as Panel)?.Children.Remove(Surface);
            Surface.DetachContent();
            _host._entries.Remove(this);
            _host._orderDirty = true;
            if (_host._entries.Count == 0) _host.StopListening();
        }
    }

    internal sealed class LayerSurface : Panel
    {
        private FrameworkElement _rootHost;
        private Panel? _inlineHost;

        internal void SetInlineHost(Panel? host)
        {
            if (ReferenceEquals(host, _inlineHost)) return;
            var previous = _inlineHost;
            var children = _motion?.Children ?? Children;
            (previous?.Children ?? children).Remove(_rootHost);
            try { (host?.Children ?? children).Add(_rootHost); }
            catch { (previous?.Children ?? children).Add(_rootHost); throw; }
            _inlineHost = host;
        }
        private Rect? _reference;
        private BoundsDeclaration _declaration;
        private RectangleGeometry? _boundsClip;
        private RectangleGeometry? _previousClip;
        private readonly Func<Size, LayerPresentation>? _presentation;
        private readonly Grid? _viewport;
        private readonly Grid? _motion;
        private readonly RectangleGeometry _presentationClip = new();
        private readonly CompositeTransform _presentationTransform = new();
        private LayerPresentation? _lastPresentation;

        internal void RefreshPresentation() => ApplyPresentation(RenderSize);

        private void ApplyPresentation(Size size)
        {
            if (_presentation == null || _viewport == null || _motion == null) return;
            var state = _presentation(size);
            if (_lastPresentation == state) return;
            _lastPresentation = state;
            if (state.Clip is { } clip)
            {
                _presentationClip.Rect = clip;
                _viewport.Clip = _presentationClip;
            }
            else _viewport.Clip = null;
            _presentationTransform.TranslateX = state.X;
            _presentationTransform.TranslateY = state.Y;
            _presentationTransform.ScaleX = _presentationTransform.ScaleY = state.Scale;
            _motion.Opacity = state.Opacity;
            _viewport.IsHitTestVisible = state.HitTestVisible;
        }

        internal LayerSurface(FrameworkElement rootHost, BoundsDeclaration declaration,
            Func<Size, LayerPresentation>? presentation)
        {
            _rootHost = rootHost;
            _declaration = declaration;
            _presentation = presentation;
            if (presentation == null) Children.Add(rootHost);
            else
            {
                _viewport = new Grid();
                _motion = new Grid { RenderTransform = _presentationTransform, RenderTransformOrigin = new Point(0.5, 0.5) };
                _motion.Children.Add(rootHost);
                _viewport.Children.Add(_motion);
                Children.Add(_viewport);
            }
            Visibility = Visibility.Collapsed;
        }

        internal void Replace(FrameworkElement next)
        {
            var children = _inlineHost?.Children ?? _motion?.Children ?? Children;
            var previous = _rootHost;
            children.Remove(previous);
            try { children.Add(next); }
            catch { children.Add(previous); throw; }
            _rootHost = next;
            InvalidateMeasure();
        }

        internal void DetachContent()
        {
            _inlineHost?.Children.Remove(_rootHost);
            _inlineHost = null;
            _motion?.Children.Clear();
            Children.Clear();
        }

        internal void SetDeclaration(BoundsDeclaration declaration)
        {
            if (_declaration.Equals(declaration)) return;
            _declaration = declaration;
            InvalidateMeasure();
        }

        internal void SetReference(Rect? reference)
        {
            if (_reference.Equals(reference) && Visibility == (reference.HasValue ? Visibility.Visible : Visibility.Collapsed)) return;
            _reference = reference;
            Visibility = reference.HasValue ? Visibility.Visible : Visibility.Collapsed;
            InvalidateMeasure();
        }

        private static Size ResolveMeasurementConstraints(
            BoundsConfiguration configuration,
            Rect reference)
        {
            var referenceSize = new Size(
                reference.Width,
                reference.Height);

            var baseline = BoundsResolver.Resolve(
                configuration,
                reference,
                referenceSize,
                _ => new Size(0, 0));

            bool autoWidth =
                !configuration.IsAnchored &&
                configuration.Width.IsAuto;

            bool autoHeight =
                !configuration.IsAnchored &&
                configuration.Height.IsAuto;

            if (!configuration.Operations.IsDefaultOrEmpty)
            {
                foreach (var operation in configuration.Operations)
                {
                    if (operation.Kind != BoundsOperationKind.Extend ||
                        !operation.Extent.IsAuto)
                        continue;

                    if ((operation.Direction & BoundsDirection.Horizontal)
                        != BoundsDirection.None)
                        autoWidth = true;

                    if ((operation.Direction & BoundsDirection.Vertical)
                        != BoundsDirection.None)
                        autoHeight = true;
                }
            }

            return new Size(
                autoWidth && configuration.Width.IsAuto
                    ? double.PositiveInfinity
                    : baseline.Width,

                autoHeight && configuration.Height.IsAuto
                    ? double.PositiveInfinity
                    : baseline.Height);
        }

        protected override Size MeasureOverride(Size available)
        {
            if (_reference is not { } reference)
                return new Size(0, 0);

            var referenceSize = new Size(
                reference.Width,
                reference.Height);

            var effective = BoundsResolver.Resolve(
                _declaration,
                reference,
                referenceSize,
                configuration =>
                {
                    _rootHost.Measure(
                        ResolveMeasurementConstraints(
                            configuration,
                            reference));

                    return _rootHost.DesiredSize;
                });

            var size = new Size(
                effective.Width,
                effective.Height);

            if (_viewport != null)
                _viewport.Measure(size);
            else
                _rootHost.Measure(size);

            if (Canvas.GetLeft(this) != effective.X)
                Canvas.SetLeft(this, effective.X);

            if (Canvas.GetTop(this) != effective.Y)
                Canvas.SetTop(this, effective.Y);

            return size;
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            var rect = new Rect(0, 0, finalSize.Width, finalSize.Height);
            if (_viewport != null) _viewport.Arrange(rect);
            else _rootHost.Arrange(rect);

            if (_declaration.Overflow is BoundsOverflow.Auto or BoundsOverflow.Hide)
            {
                if (!ReferenceEquals(Clip, _boundsClip) || _boundsClip == null)
                {
                    _previousClip = Clip;
                    _boundsClip = new RectangleGeometry();
                    Clip = _boundsClip;
                }
                if (!_boundsClip.Rect.Equals(rect)) _boundsClip.Rect = rect;
            }
            else if (_boundsClip != null)
            {
                if (ReferenceEquals(Clip, _boundsClip)) Clip = _previousClip;
                _boundsClip = null;
                _previousClip = null;
            }
            ApplyPresentation(finalSize);
            return finalSize;
        }
    }
}
