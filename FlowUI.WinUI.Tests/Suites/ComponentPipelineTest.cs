using FlowUI.WinUI.Core;
using FlowUI.WinUI.Rendering;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Automation.Provider;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

using FlowElement = FlowUI.WinUI.Core.UIElement;

namespace FlowUI.WinUI.Tests;

public static class ComponentPipelineTest
{
    private static int _passed;
    private static int _failed;

    private static TestResult _result = null!;
    private static TestSection _section = null!;

    public static TestResult Run()
    {
        var stopwatch = Stopwatch.StartNew();
        _result = new TestResult("Component Pipeline");
        _passed = 0;
        _failed = 0;

        var previousErrorMode = WinUIRenderer.ErrorMode;

        try
        {
            WinUIRenderer.ErrorMode = RenderErrorMode.Show;

            TestIdentity();
            TestPipeline();
            TestInterfacePipeline();
            TestProperties();
            TestPropertyInfrastructure();
            TestReactivity();
            TestEvents();
            TestChildren();
            TestChildHostRouting();
            TestStructuralReconciliation();
            TestEligibility();
            TestCleanup();
            TestNativeUnmount();
            TestRollback();
            TestThreadAffinity();
        }
        finally
        {
            WinUIRenderer.ErrorMode = previousErrorMode;
        }

        Debug.WriteLine("");
        Debug.WriteLine("========================================");
        Debug.WriteLine("     COMPONENT PIPELINE TEST RESULTS");
        Debug.WriteLine("========================================");
        Debug.WriteLine($"Passed:       {_passed}");
        Debug.WriteLine($"Failed:       {_failed}");
        Debug.WriteLine($"Total:        {_passed + _failed}");
        Debug.WriteLine("----------------------------------------");
        Debug.WriteLine(_failed == 0
            ? "ALL TESTS PASSED"
            : "TEST FAILURES DETECTED");
        Debug.WriteLine("========================================");
        _result.Duration = stopwatch.Elapsed;
        return _result;
    }

    // Test infrastructure

    private static void Check(bool condition, string description)
    {
        _section.Assertions.Add(new TestAssertion(description, condition));
        if (condition)
        {
            _passed++;
            Debug.WriteLine($"[PASS] {description}");
        }
        else
        {
            _failed++;
            Debug.WriteLine($"[FAIL] {description}");
        }
    }

    private static bool Throws<T>(Action action)
        where T : Exception
    {
        try
        {
            action();
            return false;
        }
        catch (T)
        {
            return true;
        }
    }

    private static void Group(string name, Action action)
    {
        Debug.WriteLine("");
        _section = new TestSection(name);
        _result.Sections.Add(_section);
        Debug.WriteLine($"--- {name} ---");

        try
        {
            action();
        }
        catch (Exception ex)
        {
            Check(false, $"Unexpected exception: {ex}");
        }
    }

    private static void Mounted(
        FlowElement element,
        Action<FrameworkElement> action)
    {
        var mount = WinUIRenderer.Mount(element);

        try
        {
            action(mount);
        }
        finally
        {
            WinUIRenderer.Unmount(mount);
        }
    }

    private static T Native<T>(FrameworkElement mount)
        where T : FrameworkElement
        => (T)((Border)mount).Child;

    // Test components

    private class Probe : Component<Probe, Button>
    {
        public UIProperty<string> Text { get; }

        public UIState<string>? ExternalState { get; set; }

        public List<string> Trace { get; } = new();

        public ComponentContext<Button>? Context { get; private set; }

        public Action? CleanupAction { get; set; }

        public string? FailAt { get; set; }

        public int CleanupCount { get; private set; }

        public int EventCount { get; private set; }

        public int ReactiveCount { get; private set; }

        public Probe(string text = "Initial", string? name = null)
            : base(name)
        {
            Text = Property(nameof(Text), text);
        }

        private void Stage(string name)
        {
            Trace.Add(name);

            if (FailAt == name)
                throw new InvalidOperationException(name);
        }

        protected override Button Create()
        {
            Stage("Create");

            return new Button();
        }

        protected override void Configure(
            ComponentContext<Button> context)
        {
            Context = context;

            context.OnCleanup(() =>
            {
                CleanupCount++;
                CleanupAction?.Invoke();
            });

            context.Bind(Text, (native, value) =>
                native.Content = value);

            if (ExternalState != null)
            {
                context.React(native =>
                {
                    ReactiveCount++;
                    native.Tag = ExternalState.Value;
                });
            }

            Stage("Configure");
        }

        protected override void Connect(
            ComponentContext<Button> context)
        {
            RoutedEventHandler handler = (_, _) => EventCount++;

            context.Subscribe(
                () => context.Native.Click += handler,
                () => context.Native.Click -= handler);

            Stage("Connect");
        }
    }

    private sealed class PropertyProbe
    : Component<PropertyProbe, TextBlock>
    {
        public UIProperty<int> Number { get; }

        public ComponentContext<TextBlock>? Context { get; private set; }

        public int Changes { get; private set; }
        public int LastChangedValue { get; private set; }

        public bool FailCallback { get; set; }
        public bool FailBinding { get; set; }
        public bool BindingWasGuarded { get; private set; }

        public PropertyProbe(int value = 20)
        {
            Number = Property(nameof(Number), value,
                validate: x => x >= 0,
                coerce: x => Math.Min(x, 100),
                onChanged: x =>
                {
                    Changes++;
                    LastChangedValue = x;

                    if (FailCallback)
                        throw new InvalidOperationException("Callback failure");
                });
        }

        public UIProperty<int> CreateProperty(string name, int value)
            => Property(name, value, validate: x => x >= 0);

        protected override TextBlock Create() => new();

        protected override void Configure(
            ComponentContext<TextBlock> context)
        {
            Context = context;

            context.Bind(Number, (native, value) =>
            {
                BindingWasGuarded = context.IsSynchronizing;

                if (FailBinding)
                    throw new InvalidOperationException("Binding failure");

                native.Text = value.ToString();
            });
        }
    }

    private sealed class DerivedProbe : Probe
    {
    }

    private sealed class InvalidProbe
        : Component<Probe, Button>
    {
        protected override Button Create() => new();
    }

    private sealed class EventButton : Button
    {
        public void RaiseClick()
        {
            var peer = new ButtonAutomationPeer(this);

            ((IInvokeProvider)peer).Invoke();
        }
    }

    private sealed class EventProbe
        : Component<EventProbe, EventButton>
    {
        public int Count { get; private set; }

        protected override EventButton Create() => new();

        protected override void Connect(
            ComponentContext<EventButton> context)
        {
            RoutedEventHandler handler = (_, _) => Count++;

            context.Subscribe(
                () => context.Native.Click += handler,
                () => context.Native.Click -= handler);
        }
    }

    private sealed class ProbeContainer
        : ContainerComponent<ProbeContainer, ContentControl>
    {
        public string? FailAt { get; set; }

        public int CleanupCount { get; private set; }

        public bool ChildrenReady { get; private set; }

        protected override ContentControl Create()
        {
            if (FailAt == "Create")
                throw new InvalidOperationException("Create");

            return new ContentControl();
        }

        protected override IChildHost CreateChildHost(
            ContentControl native)
        {
            if (FailAt == "CreateChildHost")
                throw new InvalidOperationException("CreateChildHost");

            var panel = new StackPanel();

            native.Content = panel;

            return ChildHost.Panel(panel);
        }

        protected override void Configure(
            ComponentContext<ContentControl> context)
        {
            var panel = (StackPanel)context.Native.Content;

            ChildrenReady = panel.Children.Count > 0;

            context.OnCleanup(() => CleanupCount++);

            if (FailAt == "Configure")
                throw new InvalidOperationException("Configure");
        }

        protected override void Connect(
            ComponentContext<ContentControl> context)
        {
            if (FailAt == "Connect")
                throw new InvalidOperationException("Connect");
        }
    }

    private sealed class InterfaceProbe : FlowElement, IComponent
    {
        public UIProperty<string> Text { get; }

        public List<string> Trace { get; } = new();

        public ComponentContext<EventButton>? Context { get; private set; }

        public int CleanupCount { get; private set; }
        public int EventCount { get; private set; }

        public bool FailConnect { get; set; }

        public InterfaceProbe(string text = "Initial")
        {
            Text = Property(nameof(Text), text);
        }

        public InterfaceProbe Native(Action<EventButton> configure)
        {
            AddNativeConfiguration(configure);
            return this;
        }

        private EventButton Create()
        {
            Trace.Add("Create");
            return new();
        }

        private void Configure(ComponentContext<EventButton> context)
        {
            Trace.Add("Configure");

            Context = context;

            context.OnCleanup(() => CleanupCount++);
            context.Bind(Text, (native, value) => native.Content = value);
        }

        private void Connect(ComponentContext<EventButton> context)
        {
            Trace.Add("Connect");

            RoutedEventHandler handler = (_, _) => EventCount++;

            context.Subscribe(
                () => context.Native.Click += handler,
                () => context.Native.Click -= handler);

            if (FailConnect)
                throw new InvalidOperationException("Connect");
        }

        FrameworkElement IComponent.RenderComponent()
            => ComponentPipeline.Render(
                this, Create, Configure, Connect);
    }

    private sealed class InterfaceContainerProbe : UIContainer, IComponent
    {
        public List<string> Trace { get; } = new();

        public int CleanupCount { get; private set; }

        public bool ChildrenReady { get; private set; }
        public bool FailConnect { get; set; }

        private ContentControl Create()
        {
            Trace.Add("Create");
            return new();
        }

