using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Rendering;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using FlowUI.WinUI.Templates;
using WrapPanel = CommunityToolkit.WinUI.Controls.WrapPanel;

namespace FlowUI.WinUI.Tests;

public static class FlowUIOmnibusTest
{
    public static async Task<TestResult> RunAsync(ContentControl host)
    {
        var stopwatch = Stopwatch.StartNew();
        var report = new TestResult("FlowUI Omnibus");
        TestSection? section = null;
        int passed = 0;
        int failed = 0;

        var previousMode = WinUIRenderer.ErrorMode;

        void Check(string name, bool condition)
        {
            if (section == null)
                Section("General");
            section!.Assertions.Add(new TestAssertion(name, condition));
            if (condition)
            {
                passed++;
                Debug.WriteLine($"[PASS] {name}");
            }
            else
            {
                failed++;
                Debug.WriteLine($"[FAIL] {name}");
            }
        }

        void ExpectException(string name, Action action)
        {
            try
            {
                action();
                Check(name, false);
            }
            catch (InvalidOperationException)
            {
                Check(name, true);
            }
        }

        void ExpectTypedException<T>(string name, Action action)
    where T : Exception
        {
            try
            {
                action();
                Check(name, false);
            }
            catch (T)
            {
                Check(name, true);
            }
        }

        void Section(string name)
        {
            section = new TestSection(name);
            report.Sections.Add(section);
            Debug.WriteLine("");
            Debug.WriteLine($"========== {name} ==========");
        }

        UIText Broken() => new UIText("Broken").Native(x =>
        {
            throw new InvalidOperationException("Intentional rendering failure.");
        });

        var testMounts = new Dictionary<FrameworkElement, Border>();

        T MountNative<T>(FlowUI.WinUI.Core.UIElement element)
            where T : FrameworkElement
        {
            var mount = (Border)WinUIRenderer.Mount(element);

            if (mount.Child is not T native)
            {
                WinUIRenderer.Unmount(mount);

                throw new InvalidOperationException(
                    $"Expected native representation of type {typeof(T).Name}.");
            }

            testMounts.Add(native, mount);

            return native;
        }

        void UnmountNative(FrameworkElement native)
        {
            if (testMounts.Remove(native, out var mount))
                WinUIRenderer.Unmount(mount);
        }

        void Mount(FlowUI.WinUI.Core.UIElement element)
        {
            if (host.Content is FrameworkElement previous)
                WinUIRenderer.Unmount(previous);

            host.Content = WinUIRenderer.Mount(element);
        }

        Panel NativePanel() => (Panel)((Border)host.Content!).Child;

        string NativeOrder() => string.Join(",",
            NativePanel().Children.OfType<TextBlock>().Select(x => x.Text));

        Task FlushDispatcher()
        {
            var completion = new TaskCompletionSource<bool>();

            if (!DispatcherQueue.GetForCurrentThread().TryEnqueue(() =>
                completion.SetResult(true)))
            {
                completion.SetException(
                    new InvalidOperationException("Dispatcher unavailable."));
            }

            return completion.Task;
        }

        Debug.WriteLine("");
        Debug.WriteLine("========================================");
        Debug.WriteLine("        FLOWUI OMNIBUS TEST");
        Debug.WriteLine("========================================");

        try
        {
            WinUIRenderer.ErrorMode = RenderErrorMode.Show;

            // ========================================
            // PARENT TRACKING
            // ========================================

            Section("Parent tracking");

            {
                var root = new UIStack();
                var child = new UIText("Child");

                root.Add(child);

                Check("Parent assigned", child.Parent == root);
                Check("Child registered", root.Children.Contains(child));

                child.Remove();

                Check("Parent cleared", child.Parent == null);
                Check("Child removed", root.Children.Count == 0);

                var first = new UIText("First");
                var second = new UIText("Second");

                root.Add(first);
                root.Add(second);
                root.Clear();

                Check("Clear empties collection", root.Children.Count == 0);
                Check("Clear resets first parent", first.Parent == null);
                Check("Clear resets second parent", second.Parent == null);
            }

            // ========================================
            // OWNERSHIP VALIDATION
            // ========================================

            Section("Ownership validation");

            {
                var first = new UIStack();
                var second = new UIStack();
                var child = new UIText("Child");

                first.Add(child);

                ExpectException("Duplicate ownership rejected", () =>
                    second.Add(child));

                ExpectException("Duplicate instance rejected", () =>
                    first.Add(child));

                Check("Original ownership preserved", child.Parent == first);
                Check("Destination unchanged", second.Children.Count == 0);

                ExpectException("Self-reference rejected", () =>
                    first.Add(first));

                first.Add(second);

                ExpectException("Circular reference rejected", () =>
                    second.Add(first));
            }

            // ========================================
            // NAMING AND DYNAMIC MEMBERS
            // ========================================

            Section("Naming and dynamic members");

            {
                var root = new UIStack();
                dynamic ui = root;

                var greeting = new UIText("Hello");

                ui.greeting = greeting;

                Check("Dynamic assignment", root.Children.Count == 1);
                Check("Name assigned", greeting.Name == "greeting");
                Check("Indexer lookup", root["greeting"] == greeting);
                Check("Dynamic lookup", ReferenceEquals(ui.greeting, greeting));

                ui.greeting = new UIText("Replacement");

                Check("Named replacement count", root.Children.Count == 1);
                Check("Old parent cleared", greeting.Parent == null);
                Check("Replacement text",
                    ((UIText)root["greeting"]!).Text.Value == "Replacement");

                var duplicate = new UIText("Duplicate")
                {
                    Name = "greeting"
                };

                ExpectException("Duplicate name rejected", () =>
                    root.Add(duplicate));

                var other = new UIText("Other")
                {
                    Name = "other"
                };

                root.Add(other);

                ExpectException("Duplicate rename rejected", () =>
                    other.Name = "greeting");

                Check("Failed rename preserves name", other.Name == "other");

                other.Name = null;

                Check("Old name released", root["other"] == null);

                root.Add(new UIText("Anonymous"));
                root.Add(new UIText("Anonymous"));

                Check("Anonymous siblings allowed", root.Children.Count == 4);
                Check("Missing indexer returns null", root["missing"] == null);

                var nested = new UIStack();

                ui.nested = nested;
                ui.nested.title = new UIText("Nested");

                Check("Nested dynamic assignment",
                    ((UIText)nested["title"]!).Text.Value == "Nested");

                var owned = new UIText("Owned")
                {
                    Name = "original"
                };

                var owner = new UIStack();
                owner.Add(owned);

                ExpectException("Invalid dynamic assignment rejected", () =>
                {
                    ui.stolen = owned;
                });

                Check("Failed assignment preserves name",
                    owned.Name == "original");

                Check("Failed assignment preserves owner",
                    owned.Parent == owner);
            }

            // ========================================
            // REPARENTING
            // ========================================

            Section("Reparenting");

            {
                var first = new UIStack();
                var second = new UIStack();
                var subtree = new UIStack();
                var child = new UIText("Child");

                subtree.Add(child);
                first.Add(subtree);

                subtree.Remove();
                second.Add(subtree);

                Check("Subtree reparented", subtree.Parent == second);
                Check("Descendant ownership preserved", child.Parent == subtree);
                Check("Source emptied", first.Children.Count == 0);
                Check("Destination populated", second.Children.Count == 1);
            }

            // ========================================
            // BASIC RENDERING
            // ========================================

            Section("Basic rendering");

            {
                var root = new UIStack();

                root.Add(new UIText("Text"));
                root.Add(new UIButton("Button"));
                root.Add(new UIExpander());
                root.Add(new UIToggle());
                root.Add(new UISlider());
                root.Add(new UIProgress());
                root.Add(new UI<CalendarView>());

                Mount(root);

                var children = NativePanel().Children;

                Check("Seven components rendered", children.Count == 7);
                Check("UIText renders TextBlock", children[0] is TextBlock);
                Check("UIButton renders Button", children[1] is Button);
                Check("UIExpander renders Expander", children[2] is Expander);
                Check("UIToggle renders ToggleSwitch", children[3] is ToggleSwitch);
                Check("UISlider renders Slider", children[4] is Slider);
                Check("UIProgress renders ProgressBar", children[5] is ProgressBar);
                Check("Generic native fallback", children[6] is CalendarView);
            }

            // ========================================
            // UIWRAP
            // ========================================

            Section("UIWrap");

            {
                var root = new UIWrap();

                Check("UIWrap default orientation",
                    root.Orientation.Value == UIOrientation.Vertical);

                var first = new UIText("A");
                var second = new UIText("B");
                var third = new UIText("C");

                root.Add(first);
                root.Add(third);

                root.Native(x =>
                {
                    x.HorizontalSpacing = 8;
                    x.VerticalSpacing = 12;
                    x.Padding = new Thickness(4);
                });

                var native = MountNative<WrapPanel>(root);

                string Order() => string.Join(",",
                    native.Children.OfType<TextBlock>().Select(x => x.Text));

                Check("UIWrap native orientation",
                    native.Orientation == Orientation.Vertical);

                Check("UIWrap initial child order",
                    Order() == "A,C");

                Check("UIWrap native styling",
                    native.HorizontalSpacing == 8 &&
                    native.VerticalSpacing == 12 &&
                    native.Padding.Left == 4);

                var firstNative = native.Children[0];

                root.Orientation.Value = UIOrientation.Horizontal;

                Check("UIWrap reactive orientation",
                    native.Orientation == Orientation.Horizontal);

                Check("UIWrap orientation preserves child identity",
                    ReferenceEquals(firstNative, native.Children[0]));

                root.Children.Insert(1, second);

                Check("UIWrap child insertion",
                    Order() == "A,B,C");

                root.Children.Move(0, 2);

                Check("UIWrap child movement",
                    Order() == "B,C,A");

                Check("UIWrap movement preserves child identity",
                    ReferenceEquals(firstNative, native.Children[2]));

                second.Remove();

                Check("UIWrap child removal",
                    Order() == "C,A");

                bool visible = false;

                root.Add(new UIText("Conditional").When(() => visible));

                Check("UIWrap excludes ineligible child",
                    Order() == "C,A");

                visible = true;
                root.InvalidateConditions();

                Check("UIWrap includes eligible child",
                    Order() == "C,A,Conditional");

                visible = false;
                root.InvalidateConditions();

                Check("UIWrap removes ineligible child",
                    Order() == "C,A");

                var clone = (UIWrap)root.Clone();

                Check("UIWrap clone preserves orientation",
                    clone.Orientation.Value == UIOrientation.Horizontal);

                Check("UIWrap clone preserves composition",
                    clone.Children.Count == root.Children.Count);

                Check("UIWrap clone has independent children",
                    !ReferenceEquals(clone.Children[0], root.Children[0]));

                root.Clear();

                Check("UIWrap native collection cleared",
                    native.Children.Count == 0);

                UnmountNative(native);

                root.Orientation.Value = UIOrientation.Vertical;

                Check("UIWrap releases orientation subscription",
                    native.Orientation == Orientation.Horizontal);
            }

            // ========================================
            // PROPERTY SYNCHRONIZATION
            // ========================================

            Section("Property synchronization");

            {
                var root = new UIStack();

                var text = new UIText("Before");
                var button = new UIButton("Before");
                var expander = new UIExpander();
                var toggle = new UIToggle();
                var slider = new UISlider();
                var progress = new UIProgress();

                root.Add(text);
                root.Add(button);
                root.Add(expander);
                root.Add(toggle);
                root.Add(slider);
                root.Add(progress);

                Mount(root);

                text.Text.Value = "After";
                button.Text.Value = "After";
                expander.Header.Value = "Updated";
                expander.IsExpanded.Value = true;
                toggle.IsOn.Value = true;
                slider.Minimum.Value = 0;
                slider.Maximum.Value = 100;
                slider.Value.Value = 50;
                progress.Value.Value = 75;
                root.Orientation.Value = UIOrientation.Horizontal;

                var children = NativePanel().Children;

                Check("Text synchronization",
                    ((TextBlock)children[0]).Text == "After");

                Check("Button synchronization",
                    Equals(((Button)children[1]).Content, "After"));

                Check("Expander header synchronization",
                    Equals(((Expander)children[2]).Header, "Updated"));

                Check("Expander state synchronization",
                    ((Expander)children[2]).IsExpanded);

                Check("Toggle synchronization",
                    ((ToggleSwitch)children[3]).IsOn);

                Check("Slider synchronization",
                    ((Slider)children[4]).Value == 50);

                Debug.WriteLine($"FlowUI progress: {progress.Value.Value}");
                Debug.WriteLine($"Native progress: {((ProgressBar)children[5]).Value}");

                Check("Progress synchronization",
                    ((ProgressBar)children[5]).Value == 75);

                progress.IsIndeterminate.Value = true;

                Check("Indeterminate synchronization",
                    ((ProgressBar)children[5]).IsIndeterminate);

                Check("Orientation synchronization",
                    ((StackPanel)NativePanel()).Orientation ==
                    Orientation.Horizontal);

                ((ToggleSwitch)children[3]).IsOn = false;

                Check("Reverse toggle synchronization", !toggle.IsOn.Value);

                ((Slider)children[4]).Value = 25;

                Check("Reverse slider synchronization", slider.Value.Value == 25);
            }

            // ========================================
            // COLLECTION SYNCHRONIZATION
            // ========================================

            Section("Collection synchronization");

            {
                var root = new UIStack();

                var first = new UIText("A");
                var second = new UIText("B");
                var third = new UIText("C");

                root.Add(first);
                root.Add(third);

                Mount(root);

                Check("Initial order", NativeOrder() == "A,C");

                root.Children.Insert(1, second);

                Check("Insertion order", NativeOrder() == "A,B,C");

                root.Children.Move(0, 2);

                Check("Movement order", NativeOrder() == "B,C,A");

                root.Children[1] = new UIText("D");

                Check("Replacement order", NativeOrder() == "B,D,A");
                Check("Replaced element detached", third.Parent == null);

                second.Remove();

                Check("Removal order", NativeOrder() == "D,A");

                root.Clear();

                Check("Native collection cleared", NativePanel().Children.Count == 0);
                Check("Logical collection cleared", root.Children.Count == 0);
            }

            // ========================================
            // LIFECYCLE AND CLEANUP
            // ========================================

            Section("Lifecycle and cleanup");

            {
                var root = new UIStack();
                var greeting = new UIText("Original");

                root.Add(greeting);

                Mount(root);

                var oldControl = (TextBlock)NativePanel().Children[0];

                greeting.Remove();
                greeting.Text.Value = "Ghost";

                Check("Removed control unsubscribed",
                    oldControl.Text == "Original");

                root.Add(greeting);

                var newControl = (TextBlock)NativePanel().Children[0];

                greeting.Text.Value = "Reincarnated";

                Check("Reinserted control reactive",
                    newControl.Text == "Reincarnated");

                Check("Old control remains unsubscribed",
                    oldControl.Text == "Original");

                var oldPanel = NativePanel();

                WinUIRenderer.Unmount((Border)host.Content!);
                host.Content = null;

                greeting.Text.Value = "Unmounted";
                root.Add(new UIText("New child"));

                Check("Unmounted property subscription removed",
                    newControl.Text == "Reincarnated");

                Check("Unmounted collection subscription removed",
                    oldPanel.Children.Count == 0);

                Mount(root);

                Check("Remount reflects current state",
                    NativeOrder() == "Unmounted,New child");

                greeting.Text.Value = "Alive again";

                Check("Remount restores reactivity",
                    NativeOrder() == "Alive again,New child");
            }

            // ========================================
            // LIVE REPARENTING
            // ========================================

            Section("Live reparenting");

            {
                var root = new UIStack();
                var first = new UIStack();
                var second = new UIStack();
                var greeting = new UIText("Moving");

                first.Add(greeting);

                root.Add(first);
                root.Add(second);

                Mount(root);

                var nativeFirst = (Panel)NativePanel().Children[0];
                var nativeSecond = (Panel)NativePanel().Children[1];

                greeting.Remove();
                second.Add(greeting);

                greeting.Text.Value = "Relocated";

                Check("Source representation removed",
                    nativeFirst.Children.Count == 0);

                Check("Destination representation created",
                    nativeSecond.Children.Count == 1);

                Check("Relocated element reactive",
                    ((TextBlock)nativeSecond.Children[0]).Text == "Relocated");
            }

            // ========================================
            // ROOT ERROR POLICIES
            // ========================================

            Section("Root error policies");

            {
                foreach (RenderErrorMode mode in Enum.GetValues<RenderErrorMode>())
                {
                    WinUIRenderer.ErrorMode = mode;

                    var mount = (Border)WinUIRenderer.Mount(Broken());
                    var control = mount.Child;

                    bool correct = mode switch
                    {
                        RenderErrorMode.Show =>
                            control is InfoBar { IsClosable: false, IsOpen: true },

                        RenderErrorMode.Closable =>
                            control is InfoBar { IsClosable: true, IsOpen: true },

                        RenderErrorMode.Hide =>
                            control is Border { Visibility: Visibility.Collapsed },

                        RenderErrorMode.Skip =>
                            control == null,

                        RenderErrorMode.DeferredDelete =>
                            control == null,

                        _ => false
                    };

                    Check($"Root policy: {mode}", correct);

                    WinUIRenderer.Unmount(mount);
                }
            }

            // ========================================
            // SHOW, CLOSABLE AND HIDE
            // ========================================

            Section("Placeholder error policies");

            {
                foreach (var mode in new[]
                {
                RenderErrorMode.Show,
                RenderErrorMode.Closable,
                RenderErrorMode.Hide
            })
                {
                    WinUIRenderer.ErrorMode = mode;

                    var root = new UIStack();
                    var broken = Broken();

                    root.Add(new UIText("Before"));

                    Mount(root);

                    root.Add(broken);
                    root.Add(new UIText("After"));

                    Check($"{mode}: logical count", root.Children.Count == 3);
                    Check($"{mode}: native count", NativePanel().Children.Count == 3);
                    Check($"{mode}: parent retained", broken.Parent == root);

                    var representation = NativePanel().Children[1];

                    if (mode == RenderErrorMode.Show)
                    {
                        Check("Show: error representation",
                            representation is InfoBar { IsClosable: false });
                    }

                    if (mode == RenderErrorMode.Closable)
                    {
                        Check("Closable: error representation",
                            representation is InfoBar { IsClosable: true });

                        ((InfoBar)representation).IsOpen = false;

                        Check("Closable: logical element retained",
                            broken.Parent == root);

                        Check("Closable: native placeholder retained",
                            NativePanel().Children.Count == 3);
                    }

                    if (mode == RenderErrorMode.Hide)
                    {
                        Check("Hide: collapsed representation",
                            representation is Border
                            {
                                Visibility: Visibility.Collapsed
                            });
                    }

                    broken.Remove();

                    Check($"{mode}: placeholder removed",
                        NativePanel().Children.Count == 2);
                }
            }

            // ========================================
            // SKIP
            // ========================================

            Section("Skip");

            {
                WinUIRenderer.ErrorMode = RenderErrorMode.Skip;

                var root = new UIStack();
                var broken = Broken();

                root.Add(new UIText("A"));
                root.Add(new UIText("B"));
                root.Add(new UIText("C"));

                Mount(root);

                root.Children.Insert(1, broken);

                Check("Skip retains logical element", root.Children.Count == 4);
                Check("Skip omits native element", NativePanel().Children.Count == 3);
                Check("Skip retains parent", broken.Parent == root);

                root.Children.Move(3, 0);

                Check("Move across skipped element", NativeOrder() == "C,A,B");

                root.Children.Move(2, 3);

                Check("Move skipped element", NativeOrder() == "C,A,B");

                root.Children.Insert(3, new UIText("D"));

                Check("Insert beside skipped element", NativeOrder() == "C,A,B,D");

                broken.Remove();

                Check("Remove skipped element", NativeOrder() == "C,A,B,D");
                Check("Skipped parent cleared", broken.Parent == null);

                root.Children[1] = new UIText("Replacement");

                Check("Rendered to rendered", NativeOrder() == "C,Replacement,B,D");

                root.Children[1] = Broken();

                Check("Rendered to skipped", NativeOrder() == "C,B,D");

                root.Children[1] = Broken();

                Check("Skipped to skipped", NativeOrder() == "C,B,D");

                root.Children[1] = new UIText("Returned");

                Check("Skipped to rendered", NativeOrder() == "C,Returned,B,D");

                root.Add(Broken());
                root.Clear();

                Check("Clear divergent logical collection", root.Children.Count == 0);
                Check("Clear divergent native collection", NativePanel().Children.Count == 0);
            }

            // ========================================
            // INITIAL SKIP
            // ========================================

            Section("Initial Skip");

            {
                WinUIRenderer.ErrorMode = RenderErrorMode.Skip;

                var root = new UIStack();
                var broken = Broken();

                root.Add(new UIText("Before"));
                root.Add(broken);
                root.Add(new UIText("After"));

                Mount(root);

                Check("Initial logical count", root.Children.Count == 3);
                Check("Initial native count", NativePanel().Children.Count == 2);
                Check("Initial native order", NativeOrder() == "Before,After");
                Check("Initial parent retained", broken.Parent == root);
            }

            // ========================================
            // DEFERRED DELETE
            // ========================================

            Section("DeferredDelete");

            {
                WinUIRenderer.ErrorMode = RenderErrorMode.DeferredDelete;

                var root = new UIStack();
                var broken = Broken();

                root.Add(new UIText("Before"));
                root.Add(new UIText("After"));

                Mount(root);

                root.Add(broken);

                Check("Deletion is deferred", root.Children.Count == 3);
                Check("Immediate native omission", NativePanel().Children.Count == 2);
                Check("Immediate parent retained", broken.Parent == root);

                root.Children.Move(2, 0);

                await FlushDispatcher();

                Check("Deferred logical removal", root.Children.Count == 2);
                Check("Deferred native count", NativePanel().Children.Count == 2);
                Check("Deferred parent cleared", broken.Parent == null);
                Check("Movement preserves deletion request",
                    NativeOrder() == "Before,After");
            }

            // ========================================
            // INITIAL DEFERRED DELETE
            // ========================================

            Section("Initial DeferredDelete");

            {
                WinUIRenderer.ErrorMode = RenderErrorMode.DeferredDelete;

                var root = new UIStack();
                var broken = Broken();

                root.Add(new UIText("Before"));
                root.Add(broken);
                root.Add(new UIText("After"));

                Mount(root);

                Check("Initial deletion deferred", root.Children.Count == 3);

                await FlushDispatcher();

                Check("Initial deferred removal", root.Children.Count == 2);
                Check("Initial deferred parent cleared", broken.Parent == null);
                Check("Initial deferred native order",
                    NativeOrder() == "Before,After");
            }

            // ========================================
            // DEFERRED REPLACEMENT
            // ========================================

            Section("Deferred replacement");

            {
                WinUIRenderer.ErrorMode = RenderErrorMode.DeferredDelete;

                var root = new UIStack();
                var original = new UIText("Original");
                var broken = Broken();

                root.Add(new UIText("Before"));
                root.Add(original);
                root.Add(new UIText("After"));

                Mount(root);

                root.Children[1] = broken;

                Check("Original detached immediately", original.Parent == null);
                Check("Failed replacement retained temporarily", broken.Parent == root);

                await FlushDispatcher();

                Check("Failed replacement removed", root.Children.Count == 2);
                Check("Failed replacement detached", broken.Parent == null);
                Check("Deferred replacement native order",
                    NativeOrder() == "Before,After");
            }

            // ========================================
            // DEFERRED OWNERSHIP PROTECTION
            // ========================================

            Section("Deferred ownership protection");

            {
                WinUIRenderer.ErrorMode = RenderErrorMode.DeferredDelete;

                var root = new UIStack();
                var destination = new UIStack();
                var broken = Broken();

                root.Add(new UIText("Before"));

                Mount(root);

                root.Add(broken);

                broken.Remove();
                destination.Add(broken);

                await FlushDispatcher();

                Check("Reparented element protected", broken.Parent == destination);
                Check("Destination retains element", destination.Children.Count == 1);
                Check("Source remains correct", root.Children.Count == 1);
            }

            // ========================================
            // SAME-PARENT REINSERTION
            // ========================================

            Section("Same-parent reinsertion");

            {
                WinUIRenderer.ErrorMode = RenderErrorMode.DeferredDelete;

                var root = new UIStack();
                var broken = Broken();

                root.Add(new UIText("Before"));

                Mount(root);

                root.Add(broken);
                broken.Remove();

                WinUIRenderer.ErrorMode = RenderErrorMode.Skip;

                root.Add(broken);

                await FlushDispatcher();

                Check("Outdated deletion cancelled", root.Children.Count == 2);
                Check("Reinserted parent retained", broken.Parent == root);
                Check("Reinserted element remains skipped",
                    NativePanel().Children.Count == 1);
            }

            // ========================================
            // TRANSACTIONAL FAILURE ISOLATION
            // ========================================

            Section("Transactional failure isolation");

            {
                WinUIRenderer.ErrorMode = RenderErrorMode.Show;

                var root = new UIStack();
                var healthy = new UIText("Healthy");
                var orphan = new UIText("Orphan");

                TextBlock? orphanControl = null;

                orphan.Native(x => orphanControl = x);

                var broken = new UIStack().Native(x =>
                {
                    throw new InvalidOperationException("Container rendering failure.");
                });

                broken.Add(orphan);

                root.Add(healthy);
                root.Add(broken);
                root.Add(new UIText("After"));

                Mount(root);

                healthy.Text.Value = "Still alive";
                orphan.Text.Value = "Ghost";

                Check("Healthy sibling reactive",
                    ((TextBlock)NativePanel().Children[0]).Text == "Still alive");

                Check("Failed subtree control was created", orphanControl != null);

                Check("Failed subtree subscription cleaned",
                    orphanControl?.Text == "Orphan");

                Check("Failed container represented by error",
                    NativePanel().Children[1] is InfoBar);

                Check("Healthy trailing sibling preserved",
                    ((TextBlock)NativePanel().Children[2]).Text == "After");

                Check("Failed logical subtree retained", orphan.Parent == broken);
                Check("Logical count preserved", root.Children.Count == 3);
                Check("Native count preserved", NativePanel().Children.Count == 3);
            }

            // ========================================
            // EXISTING MOUNT PRESERVATION
            // ========================================

            Section("Existing mount preservation");

            {
                WinUIRenderer.ErrorMode = RenderErrorMode.Show;

                var greeting = new UIText("Alive");
                var control = MountNative<TextBlock>(greeting);

                var failure = WinUIRenderer.Mount(Broken());

                greeting.Text.Value = "Still alive";

                Check("Independent mount survives failure",
                    control.Text == "Still alive");

                Check("Independent failure recovered", failure is Border { Child: InfoBar });

                UnmountNative(control);

                if (failure != null)
                    WinUIRenderer.Unmount(failure);
            }

            // ========================================
            // MULTIPLE MOUNTING
            // ========================================

            Section("Multiple mounting");

            {
                var greeting = new UIText("Hello");

                var first = MountNative<TextBlock>(greeting);
                var second = MountNative<TextBlock>(greeting);

                greeting.Text.Value = "Multiplied";

                Check("First representation reactive", first.Text == "Multiplied");
                Check("Second representation reactive", second.Text == "Multiplied");
                Check("Representations independent", !ReferenceEquals(first, second));

                UnmountNative(first);

                greeting.Text.Value = "Survivor";

                Check("First representation unsubscribed", first.Text == "Multiplied");
                Check("Second representation survives", second.Text == "Survivor");

                UnmountNative(second);

                greeting.Text.Value = "Ghost";

                Check("First remains unsubscribed", first.Text == "Multiplied");
                Check("Second representation unsubscribed", second.Text == "Survivor");
            }

            // ========================================
            // DEFERRED DELETE AFTER UNMOUNT
            // ========================================

            Section("DeferredDelete after unmount");

            {
                WinUIRenderer.ErrorMode = RenderErrorMode.DeferredDelete;

                var root = new UIStack();
                var broken = Broken();

                root.Add(new UIText("Healthy"));

                var control = WinUIRenderer.Mount(root)!;

                root.Add(broken);

                Check("Deletion pending before unmount", root.Children.Count == 2);

                WinUIRenderer.Unmount(control);

                await FlushDispatcher();

                Check("Deletion survives unmount", root.Children.Count == 1);
                Check("Deferred parent cleared after unmount", broken.Parent == null);

                WinUIRenderer.ErrorMode = RenderErrorMode.Show;
            }

            // ========================================
            // REDUNDANT PROPERTY NOTIFICATIONS
            // ========================================

            Section("Redundant property notifications");

            {
                var greeting = new UIText("Hello");

                int notifications = 0;

                greeting.PropertyChanged += (_, _) => notifications++;

                greeting.Text.Value = "Hello";
                greeting.Text.Value = "Updated";
                greeting.Text.Value = "Updated";
                greeting.Text.Value = "Hello";
                greeting.Text.Value = "Hello";

                Check("Redundant notifications suppressed", notifications == 2);
            }

            // ========================================
            // CALLBACK FEEDBACK LOOPS
            // ========================================

            Section("Callback feedback loops");

            {
                var toggle = new UIToggle();

                int callbacks = 0;

                toggle.OnToggled = _ => callbacks++;

                var control = MountNative<ToggleSwitch>(toggle);

                toggle.IsOn.Value = true;

                Check("Programmatic toggle callback suppressed", callbacks == 0);
                Check("Programmatic toggle synchronized", control.IsOn);

                control.IsOn = false;

                Check("Native toggle callback invoked once", callbacks == 1);
                Check("Native toggle synchronized", !toggle.IsOn.Value);

                UnmountNative(control);
            }

            // ========================================
            // SLIDER RANGE COERCION
            // ========================================

            Section("Slider range coercion");

            {
                var slider = new UISlider();
                slider.Minimum.Value = 0;
                slider.Maximum.Value = 100;
                slider.Value.Value = 75;

                int callbacks = 0;

                slider.OnEdited = _ => callbacks++;

                var control = MountNative<Slider>(slider);

                slider.Maximum.Value = 50;

                Check("Logical slider value clamped", slider.Value.Value == 50);
                Check("Native slider value clamped", control.Value == 50);
                Check("Slider coercion callback suppressed", callbacks == 0);

                UnmountNative(control);
            }

            Section("Inline native bindings");

            {
                var element = new UI<Slider>(
                    "Slider",
                    ("Position", x => x.Value, 25.0));

                dynamic access = element;
                UIProperty<double> position = access.Position;

                Check("Inline binding exposes typed logical property",
                    position.Value == 25);

                var native = MountNative<Slider>(element);

                Check("Inline binding initializes native property",
                    native.Value == 25);

                position.Value = 40;

                Check("Inline binding logical to native",
                    native.Value == 40);

                native.Value = 60;

                Check("Inline binding native to logical",
                    position.Value == 60);

                position.Value = 150;

                Check("Inline binding reconciles native coercion",
                    position.Value == native.Value &&
                    native.Value == native.Maximum);

                UnmountNative(native);

                position.Value = 30;

                Check("Inline binding releases logical subscription",
                    native.Value == 100);

                native.Value = 10;

                Check("Inline binding releases native subscription",
                    position.Value == 30);

                var remounted = MountNative<Slider>(element);

                Check("Inline binding preserves state on remount",
                    remounted.Value == 30);

                UnmountNative(remounted);
            }

            {
                var element = new UI<TextBox>(
                    "Input",
                    ("Content", x => x.Text))
                    .Native(x => x.Text = "Initial");

                dynamic access = element;
                UIProperty<string> content = access.Content;

                var native = MountNative<TextBox>(element);

                Check("Inline binding adopts configured native value",
                    content.Value == "Initial");

                native.Text = "Edited";

                Check("Inline binding observes native text changes",
                    content.Value == "Edited");

                content.Value = "Assigned";

                Check("Inline binding updates native text",
                    native.Text == "Assigned");

                UnmountNative(native);
            }

            {
                var root = new UIStack(name: "Root")
    {
        new UIStack(name: "Settings")
        {
            new UI<Slider>("Slider",
                ("Position", x => x.Value, 25.0),
                ("Enabled", x => x.IsEnabled, false),
                ("Description", x => x.Tag, "Volume"))
        }
    };

                dynamic access = root;

                UIProperty<double> position =
                    access.Settings.Slider.Position;

                UIProperty<bool> enabled =
                    access.Settings.Slider.Enabled;

                UIProperty<object> description =
                    access.Settings.Slider.Description;

                Check("Inline binding named tree access",
                    position.Value == 25);

                Check("Inline binding heterogeneous boolean property",
                    !enabled.Value);

                Check("Inline binding heterogeneous object property",
                    Equals(description.Value, "Volume"));

                var panel = MountNative<StackPanel>(root);
                var native = (Slider)((StackPanel)panel.Children[0]).Children[0];

                Check("Inline binding heterogeneous initialization",
                    native.Value == 25 &&
                    !native.IsEnabled &&
                    Equals(native.Tag, "Volume"));

                access.Settings.Slider.Position.Value = 50.0;
                access.Settings.Slider.Enabled.Value = true;
                access.Settings.Slider.Description.Value = "Updated";

                Check("Inline binding modification through named tree",
                    native.Value == 50 &&
                    native.IsEnabled &&
                    Equals(native.Tag, "Updated"));

                native.Value = 75;
                native.IsEnabled = false;
                native.Tag = "Native";

                Check("Inline binding heterogeneous native synchronization",
                    position.Value == 75 &&
                    !enabled.Value &&
                    Equals(description.Value, "Native"));

                UnmountNative(panel);
            }

            {
                var first = new UI<Slider>(
                    "First",
                    ("Position", x => x.Value, 20.0),
                    ("MaximumValue", x => x.Maximum, 20.0))
                    .Native(x => x.Maximum = 10);

                var second = new UI<Slider>(
                    "Second",
                    ("MaximumValue", x => x.Maximum, 20.0),
                    ("Position", x => x.Value, 20.0))
                    .Native(x => x.Maximum = 10);

                dynamic firstAccess = first;
                dynamic secondAccess = second;

                UIProperty<double> firstPosition = firstAccess.Position;
                UIProperty<double> secondPosition = secondAccess.Position;
                UIProperty<double> maximum = secondAccess.MaximumValue;

                var firstNative = MountNative<Slider>(first);
                var secondNative = MountNative<Slider>(second);

                var reference = new Slider { Maximum = 10 };

                reference.Value = 20;
                reference.Maximum = 20;

                Check("Inline binding preserves native assignment semantics",
                    firstNative.Value == reference.Value &&
                    firstPosition.Value == reference.Value &&
                    firstNative.Maximum == reference.Maximum);

                Check("Inline binding declaration order respects native coercion",
                    firstNative.Value == 20 &&
                    firstPosition.Value == 20 &&
                    firstNative.Maximum == 20);

                Check("Inline binding reversed declaration order",
                    secondNative.Value == 20 &&
                    secondPosition.Value == 20 &&
                    secondNative.Maximum == 20);

                maximum.Value = 5;

                Check("Inline binding logical cross-property coercion",
                    secondNative.Maximum == 5 &&
                    secondNative.Value == 5 &&
                    secondPosition.Value == 5);

                maximum.Value = 20;
                secondPosition.Value = 15;

                secondNative.Maximum = 8;

                Check("Inline binding native cross-property coercion",
                    maximum.Value == 8 &&
                    secondPosition.Value == 8 &&
                    secondNative.Value == 8);

                UnmountNative(firstNative);
                UnmountNative(secondNative);
            }

            {
                var original = new UI<Slider>(
                    "Original",
                    ("Position", x => x.Value, 25.0));

                dynamic originalAccess = original;
                UIProperty<double> originalPosition = originalAccess.Position;

                var originalNative = MountNative<Slider>(original);

                originalNative.Value = 40;

                var clone = original.Clone();

                dynamic cloneAccess = clone;
                UIProperty<double> clonePosition = cloneAccess.Position;

                Check("Inline binding clone preserves current value",
                    clonePosition.Value == 40);

                Check("Inline binding clone independent property identity",
                    !ReferenceEquals(originalPosition, clonePosition));

                Check("Inline binding clone has no native lifetime",
                    !clone.IsMounted);

                var cloneNative = MountNative<Slider>(clone);

                Check("Inline binding clone initializes current value",
                    cloneNative.Value == 40);

                clonePosition.Value = 60;

                Check("Inline binding clone logical independence",
                    originalPosition.Value == 40 &&
                    originalNative.Value == 40 &&
                    cloneNative.Value == 60);

                originalNative.Value = 80;

                Check("Inline binding clone native independence",
                    originalPosition.Value == 80 &&
                    clonePosition.Value == 60 &&
                    cloneNative.Value == 60);

                UnmountNative(originalNative);
                UnmountNative(cloneNative);
            }

            {
                var unspecified = new UI<CheckBox>(
                    "Unspecified",
                    ("Value", x => x.IsChecked))
                    .Native(x =>
                    {
                        x.IsThreeState = true;
                        x.IsChecked = true;
                    });

                var explicitNull = new UI<CheckBox>(
                    "ExplicitNull",
                    ("Value", x => x.IsChecked, null))
                    .Native(x =>
                    {
                        x.IsThreeState = true;
                        x.IsChecked = true;
                    });

                dynamic unspecifiedAccess = unspecified;
                dynamic explicitNullAccess = explicitNull;

                UIProperty<bool?> unspecifiedValue = unspecifiedAccess.Value;
                UIProperty<bool?> explicitNullValue = explicitNullAccess.Value;

                var unspecifiedNative = MountNative<CheckBox>(unspecified);
                var explicitNullNative = MountNative<CheckBox>(explicitNull);

                Check("Inline binding unspecified adopts configured value",
                    unspecifiedValue.Value == true &&
                    unspecifiedNative.IsChecked == true);

                Check("Inline binding explicit null overrides configuration",
                    explicitNullValue.Value == null &&
                    explicitNullNative.IsChecked == null);

                explicitNullValue.Value = false;

                Check("Inline binding nullable logical synchronization",
                    explicitNullNative.IsChecked == false);

                explicitNullNative.IsChecked = null;

                Check("Inline binding nullable native synchronization",
                    explicitNullValue.Value == null);

                UnmountNative(unspecifiedNative);
                UnmountNative(explicitNullNative);
            }

            // ========================================
            // NATIVE CUSTOMIZATION ISOLATION
            // ========================================

            Section("Slider synchronization boundaries");

            // Initial customization must not propagate into logical state
            {
                int edits = 0;

                var slider = new UISlider(25,
                    onEdited: _ => edits++)
                    .Native(x => x.Value = 75);

                var native = MountNative<Slider>(slider);

                Check("Slider customization preserves logical value",
                    slider.Value.Value == 25);

                Check("Slider customization applies native value",
                    native.Value == 75);

                Check("Slider customization suppresses callback",
                    edits == 0);

                slider.Value.Value = 50;

                Check("Slider binding restores synchronization",
                    native.Value == 50);

                Check("Slider binding suppresses callback",
                    edits == 0);

                native.Value = 60;

                Check("Slider native edit updates logical value",
                    slider.Value.Value == 60);

                Check("Slider native edit invokes callback once",
                    edits == 1);

                UnmountNative(native);
            }

            // Independent representations
            {
                int edits = 0;

                var slider = new UISlider(50,
                    onEdited: _ => edits++);

                var first = MountNative<Slider>(slider);
                var second = MountNative<Slider>(slider);

                first.Value = 75;

                Check("Slider edit synchronizes both representations",
                    slider.Value.Value == 75 &&
                    second.Value == 75);

                Check("Slider representations do not duplicate callbacks",
                    edits == 1);

                slider.Maximum.Value = 40;

                Check("Slider coercion synchronizes both representations",
                    slider.Value.Value == 40 &&
                    first.Value == 40 &&
                    second.Value == 40);

                Check("Slider coercion suppresses all callbacks",
                    edits == 1);

                UnmountNative(first);

                first.Value = 20;

                Check("Unmounted slider cannot mutate logical state",
                    slider.Value.Value == 40 &&
                    edits == 1);

                second.Value = 30;

                Check("Remaining slider representation remains connected",
                    slider.Value.Value == 30 &&
                    edits == 2);

                UnmountNative(second);
            }

            // Invalid range mutation
            {
                var slider = new UISlider(50);
                var native = MountNative<Slider>(slider);

                ExpectTypedException<ArgumentException>(
                    "Slider rejects invalid minimum",
                    () => slider.Minimum.Value = 110);

                ExpectTypedException<ArgumentException>(
                    "Slider rejects invalid maximum",
                    () => slider.Maximum.Value = -10);

                Check("Invalid range preserves logical state",
                    slider.Minimum.Value == 0 &&
                    slider.Maximum.Value == 100 &&
                    slider.Value.Value == 50);

                Check("Invalid range preserves native state",
                    native.Minimum == 0 &&
                    native.Maximum == 100 &&
                    native.Value == 50);

                UnmountNative(native);
            }

            Section("Native customization isolation");

            {
                var toggle = new UIToggle();

                int callbacks = 0;

                toggle.OnToggled = _ => callbacks++;

                toggle.Native(x => x.IsOn = true);

                var control = MountNative<ToggleSwitch>(toggle);

                Check("Logical state preserved", !toggle.IsOn.Value);
                Check("Native customization applied", control.IsOn);
                Check("Customization callback suppressed", callbacks == 0);

                UnmountNative(control);
            }

            // ========================================
            // THREAD AFFINITY
            // ========================================

            Section("Thread affinity");

            async Task<bool> RejectBackground(Action action)
            {
                return await Task.Run(() =>
                {
                    try
                    {
                        action();
                        return false;
                    }
                    catch (InvalidOperationException)
                    {
                        return true;
                    }
                });
            }

            {
                var greeting = new UIText("Hello");
                var control = MountNative<TextBlock>(greeting);

                Check("Background property mutation rejected",
                    await RejectBackground(() => greeting.Text.Value = "Ghost"));

                Check("Logical state preserved", greeting.Text.Value == "Hello");
                Check("Native state preserved", control.Text == "Hello");

                var dispatcher = DispatcherQueue.GetForCurrentThread();
                var completion = new TaskCompletionSource<bool>();

                await Task.Run(() =>
                {
                    if (!dispatcher.TryEnqueue(() =>
                    {
                        try
                        {
                            greeting.Text.Value = "Dispatched";
                            completion.SetResult(true);
                        }
                        catch (Exception e)
                        {
                            completion.SetException(e);
                        }
                    }))
                    {
                        completion.SetException(
                            new InvalidOperationException("Dispatcher unavailable."));
                    }
                });

                await completion.Task;

                Check("Dispatched logical update", greeting.Text.Value == "Dispatched");
                Check("Dispatched native update", control.Text == "Dispatched");

                UnmountNative(control);

                await Task.Run(() => greeting.Text.Value = "Released");

                Check("Unmounted background mutation allowed",
                    greeting.Text.Value == "Released");

                Check("Unmounted native state preserved",
                    control.Text == "Dispatched");
            }

            {
                var root = new UIStack();
                var greeting = new UIText("Hello");

                var control = MountNative<Panel>(root);

                Check("Background collection mutation rejected",
                    await RejectBackground(() => root.Add(greeting)));

                Check("Logical collection preserved", root.Children.Count == 0);
                Check("Native collection preserved", control.Children.Count == 0);
                Check("Parent remains unassigned", greeting.Parent == null);

                UnmountNative(control);
            }

            // ========================================
            // AFFINITY REFERENCE COUNTING
            // ========================================

            Section("Affinity reference counting");

            {
                var greeting = new UIText("Hello");

                var first = MountNative<TextBlock>(greeting);
                var second = MountNative<TextBlock>(greeting);

                UnmountNative(first);

                Check("Affinity retained after partial unmount",
                    await RejectBackground(() => greeting.Text.Value = "Ghost"));

                UnmountNative(first);

                Check("Repeated unmount preserves remaining affinity",
                    await RejectBackground(() => greeting.Text.Value = "Ghost"));

                UnmountNative(second);

                await Task.Run(() => greeting.Text.Value = "Released");

                Check("Final unmount releases affinity",
                    greeting.Text.Value == "Released");
            }

            // ========================================
            // FAILED RENDER AFFINITY
            // ========================================

            Section("Failed render affinity");

            {
                WinUIRenderer.ErrorMode = RenderErrorMode.Skip;

                var greeting = Broken();

                var control = (Border)WinUIRenderer.Mount(greeting);

                Check("Failed root skipped", control.Child == null);
                Check("Failed root retains affinity", await RejectBackground(() => greeting.Text.Value = "Ghost"));
                WinUIRenderer.Unmount(control);

                await Task.Run(() => greeting.Text.Value = "Released");

                Check("Failed root releases affinity",
                    greeting.Text.Value == "Released");

                var root = new UIStack();
                root.Add(greeting);

                var panel = MountNative<Panel>(root);

                Check("Failed child skipped", panel.Children.Count == 0);

                Check("Skipped child inherits parent affinity",
                    await RejectBackground(() => greeting.Text.Value = "Ghost"));

                UnmountNative(panel);

                await Task.Run(() => greeting.Text.Value = "Released again");

                Check("Inherited affinity released",
                    greeting.Text.Value == "Released again");

                WinUIRenderer.ErrorMode = RenderErrorMode.Show;
            }

            // ========================================
            // MULTIPLE CONTAINER REPRESENTATIONS
            // ========================================

            Section("Multiple container representations");

            {
                var root = new UIStack();

                root.Add(new UIText("A"));

                var first = MountNative<Panel>(root);
                var second = MountNative<Panel>(root);

                root.Add(new UIText("B"));

                Check("First container synchronized", first.Children.Count == 2);
                Check("Second container synchronized", second.Children.Count == 2);

                UnmountNative(first);

                root.Add(new UIText("C"));

                Check("Unmounted container unchanged", first.Children.Count == 0);
                Check("Remaining container synchronized", second.Children.Count == 3);

                UnmountNative(second);
            }

            // ========================================
            // REPEATED MOUNT CYCLES
            // ========================================

            Section("Repeated mount cycles");

            {
                var greeting = new UIText("Hello");
                var controls = new List<TextBlock>();

                for (int i = 0; i < 100; i++)
                {
                    var control = MountNative<TextBlock>(greeting);

                    controls.Add(control);

                    UnmountNative(control);
                }

                greeting.Text.Value = "Updated";

                Check("No stale subscriptions",
                    controls.All(x => x.Text == "Hello"));

                var final = MountNative<TextBlock>(greeting);

                greeting.Text.Value = "Still reactive";

                Check("Reactivity survives repeated mounting",
                    final.Text == "Still reactive");

                UnmountNative(final);
            }

            // ========================================
            // TEMPLATES
            // ========================================

            Section("Templates");

            {
                var templateName = $"OmnibusTemplate_{Guid.NewGuid():N}";

                TemplateRegistry.Register<StackPanel>(templateName, x =>
                {
                    x.Spacing = 20;
                    x.Padding = new Thickness(16);
                });

                TemplateRegistry.Register<TextBlock>(templateName, x =>
                {
                    x.FontSize = 24;
                });

                Check("Built-in template exists",
                    TemplateRegistry.Get<StackPanel>("Compact") != null);

                Check("Custom template exists",
                    TemplateRegistry.Get<StackPanel>(templateName) != null);

                Check("Same name on different native type",
                    TemplateRegistry.Get<TextBlock>(templateName) != null);

                ExpectTypedException<ArgumentException>(
                    "Duplicate registration", () =>
                    TemplateRegistry.Register<StackPanel>(templateName, x => { }));

                ExpectTypedException<KeyNotFoundException>(
                    "Missing template", () =>
                    new UIStack().Template($"{templateName}_Missing"));

                ExpectTypedException<KeyNotFoundException>(
                    "Incompatible template", () =>
                    new UI<Button>().Template(templateName));

                // Native configuration ordering

                var stack = new UIStack()
                    .Native(x => x.Spacing = 100)
                    .Template(templateName)
                    .Native(x => x.Padding = new Thickness(8));

                var panel = MountNative<StackPanel>(stack);

                Check("Template overrides preceding Native",
                    panel.Spacing == 20);

                Check("Native overrides preceding template",
                    panel.Padding.Left == 8);

                Check("Unmodified properties are preserved",
                    panel.Spacing == 20 && panel.Padding.Left == 8);

                UnmountNative(panel);

                // Template composition

                var composed = new UIStack()
                    .Template(templateName)
                    .Template("Compact")
                    .Template("Indented");

                var composedPanel = MountNative<StackPanel>(composed);

                Check("Multiple templates compose",
                    composedPanel.Spacing == 4 &&
                    composedPanel.Padding.Left == 12);

                UnmountNative(composedPanel);

                // Generic native wrapper

                var generic = new UI<StackPanel>()
                    .Template(templateName)
                    .Native(x => x.Spacing = 32);

                var genericPanel = MountNative<StackPanel>(generic);

                Check("Generic UI shares templates",
                    genericPanel.Padding.Left == 16);

                Check("Generic UI preserves ordering",
                    genericPanel.Spacing == 32);

                UnmountNative(genericPanel);

                // Typed template resolution

                var text = new UIText("Test")
                    .Template(templateName);

                var textControl = MountNative<TextBlock>(text);

                Check("Typed template resolution",
                    textControl.FontSize == 24);

                UnmountNative(textControl);

                // Conditional recreation

                bool visible = true;
                int applications = 0;

                var conditional = new UIStack()
                    .Template(templateName)
                    .Native(x => applications++)
                    .When(() => visible);

                Mount(conditional);

                var conditionalHost = (Border)host.Content!;
                var original = conditionalHost.Child;

                Check("Initial configuration applied",
                    applications == 1);

                visible = false;
                conditional.InvalidateConditions();

                Check("Conditional removal",
                    conditionalHost.Child == null);

                visible = true;
                conditional.InvalidateConditions();

                Check("Native control recreated",
                    conditionalHost.Child != null &&
                    !ReferenceEquals(original, conditionalHost.Child));

                Check("Configuration reapplied",
                    applications == 2);

                Check("Template reapplied",
                    conditionalHost.Child is StackPanel recreated &&
                    recreated.Spacing == 20);

                WinUIRenderer.Unmount(conditionalHost);
                host.Content = null;
            }

            // ========================================
            // TEMPLATE SCOPES
            // ========================================

            Section("Template scopes");

            {
                var root = new UIStack()
                    .TemplateScope(TemplateRegistry.Get<StackPanel>("Compact"))
                    .TemplateScope((TextBlock x) => x.FontSize = 20)
                    .TemplateScope((TextBlock x) => x.Opacity = 0.8);

                var direct = new UIText("Direct");

                var nested = new UIStack()
                    .TemplateScope((TextBlock x) => x.FontSize = 24);

                var deep = new UIStack();

                var inherited = new UIText("Inherited");

                var overridden = new UIText("Overridden")
                    .Native(x => x.FontSize = 32);

                var templated = new UIText("Templated")
                    .Template("Caption");

                var generic = new UI<TextBlock>();

                deep.Add(inherited);
                deep.Add(overridden);
                deep.Add(templated);
                deep.Add(generic);

                nested.Add(deep);

                root.Add(direct);
                root.Add(nested);

                Mount(root);

                var nativeRoot = (StackPanel)NativePanel();
                var nativeDirect = (TextBlock)nativeRoot.Children[0];
                var nativeNested = (StackPanel)nativeRoot.Children[1];
                var nativeDeep = (StackPanel)nativeNested.Children[0];

                Check("Scope applies to origin",
                    nativeRoot.Spacing == 4);

                Check("Scope applies to direct child",
                    nativeDirect.FontSize == 20);

                Check("Scope applies to nested container",
                    nativeNested.Spacing == 4);

                Check("Scope applies recursively",
                    nativeDeep.Spacing == 4);

                Check("Multiple scopes on same native type",
                    nativeDirect.FontSize == 20 &&
                    Math.Abs(nativeDirect.Opacity - 0.8) < 0.0001);

                Check("Nearest scope overrides ancestor scope",
                    ((TextBlock)nativeDeep.Children[0]).FontSize == 24);

                Check("Unrelated inherited properties preserved",
                    Math.Abs(((TextBlock)nativeDeep.Children[0]).Opacity - 0.8) < 0.0001);

                Check("Local Native overrides inherited scope",
                    ((TextBlock)nativeDeep.Children[1]).FontSize == 32);

                Check("Local template overrides inherited scope",
                    ((TextBlock)nativeDeep.Children[2]).FontSize == 12);

                Check("Generic UI inherits scopes",
                    ((TextBlock)nativeDeep.Children[3]).FontSize == 24);

                // Dynamic insertion

                var inserted = new UIText("Inserted");

                deep.Add(inserted);

                Check("Dynamically inserted child inherits scope",
                    nativeDeep.Children[4] is TextBlock insertedControl &&
                    insertedControl.FontSize == 24 &&
                    Math.Abs(insertedControl.Opacity - 0.8) < 0.0001);

                var subtree = new UIStack()
                    .With(new UIText("Inserted subtree"));

                deep.Add(subtree);

                Check("Dynamically inserted subtree inherits scopes",
                    nativeDeep.Children[5] is StackPanel insertedPanel &&
                    insertedPanel.Spacing == 4 &&
                    insertedPanel.Children[0] is TextBlock subtreeText &&
                    subtreeText.FontSize == 24);

                // Conditional recreation

                bool visible = true;

                var conditional = new UIText("Conditional")
                    .When(() => visible);

                deep.Add(conditional);

                var original = nativeDeep.Children[6];

                visible = false;
                root.InvalidateConditions();

                Check("Scoped conditional element removed",
                    nativeDeep.Children.Count == 6);

                visible = true;
                root.InvalidateConditions();

                Check("Scoped conditional element recreated",
                    nativeDeep.Children.Count == 7 &&
                    !ReferenceEquals(original, nativeDeep.Children[6]));

                Check("Scope reapplied after recreation",
                    nativeDeep.Children[6] is TextBlock recreated &&
                    recreated.FontSize == 24 &&
                    Math.Abs(recreated.Opacity - 0.8) < 0.0001);

                // Reparenting

                var destination = new UIStack()
                    .TemplateScope((TextBlock x) => x.FontSize = 36);

                var nativeDestination = MountNative<StackPanel>(destination);

                inherited.Remove();
                destination.Add(inherited);

                var relocated = (TextBlock)nativeDestination.Children[0];

                Check("Reparented element inherits new scope",
                    relocated.FontSize == 36);

                Check("Previous inherited configuration discarded",
                    relocated.Opacity == 1);

                inherited.Remove();
                deep.Add(inherited);

                Check("Original scope restored after reparenting back",
                    nativeDeep.Children.Last() is TextBlock returned &&
                    returned.FontSize == 24 &&
                    Math.Abs(returned.Opacity - 0.8) < 0.0001);

                UnmountNative(nativeDestination);

                // Scope isolation

                var independent = new UIStack()
                    .With(new UIText("Independent"));

                var nativeIndependent = MountNative<StackPanel>(independent);

                Check("Scopes do not leak into unrelated trees",
                    ((TextBlock)nativeIndependent.Children[0]).Opacity == 1);

                UnmountNative(nativeIndependent);

                // Construction-time configuration

                root.TemplateScope((TextBlock x) => x.Opacity = 0.5);

                Check("Existing native controls remain unchanged",
                    Math.Abs(nativeDirect.Opacity - 0.8) < 0.0001);

                root.Add(new UIText("New configuration"));

                Check("New controls receive updated scope",
                    nativeRoot.Children.Last() is TextBlock updated &&
                    updated.Opacity == 0.5);
            }

            // ========================================
            // REACTIVE NATIVE CONFIGURATION
            // ========================================

            Section("Reactive Native configuration");

            {
                WinUIRenderer.ErrorMode = RenderErrorMode.Show;

                // Property subscriptions

                int staticCalls = 0;
                int textCalls = 0;
                int nameCalls = 0;
                int multiCalls = 0;
                int secondaryCalls = 0;

                string? observedText = null;

                var text = new UIText("Initial")
                    .Native(x =>
                    {
                        staticCalls++;
                        x.FontSize = 24;
                    })
                    .Native(x =>
                    {
                        textCalls++;
                        observedText = x.Text;
                    }, nameof(UIText.Text))
                    .Native(x => nameCalls++, nameof(UIText.Name))
                    .Native(x => multiCalls++, nameof(UIText.Text), nameof(UIText.Name))
                    .Native(x => secondaryCalls++, nameof(UIText.Text));

                var native = MountNative<TextBlock>(text);

                Check("Static configuration initially executed", staticCalls == 1);
                Check("Text configuration initially executed", textCalls == 1);
                Check("Name configuration initially executed", nameCalls == 1);
                Check("Multi-property configuration initially executed", multiCalls == 1);
                Check("Secondary configuration initially executed", secondaryCalls == 1);
                Check("Initial native value available", observedText == "Initial");

                text.Text.Value = "Updated";

                Check("Text configuration reacts", textCalls == 2);
                Check("Native synchronization precedes configuration", observedText == "Updated");
                Check("Native text updated", native.Text == "Updated");
                Check("Unrelated configuration ignored", nameCalls == 1);
                Check("Static configuration not repeated", staticCalls == 1);
                Check("Multiple configurations react", secondaryCalls == 2);
                Check("Multi-property configuration reacts to Text", multiCalls == 2);

                text.Name = "Renamed";

                Check("Name configuration reacts", nameCalls == 2);
                Check("Text configuration ignores Name", textCalls == 2);
                Check("Multi-property configuration reacts to Name", multiCalls == 3);

                text.Text.Value = "Updated";
                text.Name = "Renamed";

                Check("Identical Text assignment ignored", textCalls == 2);
                Check("Identical Name assignment ignored", nameCalls == 2);
                Check("Identical assignments ignored by multi-property configuration",
                    multiCalls == 3);

                UnmountNative(native);

                text.Text.Value = "Unmounted";
                text.Name = "Unmounted";

                Check("Text subscription removed on unmount", textCalls == 2);
                Check("Name subscription removed on unmount", nameCalls == 2);
                Check("Multi-property subscription removed on unmount", multiCalls == 3);
                Check("Secondary subscription removed on unmount", secondaryCalls == 2);
                Check("Unmounted native control no longer synchronized",
                    native.Text == "Updated");
            }

            {
                // Configuration ordering

                var ordered = new UIText("Initial")
                    .Native(x => x.FontSize = 10)
                    .Native(x => x.FontSize = 20, nameof(UIText.Text))
                    .Native(x => x.FontSize = 30);

                var native = MountNative<TextBlock>(ordered);

                Check("Initial declaration order preserved", native.FontSize == 30);

                ordered.Text.Value = "Updated";

                Check("Only reactive configuration reapplied", native.FontSize == 20);

                UnmountNative(native);
            }

            {
                // Template ordering

                var templated = new UIText("Initial")
                    .Native(x => x.FontSize = 10)
                    .Native(x => x.FontSize = 20, nameof(UIText.Text))
                    .Template("Heading");

                var native = MountNative<TextBlock>(templated);

                Check("Template overrides preceding reactive configuration",
                    native.FontSize == 18);

                templated.Text.Value = "Updated";

                Check("Reactive configuration does not replay template",
                    native.FontSize == 20);

                Check("Unrelated template styling preserved",
                    native.FontWeight.Weight ==
                    Microsoft.UI.Text.FontWeights.SemiBold.Weight);

                UnmountNative(native);
            }

            {
                // Reactive configuration ordering

                var executionOrder = new List<int>();

                var multiple = new UIText("Initial")
                    .Native(x => executionOrder.Add(1), nameof(UIText.Text))
                    .Native(x => executionOrder.Add(2), nameof(UIText.Text))
                    .Native(x => executionOrder.Add(3), nameof(UIText.Text));

                var native = MountNative<TextBlock>(multiple);

                Check("Initial reactive execution order",
                    string.Join(",", executionOrder) == "1,2,3");

                executionOrder.Clear();

                multiple.Text.Value = "Updated";

                Check("Subsequent reactive execution order",
                    string.Join(",", executionOrder) == "1,2,3");

                UnmountNative(native);
            }

            {
                // Conditional recreation

                bool visible = true;
                int conditionalCalls = 0;

                var conditional = new UIText("Initial")
                    .When(() => visible)
                    .Native(x =>
                    {
                        conditionalCalls++;
                        x.FontSize = 20;
                    }, nameof(UIText.Text));

                Mount(conditional);

                var conditionalHost = (Border)host.Content!;
                var originalNative = (TextBlock)conditionalHost.Child;

                Check("Conditional configuration initially executed",
                    conditionalCalls == 1);

                visible = false;
                conditional.InvalidateConditions();

                Check("Conditional native control removed",
                    conditionalHost.Child == null);

                conditional.Text.Value = "Hidden update";

                Check("Hidden configuration not executed", conditionalCalls == 1);

                Check("Removed native control no longer synchronized",
                    originalNative.Text == "Initial");

                visible = true;
                conditional.InvalidateConditions();

                var recreatedNative = conditionalHost.Child as TextBlock;

                Check("Conditional native control recreated",
                    recreatedNative != null &&
                    !ReferenceEquals(originalNative, recreatedNative));

                Check("Configuration reapplied on recreation", conditionalCalls == 2);

                Check("Recreated control receives current value",
                    recreatedNative?.Text == "Hidden update");

                conditional.Text.Value = "Visible update";

                Check("Recreated subscription executes exactly once",
                    conditionalCalls == 3);

                Check("Recreated native control synchronized",
                    recreatedNative?.Text == "Visible update");

                WinUIRenderer.Unmount(conditionalHost);
                host.Content = null;

                conditional.Text.Value = "Final update";

                Check("Recreated subscription removed on unmount",
                    conditionalCalls == 3);
            }

            {
                // Multiple simultaneous mounts

                int mountCalls = 0;

                var shared = new UIText("Initial")
                    .Native(x =>
                    {
                        mountCalls++;
                        x.FontSize = x.Text.Length;
                    }, nameof(UIText.Text));

                var nativeA = MountNative<TextBlock>(shared);
                var nativeB = MountNative<TextBlock>(shared);

                Check("Each mount receives initial configuration", mountCalls == 2);

                Check("Mounts have independent native controls",
                    !ReferenceEquals(nativeA, nativeB));

                shared.Text.Value = "Updated value";

                Check("Both mounted configurations execute", mountCalls == 4);
                Check("First mounted control synchronized", nativeA.Text == "Updated value");
                Check("Second mounted control synchronized", nativeB.Text == "Updated value");

                UnmountNative(nativeA);

                shared.Text.Value = "Remaining";

                Check("Only remaining subscription executes", mountCalls == 5);

                Check("Unmounted control remains unchanged",
                    nativeA.Text == "Updated value");

                Check("Remaining control continues synchronizing",
                    nativeB.Text == "Remaining");

                UnmountNative(nativeB);

                shared.Text.Value = "Neither mounted";

                Check("All simultaneous subscriptions removed", mountCalls == 5);
            }

            {
                // Generic UI<T>

                int genericCalls = 0;

                var generic = new UI<Button>()
                    .Native(x =>
                    {
                        genericCalls++;
                        x.Content = "Configured";
                    }, nameof(FlowUI.WinUI.Core.UIElement.Name));

                var native = MountNative<Button>(generic);

                Check("Generic native configuration initially executed",
                    genericCalls == 1);

                Check("Generic native control configured",
                    Equals(native.Content, "Configured"));

                generic.Name = "Updated";

                Check("Generic native configuration reacts", genericCalls == 2);

                UnmountNative(native);

                generic.Name = "Unmounted";

                Check("Generic native subscription removed", genericCalls == 2);
            }

            {
                // Dynamic child removal

                int childCalls = 0;

                var child = new UIText("Initial")
                    .Native(x => childCalls++, nameof(UIText.Text));

                var parent = new UIStack().With(child);

                var native = MountNative<StackPanel>(parent);

                Check("Child configuration initially executed", childCalls == 1);

                child.Remove();

                Check("Child native representation removed",
                    native.Children.Count == 0);

                child.Text.Value = "Detached";

                Check("Detached child subscription removed", childCalls == 1);

                parent.Add(child);

                Check("Reinserted child configuration executed", childCalls == 2);

                child.Text.Value = "Reinserted update";

                Check("Reinserted child subscription executes once", childCalls == 3);

                UnmountNative(native);

                child.Text.Value = "Unmounted";

                Check("Parent unmount removes child subscription", childCalls == 3);
            }

            {
                // Dependency array isolation

                int dependencyCalls = 0;

                string[] dependencies = { nameof(UIText.Text) };

                var text = new UIText("Initial")
                    .Native(x => dependencyCalls++, dependencies);

                dependencies[0] = nameof(UIText.Name);

                var native = MountNative<TextBlock>(text);

                text.Text.Value = "Updated";

                Check("Dependency array copied on registration",
                    dependencyCalls == 2);

                text.Name = "Renamed";

                Check("External dependency mutation has no effect",
                    dependencyCalls == 2);

                UnmountNative(native);
            }

            {
                // Duplicate dependencies

                int duplicateCalls = 0;

                var duplicate = new UIText("Initial")
                    .Native(x => duplicateCalls++,
                        nameof(UIText.Text),
                        nameof(UIText.Text));

                var native = MountNative<TextBlock>(duplicate);

                duplicate.Text.Value = "Updated";

                Check("Duplicate dependencies execute only once",
                    duplicateCalls == 2);

                UnmountNative(native);
            }

            {
                // Reactive exception handling

                bool shouldThrow = false;
                int exceptionCalls = 0;
                int survivorCalls = 0;

                var exceptional = new UIText("Initial")
                    .Native(x =>
                    {
                        exceptionCalls++;

                        if (shouldThrow)
                            throw new InvalidOperationException("Reactive test exception");

                    }, nameof(UIText.Text))
                    .Native(x => survivorCalls++, nameof(UIText.Text));

                var native = MountNative<TextBlock>(exceptional);

                shouldThrow = true;
                bool exceptionCaught = false;

                try
                {
                    exceptional.Text.Value = "Throws";
                }
                catch (AggregateException ex)
                {
                    exceptionCaught =
                        ex.Flatten().InnerExceptions.Count == 1 &&
                        ex.Flatten().InnerExceptions[0] is InvalidOperationException;
                }

                Check("Reactive exception propagated", exceptionCaught);
                Check("Failing configuration executed", exceptionCalls == 2);
                Check("Other configurations survive exception", survivorCalls == 2);

                Check("Native synchronization survives exception",
                    native.Text == "Throws");

                shouldThrow = false;

                exceptional.Text.Value = "Recovered";

                Check("Failing configuration can recover", exceptionCalls == 3);
                Check("Other configuration remains subscribed", survivorCalls == 3);

                Check("Native control remains functional",
                    native.Text == "Recovered");

                UnmountNative(native);

                exceptional.Text.Value = "Unmounted";

                Check("Failing subscription cleaned up", exceptionCalls == 3);
                Check("Surviving subscription cleaned up", survivorCalls == 3);
            }

            {
                // Initial render failure

                int failureCalls = 0;

                var broken = new UIText("Initial")
                    .Native(x => failureCalls++, nameof(UIText.Text))
                    .Native(x =>
                    {
                        throw new InvalidOperationException("Initial rendering failure");
                    });

                var previousErrorMode = WinUIRenderer.ErrorMode;

                try
                {
                    WinUIRenderer.ErrorMode = RenderErrorMode.Show;

                    Mount(broken);

                    var brokenHost = (Border)host.Content!;

                    Check("Initial render failure produces error control",
                        brokenHost.Child is InfoBar);

                    Check("Configuration executed before render failure",
                        failureCalls == 1);

                    broken.Text.Value = "Failed update";

                    Check("Failed render leaves no reactive subscription",
                        failureCalls == 1);
                }
                finally
                {
                    if (host.Content is FrameworkElement mounted)
                        WinUIRenderer.Unmount(mounted);

                    host.Content = null;

                    WinUIRenderer.ErrorMode = previousErrorMode;
                }
            }

            {
                // Registration after mount

                int lateCalls = 0;

                var late = new UIText("Initial");

                var native = MountNative<TextBlock>(late);

                late.Native(x => lateCalls++, nameof(UIText.Text));

                late.Text.Value = "Updated";

                Check("Late registration does not affect existing mount",
                    lateCalls == 0);

                UnmountNative(native);

                native = MountNative<TextBlock>(late);

                Check("Late registration applied on next mount",
                    lateCalls == 1);

                late.Text.Value = "Remounted update";

                Check("Late registration becomes reactive on next mount",
                    lateCalls == 2);

                UnmountNative(native);
            }

            // ========================================
            // TYPED TEMPLATE KEYS
            // ========================================

            Section("Typed template keys");

            // Built-in keys
            {
                Check("Compact key name",
                    StackTemplates.Compact.Name == "Compact");

                Check("Indented key name",
                    StackTemplates.Indented.Name == "Indented");

                Check("Inline key name",
                    StackTemplates.Inline.Name == "Inline");

                Check("Heading key name",
                    TextTemplates.Heading.Name == "Heading");

                Check("Subheading key name",
                    TextTemplates.Subheading.Name == "Subheading");

                Check("Caption key name",
                    TextTemplates.Caption.Name == "Caption");
            }

            // Registry compatibility
            {
                var name = $"OmnibusTyped_{Guid.NewGuid():N}";

                var stackKey = TemplateRegistry.Register<StackPanel>(name, x =>
                {
                    x.Spacing = 16;
                });

                var textKey = TemplateRegistry.Register<TextBlock>(name, x =>
                {
                    x.FontSize = 24;
                });

                Check("Registration returns correct key",
                    stackKey.Name == name);

                Check("Typed and string lookup resolve same configuration",
                    ReferenceEquals(
                        TemplateRegistry.Get(stackKey),
                        TemplateRegistry.Get<StackPanel>(name)));

                Check("Same key name supports different native types",
                    stackKey.Name == textKey.Name &&
                    TemplateRegistry.Get(stackKey) != null &&
                    TemplateRegistry.Get(textKey) != null);

                Check("Equivalent key resolves same configuration",
                    ReferenceEquals(
                        TemplateRegistry.Get(stackKey),
                        TemplateRegistry.Get(new TemplateKey<StackPanel>(name))));

                ExpectTypedException<ArgumentException>(
                    "Duplicate typed registration rejected",
                    () => TemplateRegistry.Register<StackPanel>(name, x => { }));

                ExpectTypedException<KeyNotFoundException>(
                    "Unregistered typed key rejected",
                    () => TemplateRegistry.Get(
                        new TemplateKey<StackPanel>($"{name}_Missing")));

                ExpectTypedException<KeyNotFoundException>(
                    "Key with unregistered native type rejected",
                    () => TemplateRegistry.Get(
                        new TemplateKey<Button>(name)));

                // Typed local template
                var typedStack = new UIStack()
                    .Template(stackKey);

                var nativeTyped = MountNative<StackPanel>(typedStack);

                Check("Custom typed template applied",
                    nativeTyped.Spacing == 16);

                UnmountNative(nativeTyped);

                // String lookup of typed registration
                var stringStack = new UIStack()
                    .Template(name);

                var nativeString = MountNative<StackPanel>(stringStack);

                Check("Typed registration accessible through string API",
                    nativeString.Spacing == 16);

                UnmountNative(nativeString);

                // String registration without retaining key
                var stringName = $"{name}_StringOnly";

                TemplateRegistry.Register<StackPanel>(stringName, x =>
                {
                    x.Spacing = 7;
                });

                var stringOnlyStack = new UIStack()
                    .Template(stringName);

                var nativeStringOnly =
                    MountNative<StackPanel>(stringOnlyStack);

                Check("Registration without retaining key remains supported",
                    nativeStringOnly.Spacing == 7);

                UnmountNative(nativeStringOnly);

                // Typed lookup of string registration
                var reconstructedKey =
                    new TemplateKey<StackPanel>(stringName);

                var reconstructedStack = new UIStack()
                    .Template(reconstructedKey);

                var nativeReconstructed =
                    MountNative<StackPanel>(reconstructedStack);

                Check("String registration accessible through typed key",
                    nativeReconstructed.Spacing == 7);

                UnmountNative(nativeReconstructed);
            }

            // Built-in typed templates
            {
                var stack = new UIStack()
                    .Template(StackTemplates.Compact)
                    .Template(StackTemplates.Indented)
                    .With(new UIText("Heading")
                        .Template(TextTemplates.Heading));

                var native = MountNative<StackPanel>(stack);

                Check("Built-in typed stack templates applied",
                    native.Spacing == 4 &&
                    native.Padding.Left == 12);

                Check("Built-in typed text template applied",
                    native.Children[0] is TextBlock heading &&
                    heading.FontSize == 18 &&
                    heading.FontWeight.Weight ==
                        Microsoft.UI.Text.FontWeights.SemiBold.Weight);

                UnmountNative(native);
            }

            // Mixed configuration ordering
            {
                var stack = new UIStack()
                    .Native(x => x.Spacing = 100)
                    .Template(StackTemplates.Compact)
                    .Template("Indented")
                    .Native(x => x.Spacing = 9);

                var native = MountNative<StackPanel>(stack);

                Check("Typed template preserves configuration ordering",
                    native.Spacing == 9);

                Check("Typed and string templates compose",
                    native.Padding.Left == 12);

                UnmountNative(native);
            }

            // Typed template scopes
            {
                var root = new UIStack()
                    .TemplateScope(StackTemplates.Compact)
                    .TemplateScope(TextTemplates.Caption)
                    .With(new UIText("Inherited"))
                    .With(new UIText("Override")
                        .Template(TextTemplates.Heading));

                var native = MountNative<StackPanel>(root);

                Check("Typed scope applies to origin",
                    native.Spacing == 4);

                Check("Typed scope applies to descendants",
                    native.Children[0] is TextBlock inherited &&
                    inherited.FontSize == 12);

                Check("Local typed template overrides inherited typed scope",
                    native.Children[1] is TextBlock overridden &&
                    overridden.FontSize == 18);

                UnmountNative(native);
            }

            // ========================================
            // AUTOMATIC STATE REACTIVITY
            // ========================================

            Section("Automatic state reactivity");

            // Basic state behavior
            {
                var state = new UIState<int>(10);

                Check("UIState initial value", state.Value == 10);

                state.Value = 20;

                Check("UIState updated value", state.Value == 20);

                var nullable = new UIState<string?>(null);

                Check("UIState supports null", nullable.Value == null);

                nullable.Value = "Hello";

                Check("UIState null to value", nullable.Value == "Hello");

                nullable.Value = null;

                Check("UIState value to null", nullable.Value == null);
            }

            // Initial execution and automatic updates
            {
                var state = new UIState<int>(16);
                int executions = 0;

                var element = new UIText("Reactive")
                    .Native(x =>
                    {
                        executions++;
                        x.FontSize = state.Value;
                    });

                Check("State effect does not execute before mount",
                    executions == 0);

                var native = MountNative<TextBlock>(element);

                Check("State effect initially executes once",
                    executions == 1);

                Check("State effect applies initial value",
                    native.FontSize == 16);

                state.Value = 24;

                Check("State change updates native control",
                    native.FontSize == 24);

                Check("State change executes effect once",
                    executions == 2);

                state.Value = 24;

                Check("Equal state value does not execute effect",
                    executions == 2);

                state.Value = 32;

                Check("Repeated state changes remain reactive",
                    native.FontSize == 32 && executions == 3);

                UnmountNative(native);

                state.Value = 40;

                Check("Unmounted state effect does not execute",
                    executions == 3);

                Check("Unmounted native control remains unchanged",
                    native.FontSize == 32);
            }

            // Multiple reads and multiple dependencies
            {
                var size = new UIState<int>(16);
                var highlighted = new UIState<bool>(false);
                var unrelated = new UIState<int>(0);

                int executions = 0;

                var element = new UIText("Dependencies")
                    .Native(x =>
                    {
                        executions++;

                        x.FontSize = size.Value;
                        x.MinWidth = size.Value;
                        x.MinHeight = size.Value;

                        x.Opacity = highlighted.Value ? 1 : 0.5;
                    });

                var native = MountNative<TextBlock>(element);

                Check("Multiple state dependencies initialize",
                    native.FontSize == 16 &&
                    native.Opacity == 0.5);

                size.Value = 24;

                Check("Repeated state reads are deduplicated",
                    executions == 2);

                Check("Repeated reads update all native properties",
                    native.FontSize == 24 &&
                    native.MinWidth == 24 &&
                    native.MinHeight == 24);

                highlighted.Value = true;

                Check("Second dependency triggers same effect",
                    executions == 3 && native.Opacity == 1);

                unrelated.Value = 100;

                Check("Unrelated state does not trigger effect",
                    executions == 3);

                UnmountNative(native);
            }

            // Independent native configurations
            {
                var size = new UIState<int>(16);
                var opacity = new UIState<double>(0.5);

                int sizeExecutions = 0;
                int opacityExecutions = 0;
                int staticExecutions = 0;

                var element = new UIText("Independent")
                    .Native(x =>
                    {
                        sizeExecutions++;
                        x.FontSize = size.Value;
                    })
                    .Native(x =>
                    {
                        opacityExecutions++;
                        x.Opacity = opacity.Value;
                    })
                    .Native(x =>
                    {
                        staticExecutions++;
                        x.MinWidth = 100;
                    });

                var native = MountNative<TextBlock>(element);

                Check("Independent configurations initialize once",
                    sizeExecutions == 1 &&
                    opacityExecutions == 1 &&
                    staticExecutions == 1);

                size.Value = 32;

                Check("Only size configuration executes",
                    sizeExecutions == 2 &&
                    opacityExecutions == 1 &&
                    staticExecutions == 1);

                opacity.Value = 1;

                Check("Only opacity configuration executes",
                    sizeExecutions == 2 &&
                    opacityExecutions == 2 &&
                    staticExecutions == 1);

                Check("Independent configurations apply correct values",
                    native.FontSize == 32 &&
                    native.Opacity == 1 &&
                    native.MinWidth == 100);

                UnmountNative(native);
            }

            // Dynamic dependency switching
            {
                var useFirst = new UIState<bool>(true);
                var first = new UIState<int>(16);
                var second = new UIState<int>(32);

                int executions = 0;

                var element = new UIText("Dynamic")
                    .Native(x =>
                    {
                        executions++;

                        x.FontSize = useFirst.Value
                            ? first.Value
                            : second.Value;
                    });

                var native = MountNative<TextBlock>(element);

                Check("Dynamic dependency initial branch",
                    native.FontSize == 16);

                second.Value = 40;

                Check("Inactive dependency does not trigger effect",
                    executions == 1);

                first.Value = 20;

                Check("Active dependency triggers effect",
                    executions == 2 && native.FontSize == 20);

                useFirst.Value = false;

                Check("Dependency branch switches",
                    executions == 3 && native.FontSize == 40);

                first.Value = 24;

                Check("Obsolete dependency unsubscribed",
                    executions == 3);

                second.Value = 48;

                Check("New dependency subscribed",
                    executions == 4 && native.FontSize == 48);

                useFirst.Value = true;

                Check("Original dependency restored",
                    executions == 5 && native.FontSize == 24);

                second.Value = 56;

                Check("Second obsolete dependency unsubscribed",
                    executions == 5);

                first.Value = 28;

                Check("Restored dependency remains reactive",
                    executions == 6 && native.FontSize == 28);

                UnmountNative(native);
            }

            // Shared state across different logical elements
            {
                var state = new UIState<int>(16);

                var first = new UIText("First")
                    .Native(x => x.FontSize = state.Value);

                var second = new UIText("Second")
                    .Native(x => x.FontSize = state.Value * 2);

                var firstNative = MountNative<TextBlock>(first);
                var secondNative = MountNative<TextBlock>(second);

                Check("Shared state initializes multiple consumers",
                    firstNative.FontSize == 16 &&
                    secondNative.FontSize == 32);

                state.Value = 20;

                Check("Shared state updates multiple consumers",
                    firstNative.FontSize == 20 &&
                    secondNative.FontSize == 40);

                UnmountNative(firstNative);

                state.Value = 24;

                Check("Unmounting one consumer preserves others",
                    firstNative.FontSize == 20 &&
                    secondNative.FontSize == 48);

                UnmountNative(secondNative);
            }

            // Multiple representations of the same logical element
            {
                var state = new UIState<int>(16);
                int executions = 0;

                var element = new UIText("Multiple mounts")
                    .Native(x =>
                    {
                        executions++;
                        x.FontSize = state.Value;
                    });

                var first = MountNative<TextBlock>(element);
                var second = MountNative<TextBlock>(element);

                Check("Multiple mounts have distinct native controls",
                    !ReferenceEquals(first, second));

                Check("Multiple mounts have independent effects",
                    executions == 2);

                state.Value = 24;

                Check("Both representations update",
                    first.FontSize == 24 &&
                    second.FontSize == 24);

                Check("Each representation executes once",
                    executions == 4);

                UnmountNative(first);

                state.Value = 32;

                Check("Unmounting representation disposes only its effect",
                    first.FontSize == 24 &&
                    second.FontSize == 32 &&
                    executions == 5);

                UnmountNative(second);

                state.Value = 40;

                Check("All representation effects disposed",
                    executions == 5);

                var third = MountNative<TextBlock>(element);

                Check("Remount creates fresh representation",
                    !ReferenceEquals(first, third) &&
                    !ReferenceEquals(second, third));

                Check("Remount receives latest state",
                    third.FontSize == 40 &&
                    executions == 6);

                state.Value = 48;

                Check("Remounted effect remains reactive",
                    third.FontSize == 48 &&
                    executions == 7);

                UnmountNative(third);
            }

            // Explicit and automatic dependency compatibility
            {
                var state = new UIState<int>(16);
                int executions = 0;

                var element = new UIText("Initial");

                element.Native(x =>
                {
                    executions++;

                    x.FontSize = state.Value;
                    x.MinWidth = ReactiveEffect.Untracked(() => element.Text.Value.Length) * 10;
                }, nameof(UIText.Text));

                var native = MountNative<TextBlock>(element);

                Check("Mixed dependency effect initializes once",
                    executions == 1);

                Check("Mixed dependency initial values",
                    native.FontSize == 16 &&
                    native.MinWidth == 70);

                state.Value = 24;

                Check("Mixed effect responds to automatic dependency",
                    executions == 2 &&
                    native.FontSize == 24);

                element.Text.Value = "Hello";

                Check("Mixed effect responds to explicit dependency",
                    executions == 3 &&
                    native.MinWidth == 50);

                Check("Mixed effect preserves normal property binding",
                    native.Text == "Hello");

                UnmountNative(native);

                state.Value = 32;
                element.Text.Value = "Unmounted";

                Check("Both dependency mechanisms disposed",
                    executions == 3);
            }

            // Explicit execution rediscovers automatic dependencies
            {
                var first = new UIState<int>(16);
                var second = new UIState<int>(32);

                int executions = 0;

                var element = new UIText("First");

                element.Native(x =>
                {
                    executions++;

                    x.FontSize = ReactiveEffect.Untracked(() => element.Text.Value) == "First"
                        ? first.Value
                        : second.Value;
                }, nameof(UIText.Text));

                var native = MountNative<TextBlock>(element);

                Check("Mixed dynamic dependency initial branch",
                    native.FontSize == 16);

                element.Text.Value = "Second";

                Check("Explicit dependency switches tracked state",
                    native.FontSize == 32 &&
                    executions == 2);

                first.Value = 24;

                Check("Explicit execution removes obsolete state dependency",
                    executions == 2);

                second.Value = 40;

                Check("Explicit execution discovers new state dependency",
                    native.FontSize == 40 &&
                    executions == 3);

                UnmountNative(native);
            }

            // Template compatibility
            {
                var state = new UIState<int>(24);

                var element = new UIText("Template")
                    .Template(TextTemplates.Heading)
                    .Native(x => x.FontSize = state.Value);

                var native = MountNative<TextBlock>(element);

                Check("Reactive configuration overrides template",
                    native.FontSize == 24);

                state.Value = 32;

                Check("Reactive configuration remains active with template",
                    native.FontSize == 32);

                UnmountNative(native);
            }

            // Configuration ordering
            {
                var state = new UIState<int>(16);

                var element = new UIText("Ordering")
                    .Native(x => x.FontSize = state.Value)
                    .Native(x => x.FontSize = 40);

                var native = MountNative<TextBlock>(element);

                Check("Initial configuration order preserved",
                    native.FontSize == 40);

                state.Value = 24;

                Check("Reactive update executes only dependent configuration",
                    native.FontSize == 24);

                UnmountNative(native);
            }

            // Template scopes remain render-time only
            {
                var state = new UIState<int>(16);
                int executions = 0;

                var root = new UIStack()
                    .TemplateScope((TextBlock x) =>
                    {
                        executions++;
                        x.FontSize = state.Value;
                    })
                    .With(new UIText("Scoped"));

                var native = MountNative<StackPanel>(root);
                var text = (TextBlock)native.Children[0];

                Check("Template scope reads initial state",
                    text.FontSize == 16 && executions == 1);

                state.Value = 24;

                Check("Template scope does not become reactive",
                    text.FontSize == 16 && executions == 1);

                UnmountNative(native);
            }

            // Native wrapper compatibility
            {
                var state = new UIState<int>(16);

                var element = new UI<TextBlock>()
                    .Native(x => x.FontSize = state.Value);

                var native = MountNative<TextBlock>(element);

                Check("Generic native wrapper initializes reactive state",
                    native.FontSize == 16);

                state.Value = 24;

                Check("Generic native wrapper supports automatic reactivity",
                    native.FontSize == 24);

                UnmountNative(native);

                state.Value = 32;

                Check("Generic native wrapper disposes effect",
                    native.FontSize == 24);
            }

            // Logical child removal and reattachment
            {
                var state = new UIState<int>(16);
                int executions = 0;

                var child = new UIText("Child")
                    .Native(x =>
                    {
                        executions++;
                        x.FontSize = state.Value;
                    });

                var root = new UIStack().With(child);

                var native = MountNative<StackPanel>(root);
                var first = (TextBlock)native.Children[0];

                state.Value = 24;

                Check("Mounted child responds to state",
                    first.FontSize == 24 &&
                    executions == 2);

                root.Remove(child);

                Check("Reactive child removed from native tree",
                    native.Children.Count == 0);

                state.Value = 32;

                Check("Removed child effect disposed",
                    first.FontSize == 24 &&
                    executions == 2);

                root.Add(child);

                var second = (TextBlock)native.Children[0];

                Check("Reattached child creates new representation",
                    !ReferenceEquals(first, second));

                Check("Reattached child receives current state",
                    second.FontSize == 32 &&
                    executions == 3);

                state.Value = 40;

                Check("Reattached child remains reactive",
                    second.FontSize == 40 &&
                    first.FontSize == 24 &&
                    executions == 4);

                UnmountNative(native);

                state.Value = 48;

                Check("Parent unmount disposes child effect",
                    executions == 4);
            }

            // Logical child replacement and clearing
            {
                var state = new UIState<int>(16);

                int firstExecutions = 0;
                int secondExecutions = 0;

                var first = new UIText("First")
                    .Native(x =>
                    {
                        firstExecutions++;
                        x.FontSize = state.Value;
                    });

                var second = new UIText("Second")
                    .Native(x =>
                    {
                        secondExecutions++;
                        x.FontSize = state.Value;
                    });

                var root = new UIStack().With(first);

                var native = MountNative<StackPanel>(root);
                var firstNative = (TextBlock)native.Children[0];

                root.Children[0] = second;

                var secondNative = (TextBlock)native.Children[0];

                Check("Replacement initializes new reactive effect",
                    secondExecutions == 1);

                state.Value = 24;

                Check("Replacement disposes previous reactive effect",
                    firstExecutions == 1 &&
                    firstNative.FontSize == 16);

                Check("Replacement effect responds to state",
                    secondExecutions == 2 &&
                    secondNative.FontSize == 24);

                root.Clear();

                state.Value = 32;

                Check("Clearing children disposes reactive effects",
                    secondExecutions == 2 &&
                    secondNative.FontSize == 24);

                Check("Clearing reactive children empties native tree",
                    native.Children.Count == 0);

                UnmountNative(native);
            }

            // Logical child movement
            {
                var state = new UIState<int>(16);
                int executions = 0;

                var first = new UIText("First")
                    .Native(x =>
                    {
                        executions++;
                        x.FontSize = state.Value;
                    });

                var root = new UIStack()
                    .With(first)
                    .With(new UIText("Second"));

                var native = MountNative<StackPanel>(root);
                var firstNative = (TextBlock)native.Children[0];

                root.Children.Move(0, 1);

                Check("Moving reactive child preserves representation",
                    ReferenceEquals(firstNative, native.Children[1]));

                Check("Moving reactive child does not recreate effect",
                    executions == 1);

                state.Value = 24;

                Check("Moved child remains reactive",
                    firstNative.FontSize == 24 &&
                    executions == 2);

                UnmountNative(native);
            }

            // Conditional child lifecycle
            {
                var state = new UIState<int>(16);
                bool visible = false;
                int executions = 0;

                var child = new UIText("Conditional")
                    .When(() => visible)
                    .Native(x =>
                    {
                        executions++;
                        x.FontSize = state.Value;
                    });

                var root = new UIStack().With(child);

                var native = MountNative<StackPanel>(root);

                Check("Initially ineligible child has no effect",
                    executions == 0 &&
                    native.Children.Count == 0);

                state.Value = 24;

                Check("Ineligible child does not subscribe",
                    executions == 0);

                visible = true;
                root.InvalidateConditions();

                var first = (TextBlock)native.Children[0];

                Check("Eligible child initializes current state",
                    first.FontSize == 24 &&
                    executions == 1);

                visible = false;
                root.InvalidateConditions();

                state.Value = 32;

                Check("Ineligible child disposes effect",
                    executions == 1 &&
                    first.FontSize == 24);

                visible = true;
                root.InvalidateConditions();

                var second = (TextBlock)native.Children[0];

                Check("Reeligible child creates fresh effect",
                    !ReferenceEquals(first, second) &&
                    second.FontSize == 32 &&
                    executions == 2);

                state.Value = 40;

                Check("Reeligible child remains reactive",
                    second.FontSize == 40 &&
                    executions == 3);

                UnmountNative(native);
            }

            // Conditional root lifecycle
            {
                var state = new UIState<int>(16);
                bool visible = true;
                int executions = 0;

                var element = new UIText("Conditional root")
                    .When(() => visible)
                    .Native(x =>
                    {
                        executions++;
                        x.FontSize = state.Value;
                    });

                var mount = (Border)WinUIRenderer.Mount(element);

                try
                {
                    var first = (TextBlock)mount.Child;

                    visible = false;
                    element.InvalidateConditions();

                    Check("Conditional root native removed",
                        mount.Child == null);

                    state.Value = 24;

                    Check("Conditional root effect disposed",
                        executions == 1 &&
                        first.FontSize == 16);

                    visible = true;
                    element.InvalidateConditions();

                    var second = (TextBlock)mount.Child!;

                    Check("Conditional root recreates reactive effect",
                        !ReferenceEquals(first, second) &&
                        second.FontSize == 24 &&
                        executions == 2);

                    state.Value = 32;

                    Check("Recreated root responds to state",
                        second.FontSize == 32 &&
                        executions == 3);
                }
                finally
                {
                    WinUIRenderer.Unmount(mount);
                }
            }

            // Conditions remain explicitly invalidated
            {
                var state = new UIState<bool>(false);

                var root = new UIStack()
                    .With(new UIText("Conditional")
                        .When(() => state.Value));

                var native = MountNative<StackPanel>(root);

                state.Value = true;

                Check("UIState does not automatically invalidate conditions",
                    native.Children.Count == 0);

                root.InvalidateConditions();

                Check("Explicit condition invalidation reads current state",
                    native.Children.Count == 1);

                UnmountNative(native);
            }


            // ========================================
            // AUTOMATIC REACTIVITY SAFETY
            // ========================================

            Section("Automatic reactivity safety");

            // Failed initial configuration
            {
                var state = new UIState<int>(16);
                int executions = 0;

                var element = new UIText("Broken")
                    .Native(x =>
                    {
                        executions++;
                        x.FontSize = state.Value;

                        throw new InvalidOperationException(
                            "Intentional reactive rendering failure.");
                    });

                var native = MountNative<InfoBar>(element);

                Check("Failed reactive configuration renders error",
                    native.IsOpen);

                Check("Failed reactive configuration executed once",
                    executions == 1);

                state.Value = 24;

                Check("Failed initial effect unsubscribed",
                    executions == 1);

                UnmountNative(native);
            }

            // Failed configuration following successful configuration
            {
                var state = new UIState<int>(16);
                int executions = 0;

                var element = new UIText("Broken")
                    .Native(x =>
                    {
                        executions++;
                        x.FontSize = state.Value;
                    })
                    .Native(x =>
                    {
                        throw new InvalidOperationException(
                            "Later configuration failed.");
                    });

                var native = MountNative<InfoBar>(element);

                Check("Later configuration failure renders error",
                    native.IsOpen);

                state.Value = 24;

                Check("Earlier successful effect disposed after render failure",
                    executions == 1);

                UnmountNative(native);
            }

            // Failed parent rendering disposes descendant effects
            {
                var state = new UIState<int>(16);
                int executions = 0;

                var root = new UIStack()
                    .With(new UIText("Child")
                        .Native(x =>
                        {
                            executions++;
                            x.FontSize = state.Value;
                        }))
                    .Native(x =>
                    {
                        throw new InvalidOperationException(
                            "Parent rendering failed.");
                    });

                var native = MountNative<InfoBar>(root);

                Check("Failed parent renders error",
                    native.IsOpen);

                Check("Descendant effect executed before parent failure",
                    executions == 1);

                state.Value = 24;

                Check("Failed parent disposes descendant effects",
                    executions == 1);

                UnmountNative(native);
            }

            // Generic native wrapper rendering failure
            {
                var state = new UIState<int>(16);
                int executions = 0;

                var element = new UI<TextBlock>()
                    .Native(x =>
                    {
                        executions++;
                        x.FontSize = state.Value;

                        throw new InvalidOperationException(
                            "Generic native rendering failed.");
                    });

                var native = MountNative<InfoBar>(element);

                Check("Failed generic native wrapper renders error",
                    native.IsOpen);

                state.Value = 24;

                Check("Failed generic native wrapper disposes effect",
                    executions == 1);

                UnmountNative(native);
            }

            // Subscriber exception isolation and recovery
            {
                var state = new UIState<int>(16);

                int firstExecutions = 0;
                int secondExecutions = 0;

                var first = new UIText("First")
                    .Native(x =>
                    {
                        firstExecutions++;

                        var value = state.Value;

                        if (value == 24)
                            throw new InvalidOperationException(
                                "Intentional subscriber failure.");

                        x.FontSize = value;
                    });

                var second = new UIText("Second")
                    .Native(x =>
                    {
                        secondExecutions++;
                        x.FontSize = state.Value;
                    });

                var firstNative = MountNative<TextBlock>(first);
                var secondNative = MountNative<TextBlock>(second);

                ExpectTypedException<AggregateException>(
                    "Subscriber failure propagates as aggregate",
                    () => state.Value = 24);

                Check("Failed subscriber does not roll back state",
                    state.Value == 24);

                Check("Failed subscriber does not prevent other subscribers",
                    secondNative.FontSize == 24 &&
                    secondExecutions == 2);

                Check("Failed subscriber executed once",
                    firstExecutions == 2);

                state.Value = 32;

                Check("Failed subscriber can recover on next update",
                    firstNative.FontSize == 32 &&
                    firstExecutions == 3);

                Check("Other subscriber remains functional after failure",
                    secondNative.FontSize == 32 &&
                    secondExecutions == 3);

                UnmountNative(firstNative);
                UnmountNative(secondNative);
            }

            // Multiple subscriber exceptions
            {
                var state = new UIState<int>(16);
                int executions = 0;

                UIText CreateConsumer() =>
                    new UIText("Consumer")
                        .Native(x =>
                        {
                            executions++;

                            var value = state.Value;

                            if (value == 24)
                                throw new InvalidOperationException(
                                    "Subscriber failure.");

                            x.FontSize = value;
                        });

                var first = MountNative<TextBlock>(CreateConsumer());
                var second = MountNative<TextBlock>(CreateConsumer());

                int exceptionCount = 0;

                try
                {
                    state.Value = 24;
                }
                catch (AggregateException ex)
                {
                    exceptionCount = ex.Flatten().InnerExceptions.Count;
                }

                Check("Multiple subscriber failures are aggregated",
                    exceptionCount == 2);

                Check("All failing subscribers execute",
                    executions == 4);

                state.Value = 32;

                Check("All subscribers recover after aggregate failure",
                    first.FontSize == 32 &&
                    second.FontSize == 32 &&
                    executions == 6);

                UnmountNative(first);
                UnmountNative(second);
            }

            // State mutation during initial reactive execution
            {
                var state = new UIState<int>(16);

                var element = new UIText("Invalid mutation")
                    .Native(x =>
                    {
                        x.FontSize = state.Value;
                        state.Value = 24;
                    });

                var native = MountNative<InfoBar>(element);

                Check("State mutation during initial effect rejected",
                    native.IsOpen);

                Check("Rejected reactive mutation preserves state",
                    state.Value == 16);

                state.Value = 32;

                Check("Failed mutating effect disposed",
                    state.Value == 32);

                UnmountNative(native);
            }

            // State mutation during subsequent reactive execution
            {
                var source = new UIState<int>(16);
                var target = new UIState<int>(0);

                var element = new UIText("Mutation guard")
                    .Native(x =>
                    {
                        var value = source.Value;

                        if (value == 24)
                            target.Value = 1;

                        x.FontSize = value;
                    });

                var native = MountNative<TextBlock>(element);

                ExpectTypedException<AggregateException>(
                    "State mutation during subsequent effect rejected",
                    () => source.Value = 24);

                Check("Rejected target mutation preserves target state",
                    target.Value == 0);

                Check("Source state remains committed after effect failure",
                    source.Value == 24);

                source.Value = 32;

                Check("Effect recovers after mutation rejection",
                    native.FontSize == 32);

                UnmountNative(native);
            }

            // Ordinary event callbacks may mutate state
            {
                var state = new UIState<int>(16);

                var text = new UIText("Event consumer")
                    .Native(x => x.FontSize = state.Value);

                var button = new UIButton("Change")
                {
                    OnClick = () => state.Value = 24
                };

                var root = new UIStack()
                    .With(text)
                    .With(button);

                var native = MountNative<StackPanel>(root);
                var textNative = (TextBlock)native.Children[0];

                button.OnClick?.Invoke();

                Check("Ordinary event callback may mutate UIState",
                    state.Value == 24);

                Check("Event callback mutation updates native consumer",
                    textNative.FontSize == 24);

                UnmountNative(native);
            }

            // Logical property mutation during reactive execution
            {
                var state = new UIState<int>(16);

                var element = new UIText("Original");

                element.Native(x =>
                {
                    x.FontSize = state.Value;

                    if (state.Value == 24)
                        element.Text.Value = "Changed";
                });

                var native = MountNative<TextBlock>(element);

                bool mutationRejected = false;

                try
                {
                    state.Value = 24;
                }
                catch (AggregateException ex)
                {
                    mutationRejected = ex.Flatten().InnerExceptions
                        .Any(x => x is InvalidOperationException &&
                            x.Message.Contains("State mutation during reactive execution"));
                }

                Check("Logical property mutation during reactive execution rejected",
                    mutationRejected);

                Check("Rejected logical property mutation preserves value",
                    element.Text.Value == "Original");

                Check("Rejected logical property mutation preserves native text",
                    native.Text == "Original");

                Check("Source state remains committed after property mutation rejection",
                    state.Value == 24);

                state.Value = 32;

                Check("Effect recovers after logical property mutation rejection",
                    native.FontSize == 32);

                UnmountNative(native);
            }

            // Recursive effect execution
            {
                var state = new UIState<int>(16);

                var element = new UIText("Recursive");

                element.Native(x =>
                {
                    x.FontSize = state.Value;

                    if (state.Value == 24)
                        element.Name = "Changed";
                }, nameof(UIText.Name));

                var native = MountNative<TextBlock>(element);

                bool recursionRejected = false;

                try
                {
                    state.Value = 24;
                }
                catch (AggregateException ex)
                {
                    recursionRejected = ex.Flatten().InnerExceptions
                        .Any(x => x is InvalidOperationException &&
                            x.Message.Contains("Recursive reactive execution"));
                }

                Check("Recursive reactive execution rejected",
                    recursionRejected);

                state.Value = 32;

                Check("Effect recovers after recursive execution rejection",
                    native.FontSize == 32);

                UnmountNative(native);
            }

            // Thread affinity
            {
                var state = new UIState<int>(16);

                var element = new UIText("Thread affinity")
                    .Native(x => x.FontSize = state.Value);

                var native = MountNative<TextBlock>(element);

                bool rejected = await Task.Run(() =>
                {
                    try
                    {
                        state.Value = 24;
                        return false;
                    }
                    catch (InvalidOperationException)
                    {
                        return true;
                    }
                });

                Check("Wrong-thread state mutation rejected",
                    rejected);

                Check("Wrong-thread mutation preserves state",
                    state.Value == 16);

                Check("Wrong-thread mutation preserves native control",
                    native.FontSize == 16);

                state.Value = 32;

                Check("Owning-thread mutation remains functional",
                    native.FontSize == 32);

                UnmountNative(native);

                bool released = await Task.Run(() =>
                {
                    try
                    {
                        state.Value = 40;
                        return true;
                    }
                    catch (InvalidOperationException)
                    {
                        return false;
                    }
                });

                Check("Last effect disposal releases state thread affinity",
                    released && state.Value == 40);

                var remounted = MountNative<TextBlock>(element);

                Check("Remount reacquires state with current value",
                    remounted.FontSize == 40);

                UnmountNative(remounted);
            }

            // Shared state retains affinity until last consumer removed
            {
                var state = new UIState<int>(16);

                var first = MountNative<TextBlock>(
                    new UIText("First")
                        .Native(x => x.FontSize = state.Value));

                var second = MountNative<TextBlock>(
                    new UIText("Second")
                        .Native(x => x.FontSize = state.Value));

                UnmountNative(first);

                bool rejected = await Task.Run(() =>
                {
                    try
                    {
                        state.Value = 24;
                        return false;
                    }
                    catch (InvalidOperationException)
                    {
                        return true;
                    }
                });

                Check("Remaining consumer retains state affinity",
                    rejected);

                Check("Remaining consumer unaffected by rejected mutation",
                    second.FontSize == 16);

                UnmountNative(second);

                bool released = await Task.Run(() =>
                {
                    try
                    {
                        state.Value = 32;
                        return true;
                    }
                    catch (InvalidOperationException)
                    {
                        return false;
                    }
                });

                Check("Final consumer releases shared state affinity",
                    released && state.Value == 32);
            }

            // Nested container cleanup
            {
                var state = new UIState<int>(16);
                int executions = 0;

                var root = new UIStack()
                    .With(new UIExpander("Outer")
                        .With(new UIStack()
                            .With(new UIText("Nested")
                                .Native(x =>
                                {
                                    executions++;
                                    x.FontSize = state.Value;
                                }))));

                var native = MountNative<StackPanel>(root);

                Check("Deeply nested reactive effect initializes",
                    executions == 1);

                state.Value = 24;

                Check("Deeply nested reactive effect updates",
                    executions == 2);

                UnmountNative(native);

                state.Value = 32;

                Check("Recursive unmount disposes nested reactive effect",
                    executions == 2);
            }

            // ========================================
            // LARGE TREE RENDERING
            // ========================================

            Section("Large tree rendering");

            {
                foreach (int size in new[] { 100, 500, 1000 })
                {
                    var root = new UIStack();

                    for (int i = 0; i < size; i++)
                        root.Add(new UIText($"Element {i}"));

                    var control = MountNative<Panel>(root);

                    Check($"Logical tree contains {size} elements",
                        root.Children.Count == size);

                    Check($"Native tree contains {size} elements",
                        control.Children.Count == size);

                    UnmountNative(control);
                }
            }

            // ========================================
            // COLLECTION STRESS TEST
            // ========================================

            Section("Collection stress test");

            {
                var root = new UIStack();
                var control = MountNative<Panel>(root);

                for (int i = 0; i < 500; i++)
                    root.Add(new UIText($"Element {i}"));

                Check("Stress insertion logical count", root.Children.Count == 500);
                Check("Stress insertion native count", control.Children.Count == 500);

                for (int i = 0; i < 250; i++)
                    root.Children.RemoveAt(0);

                Check("Stress removal logical count", root.Children.Count == 250);
                Check("Stress removal native count", control.Children.Count == 250);

                root.Clear();

                Check("Stress clear logical count", root.Children.Count == 0);
                Check("Stress clear native count", control.Children.Count == 0);

                UnmountNative(control);
            }
            WinUIRenderer.ErrorMode = RenderErrorMode.Show;
            Section("Conditional eligibility and root lifecycle");
            {
                var root = new UIStack();
                var a = new UIText("A");
                var b = new UIText("B");
                bool visible = false;
                a.Predicate = () => visible;
                root.Add(a); root.Add(b);
                Mount(root);
                Check("Initial predicate", NativeOrder() == "B" && !a.IsEligible);
                visible = true;
                Check("Explicit invalidation required", NativeOrder() == "B");
                a.InvalidateConditions();
                Check("Invalidation restores order", NativeOrder() == "A,B");
                a.Predicate = () => false;
                Check("Predicate assignment hides child", NativeOrder() == "B");
                a.Predicate = null;
                Check("Null predicate restores child", NativeOrder() == "A,B");
                root.Predicate = () => false;
                Check("Root hidden", ((Border)host.Content!).Child == null);
                Check("Hidden root retains affinity", await RejectBackground(() => a.Name = "Ghost"));
                root.Predicate = null;
                Check("Root restored", NativeOrder() == "A,B");
                var old = (TextBlock)NativePanel().Children[0];
                root.Predicate = () => false;
                a.Text.Value = "Updated";
                Check("Hidden root cleans subscriptions", old.Text == "A");
                root.Predicate = null;
                Check("Recreated root reflects state", NativeOrder() == "Updated,B");
            }
            Section("Constraints and structural propagation");
            {
                var root = new UIStack();
                var nested = new UIStack { Constraint = (_, eligible, total) => eligible > 0 };
                root.Add(nested);
                Mount(root);
                Check("Empty constrained container hidden", NativePanel().Children.Count == 0);
                var child = new UIText("Child");
                nested.Add(child);
                Check("Insertion restores container", NativePanel().Children.Count == 1);
                child.Predicate = () => false;
                Check("Child predicate propagates", NativePanel().Children.Count == 0);
                child.Predicate = null;
                Check("Child eligibility restores ancestor", NativePanel().Children.Count == 1);
                child.Remove();
                Check("Removal hides container", NativePanel().Children.Count == 0);
                nested.Add(child);
                nested.Clear();
                Check("Clear hides container", NativePanel().Children.Count == 0);
            }
            Section("Conditional collection synchronization");
            {
                var root = new UIStack();
                var a = new UIText("A"); var b = new UIText("B") { Predicate = () => false }; var c = new UIText("C");
                root.Add(a); root.Add(c); Mount(root);
                root.Children.Insert(1,b);
                Check("Ineligible insertion omitted", NativeOrder() == "A,C");
                root.Children.Move(1,0);
                b.Predicate = null;
                Check("Moved hidden child restored in order", NativeOrder() == "B,A,C");
                root.Children[1] = new UIText("D") { Predicate = () => false };
                Check("Ineligible replacement omitted", NativeOrder() == "B,C");
                b.Remove(); root.Clear();
                Check("Conditional clear", NativePanel().Children.Count == 0);
            }
            Section("Transactional rollback");
            {
                var root = new UIStack(); var a = new UIText("A"); var b = new UIText("B");
                root.Add(a); root.Add(b);
                bool fail = false;
                root.Constraint = (_, _, _) => fail ? throw new InvalidOperationException("Test") : true;
                Mount(root);
                var native = NativePanel().Children[0];
                var candidate = new UIText("Candidate");
                int notifications = 0;
                root.Children.CollectionChanged += (_, _) => notifications++;
                fail = true;
                ExpectException("Insert rollback", () => root.Children.Insert(1,candidate));
                ExpectException("Replace rollback", () => root.Children[0] = candidate);
                ExpectException("Remove rollback", () => root.Children.RemoveAt(0));
                ExpectException("Move rollback", () => root.Children.Move(0,1));
                ExpectException("Clear rollback", () => root.Clear());
                Check("Rollback preserves order and ownership", root.Children.SequenceEqual(new FlowUI.WinUI.Core.UIElement[] { a,b }) && a.Parent == root && b.Parent == root && candidate.Parent == null);
                Check("Rollback preserves native identity", ReferenceEquals(native, NativePanel().Children[0]) && NativeOrder() == "A,B");
                Check("Rollback suppresses notifications", notifications == 0);
                fail = false;
                root.Add(candidate);
                Check("Recovery after rollback", NativeOrder() == "A,B,Candidate");
                var broken = new UIText("Broken") { Predicate = () => throw new InvalidOperationException("Test") };
                ExpectException("Throwing inserted predicate rolls back", () => root.Add(broken));
                Check("Failed insertion detached", broken.Parent == null && root.Children.Count == 3);
                ExpectException("Predicate assignment rollback", () => a.Predicate = () => throw new InvalidOperationException("Test"));
                Check("Predicate restored", a.Predicate == null && a.IsEligible);
                var constraint = root.Constraint;
                ExpectException("Constraint assignment rollback", () => root.Constraint = (_,_,_) => throw new InvalidOperationException("Test"));
                Check("Constraint restored", root.Constraint == constraint);
            }
            Section("Partial eligibility rollback");
            {
                bool visible = true; bool fail = false;
                var root = new UIStack();
                var a = new UIText("A") { Predicate = () => visible };
                var b = new UIText("B") { Predicate = () => visible };
                var c = new UIText("C") { Predicate = () => fail ? throw new InvalidOperationException("Test") : true };
                root.Add(a); root.Add(b); root.Add(c); Mount(root);
                int changes = 0; a.PropertyChanged += (_,e) => { if(e.PropertyName == nameof(a.IsEligible)) changes++; };
                visible = false; fail = true;
                ExpectException("Partial evaluation fails", () => root.InvalidateConditions());
                Check("Eligibility rolled back", a.IsEligible && b.IsEligible && NativeOrder() == "A,B,C" && changes == 0);
                fail = false; root.InvalidateConditions();
                Check("Partial rollback recovery", NativeOrder() == "C" && changes == 1);
            }
            Section("Notification exception safety");
            {
                var root = new UIStack(); var a = new UIText("A"); var b = new UIText("B");
                bool visible = true;
                a.Predicate = () => visible; b.Predicate = () => visible;
                a.PropertyChanged += (_,e) => { if(e.PropertyName == nameof(a.IsEligible)) throw new InvalidOperationException("Test"); };
                root.Add(a); root.Add(b); Mount(root);
                visible = false;
                bool caught = false;
                try { root.InvalidateConditions(); } catch(AggregateException) { caught = true; }
                Check("Eligibility notification failure aggregated", caught);
                Check("All eligibility notifications delivered", NativePanel().Children.Count == 0 && !a.IsEligible && !b.IsEligible);
                root.Children.CollectionChanged += (_,_) => throw new InvalidOperationException("Test");
                caught = false;
                try { root.Add(new UIText("C")); } catch(AggregateException) { caught = true; }
                Check("Collection notification failure committed", caught && NativeOrder() == "C" && root.Children.Count == 3);
            }
            Section("Conditional reentrancy");
            {
                var root = new UIStack(); var a = new UIText("A"); root.With(a); Mount(root);
                ExpectException("Predicate structural mutation rejected", () => a.Predicate = () => { root.Add(new UIText("Ghost")); return true; });
                ExpectException("Recursive invalidation rejected", () => a.Predicate = () => { root.InvalidateConditions(); return true; });
                ExpectException("Constraint clear rejected", () => root.Constraint = (_,_,_) => { root.Clear(); return true; });
                Check("Reentrancy rollback", root.Children.Count == 1 && a.Predicate == null && root.Constraint == null && NativeOrder() == "A");
            }
            Section("Independent root ownership and conditional multiple mounts");
            {
                var root = new UIStack(); var child = new UIText("Child"); root.With(child);
                ExpectException("Parented mount rejected", () => WinUIRenderer.Mount(child));
                var first = (Border)WinUIRenderer.Mount(root); var second = (Border)WinUIRenderer.Mount(root);
                var destination = new UIStack();
                try {
                    ExpectException("Mounted root insertion rejected", () => destination.Add(root));
                    root.Predicate = () => false;
                    Check("Both root hosts hidden", first.Child == null && second.Child == null);
                    root.Predicate = null;
                    Check("Both root hosts restored", first.Child is Panel && second.Child is Panel);
                    WinUIRenderer.Unmount(first);
                    ExpectException("Partial unmount still rejects insertion", () => destination.Add(root));
                } finally { WinUIRenderer.Unmount(first); WinUIRenderer.Unmount(second); }
                destination.Add(root);
                Check("Fully unmounted root insertable", root.Parent == destination);
            }
            Section("Transactional dynamic naming");
            {
                var root = new UIStack(); dynamic ui = root;
                var original = new UIText("Original"); ui.slot = original;
                Mount(root);
                var candidate = new UIText("Candidate") { Name = "previous", Predicate = () => throw new InvalidOperationException("Test") };
                int changes = 0; candidate.PropertyChanged += (_,e) => { if(e.PropertyName == nameof(candidate.Name)) changes++; };
                ExpectException("Named insertion rollback", () => { ui.newSlot = candidate; });
                ExpectException("Named replacement rollback", () => { ui.slot = candidate; });
                Check("Failed named assignment preserves name and ownership", candidate.Name == "previous" && candidate.Parent == null && original.Parent == root && root["slot"] == original && changes == 0);
                candidate.Predicate = null; ui.slot = candidate;
                Check("Named replacement commits", candidate.Name == "slot" && original.Parent == null && NativeOrder() == "Candidate" && changes == 1);
            }
            Section("Deferred deletion rollback");
            {
                WinUIRenderer.ErrorMode = RenderErrorMode.DeferredDelete;
                var root = new UIStack(); var broken = Broken();
                bool fail = false;
                root.Constraint = (_,_,_) => fail ? throw new InvalidOperationException("Test") : true;
                Mount(root); root.Add(broken); fail = true;
                await FlushDispatcher();
                Check("Failed deferred deletion retains ownership", broken.Parent == root && root.Children.Count == 1);
                fail = false; broken.Remove();
                Check("Deferred deletion recovery", root.Children.Count == 0);
                WinUIRenderer.ErrorMode = RenderErrorMode.Show;
            }

            Section("Logical tagging");
            {
                var text = new UIText("Tags");
                var tags = text.Tags;
                int notifications = 0;
                text.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(text.Tags)) notifications++; };
                Check("Initially empty tags", tags.Count == 0);
                Check("Tag wrapper stable", ReferenceEquals(tags, text.Tags));
                Check("Add returns true", text.AddTag("Heading"));
                Check("Live wrapper updated", tags.Contains("Heading"));
                Check("Duplicate rejected", !text.AddTag("Heading"));
                Check("Duplicate does not notify", notifications == 1);
                Check("Case sensitive tags", text.AddTag("heading"));
                Check("Both cases retained", tags.Count == 2);
                Check("Missing removal returns false", !text.RemoveTag("Missing"));
                Check("Missing removal does not notify", notifications == 2);
                Check("Existing removal returns true", text.RemoveTag("Heading"));
                Check("Removal reflected in wrapper", !tags.Contains("Heading") && tags.Contains("heading"));
                Check("Removal notifies", notifications == 3);
                Check("Fluent tag returns original", ReferenceEquals(text, text.Tag("Other")));
                Check("Fluent tag registered", tags.Contains("Other"));
                text.ClearTags();
                Check("Clear updates wrapper", tags.Count == 0);
                Check("Clear notifies once", notifications == 5);
                text.ClearTags();
                Check("Empty clear silent", notifications == 5);
                ExpectTypedException<ArgumentNullException>("Null tag rejected", () => text.AddTag(null!));
                ExpectTypedException<ArgumentException>("Empty tag rejected", () => text.AddTag(""));
                ExpectTypedException<ArgumentException>("Whitespace tag rejected", () => text.RemoveTag(" "));
                Check("Invalid tags leave collection unchanged", tags.Count == 0 && notifications == 5);
                Check("Generic element supports tags", new UI<TextBlock>().Tag("Generic").Tags.Contains("Generic"));
                var native = MountNative<TextBlock>(text);
                Check("Mounted tag mutation respects affinity", await RejectBackground(() => text.AddTag("WrongThread")));
                UnmountNative(native);
            }

