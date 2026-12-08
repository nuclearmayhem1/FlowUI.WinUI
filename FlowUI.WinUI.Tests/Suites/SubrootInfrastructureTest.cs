using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Rendering;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using FlowElement = FlowUI.WinUI.Core.UIElement;
using FlowUI.WinUI.Core.Component.Collection;

namespace FlowUI.WinUI.Tests;

public static class SubrootInfrastructureTest
{
    private static TestResult _result = null!;
    private static TestSection _section = null!;

    public static async Task<TestResult> RunAsync()
    {
        var stopwatch = Stopwatch.StartNew();
        _result = new TestResult("Subroot Infrastructure");
        var previous = WinUIRenderer.ErrorMode;
        try
        {
            WinUIRenderer.ErrorMode = RenderErrorMode.Show;
            TestOwnership();
            TestIsolation();
            TestAffinity();
            TestScopes();
            TestContextInheritance();
            TestConditions();
            TestReconciliation();
            TestMountedReconciliation();
            TestDeletionRouting();
            TestAcquisitionRelease();
            await TestDispatcherDeletionAsync();
            TestMounting();
            TestCleanup();
            TestFailures();
            TestReservations();
            TestNestedEvaluation();
            TestPendingMountDisposal();
            TestGuardedCleanup();
        }
        finally { WinUIRenderer.ErrorMode = previous; }
        _result.Duration = stopwatch.Elapsed;
        return _result;
    }

    private static void Check(bool condition, string description)
    {
        _section.Assertions.Add(new TestAssertion(description, condition));
        Debug.WriteLine($"[{(condition ? "PASS" : "FAIL")}] {description}");
    }

    private static bool Throws<T>(Action action) where T : Exception
    {
        try { action(); return false; }
        catch (T) { return true; }
    }

    private static void Group(string name, Action action)
    {
        _section = new TestSection(name);
        _result.Sections.Add(_section);
        try { action(); }
        catch (Exception ex) { Check(false, $"Unexpected exception: {ex}"); }
    }

    private static void Mounted(FlowElement element, Action<FrameworkElement> action)
    {
        var host = WinUIRenderer.Mount(element);
        try { action(host); }
        finally { WinUIRenderer.Unmount(host); }
    }

    private sealed class Owner : Component<Owner, StackPanel>
    {
        public bool SupportsAcquisitionRelease { get; set; }

        public bool IgnoreAcquisitionRelease { get; set; }

        public int AcquisitionReleaseRequests { get; private set; }

        protected override void OnSubrootAcquisitionRelease(
            UIContainer root,
            FlowElement element)
        {
            if (!SupportsAcquisitionRelease)
            {
                base.OnSubrootAcquisitionRelease(root, element);
                return;
            }

            AcquisitionReleaseRequests++;

            if (IgnoreAcquisitionRelease)
                return;

            Reconcile(
                root,
                root.Children
                    .Where(child => !ReferenceEquals(child, element))
                    .ToArray());
        }

        public ComponentContext<StackPanel> Context { get; private set; } = null!;
        public Action<Owner>? DuringConfigure { get; set; }
        public FlowElement? Deleted { get; private set; }
        public UIContainer? DeletionRoot { get; private set; }
        public void Acquire(FlowElement root) => AcquireSubroot(root);
        public void Release(FlowElement root) => ReleaseSubroot(root);
        public void Replace(FlowElement previous, FlowElement next) => ReplaceSubroot(previous, next);
        public void Reconcile(UIContainer root, FlowElement[] children,
            Action? apply = null, Action? rollback = null, Action? commit = null,
            FlowElement? named = null, string? name = null)
            => ReconcileSubroot(root, children, apply ?? (() => { }),
                rollback ?? (() => { }), commit ?? (() => { }), named, name);
        protected override void OnSubrootDeferredDelete(UIContainer root, FlowElement element)
        {
            Deleted = element;
            DeletionRoot = root;
        }
        protected override StackPanel Create() => new();
        protected override void Configure(ComponentContext<StackPanel> context)
        {
            Context = context;
            DuringConfigure?.Invoke(this);
        }
    }

    private sealed class Leaf : Component<Leaf, TextBlock>
    {
        public UIProperty<string> Text { get; }
        public int Cleanups { get; private set; }
        public ComponentContext<TextBlock> Context { get; private set; } = null!;
        public Action? DuringConfigure { get; set; }
        public Action? DuringCleanup { get; set; }
        public Leaf() => Text = Property(nameof(Text), "Initial");
        protected override TextBlock Create() => new();
        protected override void Configure(ComponentContext<TextBlock> context)
        {
            Context = context;
            context.OnCleanup(() => { Cleanups++; DuringCleanup?.Invoke(); });
            context.Bind(Text, (native, value) => native.Text = value);
            DuringConfigure?.Invoke();
        }
    }

    private sealed class ContextStylesheet : Stylesheet
    {
        public ContextStylesheet(string marker) : base(false)
        {
            Rule<TextBlock>(native => native.Tag = marker);
        }
    }

