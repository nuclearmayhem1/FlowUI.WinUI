using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Rendering;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Hosting;
using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace FlowUI.WinUI.Tests;

public static class UITreeViewTest
{
    private static TestResult _result = null!;
    private static TestSection _section = null!;
    private static void Check(bool ok, string name) => _section.Assertions.Add(new(name, ok));
    private static async Task Group(string name, Func<Task> action)
    {
        _section = new(name); _result.Sections.Add(_section);
        try { await action(); } catch (Exception e) { Check(false, "Unexpected exception: " + e); }
    }
    private static async Task WaitUntil(Func<bool> condition)
    {
        var watch = Stopwatch.StartNew();
        while (!condition())
        {
            if (watch.ElapsedMilliseconds > 5000) throw new TimeoutException("Tree state did not settle.");
            await Task.Delay(15);
        }
    }
    private static async Task Settle(ContentControl host)
    {
        await Task.Yield(); host.UpdateLayout();
        await Task.Delay(30); host.UpdateLayout();
    }
    private static bool Throws<T>(Action action) where T : Exception
    { try { action(); return false; } catch (T) { return true; } }

    private sealed class RegressionTreeStylesheet : Stylesheet
    {
        public int Icons, Names, Wrong;
        public RegressionTreeStylesheet()
        {
            NativeTagRule<FontIcon>("RegressionFile", icon => { Icons++; icon.FontSize = 23; }, "Verify explicit file tag resolution.");
            NativeTagRule<TextBlock>("ItemName", text => { Names++; text.FontSize = 17; }, "Verify default name tag resolution.");
            NativeTagRule<FontIcon>("regressionfile", _ => Wrong++, "Verify ordinal tag matching.");
            NativeTagRule<Button>("RegressionFile", _ => Wrong++, "Verify native type matching.");
        }
    }

    private static async Task WithMounted(ContentControl host, UITreeView tree,
        Func<TreeView, Task> action, Action? release = null, UIStack? root = null)
    {
        TreeView? native = null;
        tree.Native(n => native = n);
        var previous = host.Content;
        FrameworkElement? mounted = null;
        try
        {
            mounted = root == null ? WinUIRenderer.Mount(tree) : WinUIRenderer.Mount(root);
            host.Content = mounted;
            await WaitUntil(() => native?.IsLoaded == true);
            await Settle(host);
            await action(native!);
        }
        finally
        {
            release?.Invoke();
            host.Content = null;
            try { if (mounted != null) WinUIRenderer.Unmount(mounted); }
            finally { host.Content = previous; }
            await Settle(host);
        }
    }