            Section("Untracked execution");
            {
                var before = new UIState<int>(0);
                var ignored = new UIState<int>(0);
                var after = new UIState<int>(0);
                int calls = 0;
                using var effect = new ReactiveEffect(() =>
                {
                    calls++;
                    _ = before.Value;
                    ReactiveEffect.Untracked(() => { _ = ignored.Value; });
                    _ = after.Value;
                });
                effect.Run();
                Check("Untracked effect initializes", calls == 1);
                ignored.Value++;
                Check("Untracked read ignored", calls == 1);
                before.Value++;
                Check("Tracking before untracked preserved", calls == 2);
                after.Value++;
                Check("Tracking after untracked restored", calls == 3);
                Check("Untracked returns value", ReactiveEffect.Untracked(() => 42) == 42);
                ReactiveEffect.Untracked(() => { ignored.Value = 10; });
                Check("Untracked outside effect allows writes", ignored.Value == 10);
                using var writer = new ReactiveEffect(() => ReactiveEffect.Untracked(() => { ignored.Value = 11; }));
                ExpectException("Untracked retains reactive mutation guard", writer.Run);
                Check("Rejected mutation unchanged", ignored.Value == 10);
                int recovered = 0;
                using var recovery = new ReactiveEffect(() =>
                {
                    recovered++;
                    try { ReactiveEffect.Untracked((Action)(() => throw new InvalidOperationException())); }
                    catch (InvalidOperationException) { }
                    _ = after.Value;
                });
                recovery.Run();
                after.Value++;
                Check("Exception restores tracking", recovered == 2);
                int nestedCalls = 0;
                using var nested = new ReactiveEffect(() => { nestedCalls++; _ = ignored.Value; });
                ReactiveEffect.Untracked(nested.Run);
                ignored.Value++;
                Check("Nested effect tracks independently", nestedCalls == 2);
                effect.Dispose();
                before.Value++;
                Check("Disposed effect no longer runs", calls == 4);
            }

