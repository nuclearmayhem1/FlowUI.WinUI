using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Hosting;
using Microsoft.UI.Xaml.Media;
using System;
using System.Numerics;
using Windows.Foundation;
using FlowElement = FlowUI.WinUI.Core.UIElement;

namespace FlowUI.WinUI.Rendering;

internal static class NativeBoundsController
{
    public static void Attach(
        FlowElement element,
        FrameworkElement native,
        object presentationScope)
    {
        var controller = NativeCoreController.Attach(native);
        OffsetBinding? offset = null;
        OverflowBinding? overflow = null;
        SpatialMeasurement? measurement = null;
        bool registered = false;

        // Register restoration immediately, including transactional rollback.
        // Remove only this presentation; other root mounts remain independent.
        WinUIRenderer.RegisterNativeCleanup(native, () =>
        {
            try
            {
                if (registered)
                    element.UnregisterNativeRepresentation(native, presentationScope);
            }
            finally
            {
                try { ClearDisplacement(); }
                finally
                {
                    try { ClearOverflow(); }
                    finally { controller.Dispose(); }
                }
            }
        });

        void ClearDisplacement()
        {
            if (offset == null) return;
            offset.Dispose();
            offset = null;
        }

        void ClearOverflow()
        {
            if (overflow == null) return;
            overflow.Dispose();
            overflow = null;
        }

        void UpdateOverflow()
        {
            switch (element.LayoutBounds.Overflow)
            {
                case BoundsOverflow.Auto:
                case BoundsOverflow.Show:
                    ClearOverflow();
                    break;

                case BoundsOverflow.Hide:
                    (overflow ??= new OverflowBinding(native)).Update();
                    break;

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(element.LayoutBounds),
                        "Unknown bounds overflow policy.");
            }
        }

        void ApplyDisplacement(Point point)
        {
            var displacement = new Vector3((float)point.X, (float)point.Y, 0);
            if (!float.IsFinite(displacement.X) || !float.IsFinite(displacement.Y))
                throw new InvalidOperationException("Resolved displacement exceeds native coordinate range.");

            if (displacement == Vector3.Zero)
            {
                ClearDisplacement();
                return;
            }

            (offset ??= new OffsetBinding(native)).SetDisplacement(displacement);
        }

        controller.Measure = (available, original) =>
        {
            var declaration = element.LayoutBounds;

            if (declaration.IsGeometryAuto)
            {
                measurement = null;
                ClearDisplacement();
                return element.MeasureNaturalBounds(available, original, presentationScope);
            }

            var result = MeasureConfigured(element, declaration, available, original, presentationScope);

            measurement = result;

            // Displacement participates in presentation only. Contribution
            // is still the exact value produced by the existing resolver.
            // Resolve during Measure even if Arrange is not called again
            // because the desired size did not change.
            ApplyDisplacement(result.Displacement);
            return result.Contribution;
        };

        controller.Arrange = (final, original) =>
        {
            var declaration = element.LayoutBounds;

            if (declaration.IsGeometryAuto || measurement is not { } result)
            {
                var nativeArranged = original(final);
                UpdateOverflow();
                return nativeArranged;
            }

            var effective = new Size(
                declaration.ControlsWidth ? result.Bounds.Width : final.Width,
                declaration.ControlsHeight ? result.Bounds.Height : final.Height);

            var previous = controller.PresentationOverride;
            // Preserve native margins: the core rectangle includes them,
            // whereas ArrangeOverride receives the inner presentation size.
            var margin = native.Margin;
            controller.PresentationOverride = (
                declaration.ControlsWidth ? Math.Max(0, effective.Width - margin.Left - margin.Right) : (double?)null,
                declaration.ControlsHeight ? Math.Max(0, effective.Height - margin.Top - margin.Bottom) : (double?)null);
            Size arranged;
            try { arranged = original(effective); }
            finally { controller.PresentationOverride = previous; }

            UpdateOverflow();
            return arranged;
        };