        private IChildHost CreateChildHost(ContentControl native)
        {
            Trace.Add("CreateChildHost");

            var panel = new StackPanel();

            native.Content = panel;

            return ChildHost.Panel(panel);
        }

        private void Configure(ComponentContext<ContentControl> context)
        {
            Trace.Add("Configure");

            ChildrenReady =
                ((StackPanel)context.Native.Content).Children.Count > 0;

            context.OnCleanup(() => CleanupCount++);
        }

        private void Connect(ComponentContext<ContentControl> context)
        {
            Trace.Add("Connect");

            if (FailConnect)
                throw new InvalidOperationException("Connect");
        }

        FrameworkElement IComponent.RenderComponent()
            => ComponentPipeline.RenderContainer(
                this, Create, CreateChildHost, Configure, Connect);
    }

    private sealed class RoutingProbe
    : ContainerComponent<RoutingProbe, StackPanel>
    {
        public RoutingHost Host { get; private set; } = null!;

        public FlowElement? FailInsertion { get; set; }

        public int RemainingInsertionFailures { get; set; }
        public int RemainingRemovalFailures { get; set; }
        public FlowElement? FaultTarget { get; set; }

        public void Reconcile(params FlowElement[] children)
            => ReconcileChildren(
                children,
                apply: () => { },
                rollback: () => { },
                commit: () => { });

        protected override StackPanel Create() => new();

        protected override IChildHost CreateChildHost(StackPanel native)
        {
            Host = new RoutingHost(native, this);
            return Host;
        }
    }

    private sealed class RoutingHost : IChildHost
    {
        private readonly RoutingProbe _owner;

        public StackPanel Primary { get; } = new();
        public StackPanel Secondary { get; } = new();

        public List<(FlowElement Element, FrameworkElement Native)> Entries
        { get; } = new();

        public List<(int Index, FlowElement Element, FrameworkElement Native)> Insertions
        { get; } = new();

        public List<(FlowElement Element, FrameworkElement Native)> Removals
        { get; } = new();

        public RoutingHost(StackPanel native, RoutingProbe owner)
        {
            _owner = owner;

            native.Children.Add(Primary);
            native.Children.Add(Secondary);
        }

        private StackPanel Resolve(FlowElement element)
            => element is DerivedProbe ? Secondary : Primary;

        public void Insert(int index, FrameworkElement child)
            => throw new InvalidOperationException("Legacy insertion invoked");

        public void Remove(FrameworkElement child)
            => throw new InvalidOperationException("Legacy removal invoked");

        public void Insert(
            int index,
            FlowElement element,
            FrameworkElement child)
        {

            if (ReferenceEquals(element, _owner.FaultTarget) &&
                _owner.RemainingInsertionFailures > 0)
            {
                _owner.RemainingInsertionFailures--;

                throw new InvalidOperationException(
                    "Injected insertion failure");
            }

            Insertions.Add((index, element, child));

            var panel = Resolve(element);

            int localIndex = Entries.Take(index)
                .Count(entry => ReferenceEquals(
                    Resolve(entry.Element), panel));

            panel.Children.Insert(localIndex, child);

            Entries.Insert(index, (element, child));

            if (ReferenceEquals(element, _owner.FailInsertion))
                throw new InvalidOperationException("Insertion failure");
        }

        public void Remove(
            FlowElement element,
            FrameworkElement child)
        {

            if (ReferenceEquals(element, _owner.FaultTarget) &&
                _owner.RemainingRemovalFailures > 0)
            {
                _owner.RemainingRemovalFailures--;

                throw new InvalidOperationException(
                    "Injected removal failure");
            }

            Removals.Add((element, child));

            Resolve(element).Children.Remove(child);

            Entries.RemoveAll(entry =>
                ReferenceEquals(entry.Element, element) &&
                ReferenceEquals(entry.Native, child));
        }
    }

    private sealed class ReconciliationProbe
    : ContainerComponent<ReconciliationProbe, StackPanel>
    {
        public bool Intercept { get; set; }
        public bool RejectDirect { get; set; }

        public int Handled { get; private set; }
        public int Applied { get; private set; }
        public int RolledBack { get; private set; }
        public int Committed { get; private set; }

        public Action? DuringApply { get; set; }
        public Action? DuringRollback { get; set; }
        public Action? DuringCommit { get; set; }

        public FlowElement? RejectedChild { get; set; }

        public FlowElement[] Structure { get; private set; }
            = Array.Empty<FlowElement>();

        protected override StackPanel Create() => new();

        protected override IChildHost CreateChildHost(StackPanel native)
            => ChildHost.Panel(native);

        public void Reconcile(
            FlowElement[] next,
            FlowElement? namedElement = null,
            string? assignedName = null, Action? committed = null)
        {
            var previous = Structure;

            ReconcileChildren(
                next,
                apply: () =>
                {
                    Structure = next.ToArray();
                    Applied++;
                    DuringApply?.Invoke();
                },
                rollback: () =>
                {
                    Structure = previous;
                    RolledBack++;
                    DuringRollback?.Invoke();
                },
                commit: () =>
                {
                    Committed++;
                    DuringCommit?.Invoke();
                },
                namedElement: namedElement,
                assignedName: assignedName, committed: committed);
        }

        protected internal override void ValidateChild(
            FlowElement child,
            FlowElement? replacing = null)
        {
            if (ReferenceEquals(child, RejectedChild))
                throw new InvalidOperationException("Rejected child");
        }

        protected internal override void ValidateDirectChildMutation()
        {
            if (RejectDirect)
                throw new InvalidOperationException("Direct mutation rejected");
        }

        protected internal override bool HandleChildInsertion(
            int index, FlowElement element, Action? committed = null)
        {
            if (!Intercept) return false;

            var next = Children.ToList();
            next.Insert(index, element);

            Reconcile(next.ToArray(), committed: committed);
            Handled++;
            return true;
        }

        protected internal override bool HandleChildReplacement(
            int index, FlowElement element)
        {
            if (!Intercept) return false;

            var next = Children.ToArray();
            next[index] = element;

            Reconcile(next);
            Handled++;
            return true;
        }

        protected internal override bool HandleChildRemoval(int index)
        {
            if (!Intercept) return false;

            var next = Children.ToList();
            next.RemoveAt(index);

            Reconcile(next.ToArray());
            Handled++;
            return true;
        }

        protected internal override bool HandleChildClear()
        {
            if (!Intercept) return false;

            Reconcile(Array.Empty<FlowElement>());
            Handled++;
            return true;
        }

        protected internal override bool HandleChildMove(
            int oldIndex, int newIndex)
        {
            if (!Intercept) return false;

            var next = Children.ToList();
            var child = next[oldIndex];

            next.RemoveAt(oldIndex);
            next.Insert(newIndex, child);

            Reconcile(next.ToArray());
            Handled++;
            return true;
        }

        protected internal override bool HandleNamedAssignment(
            string name, FlowElement element, Action? committed = null)
        {
            if (!Intercept) return false;

            var next = Children.ToList();
            var existing = Get(name);

            if (ReferenceEquals(existing, element))
            {
                committed?.Invoke();
                return true;
            }

            if (existing == null)
                next.Add(element);
            else
                next[next.IndexOf(existing)] = element;

            Reconcile(next.ToArray(), element, name, committed);
            Handled++;
            return true;
        }
    }

    // Identity

    private static void TestIdentity()
    {
        Group("Component identity", () =>
        {
            var probe = new Probe();

            Check(probe is FlowElement,
                "Component inherits UIElement");

            Check(ReferenceEquals(probe,
                probe.Native(native => native.Opacity = 1)),
                "Native preserves component identity");

            var container = new ProbeContainer();

            Check(ReferenceEquals(container, container.With(probe)),
                "With preserves container identity");

            Check(Throws<InvalidOperationException>(() =>
                new InvalidProbe()),
                "Invalid self-type declaration rejected");

            Mounted(new DerivedProbe(), mount =>
            {
                Check(Native<Button>(mount) != null,
                    "Derived component renders");
            });
        });
    }

    // Pipeline ordering

    private static void TestPipeline()
    {
        Group("Rendering pipeline", () =>
        {
            var probe = new Probe();

            probe.TemplateScope((Button native) =>
            {
                probe.Trace.Add("Scope");
                native.Content = "Scope";
            });

            probe.Native(native =>
            {
                probe.Trace.Add("Native");
                native.Content = "Native";
            });

            Mounted(probe, mount =>
            {
                Check(probe.Trace.SequenceEqual(new[]
                {
                    "Create",
                    "Configure",
                    "Scope",
                    "Native",
                    "Connect"
                }), "Pipeline stages execute in correct order");

                Check(Equals(Native<Button>(mount).Content, "Native"),
                    "Local configuration overrides initial binding");

                probe.Text.Value = "Updated";

                Check(Equals(Native<Button>(mount).Content, "Updated"),
                    "Property binding remains active after configuration");
            });

            Check(probe.CleanupCount == 1,
                "Component cleanup executes once");

            var container = new ProbeContainer()
                .With(new Probe());

            Mounted(container, _ =>
            {
                Check(container.ChildrenReady,
                    "Children synchronized before Configure");
            });
        });
    }