            Section("Passive and conditional templates");
            {
                var state = new UIState<int>(20);
                var reactive = new UIState<int>(0);
                var order = new List<string>();
                var key = TemplateRegistry.Register<TextBlock>($"OmnibusPassive_{Guid.NewGuid():N}", x => { order.Add("template"); x.FontSize = state.Value; });
                int predicateCalls = 0;
                var child = new UIText("Child").Tag("Heading")
                    .Template(key, x => { predicateCalls++; return x.Tags.Contains("Heading"); })
                    .Native(x => { order.Add("native"); x.MinWidth = reactive.Value; })
                    .Template(TextTemplates.Caption);
                var root = new UIStack().TemplateScope((TextBlock x) => { order.Add("scope"); x.Opacity = state.Value / 100.0; }).With(child);
                Check("Conditional predicate deferred", predicateCalls == 0);
                var panel = MountNative<StackPanel>(root);
                var native = (TextBlock)panel.Children[0];
                Check("Scope and local ordering", string.Join(",", order) == "scope,template,native");
                Check("Conditional template matched", predicateCalls == 1);
                Check("Later template wins", native.FontSize == 12);
                Check("Scope styling retained", Math.Abs(native.Opacity - 0.2) < 0.000001);
                state.Value = 30;
                Check("Passive state reads do not rerun", order.Count == 3 && Math.Abs(native.Opacity - 0.2) < 0.000001);
                reactive.Value = 10;
                Check("Native remains reactive", native.MinWidth == 10 && order.Count == 4);
                Check("Reactive native does not replay templates", predicateCalls == 1);
                child.RemoveTag("Heading");
                Check("Tag change does not restyle", predicateCalls == 1);
                UnmountNative(panel);
                order.Clear();
                panel = MountNative<StackPanel>(root);
                Check("Remount reevaluates predicate", predicateCalls == 2);
                Check("Rejected template skipped", string.Join(",", order) == "scope,native");
                Check("Remount reads latest passive state", Math.Abs(((TextBlock)panel.Children[0]).Opacity - 0.3) < 0.000001);
                UnmountNative(panel);
                ExpectTypedException<ArgumentNullException>("Null local predicate rejected", () => new UIText("X").Template(key, null!));
                ExpectTypedException<KeyNotFoundException>("Missing conditional template rejected", () => new UIText("X").Template(new TemplateKey<TextBlock>(Guid.NewGuid().ToString()), static _ => true));
                var byName = new UIText("Name", "Heading").Template("Heading", static x => x.Name == "Heading");
                var named = MountNative<TextBlock>(byName);
                Check("String conditional template supported", named.FontSize == 18);
                UnmountNative(named);
                var rejected = MountNative<TextBlock>(new UIText("Rejected").Template(TextTemplates.Heading, static _ => false).Template(TextTemplates.Caption));
                Check("Rejected template preserves subsequent configuration", rejected.FontSize == 12);
                UnmountNative(rejected);
            }

