using System;
using System.Diagnostics;
using System.Threading.Tasks;
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Rendering;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using FlowElement = FlowUI.WinUI.Core.UIElement;

namespace FlowUI.WinUI.Tests;

public static class LayeringTest
{
    public static async Task<TestResult> RunAsync()
    {
        var result = new TestResult("Window layering");
        var watch = Stopwatch.StartNew();
        var section = new TestSection("Logical ownership");
        result.Sections.Add(section);

        void Check(bool ok, string label) => section.Assertions.Add(new(label, ok));
        bool Throws(Action action)
        {
            try { action(); return false; }
            catch (InvalidOperationException) { return true; }
        }
        async Task Group(string name, Func<Task> run)
        {
            section = new TestSection(name);
            result.Sections.Add(section);
            try { await run(); }
            catch (Exception error) { Check(false, "Unexpected exception: " + error); }
        }
        static BoundsExtent Px(double value) => BoundsExtent.Pixels(value);
        static BoundsConfiguration SizeOf(double width, double height)
            => BoundsConfiguration.Fill.WithSize(Px(width), Px(height));
        static bool Near(double a, double b) => Math.Abs(a - b) <= 1.1;
        static bool NearRect(Rect a, Rect b) =>
            Near(a.X, b.X) && Near(a.Y, b.Y) && Near(a.Width, b.Width) && Near(a.Height, b.Height);
        static Rect Pose(FrameworkElement e) => e.TransformToVisual(null).TransformBounds(
            new Rect(0, 0, e.RenderSize.Width, e.RenderSize.Height));
        static async Task<bool> Until(Func<bool> condition)
        {
            for (int i = 0; i < 40; i++)
            {
                if (condition()) return true;
                await Task.Delay(25);
            }
            return condition();
        }

        try
        {
            var anchor = new UIButton("Anchor");
            var primary = new UIStack { anchor };
            var content = new UIStack { new UIText("Layer") };
            var layer = new UILayer(content) { Anchor = anchor };
            var owner = primary;
            owner.Layers.Add(layer);
            Check(ReferenceEquals(owner.Children[0], anchor), "Existing ordinary child retained");
            Check(ReferenceEquals(layer.Owner, owner), "Layer is owned by ordinary stack");
            Check(ReferenceEquals(content.SubrootOwner, owner), "Layer root authorized by ordinary owner");
            Check(content.Parent == null && ReferenceEquals(anchor.Parent, owner), "Layer root isolation preserves ordinary child parent");
            var ordinarySibling = new UIText("Ordinary sibling");
            owner.Add(ordinarySibling);
            Check(owner.Children.Count == 2 && owner.Layers.Count == 1,
                "Ordinary children remain unrestricted and separate from layers");
            Check(Throws(() => new UIButton().Layers.Add(layer)), "Duplicate layer ownership rejected");
            Check(Throws(() => new UILayer(content)), "Duplicate content rejected");
            Check(Throws(() => new UIStack().Add(content)), "Layer root cannot become ordinary child");
            Check(Throws(() => new UIWindow().Root = content), "Layer root cannot become window root");
            Check(Throws(() => WinUIRenderer.Mount(content)), "Layer root cannot mount independently");
            var newContent = new UIStack();
            layer.Content = newContent;
            Check(ReferenceEquals(newContent.SubrootOwner, owner) &&
                content.SubrootOwner == null && content.LayerReservation == null, "Replace releases previous root");
            Check(owner.Layers.Remove(layer), "Layer removed");
            Check(layer.Owner == null && newContent.SubrootOwner == null &&
                ReferenceEquals(newContent.LayerReservation, layer), "Detached layer retains its content");
            Check(Throws(() => new UIStack().Add(newContent)), "Detached layer content remains reserved");
            owner.Layers.Add(layer);
            var clone = (UIStack)owner.CloneCore();
            Check(ReferenceEquals(clone.Layers[0].Anchor, clone.Children[0]), "Internal anchors remapped during clone");
            Check(!ReferenceEquals(clone.Layers[0].Content, layer.Content), "Clone independently owns layer content");
            var siblingAnchor = new UIButton("Sibling anchor");
            var encompassing = new UIStack { siblingAnchor, owner };
            layer.Anchor = siblingAnchor;
            var entireClone = (UIStack)encompassing.CloneCore();
            Check(ReferenceEquals(entireClone.Children[1].Layers[0].Anchor,
                entireClone.Children[0]), "Cloned composition remaps external-to-owner sibling anchors");
            encompassing.Remove(owner);
            layer.Anchor = anchor;
            var other = new UILayer(new UIText("Other"));
            owner.Layers.Insert(0, other);
            owner.Layers.Move(0, 1);
            Check(ReferenceEquals(owner.Layers[0], layer) && ReferenceEquals(owner.Layers[1], other),
                "Logical reorder retains identity");
            owner.Layers.Replace(1, new UILayer(new UIText("Replacement")));
            Check(other.Owner == null, "Replace releases previous layer");
            bool rangeRejected = false;
            try { layer.ZIndex = -1; } catch (ArgumentOutOfRangeException) { rangeRejected = true; }
            Check(rangeRejected, "Negative depth rejected");
            rangeRejected = false;
            try { layer.ZIndex = int.MaxValue; } catch (ArgumentOutOfRangeException) { rangeRejected = true; }
            Check(rangeRejected, "Reserved depth range rejected");

            // Fluent layer extensions
            var flowOwner = new UIButton("Flow owner");
            var flowContent = new UIText("Flow content");
            var flowBounds = SizeOf(100, 50);

            var flowLayer = flowOwner
                .AddLayer(new UILayer(new UIText("Initial")))
                .WithContent(flowContent)
                .WithAnchor(flowOwner)
                .WithBounds(flowBounds)
                .WithVisibility(false)
                .WithZIndex(10)
                .Native(_ => { });

            Check(
                ReferenceEquals(flowLayer.Owner, flowOwner) &&
                ReferenceEquals(flowLayer.Content, flowContent) &&
                ReferenceEquals(flowLayer.Anchor, flowOwner) &&
                Equals(flowLayer.LayoutBounds, (BoundsDeclaration)flowBounds) &&
                !flowLayer.IsVisible &&
                flowLayer.ZIndex == 10,
                "Fluent layer configuration");

            Check(
                ReferenceEquals(flowLayer.Finalize(), flowOwner),
                "Layer finalization returns owner");

            var flowSibling = new UILayer(new UIText("Sibling"));

            UIButton flowReturned = flowOwner.WithLayer(flowSibling);

            Check(
                ReferenceEquals(flowReturned, flowOwner) &&
                ReferenceEquals(flowSibling.Owner, flowOwner) &&
                flowOwner.Layers.Count == 2,
                "WithLayer preserves concrete owner and registers layer");

            var standalone = WinUIRenderer.Mount(owner);
            try
            {
                Check(primary.IsMounted, "Standalone primary still mounts");
                Check(!layer.Content.IsMounted, "Standalone layer does not mount without UIWindow");
            }
            finally { WinUIRenderer.Unmount(standalone); }
            Check(!primary.IsMounted, "Standalone cleanup releases primary presentation");
            owner.Layers.Clear();
            Check(owner.Layers.Count == 0, "Clear releases all layers");
        }
        catch (Exception error) { Check(false, "Unexpected exception: " + error); }

        await Group("Live window presentation and dynamic mutation", async () =>
        {
            var anchor = new UIButton("Anchor").WithBounds(SizeOf(140, 60));
            Button? anchorNative = null;
            anchor.Native(n => anchorNative = n);
            StackPanel? ownerNative = null;
            var owner = new UIStack { anchor };
            owner.Native(n => ownerNative = n);
            var primary = new UIStack { owner };
            var window = new UIWindow { Root = primary };
            try
            {
                window.Open();
                Check(await Until(() => anchor.Bounds.HasValue && ownerNative?.IsLoaded == true),
                    "Primary mounted in explicit window");
                Check(window.CurrentLayerHost == null, "No layer host allocated when unused");
                var originalAnchor = anchorNative;
                var baseline = ownerNative!.DesiredSize;

                Button? firstNative = null;
                var firstContent = new UIButton("Independent")
                    .Native(n => firstNative = n);
                var first = new UILayer(firstContent)
                {
                    Anchor = anchor,
                    LayoutBounds = SizeOf(180, 90).Move(new Anchor(35, 23), Px(1))
                };
                owner.Layers.Add(first);
                var host = window.CurrentLayerHost!;
                Check(host != null, "First layer lazily creates shared host");
                var surface = host.FindSurface(first)!;
                Check(await Until(() => surface.IsLoaded && surface.Visibility == Visibility.Visible &&
                    Near(surface.RenderSize.Width, 180) && Near(surface.RenderSize.Height, 90)), "Layer surface resolves explicit geometry");
                Check(ReferenceEquals(anchorNative, originalAnchor), "Creating host preserves native primary identity");
                Check(ownerNative.DesiredSize.Equals(baseline), "Layer does not contribute to primary measure");
                Check(anchor.Bounds is { } a && NearRect(Pose(surface), new Rect(a.X + 35, a.Y + 23, 180, 90)),
                    "Placement resolves from live anchor");
                var originalFirst = firstNative;

                anchor.LayoutBounds = SizeOf(190, 75).Move(new Anchor(13, 17), Px(1));
                first.LayoutBounds = BoundsConfiguration.Fill;
                Check(await Until(() => anchor.Bounds is { } curr &&
                    NearRect(Pose(surface), curr)), "Live anchor movement and resizing propagated");
                first.LayoutBounds = SizeOf(180, 90).Relinquish();
                Check(await Until(() => Near(surface.RenderSize.Width, 180) &&
                    Near(surface.RenderSize.Height, 90)), "Layer relinquishment cannot shrink presentation");

                first.LayoutBounds = SizeOf(180, 90).WithOverflow(BoundsOverflow.Hide);
                Check(await Until(() => surface.Clip is RectangleGeometry clip &&
                    NearRect(clip.Rect, new Rect(0, 0, 180, 90))), "Explicit clipping follows effective layer bounds");
                first.LayoutBounds = SizeOf(180, 90).WithOverflow(BoundsOverflow.Show);
                Check(await Until(() => surface.Clip == null), "Overflow Show restores unclipped surface");

                first.IsVisible = false;
                Check(await Until(() => surface.Visibility == Visibility.Collapsed), "Layer visibility suppresses presentation");
                Check(firstContent.IsMounted && ReferenceEquals(firstNative, originalFirst), "Hidden content remains mounted");
                first.IsVisible = true;
                Check(await Until(() => surface.Visibility == Visibility.Visible), "Visibility restores same surface");

                first.Anchor = new UIText("Detached");
                Check(await Until(() => surface.Visibility == Visibility.Collapsed), "Unavailable anchor suppresses surface");
                Check(firstContent.IsMounted, "Unavailable anchor preserves content");
                first.Anchor = anchor;
                Check(await Until(() => surface.Visibility == Visibility.Visible), "Available anchor restores surface");

                var second = new UILayer(new UIButton("Second")) { Anchor = anchor };
                owner.Layers.Add(second);
                var otherSurface = host.FindSurface(second)!;
                Check(await Until(() => Canvas.GetZIndex(otherSurface) > Canvas.GetZIndex(surface)),
                    "Equal depths respect collection order");
                owner.Layers.Move(1, 0);
                Check(await Until(() => Canvas.GetZIndex(surface) > Canvas.GetZIndex(otherSurface)),
                    "Reordering updates depth without replacement");
                Check(ReferenceEquals(surface, host.FindSurface(first)) &&
                    ReferenceEquals(firstNative, originalFirst), "Reorder retains surface and leaf identity");
                second.ZIndex = UILayer.MaximumZIndex;
                Check(await Until(() => Canvas.GetZIndex(otherSurface) > Canvas.GetZIndex(surface)),
                    "Logical maximum depth works through native ranking");
                second.Anchor = null;
                Check(await Until(() => primary.Bounds is { } rootBounds && NearRect(Pose(otherSurface), rootBounds)),
                    "Null anchor uses window composition root");

                first.Anchor = firstContent;
                Check(await Until(() => surface.Visibility == Visibility.Collapsed), "Self-anchored cycle suppressed");
                first.Anchor = anchor;
                Check(await Until(() => surface.Visibility == Visibility.Visible), "Breaking cycle restores presentation");

                var replacement = new UIText("Replacement");
                first.Content = replacement;
                Check(await Until(() => replacement.Bounds.HasValue), "Replaced content mounts on existing surface");
                Check(!firstContent.IsMounted && firstContent.SubrootOwner == null &&
                    ReferenceEquals(surface, host.FindSurface(first)), "Replacement releases previous content without replacing surface");

                // A nested layer has its own window-wide surface but inherits
                // availability from its enclosing layer's presentation.
                var nestedAnchor = new UIButton("Nested anchor").WithBounds(SizeOf(80, 40));
                var nested = new UIStack { nestedAnchor };
                var nestedLayer = new UILayer(new UIText("Nested layer")) { Anchor = nestedAnchor };
                nested.Layers.Add(nestedLayer);
                first.Content = nested;
                var nestedSurface = host.FindSurface(nestedLayer)!;
                Check(await Until(() => nestedSurface.Visibility == Visibility.Visible && nestedAnchor.Bounds.HasValue),
                    "Nested layer participates in same window host");
                first.IsVisible = false;
                Check(await Until(() => nestedSurface.Visibility == Visibility.Collapsed), "Ancestor layer suppresses nested presentation");
                Check(nestedLayer.Content.IsMounted, "Nested content remains mounted");
                first.IsVisible = true;
                Check(await Until(() => nestedSurface.Visibility == Visibility.Visible), "Nested layer visibility recovers");

                Check(owner.Layers.Remove(first), "Removing layer with nested layer succeeds");
                Check(host.FindSurface(first) == null && host.FindSurface(nestedLayer) == null &&
                    !nested.IsMounted && !nestedLayer.Content.IsMounted, "Removing enclosing layer cleans nested registrations");
                Check(ReferenceEquals(window.CurrentLayerHost, host), "Window retains single shared host");
                Check(second.Content.IsMounted, "Unrelated layer survives removal");
                var leafLayer = new UILayer(new UIText("Leaf-owned layer")) { Anchor = anchor };
                anchor.Layers.Add(leafLayer);
                Check(ReferenceEquals(leafLayer.Owner, anchor), "Leaf component owns independent layer");
                Check(await Until(() => host.FindSurface(leafLayer)?.Visibility == Visibility.Visible),
                    "Leaf-owned layer mounts without wrapper");
                Check(ReferenceEquals(anchorNative, originalAnchor), "Leaf owner retains original native Button");
                Check(anchor.Layers.Remove(leafLayer) && host.FindSurface(leafLayer) == null &&
                    !leafLayer.Content.IsMounted, "Leaf-owned layer removes cleanly");

                window.Close();
                Check(await Until(() => !window.IsOpen), "Window closed");
                Check(window.CurrentLayerHost == null && !second.Content.IsMounted, "Closing window cleans layer host and subroots");
                window.Open();
                Check(await Until(() => window.CurrentLayerHost?.FindSurface(second)?.Visibility == Visibility.Visible),
                    "Reopening reconstructs layer presentation");
                Check(!ReferenceEquals(window.CurrentLayerHost, host), "Reopen allocates a fresh host");
            }
            finally { if (window.IsOpen) window.Close(); }
        });

        await Group("Foldout composition and presentation", async () =>
        {
            var content = new UIStack { new UIText("Panel"), new UIButton("Inside") };
            var foldout = new UIFoldout("Open", content);
            Check(foldout.Layers.Count == 1 && ReferenceEquals(content.SubrootOwner, foldout), "Foldout owns independent root");
            Check(!foldout.IsOpen.Value && foldout.AnimationProgress.Value == 0, "Initially closed");
            Check(foldout.DismissOnOutsideClick.Value && foldout.DismissOnEscape.Value, "Default dismissal");
            var clone = (UIFoldout)foldout.CloneCore();
            Check(clone.Layers.Count == 1 && !ReferenceEquals(clone.Content, content) && ReferenceEquals(clone.FoldoutAnchor, clone), "Clone owns independent panel and remapped anchor");
            foldout.FoldoutBounds = SizeOf(180, 90);
            foldout.AnimationDuration.Value = TimeSpan.FromMilliseconds(120);
            var window = new UIWindow { Root = new UIStack { foldout } };
            try
            {
                window.Open();
                var surface = window.CurrentLayerHost!.FindSurface(foldout.Layers[0])!;
                foreach (var animation in Enum.GetValues<FoldoutAnimation>())
                {
                    foldout.Animation.Value = animation;
                    foldout.Open();
                    Check(await Until(() => foldout.AnimationProgress.Value == 1 && surface.Visibility == Visibility.Visible && Near(surface.RenderSize.Width, 180) && Near(surface.RenderSize.Height, 90)), $"{animation}: opens at final bounds");
                    foldout.Close();
                    Check(await Until(() => foldout.AnimationProgress.Value == 0 && surface.Visibility == Visibility.Collapsed), $"{animation}: closes");
                    Check(content.IsMounted && ReferenceEquals(surface, window.CurrentLayerHost.FindSurface(foldout.Layers[0])), $"{animation}: retains mounted panel");
                }
                foldout.Animation.Value = FoldoutAnimation.FlowOut;
                foldout.AnimationProgress.Value = 0.5;
                Check(await Until(() => surface.Visibility == Visibility.Visible && surface is Panel panel && panel.Children[0].Clip is RectangleGeometry c && Near(c.Rect.Height, 45)), "Manual progress reveals half of final layout");
                foldout.Close();
                Check(await Until(() => foldout.AnimationProgress.Value == 0), "Close resumes from manually selected progress");
            }
            finally { if (window.IsOpen) window.Close(); }
        });


        watch.Stop();
        result.Duration = watch.Elapsed;
        return result;
    }
}
