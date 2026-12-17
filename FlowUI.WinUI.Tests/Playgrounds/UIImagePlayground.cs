using System;
using System.Linq;
using System.Threading.Tasks;
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Rendering;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Graphics;
using Windows.Storage.Streams;
using Colors = Microsoft.UI.Colors;

namespace FlowUI.WinUI.Tests;

public static class UIImagePlayground
{
    private static Window? _standaloneWindow;
    private static UIWindow? _galleryWindow;

    public static async void Open()
    {
        var landscape = new BitmapImage();
        var portrait = new BitmapImage();
        var image = new UIImage();
        var viewportWidth = new UIState<double>(440);
        var ready = new UIState<bool>(false);
        var status = new UIText("Decoding embedded test patterns...");
        var mode = new UIText("Stretch: Uniform");

        image.Native(n =>
        {
            n.Width = viewportWidth.Value;
            n.Height = 280;
            n.HorizontalAlignment = HorizontalAlignment.Left;
            n.VerticalAlignment = VerticalAlignment.Top;
        });

        image.OnOpened = () =>
        {
            var size = image.GetDecodedPixelSize();
            status.Text.Value = size is { } pixels
                ? $"Opened: {pixels.Width:F0} × {pixels.Height:F0} pixels"
                : "Opened";
        };

        image.OnFailed = error => status.Text.Value =
            $"Image failed ({(image.ShowError.Value ? "popout enabled" : "display disabled")}): {error}";

        void Select(ImageSource? source)
        {
            status.Text.Value = source == null ? "Cleared" : "Opening image...";
            image.Source.Value = source;
            if (source != null && image.GetDecodedPixelSize() is { } pixels)
                status.Text.Value = $"Source: {pixels.Width:F0} × {pixels.Height:F0} pixels";
        }

        UIButton StretchButton(Stretch stretch)
            => new UIButton(stretch.ToString(), () =>
            {
                image.Stretch.Value = stretch;
                mode.Text.Value = $"Stretch: {stretch}";
            });

        var thumbnails = new UIStack(UIOrientation.Horizontal)
        {
            (object)landscape,
            (object)portrait
        }.Native(n => n.Spacing = 12);

        // Both thumbnails were created implicitly from BitmapImage sources.
        foreach (var child in thumbnails.Children)
        {
            if (child is UIImage thumbnail)
                thumbnail.Native(n =>
                {
                    n.Width = 120;
                    n.Height = 80;
                    n.Stretch = Stretch.Uniform;
                });
        }

        var controls = new UIStack
        {
            new UIText("Source").Native(n => n.FontSize = 20),
            new UIButton("Landscape", () => Select(landscape))
                .Native(n => n.IsEnabled = ready.Value),
            new UIButton("Portrait", () => Select(portrait))
                .Native(n => n.IsEnabled = ready.Value),
            new UIButton("Clear", () => Select(null)),
            new UIText("Error presentation").Native(n => n.FontSize = 16),
            new UIButton("Fail: popout", () =>
            {
                image.ShowError.Value = true;
                Fail(Select);
            }),
            new UIButton("Fail: hidden", () =>
            {
                image.ShowError.Value = false;
                Fail(Select);
            }),
            new UIButton("Disable error display", () => image.ShowError.Value = false),
            new UIButton("Standalone fallback", () => OpenStandalone(landscape, portrait))
                .Native(n => n.IsEnabled = ready.Value),
            new UIButton("5×5 image array", () => OpenGallery(landscape, portrait))
                .Native(n => n.IsEnabled = ready.Value),

            new UIText("Stretch"),
            StretchButton(Stretch.Uniform),
            StretchButton(Stretch.UniformToFill),
            StretchButton(Stretch.Fill),
            StretchButton(Stretch.None),

            new UIText("Viewport width"),
            new UISlider(440, 160, 540, value => viewportWidth.Value = value)
                .Native(n => n.StepFrequency = 10)
        }.Native(n => { n.Width = 190; n.Spacing = 7; });

        var viewer = new UIStack
        {
            mode.Native(n => n.FontSize = 20),
            new UIStack { image }.Native(n =>
            {
                n.Background = new SolidColorBrush(Colors.DarkSlateGray);
                n.HorizontalAlignment = HorizontalAlignment.Left;
                n.Padding = new Thickness(2);
            }),
            status.Native(n =>
            {
                n.MaxWidth = 545;
                n.TextWrapping = TextWrapping.Wrap;
            }),
            new UIText("Implicit image sources"),
            thumbnails
        }.Native(n => n.Spacing = 10);

        var window = new UIWindow
        {
            Root = new UIStack(UIOrientation.Horizontal)
            {
                controls,
                viewer
            }.Native(n => { n.Padding = new Thickness(24); n.Spacing = 25; })
        };

        window.Open();

        if (window.NativeWindow is { } native)
        {
            native.Title = "UIImage playground";
            native.AppWindow.Resize(new SizeInt32(1150, 930));
        }

        try
        {
            await Decode(landscape, LandscapePng);
            await Decode(portrait, PortraitPng);
            if (!window.IsOpen) return;
            ready.Value = true;
            Select(landscape);
        }
        catch (Exception error)
        {
            if (window.IsOpen)
                status.Text.Value = $"Could not decode test patterns: {error.Message}";
        }
    }