            Section("Conditional template scopes");
            {
                var root = new UIStack().TemplateScope((TextBlock x) => x.FontSize = 10)
                    .TemplateScope(TextTemplates.Heading, static x => x.Tags.Contains("Heading"));
                var nested = new UIStack().TemplateScope((TextBlock x) => x.FontSize = 25, static x => x.Name == "Special");
                var heading = new UIText("Heading", "Special").Tag("Heading");
                var plain = new UIText("Plain");
                nested.With(heading).With(plain).With(new UI<TextBlock>().Tag("Heading"));
                root.Add(nested);
                var panel = MountNative<StackPanel>(root);
                var inner = (StackPanel)panel.Children[0];
                Check("Ancestor predicate sees descendant target", ((TextBlock)inner.Children[0]).FontSize == 25);
                Check("Nonmatching conditional scopes skipped", ((TextBlock)inner.Children[1]).FontSize == 10);
                Check("Generic wrapper receives matching scope", ((TextBlock)inner.Children[2]).FontSize == 18);
                Check("Ancestor styling composes with nearer scope", ((TextBlock)inner.Children[0]).FontWeight.Weight == Microsoft.UI.Text.FontWeights.SemiBold.Weight);
                plain.Tag("Heading");
                Check("Tag change leaves existing scope unchanged", ((TextBlock)inner.Children[1]).FontSize == 10);
                nested.Add(new UIText("New").Tag("Heading"));
                Check("Dynamic child evaluates scope", ((TextBlock)inner.Children[3]).FontSize == 18);
                nested.Add(new UIText("Local").Tag("Heading").Template(TextTemplates.Caption));
                Check("Local template overrides conditional scope", ((TextBlock)inner.Children[4]).FontSize == 12);
                UnmountNative(panel);
                panel = MountNative<StackPanel>(root);
                Check("Remount evaluates current tags", ((TextBlock)((StackPanel)panel.Children[0]).Children[1]).FontSize == 18);
                UnmountNative(panel);
                int wrongTypeCalls = 0;
                var exact = new UIText("Exact").TemplateScope((FrameworkElement x) => wrongTypeCalls++, _ => true);
                var exactNative = MountNative<TextBlock>(exact);
                Check("Scope uses exact native type", wrongTypeCalls == 0);
                UnmountNative(exactNative);
                ExpectTypedException<ArgumentNullException>("Null scope predicate rejected", () => new UIStack().TemplateScope(TextTemplates.Heading, null!));
                var structural = new UIStack().TemplateScope((TextBlock x) => x.FontSize = 28, static x => x.Parent is UIStack p && p.Children.Count == 2)
                    .With(new UIText("Visible")).With(new UIText("Hidden").When(() => false));
                var structuralNative = MountNative<StackPanel>(structural);
                Check("Scope sees all logical children including hidden", structuralNative.Children.Count == 1 && ((TextBlock)structuralNative.Children[0]).FontSize == 28);
                UnmountNative(structuralNative);
            }