    private static void TestInterfacePipeline()
    {
        Group("Interface component lifecycle", () =>
        {
            var probe = new InterfaceProbe();

            probe.TemplateScope((EventButton native) =>
            {
                probe.Trace.Add("Scope");
                native.Content = "Scope";
            });

            probe.Native(native =>
            {
                probe.Trace.Add("Native");
                native.Content = "Native";
            });

            EventButton? previous = null;
            ComponentContext<EventButton>? previousContext = null;

            Mounted(probe, mount =>
            {
                var native = Native<EventButton>(mount);

                previous = native;
                previousContext = probe.Context;

                Check(probe.Trace.SequenceEqual(new[]
                {
                "Create",
                "Configure",
                "Scope",
                "Native",
                "Connect"
            }), "Interface component preserves pipeline ordering");

                Check(Equals(native.Content, "Native"),
                    "Interface component applies native configuration");

                probe.Text.Value = "Updated";

                Check(Equals(native.Content, "Updated"),
                    "Interface component property binding remains active");

                native.RaiseClick();

                Check(probe.EventCount == 1,
                    "Interface component receives native events");
            });

            Check(probe.CleanupCount == 1,
                "Interface component cleanup executes once");

            Check(Throws<ObjectDisposedException>(() =>
                previousContext!.OnCleanup(() => { })),
                "Interface component context disposed on unmount");

            probe.Text.Value = "After unmount";

            Check(Equals(previous!.Content, "Updated"),
                "Interface component binding removed on unmount");

            previous.RaiseClick();

            Check(probe.EventCount == 1,
                "Interface component event unsubscribed on unmount");

            Mounted(probe, mount =>
            {
                var native = Native<EventButton>(mount);

                Check(!ReferenceEquals(previous, native),
                    "Interface component remount creates fresh native control");

                Check(!ReferenceEquals(previousContext, probe.Context),
                    "Interface component remount creates fresh context");

                native.RaiseClick();

                Check(probe.EventCount == 2,
                    "Interface component remount restores event subscription");

                previous.RaiseClick();

                Check(probe.EventCount == 2,
                    "Previous interface representation remains unsubscribed");
            });

            Check(probe.CleanupCount == 2,
                "Interface component mounts have independent cleanup");
        });
        Group("Interface container lifecycle", () =>
        {
            var root = new InterfaceContainerProbe();

            var first = new InterfaceProbe("First");
            var second = new InterfaceProbe("Second");
            var third = new InterfaceProbe("Third");

            root.Add(first);
            root.Add(second);

            StackPanel? previous = null;

            Mounted(root, mount =>
            {
                var panel = (StackPanel)Native<ContentControl>(mount).Content;

                previous = panel;

                string[] Order() => panel.Children
                    .Cast<Button>()
                    .Select(button => (string)button.Content)
                    .ToArray();

                Check(root.Trace.SequenceEqual(new[]
                {
            "Create",
            "CreateChildHost",
            "Configure",
            "Connect"
        }), "Interface container preserves pipeline ordering");

                Check(root.ChildrenReady,
                    "Interface container synchronizes children before Configure");

                Check(Order().SequenceEqual(new[] { "First", "Second" }),
                    "Interface container preserves initial child order");

                root.Add(third);

                Check(Order().SequenceEqual(new[] { "First", "Second", "Third" }),
                    "Interface container synchronizes added children");

                var thirdNative = panel.Children[2];

                root.Children.Move(2, 0);

                Check(Order().SequenceEqual(new[] { "Third", "First", "Second" }),
                    "Interface container synchronizes child movement");

                Check(ReferenceEquals(thirdNative, panel.Children[0]) &&
                      third.CleanupCount == 0,
                    "Interface container movement preserves native lifetime");

                root.Remove(first);

                Check(Order().SequenceEqual(new[] { "Third", "Second" }) &&
                      first.CleanupCount == 1,
                    "Interface container removes and cleans up children");

                root.Children[0] = first;

                Check(Order().SequenceEqual(new[] { "First", "Second" }) &&
                      third.CleanupCount == 1,
                    "Interface container synchronizes replacement");

                root.Clear();

                Check(panel.Children.Count == 0 &&
                      first.CleanupCount == 2 &&
                      second.CleanupCount == 1,
                    "Interface container resets native children");

                root.Add(first);
                root.Add(second);

                Check(Order().SequenceEqual(new[] { "First", "Second" }),
                    "Interface container supports reinsertion");
            });

            Check(previous!.Children.Count == 0,
                "Interface container detaches native children on unmount");

            Check(root.CleanupCount == 1 &&
                  first.CleanupCount == 3 &&
                  second.CleanupCount == 2,
                "Interface container cleans up all active lifetimes");

            Check(root.Children.Count == 2 &&
                  ReferenceEquals(first.Parent, root) &&
                  ReferenceEquals(second.Parent, root),
                "Interface container unmount preserves logical ownership");

            Mounted(root, mount =>
            {
                var panel = (StackPanel)Native<ContentControl>(mount).Content;

                Check(!ReferenceEquals(previous, panel) &&
                      panel.Children.Count == 2,
                    "Interface container remount reconstructs native hierarchy");

                Check(previous.Children.Count == 0,
                    "Interface container remount leaves previous host detached");
            });

            Check(root.CleanupCount == 2 &&
                  first.CleanupCount == 4 &&
                  second.CleanupCount == 3,
                "Interface container remount has independent cleanup");
        });
        Group("Interface rendering rollback", () =>
        {
            var probe = new InterfaceProbe
            {
                FailConnect = true
            };

            Mounted(probe, mount =>
            {
                Check(((Border)mount).Child is InfoBar,
                    "Interface component failure produces error representation");

                Check(probe.CleanupCount == 1,
                    "Interface component failure rolls back registered resources");

                Check(Throws<ObjectDisposedException>(() =>
                    probe.Context!.OnCleanup(() => { })),
                    "Interface component rollback disposes context");

                probe.Context!.Native.RaiseClick();

                Check(probe.EventCount == 0,
                    "Interface component rollback removes event subscription");
            });

            probe.FailConnect = false;

            Mounted(probe, mount =>
            {
                Check(((Border)mount).Child is EventButton,
                    "Interface component recovers after rendering failure");
            });

            var root = new InterfaceContainerProbe
            {
                FailConnect = true
            };

            var child = new InterfaceProbe();

            root.Add(child);

            Mounted(root, mount =>
            {
                Check(((Border)mount).Child is InfoBar,
                    "Interface container failure produces error representation");

                Check(root.CleanupCount == 1 &&
                      child.CleanupCount == 1,
                    "Interface container rollback cleans up parent and child");

                Check(root.Children.Count == 1 &&
                      ReferenceEquals(child.Parent, root),
                    "Interface container rollback preserves logical ownership");
            });

            root.FailConnect = false;

            Mounted(root, mount =>
            {
                var panel = (StackPanel)Native<ContentControl>(mount).Content;

                Check(panel.Children.Count == 1 &&
                      panel.Children[0] is EventButton,
                    "Interface container recovers after rendering failure");
            });
        });

        Group("Interface thread affinity", () =>
        {
            var probe = new InterfaceProbe();

            Mounted(probe, _ =>
            {
                Check(Task.Run(() =>
                    Throws<InvalidOperationException>(() =>
                        probe.Text.Value = "Wrong thread"))
                    .GetAwaiter().GetResult(),
                    "Mounted interface component rejects cross-thread mutation");

                Check(Task.Run(() =>
                    Throws<InvalidOperationException>(() =>
                        probe.Context!.OnCleanup(() => { })))
                    .GetAwaiter().GetResult(),
                    "Interface context rejects cross-thread registration");
            });

            Task.Run(() => probe.Text.Value = "Released")
                .GetAwaiter().GetResult();

            Check(probe.Text.Value == "Released",
                "Interface component releases affinity after unmount");

            var failed = new InterfaceProbe
            {
                FailConnect = true
            };

            Mounted(failed, _ => { });

            Task.Run(() => failed.Text.Value = "Released")
                .GetAwaiter().GetResult();

            Check(failed.Text.Value == "Released",
                "Interface component releases affinity after rendering failure");
        });
    }

    // Property synchronization

    private static void TestProperties()
    {
        Group("Component properties", () =>
        {
            var first = new Probe("First");
            var second = new Probe("Second");

            Mounted(first, mount =>
            {
                var native = Native<Button>(mount);

                Check(Equals(native.Content, "First"),
                    "Initial property binding");

                first.Text.Value = "Changed";

                Check(Equals(native.Content, "Changed"),
                    "Property update reaches native control");

                Check(second.Text.Value == "Second",
                    "Component properties remain independent");

                Check(Throws<InvalidOperationException>(() =>
                    first.Context!.Bind(second.Text,
                        (control, value) => control.Content = value)),
                    "Binding foreign property rejected");
            });

            var context = first.Context!;

            Check(Throws<ObjectDisposedException>(() =>
                context.Bind(first.Text, (_, _) => { })),
                "Disposed context rejects Bind");

            Check(Throws<ObjectDisposedException>(() =>
                context.React(_ => { })),
                "Disposed context rejects React");

            Check(Throws<ObjectDisposedException>(() =>
                context.OnCleanup(() => { })),
                "Disposed context rejects OnCleanup");

            bool subscribed = false;

            Check(Throws<ObjectDisposedException>(() =>
                context.Subscribe(
                    () => subscribed = true,
                    () => { })),
                "Disposed context rejects Subscribe");

            Check(!subscribed,
                "Rejected subscription has no side effects");

            Mounted(first, mount =>
            {
                Check(!ReferenceEquals(context, first.Context),
                    "Remount creates a fresh context");

                Check(Equals(Native<Button>(mount).Content, "Changed"),
                    "Remount restores current property value");
            });

            Check(first.CleanupCount == 2,
                "Each mount has independent cleanup");
        });
    }

    // Generic property infrastructure