        element.RegisterNativeRepresentation(native, presentationScope, () =>
        {
            // Returning to full auto immediately restores the native offset.
            // Other declarations resolve through the usual layout pass.
            if (element.LayoutBounds.IsGeometryAuto)
                ClearDisplacement();

            UpdateOverflow();
            native.InvalidateMeasure();
        });
        registered = true;
        UpdateOverflow();
    }

    // Keep the capturing measurement delegate outside the auto path.
    private static SpatialMeasurement MeasureConfigured(
        FlowElement element, BoundsDeclaration declaration,
        Size available, Func<Size, Size> original, object presentationScope)
        => SpatialLayout.Measure(declaration, available,
            constraints => element.MeasureNaturalBounds(constraints, original, presentationScope));

    // Hide owns the native rectangular clip only while selected. The clip
    // is local to the arranged element, not the parent's allocation, and
    // therefore follows displacement without changing it or measurement.
    private sealed class OverflowBinding : IDisposable
    {
        private static readonly DependencyProperty ClipProperty =
            Microsoft.UI.Xaml.UIElement.ClipProperty;

        private readonly FrameworkElement _native;
        private readonly RectangleGeometry _clip = new();
        private RectangleGeometry? _previousClip;
        private bool _hadLocalClip;
        private bool _applying;
        private bool _disposed;
        private long _propertyToken;

        internal OverflowBinding(FrameworkElement native)
        {
            _native = native;
            CaptureNativeClip();
            _propertyToken = native.RegisterPropertyChangedCallback(ClipProperty, OnClipChanged);
            native.SizeChanged += OnSizeChanged;
            try { Update(); }
            catch
            {
                Dispose();
                throw;
            }
        }

        private void CaptureNativeClip()
        {
            // Replacing a data binding would destroy its source expression,
            // so refuse this conflicting ownership rather than silently do so.
            if (_native.GetBindingExpression(ClipProperty) != null)
                throw new NotSupportedException("BoundsOverflow.Hide cannot replace a native Clip binding.");

            _previousClip = _native.Clip;
            _hadLocalClip = !Equals(_native.ReadLocalValue(ClipProperty), DependencyProperty.UnsetValue);
        }

        internal void Update()
        {
            if (_disposed) return;

            var size = _native.RenderSize;
            var rect = new Rect(0, 0, size.Width, size.Height);
            if (!_clip.Rect.Equals(rect))
                _clip.Rect = rect;

            if (ReferenceEquals(_native.Clip, _clip))
                return;

            _applying = true;
            try { _native.Clip = _clip; }
            finally { _applying = false; }
        }

        private void OnSizeChanged(object sender, SizeChangedEventArgs args)
            => Update();

        private void OnClipChanged(DependencyObject sender, DependencyProperty property)
        {
            if (_disposed || _applying || ReferenceEquals(_native.Clip, _clip))
                return;

            // Native assignments during Hide become the value restored on Show.
            CaptureNativeClip();
            Update();
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _native.SizeChanged -= OnSizeChanged;
            _native.UnregisterPropertyChangedCallback(ClipProperty, _propertyToken);

            // Do not overwrite a value installed independently after a failed
            // ownership transition.
            if (!ReferenceEquals(_native.Clip, _clip))
                return;

            if (_hadLocalClip)
                _native.Clip = _previousClip;
            else
                _native.ClearValue(ClipProperty);
        }
    }

    // Allocated only after a nonzero displacement is encountered. Native
    // visual creation can be deferred until Loaded; unload removes the hook
    // while preserving the current declaration for a later reload.
    private sealed class OffsetBinding : IDisposable
    {
        private readonly FrameworkElement _native;
        private NativeOffsetController? _controller;
        private Vector3 _requested;
        private bool _listening;
        private bool _disposed;

        private bool _waitingForLoad;

        public OffsetBinding(FrameworkElement native) => _native = native;

        public void SetDisplacement(Vector3 displacement)
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(OffsetBinding));

            _requested = displacement;

            var wasLoaded = _native.IsLoaded;

            if (!_listening)
            {
                _native.Unloaded += OnUnloaded;
                _listening = true;

                if (!wasLoaded)
                    WaitForLoad();
            }

            if (_controller != null || wasLoaded)
                Apply();
        }

        private void WaitForLoad()
        {
            if (_waitingForLoad)
                return;

            _native.Loaded += OnLoaded;
            _waitingForLoad = true;
        }

        private void Apply()
        {
            if (_disposed || _requested == Vector3.Zero)
                return;

            if (_controller != null)
            {
                _controller.SetDisplacement(_requested);
                return;
            }

            var visual = ElementCompositionPreview.GetElementVisual(_native);
            _controller = NativeOffsetController.Attach(visual);

            try { _controller.SetDisplacement(_requested); }
            catch
            {
                Detach();
                throw;
            }
        }

        private void OnLoaded(object sender, RoutedEventArgs args)
        {
            StopWaitingForLoad();
            Apply();
        }

        private void OnUnloaded(object sender, RoutedEventArgs args)
        {
            Detach();
            WaitForLoad();
        }

        private void Detach()
        {
            var controller = _controller;
            if (controller == null) return;

            try { controller.Dispose(); }
            finally
            {
                if (!controller.IsAttached)
                    _controller = null;
            }
        }

        private void StopWaitingForLoad()
        {
            if (!_waitingForLoad)
                return;

            _native.Loaded -= OnLoaded;
            _waitingForLoad = false;
        }

        private void StopListening()
        {
            StopWaitingForLoad();

            if (!_listening)
                return;

            _native.Unloaded -= OnUnloaded;
            _listening = false;
        }

        public void Dispose()
        {
            if (_disposed) return;
            _requested = Vector3.Zero;
            StopListening();
            try { Detach(); }
            finally { _disposed = _controller == null; }
        }
    }
}