            Section("Explicit reactive templates");
            {
                var selection = new UIState<int>(0);
                var incidental = new UIState<int>(20);
                int selections = 0, applications = 0;
                var key = TemplateRegistry.Register<TextBlock>($"OmnibusReactive_{Guid.NewGuid():N}", x => { applications++; x.FontSize = incidental.Value; });
                var element = new UIText("Reactive template").ReactiveTemplate(() => { selections++; return selection.Value < 2 ? key : TextTemplates.Caption; });
                Check("Reactive selector deferred", selections == 0);
                var native = MountNative<TextBlock>(element);
                Check("Reactive key initially applied", native.FontSize == 20 && selections == 1 && applications == 1);
                incidental.Value = 24;
                Check("Selected template reads untracked", selections == 1 && applications == 1 && native.FontSize == 20);
                selection.Value = 1;
                Check("Same selected key reapplied", selections == 2 && applications == 2 && native.FontSize == 24);
                selection.Value = 2;
                Check("Reactive key switches", native.FontSize == 12 && selections == 3);
                UnmountNative(native);
                selection.Value = 0;
                Check("Unmount disposes selector", selections == 3);
                native = MountNative<TextBlock>(element);
                Check("Remount selects current key", selections == 4 && native.FontSize == 24);
                UnmountNative(native);
                var inline = new UIText("Inline").ReactiveTemplate(() =>
                {
                    int size = selection.Value == 0 ? 16 : 32;
                    return (Action<TextBlock>)(x => { x.FontSize = size; x.MinWidth = incidental.Value; });
                });
                native = MountNative<TextBlock>(inline);
                Check("Inline selector initializes", native.FontSize == 16 && native.MinWidth == 24);
                incidental.Value = 30;
                Check("Inline action reads untracked", native.MinWidth == 24);
                selection.Value = 1;
                Check("Inline selector reruns", native.FontSize == 32 && native.MinWidth == 30);
                UnmountNative(native);
                ExpectTypedException<ArgumentNullException>("Null key selector rejected", () => new UIText("X").ReactiveTemplate((Func<TemplateKey<TextBlock>>)null!));
                ExpectTypedException<ArgumentNullException>("Null inline selector rejected", () => new UIText("X").ReactiveTemplate((Func<Action<TextBlock>>)null!));
                var invalid = MountNative<InfoBar>(new UIText("Invalid").ReactiveTemplate(() => (Action<TextBlock>)null!));
                Check("Null selected action renders error", invalid.IsOpen);
                UnmountNative(invalid);
                var missing = MountNative<InfoBar>(new UIText("Missing").ReactiveTemplate(() => new TemplateKey<TextBlock>(Guid.NewGuid().ToString())));
                Check("Missing selected key renders error", missing.IsOpen);
                UnmountNative(missing);
            }