    private static void TestPropertyInfrastructure()
    {
        Group("Property validation and coercion", () =>
        {
            var probe = new PropertyProbe(150);

            Check(probe.Number.Value == 100,
                "Initial property value coerced");

            Check(probe.Changes == 0,
                "Initialization does not invoke change callback");

            Check(Throws<ArgumentException>(() =>
                new PropertyProbe(-1)),
                "Invalid initial property value rejected");

            Check(Throws<ArgumentException>(() =>
                probe.Number.Value = -1),
                "Invalid property assignment rejected");

            Check(probe.Number.Value == 100 && probe.Changes == 0,
                "Rejected assignment preserves property state");

            probe.Number.Value = 200;

            Check(probe.Changes == 0,
                "Equivalent coerced value suppresses notification");

            probe.Number.Value = 50;

            Check(probe.Changes == 1 &&
                  probe.LastChangedValue == 50,
                "Change callback receives effective value");

            probe.Number.Value = 150;

            Check(probe.Number.Value == 100 &&
                  probe.LastChangedValue == 100,
                "Change callback receives coerced value");

            probe.Number.Coerce();

            Check(probe.Changes == 2,
                "Unchanged recoercion suppresses notification");

            Check(Throws<InvalidOperationException>(() =>
                probe.CreateProperty(nameof(PropertyProbe.Number), 0)),
                "Duplicate property name rejected");

            Check(Throws<ArgumentException>(() =>
                probe.CreateProperty("Additional", -1)),
                "Invalid property registration rejected");

            var additional = probe.CreateProperty("Additional", 10);

            Check(additional.Value == 10,
                "Failed registration does not reserve property name");
        });

        Group("Automatic property reactivity", () =>
        {
            var probe = new PropertyProbe();
            int executions = 0;

            probe.Native(native =>
            {
                executions++;
                native.Tag = probe.Number.Value;
            });

            TextBlock? native = null;

            Mounted(probe, mount =>
            {
                native = Native<TextBlock>(mount);

                Check(executions == 1 &&
                      Equals(native.Tag, 20),
                    "Logical property automatically tracked");

                probe.Number.Value = 40;

                Check(executions == 2 &&
                      Equals(native.Tag, 40),
                    "Logical property triggers reactive effect");

                Check(native.Text == "40",
                    "Automatic effect preserves component binding");

                probe.Number.Value = 40;

                Check(executions == 2,
                    "Equal property value does not trigger effect");
            });

            probe.Number.Value = 60;

            Check(executions == 2,
                "Unmount disposes automatic property dependency");

            Check(native!.Text == "40" &&
                  Equals(native.Tag, 40),
                "Unmount disposes property binding and effect");

            Mounted(probe, mount =>
            {
                Check(executions == 3 &&
                      Equals(Native<TextBlock>(mount).Tag, 60),
                    "Remount restores automatic property dependency");
            });
        });

        Group("Property notification and synchronization safety", () =>
        {
            var probe = new PropertyProbe();

            int notifications = 0;
            bool bindingReady = false;
            bool callbackReady = false;

            probe.PropertyChanged += (_, args) =>
            {
                if (args.PropertyName != nameof(PropertyProbe.Number))
                    return;

                notifications++;

                bindingReady = probe.Context!.Native.Text ==
                    probe.Number.Value.ToString();

                callbackReady =
                    probe.LastChangedValue == probe.Number.Value;
            };

            Mounted(probe, mount =>
            {
                var native = Native<TextBlock>(mount);
                var context = probe.Context!;

                Check(probe.BindingWasGuarded,
                    "Initial binding executes within synchronization guard");

                Check(!context.IsSynchronizing,
                    "Initial synchronization guard released");

                probe.Number.Value = 30;

                Check(notifications == 1,
                    "Owner receives property notification once");

                Check(bindingReady,
                    "Binding precedes owner notification");

                Check(callbackReady,
                    "Change callback precedes owner notification");

                Check(probe.BindingWasGuarded &&
                      !context.IsSynchronizing,
                    "Updated binding enters and releases guard");

                probe.FailCallback = true;

                Check(Throws<AggregateException>(() =>
                    probe.Number.Value = 40),
                    "Change callback failure propagated");

                Check(probe.Number.Value == 40,
                    "Callback failure preserves committed value");

                Check(native.Text == "40",
                    "Binding survives callback failure");

                Check(notifications == 2,
                    "Owner notification survives callback failure");

                probe.FailCallback = false;
                probe.FailBinding = true;

                Check(Throws<AggregateException>(() =>
                    probe.Number.Value = 50),
                    "Binding failure propagated");

                Check(probe.Number.Value == 50,
                    "Binding failure preserves committed value");

                Check(!context.IsSynchronizing,
                    "Synchronization guard released after binding failure");

                Check(notifications == 3,
                    "Owner notification survives binding failure");

                probe.FailBinding = false;

                probe.Number.Value = 60;

                Check(native.Text == "60",
                    "Binding recovers after failure");

                Check(bindingReady && callbackReady &&
                      notifications == 4,
                    "Notification ordering recovers after failure");

                probe.FailBinding = true;
                probe.FailCallback = true;

                int errors = 0;

                try
                {
                    probe.Number.Value = 70;
                }
                catch (AggregateException ex)
                {
                    errors = ex.Flatten().InnerExceptions.Count;
                }

                Check(errors == 2,
                    "Callback and binding failures aggregated");

                Check(notifications == 5,
                    "Owner notified despite multiple failures");

                Check(!context.IsSynchronizing,
                    "Multiple failures do not retain synchronization guard");

                probe.FailBinding = false;
                probe.FailCallback = false;

                probe.Number.Value = 80;

                Check(native.Text == "80" &&
                      bindingReady && callbackReady,
                    "Property infrastructure recovers after aggregate failure");
            });
        });
    }

    // Reactive effects

    private static void TestReactivity()
    {
        Group("Component reactivity", () =>
        {
            var state = new UIState<string>("Initial");

            var probe = new Probe
            {
                ExternalState = state
            };

            Button? native = null;

            Mounted(probe, mount =>
            {
                native = Native<Button>(mount);

                Check(Equals(native.Tag, "Initial"),
                    "React executes initially");

                Check(probe.ReactiveCount == 1,
                    "Initial reactive execution occurs once");

                state.Value = "Changed";

                Check(Equals(native.Tag, "Changed"),
                    "React tracks external state");

                Check(probe.ReactiveCount == 2,
                    "State change executes effect once");

                state.Value = "Changed";

                Check(probe.ReactiveCount == 2,
                    "Equal state does not execute effect");
            });

            state.Value = "After unmount";

            Check(probe.ReactiveCount == 2,
                "Reactive effect disposed on unmount");

            Check(Equals(native!.Tag, "Changed"),
                "Unmounted native control remains unchanged");

            Mounted(probe, mount =>
            {
                Check(Equals(Native<Button>(mount).Tag, "After unmount"),
                    "Remount reads current external state");
            });
        });
    }

    // Native events

    private static void TestEvents()
    {
        Group("Native events", () =>
        {
            var probe = new EventProbe();

            EventButton? native = null;

            Mounted(probe, mount =>
            {
                native = Native<EventButton>(mount);

                native.RaiseClick();

                Check(probe.Count == 1,
                    "Native event reaches component");

                native.RaiseClick();

                Check(probe.Count == 2,
                    "Repeated native events work");
            });

            native!.RaiseClick();

            Check(probe.Count == 2,
                "Native event unsubscribed on unmount");

            Mounted(probe, mount =>
            {
                Native<EventButton>(mount).RaiseClick();

                Check(probe.Count == 3,
                    "Remount establishes fresh subscription");

                native.RaiseClick();

                Check(probe.Count == 3,
                    "Previous representation remains unsubscribed");
            });
        });
    }

    // Child host synchronization

    private static void TestChildren()
    {
        Group("Generalized child hosts", () =>
        {
            var a = new Probe("A");
            var b = new Probe("B");
            var c = new Probe("C");

            var root = new ProbeContainer()
                .With(a)
                .With(b);

            Mounted(root, mount =>
            {
                var native = Native<ContentControl>(mount);
                var panel = (StackPanel)native.Content;

                string[] Order() => panel.Children
                    .Cast<Button>()
                    .Select(button => (string)button.Content)
                    .ToArray();

                Check(Order().SequenceEqual(new[] { "A", "B" }),
                    "Initial children preserve order");

                root.Add(c);

                Check(Order().SequenceEqual(new[] { "A", "B", "C" }),
                    "Adding child updates host");

                root.Children.Move(2, 0);

                Check(Order().SequenceEqual(new[] { "C", "A", "B" }),
                    "Moving child updates native order");

                Check(c.CleanupCount == 0,
                    "Moving child preserves lifetime");

                root.Remove(a);

                Check(Order().SequenceEqual(new[] { "C", "B" }),
                    "Removing child updates host");

                Check(a.CleanupCount == 1,
                    "Removed child cleaned up");

                var d = new Probe("D");

                root.Children[0] = d;

                Check(Order().SequenceEqual(new[] { "D", "B" }),
                    "Replacing child updates host");

                Check(c.CleanupCount == 1,
                    "Replaced child cleaned up");

                root.Clear();

                Check(panel.Children.Count == 0,
                    "Reset removes all managed children");

                Check(b.CleanupCount == 1 && d.CleanupCount == 1,
                    "Reset cleans up all children");

                root.Add(a);

                Check(Order().SequenceEqual(new[] { "A" }),
                    "Previously removed child can be rendered again");
            });

            Check(a.CleanupCount == 2,
                "Reinserted child cleaned up on unmount");

            Check(root.CleanupCount == 1,
                "Container cleanup executes once");
        });
    }

