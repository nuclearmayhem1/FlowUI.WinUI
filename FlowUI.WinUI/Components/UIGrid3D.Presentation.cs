using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;

namespace FlowUI.WinUI.Components;

public partial class UIGrid3D
{
    public string? PanelTag { get; set; } = "Grid3DPanel";
    public string? HeaderTag { get; set; } = "Grid3DHeader";
    public string? RenderLayersTag { get; set; } = "Grid3DLayers";
    public string? RenderLayerContentTag { get; set; } = "Grid3DContent";
    public string? DepthSliderTag { get; set; } = "Grid3DDepthSlider";
    public string? DepthIndicatorTag { get; set; } = "Grid3DDepthIndicator";

    private sealed class LocalPresentation
    {
        private readonly UIGrid3D _owner;
        private readonly ComponentContext<Grid> _context;
        private readonly Action<Grid> _templates;
        private readonly Action<Grid>? _panelStyle;
        private readonly Brush _defaultPanelBackground;

        private readonly PlaneHost _body = new();
        private readonly CheckBox _renderLayers = new() { Content = "Layers", MinWidth = 0 };
        private readonly CheckBox _renderContent = new() { Content = "Content", MinWidth = 0 };
        private readonly Slider _depth = new()
        {
            Minimum = 0, Maximum = 0, StepFrequency = 0.05,
            SmallChange = 1, LargeChange = 1, MinWidth = 64,
            VerticalAlignment = VerticalAlignment.Center
        };
        private readonly TextBlock _indicator = new() { VerticalAlignment = VerticalAlignment.Center };
        // A layer has at most one real content mount and one decorative
        // shell. When retaining content, a collapsed real mount can coexist
        // with a visible shell without mounting the logical root twice.
        private readonly Dictionary<UILayer, Plane> _contentPlanes = new(ReferenceEqualityComparer.Instance);
        private readonly Dictionary<UILayer, Plane> _shellPlanes = new(ReferenceEqualityComparer.Instance);
        private bool _syncing;
        private bool _disposed;
        private UILayer? _probeLayer;

        internal LocalPresentation(UIGrid3D owner, ComponentContext<Grid> context, Action<Grid> templates)
        {
            _owner = owner;
            _context = context;
            _templates = templates;
            _defaultPanelBackground = CreateDefaultPanelBackground();
            var stylesheet = owner.ResolveStylesheet();
            _panelStyle = stylesheet?.PrepareNative<Grid>(owner.PanelTag);
            var header = new Grid { ColumnSpacing = 8 };
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            header.Children.Add(_renderLayers);
            header.Children.Add(_renderContent); Grid.SetColumn(_renderContent, 1);
            header.Children.Add(_depth); Grid.SetColumn(_depth, 2);
            header.Children.Add(_indicator); Grid.SetColumn(_indicator, 3);
            stylesheet?.PrepareNative<Grid>(owner.HeaderTag)(header);
            stylesheet?.PrepareNative<CheckBox>(owner.RenderLayersTag)(_renderLayers);
            stylesheet?.PrepareNative<CheckBox>(owner.RenderLayerContentTag)(_renderContent);
            stylesheet?.PrepareNative<Slider>(owner.DepthSliderTag)(_depth);
            stylesheet?.PrepareNative<TextBlock>(owner.DepthIndicatorTag)(_indicator);

            context.Native.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            context.Native.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            context.Native.Children.Add(_body); Grid.SetRow(_body, 1);
            context.Native.Children.Add(header); // above decorative planes
            Canvas.SetZIndex(header, 1);

            _renderLayers.Checked += LayersChanged;
            _renderLayers.Unchecked += LayersChanged;
            _renderContent.Checked += ContentChanged;
            _renderContent.Unchecked += ContentChanged;
            _depth.ValueChanged += DepthChanged;
        }

        // Actual UIGrid panels and empty decorative panels use exactly the
        // same owner template, native-tag and Native(...) declarations.
        internal void StylePanel(Grid grid, Action<Action>? registerCleanup = null)
        {
            grid.Background = _defaultPanelBackground;
            _templates(grid);
            _panelStyle?.Invoke(grid);
            if (registerCleanup == null) _owner.ApplyNativeConfigurations(grid);
            else _owner.ApplyNativeConfigurations(grid, registerCleanup);
        }