            Section("Stylesheets and convention documentation");
            {
                var stylesheet = new RegressionStylesheet();
                Check("Conventions enabled by default", stylesheet.ConventionsEnabled);
                Check("Every rule documented", stylesheet.Conventions.Count == 4);
                var first = stylesheet.Conventions[0];
                var second = stylesheet.Conventions[1];
                Check("Inline identity derived", first.NativeType == typeof(TextBlock) && first.TemplateName == null && !first.HasPredicate);
                Check("Key identity derived", second.NativeType == typeof(TextBlock) && second.TemplateName == TextTemplates.Heading.Name && second.HasPredicate);
                Check("Rule order retained", stylesheet.Conventions.Select(x => x.Order).SequenceEqual(new[] { 1, 2, 3, 4 }));
                Check("Explanation retained", second.Explanation == "Section headings.");
                Check("Supplementary data retained", second.Data.OfType<string>().SequenceEqual(new[] { "Metadata", "More" }));
                Check("Convention data read-only", second.Data is ICollection<object> data && data.IsReadOnly);
                Check("Convention collection read-only", stylesheet.Conventions is ICollection<Convention> conventions && conventions.IsReadOnly);
                ExpectTypedException<ArgumentNullException>("Null supplementary data rejected", () => second.AddData(null!));
                var root = new UIStack().Stylesheet(stylesheet).With(new UIText("Plain")).With(new UIText("Heading").Tag("Heading")).With(new UIText("Both").Tag("Heading").Tag("Important"));
                var panel = MountNative<StackPanel>(root);
                Check("Stylesheet origin styled", panel.Spacing == 4);
                Check("Unconditional inline rule applied", ((TextBlock)panel.Children[0]).FontSize == 12);
                Check("Conditional key applied", ((TextBlock)panel.Children[1]).FontSize == 18);
                Check("Matching rules compose in order", ((TextBlock)panel.Children[2]).FontSize == 32);
                root.Add(new UIText("Dynamic").Tag("Heading"));
                Check("Dynamic child inherits stylesheet", ((TextBlock)panel.Children[3]).FontSize == 18);
                root.Add(new UIText("Local").Tag("Heading").Template(TextTemplates.Caption));
                Check("Local template overrides stylesheet", ((TextBlock)panel.Children[4]).FontSize == 12);
                var other = MountNative<StackPanel>(new UIStack().Stylesheet(stylesheet).With(new UIText("Other").Tag("Heading")));
                Check("Stylesheet reusable", ((TextBlock)other.Children[0]).FontSize == 18);
                Check("Application does not duplicate conventions", stylesheet.Conventions.Count == 4);
                UnmountNative(other);
                UnmountNative(panel);
                var doc = ConventionDocumentation.Generate(stylesheet);
                Check("Documentation identifies stylesheet", doc.Contains("# RegressionStylesheet"));
                Check("Documentation reports enforcement", doc.Contains("Conventions enabled: True"));
                Check("Documentation reports count", doc.Contains("Documented rules: 4"));
                Check("Documentation includes native type", doc.Contains(typeof(TextBlock).FullName!));
                Check("Documentation includes template identity", doc.Contains("Template: Heading") && doc.Contains("Template: Inline"));
                Check("Documentation includes applicability", doc.Contains("Applicability: Conditional") && doc.Contains("Applicability: Unconditional"));
                Check("Documentation includes explanation", doc.Contains("Section headings."));
                Check("Documentation preserves rule order", doc.IndexOf("## Rule 1", StringComparison.Ordinal) < doc.IndexOf("## Rule 4", StringComparison.Ordinal));
                Check("Documentation ignores supplementary data", !doc.Contains("Metadata"));
                ExpectTypedException<ArgumentNullException>("Null documentation target rejected", () => ConventionDocumentation.Generate(null!));
                ExpectTypedException<ArgumentNullException>("Null stylesheet rejected", () => new UIStack().Stylesheet(null!));
                var invalid = new RegressionRuleProbe();
                string message = "";
                try { invalid.Missing(); } catch (InvalidOperationException ex) { message = ex.Message; }
                Check("Missing convention diagnostic identifies rule", message.Contains("RegressionRuleProbe") && message.Contains("Rule 1") && message.Contains("TextBlock") && message.Contains("Heading") && message.Contains("unconditional"));
                ExpectException("Whitespace explanation rejected", invalid.Empty);
                Check("Rejected rules do not add conventions", invalid.Conventions.Count == 0);
                invalid.Valid();
                Check("Rejected rules do not consume order", invalid.Conventions.Single().Order == 1);
                var optional = new RegressionRuleProbe(false);
                optional.Missing(); optional.Valid();
                Check("Explicit opt-out accepted", !optional.ConventionsEnabled);
                Check("Optional documentation retained", optional.Conventions.Count == 1 && optional.Conventions[0].Order == 2);
                var optionalNative = MountNative<StackPanel>(new UIStack().Stylesheet(optional).With(new UIText("Optional")));
                Check("Undocumented rule still applies", ((TextBlock)optionalNative.Children[0]).FontSize == 18);
                UnmountNative(optionalNative);
                Check("Opt-out reflected in documentation", ConventionDocumentation.Generate(optional).Contains("Conventions enabled: False"));
            }