    private static void TestChildHostRouting()
    {
        Group("Logical child host routing", () =>
        {
            var a = new Probe("A");
            var b = new DerivedProbe();
            var c = new Probe("C");
            var d = new DerivedProbe();

            b.Text.Value = "B";
            d.Text.Value = "D";

            var root = new RoutingProbe()
                .With(a)
                .With(b)
                .With(c)
                .With(d);

            RoutingHost? previous = null;

            Mounted(root, mount =>
            {
                var host = root.Host;
                previous = host;

                string[] Order(StackPanel panel) => panel.Children
                    .Cast<Button>()
                    .Select(button => (string)button.Content)
                    .ToArray();

                void VerifyOrder(
                    string description,
                    string[] primary,
                    string[] secondary)
                {
                    Check(Order(host.Primary).SequenceEqual(primary) &&
                          Order(host.Secondary).SequenceEqual(secondary),
                        description);

                    Check(host.Entries.Select(entry => entry.Element)
                        .SequenceEqual(root.Children),
                        $"{description}: combined sequence preserved");
                }

                VerifyOrder("Initial routing",
                    new[] { "A", "C" },
                    new[] { "B", "D" });

                Check(host.Insertions.Select(entry => entry.Index)
                    .SequenceEqual(new[] { 0, 1, 2, 3 }),
                    "Initial insertions receive combined indices");

                Check(host.Insertions.Select(entry => entry.Element)
                    .SequenceEqual(new FlowElement[] { a, b, c, d }),
                    "Initial insertions receive exact logical identities");

                Check(host.Insertions.All(entry =>
                    ReferenceEquals(
                        ((Probe)entry.Element).Context!.Native,
                        entry.Native)),
                    "Initial insertions receive matching native identities");

                var e = new Probe("E");

                root.Children.Insert(2, e);

                VerifyOrder("Interleaved insertion",
                    new[] { "A", "E", "C" },
                    new[] { "B", "D" });

                Check(host.Insertions.Last().Index == 2 &&
                      ReferenceEquals(host.Insertions.Last().Element, e),
                    "Insertion receives correct combined index and identity");

                var dNative = d.Context!.Native;

                root.Children.Move(4, 0);

                VerifyOrder("Movement across host boundaries",
                    new[] { "A", "E", "C" },
                    new[] { "D", "B" });

                Check(ReferenceEquals(host.Secondary.Children[0], dNative) &&
                      d.CleanupCount == 0,
                    "Movement preserves native identity and lifetime");

                Check(ReferenceEquals(host.Removals.Last().Element, d) &&
                      ReferenceEquals(host.Removals.Last().Native, dNative),
                    "Movement removal receives matching identities");

                Check(host.Insertions.Last().Index == 0 &&
                      ReferenceEquals(host.Insertions.Last().Element, d) &&
                      ReferenceEquals(host.Insertions.Last().Native, dNative),
                    "Movement insertion receives matching identities and index");

                root.Remove(a);

                VerifyOrder("Removal",
                    new[] { "E", "C" },
                    new[] { "D", "B" });

                Check(a.CleanupCount == 1 &&
                      ReferenceEquals(host.Removals.Last().Element, a) &&
                      ReferenceEquals(host.Removals.Last().Native, a.Context!.Native),
                    "Removal receives correct identities and cleans up lifetime");

                var replacement = new DerivedProbe();
                replacement.Text.Value = "R";

                root.Children[2] = replacement;

                VerifyOrder("Replacement across hosts",
                    new[] { "C" },
                    new[] { "D", "B", "R" });

                Check(e.CleanupCount == 1 &&
                      ReferenceEquals(host.Removals.Last().Element, e) &&
                      ReferenceEquals(host.Insertions.Last().Element, replacement) &&
                      host.Insertions.Last().Index == 2,
                    "Replacement receives correct logical identities and index");

                host.Removals.Clear();

                root.Clear();

                VerifyOrder("Reset",
                    Array.Empty<string>(),
                    Array.Empty<string>());

                Check(host.Removals.Count == 4 &&
                      host.Removals.All(entry =>
                          ReferenceEquals(
                              ((Probe)entry.Element).Context!.Native,
                              entry.Native)),
                    "Reset supplies matching logical and native identities");

                Check(b.CleanupCount == 1 &&
                      c.CleanupCount == 1 &&
                      d.CleanupCount == 1 &&
                      replacement.CleanupCount == 1,
                    "Reset cleans up all represented children");

                root.Add(a);
                root.Add(b);

                VerifyOrder("Reinsertion after reset",
                    new[] { "A" },
                    new[] { "B" });

                host.Removals.Clear();
            });

            Check(previous!.Primary.Children.Count == 0 &&
                  previous.Secondary.Children.Count == 0 &&
                  previous.Entries.Count == 0,
                "Unmount detaches both native hosts");

            Check(previous.Removals.Count == 2 &&
                  previous.Removals.Any(entry =>
                      ReferenceEquals(entry.Element, a) &&
                      ReferenceEquals(entry.Native, a.Context!.Native)) &&
                  previous.Removals.Any(entry =>
                      ReferenceEquals(entry.Element, b) &&
                      ReferenceEquals(entry.Native, b.Context!.Native)),
                "Unmount supplies matching logical and native identities");

            Check(a.CleanupCount == 2 && b.CleanupCount == 2,
                "Unmount cleans up reinserted children");

            Check(root.Children.SequenceEqual(new FlowElement[] { a, b }) &&
                  ReferenceEquals(a.Parent, root) &&
                  ReferenceEquals(b.Parent, root),
                "Unmount preserves logical composition and ownership");

            Mounted(root, mount =>
            {
                Check(!ReferenceEquals(previous, root.Host) &&
                      root.Host.Primary.Children.Count == 1 &&
                      root.Host.Secondary.Children.Count == 1,
                    "Remount reconstructs independent routing hosts");

                Check(previous.Entries.Count == 0 &&
                      previous.Primary.Children.Count == 0 &&
                      previous.Secondary.Children.Count == 0,
                    "Remount leaves previous hosts detached");
            });
        });
        Group("Logical child host eligibility", () =>
        {
            bool visible = false;

            var a = new Probe("A");
            var b = new DerivedProbe();
            var c = new DerivedProbe();
            var d = new Probe("D");

            b.Text.Value = "B";
            c.Text.Value = "C";

            b.When(() => visible);

            var root = new RoutingProbe()
                .With(a)
                .With(b)
                .With(c)
                .With(d);

            Mounted(root, _ =>
            {
                var host = root.Host;

                Check(host.Entries.Select(entry => entry.Element)
                    .SequenceEqual(new FlowElement[] { a, c, d }),
                    "Ineligible child omitted from combined sequence");

                Check(host.Insertions.Select(entry => entry.Index)
                    .SequenceEqual(new[] { 0, 1, 2 }),
                    "Insertion indices exclude ineligible children");

                visible = true;
                root.InvalidateConditions();

                var previous = b.Context!.Native;

                Check(host.Insertions.Last().Index == 1 &&
                      ReferenceEquals(host.Insertions.Last().Element, b),
                    "Eligibility insertion receives correct combined index");

                Check(host.Secondary.Children.Count == 2 &&
                      ReferenceEquals(host.Secondary.Children[0], previous) &&
                      ReferenceEquals(host.Secondary.Children[1], c.Context!.Native),
                    "Eligibility insertion preserves destination order");

                visible = false;
                root.InvalidateConditions();

                Check(host.Secondary.Children.Count == 1 &&
                      ReferenceEquals(host.Secondary.Children[0], c.Context!.Native),
                    "Eligibility removal affects correct destination");

                Check(ReferenceEquals(host.Removals.Last().Element, b) &&
                      ReferenceEquals(host.Removals.Last().Native, previous),
                    "Eligibility removal supplies matching identities");

                Check(b.CleanupCount == 1,
                    "Eligibility removal cleans up representation");

                visible = true;
                root.InvalidateConditions();

                Check(!ReferenceEquals(previous, b.Context!.Native),
                    "Eligibility restoration creates fresh representation");

                Check(host.Entries.Select(entry => entry.Element)
                    .SequenceEqual(root.Children),
                    "Eligibility restoration reconstructs combined sequence");
            });

            Check(b.CleanupCount == 2,
                "Restored representation cleaned up on unmount");
        });

        Group("Logical child host insertion rollback", () =>
        {
            var a = new Probe("A");
            var b = new DerivedProbe();

            b.Text.Value = "B";

            var root = new RoutingProbe
            {
                FailInsertion = b
            };

            root.Add(a);
            root.Add(b);

            Mounted(root, mount =>
            {
                var host = root.Host;

                Check(((Border)mount).Child is InfoBar,
                    "Host insertion failure produces error representation");

                Check(host.Primary.Children.Count == 0 &&
                      host.Secondary.Children.Count == 0 &&
                      host.Entries.Count == 0,
                    "Insertion rollback detaches all native representations");

                Check(host.Removals.Any(entry =>
                    ReferenceEquals(entry.Element, b) &&
                    ReferenceEquals(entry.Native, b.Context!.Native)),
                    "Failed insertion rollback supplies matching identities");

                Check(host.Removals.Any(entry =>
                    ReferenceEquals(entry.Element, a) &&
                    ReferenceEquals(entry.Native, a.Context!.Native)),
                    "Container rollback supplies sibling identities");

                Check(a.CleanupCount == 1 && b.CleanupCount == 1,
                    "Insertion rollback cleans up both lifetimes exactly once");

                Check(root.Children.SequenceEqual(new FlowElement[] { a, b }) &&
                      ReferenceEquals(a.Parent, root) &&
                      ReferenceEquals(b.Parent, root),
                    "Insertion rollback preserves logical ownership");
            });

            root.FailInsertion = null;

            Mounted(root, mount =>
            {
                Check(((Border)mount).Child is StackPanel,
                    "Container recovers after host insertion failure");

                Check(root.Host.Primary.Children.Count == 1 &&
                      root.Host.Secondary.Children.Count == 1,
                    "Recovery reconstructs both native destinations");

                Check(root.Host.Entries.Select(entry => entry.Element)
                    .SequenceEqual(root.Children),
                    "Recovery restores combined sequence");
            });

            Check(a.CleanupCount == 2 && b.CleanupCount == 2,
                "Recovered representations cleaned up independently");
        });
    }