    private static void TestOwnership() => Group("Logical ownership and replacement", () =>
    {
        var owner = new Owner(); var other = new Owner();
        var a = new Leaf(); var b = new Leaf();
        owner.Acquire(a);
        Check(a.Parent == null && !a.IsMounted, "Acquisition does not create public parent or native lifetime");
        Check(Throws<InvalidOperationException>(() => owner.Acquire(a)), "Duplicate acquisition rejected");
        Check(Throws<InvalidOperationException>(() => other.Acquire(a)), "Foreign acquisition rejected");
        Check(Throws<InvalidOperationException>(() => other.Release(a)), "Foreign release rejected");
        Check(Throws<InvalidOperationException>(() => owner.Acquire(owner)), "Self ownership rejected");
        other.Acquire(b);
        Check(Throws<InvalidOperationException>(() => owner.Replace(a, b)), "Foreign replacement rejected");
        Check(Throws<InvalidOperationException>(() => other.Acquire(b)), "Failed replacement preserves incoming ownership");
        other.Release(b);
        owner.Replace(a, b);
        other.Acquire(a);
        Check(Throws<InvalidOperationException>(() => owner.Acquire(b)), "Replacement acquires new root");
        owner.Replace(b, b);
        owner.Release(b); other.Release(a);
        owner.Acquire(other);
        Check(Throws<InvalidOperationException>(() => other.Acquire(owner)), "Indirect ownership cycle rejected");
        owner.Release(other);
        Mounted(a, _ => Check(Throws<InvalidOperationException>(() => owner.Acquire(a)), "Mounted independent root cannot be acquired"));
    });

    private static void TestIsolation() => Group("Structural isolation", () =>
    {
        var owner = new Owner(); var root = new UIStack();
        var a = new Leaf { Name = "A" }; var b = new Leaf();
        root.Add(a); owner.Acquire(root);
        Check(a.Parent == null, "Direct member public parent hidden");
        Check(Throws<InvalidOperationException>(() => root.Add(b)), "Direct insertion rejected");
        Check(Throws<InvalidOperationException>(() => root.Children[0] = b), "Direct replacement rejected");
        Check(Throws<InvalidOperationException>(() => root.Children.RemoveAt(0)), "Direct removal rejected");
        Check(Throws<InvalidOperationException>(() => root.Children.Move(0, 0)), "Direct move rejected");
        Check(Throws<InvalidOperationException>(() => root.Clear()), "Direct clear rejected");
        Check(Throws<InvalidOperationException>(() => root["B"] = b), "Direct named assignment rejected");
        Check(Throws<InvalidOperationException>(() => a.Remove()), "Member self removal rejected");
        Check(Throws<InvalidOperationException>(() => a.Name = "Changed"), "Member rename rejected");
        Check(Throws<InvalidOperationException>(() => new UIStack().Add(root)), "Owned root insertion rejected");
        Check(root.Children.Count == 1 && a.Name == "A", "Rejected mutations preserve structure");
        owner.Release(root);
        Check(ReferenceEquals(a.Parent, root), "Release restores public parent visibility");
        root.Add(b);
        Check(root.Children.Count == 2, "Release restores ordinary composition");
    });

    private static void TestAffinity() => Group("Ownership thread affinity", () =>
    {
        var owner = new Owner(); var leaf = new Leaf(); owner.Acquire(leaf);
        Mounted(owner, _ =>
        {
            Check(!leaf.IsMounted, "Unpresented root remains unmounted");
            Check(Task.Run(() => Throws<InvalidOperationException>(() => leaf.Text.Value = "Wrong thread")).GetAwaiter().GetResult(), "Unpresented root inherits owner affinity");
            owner.Context.MountSubroot(leaf);
            Check(Task.Run(() => Throws<InvalidOperationException>(() => owner.Context.UnmountSubroot(leaf))).GetAwaiter().GetResult(), "Foreign thread cannot unmount subroot");
            owner.Context.UnmountSubroot(leaf);
            Check(Task.Run(() => Throws<InvalidOperationException>(() => leaf.Text.Value = "Wrong thread")).GetAwaiter().GetResult(), "Explicit unmount retains owner affinity");
        });
        Task.Run(() => leaf.Text.Value = "Released").GetAwaiter().GetResult();
        Check(leaf.Text.Value == "Released", "Owner unmount releases inherited affinity");
    });

    private static void TestScopes() => Group("Inherited template scopes", () =>
    {
        var owner = new Owner(); var leaf = new Leaf(); owner.Acquire(leaf);
        owner.TemplateScope((TextBlock native) => native.Tag = "Owner");
        Mounted(owner, _ =>
        {
            owner.Context.MountSubroot(leaf);
            Check(Equals(leaf.Context.Native.Tag, "Owner"), "Owned root inherits owner template scope");
            owner.Context.UnmountSubroot(leaf);
            leaf.TemplateScope((TextBlock native) => native.Tag = "Local");
            owner.Context.MountSubroot(leaf);
            Check(Equals(leaf.Context.Native.Tag, "Local"), "Local scope overrides inherited scope");
        });
    });