        private static Brush CreateDefaultPanelBackground()
        {
            // Use the standard opaque WinUI surface colour when available.
            var application = Microsoft.UI.Xaml.Application.Current;
            if (application != null &&
                application.Resources.TryGetValue("SolidBackgroundFillColorBaseBrush", out var value) &&
                value is SolidColorBrush brush && brush.Color.A == 255 && brush.Opacity == 1)
                return new SolidColorBrush(brush.Color);

            bool dark = application?.RequestedTheme == ApplicationTheme.Dark;
            byte channel = dark ? (byte)32 : (byte)243;
            return new SolidColorBrush(Windows.UI.Color.FromArgb(255, channel, channel, channel));
        }

        private void LayersChanged(object sender, RoutedEventArgs e)
        {
            if (!_syncing) _owner.RenderLayers.Value = _renderLayers.IsChecked == true;
        }

        private void ContentChanged(object sender, RoutedEventArgs e)
        {
            if (!_syncing) _owner.RenderLayerContent.Value = _renderContent.IsChecked == true;
        }

        private void DepthChanged(object sender, RangeBaseValueChangedEventArgs e)
        {
            if (!_syncing) _owner.DepthPosition.Value = e.NewValue;
        }

        internal void InvalidateBaseline() => _body.InvalidateBaseline();

        internal void Update(UILayer[] layers, int foreground, double position, bool render)
        {
            if (_disposed) return;
            _syncing = true;
            try
            {
                _renderLayers.IsChecked = _owner.RenderLayers.Value;
                _renderContent.IsChecked = _owner.RenderLayerContent.Value;
                _renderContent.IsEnabled = render && layers.Length > 1;
                _depth.Maximum = Math.Max(0, layers.Length - 1);
                _depth.Value = position;
                _depth.IsEnabled = layers.Length > 1;
                _indicator.Text = layers.Length == 0 ? "0 / 0" : $"{foreground + 1} / {layers.Length}";
            }
            finally { _syncing = false; }

            // Determine modes without touching the canonical array or any
            // grid's child collection. Existing content mounts are reused.
            var desired = new Dictionary<UILayer, bool>(ReferenceEqualityComparer.Instance);
            for (int z = foreground; z < layers.Length; z++)
            {
                if (z != foreground && !render) break;
                desired.Add(layers[z], z == foreground || _owner.RenderLayerContent.Value);
            }
            // The first grid is the sizing authority. When starting away
            // from zero, measure it once in an invisible sizing mount.
            UILayer? probe = layers.Length > 0 && foreground != 0 && !_body.HasBaseline
                ? layers[0] : null;
            bool retain = _owner.RetainNativeContent.Value;

            // Shells are cheap; only real, previously mounted content is
            // eligible for retention. Disabling retention immediately
            // releases every inactive real mount.
            foreach (var layer in _shellPlanes.Keys.ToArray())
                if (!desired.TryGetValue(layer, out bool showContent) || showContent)
                    ReleasePlane(_shellPlanes, layer);

            foreach (var pair in _contentPlanes.ToArray())
            {
                if (ReferenceEquals(pair.Key, probe) ||
                    (desired.TryGetValue(pair.Key, out bool needsContent) && needsContent))
                    continue;

                if (retain)
                {
                    pair.Value.Surface.Visibility = Visibility.Collapsed;
                    pair.Value.SetInteraction(false, false);
                }
                else ReleasePlane(_contentPlanes, pair.Key);
            }

            _probeLayer = probe;
            if (probe != null)
            {
                var sizing = GetPlane(probe, true);
                sizing.Surface.Visibility = Visibility.Visible;
                sizing.Surface.Opacity = 0;
                sizing.SetInteraction(false, false);
                _body.SetProbe(sizing, () =>
                {
                    // Layout callbacks must not mutate native membership.
                    // Reconcile again on the UI dispatcher after measurement.
                    _context.Native.DispatcherQueue.TryEnqueue(() =>
                    {
                        if (!_disposed && ReferenceEquals(_probeLayer, probe) && _body.HasBaseline)
                            _owner.RefreshPresentation();
                    });
                });
            }
            else _body.SetProbe(null, null);

            var ordered = new List<Plane>(desired.Count);
            // Farthest first, foreground last. Only foreground accepts input
            // or contributes to the main panel's desired size.
            for (int z = layers.Length - 1; z >= foreground; z--)
            {
                var layer = layers[z];
                if (!desired.TryGetValue(layer, out bool content)) continue;
                var plane = GetPlane(layer, content);
                if (!plane.HasContent) ((UIGrid)layer.Content).RefreshDefinitions((Grid)plane.Native);
                bool front = z == foreground;
                double distance = front ? 0 : z - position;
                var offset = _owner.DepthOffset.Value;
                plane.X = distance * offset.X;
                plane.Y = distance * offset.Y;
                plane.Surface.Visibility = Visibility.Visible;
                plane.Surface.Opacity = 1;
                plane.First = z == 0;
                plane.SetInteraction(front, _owner.Shadows.Value && !front);
                ordered.Add(plane);
            }
            _body.SetPlanes(ordered);
        }