    public static async Task<TestResult> RunAsync(ContentControl testHost)
    {
        var watch = Stopwatch.StartNew(); _result = new("UITreeView");
        await Group("Hierarchy and paths", () =>
        {
            var tree = new UITreeView(); int added = 0;
            tree.OnItemAdded = _ => added++;
            var file = tree.AddFile("Client/Machine/Scan.zip");
            var folder = tree.GetItem("Client/Machine")!;
            Check(added == 3, "Implicit ancestors notify exactly once");
            Check(tree.Items.Count == 1, "Single root ancestor");
            Check(ReferenceEquals(tree.GetItem("Client/Machine/Scan.zip"), file), "Absolute lookup");
            Check(ReferenceEquals(tree.GetItem("Scan.zip", folder), file), "Relative lookup");
            Check(tree.GetPath(file) == "Client/Machine/Scan.zip", "Path round trip");
            Check(tree.GetPath(null) == "", "Root path empty");
            Check(ReferenceEquals(tree.AddFile("Client/Machine/Scan.zip"), file) && added == 3, "Duplicate insertion idempotent");
            Check(Throws<InvalidOperationException>(() => tree.AddFolder("Client/Machine/Scan.zip")), "Conflicting type rejected");
            Check(tree.GetItem("client") == null, "Ordinal case-sensitive lookup");
            return Task.CompletedTask;
        });
        await Group("Mounted lifecycle and continuation recovery", async () =>
        {
            int initialized = 0, first = 0, opened = 0, closed = 0, selected = 0, more = 0;
            object token = new(); object? received = null;
            TreeView? native = null;
            var tree = new UITreeView
            {
                OnInitialize = c => { initialized++; c.AddFolder("Machine"); return Task.FromResult(new TreeLoadResult(true)); },
                OnFolderOpenedFirst = c => { first++; c.AddFile("One.zip"); c.AddFile("Two.zip"); return Task.FromResult(new TreeLoadResult(false, token)); },
                OnFolderOpened = c => { opened++; return Task.CompletedTask; },
                OnFolderClosed = c => { closed++; return Task.CompletedTask; },
                OnSelectionChanged = c => { selected++; return Task.CompletedTask; },
                OnLoadMore = (c, t) => { more++; received = t; if (more == 1) throw new InvalidOperationException("Test failure"); c.AddFile("Three.zip"); return Task.FromResult(new TreeLoadResult(true)); }
            };
            tree.Native(n => native = n);
            var previous = testHost.Content;
            FrameworkElement? mounted = null;
            try
            {
                mounted = WinUIRenderer.Mount(tree);
                testHost.Content = mounted;
                await WaitUntil(() => native?.IsLoaded == true && tree.GetItem("Machine") != null);
                await Settle(testHost);
                var original = native!;
                Check(tree.IsMounted, "Tree mounted");
                Check(!original.CanDragItems && !original.CanReorderItems && !original.AllowDrop, "Drag disabled by default");
                var folder = tree.GetItem("Machine")!;
                original.Expand(folder);
                await WaitUntil(() => opened == 1);
                await Settle(testHost);
                var file = tree.GetItem("Machine/One.zip")!;
                var continuation = folder.Children.Single(n => n.Content is TreeContinuationData);
                var data = (TreeContinuationData)continuation.Content;
                tree.Select(file); await Settle(testHost);
                Check(ReferenceEquals(tree.SelectedItem, file) && selected == 1, "Selection committed once");
                tree.Select(file); Check(selected == 1, "Repeated selection silent");
                testHost.Content = null; WinUIRenderer.Unmount(mounted); mounted = null;
                await Settle(testHost);
                Check(!tree.IsMounted, "Unmount clears mounted state");
                Check(ElementCompositionPreview.GetElementChildVisual(original) == null, "Guide visual detached");
                Check(ReferenceEquals(tree.GetItem("Machine/One.zip"), file), "Unmount retains file identity");
                mounted = WinUIRenderer.Mount(tree);
                testHost.Content = mounted;
                await WaitUntil(() => native?.IsLoaded == true); await Settle(testHost);
                Check(ReferenceEquals(native, original), "Native tree identity retained");
                Check(initialized == 1 && first == 1, "Remount does not repeat initialization or first load");
                Check(folder.IsExpanded, "Expansion retained");
                Check(ReferenceEquals(tree.SelectedItem, file), "Selection retained");
                Check(selected == 1, "Remount does not notify selection again");
                Check(folder.Children.Contains(continuation), "Continuation identity retained");
                original.Collapse(folder); await Settle(testHost);
                Check(closed == 1, "One collapse notification after remount");
                original.Expand(folder); await Settle(testHost);
                Check(opened == 2 && first == 1, "One regular open notification after remount");
                data.Command.Execute(continuation);
                await WaitUntil(() => data.ErrorMessage != null);
                Check(more == 1 && ReferenceEquals(received, token), "Continuation token retained after remount");
                Check(ReferenceEquals(tree.GetItem("Machine/One.zip"), file), "Failure preserves loaded identity");
                data.Command.Execute(continuation);
                await WaitUntil(() => tree.GetItem("Machine/Three.zip") != null && !folder.Children.Contains(continuation));
                Check(more == 2 && ReferenceEquals(received, token), "Retry uses original token once");
                Check(folder.Children.Count == 3, "Retry completes without duplicate or continuation rows");
                tree.Select(null); await Settle(testHost);
                Check(tree.SelectedItem == null && selected == 2, "Clear selection notifies once");
            }
            finally
            {
                testHost.Content = null;
                try { if (mounted != null) WinUIRenderer.Unmount(mounted); }
                finally { testHost.Content = previous; }
            }
        });
        await Group("Large hierarchy construction", () =>
        {
            var tree = new UITreeView(); int added = 0; tree.OnItemAdded = _ => added++;
            var keys = Enumerable.Range(0, 1000).Select(i => $"Scan{i}.zip").ToArray();
            for (int i = 0; i < 10; i++)
            {
                var folder = tree.AddFolder($"Machine{i}");
                var files = tree.AddFile(keys, folder);
                Check(files.Count == 1000 && folder.Children.Count == 1000, $"Machine{i}: bulk insertion");
                Check(ReferenceEquals(tree.GetItem($"Machine{i}/Scan999.zip"), files[999]), $"Machine{i}: lookup identity");
            }
            Check(added == 10010, "Exactly 10,010 managed nodes added");
            Check(tree.Items.Count == 10, "Ten root folders");
            return Task.CompletedTask;
        });
        await Group("Clone independence", () =>
        {
            var tree = new UITreeView { Indentation = 37, GuideMode = TreeGuideMode.Indentation,
                FileTag = "CustomFile", GuideStyle = new() { Thickness = 3,
                    StrokeDashArray = new Microsoft.UI.Xaml.Media.DoubleCollection { 2, 4 } } };
            var file = tree.AddFile("Folder/One.zip");
            var clone = (UITreeView)tree.Clone();
            Check(!ReferenceEquals(tree.Items, clone.Items), "Clone owns independent native roots");
            Check(clone.Indentation == 37 && clone.GuideMode == tree.GuideMode, "Clone retains guide configuration");
            Check(clone.FileTag == tree.FileTag, "Clone retains native tag");
            Check(!ReferenceEquals(clone.GuideStyle, tree.GuideStyle), "Clone owns guide style");
            Check(clone.GuideStyle.Thickness == 3, "Clone retains guide thickness");
            Check(clone.GuideStyle.StrokeDashArray != null && clone.GuideStyle.StrokeDashArray.SequenceEqual(new double[] { 2, 4 }), "Clone retains dash values");
            Check(!ReferenceEquals(clone.GuideStyle.StrokeDashArray, tree.GuideStyle.StrokeDashArray), "Clone owns dash collection");
            clone.GuideStyle.Thickness = 7;
            Check(tree.GuideStyle.Thickness == 3, "Clone style mutation isolated");
            clone.AddFile("CloneOnly.zip");
            Check(tree.GetItem("CloneOnly.zip") == null, "Clone insertion isolated");
            Check(ReferenceEquals(tree.GetItem("Folder/One.zip"), file), "Original identity preserved");
            Check(clone.SelectedItem == null, "Clone initially unselected");
            return Task.CompletedTask;
        });
        await Group("Selection cancellation and stale context", async () =>
        {
            var gate = new TaskCompletionSource<bool>();
            TreeOperationContext? stale = null;
            bool finished = false, rejected = false;
            int calls = 0;
            var tree = new UITreeView();
            var a = tree.AddFile("A.zip"); var b = tree.AddFile("B.zip");
            tree.OnSelectionChanged = async c =>
            {
                calls++;
                if (!ReferenceEquals(c.Node, a)) return;
                stale = c;
                await gate.Task;
                try { _ = c.Items; }
                catch (OperationCanceledException) { rejected = true; }
                finally { finished = true; }
            };
            await WithMounted(testHost, tree, async native =>
            {
                tree.Select(a);
                await WaitUntil(() => stale != null);
                tree.Select(b);
                Check(stale!.CancellationToken.IsCancellationRequested, "New selection cancels previous operation");
                Check(ReferenceEquals(tree.SelectedItem, b), "New selection authoritative");
                gate.TrySetResult(true);
                await WaitUntil(() => finished); await Settle(testHost);
                Check(rejected, "Cancelled context rejects access");
                Check(calls == 2, "Exactly two selection operations");
                Check(ReferenceEquals(tree.SelectedItem, b), "Late completion preserves new selection");
                Check(!tree.Items.Any(n => n.Content is TreeContinuationData), "Cancellation produces no error row");
            }, () => gate.TrySetResult(true));
        });
        await Group("Concurrent folder operations and removed context", async () =>
        {
            var gate = new TaskCompletionSource<bool>();
            TreeOperationContext? pending = null;
            int firstA = 0, firstB = 0;
            bool finished = false, rejected = false;
            var tree = new UITreeView();
            var a = tree.AddFolder("A"); var b = tree.AddFolder("B");
            tree.OnFolderOpenedFirst = async c =>
            {
                if (ReferenceEquals(c.Node, a))
                {
                    firstA++; pending = c;
                    await gate.Task;
                    try { c.AddFile("Late.zip"); }
                    catch (OperationCanceledException) { rejected = true; }
                    finally { finished = true; }
                }
                else { firstB++; c.AddFile("Ready.zip"); }
                return new TreeLoadResult(true);
            };
            await WithMounted(testHost, tree, async native =>
            {
                native.Expand(a); await WaitUntil(() => pending != null);
                native.Collapse(a); native.Expand(a); await Settle(testHost);
                Check(firstA == 1, "Reopening does not overlap population");
                native.Expand(b); await WaitUntil(() => tree.GetItem("B/Ready.zip") != null);
                Check(firstB == 1 && !finished, "Independent folder completes while first is pending");
                tree.Items.Remove(a);
                gate.TrySetResult(true); await WaitUntil(() => finished); await Settle(testHost);
                Check(rejected, "Detached node rejects stale context mutation");
                Check(tree.GetItem("A") == null, "Late completion does not resurrect removed folder");
                Check(tree.GetItem("B/Ready.zip") != null, "Unrelated folder preserved");
            }, () => gate.TrySetResult(true));
        });
        await Group("Native stylesheet realization lifecycle", async () =>
        {
            var tree = new UITreeView { FileTag = "RegressionFile" };
            tree.AddFile("One.zip");
            var style = new RegressionTreeStylesheet();
            var root = new UIStack().Stylesheet(style);
            root.Add(tree);
            await WithMounted(testHost, tree, async native =>
            {
                await WaitUntil(() => style.Icons > 0 && style.Names > 0);
                Check(style.Icons > 0, "Custom file tag resolved");
                Check(style.Names > 0, "Default item name tag resolved");
                Check(style.Wrong == 0, "Native tag matching is ordinal and type-specific");
            }, root: root);
            var before = style.Icons;
            await WithMounted(testHost, tree, async native =>
            {
                await WaitUntil(() => style.Icons > before);
                Check(style.Icons > before, "Native presentation styled again on remount");
                Check(style.Wrong == 0, "Remount preserves tag matching");
            }, root: root);
        });
        await Group("Root continuation and selection recovery", async () =>
        {
            var tree = new UITreeView();
            int loads = 0, selections = 0;
            tree.OnInitialize = c => { c.AddFile("A.zip"); return Task.FromResult(new TreeLoadResult(false, 42)); };
            tree.OnLoadMore = (c, token) =>
            {
                loads++;
                Check(c.Node == null && c.Path == "", "Root continuation context");
                Check(Equals(token, 42), "Root continuation token retained");
                if (loads == 1) throw new InvalidOperationException("Root page failed");
                c.AddFile("B.zip");
                return Task.FromResult(new TreeLoadResult(true));
            };
            tree.OnSelectionChanged = c =>
            {
                if (++selections == 1) throw new InvalidOperationException("Root selection failed");
                return Task.CompletedTask;
            };
            await WithMounted(testHost, tree, async native =>
            {
                await WaitUntil(() => tree.GetItem("A.zip") != null && tree.Items.Any(n => n.Content is TreeContinuationData d && !d.Loading));
                var row = tree.Items.Single(n => n.Content is TreeContinuationData);
                var data = (TreeContinuationData)row.Content;
                data.Command.Execute(row);
                await WaitUntil(() => data.ErrorMessage != null);
                Check(tree.GetItem("A.zip") != null, "Root failure preserves first page");
                data.Command.Execute(row);
                await WaitUntil(() => tree.GetItem("B.zip") != null && !tree.Items.Contains(row));
                Check(loads == 2, "Root continuation retries once");
                tree.Select(tree.GetItem("A.zip"));
                await WaitUntil(() => tree.Items.Any(n => n.Content is TreeContinuationData d && d.ErrorMessage != null));
                var error = tree.Items.Single(n => n.Content is TreeContinuationData);
                Check(tree.Items.IndexOf(error) == tree.Items.IndexOf(tree.GetItem("A.zip")!) + 1, "Root selection error adjacent to file");
                ((TreeContinuationData)error.Content).Command.Execute(error);
                await WaitUntil(() => !tree.Items.Contains(error));
                Check(selections == 2, "Root selection retry succeeds");
                Check(ReferenceEquals(tree.SelectedItem, tree.GetItem("A.zip")), "Root selection preserved");
            });
        });
        watch.Stop(); _result.Duration = watch.Elapsed; return _result;
    }
}