    private static void TestContextInheritance()
    => Group("Window, application and stylesheet inheritance", () =>
    {
        var application = new UIApplication();
        var window = new UIWindow();
        var windowRoot = new UIStack();

        var owner = new Owner();
        var privateRoot = new UIStack();
        var leaf = new Leaf();

        var nestedOwner = new Owner();
        var nestedLeaf = new Leaf();

        privateRoot.Add(leaf);
        privateRoot.Add(nestedOwner);

        nestedOwner.Acquire(nestedLeaf);
        owner.Acquire(privateRoot);

        windowRoot.Add(owner);
        window.Root = windowRoot;
        application.Add(window);

        Check(ReferenceEquals(privateRoot.Window, window),
            "Owned root inherits window");

        Check(ReferenceEquals(privateRoot.Application, application),
            "Owned root inherits application");

        Check(ReferenceEquals(leaf.Window, window),
            "Owned root descendant inherits window");

        Check(ReferenceEquals(leaf.Application, application),
            "Owned root descendant inherits application");

        Check(ReferenceEquals(nestedLeaf.Window, window),
            "Nested subroot inherits window");

        Check(ReferenceEquals(nestedLeaf.Application, application),
            "Nested subroot inherits application");

        Check(privateRoot.Parent == null && leaf.Parent == null,
            "Context inheritance preserves public parent isolation");

        Check(Throws<InvalidOperationException>(
            () => new UIWindow().Root = privateRoot),
            "Owned root cannot become window root");

        var applicationStyle = new ContextStylesheet("Application");
        var windowStyle = new ContextStylesheet("Window");
        var rootStyle = new ContextStylesheet("Root");
        var privateStyle = new ContextStylesheet("Private");

        owner.DuringConfigure = x =>
            x.Context.Native.Children.Add(x.Context.MountSubroot(privateRoot));

        nestedOwner.DuringConfigure = x =>
            x.Context.Native.Children.Add(x.Context.MountSubroot(nestedLeaf));

        void VerifyStylesheet(string expected)
        {
            window.Open(activate: false);
            try
            {
                Check(Equals(leaf.Context.Native.Tag, expected),
                    $"Subroot descendant inherits {expected} stylesheet");
                Check(Equals(nestedLeaf.Context.Native.Tag, expected),
                    $"Nested subroot inherits {expected} stylesheet");
            }
            finally { window.Close(); }
        }

        application.Stylesheet(applicationStyle);
        VerifyStylesheet("Application");

        window.Stylesheet(windowStyle);
        VerifyStylesheet("Window");

        windowRoot.Stylesheet(rootStyle);
        VerifyStylesheet("Root");

        privateRoot.Stylesheet(privateStyle);
        VerifyStylesheet("Private");

        application.Remove(window);

        Check(privateRoot.Application == null && nestedLeaf.Application == null,
            "Application removal propagates across ownership boundaries");

        Check(ReferenceEquals(nestedLeaf.Window, window),
            "Application removal preserves window context");

        application.Add(window);

        window.Root = null;

        Check(nestedLeaf.Window == null && nestedLeaf.Application == null,
            "Window root release clears inherited context");

        windowRoot.Remove(owner);

        owner.DuringConfigure = x =>
            x.Context.Native.Children.Add(
                x.Context.MountSubroot(privateRoot));

        nestedOwner.DuringConfigure = x =>
            x.Context.Native.Children.Add(
                x.Context.MountSubroot(nestedLeaf));

        Mounted(owner, _ =>
        {
            Check(Equals(leaf.Context.Native.Tag, "Private"),
                "Private stylesheet applies to native descendant");

            Check(Equals(nestedLeaf.Context.Native.Tag, "Private"),
                "Private stylesheet applies across nested subroot boundary");
        });

        owner.Release(privateRoot);

        Check(ReferenceEquals(leaf.Parent, privateRoot),
            "Release restores ordinary public parentage");
    });

    private static void TestConditions() => Group("Independent conditional domains", () =>
    {
        var owner = new Owner(); var leaf = new Leaf(); owner.Acquire(leaf);
        bool visible = false; int evaluations = 0;
        leaf.Predicate = () => { evaluations++; return visible; };
        Mounted(owner, _ =>
        {
            Check(evaluations == 0, "Owner evaluation excludes private root");
            var host = (Border)owner.Context.MountSubroot(leaf);
            Check(host.Child == null && leaf.IsMounted, "Ineligible root retains empty mounted host");
            visible = true; owner.InvalidateConditions();
            Check(host.Child == null, "Owner invalidation does not evaluate subroot");
            leaf.InvalidateConditions();
            Check(host.Child is TextBlock, "Subroot invalidation creates presentation");
            var previous = host.Child;
            visible = false; leaf.InvalidateConditions();
            Check(host.Child == null && leaf.Cleanups == 1, "Eligibility loss cleans presentation");
            visible = true; leaf.InvalidateConditions();
            Check(host.Child is TextBlock && !ReferenceEquals(previous, host.Child), "Eligibility restoration creates fresh presentation");
        });
    });