    private static void TestStructuralReconciliation()
    {
        Group("Structural mutation interception", () =>
        {
            var root = new ReconciliationProbe
            {
                Intercept = true,
                RejectDirect = true
            };

            var a = new Probe("A");
            var b = new Probe("B");
            var c = new Probe("C");

            root.Add(a);
            root.Children.Insert(0, b);

            Check(root.Handled == 2,
                "Insertion routes through custom handlers");

            Check(root.Structure.SequenceEqual(
                new FlowElement[] { b, a }),
                "Insertion synchronizes custom structure");

            root.Children[0] = c;

            Check(root.Handled == 3 &&
                  b.Parent == null &&
                  ReferenceEquals(c.Parent, root),
                "Replacement reconciles ownership");

            root.Children.Move(1, 0);

            Check(root.Handled == 4 &&
                  root.Structure.SequenceEqual(
                      new FlowElement[] { a, c }),
                "Movement synchronizes custom structure");

            root["Named"] = b;

            Check(root.Handled == 5 &&
                  ReferenceEquals(root["Named"], b) &&
                  b.Name == "Named",
                "Named insertion reconciles name and ownership");

            var replacement = new Probe("Replacement");

            root["Named"] = replacement;

            Check(root.Handled == 6 &&
                  b.Parent == null &&
                  ReferenceEquals(root["Named"], replacement),
                "Named replacement preserves named position");

            root.Remove(a);

            Check(root.Handled == 7 &&
                  a.Parent == null,
                "Removal routes through custom handler");

            root.Clear();

            Check(root.Handled == 8 &&
                  root.Children.Count == 0 &&
                  root.Structure.Length == 0,
                "Clear reconciles custom structure");

            Check(c.Parent == null &&
                  replacement.Parent == null,
                "Clear releases all ownership");

            Check(root.Applied == 8 &&
                  root.Committed == 8 &&
                  root.RolledBack == 0,
                "Successful intercepted operations commit once");
        });

        Group("Structural mutation fallback", () =>
        {
            var root = new ReconciliationProbe();
            var a = new Probe();
            var b = new Probe();

            root.Add(a);

            Check(root.Handled == 0 &&
                  ReferenceEquals(a.Parent, root),
                "Unhandled insertion uses ordinary composition");

            root.RejectDirect = true;

            Check(Throws<InvalidOperationException>(() =>
                root.Add(b)),
                "Fallback insertion respects direct mutation restriction");

            Check(Throws<InvalidOperationException>(() =>
                root.Children[0] = b),
                "Fallback replacement respects direct mutation restriction");

            Check(Throws<InvalidOperationException>(() =>
                root.Children.RemoveAt(0)),
                "Fallback removal respects direct mutation restriction");

            Check(Throws<InvalidOperationException>(() =>
                root.Children.Move(0, 0)),
                "Fallback movement respects direct mutation restriction");

            Check(Throws<InvalidOperationException>(() =>
                root.Clear()),
                "Fallback clear respects direct mutation restriction");

            Check(Throws<InvalidOperationException>(() =>
                root["Named"] = b),
                "Fallback named assignment respects restriction");

            Check(root.Children.Count == 1 &&
                  ReferenceEquals(a.Parent, root) &&
                  b.Parent == null,
                "Rejected fallback operations preserve ownership");

            root.Intercept = true;

            Check(Throws<ArgumentOutOfRangeException>(() =>
                root.Children.Insert(2, b)),
                "Invalid insertion index rejected before interception");

            Check(Throws<ArgumentOutOfRangeException>(() =>
                root.Children[1] = b),
                "Invalid replacement index rejected before interception");

            Check(Throws<ArgumentOutOfRangeException>(() =>
                root.Children.RemoveAt(1)),
                "Invalid removal index rejected before interception");

            Check(Throws<ArgumentOutOfRangeException>(() =>
                root.Children.Move(0, 1)),
                "Invalid movement destination rejected before interception");

            Check(root.Handled == 0 && root.Applied == 0,
                "Invalid operations never apply custom structure");
        });

        Group("Reconciliation validation", () =>
        {
            var root = new ReconciliationProbe();
            var foreign = new ReconciliationProbe();

            var a = new Probe(name: "A");
            var b = new Probe(name: "B");
            var duplicate = new Probe(name: "A");
            var owned = new Probe();

            foreign.Add(owned);
            root.Reconcile(new FlowElement[] { a, b });

            Check(Throws<InvalidOperationException>(() =>
                root.Reconcile(new FlowElement[] { a, a })),
                "Duplicate references rejected");

            Check(Throws<InvalidOperationException>(() =>
                root.Reconcile(new FlowElement[] { a, duplicate })),
                "Duplicate names rejected");

            Check(Throws<InvalidOperationException>(() =>
                root.Reconcile(new FlowElement[] { a, owned })),
                "Foreign ownership rejected");

            Check(Throws<InvalidOperationException>(() =>
                root.Reconcile(new FlowElement[] { root })),
                "Circular ownership rejected");

            Check(Throws<ArgumentNullException>(() =>
                root.Reconcile(new FlowElement[] { null! })),
                "Null member rejected");

            Check(Throws<InvalidOperationException>(() =>
                root.Reconcile(
                    new FlowElement[] { a, b }, duplicate, "C")),
                "Named element must belong to resulting structure");

            Check(Throws<InvalidOperationException>(() =>
                root.Reconcile(
                    new FlowElement[] { a, b }, b, "A")),
                "Proposed name participates in validation");

            root.RejectedChild = duplicate;

            Check(Throws<InvalidOperationException>(() =>
                root.Reconcile(new FlowElement[] { duplicate })),
                "Component-specific validation remains enforced");

            Check(root.Applied == 1 &&
                  root.Committed == 1 &&
                  root.RolledBack == 0,
                "Validation failures never enter application");

            Check(root.Children.SequenceEqual(
                      new FlowElement[] { a, b }) &&
                  root.Structure.SequenceEqual(root.Children),
                "Validation failures preserve both structures");

            Check(ReferenceEquals(owned.Parent, foreign) &&
                  duplicate.Parent == null &&
                  a.Name == "A" && b.Name == "B",
                "Validation failures preserve names and ownership");
        });

        Group("Reconciliation application rollback", () =>
        {
            var root = new ReconciliationProbe();
            var a = new Probe(name: "A");
            var b = new Probe(name: "B");
            var c = new Probe(name: "C");

            root.Reconcile(new FlowElement[] { a, b });

            int notifications = 0;
            root.Children.CollectionChanged += (_, _) => notifications++;

            root.DuringApply = () =>
                throw new InvalidOperationException("Application");

            Check(Throws<InvalidOperationException>(() =>
                root.Reconcile(
                    new FlowElement[] { b, c }, c, "Changed")),
                "Application failure propagated");

            Check(root.Children.SequenceEqual(
                      new FlowElement[] { a, b }) &&
                  root.Structure.SequenceEqual(root.Children),
                "Application failure restores both structures");

            Check(ReferenceEquals(a.Parent, root) &&
                  ReferenceEquals(b.Parent, root) &&
                  c.Parent == null,
                "Application failure restores ownership");

            Check(c.Name == "C",
                "Application failure restores original name");

            Check(notifications == 0 &&
                  root.RolledBack == 1 &&
                  root.Committed == 1,
                "Application rollback does not publish");

            root.DuringRollback = () =>
                throw new InvalidOperationException("Rollback");

            int errors = 0;

            try
            {
                root.Reconcile(new FlowElement[] { c });
            }
            catch (AggregateException ex)
            {
                errors = ex.Flatten().InnerExceptions.Count;
            }

            Check(errors == 2,
                "Application and rollback failures aggregated");

            Check(root.Children.SequenceEqual(
                      new FlowElement[] { a, b }),
                "Logical restoration survives rollback callback failure");

            root.DuringApply = null;
            root.DuringRollback = null;

            root.Reconcile(new FlowElement[] { c });

            Check(root.Children.Count == 1 &&
                  ReferenceEquals(c.Parent, root) &&
                  notifications == 1,
                "Reconciliation recovers after rollback failure");
        });

        Group("Reconciliation callback isolation", () =>
        {
            var root = new ReconciliationProbe();
            var foreign = new ReconciliationProbe();

            var a = new Probe();
            var b = new Probe();
            var c = new Probe();

            root.Reconcile(new FlowElement[] { a });

            root.DuringApply = () =>
            {
                Check(Throws<InvalidOperationException>(() =>
                    root.Add(c)),
                    "Application rejects same-collection mutation");

                Check(Throws<InvalidOperationException>(() =>
                    foreign.Add(c)),
                    "Application rejects foreign collection mutation");

                Check(Throws<InvalidOperationException>(() =>
                    foreign.Reconcile(new FlowElement[] { c })),
                    "Application rejects nested reconciliation");

                Check(Throws<InvalidOperationException>(() =>
                    a.Name = "Changed"),
                    "Application rejects logical renaming");

                Check(Throws<InvalidOperationException>(() =>
                    foreign.Constraint = (_, _, _) => true),
                    "Application rejects constraint changes");

                a.Text.Value = "Updated";

                Check(a.Text.Value == "Updated",
                    "Application permits ordinary reactive state changes");

                throw new InvalidOperationException("Application");
            };

            root.DuringRollback = () =>
            {
                Check(Throws<InvalidOperationException>(() =>
                    foreign.Add(c)),
                    "Rollback rejects foreign collection mutation");
            };

            Check(Throws<InvalidOperationException>(() =>
                root.Reconcile(new FlowElement[] { a, b })),
                "Isolated application failure propagated");

            Check(foreign.Children.Count == 0 &&
                  root.Children.Count == 1 &&
                  b.Parent == null && c.Parent == null,
                "Isolation prevents unrelated structural changes");

            root.DuringApply = null;
            root.DuringRollback = null;

            root.DuringCommit = () =>
            {
                Check(Throws<InvalidOperationException>(() =>
                    root.Clear()),
                    "Publication rejects participating collection mutation");

                foreign.Add(c);

                Check(ReferenceEquals(c.Parent, foreign),
                    "Detached publication permits foreign composition");
            };

            root.Reconcile(new FlowElement[] { a, b });

            Check(root.Children.Count == 2 &&
                  ReferenceEquals(b.Parent, root),
                "Isolation released after application");
        });

        Group("Reconciliation publication failures", () =>
        {
            var root = new ReconciliationProbe();
            var a = new Probe();

            int survivingNotifications = 0;

            root.Children.CollectionChanged += (_, _) =>
                throw new InvalidOperationException("Collection");

            root.Children.CollectionChanged += (_, _) =>
                survivingNotifications++;

            root.DuringCommit = () =>
                throw new InvalidOperationException("Commit");

            int errors = 0;

            try
            {
                root.Reconcile(new FlowElement[] { a });
            }
            catch (AggregateException ex)
            {
                errors = ex.Flatten().InnerExceptions.Count;
            }

            Check(errors == 2,
                "Collection and commit failures aggregated");

            Check(survivingNotifications == 1,
                "Publication continues after observer failure");

            Check(root.Committed == 1 &&
                  root.RolledBack == 0,
                "Publication failure does not initiate rollback");

            Check(root.Children.Count == 1 &&
                  ReferenceEquals(a.Parent, root) &&
                  root.Structure.SequenceEqual(root.Children),
                "Publication failure preserves committed structure");
        });

        Group("Mounted reconciliation rollback", () =>
        {
            var root = new ReconciliationProbe();
            var a = new Probe("A");
            var b = new Probe("B");

            bool fail = false;

            b.When(() =>
            {
                if (fail)
                    throw new InvalidOperationException("Evaluation");

                return true;
            });

            root.Reconcile(new FlowElement[] { a });

            Mounted(root, mount =>
            {
                var panel = Native<StackPanel>(mount);
                var previous = panel.Children[0];

                fail = true;

                Check(Throws<InvalidOperationException>(() =>
                    root.Reconcile(new FlowElement[] { b })),
                    "Conditional evaluation failure propagated");

                Check(root.Children.Count == 1 &&
                      ReferenceEquals(root.Children[0], a) &&
                      ReferenceEquals(a.Parent, root) &&
                      b.Parent == null,
                    "Evaluation failure restores logical ownership");

                Check(root.Structure.SequenceEqual(root.Children) &&
                      root.RolledBack == 1,
                    "Evaluation failure restores custom structure");

                Check(panel.Children.Count == 1 &&
                      ReferenceEquals(panel.Children[0], previous) &&
                      a.CleanupCount == 0,
                    "Evaluation failure preserves native representation");

                fail = false;

                root.Reconcile(new FlowElement[] { b });

                Check(panel.Children.Count == 1 &&
                      ReferenceEquals(panel.Children[0], b.Context!.Native) &&
                      a.CleanupCount == 1,
                    "Mounted reconciliation recovers after evaluation failure");
            });
        });

        Group("Retained native reconciliation", () =>
        {
            var root = new ReconciliationProbe();

            var a = new Probe("A");
            var b = new Probe("B");
            var c = new Probe("C");
            var d = new Probe("D");
            var e = new Probe("E");

            bool visible = false;
            d.When(() => visible);

            root.Reconcile(new FlowElement[] { a, b, c, d });

            Mounted(root, mount =>
            {
                var panel = Native<StackPanel>(mount);

                var aNative = a.Context!.Native;
                var cNative = c.Context!.Native;
                var aContext = a.Context;

                root.Reconcile(new FlowElement[] { d, c, e, a });

                Check(panel.Children.Count == 3 &&
                      ReferenceEquals(panel.Children[0], cNative) &&
                      ReferenceEquals(panel.Children[1], e.Context!.Native) &&
                      ReferenceEquals(panel.Children[2], aNative),
                    "Reset reconciles retained and new native order");

                Check(a.CleanupCount == 0 &&
                      c.CleanupCount == 0 &&
                      ReferenceEquals(a.Context, aContext),
                    "Reset preserves retained component lifetimes");

                Check(b.CleanupCount == 1 && b.Parent == null,
                    "Reset releases removed representation and ownership");

                a.Text.Value = "Updated";

                Check(Equals(aNative.Content, "Updated"),
                    "Retained native binding remains active");

                visible = true;
                root.InvalidateConditions();

                Check(panel.Children.Count == 4 &&
                      ReferenceEquals(panel.Children[0], d.Context!.Native),
                    "Retained ineligible member preserves eligibility subscription");

                root.Reconcile(new FlowElement[] { a, e, d, c });

                Check(panel.Children.Count == 4 &&
                      ReferenceEquals(panel.Children[0], aNative) &&
                      ReferenceEquals(panel.Children[3], cNative),
                    "Repeated reconciliation preserves native identity");

                root.Reconcile(Array.Empty<FlowElement>());

                Check(panel.Children.Count == 0,
                    "Empty reconciliation removes all representations");

                Check(a.CleanupCount == 1 &&
                      b.CleanupCount == 1 &&
                      c.CleanupCount == 1 &&
                      d.CleanupCount == 1 &&
                      e.CleanupCount == 1,
                    "All representation lifetimes cleaned up exactly once");
            });
        });

        Group("Native reconciliation movement failures", () =>
        {
            foreach (var scenario in new[]
            {
            "Insertion",
            "Restoration",
            "Removal"
        })
            {
                var root = new RoutingProbe();

                var a = new Probe("A");
                var b = new Probe("B");
                var c = new Probe("C");

                root.Add(a);
                root.Add(b);
                root.Add(c);

                Mounted(root, _ =>
                {
                    var previous = c.Context!.Native;

                    root.FaultTarget = c;

                    root.RemainingInsertionFailures = scenario switch
                    {
                        "Insertion" => 1,
                        "Restoration" => 2,
                        _ => 0
                    };

                    root.RemainingRemovalFailures =
                        scenario == "Removal" ? 1 : 0;

                    Check(Throws<AggregateException>(() =>
                        root.Reconcile(c, a, b)),
                        $"{scenario}: native failure reported");

                    Check(root.Children.SequenceEqual(
                              new FlowElement[] { c, a, b }) &&
                          ReferenceEquals(c.Parent, root),
                        $"{scenario}: logical composition remains committed");

                    if (scenario == "Insertion")
                    {
                        Check(ReferenceEquals(previous, c.Context!.Native) &&
                              c.CleanupCount == 0,
                            "Successful restoration preserves representation");
                    }
                    else
                    {
                        Check(!ReferenceEquals(previous, c.Context!.Native) &&
                              c.CleanupCount == 1,
                            $"{scenario}: compromised representation reconstructed");
                    }

                    Check(a.CleanupCount == 0 &&
                          b.CleanupCount == 0,
                        $"{scenario}: unaffected lifetimes preserved");

                    root.FaultTarget = null;
                    root.Reconcile(c, a, b);

                    Check(root.Host.Entries
                              .Select(entry => entry.Element)
                              .SequenceEqual(root.Children),
                        $"{scenario}: subsequent reconciliation restores order");

                    Check(root.Host.Entries.Count == 3,
                        $"{scenario}: recovery produces no duplicate representations");
                });
            }
        });
    }

