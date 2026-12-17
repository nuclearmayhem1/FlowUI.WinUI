using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Rendering;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Storage.Streams;

namespace FlowUI.WinUI.Tests;

public static class UIImageTest
{
    // A generated 16 x 12 opaque PNG. No packaged asset or network access.
    private const string Png =
        "iVBORw0KGgoAAAANSUhEUgAAABAAAAAMCAYAAABr5z2BAAAAJElEQVR4nGNQblr1Hx++RAAzjBpADQPcgArx4EsE8KgBVDAAAFsM5bBeUCizAAAAAElFTkSuQmCC";

    public static async Task<TestResult> RunAsync()
    {
        var result = new TestResult("UIImage");
        var watch = Stopwatch.StartNew();
        TestSection section = null!;

        void Check(bool ok, string label) => section.Assertions.Add(new(label, ok));

        async Task Group(string name, Func<Task> run)
        {
            section = new TestSection(name);
            result.Sections.Add(section);
            try { await run(); }
            catch (Exception error) { Check(false, "Unexpected exception: " + error); }
        }

        await Group("Logical and implicit composition", () =>
        {
            var empty = new UIImage();
            Check(empty.Source.Value == null && empty.Stretch.Value == Stretch.Uniform &&
                empty.GetDecodedPixelSize() == null && empty.ShowError.Value,
                "Default image is empty, uses uniform stretch and displays errors");

            var bitmap = new WriteableBitmap(16, 12);
            int opened = 0;
            var image = new UIImage(bitmap, Stretch.UniformToFill)
            {
                OnOpened = () => opened++,
                OnFailed = _ => { }
            };

            Check(ReferenceEquals(image.Source.Value, bitmap) &&
                image.Stretch.Value == Stretch.UniformToFill, "Constructor preserves the native source and stretch");
            Check(image.GetDecodedPixelSize() is { Width: 16, Height: 12 },
                "Decoded pixel size is independent of layout bounds");
            image.ShowError.Value = false;
            var clone = (UIImage)image.CloneCore();
            Check(ReferenceEquals(clone.Source.Value, bitmap) &&
                  clone.Stretch.Value == image.Stretch.Value &&
                  clone.OnOpened == image.OnOpened && clone.OnFailed == image.OnFailed &&
                  !clone.ShowError.Value,
                "Clone intentionally shares the source resource and copies configuration");
            clone.Source.Value = null;
            clone.Stretch.Value = Stretch.Fill;
            Check(image.Source.Value == bitmap && image.Stretch.Value == Stretch.UniformToFill &&
                  clone.GetDecodedPixelSize() == null && opened == 0,
                "Clone has independent reactive state; logical configuration emits no native events");

            var parent = new UIStack();
            var implicitImage = parent.Add((object)bitmap);
            Check(implicitImage is UIImage resolved && ReferenceEquals(resolved.Source.Value, bitmap),
                "Implicit solution accepts concrete native image-source subtypes");

            var sources = new ImageSource[,] { { bitmap, new WriteableBitmap(8, 6) } };
            var collection = parent.Add(sources);
            var grid = collection.OwnedRoots.OfType<UIGrid>().SingleOrDefault();
            Check(grid?[0, 0] is UIImage first && ReferenceEquals(first.Source.Value, sources[0, 0]) &&
                  grid[0, 1] is UIImage second && ReferenceEquals(second.Source.Value, sources[0, 1]),
                "Implicit image arrays resolve every member as a UIImage");

            return Task.CompletedTask;
        });

        await Group("Native presentation, loading and live updates", async () =>
        {
            int opened = 0;
            string? failure = null;

            var image = new UIImage()
            {
                OnOpened = () => opened++,
                OnFailed = message => failure = message
            }.Native(n =>
            {
                n.Width = 160;
                n.Height = 120;
                n.HorizontalAlignment = HorizontalAlignment.Left;
            });

            var window = new UIWindow { Root = new UIStack { image } };

            Image? Native() => window.NativeWindow?.Content?.XamlRoot is { } root
                ? image.FindLoadedNative(root) as Image : null;

            try
            {
                window.Open();
                Check(await Until(() => Native() != null), "Mount creates a native Image");
                var native = Native();
                if (native == null) return;

                Check(native.Source == null && native.Stretch == Stretch.Uniform,
                    "Initial native state matches logical state");

                var source = new BitmapImage();
                image.Source.Value = source;
                await Decode(source);

                Check(await Until(() => opened > 0 &&
                    image.GetDecodedPixelSize() is { Width: 16, Height: 12 }),
                    "Native image decoding reports opening and pixel dimensions");
                Check(failure == null && Equals(native.Source, source),
                    "Actual decoded source remains installed without a failure");
                Check(await Until(() => image.Bounds is { } bounds &&
                    Math.Abs(bounds.Width - 160) < 1.1 && Math.Abs(bounds.Height - 120) < 1.1),
                    "Decoded image participates in ordinary native and FlowUI bounds");

                image.Stretch.Value = Stretch.UniformToFill;
                Check(native.Stretch == Stretch.UniformToFill,
                    "Reactive stretch update reaches the native image");
                var next = new WriteableBitmap(8, 6);
                image.Source.Value = next;
                Check(Equals(native.Source, next) && ReferenceEquals(native, Native()) &&
                    image.GetDecodedPixelSize() is { Width: 8, Height: 6 },
                    "Changing source preserves the mounted native image");

                image.Source.Value = null;
                Check(native.Source == null && image.GetDecodedPixelSize() == null,
                    "Clearing source removes the image without replacing its presentation");

                var missing = new BitmapImage();
                image.Source.Value = missing;
                missing.UriSource = new Uri("ms-appx:///__FlowUI_UIImageTest_missing_52bd8c.png");
                Check(await Until(() => !string.IsNullOrEmpty(failure)),
                    "Native image retrieval failure is forwarded");

                InfoBar? Error() => window.NativeWindow?.Content?.XamlRoot is { } root
                    ? image.Layers.SingleOrDefault()?.Content.FindLoadedNative(root) as InfoBar
                    : null;

                Check(await Until(() => Error() is
                    { IsOpen: true, IsClosable: true, Severity: InfoBarSeverity.Error }),
                    "Failure creates a dismissible error layer");
                Check(ReferenceEquals(image.Layers.SingleOrDefault()?.Anchor, image) &&
                    await Until(() =>
                    {
                        if (Error() is not { } bar || bar.XamlRoot is not { } root ||
                            bar.ActualWidth <= 0 || bar.ActualHeight <= 0)
                            return false;
                        var bounds = bar.TransformToVisual(null).TransformBounds(
                            new Windows.Foundation.Rect(0, 0, bar.ActualWidth, bar.ActualHeight));
                        const double tolerance = 2;
                        return bounds.Left >= -tolerance && bounds.Top >= -tolerance &&
                            bounds.Right <= root.Size.Width + tolerance &&
                            bounds.Bottom <= root.Size.Height + tolerance;
                    }),
                    "The image-anchored error remains inside the window");

                if (Error() is { } error) error.IsOpen = false;
                Check(await Until(() => image.Layers.Count == 0),
                    "Closing the error removes its layer");

                image.ShowError.Value = false;
                failure = null;
                var anotherMissing = new BitmapImage();
                image.Source.Value = anotherMissing;
                anotherMissing.UriSource = new Uri("ms-appx:///__FlowUI_UIImageTest_missing_disabled.png");
                Check(await Until(() => !string.IsNullOrEmpty(failure)) &&
                    image.Layers.Count == 0 && Equals(native.Source, anotherMissing),
                    "Disabling error display preserves the native failure callback");

                image.Source.Value = source;
                image.ShowError.Value = true;
                Check(Equals(native.Source, source) && ReferenceEquals(native, Native()),
                    "Source can be restored after failure without remounting");
            }
            finally { if (window.IsOpen) window.Close(); }

            Check(!image.IsMounted, "Unmount cleans up the image presentation");
        });

        await Group("Standalone error fallback", async () =>
        {
            string? failure = null;
            var image = new UIImage { OnFailed = message => failure = message };
            var host = WinUIRenderer.Mount(image);
            var window = new Window { Content = host };
            try
            {
                window.Activate();
                var native = (host as Border)?.Child as Image;
                Check(native != null && image.Window == null,
                    "Standalone image has no FlowUI window");
                if (native == null) return;

                var missing = new BitmapImage();
                image.Source.Value = missing;
                missing.UriSource = new Uri("ms-appx:///__FlowUI_UIImageTest_missing_standalone.png");
                Check(await Until(() => failure != null &&
                    native.Source is WriteableBitmap { PixelWidth: 24, PixelHeight: 24 } &&
                    native.Stretch == Stretch.None) &&
                    image.Layers.Count == 0 && ReferenceEquals(image.Source.Value, missing),
                    "Failure displays an asset-free error icon without changing the logical source");

                var good = new WriteableBitmap(8, 6);
                image.Source.Value = good;
                Check(Equals(native.Source, good) && native.Stretch == Stretch.Uniform,
                    "Replacing the failed source restores the ordinary image and stretch");
            }
            finally
            {
                window.Content = null;
                WinUIRenderer.Unmount(host);
                window.Close();
            }
        });

        result.Duration = watch.Elapsed;
        return result;
    }

    private static async Task Decode(BitmapImage bitmap)
    {
        using var stream = new InMemoryRandomAccessStream();
        using (var writer = new DataWriter(stream))
        {
            writer.WriteBytes(Convert.FromBase64String(Png));
            await writer.StoreAsync();
            await writer.FlushAsync();
            writer.DetachStream();
        }

        stream.Seek(0);
        await bitmap.SetSourceAsync(stream);
    }

    private static async Task<bool> Until(Func<bool> predicate)
    {
        for (int i = 0; i < 80; i++)
        {
            if (predicate()) return true;
            await Task.Delay(25);
        }
        return predicate();
    }
}