    private static void TestReconciliation() => Group("Authorized reconciliation and rollback", () =>
    {
        var owner = new Owner(); var foreign = new Owner(); var root = new UIStack();
        var a = new Leaf(); var b = new Leaf(); owner.Acquire(root);
        owner.Reconcile(root, new FlowElement[] { a }, named: a, name: "A");
        Check(a.Name == "A" && root.Children.Count == 1, "Authorized named reconciliation succeeds");
        Check(Throws<InvalidOperationException>(() => foreign.Reconcile(root, new FlowElement[] { b })), "Foreign reconciliation rejected");
        int rolledBack = 0;
        Check(Throws<InvalidOperationException>(() => owner.Reconcile(root, new FlowElement[] { b }, apply: () => throw new InvalidOperationException(), rollback: () => rolledBack++)), "Application failure propagated");
        Check(rolledBack == 1 && ReferenceEquals(root.Children[0], a), "Application failure restores structure");
        owner.Reconcile(root, new FlowElement[] { a, b });
        Check(root.Children.SequenceEqual(new FlowElement[] { a, b }), "Reconciliation recovers");
    });

    private static void TestDeletionRouting() => Group("Deferred deletion authority", () =>
    {
        var owner = new Owner(); var root = new UIStack(); var leaf = new Leaf();
        root.Add(leaf); owner.Acquire(root);
        // Dispatcher delivery and stale-version checks require a separate asynchronous test.
        Check(Throws<InvalidOperationException>(() => leaf.Remove()), "Member cannot bypass owner deletion policy");
        owner.Reconcile(root, Array.Empty<FlowElement>());
        Check(root.Children.Count == 0, "Owner can remove member through reconciliation");
    });


    private static void TestMountedReconciliation()
        => Group("Mounted reconciliation", () =>
    {
        var owner = new Owner();
        var root = new UIStack();
        var a = new Leaf();
        var b = new Leaf();
        var c = new Leaf();
        root.Add(a);
        root.Add(b);
        owner.Acquire(root);

        Mounted(owner, _ =>
        {
            var host = (Border)owner.Context.MountSubroot(root);
            var nativeA = a.Context.Native;
            var nativeB = b.Context.Native;
            var panel = host.Child as Panel
                ?? throw new InvalidOperationException(
                    "Expected the mounted UIStack presentation to be a Panel.");

            owner.Reconcile(root, new FlowElement[] { b, a, c });
            Check(ReferenceEquals(a.Context.Native, nativeA) &&
                ReferenceEquals(b.Context.Native, nativeB),
                "Reordering retains existing native identities");
            Check(panel.Children.Count == 3 &&
                ReferenceEquals(panel.Children[0], nativeB) &&
                ReferenceEquals(panel.Children[1], nativeA) &&
                ReferenceEquals(panel.Children[2], c.Context.Native),
                "Native ordering follows reconciled logical ordering");
            Check(a.Cleanups == 0 && b.Cleanups == 0,
                "Retained members are not cleaned during reorder");

            var nativeC = c.Context.Native;
            var rejected = new Leaf();
            rejected.Predicate = () => throw new InvalidOperationException("Predicate");
            int rollbacks = 0;
            Check(Throws<InvalidOperationException>(() =>
                owner.Reconcile(root, new FlowElement[] { c, rejected },
                    rollback: () => rollbacks++)),
                "Mounted predicate failure propagates");
            Check(rollbacks == 1 && root.Children.SequenceEqual(
                new FlowElement[] { b, a, c }),
                "Mounted predicate failure restores logical order");
            Check(panel.Children.Count == 3 &&
                ReferenceEquals(panel.Children[0], nativeB) &&
                ReferenceEquals(panel.Children[1], nativeA) &&
                ReferenceEquals(panel.Children[2], nativeC),
                "Failed reconciliation preserves native order and identity");
            Check(a.Cleanups == 0 && b.Cleanups == 0 && c.Cleanups == 0,
                "Failed reconciliation does not clean retained members");

            owner.Reconcile(root, new FlowElement[] { c, a });
            Check(b.Cleanups == 1 && panel.Children.Count == 2 &&
                ReferenceEquals(panel.Children[0], nativeC) &&
                ReferenceEquals(panel.Children[1], nativeA),
                "Removal cleans only removed member and retains native order");
            b.Text.Value = "Detached";
            a.Text.Value = "Retained";
            Check(nativeB.Text == "Initial" && nativeA.Text == "Retained",
                "Removed binding is detached and retained binding remains active");
        });
        Check(a.Cleanups == 1 && b.Cleanups == 1 && c.Cleanups == 1,
            "Owner disposal cleans remaining members exactly once");
    });

