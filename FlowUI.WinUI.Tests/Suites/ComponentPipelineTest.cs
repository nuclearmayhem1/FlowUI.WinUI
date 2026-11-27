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
            TestProperties();
            TestPropertyInfrastructure();
            TestReactivity();
            TestEvents();
            TestChildren();
            TestEligibility();
            TestCleanup();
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

            Check(ReferenceEquals(container, container.Add(probe)),
                "Add preserves container identity");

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
                .Add(new Probe());

            Mounted(container, _ =>
            {
                Check(container.ChildrenReady,
                    "Children synchronized before Configure");
            });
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
                .Add(a)
                .Add(b);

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

    // Conditional eligibility

    private static void TestEligibility()
    {
        Group("Conditional eligibility", () =>
        {
            bool visible = false;

            var conditional = new Probe("Conditional")
                .When(() => visible);

            var root = new ProbeContainer()
                .Add(new Probe("Before"))
                .Add(conditional)
                .Add(new Probe("After"));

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
                .Add(first);

            var outer = new ProbeContainer()
                .Add(inner)
                .Add(second);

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
                .Add(failing)
                .Add(survivor);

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
                .Add(failing)
                .Add(sibling);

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