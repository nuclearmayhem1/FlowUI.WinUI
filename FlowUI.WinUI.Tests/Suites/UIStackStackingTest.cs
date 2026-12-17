using System;
using System.Diagnostics;
using System.Threading.Tasks;
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;
using FlowElement = FlowUI.WinUI.Core.UIElement;

namespace FlowUI.WinUI.Tests;

public static class UIStackStackingTest
{
    public static async Task<TestResult> RunAsync()
    {
        var result = new TestResult("UIStack stacking");
        var watch = Stopwatch.StartNew();
        TestSection section = null!;

        void Check(bool ok, string label)
            => section.Assertions.Add(new(label, ok));

        async Task Group(string name, Func<Task> run)
        {
            section = new TestSection(name);
            result.Sections.Add(section);
            try { await run(); }
            catch (Exception error) { Check(false, "Unexpected exception: " + error); }
        }

        await Group("Logical contract", () =>
        {
            var ordinary = new UIStack();
            var horizontal = new UIStack(UIOrientation.Horizontal, "Ordinary");
            Check(ordinary.Expansion.Value == 1 && horizontal.Expansion.Value == 1,
                "Existing constructors retain ordinary expansion");
            var stack = new UIStack(.25, UIOrientation.Horizontal) { new UIText("Card") };
            Check(stack.Expansion.Value == .25 && stack.Orientation.Value == UIOrientation.Horizontal,
                "Constructor sets expansion and orientation");
            var clone = (UIStack)stack.CloneCore();
            Check(clone.Expansion.Value == .25 && clone.Orientation.Value == UIOrientation.Horizontal &&
                  !ReferenceEquals(clone.Children[0], stack.Children[0]), "Clone preserves expansion and independently owns children");
            stack.Expansion.Value = 2;
            Check(stack.Expansion.Value == 1, "Expansion clamps above one");
            stack.Expansion.Value = -1;
            Check(stack.Expansion.Value == 0, "Expansion clamps below zero");
            Check(Throws(() => stack.Expansion.Value = double.NaN) &&
                  Throws(() => stack.Expansion.Value = double.PositiveInfinity) &&
                  stack.Expansion.Value == 0, "Nonfinite expansion is rejected without mutation");
            return Task.CompletedTask;
        });

        await Group("Native geometry and live changes", async () =>
        {
            // Unequal sizes distinguish compressed contribution from scaling
            // the control and from compressing the last member as well.
            var a = Card(80, 40);
            var bVisible = new UIState<bool>(true);
            var b = Card(100, 60).Native(n =>
                n.Visibility = bVisible.Value ? Visibility.Visible : Visibility.Collapsed);
            var c = Card(120, 50);
            var stack = new UIStack(.25) { a, b, c };
            stack.Native(n =>
            {
                n.HorizontalAlignment = HorizontalAlignment.Left;
                n.VerticalAlignment = VerticalAlignment.Top;
                n.Spacing = 8;
                n.Padding = new Thickness(4);
                n.BorderThickness = new Thickness(2);
            });

            var following = Card(20, 20);
            var root = new UIStack { stack, following };
            var window = new UIWindow { Root = root };

            bool Vertical(double expansion)
                => stack.Bounds is { } s && a.Bounds is { } x && b.Bounds is { } y &&
                   c.Bounds is { } z && following.Bounds is { } f &&
                   Near(s.Height, 12 + 50 + expansion * (40 + 60 + 16)) &&
                   Near(s.Width, 132) &&
                   Near(x.Y - s.Y, 6) &&
                   Near(y.Y - x.Y, (40 + 8) * expansion) &&
                   Near(z.Y - y.Y, (60 + 8) * expansion) &&
                   Near(x.Height, 40) && Near(y.Height, 60) && Near(z.Height, 50) &&
                   Near(f.Y - s.Y, s.Height);

            bool Horizontal(double expansion)
                => stack.Bounds is { } s && a.Bounds is { } x && b.Bounds is { } y &&
                   c.Bounds is { } z && following.Bounds is { } f &&
                   Near(s.Width, 12 + 120 + expansion * (80 + 100 + 16)) &&
                   Near(s.Height, 72) &&
                   Near(x.X - s.X, 6) &&
                   Near(y.X - x.X, (80 + 8) * expansion) &&
                   Near(z.X - y.X, (100 + 8) * expansion) &&
                   Near(x.Width, 80) && Near(y.Width, 100) && Near(z.Width, 120) &&
                   Near(f.Y - s.Y, s.Height);

            FrameworkElement? Native(FlowElement e)
                => window.NativeWindow?.Content?.XamlRoot is { } r ? e.FindLoadedNative(r) : null;

            try
            {
                window.Open();
                Check(await Until(() => Vertical(.25)), "Vertical compression retains actual sizes, insets and compressed parent contribution");
                var aNative = Native(a);
                var bNative = Native(b);
                var cNative = Native(c);
                var stackNative = Native(stack);
                Check(stackNative is StackPanel && aNative != null && bNative != null && cNative != null,
                    "Native StackPanel contract and original member presentations retained");

                stack.Expansion.Value = 0;
                Check(await Until(() => Vertical(0)), "Zero expansion overlaps preceding members and retains final member");
                stack.Expansion.Value = 1;
                Check(await Until(() => Vertical(1)), "One restores ordinary native stack layout including spacing");
                stack.Orientation.Value = UIOrientation.Horizontal;
                stack.Expansion.Value = .5;
                Check(await Until(() => Horizontal(.5)), "Horizontal compression uses only horizontal extent");
                stack.Expansion.Value = 1;
                Check(await Until(() => Horizontal(1)), "Horizontal ordinary native layout restored");
                stack.Expansion.Value = 0;
                Check(await Until(() => Horizontal(0)), "Horizontal zero expansion overlaps all children");
                Check(ReferenceEquals(stackNative, Native(stack)) &&
                      ReferenceEquals(aNative, Native(a)) && ReferenceEquals(bNative, Native(b)) &&
                      ReferenceEquals(cNative, Native(c)), "Expansion and orientation changes never reconstruct native presentations");

                var relinquished = (BoundsDeclaration)BoundsConfiguration.Fill
                    .Relinquish(BoundsDirection.Right, BoundsExtent.Pixels(20));
                a.LayoutBounds = relinquished;
                stack.Expansion.Value = .5;
                Check(await Until(() => stack.Bounds is { } s && a.Bounds is { } x &&
                    b.Bounds is { } y && Near(s.Width, 220) && Near(x.Width, 80) &&
                    Near(y.X - x.X, 34)),
                    "Expansion scales the existing measurement contribution, not actual bounds");
                Check(a.LayoutBounds.Equals(relinquished), "Parent never rewrites child bounds declarations");
                a.LayoutBounds = BoundsConfiguration.Auto;
                stack.Expansion.Value = 0;
                Check(await Until(() => Horizontal(0)), "Independent child bounds can be restored while mounted");

                stack.Remove(c);
                Check(await Until(() => !c.IsMounted && stack.Bounds is { } s &&
                    Near(s.Width, 112)), "Removing top promotes the preceding member");
                bVisible.Value = false;
                Check(await Until(() => stack.Bounds is { } s && Near(s.Width, 92)),
                    "Collapsed final member does not consume the top slot");
                bVisible.Value = true;
                Check(await Until(() => stack.Bounds is { } s && Near(s.Width, 112)),
                    "Restoring visibility restores the top member");
                stack.Remove(b);
                Check(await Until(() => stack.Bounds is { } s && Near(s.Width, 92)),
                    "Only member retains full contribution");
                stack.Remove(a);
                Check(await Until(() => stack.Bounds is { } s && Near(s.Width, 12)),
                    "Empty stack retains only native insets");
            }
            finally { if (window.IsOpen) window.Close(); }

            Check(!stack.IsMounted && !a.IsMounted && !b.IsMounted && !c.IsMounted,
                "Cleanup releases the stack and its member presentations");
        });

        result.Duration = watch.Elapsed;
        return result;
    }

    private static UI<Border> Card(double width, double height)
        => new UI<Border>().Native(n =>
        {
            n.Width = width;
            n.Height = height;
            n.HorizontalAlignment = HorizontalAlignment.Left;
            n.VerticalAlignment = VerticalAlignment.Top;
        });

    private static bool Near(double a, double b) => Math.Abs(a - b) <= 1.1;

    private static bool Throws(Action action)
    {
        try { action(); }
        catch (ArgumentException) { return true; }
        return false;
    }

    private static async Task<bool> Until(Func<bool> condition)
    {
        for (int i = 0; i < 60; i++)
        {
            if (condition()) return true;
            await Task.Delay(25);
        }
        return condition();
    }
}