    private static async Task TestDispatcherDeletionAsync()
    {
        _section = new TestSection("Dispatcher-delivered deferred deletion");
        _result.Sections.Add(_section);
        var previous = WinUIRenderer.ErrorMode;
        try
        {
            WinUIRenderer.ErrorMode = RenderErrorMode.DeferredDelete;
            for (int scenario = 0; scenario < 3; scenario++)
            {
                var owner = new Owner();
                var root = new UIStack();
                var leaf = new Leaf();
                leaf.DuringConfigure = () => throw new InvalidOperationException("Deferred deletion probe");
                root.Add(leaf);
                owner.Acquire(root);
                var host = WinUIRenderer.Mount(owner);
                try
                {
                    owner.Context.MountSubroot(root);
                    Check(leaf.Cleanups == 1 && owner.Deleted == null,
                        $"Scenario {scenario}: render failure queues deletion without immediate notification");

                    if (scenario == 1)
                    {
                        owner.Reconcile(root, Array.Empty<FlowElement>());
                        leaf.DuringConfigure = null;
                        owner.Reconcile(root, new FlowElement[] { leaf });
                    }
                    else if (scenario == 2)
                    {
                        owner.Context.UnmountSubroot(root);
                        owner.Release(root);
                        owner.Acquire(root);
                        leaf.DuringConfigure = null;
                        owner.Context.MountSubroot(root);
                    }

                    var dispatcher = host.DispatcherQueue;
                    var barrier = new TaskCompletionSource<bool>();
                    if (!dispatcher.TryEnqueue(
                        Microsoft.UI.Dispatching.DispatcherQueuePriority.Normal,
                        () => barrier.TrySetResult(true)))
                        throw new InvalidOperationException("Could not enqueue dispatcher barrier.");

                    await barrier.Task.WaitAsync(TimeSpan.FromSeconds(5));

                    Check(dispatcher.HasThreadAccess,
                        $"Scenario {scenario}: verification resumes on owning UI thread");
                    if (scenario == 0)
                    {
                        Check(ReferenceEquals(owner.Deleted, leaf) &&
                            ReferenceEquals(owner.DeletionRoot, root),
                            "Deferred deletion reaches owning component with exact root and member");
                        Check(root.Children.Count == 1 &&
                            ReferenceEquals(root.Children[0], leaf),
                            "Deferred notification does not directly mutate private root");
                        owner.Reconcile(root, Array.Empty<FlowElement>());
                        Check(root.Children.Count == 0,
                            "Owner can fulfill deferred deletion through reconciliation");
                    }
                    else
                    {
                        Check(owner.Deleted == null,
                            scenario == 1
                                ? "Stale member ownership version suppresses deletion"
                                : "Stale root ownership version suppresses deletion");
                        Check(root.Children.Count == 1 &&
                            ReferenceEquals(root.Children[0], leaf) &&
                            leaf.Context.Native.Text == "Initial",
                            $"Scenario {scenario}: recovered member remains presented");
                    }
                }
                finally { WinUIRenderer.Unmount(host); }
            }
        }
        catch (Exception ex) { Check(false, $"Unexpected exception: {ex}"); }
        finally { WinUIRenderer.ErrorMode = previous; }
    }

    private static void TestMounting() => Group("Mounting authorization and independent lifetimes", () =>
    {
        var owner = new Owner(); var a = new Leaf(); var b = new Leaf(); var foreign = new Leaf();
        owner.Acquire(a); owner.Acquire(b);
        Check(Throws<InvalidOperationException>(() => WinUIRenderer.Mount(a)), "Public mounting of owned root rejected");
        Mounted(owner, _ =>
        {
            var context = owner.Context;
            Check(Throws<InvalidOperationException>(() => context.MountSubroot(foreign)), "Foreign root mounting rejected");
            var first = (Border)context.MountSubroot(a);
            var second = (Border)context.MountSubroot(b);
            Check(first.Child is TextBlock && second.Child is TextBlock, "Multiple independent presentations created");
            Check(Throws<InvalidOperationException>(() => context.MountSubroot(a)), "Duplicate mount rejected");
            Check(Throws<InvalidOperationException>(() => WinUIRenderer.Unmount(first)), "Public unmount of owned host rejected");
            Check(Throws<InvalidOperationException>(() => owner.Release(a)), "Mounted root release rejected");
            Check(Throws<InvalidOperationException>(() => owner.Replace(a, foreign)), "Mounted root replacement rejected");
            var oldNative = a.Context.Native;
            context.UnmountSubroot(a);
            Check(first.Child == null && !a.IsMounted && a.Cleanups == 1, "Explicit unmount releases presentation");
            Check(second.Child is TextBlock && b.Cleanups == 0, "Sibling lifetime unaffected");
            context.UnmountSubroot(a);
            Check(a.Cleanups == 1, "Repeated unmount is harmless");
            var fresh = context.MountSubroot(a);
            Check(!ReferenceEquals(first, fresh) && !ReferenceEquals(oldNative, a.Context.Native), "Remount reconstructs native identity");
            a.Text.Value = "Updated";
            Check(oldNative.Text == "Initial" && a.Context.Native.Text == "Updated", "Only current binding remains active");
        });
        Check(a.Cleanups == 2 && b.Cleanups == 1, "Owner cleanup releases remaining presentations");
        Check(!a.IsMounted && !b.IsMounted, "Owner cleanup releases root mount reservations");
        Check(Throws<ObjectDisposedException>(() => owner.Context.MountSubroot(a)), "Disposed context rejects mounting");
        Check(Throws<ObjectDisposedException>(() => owner.Context.UnmountSubroot(a)), "Disposed context rejects unmounting");
        Check(Throws<InvalidOperationException>(() => WinUIRenderer.Mount(a)), "Cleanup preserves logical ownership");
    });