    private static void Fail(Action<ImageSource?> select)
    {
        // Assign before requesting a unique missing file, so repeat attempts
        // exercise native ImageFailed rather than a cached previous failure.
        var missing = new BitmapImage();
        select(missing);
        missing.UriSource = new Uri($"ms-appx:///__FlowUI_UIImagePlayground_missing_{Guid.NewGuid():N}.png");
    }

    private static async void OpenGallery(BitmapImage landscape, BitmapImage portrait)
    {
        if (_galleryWindow is { IsOpen: true } existing)
        {
            existing.NativeWindow?.Activate();
            return;
        }

        // Materialize an ordinary two-dimensional array through the implicit
        // composition pipeline: no UIImage or UIGrid is explicitly constructed.
        var sources = new ImageSource[5, 5];
        ImageSource Valid(int row, int column)
            => (row + column) % 2 == 0 ? landscape : portrait;

        for (int row = 0; row < 5; row++)
            for (int column = 0; column < 5; column++)
                sources[row, column] = Valid(row, column);

        var failures = new (int Row, int Column)[]
        {
            (0, 0), (1, 3), (3, 1), (4, 4)
        };

        // Seed real BitmapImage sources at the cells that will fail. Set
        // their invalid URIs only once their native Images are loaded.
        foreach (var (row, column) in failures)
            sources[row, column] = new BitmapImage();

        var host = new UIStack();
        var composition = host.Add(sources);
        var grid = composition.OwnedRoots.OfType<UIGrid>().Single();

        grid.Native(n =>
        {
            n.Width = 600;
            n.Height = 440;
            n.RowSpacing = 4;
            n.ColumnSpacing = 4;
            n.Background = new SolidColorBrush(Colors.DarkSlateGray);
            n.HorizontalAlignment = HorizontalAlignment.Left;
        });

        UIImage Cell(int row, int column) => (UIImage)grid[row, column];
        for (int row = 0; row < 5; row++)
            for (int column = 0; column < 5; column++)
                Cell(row, column).Native(n =>
                {
                    n.Stretch = Stretch.Uniform;
                    n.HorizontalAlignment = HorizontalAlignment.Stretch;
                    n.VerticalAlignment = VerticalAlignment.Stretch;
                });

        var status = new UIText("Four intentionally invalid image sources.");
        void Recover()
        {
            // Update just the affected members of the existing implicit grid.
            foreach (var (row, column) in failures)
                Cell(row, column).Source.Value = Valid(row, column);
            status.Text.Value = "All 25 sources are valid.";
        }

        void FailAgain()
        {
            foreach (var (row, column) in failures)
            {
                var cell = Cell(row, column);
                Fail(source => cell.Source.Value = source);
            }
            status.Text.Value = "Four failures requested.";
        }

        var window = new UIWindow
        {
            Root = new UIStack
            {
                new UIText("Implicit ImageSource[5,5]").Native(n => n.FontSize = 20),
                new UIStack(UIOrientation.Horizontal)
                {
                    new UIButton("Recover all", Recover),
                    new UIButton("Fail four", FailAgain)
                }.Native(n => n.Spacing = 8),
                status.Native(n => n.HorizontalAlignment = HorizontalAlignment.Left),
                host
            }.Native(n =>
            {
                n.Padding = new Thickness(20);
                n.Spacing = 10;
                n.HorizontalAlignment = HorizontalAlignment.Left;
            })
        };

        _galleryWindow = window;
        window.Open();

        if (window.NativeWindow is { } native)
        {
            native.Title = "UIImage implicit 5×5 array";
            native.AppWindow.Resize(new SizeInt32(1100, 850));
        }

        // Wait for the real mounted presentations before requesting failure,
        // so this exercises window-owned error layers even on initial load.
        bool Ready() => window.NativeWindow?.Content?.XamlRoot is { } root &&
            failures.All(position =>
                Cell(position.Row, position.Column).FindLoadedNative(root) != null);
        for (int attempt = 0; attempt < 80 && window.IsOpen && !Ready(); attempt++)
            await Task.Delay(25);

        if (!window.IsOpen || !Ready()) return;

        foreach (var (row, column) in failures)
            if (Cell(row, column).Source.Value is BitmapImage missing &&
                ReferenceEquals(missing, sources[row, column]))
                missing.UriSource = new Uri(
                    $"ms-appx:///__FlowUI_UIImageGallery_missing_{Guid.NewGuid():N}.png");
    }