            Section("Logical and combined stylesheet configuration");

            // Application ordering and retained matching
            {
                var order = new List<string>();
                int matches = 0;

                var sheet = new ConfigurationStylesheet();

                sheet.Native<TextBlock>(x =>
                {
                    order.Add("Native 1");
                    x.FontSize = 20;
                });

                sheet.Logical<UIText>(x =>
                {
                    order.Add("Logical 1");
                    x.Text.Value = "Prepared";
                });

                sheet.Combined<UIText, TextBlock>(
                    configure: x =>
                    {
                        order.Add("Logical 2");
                        x.Text.Value = "Configured";
                    },
                    native: x =>
                    {
                        order.Add("Native 2");
                        x.FontSize = 30;
                    },
                    predicate: x =>
                    {
                        matches++;
                        return ((UIText)x).Text.Value == "Prepared";
                    });

                var text = new UIText("Original");
                var root = new UIStack().Stylesheet(sheet).With(text);

                var panel = MountNative<StackPanel>(root);
                var native = (TextBlock)panel.Children[0];

                Check("Logical configuration mutates actual component",
                    text.Text.Value == "Configured");

                Check("Initial native synchronization receives configured value",
                    native.Text == "Configured");

                Check("Combined rule retains original predicate match",
                    matches == 1 && native.FontSize == 30);

                Check("Logical and native phases preserve declaration order",
                    order.SequenceEqual(new[]
                    {
            "Logical 1", "Logical 2",
            "Native 1", "Native 2"
                    }));

                text.Text.Value = "Updated";

                Check("Ordinary changes do not reevaluate stylesheet",
                    matches == 1 && order.Count == 4 &&
                    native.Text == "Updated");

                UnmountNative(panel);

                Check("Logical configuration persists after unmount",
                    text.Text.Value == "Updated");

                panel = MountNative<StackPanel>(root);

                Check("Remount reapplies both configuration phases",
                    matches == 2 && order.Count == 8 &&
                    panel.Children[0] is TextBlock recreated &&
                    recreated.Text == "Configured" &&
                    recreated.FontSize == 30);

                UnmountNative(panel);
            }

            // Assignable logical matching and exact native matching
            {
                var sheet = new ConfigurationStylesheet();

                int logicalCalls = 0;
                int nativeCalls = 0;

                sheet.Logical<FlowUI.WinUI.Core.UIElement>(
                    _ => logicalCalls++);

                sheet.Native<FrameworkElement>(
                    _ => nativeCalls++);

                var root = new UIStack().Stylesheet(sheet)
                    .With(new UIText("Text"))
                    .With(new UIButton("Button"));

                var panel = MountNative<StackPanel>(root);

                Check("Logical rules match derived component types",
                    logicalCalls == 3);

                Check("Native rules preserve exact type matching",
                    nativeCalls == 0);

                UnmountNative(panel);
            }

            // Conditional recreation and nonreactive matching
            {
                var sheet = new ConfigurationStylesheet();

                var enabled = new UIState<bool>(true);
                bool visible = true;
                int logicalCalls = 0;
                int nativeCalls = 0;

                sheet.Combined<UIText, TextBlock>(
                    configure: _ => logicalCalls++,
                    native: x =>
                    {
                        nativeCalls++;
                        x.FontSize = 30;
                    },
                    predicate: _ => enabled.Value);

                var text = new UIText("Conditional")
                    .When(() => visible);

                var root = new UIStack().Stylesheet(sheet).With(text);
                var panel = MountNative<StackPanel>(root);

                Check("Conditional stylesheet initially applied",
                    logicalCalls == 1 && nativeCalls == 1);

                enabled.Value = false;

                Check("Stylesheet predicate remains nonreactive",
                    logicalCalls == 1 && nativeCalls == 1 &&
                    ((TextBlock)panel.Children[0]).FontSize == 30);

                visible = false;
                root.InvalidateConditions();

                visible = true;
                root.InvalidateConditions();

                Check("Recreation evaluates current stylesheet predicate",
                    panel.Children.Count == 1 &&
                    panel.Children[0] is TextBlock recreated &&
                    recreated.FontSize != 30 &&
                    logicalCalls == 1 && nativeCalls == 1);

                enabled.Value = true;
                visible = false;
                root.InvalidateConditions();

                visible = true;
                root.InvalidateConditions();

                Check("Matching stylesheet reapplied on recreation",
                    logicalCalls == 2 && nativeCalls == 2 &&
                    ((TextBlock)panel.Children[0]).FontSize == 30);

                UnmountNative(panel);
            }

            // Structural safeguards
            {
                var sheet = new ConfigurationStylesheet();

                var root = new UIStack().Stylesheet(sheet);
                var text = new UIText("Protected");
                var candidate = new UIText("Candidate");

                root.Add(text);

                var independent = MountNative<TextBlock>(
                    new UIText("Independent"));

                var independentMount = testMounts[independent];

                sheet.Logical<UIText>(x =>
                {
                    ExpectException("Stylesheet insertion rejected",
                        () => root.Add(candidate));

                    ExpectException("Stylesheet removal rejected",
                        () => x.Remove());

                    ExpectException("Stylesheet rename rejected",
                        () => x.Name = "Changed");

                    ExpectException("Stylesheet predicate mutation rejected",
                        () => x.Predicate = () => false);

                    ExpectException("Stylesheet constraint mutation rejected",
                        () => root.Constraint = (_, _, _) => false);

                    ExpectException("Stylesheet invalidation rejected",
                        () => root.InvalidateConditions());

                    ExpectException("Stylesheet direct evaluation rejected",
                        () => ConditionalEvaluator.Evaluate(root));

                    ExpectException("Stylesheet independent mounting rejected",
                        () => WinUIRenderer.Mount(candidate));

                    ExpectException("Stylesheet independent unmounting rejected",
                        () => WinUIRenderer.Unmount(independentMount));

                    x.Text.Value = "Allowed";
                });

                sheet.Native<TextBlock>(_ =>
                {
                    ExpectException("Native stylesheet structural mutation rejected",
                        () => root.Clear());
                });

                var panel = MountNative<StackPanel>(root);

                Check("Rejected mutations preserve logical structure",
                    root.Children.Count == 1 &&
                    text.Parent == root &&
                    candidate.Parent == null &&
                    text.Name == null &&
                    text.Predicate == null &&
                    root.Constraint == null);

                Check("Ordinary logical configuration remains allowed",
                    panel.Children[0] is TextBlock native &&
                    native.Text == "Allowed");

                Check("Rejected unmount preserves independent representation",
                    independentMount.Child == independent);

                UnmountNative(panel);
                UnmountNative(independent);
            }

            // Failure recovery in both configuration phases
            {
                foreach (bool logicalFailure in new[] { true, false })
                {
                    var sheet = new ConfigurationStylesheet();
                    bool fail = true;

                    sheet.Combined<UIText, TextBlock>(
                        configure: x =>
                        {
                            x.Text.Value = "Configured";

                            if (fail && logicalFailure)
                                throw new InvalidOperationException(
                                    "Logical stylesheet failure.");
                        },
                        native: x =>
                        {
                            if (fail && !logicalFailure)
                                throw new InvalidOperationException(
                                    "Native stylesheet failure.");

                            x.FontSize = 30;
                        });

                    var text = new UIText("Original");
                    var root = new UIStack().Stylesheet(sheet).With(text);

                    var panel = MountNative<StackPanel>(root);

                    string phase = logicalFailure ? "Logical" : "Native";

                    Check($"{phase} stylesheet failure produces error",
                        panel.Children[0] is InfoBar);

                    Check($"{phase} stylesheet failure retains logical changes",
                        text.Text.Value == "Configured");

                    fail = false;

                    text.Remove();
                    root.Add(text);

                    Check($"{phase} stylesheet failure releases guard",
                        text.Parent == root &&
                        panel.Children.Count == 1);

                    Check($"{phase} stylesheet failure permits recovery",
                        panel.Children[0] is TextBlock recovered &&
                        recovered.Text == "Configured" &&
                        recovered.FontSize == 30);

                    UnmountNative(panel);
                }
            }

            Section("Window and application composition");
            {
                var text = new UIText("Hello") { Name = "text" };
                var root = new UIStack { text };
                var window = new UIWindow("main") { Root = root };
                var app = new UIApplication("test") { window };
                Check("Window owns singular root", window.Root == root && root.Parent == null && root.Window == window);
                Check("Descendant resolves application", text.Window == window && text.Application == app);
                Check("Application indexed lookup", app["main"] == window);
                dynamic dynamicApp = app;
                dynamic dynamicWindow = window;
                Check("Dynamic application lookup", ReferenceEquals(dynamicApp.main, window));
                Check("Dynamic window lookup", ReferenceEquals(dynamicWindow.text, text));
                dynamicWindow.text = new UIText("Replacement");
                Check("Window forwards named replacement", text.Parent == null && ((UIText)root["text"]!).Text.Value == "Replacement");
                ExpectException("Window root cannot become a child", () => new UIStack().Add(root));
                ExpectException("Window root cannot be independently mounted", () => WinUIRenderer.Mount(root));
                ExpectException("Root cannot belong to two windows", () => new UIWindow { Root = root });
                ExpectException("Window cannot belong to two applications", () => new UIApplication().Add(window));
                ExpectException("Duplicate window name rejected", () => app.Add(new UIWindow("main")));
                var anonymous = new UIWindow();
                app.Add(anonymous); app.Add(new UIWindow());
                Check("Anonymous windows coexist", app.Windows.Count == 3);
                ExpectException("Duplicate window rename rejected", () => anonymous.Name = "main");
                Check("Failed rename preserves identity", anonymous.Name == null);
                var replacement = new UIWindow();
                app["main"] = replacement;
                Check("Named window replacement retains position", app.Windows[0] == replacement && replacement.Name == "main");
                Check("Replaced window detached", window.Application == null && root.Application == null);
                dynamicApp.extra = window;
                Check("Dynamic application assignment", app["extra"] == window && window.Name == "extra");
                app.Remove(window);
                Check("Removal preserves window content", window.Application == null && window.Root == root);
                window.Root = null;
                Check("Root release clears window ancestry", root.Window == null);
                app.Clear();
                Check("Clear detaches all windows", app.Windows.Count == 0 && replacement.Application == null && anonymous.Application == null);
            }

            Section("Scoped composition transfers");
            {
                var a = new UIText("A") { Name = "a" };
                var b = new UIText("B");
                var source = new UIStack { a, b };
                var destination = new UIStack { new UIText("C") };
                source.Move(a, source, 1);
                Check("Same-container move preserves identity", source.Children[1] == a);
                source.Move(a, destination, 0);
                Check("Container transfer preserves logical identity", destination.Children[0] == a && a.Parent == destination && source.Children.Count == 1);
                source.Add(new UIText("Duplicate") { Name = "a" });
                ExpectException("Transfer rejects duplicate destination name", () => destination.Move(a, source));
                Check("Rejected transfer preserves ownership", a.Parent == destination && destination.Children[0] == a);
                var w1 = new UIWindow { Root = source };
                var w2 = new UIWindow { Root = destination };
                w1.Move(b, w2);
                Check("Unowned windows can transfer elements", b.Window == w2);
                var app1 = new UIApplication { w1 };
                var app2 = new UIApplication { w2 };
                ExpectException("Window-level cross-application move rejected", () => w2.Move(b, w1));
                Check("Rejected window move preserves ancestry", b.Application == app2);
                destination.Move(b, source);
                Check("Explicit container move crosses applications", b.Application == app1);
                app1.Move(w1, app2);
                Check("Application transfer updates descendant ancestry", w1.Application == app2 && b.Application == app2 && app1.Windows.Count == 0);
                app2.Move(w1, app2);
                Check("Same-application transfer is no-op", app2.Windows.Count == 2);
            }