    // Conditional eligibility

    private static void TestEligibility()
    {
        Group("Conditional eligibility", () =>
        {
            bool visible = false;

            var conditional = new Probe("Conditional")
                .When(() => visible);

            var root = new ProbeContainer()
                .With(new Probe("Before"))
                .With(conditional)
                .With(new Probe("After"));

            Mounted(root, mount =>
            {
                var panel = (StackPanel)
                    Native<ContentControl>(mount).Content;

                Check(panel.Children.Count == 2,
                    "Ineligible child initially omitted");

                visible = true;
                root.InvalidateConditions();

                Check(panel.Children.Count == 3,
                    "Eligible child inserted");

                Check(Equals(
                    ((Button)panel.Children[1]).Content,
                    "Conditional"),
                    "Eligible child inserted at correct index");

                var previous = panel.Children[1];

                visible = false;
                root.InvalidateConditions();

                Check(panel.Children.Count == 2,
                    "Ineligible child removed");

                Check(conditional.CleanupCount == 1,
                    "Eligibility removal cleans up lifetime");

                visible = true;
                root.InvalidateConditions();

                Check(panel.Children.Count == 3,
                    "Child can become eligible again");

                Check(!ReferenceEquals(previous, panel.Children[1]),
                    "Eligibility remount creates fresh representation");
            });

            Check(conditional.CleanupCount == 2,
                "Eligibility remount cleaned up on unmount");
        });
    }

    // Lifecycle ownership