    private static void OpenStandalone(BitmapImage landscape, BitmapImage portrait)
    {
        if (_standaloneWindow is { } existing)
        {
            existing.Activate();
            return;
        }

        var image = new UIImage(landscape).Native(n =>
        {
            n.Width = 300;
            n.Height = 220;
        });
        var status = new UIText("Valid landscape source");

        image.OnOpened = () =>
        {
            var size = image.GetDecodedPixelSize();
            status.Text.Value = size is { } pixels
                ? $"Opened: {pixels.Width:F0} × {pixels.Height:F0} pixels"
                : "Opened";
        };
        image.OnFailed = error => status.Text.Value =
            $"Image failed ({(image.ShowError.Value ? "icon enabled" : "display disabled")}): {error}";

        void Select(ImageSource? source)
        {
            status.Text.Value = source == null ? "Cleared" : "Opening image...";
            image.Source.Value = source;
            if (source != null && image.GetDecodedPixelSize() is { } pixels)
                status.Text.Value = $"Source: {pixels.Width:F0} × {pixels.Height:F0} pixels";
        }

        var root = new UIStack
        {
            new UIText("Standalone image (no FlowUI UIWindow)").Native(n =>
            {
                n.FontSize = 18;
                n.TextWrapping = TextWrapping.Wrap;
            }),
            new UIStack(UIOrientation.Horizontal)
            {
                new UIButton("Landscape", () => Select(landscape)),
                new UIButton("Portrait", () => Select(portrait)),
                new UIButton("Clear", () => Select(null))
            }.Native(n => n.Spacing = 8),
            new UIStack(UIOrientation.Horizontal)
            {
                new UIButton("Fail: icon", () =>
                {
                    image.ShowError.Value = true;
                    Fail(Select);
                }),
                new UIButton("Fail: hidden", () =>
                {
                    image.ShowError.Value = false;
                    Fail(Select);
                }),
                new UIButton("Disable display", () => image.ShowError.Value = false)
            }.Native(n => n.Spacing = 8),
            new UIStack { image }.Native(n =>
            {
                n.Background = new SolidColorBrush(Colors.DarkSlateGray);
                n.HorizontalAlignment = HorizontalAlignment.Left;
                n.Padding = new Thickness(2);
            }),
            status.Native(n =>
            {
                n.MaxWidth = 420;
                n.TextWrapping = TextWrapping.Wrap;
            })
        }.Native(n =>
        {
            n.Padding = new Thickness(16);
            n.Spacing = 10;
        });

        // Present real FlowUI components with no logical UIWindow. This uses
        // the genuine fallback path rather than simulating the error symbol.
        var window = new Window();
        var host = WinUIRenderer.Mount(root);
        window.Content = host;
        window.Title = "UIImage standalone error fallback";
        window.AppWindow.Resize(new SizeInt32(720, 680));
        window.Closed += (_, _) =>
        {
            _standaloneWindow = null;
            WinUIRenderer.Unmount(host);
        };
        _standaloneWindow = window;
        window.Activate();
    }

