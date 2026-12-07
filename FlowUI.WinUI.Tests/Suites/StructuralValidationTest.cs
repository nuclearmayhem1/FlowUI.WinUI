using FlowUI.WinUI.Core;
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Rendering;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Diagnostics;
using System.Linq;

using FlowElement = FlowUI.WinUI.Core.UIElement;

namespace FlowUI.WinUI.Tests;

public static class StructuralValidationTest
{
    private static TestResult _result = null!;
    private static TestSection _section = null!;

    public static TestResult Run()
    {
        var stopwatch = Stopwatch.StartNew();

        _result = new TestResult("Structural Validation");

        TestDefaultBehavior();
        TestAnonymousComposition();
        TestFluentComposition();
        TestCollectionInitializer();
        TestIndexedComposition();
        TestDynamicComposition();
        TestDirectCollection();
        TestReplacement();
        TestCapacity();
        TestRemoval();
        TestMountedValidation();
        TestConditionalValidation();
        TestTransfer();
        TestMountedTransfer();

        _result.Duration = stopwatch.Elapsed;

        Debug.WriteLine(
            $"Structural Validation: {_result.Passed}/{_result.Total}");

        return _result;
    }

    // Test infrastructure

    private static void Check(bool condition, string description)
    {
        _section.Assertions.Add(
            new TestAssertion(description, condition));

        Debug.WriteLine(
            $"[{(condition ? "PASS" : "FAIL")}] {description}");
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

    // Test components

    private sealed class RestrictedContainer
        : ContainerComponent<RestrictedContainer, StackPanel>
    {
        public int Capacity { get; set; } = int.MaxValue;

        public RestrictedContainer(string? name = null)
            : base(name)
        { }

        protected override StackPanel Create() => new();

        protected override IChildHost CreateChildHost(
            StackPanel native)
            => ChildHost.Panel(native);

        protected internal override void ValidateChild(
            FlowElement child,
            FlowElement? replacing = null)
        {
            if (child is not UIText)
                throw new InvalidOperationException(
                    "Only UIText children are supported.");

            int count = Children.Count;

            if (replacing != null)
                count--;

            if (count >= Capacity)
                throw new InvalidOperationException(
                    "Container capacity exceeded.");
        }
    }

    // Default behavior

    private static void TestDefaultBehavior()
    {
        Group("Default container behavior", () =>
        {
            var root = new UIStack();

            var text = new UIText("Text");
            var button = new UIButton("Button");
            var stack = new UIStack();

            root.Add(text);
            root.Add(button);
            root.Add(stack);

            Check(root.Children.Count == 3,
                "Ordinary containers remain unrestricted");

            Check(ReferenceEquals(text.Parent, root),
                "Ordinary text ownership preserved");

            Check(ReferenceEquals(button.Parent, root),
                "Ordinary button ownership preserved");

            Check(ReferenceEquals(stack.Parent, root),
                "Ordinary container ownership preserved");
        });
    }

    // Anonymous composition

    private static void TestAnonymousComposition()
    {
        Group("Anonymous composition", () =>
        {
            var root = new RestrictedContainer();

            var accepted = new UIText("Accepted");
            var rejected = new UIStack();

            root.Add(accepted);

            Check(root.Children.Contains(accepted),
                "Accepted child inserted");

            Check(ReferenceEquals(accepted.Parent, root),
                "Accepted child receives ownership");

            Check(Throws<InvalidOperationException>(() =>
                root.Add(rejected)),
                "Unsupported child rejected");

            Check(rejected.Parent == null,
                "Rejected child remains unowned");

            Check(root.Children.Count == 1,
                "Rejected insertion preserves collection");
        });
    }

    // Fluent composition

    private static void TestFluentComposition()
    {
        Group("Fluent composition", () =>
        {
            var root = new RestrictedContainer();

            var first = new UIText("First");
            var second = new UIText("Second");
            var rejected = new UIStack();

            var result = root
                .With(first)
                .With(second);

            Check(ReferenceEquals(result, root),
                "Fluent composition preserves identity");

            Check(root.Children.SequenceEqual(
                new FlowElement[] { first, second }),
                "Fluent composition preserves ordering");

            Check(Throws<InvalidOperationException>(() =>
                root.Add(rejected)),
                "Fluent composition rejects unsupported child");

            Check(root.Children.Count == 2,
                "Rejected fluent insertion preserves collection");

            Check(rejected.Parent == null,
                "Rejected fluent child remains unowned");
        });
    }

    // Collection initializer

    private static void TestCollectionInitializer()
    {
        Group("Collection initializer", () =>
        {
            var first = new UIText("First");
            var second = new UIText("Second");

            var root = new RestrictedContainer
            {
                first,
                second
            };

            Check(root.Children.Count == 2,
                "Collection initializer accepts supported children");

            Check(root.Children.SequenceEqual(
                new FlowElement[] { first, second }),
                "Collection initializer preserves ordering");

            var rejected = new UIStack();

            Check(Throws<InvalidOperationException>(() =>
            {
                _ = new RestrictedContainer
                {
                    rejected
                };
            }), "Collection initializer rejects unsupported child");

            Check(rejected.Parent == null,
                "Rejected initializer child remains unowned");
        });
    }

    // Indexed composition

    private static void TestIndexedComposition()
    {
        Group("Indexed composition", () =>
        {
            var root = new RestrictedContainer();

            var accepted = new UIText("Accepted");
            var rejected = new UIStack { Name = "Original" };

            root["Accepted"] = accepted;

            Check(ReferenceEquals(root["Accepted"], accepted),
                "Indexed assignment accepts supported child");

            Check(accepted.Name == "Accepted",
                "Indexed assignment establishes logical name");

            Check(ReferenceEquals(accepted.Parent, root),
                "Indexed assignment establishes ownership");

            Check(Throws<InvalidOperationException>(() =>
                root["Rejected"] = rejected),
                "Indexed assignment rejects unsupported child");

            Check(root["Rejected"] == null,
                "Rejected indexed assignment creates no slot");

            Check(rejected.Name == "Original",
                "Rejected indexed assignment preserves original name");

            Check(rejected.Parent == null,
                "Rejected indexed child remains unowned");
        });
    }

    // Dynamic composition

    private static void TestDynamicComposition()
    {
        Group("Dynamic composition", () =>
        {
            var root = new RestrictedContainer();

            dynamic composition = root;

            var accepted = new UIText("Accepted");
            var rejected = new UIStack{ Name = "Original" };

            composition.Accepted = accepted;

            Check(ReferenceEquals(root["Accepted"], accepted),
                "Dynamic assignment accepts supported child");

            Check(accepted.Name == "Accepted",
                "Dynamic assignment establishes logical name");

            Check(Throws<InvalidOperationException>(() =>
            {
                composition.Rejected = rejected;
            }), "Dynamic assignment rejects unsupported child");

            Check(root["Rejected"] == null,
                "Rejected dynamic assignment creates no slot");

            Check(rejected.Name == "Original",
                "Rejected dynamic assignment preserves original name");

            Check(rejected.Parent == null,
                "Rejected dynamic child remains unowned");
        });
    }

    // Direct collection access

    private static void TestDirectCollection()
    {
        Group("Direct collection access", () =>
        {
            var root = new RestrictedContainer();

            var accepted = new UIText("Accepted");
            var rejected = new UIStack();

            root.Children.Add(accepted);

            Check(root.Children.Contains(accepted),
                "Direct collection accepts supported child");

            Check(Throws<InvalidOperationException>(() =>
                root.Children.Add(rejected)),
                "Direct collection Add rejects unsupported child");

            Check(Throws<InvalidOperationException>(() =>
                root.Children.Insert(0, rejected)),
                "Direct collection Insert rejects unsupported child");

            UIContainer container = root;

            Check(Throws<InvalidOperationException>(() =>
                container.Add(rejected)),
                "Base container reference preserves restrictions");

            Check(root.Children.Count == 1,
                "Rejected direct mutations preserve collection");

            Check(rejected.Parent == null,
                "Rejected direct mutations preserve ownership");
        });
    }

    // Replacement

    private static void TestReplacement()
    {
        Group("Replacement validation", () =>
        {
            var root = new RestrictedContainer();

            var first = new UIText("First");
            var second = new UIText("Second");

            root["First"] = first;
            root["Second"] = second;

            var rejected = new UIStack { Name = "Original" };

            int notifications = 0;

            root.Children.CollectionChanged += (_, _) =>
                notifications++;

            Check(Throws<InvalidOperationException>(() =>
                root.Children[0] = rejected),
                "Positional replacement rejects unsupported child");

            Check(Throws<InvalidOperationException>(() =>
                root["First"] = rejected),
                "Named replacement rejects unsupported child");

            dynamic composition = root;

            Check(Throws<InvalidOperationException>(() =>
            {
                composition.First = rejected;
            }), "Dynamic replacement rejects unsupported child");

            Check(root.Children.SequenceEqual(
                new FlowElement[] { first, second }),
                "Rejected replacements preserve ordering");

            Check(ReferenceEquals(first.Parent, root),
                "Rejected replacement preserves existing ownership");

            Check(rejected.Parent == null,
                "Rejected replacement preserves incoming ownership");

            Check(rejected.Name == "Original",
                "Rejected replacement preserves incoming name");

            Check(notifications == 0,
                "Rejected replacements publish no notifications");

            var replacement = new UIText("Replacement");

            root["First"] = replacement;

            Check(ReferenceEquals(root.Children[0], replacement),
                "Accepted replacement preserves slot position");

            Check(ReferenceEquals(root.Children[1], second),
                "Accepted replacement preserves sibling position");

            Check(first.Parent == null,
                "Accepted replacement releases previous ownership");

            Check(ReferenceEquals(replacement.Parent, root),
                "Accepted replacement establishes ownership");

            Check(replacement.Name == "First",
                "Accepted replacement inherits slot name");

            Check(notifications == 1,
                "Accepted replacement publishes one notification");
        });
    }

    // Capacity restrictions

    private static void TestCapacity()
    {
        Group("Capacity restrictions", () =>
        {
            var root = new RestrictedContainer
            {
                Capacity = 1
            };

            var first = new UIText("First");
            var second = new UIText("Second");

            root["Slot"] = first;

            Check(root.Children.Count == 1,
                "Container accepts child within capacity");

            Check(Throws<InvalidOperationException>(() =>
                root.Add(second)),
                "Capacity restriction rejects additional child");

            Check(second.Parent == null,
                "Capacity rejection preserves incoming ownership");

            root["Slot"] = second;

            Check(root.Children.Count == 1,
                "Replacement permitted at maximum capacity");

            Check(ReferenceEquals(root["Slot"], second),
                "Replacement occupies existing slot");

            Check(first.Parent == null,
                "Replacement releases previous child");

            root.Remove(second);
            root.Add(first);

            Check(ReferenceEquals(first.Parent, root),
                "Removal makes capacity available again");
        });
    }

    // Removal and ordering

    private static void TestRemoval()
    {
        Group("Removal and ordering", () =>
        {
            var root = new RestrictedContainer();

            var first = new UIText("First");
            var second = new UIText("Second");
            var third = new UIText("Third");

            root.With(first).With(second).With(third);

            root.Children.Move(2, 0);

            Check(root.Children.SequenceEqual(
                new FlowElement[] { third, first, second }),
                "Ordering remains supported");

            Check(ReferenceEquals(third.Parent, root),
                "Move preserves ownership");

            Check(root.Remove(first),
                "Removal remains supported");

            Check(first.Parent == null,
                "Removal releases ownership");

            root.Clear();

            Check(root.Children.Count == 0,
                "Clear remains supported");

            Check(second.Parent == null &&
                  third.Parent == null,
                "Clear releases remaining ownership");
        });
    }

    // Mounted validation

    private static void TestMountedValidation()
    {
        Group("Mounted structural validation", () =>
        {
            var root = new RestrictedContainer();

            var first = new UIText("First");
            var rejected = new UIStack();

            root["Slot"] = first;

            Mounted(root, mount =>
            {
                var panel = (StackPanel)((Border)mount).Child;

                var native = panel.Children[0];

                int notifications = 0;

                root.Children.CollectionChanged += (_, _) =>
                    notifications++;

                Check(panel.Children.Count == 1,
                    "Initial native composition rendered");

                Check(Throws<InvalidOperationException>(() =>
                    root.Add(rejected)),
                    "Mounted insertion rejects unsupported child");

                Check(Throws<InvalidOperationException>(() =>
                    root["Slot"] = rejected),
                    "Mounted replacement rejects unsupported child");

                Check(root.Children.Count == 1,
                    "Mounted rejection preserves logical count");

                Check(panel.Children.Count == 1,
                    "Mounted rejection preserves native count");

                Check(ReferenceEquals(panel.Children[0], native),
                    "Mounted rejection preserves native identity");

                Check(ReferenceEquals(first.Parent, root),
                    "Mounted rejection preserves existing ownership");

                Check(rejected.Parent == null,
                    "Mounted rejection preserves incoming ownership");

                Check(notifications == 0,
                    "Mounted rejection publishes no notifications");

                Check(!ConditionalEvaluator.IsEvaluating,
                    "Mounted rejection leaves evaluator inactive");

                var replacement = new UIText("Replacement");

                root["Slot"] = replacement;

                Check(ReferenceEquals(root["Slot"], replacement),
                    "Mounted container accepts valid replacement");

                Check(panel.Children.Count == 1,
                    "Mounted replacement preserves native count");

                Check(!ReferenceEquals(panel.Children[0], native),
                    "Mounted replacement updates native identity");

                Check(notifications == 1,
                    "Mounted replacement publishes notification");
            });
        });
    }

    // Structural validation versus eligibility

    private static void TestConditionalValidation()
    {
        Group("Structural validation and eligibility", () =>
        {
            var root = new RestrictedContainer();

            var accepted = new UIText("Accepted")
            {
                Predicate = () => false
            };

            var rejected = new UIStack
            {
                Predicate = () => false
            };

            root.Add(accepted);

            Check(root.Children.Contains(accepted),
                "Ineligible supported child may be composed");

            Check(Throws<InvalidOperationException>(() =>
                root.Add(rejected)),
                "Ineligible unsupported child remains prohibited");

            Mounted(root, mount =>
            {
                var panel = (StackPanel)((Border)mount).Child;

                Check(!accepted.IsEligible,
                    "Supported child remains conditionally ineligible");

                Check(panel.Children.Count == 0,
                    "Ineligible supported child omitted from native tree");

                Check(ReferenceEquals(accepted.Parent, root),
                    "Ineligibility preserves logical ownership");

                accepted.Predicate = () => true;

                Check(accepted.IsEligible,
                    "Supported child becomes eligible");

                Check(panel.Children.Count == 1,
                    "Eligible child rendered");

                Check(rejected.Parent == null,
                    "Unsupported child remains unowned");
            });
        });
    }

    // Transfer validation

    private static void TestTransfer()
    {
        Group("Transfer validation", () =>
        {
            var source = new UIStack();
            var destination = new RestrictedContainer();

            var first = new UIText("First");
            var rejected = new UIStack { Name = "Rejected" };
            var last = new UIText("Last");

            source.With(first).With(rejected).With(last);

            int sourceNotifications = 0;
            int destinationNotifications = 0;

            source.Children.CollectionChanged += (_, _) =>
                sourceNotifications++;

            destination.Children.CollectionChanged += (_, _) =>
                destinationNotifications++;

            Check(Throws<InvalidOperationException>(() =>
                source.Move(rejected, destination)),
                "Transfer rejects unsupported child");

            Check(source.Children.SequenceEqual(
                new FlowElement[] { first, rejected, last }),
                "Rejected transfer preserves source ordering");

            Check(ReferenceEquals(rejected.Parent, source),
                "Rejected transfer preserves source ownership");

            Check(rejected.Name == "Rejected",
                "Rejected transfer preserves child name");

            Check(destination.Children.Count == 0,
                "Rejected transfer preserves destination");

            Check(sourceNotifications == 0,
                "Rejected transfer publishes no source notifications");

            Check(destinationNotifications == 0,
                "Rejected transfer publishes no destination notifications");

            var result = source.Move(first, destination);

            Check(ReferenceEquals(result, source),
                "Transfer preserves fluent source identity");

            Check(ReferenceEquals(first.Parent, destination),
                "Accepted transfer establishes destination ownership");

            Check(source.Children.SequenceEqual(
                new FlowElement[] { rejected, last }),
                "Accepted transfer preserves remaining source order");

            Check(destination.Children.SequenceEqual(
                new FlowElement[] { first }),
                "Accepted transfer inserts destination child");

            Check(sourceNotifications == 1,
                "Accepted transfer publishes source notification");

            Check(destinationNotifications == 1,
                "Accepted transfer publishes destination notification");

            destination.Capacity = 1;

            Check(Throws<InvalidOperationException>(() =>
                source.Move(last, destination)),
                "Transfer respects destination capacity");

            Check(ReferenceEquals(last.Parent, source),
                "Capacity rejection preserves source ownership");

            Check(source.Children.SequenceEqual(
                new FlowElement[] { rejected, last }),
                "Capacity rejection preserves source ordering");

            Check(destination.Children.Count == 1,
                "Capacity rejection preserves destination count");

            Check(sourceNotifications == 1 &&
                  destinationNotifications == 1,
                "Capacity rejection publishes no notifications");

            destination.Capacity = 2;

            source.Move(last, destination, 0);

            Check(destination.Children.SequenceEqual(
                new FlowElement[] { last, first }),
                "Transfer supports explicit destination index");

            Check(ReferenceEquals(last.Parent, destination),
                "Indexed transfer establishes ownership");

            destination.Move(last, destination, 1);

            Check(destination.Children.SequenceEqual(
                new FlowElement[] { first, last }),
                "Same-container transfer supports reordering");

            Check(destination.Children.Count == 2,
                "Reordering permitted at maximum capacity");

            Check(ReferenceEquals(last.Parent, destination),
                "Reordering preserves ownership");

            destination.Move(first, source, 0);

            Check(ReferenceEquals(first.Parent, source),
                "Transfer out of restricted container supported");

            Check(source.Children.SequenceEqual(
                new FlowElement[] { first, rejected }),
                "Outgoing transfer preserves requested ordering");

            Check(destination.Children.SequenceEqual(
                new FlowElement[] { last }),
                "Outgoing transfer releases destination capacity");
        });
    }

    // Mounted transfer validation

    private static void TestMountedTransfer()
    {
        Group("Mounted transfer validation", () =>
        {
            var source = new UIStack();
            var destination = new RestrictedContainer();

            var accepted = new UIText("Accepted");
            var rejected = new UIStack();

            source.With(accepted).With(rejected);

            var root = new UIStack()
                .With(source)
                .With(destination);

            Mounted(root, mount =>
            {
                var panel = (StackPanel)((Border)mount).Child;

                var sourcePanel = (StackPanel)panel.Children[0];
                var destinationPanel = (StackPanel)panel.Children[1];

                var acceptedNative = sourcePanel.Children[0];
                var rejectedNative = sourcePanel.Children[1];

                int sourceNotifications = 0;
                int destinationNotifications = 0;

                source.Children.CollectionChanged += (_, _) =>
                    sourceNotifications++;

                destination.Children.CollectionChanged += (_, _) =>
                    destinationNotifications++;

                Check(sourcePanel.Children.Count == 2,
                    "Initial source children rendered");

                Check(destinationPanel.Children.Count == 0,
                    "Initial destination empty");

                Check(Throws<InvalidOperationException>(() =>
                    source.Move(rejected, destination)),
                    "Mounted transfer rejects unsupported child");

                Check(ReferenceEquals(rejected.Parent, source),
                    "Mounted rejection preserves logical ownership");

                Check(sourcePanel.Children.Count == 2,
                    "Mounted rejection preserves source native count");

                Check(destinationPanel.Children.Count == 0,
                    "Mounted rejection preserves destination native count");

                Check(ReferenceEquals(
                    sourcePanel.Children[0], acceptedNative),
                    "Mounted rejection preserves sibling native identity");

                Check(ReferenceEquals(
                    sourcePanel.Children[1], rejectedNative),
                    "Mounted rejection preserves rejected native identity");

                Check(sourceNotifications == 0 &&
                      destinationNotifications == 0,
                    "Mounted rejection publishes no notifications");

                Check(!ConditionalEvaluator.IsEvaluating,
                    "Mounted rejection leaves evaluator inactive");

                source.Move(accepted, destination);

                Check(ReferenceEquals(accepted.Parent, destination),
                    "Mounted valid transfer establishes ownership");

                Check(sourcePanel.Children.Count == 1,
                    "Mounted valid transfer removes source representation");

                Check(destinationPanel.Children.Count == 1,
                    "Mounted valid transfer creates destination representation");

                Check(ReferenceEquals(
                    sourcePanel.Children[0], rejectedNative),
                    "Mounted valid transfer preserves remaining sibling");

                Check(sourceNotifications == 1 &&
                      destinationNotifications == 1,
                    "Mounted valid transfer publishes both notifications");

                Check(!ConditionalEvaluator.IsEvaluating,
                    "Mounted valid transfer releases evaluator");

                destination.Capacity = 1;

                var additional = new UIText("Additional");

                source.Add(additional);

                var additionalNative = sourcePanel.Children[1];
                var destinationNative = destinationPanel.Children[0];

                sourceNotifications = 0;
                destinationNotifications = 0;

                Check(Throws<InvalidOperationException>(() =>
                    source.Move(additional, destination)),
                    "Mounted transfer respects capacity");

                Check(ReferenceEquals(additional.Parent, source),
                    "Mounted capacity rejection preserves ownership");

                Check(sourcePanel.Children.Count == 2 &&
                      destinationPanel.Children.Count == 1,
                    "Mounted capacity rejection preserves native counts");

                Check(ReferenceEquals(
                    sourcePanel.Children[1], additionalNative),
                    "Mounted capacity rejection preserves source identity");

                Check(ReferenceEquals(
                    destinationPanel.Children[0], destinationNative),
                    "Mounted capacity rejection preserves destination identity");

                Check(sourceNotifications == 0 &&
                      destinationNotifications == 0,
                    "Mounted capacity rejection publishes no notifications");
            });
        });
    }

}