        private Plane GetPlane(UILayer layer, bool content)
        {
            var planes = content ? _contentPlanes : _shellPlanes;
            if (!planes.TryGetValue(layer, out var plane))
            {
                plane = Create(layer, content);
                planes.Add(layer, plane);
            }
            return plane;
        }

        private Plane Create(UILayer layer, bool content)
        {
            if (content)
            {
                var root = _context.MountSubroot(layer.Content);
                try { return new Plane(root, true); }
                catch
                {
                    _context.UnmountSubroot(layer.Content);
                    throw;
                }
            }

            var shell = new Grid();
            var cleanups = new List<Action>();
            try
            {
                ((UIGrid)layer.Content).RefreshDefinitions(shell);
                StylePanel(shell, cleanups.Add);
                return new Plane(shell, false, cleanups);
            }
            catch
            {
                DisposeConfigurations(cleanups);
                throw;
            }
        }

        private static void DisposeConfigurations(List<Action> cleanups)
        {
            var errors = new List<Exception>();
            foreach (var cleanup in cleanups)
                try { cleanup(); }
                catch (Exception error) { errors.Add(error); }
            cleanups.Clear();
            if (errors.Count > 0) throw new AggregateException(errors);
        }

        // Structural removal is unconditional, regardless of retention.
        internal void Release(UILayer layer)
        {
            try { ReleasePlane(_shellPlanes, layer); }
            finally { ReleasePlane(_contentPlanes, layer); }
        }

        private void ReleasePlane(Dictionary<UILayer, Plane> planes, UILayer layer)
        {
            if (!planes.Remove(layer, out var plane)) return;
            try
            {
                _body.Remove(plane);
                plane.Dispose();
            }
            finally
            {
                if (plane.HasContent) _context.UnmountSubroot(layer.Content);
                else if (plane.Cleanups != null) DisposeConfigurations(plane.Cleanups);
            }
        }

        internal void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _renderLayers.Checked -= LayersChanged;
            _renderLayers.Unchecked -= LayersChanged;
            _renderContent.Checked -= ContentChanged;
            _renderContent.Unchecked -= ContentChanged;
            _depth.ValueChanged -= DepthChanged;