    private static async Task Decode(BitmapImage bitmap, string data)
    {
        using var stream = new InMemoryRandomAccessStream();
        using (var writer = new DataWriter(stream))
        {
            writer.WriteBytes(Convert.FromBase64String(data));
            await writer.StoreAsync();
            await writer.FlushAsync();
            writer.DetachStream();
        }

        stream.Seek(0);
        await bitmap.SetSourceAsync(stream);
    }

    private const string LandscapePng =
        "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" +
        "2rNb5+Onzp44fbZnty6iaM2zwaXLV8ePGpHzj1T5iXiyc0Dd5jXCWg0fPbFNy2Y7N/xo0NCSJKqKQqni1tjlDtHRrlPPWuFtxnw6" +
        "bezI99554zV7TobksJsM3M6NP1UPDOjR943A+s279n5dVdVt637w9dY7/18Ue24RT3YOqNc8oG6zbn0GRLZs9s3sqTnZlrtPrFlA" +
        "3WYhYa1DwlrPifmueZAGl0FZgJpYZcXh344e2Hdw5eL5Ya2jsmw0TTN5Nsi0JG5Zs2TZyrV6ve7F7l06vdjPaA4ghDhEW7uWYSsX" +
        "z395wNAfFs3r9OKrp/+6TlG0c2FY6yhLpvhEq3D3PTvEHNmRfXjnhr0Hfnvv48mCxhDRKHT9j9+2iup+MymT5QRrVurbA/o8F9U+" +
        "+uWBFE0vj5ldPTCgQ7c+Wp03y/GyLFmzUndvWpWwZ/+k6V/rDN7Fnpvr0HZb5vOd2s+fMbl6gxYMZ2jXspH7WlfBHVTMeoCgJtbD" +
        "aCvevNGaL3StLIk1gwMb1qsTGxev02g+HTMypEZgcpqNYf9tc/LMuZ9iN0z+ZGSX3q9r9eYijsXxWkkSl62MHTZkwLv/N46i6IuX" +
        "r0iSPGTAq2MmT7flZFAU/dU3i+cuXMpyGi+D8FxU+7feG8ULRpYTCCEMw3G8dvjoib4+3qoql+Tc/kUlFEURQlSVEKK6Fmek3SKE" +
        "+IWGE0KaPR7+WTMLRZW0n1ETqxhQE+uRI9qtfXv1iI2Lz862Jqek/rp3f+8e0aI9b6Y6ecac8LAG0c89bc/JLHqHDMNdvHzFoNeb" +
        "vUw0wyQmWwa+88FzUe0v/rFn5bdz3uzXu4q/H8sJnKBtUK8ORVGnz51nuX+FFDTGk+eu7tr/p1bvXcJzy0i7ZUm5Xj3A+503+m+M" +
        "/0WSFdeI7OjuLc7R742zv984+/vlK9csNhl/9LIAs9CPBNUh5rzUM9rHbO767NOEEJ1WWyskePqcmDyRNvlO+rz/LRk/aviW7QnF" +
        "7lTgeUKIJEmEJXqj7/Zdhza3fS6iSdhT7SL79uox5oN3h34wZvP23c6ASeUNiCohhFCEEFKSczu6e4vzl9RUy/rN26bMnKvVmVVV" +
        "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";

    private const string PortraitPng =
        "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";
}
