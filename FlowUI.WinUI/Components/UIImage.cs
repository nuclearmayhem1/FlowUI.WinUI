using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using System;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using FlowElement = FlowUI.WinUI.Core.UIElement;
using ImageStretch = Microsoft.UI.Xaml.Media.Stretch;

namespace FlowUI.WinUI.Components;

public class UIImage : Component<UIImage, Image>
{
    /// <summary>
    /// Native image source. The component presents but does not own or dispose
    /// the source, and null clears the image.
    /// </summary>
    public UIProperty<ImageSource?> Source { get; }

    public UIProperty<ImageStretch> Stretch { get; }

    /// <summary>
    /// Displays a dismissible image-anchored error, or a small error icon
    /// if the presentation has no suitable FlowUI window.
    /// </summary>
    public UIProperty<bool> ShowError { get; }

    private const string ErrorLayerKey = "UIImage.Error";

    private UILayer? ErrorLayer =>
        ExistingLayers?.FirstOrDefault(layer => layer.PresentationKey == ErrorLayerKey);

    /// <summary>Forwarded when a native presentation reports ImageOpened.</summary>
    public Action? OnOpened { get; set; }

    /// <summary>Forwarded when a native presentation reports ImageFailed.</summary>
    public Action<string>? OnFailed { get; set; }

    public UIImage(
        ImageSource? source = null,
        ImageStretch stretch = ImageStretch.Uniform,
        string? name = null) : base(name)
    {
        Source = Property<ImageSource?>(nameof(Source), source);
        Stretch = Property(nameof(Stretch), stretch,
            validate: value => Enum.IsDefined(value));
        ShowError = Property(nameof(ShowError), true);
    }

    /// <summary>
    /// Reads the current decoded bitmap dimensions in pixels, when available.
    /// This is a snapshot, not a reactive property or the arranged UI bounds.
    /// Read after OnOpened for sources that are decoded asynchronously.
    /// Returns null for unavailable or unsupported pixel dimensions.
    /// </summary>
    public Size? GetDecodedPixelSize()
    {
        var source = Source.Value;

        var (width, height) = source switch
        {
            RenderTargetBitmap render => (render.PixelWidth, render.PixelHeight),
            BitmapSource bitmap => (bitmap.PixelWidth, bitmap.PixelHeight),
            _ => (0, 0)
        };

        return width > 0 && height > 0
            ? new Size(width, height)
            : null;
    }

    protected override void Configure(ComponentContext<Image> context)
    {
        var native = context.Native;
        var dispatcher = native.DispatcherQueue;
        bool alive = true;
        int revision = 0;
        WriteableBitmap? errorIcon = null;
        ImageSource? replacedSource = null;
        ImageStretch replacedStretch = native.Stretch;

        void RemoveError(UILayer layer)
        {
            if (ReferenceEquals(layer.Owner, this))
                Layers.Remove(layer);
        }

        void ClearError()
        {
            ++revision; // Cancel a queued failure from an earlier source.
            if (ErrorLayer is { } layer)
                dispatcher.TryEnqueue(() => RemoveError(layer));
        }

        void RestoreStretch()
        {
            if (errorIcon == null) return;
            errorIcon = null;
            replacedSource = null;
            native.Stretch = replacedStretch;
        }

        void PresentError(string message)
        {
            var source = native.Source;
            int ticket = ++revision;
            // Loading callbacks can occur during component construction or
            // reconciliation. Perform structural layer changes on the UI queue.
            dispatcher.TryEnqueue(() =>
            {
                if (!alive || ticket != revision || !ShowError.Value ||
                    !Equals(native.Source, source))
                    return;

                if (ErrorLayer is { } previous)
                    RemoveError(previous);

                if (Window is { IsOpen: true } window &&
                    window.NativeWindow?.Content?.XamlRoot is { } root &&
                    native.IsLoaded &&
                    ReferenceEquals(FindLoadedNative(root), native) &&
                    window.Root?.FindLoadedNative(root) != null)
                {
                    var layer = new UILayer(new ImageFailure(message))
                    {
                        PresentationKey = ErrorLayerKey,
                        Anchor = this,
                        LayoutBounds = ErrorBounds(native, root.Size),
                        ZIndex = UILayer.MaximumZIndex
                    };

                    try
                    {
                        Layers.Add(layer);
                        return;
                    }
                    catch (LogicalContractException)
                    {
                        // E.g. simultaneous presentations cannot own a
                        // window layer. Fall back to the local icon.
                    }
                }

                // Keep the original logical source and native Image identity.
                // The placeholder's own opening is not an application event.
                replacedSource = source;
                replacedStretch = native.Stretch;
                errorIcon = CreateErrorIcon();
                native.Stretch = ImageStretch.None;
                native.Source = errorIcon;
            });
        }

        // Register before assigning Source: a cached or immediately available
        // native source may already be ready during its initial assignment.
        RoutedEventHandler opened = (_, _) =>
        {
            if (errorIcon != null && Equals(native.Source, errorIcon)) return;
            ClearError();
            OnOpened?.Invoke();
        };
        ExceptionRoutedEventHandler failed = (_, args) =>
        {
            if (errorIcon != null && Equals(native.Source, errorIcon)) return;
            if (ShowError.Value) PresentError(args.ErrorMessage);
            OnFailed?.Invoke(args.ErrorMessage);
        };

        context.Subscribe(
            () => native.ImageOpened += opened,
            () => native.ImageOpened -= opened);

        context.Subscribe(
            () => native.ImageFailed += failed,
            () => native.ImageFailed -= failed);

        context.OnCleanup(() =>
        {
            alive = false;
            if (ErrorLayer is { } layer)
                dispatcher.TryEnqueue(() => RemoveError(layer));
        });

        context.Bind(Stretch, (n, value) =>
        {
            if (errorIcon == null) n.Stretch = value;
            else replacedStretch = value;
        });
        context.Bind(ShowError, (n, value) =>
        {
            if (value) return;
            ClearError();
            if (errorIcon == null) return;
            var source = replacedSource;
            RestoreStretch();
            n.Source = source;
        });
        context.Bind(Source, (n, value) =>
        {
            ClearError();
            RestoreStretch();
            n.Source = value;
        });
    }