            Section("Logical cloning");
            {
                var state = new UIState<int>(20);
                var text = new UIText("Original") { Name = "text" };
                text.Tag("Tagged").Native(x => x.FontSize = state.Value);
                var root = new UIStack { text, new UIButton("Button"), new UIToggle(), new UIProgress(), new UISlider(), new UIExpander(), new UI<TextBlock>() };
                root.Orientation.Value = UIOrientation.Horizontal;
                var copy = root.Clone();
                var copiedText = (UIText)copy["text"]!;
                Check("Clone preserves concrete types", root.Children.Select(x => x.GetType()).SequenceEqual(copy.Children.Select(x => x.GetType())));
                Check("Clone creates independent descendants", root.Children.Zip(copy.Children).All(pair => !ReferenceEquals(pair.First, pair.Second)));
                Check("Clone rebuilds ownership", copiedText.Parent == copy && copy.Parent == null && copy.Window == null);
                Check("Clone preserves logical properties", copiedText.Text.Value == "Original" && copy.Orientation.Value == UIOrientation.Horizontal);
                Check("Clone preserves tags", copiedText.Tags.Contains("Tagged"));
                copiedText.Text.Value = "Copy";
                Check("Clone property storage independent", text.Text.Value == "Original");
                var first = MountNative<StackPanel>(root);
                var second = MountNative<StackPanel>(copy);
                state.Value = 30;
                Check("Clone shares captured external state", ((TextBlock)first.Children[0]).FontSize == 30 && ((TextBlock)second.Children[0]).FontSize == 30);
                var mountedCopy = root.Clone();
                Check("Clone of mounted tree is unmounted", !mountedCopy.IsMounted && !mountedCopy.Children[0].IsMounted);
                UnmountNative(first); UnmountNative(second);
                var window = new UIWindow("main") { Root = root };
                var app = new UIApplication("original") { window };
                var appCopy = app.Clone();
                Check("Application clone preserves name and windows", appCopy.Name == app.Name && appCopy.Windows.Count == 1);
                Check("Window clone has independent logical root", appCopy.Windows[0] != window && appCopy.Windows[0].Root != root);
                Check("Application clone rebuilds ownership", appCopy.Windows[0].Application == appCopy && appCopy.Windows[0].Root!.Application == appCopy);
                Check("Window clone has no native lifetime", !appCopy.Windows[0].IsOpen && appCopy.Windows[0].NativeWindow == null);
            }

            Section("Stylesheet identity and root restrictions");
            {
                var sheet = new RegressionStylesheet();
                var root = new UIStack().Stylesheet(sheet);
                ExpectException("Duplicate root stylesheet rejected", () => root.Stylesheet(sheet));
                ExpectException("Styled root cannot become nested", () => new UIStack().Add(root));
                var parent = new UIStack(); var nested = new UIStack(); parent.Add(nested);
                ExpectException("Nested stylesheet declaration rejected", () => nested.Stylesheet(sheet));
                var native = MountNative<StackPanel>(parent);
                ExpectException("Mounted root stylesheet declaration rejected", () => parent.Stylesheet(sheet));
                UnmountNative(native);
                var styledClone = root.Clone();
                ExpectException("Clone retains root stylesheet identity", () => styledClone.Stylesheet(sheet));
                var window = new UIWindow().Stylesheet(sheet);
                var app = new UIApplication().Stylesheet(sheet);
                ExpectException("Duplicate window stylesheet rejected", () => window.Stylesheet(sheet));
                ExpectException("Duplicate application stylesheet rejected", () => app.Stylesheet(sheet));
                ExpectException("Window clone retains stylesheet declaration", () => window.Clone().Stylesheet(sheet));
                ExpectException("Application clone retains stylesheet declaration", () => app.Clone().Stylesheet(sheet));
            }

            Section("Native window lifecycle and stylesheet transitions");
            {
                var shared = new RegressionStylesheet();
                var distinct = new RegressionStylesheet();
                var a = new UIApplication().Stylesheet(shared);
                var b = new UIApplication().Stylesheet(shared);
                var c = new UIApplication().Stylesheet(distinct);
                var title = new UIState<string>("Initial");
                var text = new UIText("Text");
                var root = new UIStack { text, new UI<TextBlock>() };
                var window = new UIWindow("main") { Root = root };
                int calls = 0;
                window.Native(x => { calls++; x.Title = title.Value; });
                a.Add(window);
                try
                {
                    window.Open(false);
                    var first = window.NativeWindow!;
                    var content = first.Content;
                    var panel = (StackPanel)((Border)content).Child;
                    Check("Open mounts logical root", window.IsOpen && root.IsMounted);
                    Check("Application stylesheet applies to components", ((TextBlock)panel.Children[0]).FontSize == 12);
                    Check("Application stylesheet applies to generic wrapper", ((TextBlock)panel.Children[1]).FontSize == 12);
                    Check("Window native configuration initializes", first.Title == "Initial" && calls == 1);
                    title.Value = "Updated";
                    Check("Window native configuration reactive", first.Title == "Updated" && calls == 2);
                    window.Open(false);
                    Check("Repeated open preserves native lifetime", window.NativeWindow == first && calls == 2);
                    a.Move(window, b);
                    Check("Shared identity transfer preserves native content", window.Application == b && window.NativeWindow == first && ReferenceEquals(first.Content, content));
                    ExpectException("Distinct stylesheet instance transfer rejected", () => b.Move(window, c));
                    ExpectException("Open inherited stylesheet removal rejected", () => b.Remove(window));
                    ExpectException("Open inherited stylesheet clear rejected", () => b.Clear());
                    ExpectException("Open inherited stylesheet replacement rejected", () => b["main"] = new UIWindow());
                    Check("Rejected transitions preserve ownership and native lifetime", window.Application == b && b.Windows.Count == 1 && c.Windows.Count == 0 && window.NativeWindow == first);
                    ExpectException("Open window native declaration rejected", () => window.Native(x => x.Title = "Late"));
                    ExpectException("Open window stylesheet declaration rejected", () => window.Stylesheet(shared));
                    window.Close();
                    Check("Close unmounts but retains logical root", !window.IsOpen && !root.IsMounted && window.Root == root);
                    title.Value = "Closed";
                    Check("Close disposes window native effects", calls == 2);
                    b.Move(window, c);
                    Check("Closed window may change inherited identity", window.Application == c);
                    window.Open(false);
                    Check("Reopen creates fresh native lifetime", window.NativeWindow != first && window.NativeWindow!.Title == "Closed" && calls == 3);
                    var clone = window.Clone();
                    Check("Open window clone remains closed", !clone.IsOpen && clone.Root != root && clone.Application == null);
                }
                finally { window.Close(); }
            }

            Section("Stylesheet precedence and activation");
            {
                var app = new UIApplication().Stylesheet(new SizedStylesheet(20));
                var inherited = new UIWindow { Root = new UIStack { new UIText("App") } };
                var overridden = new UIWindow { Root = new UIStack { new UIText("Window") } };
                overridden.Stylesheet(new SizedStylesheet(24));
                var root = new UIStack().Stylesheet(new SizedStylesheet(28));
                root.Add(new UIText("Root"));
                root.Add(new UIText("Local").Native(x => x.FontSize = 36));
                var rootWindow = new UIWindow { Root = root };
                rootWindow.Stylesheet(new SizedStylesheet(32));
                app.Add(inherited); app.Add(overridden); app.Add(rootWindow);
                StackPanel PanelOf(UIWindow w) => (StackPanel)((Border)w.NativeWindow!.Content).Child;
                try
                {
                    app.ActivationPolicy = WindowActivationPolicy.Manual;
                    app.Activate();
                    Check("Manual activation opens no windows", app.Windows.All(x => !x.IsOpen));
                    app.ActivationPolicy = WindowActivationPolicy.FirstWindow;
                    app.Activate();
                    Check("First-window policy opens only first", inherited.IsOpen && !overridden.IsOpen && !rootWindow.IsOpen);
                    app.ActivationPolicy = WindowActivationPolicy.AllWindows;
                    app.Activate();
                    Check("All-window policy opens all windows", app.Windows.All(x => x.IsOpen));
                    Check("Application stylesheet inherited", ((TextBlock)PanelOf(inherited).Children[0]).FontSize == 20);
                    Check("Window stylesheet replaces application stylesheet", ((TextBlock)PanelOf(overridden).Children[0]).FontSize == 24);
                    Check("Root stylesheet replaces window stylesheet", ((TextBlock)PanelOf(rootWindow).Children[0]).FontSize == 28);
                    Check("Local configuration overrides stylesheet", ((TextBlock)PanelOf(rootWindow).Children[1]).FontSize == 36);
                    var destination = new UIApplication().Stylesheet(new SizedStylesheet(40));
                    app.Move(overridden, destination);
                    Check("Window override permits incompatible application transfer", overridden.Application == destination && overridden.IsOpen);
                    app.Move(rootWindow, destination);
                    Check("Root override permits incompatible application transfer", rootWindow.Application == destination && rootWindow.IsOpen);
                    destination.Remove(rootWindow);
                    Check("Root override permits open detachment", rootWindow.Application == null && rootWindow.IsOpen);
                }
                finally { inherited.Close(); overridden.Close(); rootWindow.Close(); }
                Check("Closing windows retains application ownership", inherited.Application == app && app.Windows.Count == 1);
            }

            Section("Window indexing and mixed composition");
            {
                var empty = new UIWindow();
                Check("Rootless window lookup returns null", empty["Missing"] == null);
                ExpectException("Rootless window assignment rejected", () => empty["Missing"] = new UIText("Invalid"));
                var root = new UIStack();
                var window = new UIWindow("Main") { Root = root };
                var app = new UIApplication { window };
                var first = new UIText("First");
                window["Heading"] = first;
                Check("Window indexed assignment sets name", first.Name == "Heading");
                Check("Window indexed assignment sets parent", first.Parent == root);
                Check("Window and root lookup agree", ReferenceEquals(window["Heading"], root["Heading"]));
                Check("Application indexed chain resolves child", ReferenceEquals(app["Main"]!["Heading"], first));
                Check("Missing window name returns null", window["Missing"] == null);
                dynamic dynamicWindow = window;
                Check("Dynamic lookup agrees with indexer", ReferenceEquals(dynamicWindow.Heading, first));
                var second = new UIText("Second");
                dynamicWindow.Body = second;
                Check("Dynamic assignment visible through indexer", window["Body"] == second);
                var third = new UIText("Third") { Name = "Footer" };
                root.Add(third);
                Check("Fluent addition visible through window", window["Footer"] == third);
                var replacement = new UIText("Replacement");
                window["Heading"] = replacement;
                Check("Indexed replacement preserves position", root.Children[0] == replacement);
                Check("Indexed replacement detaches previous child", first.Parent == null);
                Check("Indexed replacement preserves count", root.Children.Count == 3);
                Check("Dynamic lookup reflects indexed replacement", ReferenceEquals(dynamicWindow.Heading, replacement));
                var other = new UIStack();
                var owned = new UIText("Owned") { Name = "Original" };
                other.Add(owned);
                ExpectException("Window indexer rejects owned child", () => window["Heading"] = owned);
                Check("Rejected window assignment preserves ownership", owned.Parent == other && owned.Name == "Original");
                Check("Rejected window assignment preserves target", window["Heading"] == replacement);
                window["Heading"] = null;

                var materialized = window.Get("Heading");

                Check("Window indexer materializes null",
                    materialized != null &&
                    materialized.GetType() == typeof(FlowUI.WinUI.Core.UIElement));

                Check("Null assignment preserves structural position",
                    materialized != null &&
                    root.Children[0] == materialized &&
                    root.Children.Count == 3 &&
                    replacement.Parent == null);
            }

            Section("Scroll viewer integration");
            {
                bool visible = false;
                var first = new UIText("A") { Name = "First" };
                var conditional = new UIText("B").When(() => visible);
                var scroll = new UIScrollViewer();
                scroll.Add(first);
                scroll.Add(conditional);
                scroll.Add(new UIText("C"));
                var native = MountNative<ScrollViewer>(scroll);
                var panel = (StackPanel)native.Content;
                string Order() => string.Join(",", panel.Children.OfType<TextBlock>().Select(x => x.Text));
                Check("Scroll viewer uses vertical automatic scrolling", native.VerticalScrollMode == ScrollMode.Auto && native.VerticalScrollBarVisibility == ScrollBarVisibility.Auto);
                Check("Scroll viewer disables horizontal scrolling", native.HorizontalScrollMode == ScrollMode.Disabled && native.HorizontalScrollBarVisibility == ScrollBarVisibility.Disabled);
                Check("Scroll viewer hosts vertical stack", panel.Orientation == Orientation.Vertical);
                Check("Scroll viewer initial conditional order", Order() == "A,C");
                Check("Scroll viewer logical ownership", first.Parent == scroll && conditional.Parent == scroll);
                var original = (TextBlock)panel.Children[0];
                first.Text.Value = "Updated";
                Check("Scroll viewer child binding", original.Text == "Updated");
                visible = true;
                scroll.InvalidateConditions();
                Check("Scroll viewer restores conditional child in order", Order() == "Updated,B,C");
                var oldConditional = (TextBlock)panel.Children[1];
                visible = false;
                scroll.InvalidateConditions();
                conditional.Text.Value = "Hidden";
                Check("Scroll viewer conditional removal cleans binding", Order() == "Updated,C" && oldConditional.Text == "B");
                visible = true;
                scroll.InvalidateConditions();
                Check("Scroll viewer conditional recreation", Order() == "Updated,Hidden,C" && !ReferenceEquals(oldConditional, panel.Children[1]));
                scroll.Children.Move(0, 2);
                Check("Scroll viewer movement preserves representation", Order() == "Hidden,C,Updated" && ReferenceEquals(original, panel.Children[2]));
                scroll.Children.Insert(1, new UIText("Inserted"));
                Check("Scroll viewer insertion order", Order() == "Hidden,Inserted,C,Updated");
                scroll.Children[1] = new UIText("Replacement");
                Check("Scroll viewer replacement order", Order() == "Hidden,Replacement,C,Updated");
                var clone = scroll.Clone();
                Check("Scroll viewer clone has independent children", !ReferenceEquals(clone, scroll) && clone.Children.Count == scroll.Children.Count && !ReferenceEquals(clone["First"], first));
                var cloneNative = MountNative<ScrollViewer>(clone);
                var clonePanel = (StackPanel)cloneNative.Content;
                Check("Scroll viewer clone renders current values", string.Join(",", clonePanel.Children.OfType<TextBlock>().Select(x => x.Text)) == Order());
                ((UIText)clone["First"]!).Text.Value = "Clone";
                Check("Scroll viewer clone property isolation", first.Text.Value == "Updated" && ((TextBlock)clonePanel.Children[3]).Text == "Clone");
                UnmountNative(cloneNative);
                first.Remove();
                first.Text.Value = "Detached";
                Check("Scroll viewer removal cleans binding", Order() == "Hidden,Replacement,C" && original.Text == "Updated");
                scroll.Clear();
                Check("Scroll viewer clear synchronizes children", panel.Children.Count == 0 && scroll.Children.Count == 0);
                scroll.Add(first);
                var remounted = (TextBlock)panel.Children[0];
                UnmountNative(native);
                first.Text.Value = "Unmounted";
                scroll.Add(new UIText("New"));
                Check("Scroll viewer unmount cleans property binding", remounted.Text == "Detached");
                Check("Scroll viewer unmount cleans collection binding", panel.Children.Count == 0);
                var fresh = MountNative<ScrollViewer>(scroll);
                Check("Scroll viewer remount reflects current tree", string.Join(",", ((StackPanel)fresh.Content).Children.OfType<TextBlock>().Select(x => x.Text)) == "Unmounted,New");
                UnmountNative(fresh);
            }

            Section("Window indexing lifecycle");
            {
                var window = new UIWindow { Root = new UIStack() };
                var first = new UIText("Before");
                window["Text"] = first;
                StackPanel PanelOfWindow() => (StackPanel)((Border)window.NativeWindow!.Content).Child;
                try
                {
                    window.Open();
                    var original = (TextBlock)PanelOfWindow().Children[0];
                    Check("Window indexer before open renders content", original.Text == "Before");
                    var replacement = new UIText("During");
                    window["Text"] = replacement;
                    Check("Open window indexer replaces native child", PanelOfWindow().Children.Count == 1 && ((TextBlock)PanelOfWindow().Children[0]).Text == "During");
                    first.Text.Value = "Detached";
                    Check("Open window indexed replacement cleans binding", original.Text == "Before");
                    var current = (TextBlock)PanelOfWindow().Children[0];
                    Check("Open window indexed lookup", window["Text"] == replacement);
                    Check("Open window indexer rejects background lookup", await RejectBackground(() => { _ = window["Text"]; }));
                    Check("Open window indexer rejects background assignment", await RejectBackground(() => window["Text"] = new UIText("Invalid")));
                    window.Close();
                    replacement.Text.Value = "Closed";
                    Check("Window close cleans indexed child binding", current.Text == "During");
                    Check("Closed window retains indexed child", window["Text"] == replacement);
                    window["Text"] = new UIText("After");
                    Check("Closed window indexer replaces logical child", replacement.Parent == null);
                    window.Open();
                    Check("Reopened window renders indexed replacement", ((TextBlock)PanelOfWindow().Children[0]).Text == "After");
                }
                finally { window.Close(); }
            }

        }
        catch (Exception e)
        {
            Check($"Fatal exception: {e}", false);
            Debug.WriteLine($"[FATAL] {e}");
        }
        finally
        {
            foreach (var mount in testMounts.Values)
                WinUIRenderer.Unmount(mount);
            testMounts.Clear();
            WinUIRenderer.ErrorMode = previousMode;

            int total = passed + failed;
            double successRate = total > 0 ? passed * 100.0 / total : 0;
            bool success = failed == 0 && total > 0;

            Debug.WriteLine("");
            Debug.WriteLine("========================================");
            Debug.WriteLine("        FLOWUI OMNIBUS RESULTS");
            Debug.WriteLine("========================================");
            Debug.WriteLine($"Passed:       {passed}");
            Debug.WriteLine($"Failed:       {failed}");
            Debug.WriteLine($"Total:        {total}");
            Debug.WriteLine($"Success rate: {successRate:F1}%");
            Debug.WriteLine("----------------------------------------");
            Debug.WriteLine(success
                ? "ALL TESTS PASSED"
                : "TEST SUITE UNSUCCESSFUL");
            Debug.WriteLine("========================================");

            if (host.Content is FrameworkElement mounted)
                WinUIRenderer.Unmount(mounted);
            host.Content = null;
            report.Duration = stopwatch.Elapsed;
        }

        return report;
    }

    private sealed class ConfigurationStylesheet : Stylesheet
    {
        public ConfigurationStylesheet() : base(false) { }

        public void Logical<T>(Action<T> configure)
            where T : FlowUI.WinUI.Core.UIElement
            => Rule(configure);

        public void Native<T>(Action<T> configure)
            where T : FrameworkElement
            => Rule(configure);

        public void Combined<TComponent, TNative>(
            Action<TComponent>? configure = null,
            Action<TNative>? native = null,
            Func<FlowUI.WinUI.Core.UIElement, bool>? predicate = null)
            where TComponent : FlowUI.WinUI.Core.UIElement
            where TNative : FrameworkElement
            => Rule<TComponent, TNative>(configure, native, predicate);
    }

    private sealed class SizedStylesheet : Stylesheet
    {
        public SizedStylesheet(double size) => Rule((TextBlock x) => x.FontSize = size, "Text size.");
    }

    private sealed class RegressionStylesheet : Stylesheet
    {
        public RegressionStylesheet()
        {
            Rule((TextBlock x) => x.FontSize = 12, "Default text.");
            Rule(TextTemplates.Heading, static x => x.Tags.Contains("Heading"), "Section headings.")
                .AddData("Metadata").AddData("More");
            Rule((TextBlock x) => x.FontSize = 32, static x => x.Tags.Contains("Important"), "Important text.");
            Rule(StackTemplates.Compact, "Compact stacks.");
        }
    }

    private sealed class RegressionRuleProbe : Stylesheet
    {
        public RegressionRuleProbe(bool enabled = true) : base(enabled) { }
        public void Missing() => Rule(TextTemplates.Heading);
        public void Empty() => Rule(TextTemplates.Heading, " ");
        public void Valid() => Rule((TextBlock x) => x.Opacity = 0.8, "Opacity.");
    }
}