    private static void TestCleanup() => Group("Nested automatic cleanup", () =>
    {
        var outer = new Owner(); var inner = new Owner(); var leaf = new Leaf();
        outer.Acquire(inner); inner.Acquire(leaf);
        inner.DuringConfigure = x => x.Context.Native.Children.Add(x.Context.MountSubroot(leaf));
        outer.DuringConfigure = x => x.Context.Native.Children.Add(x.Context.MountSubroot(inner));
        Mounted(outer, host => Check(((Border)host).Child is StackPanel && leaf.IsMounted, "Nested subroots mount through owner contexts"));
        Check(!inner.IsMounted && !leaf.IsMounted && leaf.Cleanups == 1, "Nested automatic cleanup releases all lifetimes");
        Mounted(outer, _ => Check(leaf.IsMounted, "Nested ownership supports remount"));
        Check(leaf.Cleanups == 2, "Nested remount has independent cleanup");
    });

    private static void TestFailures()
    {
        Group("Mount evaluation failure and recovery", () =>
        {
            var owner = new Owner(); var leaf = new Leaf(); owner.Acquire(leaf);
            leaf.Predicate = () => throw new InvalidOperationException("Predicate");
            Mounted(owner, _ =>
            {
                Check(Throws<InvalidOperationException>(() => owner.Context.MountSubroot(leaf)), "Evaluation failure propagated");
                Check(!leaf.IsMounted, "Failed evaluation releases reservation");
                leaf.Predicate = null;
                Check(((Border)owner.Context.MountSubroot(leaf)).Child is TextBlock, "Mount recovers after evaluation failure");
            });
        });
        Group("Owner rendering rollback", () =>
        {
            var owner = new Owner(); var leaf = new Leaf(); owner.Acquire(leaf);
            owner.DuringConfigure = x => { x.Context.MountSubroot(leaf); throw new InvalidOperationException("Owner"); };
            Mounted(owner, host => Check(((Border)host).Child is InfoBar, "Owner failure produces error presentation"));
            Check(!leaf.IsMounted && leaf.Cleanups == 1, "Owner rollback cleans subroot exactly once");
            owner.DuringConfigure = x => x.Context.MountSubroot(leaf);
            Mounted(owner, _ => Check(leaf.IsMounted, "Owner recovers after rollback"));
        });
        Group("Cleanup exception aggregation", () =>
        {
            var owner = new Owner(); var a = new Leaf(); var b = new Leaf(); owner.Acquire(a); owner.Acquire(b);
            a.DuringCleanup = () => throw new InvalidOperationException("Cleanup A");
            b.DuringCleanup = () => throw new InvalidOperationException("Cleanup B");
            var host = WinUIRenderer.Mount(owner);
            try
            {
                owner.Context.MountSubroot(a); owner.Context.MountSubroot(b);
                int errors = 0;
                try { WinUIRenderer.Unmount(host); }
                catch (AggregateException ex) { errors = ex.Flatten().InnerExceptions.Count; }
                Check(errors == 2, "Both cleanup failures reported");
                Check(a.Cleanups == 1 && b.Cleanups == 1 && !a.IsMounted && !b.IsMounted, "Cleanup failure does not strand sibling lifetimes");
            }
            finally { WinUIRenderer.Unmount(host); }
        });
    }

    private static void TestReservations() => Group("Mounting reservations", () =>
    {
        var owner = new Owner(); var leaf = new Leaf(); owner.Acquire(leaf);
        Mounted(owner, _ =>
        {
            leaf.DuringConfigure = () =>
            {
                Check(Throws<InvalidOperationException>(() => owner.Context.MountSubroot(leaf)), "Recursive mount rejected");
                Check(Throws<InvalidOperationException>(() => owner.Context.UnmountSubroot(leaf)), "Pending mount cannot be explicitly unmounted");
            };
            Check(((Border)owner.Context.MountSubroot(leaf)).Child is TextBlock, "Rejected recursive operations preserve outer mount");
        });
        Check(leaf.Cleanups == 1 && !leaf.IsMounted, "Reservation released after cleanup");
    });

