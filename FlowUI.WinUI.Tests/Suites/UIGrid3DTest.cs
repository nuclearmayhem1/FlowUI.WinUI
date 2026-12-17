using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using static FlowUI.WinUI.Core.Component.ExpressionExtensions;
using FlowElement = FlowUI.WinUI.Core.UIElement;

namespace FlowUI.WinUI.Tests;

public static class UIGrid3DTest
{
    public static async Task<TestResult> RunAsync()
    {
        var result = new TestResult("UIGrid3D");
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

        Task Logical(string name, Action run) => Group(name, () =>
        {
            run();
            return Task.CompletedTask;
        });

        await Logical("Construction, indexing and ownership", () =>
        {
            var empty = new UIGrid3D();
            Check(empty.RowCount == 0 && empty.ColumnCount == 0 && empty.DepthCount == 0 &&
                empty.Layers.Count == 0, "Unconfigured grid is empty");
            Check(empty.RetainNativeContent.Value, "Unconfigured constructor defaults to native retention");
            Check(!new UIGrid3D(retainNativeContent: false).RetainNativeContent.Value, "Unconfigured constructor supports explicit suspension");

            var members = MakeElements(2, 3, 4);
            var grid = new UIGrid3D(members);
            Check(grid.RetainNativeContent.Value, "Array constructor defaults to native retention");
            Check(!new UIGrid3D(MakeElements(1, 1, 1), retainNativeContent: false).RetainNativeContent.Value,
                "Array constructor supports explicit suspension");
            Check(grid.DepthOffset.Value == Vector2.Zero && grid.DepthPosition.Value == 0, "Default depth geometry");
            Check(grid.RenderLayers.Value && !grid.RenderLayerContent.Value && !grid.Shadows.Value,
                "Default rendering policy");
            Check(grid.RowCount == 2 && grid.ColumnCount == 3 && grid.DepthCount == 4,
                "Nonsquare rank-three dimensions preserved");
            Check(grid.Layers.Count == 4, "One owned layer per depth");
            for (int z = 0; z < grid.DepthCount; z++)
            {
                var layer = grid.Layers[z];
                var plane = (UIGrid)layer.Content;
                Check(ReferenceEquals(layer.Owner, grid) && ReferenceEquals(plane.SubrootOwner, grid) &&
                    ReferenceEquals(plane.LayerReservation, layer), $"Plane {z} has authorized ownership");
                Check(plane.RowCount == 2 && plane.ColumnCount == 3, $"Plane {z} preserves rectangular dimensions");
                Check(Enumerable.Range(0, 2).All(r => Enumerable.Range(0, 3).All(c =>
                    ReferenceEquals(grid[r,c,z], members[r,c,z]) &&
                    ReferenceEquals(plane[r,c], members[r,c,z]) &&
                    ReferenceEquals(members[r,c,z].LogicalParent, plane))),
                    $"Plane {z} preserves all canonical cell references and owners");
            }

            var original = grid[1,2,3];
            members[1,2,3] = new UIText("External write");
            var snapshot = grid.GetElements();
            snapshot[1,2,3] = new UIText("Snapshot write");
            Check(ReferenceEquals(grid[1,2,3], original), "Input and returned arrays cannot mutate grid structure by aliasing");
            var changed = new UIButton("Replacement");
            grid[1,2,3] = changed;
            Check(ReferenceEquals(grid[1,2,3], changed) &&
                ReferenceEquals(((UIGrid)grid.Layers[3].Content)[1,2], changed),
                "Indexer replacement updates the authoritative array and plane");
            Check(original.LogicalParent == null, "Indexer replacement releases old cell");
            Check(Throws<IndexOutOfRangeException>(() => { _ = grid[2,0,0]; }) &&
                Throws<IndexOutOfRangeException>(() => { _ = grid[0,3,0]; }) &&
                Throws<IndexOutOfRangeException>(() => { _ = grid[0,0,4]; }), "All coordinate axes enforce bounds");

            var forbidden = grid.GetElements();
            forbidden[0,0,0] = forbidden[0,0,1];
            Check(Throws<InvalidOperationException>(() => grid.SetElements(forbidden)), "Duplicate cells rejected across planes");
            forbidden = grid.GetElements();
            forbidden[0,0,0] = null!;
            Check(Throws<ArgumentNullException>(() => grid.SetElements(forbidden)), "Null cell rejected");
            var elsewhere = new UIStack { new UIText("Already owned") };
            forbidden = grid.GetElements();
            forbidden[0,0,0] = elsewhere.Children[0];
            Check(Throws<InvalidOperationException>(() => grid.SetElements(forbidden)), "Foreign-owned cells rejected");
            Check(ReferenceEquals(grid[1,2,3], changed) && grid.DepthCount == 4,
                "Rejected input does not replace valid composition");

            var firstLayer = grid.Layers[0];
            var firstGrid = (UIGrid)firstLayer.Content;
            Check(Throws<InvalidOperationException>(() => firstGrid[0,0] = new UIText("Unauthorized")),
                "Owned plane cannot be mutated independently");
            Check(Throws<InvalidOperationException>(() => grid.Layers.Remove(firstLayer)),
                "Managed plane cannot be removed by layer consumer");
            Check(Throws<InvalidOperationException>(() => grid.Layers.Move(0, 1)),
                "Managed plane cannot be reordered by layer consumer");
            Check(Throws<InvalidOperationException>(() => firstLayer.Content = new UIGrid()),
                "Managed plane content cannot be replaced independently");

            var swapped = grid.GetElements();
            var a = swapped[0,0,0];
            var b = swapped[1,2,2];
            (swapped[0,0,0], swapped[1,2,2]) = (b, a);
            grid.SetElements(swapped);
            Check(ReferenceEquals(grid[0,0,0], b) && ReferenceEquals(grid[1,2,2], a), "Cross-plane swap preserves cell identities");
            Check(ReferenceEquals(b.LogicalParent, grid.Layers[0].Content) &&
                ReferenceEquals(a.LogicalParent, grid.Layers[2].Content), "Cross-plane swap updates logical ownership");
            Check(ReferenceEquals(grid.Layers[0], firstLayer) && ReferenceEquals(firstLayer.Content, firstGrid),
                "Cell reconciliation retains existing plane identity");

            var removed = grid.Layers[3];
            grid.DepthPosition.Value = 3;
            var smaller = new FlowElement[2,3,2];
            for (int r = 0; r < 2; r++)
                for (int c = 0; c < 3; c++)
                    for (int z = 0; z < 2; z++)
                        smaller[r,c,z] = grid[r,c,z];
            grid.SetElements(smaller);
            Check(grid.DepthCount == 2 && grid.Layers.Count == 2 && grid.DepthPosition.Value == 1,
                "Shrinking depth removes planes and coerces depth position");
            Check(removed.Owner == null && removed.Content.SubrootOwner == null && changed.LogicalParent == null,
                "Removed plane releases owner and cell references");
            grid.SetElements(new FlowElement[0,0,0]);
            Check(grid.DepthPosition.Value == 0 && grid.DepthCount == 0 && grid.Layers.Count == 0,
                "Empty replacement releases every plane");
            Check(b.LogicalParent == null, "Empty replacement releases surviving cells");
            grid.SetElements(MakeElements(1,2,3));
            Check(grid.RowCount == 1 && grid.ColumnCount == 2 && grid.DepthCount == 3,
                "Empty grid can be repopulated");
        });

        await Logical("Depth policies and clone", () =>
        {
            var grid = new UIGrid3D(MakeElements(2,1,3), retainNativeContent: false);
            var original = grid.GetElements();
            grid.DepthPosition.Value = -5;
            Check(grid.DepthPosition.Value == 0, "Depth position lower clamp");
            grid.DepthPosition.Value = 100;
            Check(grid.DepthPosition.Value == 2, "Depth position upper clamp");
            Check(Throws<ArgumentException>(() => grid.DepthPosition.Value = double.NaN) &&
                Throws<ArgumentException>(() => grid.DepthPosition.Value = double.PositiveInfinity), "Nonfinite depth position rejected");
            Check(Throws<ArgumentException>(() => grid.DepthOffset.Value = new Vector2(float.NaN, 0)) &&
                Throws<ArgumentException>(() => grid.DepthOffset.Value = new Vector2(0, float.PositiveInfinity)),
                "Nonfinite depth offset rejected");
            grid.DepthPosition.Value = .75;
            Check(grid.Layers[0].Inline && grid.Layers[0].IsVisible && !grid.Layers[1].IsVisible,
                "Zero offset suppresses decorative planes");
            grid.DepthOffset.Value = new Vector2(12, -8);
            Check(grid.Layers[0].Inline && grid.Layers.All(x => x.IsVisible), "Nonzero offset enables deeper planes");
            grid.DepthPosition.Value = 1.5;
            Check(!grid.Layers[0].IsVisible && grid.Layers[1].Inline &&
                grid.Layers[1].IsVisible && grid.Layers[2].IsVisible, "Fractional depth selects floor and deeper planes only");
            Check(grid.Layers[0].ZIndex > grid.Layers[1].ZIndex &&
                grid.Layers[1].ZIndex > grid.Layers[2].ZIndex, "Closer planes rank above deeper ones");
            grid.RenderLayers.Value = false;
            Check(grid.Layers.Count(x => x.IsVisible) == 1 && grid.Layers[1].Inline,
                "Global layer suppression preserves foreground");
            grid.DepthOffset.Value = Vector2.Zero;
            grid.DepthOffset.Value = new Vector2(15, 8);
            Check(!grid.RenderLayers.Value && grid.Layers.Count(x => x.IsVisible) == 1,
                "Offset changes preserve explicit rendering preference");
            grid.RenderLayerContent.Value = true;
            grid.Shadows.Value = true;
            grid.PanelTag = "CustomGridPanel";
            grid.HeaderTag = "CustomGridHeader";
            Check(grid.GetElements().Cast<FlowElement>().SequenceEqual(original.Cast<FlowElement>()),
                "Navigation and rendering policy do not reindex or replace logical cells");

            var clone = (UIGrid3D)grid.CloneCore();
            Check(clone.RowCount == 2 && clone.ColumnCount == 1 && clone.DepthCount == 3, "Clone preserves dimensions");
            Check(clone.DepthPosition.Value == 1.5 && clone.DepthOffset.Value == new Vector2(15, 8),
                "Clone preserves depth geometry");
            Check(!clone.RetainNativeContent.Value && !clone.RenderLayers.Value &&
                clone.RenderLayerContent.Value && clone.Shadows.Value, "Clone preserves consumer and rendering policies");
            Check(clone.PanelTag == "CustomGridPanel" && clone.HeaderTag == "CustomGridHeader", "Clone preserves native tags");
            Check(clone.Layers.All(l => ReferenceEquals(l.Owner, clone) && ReferenceEquals(l.Anchor, clone) &&
                ReferenceEquals(l.Content.SubrootOwner, clone)), "Clone remaps ownership and anchors");
            Check(clone.GetElements().Cast<FlowElement>().Zip(original.Cast<FlowElement>())
                .All(pair => !ReferenceEquals(pair.First, pair.Second)), "Clone owns independently cloned cells");
            clone[0,0,0] = new UIText("Clone only");
            Check(ReferenceEquals(grid[0,0,0], original[0,0,0]), "Clone mutation does not change original");
        });

        await Logical("Implicit solutions and rank-three fields", () =>
        {
            var values = new int[2,3,2];
            for (int r = 0; r < 2; r++)
                for (int c = 0; c < 3; c++)
                    for (int z = 0; z < 2; z++)
                        values[r,c,z] = 100*r + 10*c + z;

            var parent = new UIStack();
            var collection = parent.Add(values);
            Check(collection is UICollection3D<int> && ReferenceEquals(collection.Source, values),
                "Ordinary rank-three array materializes as typed collection");
            Check(collection.RowCount == 2 && collection.ColumnCount == 3 && collection.DepthCount == 2 &&
                collection.Count == 12, "Typed collection exposes three dimensions");
            var presentation = collection.OwnedRoots.OfType<UIGrid3D>().SingleOrDefault();
            Check(presentation != null, "Default collection solution is UIGrid3D");
            if (presentation == null) return;
            Check(presentation.RetainNativeContent.Value, "Implicit presentation receives default retention");
            Check(presentation[1,2,1] is UIText text && text.Text.Value == "121",
                "Implicit primitive solution maps correct coordinate to text");
            collection[1,2,1] = 314;
            var updated = collection.OwnedRoots.OfType<UIGrid3D>().SingleOrDefault();
            Check(values[1,2,1] == 314 && updated?[1,2,1] is UIText updatedText &&
                updatedText.Text.Value == "314", "Typed indexer mutates source and updates presentation");

            parent.Add(~L(values));
            var field = parent.Children.Last() as UIField;
            Check(field != null && field.ValueType == typeof(int[,,]) && ReferenceEquals(field.Value, values),
                "Alternate expression creates a single rank-three array field");
            if (field == null) return;
            var fieldGrid = field.OwnedRoots.OfType<UIGrid3D>().SingleOrDefault();
            Check(fieldGrid != null && fieldGrid.RetainNativeContent.Value,
                "Alternate field uses UIGrid3D with default retention");
            if (fieldGrid == null) return;
            Check(fieldGrid.GetElements().Cast<FlowElement>().All(e => e is UINumberBox),
                "Integer array uses numeric field representations");
            var box = fieldGrid[1,2,1] as UINumberBox;
            Check(box != null && box.Value.Value == 314, "Field representation initialized from source coordinate");
            if (box == null) return;
            int commits = 0;
            object? committed = null;
            field.OnEdited = value => { commits++; committed = value; };
            box.OnValueCommitted?.Invoke(321);
            Check(values[1,2,1] == 321 && values[0,0,0] == 0, "Field edit changes only its source coordinate");
            Check(commits == 1 && ReferenceEquals(committed, values), "Field emits one edit for the original array");
            box.OnValueCommitted?.Invoke(321);
            Check(commits == 1, "No-op field edit is not republished");
            var replacement = new int[1,2,3];
            replacement[0,1,2] = 42;
            field.Value = replacement;
            var rebuilt = field.OwnedRoots.OfType<UIGrid3D>().SingleOrDefault();
            Check(rebuilt != null && rebuilt.RowCount == 1 && rebuilt.ColumnCount == 2 && rebuilt.DepthCount == 3 &&
                rebuilt[0,1,2] is UINumberBox newBox && newBox.Value.Value == 42,
                "Array replacement rebuilds field presentation with new dimensions");
            Check(fieldGrid.SubrootOwner == null && commits == 1,
                "Programmatic replacement releases old presentation without publishing an edit");
            box.OnValueCommitted?.Invoke(999);
            Check(values[1,2,1] == 321 && commits == 1, "Stale field representation cannot edit replaced source");
            field.CanEdit = false;
            var readOnly = field.OwnedRoots.OfType<UIGrid3D>().Single();
            Check(readOnly.GetElements().Cast<FlowElement>().All(e => e is UINumberBox n && !n.CanEdit.Value),
                "Read-only array field disables all numeric representations");
        });

        await Group("Native header, rendering modes and retention", async () =>
        {
            const int depth = 3;
            var members = new FlowElement[1,2,depth];
            var firstNatives = new Button?[depth];
            var mountCounts = new int[depth];
            for (int z = 0; z < depth; z++)
            {
                int plane = z;
                members[0,0,z] = new UIButton($"A{z}").Native(native =>
                {
                    firstNatives[plane] = native;
                    mountCounts[plane]++;
                });
                members[0,1,z] = new UIButton($"B{z}");
            }

            var styled = new List<Grid>();
            var grid = new UIGrid3D(members).Native(native =>
            {
                native.Width = 220;
                native.Height = 60;
                native.ColumnSpacing = 7;
                styled.Add(native);
            });
            var root = new UIStack { grid };
            root.Stylesheet(new GridStyles());
            var window = new UIWindow { Root = root };
            try
            {
                window.Open();
                Grid? outer = null;
                Check(await Until(() => (outer = Native<Grid>(grid, window)) != null &&
                    firstNatives[0]?.IsLoaded == true), "Native grid and initial cells mount");
                if (outer == null) return;
                var slider = Descendants<Slider>(outer).SingleOrDefault();
                var layers = Descendants<CheckBox>(outer).SingleOrDefault(t => Equals(t.Content, "Layers"));
                var content = Descendants<CheckBox>(outer).SingleOrDefault(t => Equals(t.Content, "Content"));
                var indicator = Descendants<TextBlock>(outer).FirstOrDefault(t => t.Text == "1 / 3");
                Check(slider != null && layers != null && content != null && indicator != null,
                    "Mandatory native header has slider, toggles and indicator");
                if (slider == null || layers == null || content == null) return;
                Check(slider.Minimum == 0 && slider.Maximum == 2 && slider.Value == 0 && slider.IsEnabled,
                    "Slider reflects depth range and initial position");
                Check(layers.IsChecked == true && content.IsChecked == false && !content.IsEnabled,
                    "Header reflects zero-offset rendering policy");
                Check(layers.MinWidth == 43 && content.MinWidth == 44 && indicator?.FontSize == 15,
                    "Header infrastructure tags reach matching native controls");
                Check(Descendants<Grid>(outer).Any(g => g.ColumnSpacing == 13), "Header tag styles native header grid");
                Check(double.IsNaN(outer.Width), "Plane Native configuration does not style infrastructure wrapper");
                Check(mountCounts.SequenceEqual(new[] { 1, 0, 0 }) &&
                    grid.Layers.Select(l => l.Content.IsMounted).SequenceEqual(new[] { true, false, false }),
                    "Zero offsets mount only initial foreground content");
                var first = firstNatives[0];
                var firstPlane = grid.Layers[0].Content;
                Check(first != null && Visible(first) && Interactive(first), "Initial foreground is visible and interactive");

                slider.Value = .5;
                Check(grid.DepthPosition.Value == .5 && ReferenceEquals(first, firstNatives[0]) &&
                    mountCounts[0] == 1 && !grid.Layers[1].Content.IsMounted, "Fractional slider motion keeps current native identity");
                slider.Value = 1;
                Check(await Until(() => firstNatives[1]?.IsLoaded == true && grid.DepthPosition.Value == 1),
                    "Whole-index slider transition mounts next content");
                var second = firstNatives[1];
                Check(firstPlane.IsMounted && first != null && !Visible(first), "Previously visited content stays mounted but collapsed");
                Check(second != null && Visible(second) && Interactive(second), "New foreground is visible and interactive");
                Check(indicator?.Text == "2 / 3", "Header indicator updates on depth transition");

                grid.DepthPosition.Value = 0;
                Check(slider.Value == 0 && mountCounts[0] == 1 && ReferenceEquals(first, firstNatives[0]) &&
                    first != null && Visible(first), "Revisit reuses original native controls and updates slider");
                Check(second != null && !Visible(second), "Previous foreground becomes invisible");

                grid.DepthOffset.Value = new Vector2(14, 9);
                Check(await Until(() => VisibleStyled(outer, styled).Count == 3), "Nonzero offset creates three visible plane panels");
                var panels = VisibleStyled(outer, styled);
                Check(panels.Count(g => g.Children.Count == 0) == 2, "Content disabled uses lightweight empty shells");
                Check(panels.All(g => g.Width == 220 && g.Height == 60 && g.ColumnSpacing == 7 && g.RowSpacing == 3),
                    "Native tags and direct native configuration apply uniformly to actual and shell panels");
                Check(panels.All(g => g.Background is SolidColorBrush b && b.Color.A == 255 && b.Opacity == 1),
                    "All planes have opaque default backgrounds");
                Check(second != null && !Visible(second) && mountCounts[2] == 0 && content.IsEnabled,
                    "Shell rendering does not activate cached or unvisited native content");

                content.IsChecked = true;
                Check(await Until(() => firstNatives[2]?.IsLoaded == true && grid.RenderLayerContent.Value),
                    "Enabling content renders deeper native grids");
                var third = firstNatives[2];
                Check(mountCounts.SequenceEqual(new[] { 1, 1, 1 }) && ReferenceEquals(second, firstNatives[1]),
                    "Content rendering reuses cached grids and mounts missing grid only once");
                Check(VisibleStyled(outer, styled).Count == 3 &&
                    VisibleStyled(outer, styled).All(g => g.Children.Count == 2),
                    "Content enabled replaces shells with real two-cell grids");
                Check(second != null && third != null && Visible(second) && Visible(third) &&
                    !Interactive(second) && !Interactive(third),
                    "Decorative content cannot receive pointer input");
                Check(window.CurrentLayerHost?.FindSurface(grid.Layers[0]) == null,
                    "Local grid planes do not register ordinary window overlay surfaces");

                var backPlane = grid.Layers[2].Content;
                Check(await Until(() => firstPlane.Bounds is { } f && backPlane.Bounds is { } b &&
                    Near(b.X - f.X, 28) && Near(b.Y - f.Y, 18) &&
                    Near(b.Width, f.Width) && Near(b.Height, f.Height)),
                    "Deeper native plane uses configured displacement and foreground dimensions");
                var position = firstPlane.Bounds;
                slider.Value = .5;
                Check(await Until(() => position is { } initial && firstPlane.Bounds is { } current &&
                    backPlane.Bounds is { } b && NearRect(initial, current) &&
                    Near(b.X - current.X, 21) && Near(b.Y - current.Y, 13.5)),
                    "Fractional depth moves only decorative planes, leaving foreground stationary");

                content.IsChecked = false;
                Check(await Until(() => VisibleStyled(outer, styled).Count(g => g.Children.Count == 0) == 2),
                    "Turning content off restores decorative shells");
                Check(second != null && third != null && !Visible(second) && !Visible(third) &&
                    grid.Layers.All(l => l.Content.IsMounted),
                    "Retained background content is collapsed rather than destroyed");
                content.IsChecked = true;
                Check(ReferenceEquals(second, firstNatives[1]) && ReferenceEquals(third, firstNatives[2]) &&
                    mountCounts.SequenceEqual(new[] { 1, 1, 1 }), "Content toggle restores cached native identities");

                layers.IsChecked = false;
                Check(await Until(() => VisibleStyled(outer, styled).Count == 1), "Disabling decorative layers leaves foreground alone");
                Check(!grid.RenderLayers.Value && !content.IsEnabled && grid.RenderLayerContent.Value,
                    "Rendering toggle preserves content preference but disables inactive control");
                grid.DepthOffset.Value = Vector2.Zero;
                grid.DepthOffset.Value = new Vector2(14, 9);
                Check(layers.IsChecked == false && VisibleStyled(outer, styled).Count == 1,
                    "Nonzero offset does not override disabled layers");
                layers.IsChecked = true;
                Check(await Until(() => VisibleStyled(outer, styled).Count == 3), "Re-enabling layers restores current content policy");
                grid.DepthOffset.Value = Vector2.Zero;
                Check(await Until(() => VisibleStyled(outer, styled).Count == 1), "Zero offset suppresses all decorative rendering");
                Check(grid.RenderLayers.Value && layers.IsChecked == true && !content.IsEnabled,
                    "Zero offset preserves layer preference");

                grid.DepthPosition.Value = 1;
                grid.RetainNativeContent.Value = false;
                Check(!firstPlane.IsMounted && grid.Layers[1].Content.IsMounted && !backPlane.IsMounted,
                    "Disabling retention immediately unmounts inactive native grids");
                Check(ReferenceEquals(second, firstNatives[1]) && mountCounts[1] == 1,
                    "Disabling retention does not recreate current foreground");
                grid.DepthPosition.Value = 0;
                Check(await Until(() => firstNatives[0]?.IsLoaded == true && mountCounts[0] == 2),
                    "Suspension remounts revisited plane");
                Check(!ReferenceEquals(first, firstNatives[0]) && !grid.Layers[1].Content.IsMounted,
                    "Suspension releases old foreground and creates new native identity");

                grid.RetainNativeContent.Value = true;
                grid.DepthPosition.Value = 2;
                Check(await Until(() => firstNatives[2]?.IsLoaded == true && mountCounts[2] == 2),
                    "Re-enabled retention lazily mounts previously released plane");
                Check(firstPlane.IsMounted, "Re-enabled retention keeps last foreground");
                var removedLayer = grid.Layers[2];
                var smaller = new FlowElement[1,2,1] { { { grid[0,0,0] }, { grid[0,1,0] } } };
                grid.SetElements(smaller);
                Check(grid.DepthPosition.Value == 0 && slider.Maximum == 0 && !slider.IsEnabled,
                    "Mounted shrink coerces depth and updates slider limits");
                Check(!removedLayer.Content.IsMounted && removedLayer.Owner == null &&
                    members[0,0,2].LogicalParent == null, "Structural removal unmounts and releases removed content");
                Check(firstPlane.IsMounted && mountCounts[0] == 2,
                    "Mounted shrink reuses retained surviving plane");
                window.Close();
                Check(await Until(() => !grid.IsMounted && !firstPlane.IsMounted &&
                    members.Cast<FlowElement>().All(e => !e.IsMounted)), "Window cleanup releases all surviving native content");
            }
            finally { if (window.IsOpen) window.Close(); }
        });

        await Group("Initial depth and explicit suspension", async () =>
        {
            var elements = new FlowElement[1,1,3];
            for (int z = 0; z < 3; z++) elements[0,0,z] = new UIButton($"Plane {z}");
            var grid = new UIGrid3D(elements, retainNativeContent: false)
                .Native(n => { n.Width = 190; n.Height = 55; });
            grid.DepthPosition.Value = 2;
            var window = new UIWindow { Root = new UIStack { grid } };
            try
            {
                window.Open();
                Check(await Until(() => grid.Layers[2].Content.Bounds is { } b && Near(b.Width, 190) &&
                    !grid.Layers[0].Content.IsMounted), "Starting at nonzero depth measures sizing plane and releases temporary mount");
                Check(!grid.Layers[1].Content.IsMounted && grid.Layers[2].Content.IsMounted,
                    "Suspension leaves only selected depth mounted after sizing probe");
                grid.DepthPosition.Value = 0;
                Check(await Until(() => grid.Layers[0].Content.Bounds.HasValue && !grid.Layers[2].Content.IsMounted),
                    "Returning to first depth uses fresh native mount and releases old depth");
            }
            finally { if (window.IsOpen) window.Close(); }
            Check(!grid.IsMounted && grid.Layers.All(l => !l.Content.IsMounted), "Suspension cleanup releases all native roots");
        });

        await Group("Native rank-three field edit and retained state", async () =>
        {
            var values = new int[1,1,2] { { { 5, 9 } } };
            var root = new UIStack();
            root.Add(~L(values));
            var field = (UIField)root.Children.Single();
            var grid = field.OwnedRoots.OfType<UIGrid3D>().Single();
            grid.Native(n => { n.Width = 180; n.Height = 55; });
            int edits = 0;
            field.OnEdited = _ => edits++;
            var window = new UIWindow { Root = root };
            try
            {
                window.Open();
                NumberBox? first = null;
                Check(await Until(() => (first = Native<NumberBox>(grid[0,0,0], window)) != null),
                    "Implicit field presents first native NumberBox");
                if (first == null) return;
                first.Value = 17;
                Check(await Until(() => values[0,0,0] == 17 && values[0,0,1] == 9 && edits == 1),
                    "Native field edit updates correct array coordinate once");
                grid.DepthPosition.Value = 1;
                NumberBox? second = null;
                Check(await Until(() => (second = Native<NumberBox>(grid[0,0,1], window)) != null),
                    "Second depth presents its own native NumberBox");
                if (second == null) return;
                second.Value = 23;
                Check(await Until(() => values[0,0,0] == 17 && values[0,0,1] == 23 && edits == 2),
                    "Editing another depth updates only that plane");
                grid.DepthPosition.Value = 0;
                Check(await Until(() => Visible(first) &&
                    ReferenceEquals(first, Native<NumberBox>(grid[0,0,0], window))),
                    "Implicit fields retain native identity on revisit");
                Check(first.Value == 17 && second.Value == 23 && edits == 2, "Navigation preserves committed field values without emitting edits");
            }
            finally { if (window.IsOpen) window.Close(); }
            Check(!field.IsMounted && grid.Layers.All(l => !l.Content.IsMounted), "Array-field cleanup releases retained plane presentations");
        });

        watch.Stop();
        result.Duration = watch.Elapsed;
        return result;
    }