    private static void TestCleanup()
    {
        Group("Lifecycle cleanup", () =>
        {
            var first = new Probe();
            var second = new Probe();

            var inner = new ProbeContainer()
                .With(first);

            var outer = new ProbeContainer()
                .With(inner)
                .With(second);

            var mount = WinUIRenderer.Mount(outer);

            WinUIRenderer.Unmount(mount);

            Check(first.CleanupCount == 1,
                "Nested child cleaned up");

            Check(second.CleanupCount == 1,
                "Sibling cleaned up");

            Check(inner.CleanupCount == 1,
                "Nested container cleaned up");

            Check(outer.CleanupCount == 1,
                "Root container cleaned up");

            WinUIRenderer.Unmount(mount);

            Check(first.CleanupCount == 1 &&
                  second.CleanupCount == 1 &&
                  inner.CleanupCount == 1 &&
                  outer.CleanupCount == 1,
                "Repeated unmount is idempotent");

            var failing = new Probe
            {
                CleanupAction = () =>
                    throw new InvalidOperationException("Cleanup test")
            };

            var survivor = new Probe();

            var root = new ProbeContainer()
                .With(failing)
                .With(survivor);

            mount = WinUIRenderer.Mount(root);

            Check(Throws<AggregateException>(() =>
                WinUIRenderer.Unmount(mount)),
                "Cleanup failure reported");

            Check(failing.CleanupCount == 1,
                "Failing cleanup executed");

            Check(survivor.CleanupCount == 1,
                "Sibling cleanup survives failure");

            Check(root.CleanupCount == 1,
                "Container cleanup survives child failure");

            Check(!root.IsMounted,
                "Root mount released despite cleanup failure");

            Check(Throws<ObjectDisposedException>(() =>
                failing.Context!.OnCleanup(() => { })),
                "Context invalidated despite cleanup failure");

            failing.CleanupAction = null;

            Mounted(root, _ =>
            {
                Check(root.IsMounted,
                    "Remount succeeds after cleanup failure");
            });
        });
    }

    private static void TestNativeUnmount()
    {
        Group("Native unmount detachment", () =>
        {
            var first = new Probe("First");
            var second = new Probe("Second");
            var inner = new ProbeContainer().With(first);
            var outer = new ProbeContainer().With(inner).With(second);

            var mount = WinUIRenderer.Mount(outer);
            var native = Native<ContentControl>(mount);
            var panel = (StackPanel)native.Content;
            var nested = (ContentControl)panel.Children[0];
            var nestedPanel = (StackPanel)nested.Content;
            var original = nestedPanel.Children[0];
            var infrastructure = new TextBlock { Text = "Native infrastructure" };
            panel.Children.Add(infrastructure);

            try
            {
                Check(panel.Children.Count == 3 && nestedPanel.Children.Count == 1,
                    "Native hierarchy populated before unmount");
            }
            finally
            {
                WinUIRenderer.Unmount(mount);
            }

            Check(panel.Children.Count == 1 &&
                  ReferenceEquals(panel.Children[0], infrastructure),
                "Unmount removes only renderer-managed children");
            Check(nestedPanel.Children.Count == 0,
                "Unmount detaches nested native children");
            Check(ReferenceEquals(native.Content, panel) &&
                  ReferenceEquals(nested.Content, nestedPanel),
                "Unmount preserves native host infrastructure");
            Check(outer.Children.Count == 2 && inner.Children.Count == 1 &&
                  ReferenceEquals(outer.Children[0], inner) &&
                  ReferenceEquals(outer.Children[1], second) &&
                  ReferenceEquals(inner.Children[0], first),
                "Unmount preserves logical composition and order");
            Check(ReferenceEquals(inner.Parent, outer) &&
                  ReferenceEquals(first.Parent, inner) &&
                  ReferenceEquals(second.Parent, outer),
                "Unmount preserves logical ownership");

            Mounted(outer, remount =>
            {
                var fresh = (StackPanel)Native<ContentControl>(remount).Content;
                Check(fresh.Children.Count == 2 &&
                      fresh.Children[0] is ContentControl && fresh.Children[1] is Button,
                    "Remount reconstructs native hierarchy in order");
                var freshNested = (StackPanel)((ContentControl)fresh.Children[0]).Content;
                Check(freshNested.Children.Count == 1 &&
                      !ReferenceEquals(freshNested.Children[0], original),
                    "Remount creates fresh nested representation");
                Check(panel.Children.Count == 1 && nestedPanel.Children.Count == 0,
                    "Remount leaves old native hosts detached");
            });
        });

        Group("Native detachment after cleanup failure", () =>
        {
            var failing = new Probe
            {
                CleanupAction = () => throw new InvalidOperationException("Cleanup test")
            };
            var survivor = new Probe();
            var root = new ProbeContainer().With(failing).With(survivor);
            var mount = WinUIRenderer.Mount(root);
            var panel = (StackPanel)Native<ContentControl>(mount).Content;

            Check(panel.Children.Count == 2,
                "Both native children present before failing cleanup");
            Check(Throws<AggregateException>(() => WinUIRenderer.Unmount(mount)),
                "Native detachment preserves cleanup error reporting");
            Check(panel.Children.Count == 0,
                "Failing child and sibling detached despite cleanup exception");
            Check(failing.CleanupCount == 1 && survivor.CleanupCount == 1,
                "Both child cleanup callbacks executed");
            Check(root.Children.Count == 2 &&
                  ReferenceEquals(failing.Parent, root) &&
                  ReferenceEquals(survivor.Parent, root),
                "Cleanup failure preserves logical ownership");

            failing.CleanupAction = null;
            Mounted(root, remount =>
            {
                Check(((StackPanel)Native<ContentControl>(remount).Content).Children.Count == 2,
                    "Remount restores both children after cleanup failure");
            });
        });
    }

    // Transaction rollback

    private static void TestRollback()
    {
        Group("Rendering rollback", () =>
        {
            foreach (var stage in new[]
            {
                "Create",
                "Configure",
                "Connect"
            })
            {
                var probe = new Probe
                {
                    FailAt = stage
                };

                Mounted(probe, mount =>
                {
                    Check(((Border)mount).Child is InfoBar,
                        $"{stage} failure produces error representation");

                    Check(probe.CleanupCount ==
                        (stage == "Create" ? 0 : 1),
                        $"{stage} failure rolls back registered resources");
                });

                probe.FailAt = null;

                Mounted(probe, mount =>
                {
                    Check(((Border)mount).Child is Button,
                        $"Remount succeeds after {stage} failure");
                });
            }

            var scopeFailure = new Probe();

            scopeFailure.TemplateScope((Button _) =>
                throw new InvalidOperationException("Scope"));

            Mounted(scopeFailure, mount =>
            {
                Check(((Border)mount).Child is InfoBar,
                    "Scope failure produces error representation");

                Check(scopeFailure.CleanupCount == 1,
                    "Scope failure cleans up component");
            });

            var nativeFailure = new Probe();

            nativeFailure.Native(_ =>
                throw new InvalidOperationException("Native"));

            Mounted(nativeFailure, mount =>
            {
                Check(((Border)mount).Child is InfoBar,
                    "Native failure produces error representation");

                Check(nativeFailure.CleanupCount == 1,
                    "Native failure cleans up component");
            });

            foreach (var stage in new[]
            {
                "Create",
                "CreateChildHost",
                "Configure",
                "Connect"
            })
            {
                var child = new Probe();

                var root = new ProbeContainer
                {
                    FailAt = stage
                };

                root.Add(child);

                Mounted(root, mount =>
                {
                    Check(((Border)mount).Child is InfoBar,
                        $"Container {stage} failure reported");

                    bool childrenRendered =
                        stage == "Configure" || stage == "Connect";

                    Check(child.CleanupCount ==
                        (childrenRendered ? 1 : 0),
                        $"Container {stage} rollback handles children");
                });

                root.FailAt = null;

                Mounted(root, mount =>
                {
                    Check(((Border)mount).Child is ContentControl,
                        $"Container remount after {stage} failure");
                });
            }

            var failing = new Probe
            {
                FailAt = "Connect",
                CleanupAction = () =>
                    throw new InvalidOperationException("Cleanup")
            };

            var sibling = new Probe();

            var parent = new ProbeContainer()
                .With(failing)
                .With(sibling);

            Mounted(parent, mount =>
            {
                var panel = (StackPanel)
                    Native<ContentControl>(mount).Content;

                Check(panel.Children[0] is InfoBar,
                    "Render and cleanup failure produces error");

                Check(panel.Children[1] is Button,
                    "Sibling renders despite rollback failure");

                Check(failing.CleanupCount == 1,
                    "Rollback executes failing cleanup once");
            });

            Check(sibling.CleanupCount == 1,
                "Sibling lifetime remains valid after rollback");
        });
    }

    // Thread affinity

    private static void TestThreadAffinity()
    {
        Group("Thread affinity", () =>
        {
            var probe = new Probe();

            Mounted(probe, _ =>
            {
                bool rejected = Task.Run(() =>
                    Throws<InvalidOperationException>(() =>
                        probe.Text.Value = "Wrong thread"))
                    .GetAwaiter().GetResult();

                Check(rejected,
                    "Mounted property rejects cross-thread write");

                rejected = Task.Run(() =>
                    Throws<InvalidOperationException>(() =>
                        probe.Context!.OnCleanup(() => { })))
                    .GetAwaiter().GetResult();

                Check(rejected,
                    "Context rejects cross-thread registration");
            });

            Task.Run(() => probe.Text.Value = "Released")
                .GetAwaiter().GetResult();

            Check(probe.Text.Value == "Released",
                "Affinity released after unmount");

            var failed = new Probe
            {
                FailAt = "Connect"
            };

            Mounted(failed, _ => { });

            Task.Run(() => failed.Text.Value = "Released")
                .GetAwaiter().GetResult();

            Check(failed.Text.Value == "Released",
                "Affinity released after failed rendering");
        });
    }
}