            // ComponentContext already unmounts its content roots on
            // automatic cleanup; the lightweight native shells are ours.
            var errors = new List<Exception>();
            foreach (var plane in _contentPlanes.Values.Concat(_shellPlanes.Values))
            {
                try
                {
                    _body.Remove(plane);
                    plane.Dispose();
                }
                catch (Exception error) { errors.Add(error); }
                if (plane.Cleanups != null)
                    try { DisposeConfigurations(plane.Cleanups); }
                    catch (Exception error) { errors.Add(error); }
            }
            _contentPlanes.Clear();
            _shellPlanes.Clear();
            if (errors.Count != 0) throw new AggregateException(errors);
        }
    }

    // No global layer-host rendering loop: layout is invalidated by depth,
    // offset, style or ordinary native layout changes only.
    private sealed class PlaneHost : Panel
    {
        private readonly List<Plane> _ordered = new();
        private Size? _firstDesired;
        private Plane? _probe;
        private Action? _probeMeasured;
        internal bool HasBaseline => _firstDesired.HasValue;

        internal void SetProbe(Plane? plane, Action? measured)
        {
            if (!ReferenceEquals(_probe, plane))
            {
                _probe = plane;
                if (plane != null && !Children.Contains(plane.Surface))
                    Children.Add(plane.Surface);
                InvalidateMeasure();
            }
            if (plane != null) Canvas.SetZIndex(plane.Surface, -1);
            _probeMeasured = measured;
        }

        internal void InvalidateBaseline()
        {
            _firstDesired = null;
            InvalidateMeasure();
        }

        internal void Remove(Plane plane)
        {
            _ordered.Remove(plane);
            if (ReferenceEquals(_probe, plane))
            {
                _probe = null;
                _probeMeasured = null;
            }
            Children.Remove(plane.Surface);
        }

        internal void SetPlanes(List<Plane> planes)
        {
            // Moving a depth slider fractionally leaves all native children
            // attached. Retained but inactive content stays collapsed in
            // Children, outside this list of measured and arranged planes.
            for (int i = 0; i < planes.Count; i++)
            {
                var surface = planes[i].Surface;
                if (!Children.Contains(surface)) Children.Add(surface);
                if (Canvas.GetZIndex(surface) != i) Canvas.SetZIndex(surface, i);
            }
            bool membershipChanged = !_ordered.SequenceEqual(planes);
            _ordered.Clear();
            _ordered.AddRange(planes);
            if (membershipChanged) InvalidateMeasure();
            InvalidateArrange();
        }

        protected override Size MeasureOverride(Size available)
        {
            if (_ordered.Count == 0) return new Size(0, 0);
            if (_probe != null && !_firstDesired.HasValue)
            {
                _probe.Surface.Measure(available);
                _firstDesired = _probe.Surface.DesiredSize;
                var notify = _probeMeasured;
                _probeMeasured = null;
                notify?.Invoke();
            }

            var foreground = _ordered[^1];
            foreground.Surface.Measure(available);
            if (foreground.First) _firstDesired = foreground.Surface.DesiredSize;
            var desired = _firstDesired ?? foreground.Surface.DesiredSize;
            desired = new Size(Math.Min(desired.Width, available.Width),
                Math.Min(desired.Height, available.Height));
            var constraint = new Size(
                double.IsFinite(available.Width) ? available.Width : desired.Width,
                double.IsFinite(available.Height) ? available.Height : desired.Height);
            for (int i = 0; i < _ordered.Count - 1; i++)
                _ordered[i].Surface.Measure(constraint);
            return desired;
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            _probe?.Surface.Arrange(new Rect(0, 0, 0, 0));
            foreach (var plane in _ordered)
            {
                plane.Surface.Arrange(new Rect(plane.X, plane.Y, finalSize.Width, finalSize.Height));
                plane.Clip(finalSize);
            }
            return finalSize;
        }
    }

    private sealed partial class Plane : IDisposable
    {
        internal FrameworkElement Native { get; }
        internal Border Surface { get; }
        internal bool HasContent { get; }
        internal List<Action>? Cleanups { get; }
        internal bool First;
        internal double X, Y;

        internal Plane(FrameworkElement native, bool content, List<Action>? cleanups = null)
        {
            Native = native;
            HasContent = content;
            Cleanups = cleanups;
            Surface = new Border { Child = native };
        }

        internal void SetInteraction(bool foreground, bool shadow)
        {
            Surface.IsHitTestVisible = foreground;
            if (shadow == (Surface.Shadow != null)) return;
            Surface.Shadow = shadow ? new ThemeShadow() : null;
            Surface.Translation = shadow ? new Vector3(0, 0, 16) : Vector3.Zero;
        }

        public void Dispose()
        {
            ReleaseClip();
            Surface.Child = null;
        }
    }
}
