using System;
using System.Diagnostics;
using System.Threading.Tasks;
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;

namespace FlowUI.WinUI.Tests;

public static class FoldoutTest
{
    public static async Task<TestResult> RunAsync()
    {
        var result = new TestResult("Foldouts and layer measurement");
        var watch = Stopwatch.StartNew();
        var section = new TestSection("Logical contract");
        result.Sections.Add(section);
        void Check(bool ok, string label) => section.Assertions.Add(new(label, ok));
        async Task Group(string name, Func<Task> run)
        {
            section = new TestSection(name);
            result.Sections.Add(section);
            try { await run(); }
            catch (Exception error) { Check(false, "Unexpected exception: " + error); }
        }
        static bool Near(double a, double b) => Math.Abs(a - b) <= 1.1;
        static BoundsExtent Px(double n) => BoundsExtent.Pixels(n);
        static async Task<bool> Until(Func<bool> condition)
        {
            for (int i = 0; i < 80; i++)
            {
                if (condition()) return true;
                await Task.Delay(25);
            }
            return condition();
        }
        try
        {
            var content = new UIStack();
            var f = new UIFoldout("Trigger", content);
            Check(!f.IsOpen.Value && f.AnimationProgress.Value == 0, "Initially closed");
            Check(f.Animation.Value == FoldoutAnimation.FlowOut, "Default animation");
            Check(f.AnimationDuration.Value == TimeSpan.FromMilliseconds(200), "Default duration");
            Check(f.DismissOnEscape.Value && f.DismissOnOutsideClick.Value, "Default dismissal");
            Check(f.FoldoutDirection.Value == BoundsDirection.Bottom, "Default direction");
            Check(f.Layers.Count == 1 && ReferenceEquals(f.Content, content), "Separate owned content");
            Check(ReferenceEquals(f.FoldoutAnchor, f), "Self anchor");
            f.Open();
            Check(f.IsOpen.Value && f.AnimationProgress.Value == 1 && f.Layers[0].IsVisible, "Detached open establishes endpoint");
            f.AnimationProgress.Value = .5;
            Check(f.IsOpen.Value && f.AnimationProgress.Value == .5, "Manual progress independent of requested state");
            var clone = (UIFoldout)f.CloneCore();
            Check(!ReferenceEquals(clone.Content, content) && ReferenceEquals(clone.FoldoutAnchor, clone), "Clone owns independent content and anchor");
            Check(clone.AnimationProgress.Value == .5 && clone.IsOpen.Value, "Clone preserves progress and state");
            f.Close();
            Check(!f.IsOpen.Value && f.AnimationProgress.Value == 0 && !f.Layers[0].IsVisible, "Detached close establishes endpoint");
            f.AnimationProgress.Value = 2;
            Check(f.AnimationProgress.Value == 1, "Upper progress clamp");
            f.AnimationProgress.Value = -1;
            Check(f.AnimationProgress.Value == 0, "Lower progress clamp");
        }
        catch (Exception error) { Check(false, "Unexpected exception: " + error); }

        await Group("Layer measurement and overflow", async () =>
        {
            var anchor = new UIButton("Anchor").WithBounds(BoundsConfiguration.Fill.WithSize(Px(240), Px(60)));
            var content = new UIStack().Native(n => { n.MinWidth = 120; n.MinHeight = 140; });
            var layer = new UILayer(content) { Anchor = anchor, LayoutBounds = BoundsConfiguration.BottomEdge.Extend(BoundsDirection.Bottom, BoundsExtent.Auto) };
            anchor.Layers.Add(layer);
            var window = new UIWindow { Root = new UIStack { anchor } };
            try
            {
                window.Open();
                FrameworkElement? surface = null;
                Check(await Until(() => (surface = window.CurrentLayerHost?.FindSurface(layer))?.IsLoaded == true && Near(surface.RenderSize.Width, 240) && Near(surface.RenderSize.Height, 140)), "Downward auto measures natural height at anchor width");
                if (surface == null) return;
                Check(surface.Clip is RectangleGeometry, "Default layer overflow clips");
                layer.LayoutBounds = BoundsConfiguration.RightEdge.Extend(BoundsDirection.Right, BoundsExtent.Auto);
                Check(await Until(() => Near(surface.RenderSize.Width, 120) && Near(surface.RenderSize.Height, 60)), "Rightward auto measures natural width at anchor height");
                layer.LayoutBounds = BoundsConfiguration.BottomEdge.Extend(BoundsDirection.Bottom, BoundsExtent.Auto).WithSize(Px(200), Px(80));
                Check(await Until(() => Near(surface.RenderSize.Width, 200) && Near(surface.RenderSize.Height, 80)), "Explicit dimensions override auto extension");
                layer.LayoutBounds = BoundsConfiguration.Fill.WithOverflow(BoundsOverflow.Show);
                Check(await Until(() => surface.Clip == null && Near(surface.RenderSize.Width, 240) && Near(surface.RenderSize.Height, 60)), "Explicit Show restores unclipped surface");
                layer.LayoutBounds = BoundsConfiguration.Fill.WithOverflow(BoundsOverflow.Hide);
                Check(await Until(() => surface.Clip is RectangleGeometry), "Explicit Hide clips");
                layer.LayoutBounds = BoundsConfiguration.Fill;
                Check(await Until(() => surface.Clip is RectangleGeometry), "Default policy survives declaration replacement");
            }
            finally { if (window.IsOpen) window.Close(); }
        });

        await Group("Mounted foldout presentation", async () =>
        {
            var content = new UIStack().Native(n => n.MinHeight = 140);
            var f = new UIFoldout("Trigger", content).Native(n => n.Width = 240);
            f.Animation.Value = FoldoutAnimation.None;
            var window = new UIWindow { Root = new UIStack { f } };
            try
            {
                window.Open();
                var layer = f.Layers[0];
                FrameworkElement? surface = null;
                Check(await Until(() => (surface = window.CurrentLayerHost?.FindSurface(layer)) != null && content.IsMounted), "Closed content remains mounted");
                if (surface is not Panel panel) return;
                f.Open();
                Check(await Until(() => surface.Visibility == Visibility.Visible && Near(surface.RenderSize.Height, 140)), "Open resolves natural panel height");
                var viewport = (Grid)panel.Children[0];
                var motion = (Grid)viewport.Children[0];
                var transform = (CompositeTransform)motion.RenderTransform;
                f.Animation.Value = FoldoutAnimation.FlowOut;
                f.AnimationProgress.Value = .5;
                Check(await Until(() => viewport.Clip is RectangleGeometry clip && Near(clip.Rect.Height, 70) && Near(transform.TranslateY, 0)), "FlowOut reveals stationary content");
                f.Animation.Value = FoldoutAnimation.MoveOut;
                Check(await Until(() => Near(transform.TranslateY, -70)), "MoveOut translates behind reveal edge");
                f.Animation.Value = FoldoutAnimation.Materialize;
                Check(await Until(() => Near(transform.ScaleX, .5) && Math.Abs(transform.ScaleX - .5) < .001 && Math.Abs(transform.ScaleY - .5) < .001 && viewport.Clip == null), "Materialize scales both axes without reveal clip");
                f.Animation.Value = FoldoutAnimation.Fade;
                Check(await Until(() => Math.Abs(motion.Opacity - .5) < .001 && Math.Abs(transform.ScaleX - 1) < .001), "Fade restores scale and changes opacity");
                Check(Near(surface.RenderSize.Height, 140), "Animation preserves final layout geometry");
                f.AnimationDuration.Value = TimeSpan.FromMilliseconds(100);
                f.Open();
                Check(await Until(() => f.AnimationProgress.Value == 1), "Open resumes from manual progress");
                f.Close();
                Check(await Until(() => f.AnimationProgress.Value == 0 && surface.Visibility == Visibility.Collapsed), "Close reaches hidden endpoint");
                Check(content.IsMounted && ReferenceEquals(surface, window.CurrentLayerHost?.FindSurface(layer)), "Close retains content and surface identity");
                window.Close();
                Check(await Until(() => !content.IsMounted), "Window close releases content presentation");
            }
            finally { if (window.IsOpen) window.Close(); }
        });
        watch.Stop();
        result.Duration = watch.Elapsed;
        return result;
    }
}