    private static void TestNestedEvaluation()
        => Group("Nested evaluation during publication", () =>
    {
        var owner = new Owner();
        var inner = new Owner();
        var leaf = new Leaf();
        owner.Acquire(inner);
        inner.Acquire(leaf);
        bool visible = false;
        bool innerEvaluated = false;
        bool leafEvaluated = false;
        owner.Predicate = () => visible;
        inner.Predicate = () =>
        {
            innerEvaluated = ConditionalEvaluator.IsEvaluating;
            return true;
        };
        leaf.Predicate = () =>
        {
            leafEvaluated = ConditionalEvaluator.IsEvaluating;
            return true;
        };
        owner.DuringConfigure = x =>
        {
            Check(ConditionalEvaluator.IsEvaluating, "Owner renders during publication");
            Check(Throws<InvalidOperationException>(() => ConditionalEvaluator.Evaluate(owner)),
                "Same-domain reentrant evaluation rejected");
            Check(Throws<InvalidOperationException>(() => ConditionalEvaluator.Evaluate(leaf)),
                "Unauthorized cross-domain evaluation rejected");
            x.Context.Native.Children.Add(x.Context.MountSubroot(inner));
        };
        inner.DuringConfigure = x =>
            x.Context.Native.Children.Add(x.Context.MountSubroot(leaf));
        Mounted(owner, host =>
        {
            Check(((Border)host).Child == null, "Initially ineligible owner has no presentation");
            visible = true;
            owner.InvalidateConditions();
            Check(innerEvaluated && leafEvaluated, "Both nested domains evaluated");
            Check(((Border)host).Child is StackPanel && inner.IsMounted && leaf.IsMounted,
                "Authorized nested mounting succeeds during publication");
            Check(!ConditionalEvaluator.IsEvaluating, "Evaluation frames released");
            visible = false;
            owner.InvalidateConditions();
            Check(((Border)host).Child == null && !inner.IsMounted && !leaf.IsMounted,
                "Eligibility loss releases nested presentations");
            Check(leaf.Cleanups == 1, "Nested leaf cleaned exactly once");
        });
    });

    private static void TestPendingMountDisposal()
        => Group("Owner disposal during pending mount", () =>
    {
        var owner = new Owner();
        var leaf = new Leaf();
        var sibling = new Leaf();
        owner.Acquire(leaf);
        owner.Acquire(sibling);
        Mounted(owner, host =>
        {
            var context = owner.Context;
            var siblingHost = (Border)context.MountSubroot(sibling);
            leaf.DuringConfigure = () => WinUIRenderer.Unmount(host);
            Check(Throws<ObjectDisposedException>(() => context.MountSubroot(leaf)),
                "Pending mount reports owner disposal");
            Check(!owner.IsMounted && !leaf.IsMounted && !sibling.IsMounted,
                "Disposal releases all mount reservations");
            Check(leaf.Cleanups == 1 && sibling.Cleanups == 1,
                "Pending and completed presentations cleaned exactly once");
            Check(siblingHost.Child == null && ((Border)host).Child == null,
                "Disposed hosts are empty");
            Check(Throws<ObjectDisposedException>(() => context.MountSubroot(leaf)),
                "Disposed context cannot be reused");
        });
        leaf.DuringConfigure = null;
        Mounted(owner, _ =>
        {
            Check(((Border)owner.Context.MountSubroot(leaf)).Child is TextBlock,
                "Fresh owner context can mount previously pending root");
        });
        Check(leaf.Cleanups == 2 && sibling.Cleanups == 1,
            "Recovery has independent cleanup lifetime");
    });

    private static void TestGuardedCleanup()
        => Group("Guarded reconciliation and cleanup", () =>
    {
        var owner = new Owner();
        var root = new UIStack();
        var leaf = new Leaf();
        var pending = new Leaf();
        root.Add(leaf);
        owner.Acquire(root);
        owner.Acquire(pending);
        Mounted(owner, host =>
        {
            var context = owner.Context;
            var privateHost = (Border)context.MountSubroot(root);
            var native = leaf.Context.Native;
            int rollbacks = 0;
            Check(Throws<InvalidOperationException>(() =>
                owner.Reconcile(root, Array.Empty<FlowElement>(),
                    apply: () =>
                    {
                        Check(Throws<InvalidOperationException>(() => context.UnmountSubroot(root)),
                            "Explicit subroot unmount rejected during apply");
                        Check(Throws<InvalidOperationException>(() => WinUIRenderer.Unmount(host)),
                            "Explicit owner unmount rejected during apply");
                        Check(Throws<InvalidOperationException>(() => context.MountSubroot(pending)),
                            "New subroot mount rejected during apply");
                        throw new InvalidOperationException("Rollback probe");
                    },
                    rollback: () =>
                    {
                        rollbacks++;
                        Check(Throws<InvalidOperationException>(() => context.UnmountSubroot(root)),
                            "Explicit unmount rejected during rollback");
                    })),
                "Guarded apply failure propagates");
            Check(rollbacks == 1 && root.Children.Count == 1 &&
                ReferenceEquals(root.Children[0], leaf),
                "Rollback restores logical membership");
            Check(privateHost.Child is Panel && ReferenceEquals(native, leaf.Context.Native)
                && leaf.Cleanups == 0 && root.IsMounted,
                "Guard rejection preserves existing presentation");
            Check(!pending.IsMounted && ((Border)context.MountSubroot(pending)).Child is TextBlock,
                "Rejected mount releases reservation for retry");
            context.UnmountSubroot(root);
            Check(privateHost.Child == null && leaf.Cleanups == 1 && !root.IsMounted,
                "Explicit cleanup succeeds after guard exits");
        });
        Check(pending.Cleanups == 1 && !pending.IsMounted,
            "Owner cleanup releases recovered presentation");
    });