    private sealed class GridStyles : Stylesheet
    {
        public GridStyles() : base(false)
        {
            NativeTagRule<Grid>("Grid3DPanel", n => n.RowSpacing = 3);
            NativeTagRule<Grid>("Grid3DHeader", n => n.ColumnSpacing = 13);
            NativeTagRule<CheckBox>("Grid3DLayers", n => n.MinWidth = 43);
            NativeTagRule<CheckBox>("Grid3DContent", n => n.MinWidth = 44);
            NativeTagRule<TextBlock>("Grid3DDepthIndicator", n => n.FontSize = 15);
        }
    }

    private static FlowElement[,,] MakeElements(int rows, int columns, int depth)
    {
        var result = new FlowElement[rows, columns, depth];
        for (int z = 0; z < depth; z++)
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < columns; c++)
                    result[r,c,z] = new UIText($"{r},{c},{z}");
        return result;
    }

    private static bool Throws<T>(Action action) where T : Exception
    {
        try { action(); return false; }
        catch (T) { return true; }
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

    private static T? Native<T>(FlowElement element, UIWindow window) where T : FrameworkElement
        => window.NativeWindow?.Content?.XamlRoot is { } root
            ? element.FindLoadedNative(root) as T : null;

    private static IEnumerable<T> Descendants<T>(DependencyObject root) where T : DependencyObject
    {
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            if (child is T match) yield return match;
            foreach (var descendant in Descendants<T>(child)) yield return descendant;
        }
    }

    private static bool Visible(FrameworkElement native)
    {
        if (!native.IsLoaded) return false;
        for (DependencyObject? e = native; e != null; e = VisualTreeHelper.GetParent(e))
            if (e is Microsoft.UI.Xaml.UIElement ui && (ui.Visibility != Visibility.Visible || ui.Opacity == 0))
                return false;
        return true;
    }

    private static bool Interactive(FrameworkElement native)
    {
        for (DependencyObject? e = native; e != null; e = VisualTreeHelper.GetParent(e))
            if (e is Microsoft.UI.Xaml.UIElement ui && !ui.IsHitTestVisible) return false;
        return Visible(native);
    }

    private static List<Grid> VisibleStyled(Grid outer, List<Grid> styled)
        => Descendants<Grid>(outer).Where(g => styled.Contains(g) && Visible(g)).ToList();

    private static bool Near(double a, double b) => Math.Abs(a-b) <= 1.1;
    private static bool NearRect(Rect a, Rect b) =>
        Near(a.X,b.X) && Near(a.Y,b.Y) && Near(a.Width,b.Width) && Near(a.Height,b.Height);
}