    // A fixed, small inward displacement from the image's center. The
    // error's surface is independent of the image's natural size, including
    // a zero-sized failed image. Clamp it to the visible window.
    private const double ErrorOffset = 32;
    private const double ErrorWidth = 480;
    private const double ErrorHeight = 160;

    private static Rect NativeRectangle(FrameworkElement native)
        => native.TransformToVisual(null).TransformBounds(
            new Rect(0, 0, native.RenderSize.Width, native.RenderSize.Height));

    private static BoundsConfiguration ErrorBounds(FrameworkElement native, Size window)
        => ErrorBounds(NativeRectangle(native), window);

    private static BoundsConfiguration ErrorBounds(Rect image, Size window)
    {
        double x = image.X + image.Width / 2;
        double y = image.Y + image.Height / 2;
        double dx = window.Width / 2 - x;
        double dy = window.Height / 2 - y;
        double length = Math.Sqrt(dx * dx + dy * dy);

        double width = Math.Min(ErrorWidth, window.Width);
        double height = Math.Min(ErrorHeight, window.Height);

        // Do not overshoot the center if the image is already near it.
        double scale = length > 0 ? Math.Min(1, ErrorOffset / length) : 0;
        double centerX = Math.Clamp(x + dx * scale, width / 2, window.Width - width / 2);
        double centerY = Math.Clamp(y + dy * scale, height / 2, window.Height - height / 2);

        return BoundsConfiguration.Center
            .Extend(BoundsDirection.Horizontal, BoundsExtent.Pixels(width / 2))
            .Extend(BoundsDirection.Vertical, BoundsExtent.Pixels(height / 2))
            .Move(new Anchor(centerX - x, centerY - y), BoundsExtent.Pixels(1));
    }

    // An asset-free 24 x 24 BGRA error glyph, centered at its natural size.
    private static WriteableBitmap CreateErrorIcon()
    {
        const int size = 24;
        var bitmap = new WriteableBitmap(size, size);
        var pixels = new byte[size * size * 4];
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                double dx = x - 11.5, dy = y - 11.5;
                if (dx * dx + dy * dy > 100) continue;
                bool mark = x >= 10 && x <= 13 &&
                    (y >= 5 && y <= 12 || y >= 15 && y <= 17);
                int index = (y * size + x) * 4;
                pixels[index] = mark ? (byte)255 : (byte)38;     // B
                pixels[index + 1] = mark ? (byte)255 : (byte)42; // G
                pixels[index + 2] = mark ? (byte)255 : (byte)200;// R
                pixels[index + 3] = 255;                       // A
            }
        using (var stream = bitmap.PixelBuffer.AsStream())
            stream.Write(pixels, 0, pixels.Length);
        bitmap.Invalidate();
        return bitmap;
    }

    private sealed class ImageFailure : UIError
    {
        internal ImageFailure(string message) : base("Image failed", message)
            => IsClosable = true;

        protected override void Configure(ComponentContext<InfoBar> context)
        {
            base.Configure(context);
            context.Native.HorizontalAlignment = HorizontalAlignment.Center;
            context.Native.VerticalAlignment = VerticalAlignment.Center;
            context.Native.MaxWidth = ErrorWidth;
        }

        protected override void Connect(ComponentContext<InfoBar> context)
        {
            // Only the active error listens to layout changes. The layer
            // itself follows its anchor; recompute clamping if either the
            // anchor or the window moves or changes size.
            (Rect Image, Size Window)? previous = null;
            void UpdatePlacement(object? sender, object args)
            {
                if (LayerReservation is not { } layer ||
                    layer.Owner is not UIImage owner ||
                    context.Native.XamlRoot is not { } root ||
                    owner.FindLoadedNative(root) is not { } image)
                    return;

                var current = (Image: NativeRectangle(image), Window: root.Size);
                if (previous.HasValue && previous.Value.Equals(current)) return;
                previous = current;
                layer.LayoutBounds = ErrorBounds(current.Image, current.Window);
            }

            context.Subscribe(
                () => context.Native.LayoutUpdated += UpdatePlacement,
                () => context.Native.LayoutUpdated -= UpdatePlacement);

            TypedEventHandler<InfoBar, InfoBarClosedEventArgs> closed = (_, _) =>
            {
                if (LayerReservation is not { } layer || layer.Owner is not UIImage owner)
                    return;
                context.Native.DispatcherQueue.TryEnqueue(() =>
                {
                    if (ReferenceEquals(layer.Owner, owner))
                        owner.Layers.Remove(layer);
                });
            };
            context.Subscribe(
                () => context.Native.Closed += closed,
                () => context.Native.Closed -= closed);
        }

        protected override FlowElement CreateClone() => new ImageFailure(Message);
    }

    // ImageSource is a native resource, not an owned logical child. A clone
    // intentionally shares it while retaining independent reactive properties.
    protected override FlowElement CreateClone()
        => new UIImage(Source.Value, Stretch.Value)
        {
            ShowError = { Value = ShowError.Value },
            OnOpened = OnOpened,
            OnFailed = OnFailed
        };
}