    private static void TestAcquisitionRelease()
    => Group("Authorized source acquisition release", () =>
    {
        var owner = new Owner
        {
            SupportsAcquisitionRelease = true
        };

        var other = new Owner
        {
            SupportsAcquisitionRelease = true
        };

        var root = new UIStack();
        var foreignRoot = new UIStack();

        var first = new Leaf();
        var second = new Leaf();
        var foreign = new Leaf();

        root.Add(first);
        root.Add(second);
        foreignRoot.Add(foreign);

        owner.Acquire(root);
        other.Acquire(foreignRoot);

        // A — Authorization and membership

        Check(
            Throws<LogicalContractException>(() =>
                other.RequestSubrootAcquisitionRelease(root, first)),
            "Foreign owner cannot release acquired member");

        Check(
            Throws<LogicalContractException>(() =>
                owner.RequestSubrootAcquisitionRelease(
                    foreignRoot, foreign)),
            "Owner cannot release member from foreign subroot");

        Check(
            Throws<LogicalContractException>(() =>
                owner.RequestSubrootAcquisitionRelease(root, foreign)),
            "Owner rejects foreign subroot member");

        Check(
            Throws<LogicalContractException>(() =>
                owner.RequestSubrootAcquisitionRelease(root, new Leaf())),
            "Owner rejects detached member");

        Check(
            owner.AcquisitionReleaseRequests == 0 &&
            other.AcquisitionReleaseRequests == 0,
            "Invalid requests never reach owner release hook");

        Check(
            root.Children.Count == 2 &&
            foreignRoot.Children.Count == 1,
            "Rejected requests preserve both subroots");


        // B — Unsupported owner

        owner.SupportsAcquisitionRelease = false;

        Check(
            Throws<LogicalContractException>(() =>
                owner.RequestSubrootAcquisitionRelease(root, first)),
            "Unsupported owner rejects acquisition release");

        Check(
            ReferenceEquals(first.LogicalParent, root) &&
            root.Children.Count == 2,
            "Unsupported release preserves source ownership");


        // C — Successful authorized release

        owner.SupportsAcquisitionRelease = true;

        owner.RequestSubrootAcquisitionRelease(root, first);

        Check(
            owner.AcquisitionReleaseRequests == 1,
            "Authorized request reaches owner release hook");

        Check(
            first.LogicalParent == null &&
            first.Parent == null,
            "Authorized release detaches source component");

        Check(
            root.Children.Count == 1 &&
            ReferenceEquals(root.Children[0], second),
            "Authorized release preserves remaining members");

        Check(
            ReferenceEquals(root.SubrootOwner, owner),
            "Member release preserves private subroot ownership");

        Check(
            second.Parent == null &&
            ReferenceEquals(second.LogicalParent, root),
            "Remaining member retains private ownership");

        Check(
            Throws<LogicalContractException>(() =>
                owner.RequestSubrootAcquisitionRelease(root, first)),
            "Repeated release of detached member rejected");


        // D — Released source can be acquired elsewhere

        var destination = new UIStack();

        destination.Add(first);

        Check(
            ReferenceEquals(first.Parent, destination),
            "Released source can be acquired by another container");

        // Release postcondition enforcement

        var ignored = new Leaf();
        var ignoredRoot = new UIStack();

        var ignoredOwner = new Owner
        {
            SupportsAcquisitionRelease = true,
            IgnoreAcquisitionRelease = true
        };

        var acquisitions = new CollectionAcquisitions();

        acquisitions.Register(ignored);
        acquisitions.RegisterGenerated(ignoredRoot);

        ignoredRoot.Add(ignored);

        acquisitions.ObserveAcquisition(ignored, ignoredRoot);

        ignoredOwner.Acquire(ignoredRoot);

        acquisitions.ValidatePresentation(ignoredOwner);

        Check(
            Throws<AggregateException>(() => acquisitions.Release()),
            "Acquisition subsystem rejects ineffective owner release");

        Check(
            ignoredOwner.AcquisitionReleaseRequests == 1,
            "Ineffective release reached authorized owner");

        Check(
            ReferenceEquals(ignored.LogicalParent, ignoredRoot),
            "Failed release preserves source ownership");

        ignoredOwner.IgnoreAcquisitionRelease = false;

        acquisitions.Release();

        Check(
            ignored.LogicalParent == null &&
            ignoredRoot.Children.Count == 0,
            "Failed acquisition release can be retried successfully");

        Check(
            ignoredOwner.AcquisitionReleaseRequests == 2,
            "Retry invokes authorized owner again");

        ignoredOwner.Release(ignoredRoot);

        // E — Cleanup

        owner.Release(root);
        other.Release(foreignRoot);
    });
}
