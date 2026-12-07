using FlowUI.WinUI.Core;
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Rendering;
using Microsoft.UI.Xaml;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

using FlowElement = FlowUI.WinUI.Core.UIElement;

namespace FlowUI.WinUI.Tests;

public static class ConditionalEvaluatorTest
{
    private static TestResult _result = null!;
    private static TestSection _section = null!;

    public static TestResult Run()
    {
        var stopwatch = Stopwatch.StartNew();

        _result = new TestResult("Conditional Evaluator");

        TestEvaluationState();
        TestNotificationState();
        TestCommitState();
        TestExceptionRecovery();
        TestReentrancy();
        TestStructuralGuard();
        TestThreadIsolation();

        _result.Duration = stopwatch.Elapsed;

        Debug.WriteLine(
            $"Conditional Evaluator: {_result.Passed}/{_result.Total}");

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

    // Evaluation state

    private static void TestEvaluationState()
    {
        Group("Evaluation state", () =>
        {
            bool childEvaluating = false;
            bool parentEvaluating = false;
            bool constraintEvaluating = false;

            var child = new UIText("Child")
            {
                Predicate = () =>
                {
                    childEvaluating =
                        ConditionalEvaluator.IsEvaluating;

                    return true;
                }
            };

            var root = new UIStack
            {
                Predicate = () =>
                {
                    parentEvaluating =
                        ConditionalEvaluator.IsEvaluating;

                    return true;
                },

                Constraint = (_, _, _) =>
                {
                    constraintEvaluating =
                        ConditionalEvaluator.IsEvaluating;

                    return true;
                }
            };

            root.Add(child);

            Check(!ConditionalEvaluator.IsEvaluating,
                "Evaluator initially inactive");

            Check(ConditionalEvaluator.Evaluate(root),
                "Evaluation succeeds");

            Check(childEvaluating,
                "Evaluator active during child predicate");

            Check(parentEvaluating,
                "Evaluator active during parent predicate");

            Check(constraintEvaluating,
                "Evaluator active during container constraint");

            Check(!ConditionalEvaluator.IsEvaluating,
                "Evaluator inactive after successful evaluation");
        });
    }

    // Eligibility notification state

    private static void TestNotificationState()
    {
        Group("Eligibility notification state", () =>
        {
            var child = new UIText("Child")
            {
                Predicate = () => false
            };

            var root = new UIStack().With(child);

            int notifications = 0;
            bool evaluating = false;

            child.PropertyChanged += (_, args) =>
            {
                if (args.PropertyName != nameof(FlowElement.IsEligible))
                    return;

                notifications++;
                evaluating = ConditionalEvaluator.IsEvaluating;
            };

            ConditionalEvaluator.Evaluate(root);

            Check(notifications == 1,
                "Eligibility notification published");

            Check(evaluating,
                "Evaluator active during eligibility notification");

            Check(!child.IsEligible,
                "Eligibility change committed");

            Check(!ConditionalEvaluator.IsEvaluating,
                "Evaluator inactive after notification");
        });
    }

    // Structural commit state

    private static void TestCommitState()
    {
        Group("Structural commit state", () =>
        {
            var root = new UIStack();

            Mounted(root, _ =>
            {
                int notifications = 0;
                bool evaluating = false;

                root.Children.CollectionChanged += (_, _) =>
                {
                    notifications++;
                    evaluating = ConditionalEvaluator.IsEvaluating;
                };

                var child = new UIText("Child");

                root.Add(child);

                Check(notifications == 1,
                    "Collection notification published");

                Check(evaluating,
                    "Evaluator active during structural commit");

                Check(ReferenceEquals(child.Parent, root),
                    "Structural mutation committed");

                Check(!ConditionalEvaluator.IsEvaluating,
                    "Evaluator inactive after structural commit");
            });
        });
    }

    // Exception recovery

    private static void TestExceptionRecovery()
    {
        Group("Predicate exception recovery", () =>
        {
            bool evaluating = false;

            var element = new UIText("Failure")
            {
                Predicate = () =>
                {
                    evaluating = ConditionalEvaluator.IsEvaluating;

                    throw new InvalidOperationException(
                        "Predicate failure");
                }
            };

            Check(Throws<InvalidOperationException>(() =>
                ConditionalEvaluator.Evaluate(element)),
                "Predicate exception propagated");

            Check(evaluating,
                "Evaluator active during failing predicate");

            Check(!ConditionalEvaluator.IsEvaluating,
                "Evaluator released after predicate failure");

            element.Predicate = () => true;

            Check(ConditionalEvaluator.Evaluate(element),
                "Evaluation recovers after predicate failure");

            Check(!ConditionalEvaluator.IsEvaluating,
                "Evaluator released after recovery");
        });

        Group("Constraint exception recovery", () =>
        {
            var root = new UIStack
            {
                Constraint = (_, _, _) =>
                    throw new InvalidOperationException(
                        "Constraint failure")
            };

            Check(Throws<InvalidOperationException>(() =>
                ConditionalEvaluator.Evaluate(root)),
                "Constraint exception propagated");

            Check(!ConditionalEvaluator.IsEvaluating,
                "Evaluator released after constraint failure");

            root.Constraint = null;

            Check(ConditionalEvaluator.Evaluate(root),
                "Evaluation recovers after constraint failure");
        });

        Group("Eligibility notification exception recovery", () =>
        {
            var element = new UIText("Failure")
            {
                Predicate = () => false
            };

            bool evaluating = false;

            System.ComponentModel.PropertyChangedEventHandler handler =
                (_, args) =>
                {
                    if (args.PropertyName != nameof(FlowElement.IsEligible))
                        return;

                    evaluating = ConditionalEvaluator.IsEvaluating;

                    throw new InvalidOperationException(
                        "Notification failure");
                };

            element.PropertyChanged += handler;

            Check(Throws<AggregateException>(() =>
                ConditionalEvaluator.Evaluate(element)),
                "Notification exception propagated");

            Check(evaluating,
                "Evaluator active during failing notification");

            Check(!element.IsEligible,
                "Notification failure preserves committed eligibility");

            Check(!ConditionalEvaluator.IsEvaluating,
                "Evaluator released after notification failure");

            element.PropertyChanged -= handler;
            element.Predicate = () => true;

            Check(ConditionalEvaluator.Evaluate(element),
                "Evaluation recovers after notification failure");

            Check(element.IsEligible,
                "Eligibility recovers after notification failure");
        });

        Group("Structural commit exception recovery", () =>
        {
            var root = new UIStack();

            Mounted(root, _ =>
            {
                bool evaluating = false;

                System.Collections.Specialized
                    .NotifyCollectionChangedEventHandler handler =
                    (_, _) =>
                    {
                        evaluating = ConditionalEvaluator.IsEvaluating;

                        throw new InvalidOperationException(
                            "Collection notification failure");
                    };

                root.Children.CollectionChanged += handler;

                var child = new UIText("Child");

                Check(Throws<AggregateException>(() =>
                    root.Add(child)),
                    "Structural commit exception propagated");

                Check(evaluating,
                    "Evaluator active during failing structural commit");

                Check(root.Children.Contains(child),
                    "Commit failure preserves inserted child");

                Check(ReferenceEquals(child.Parent, root),
                    "Commit failure preserves child ownership");

                Check(!ConditionalEvaluator.IsEvaluating,
                    "Evaluator released after structural commit failure");

                root.Children.CollectionChanged -= handler;

                root.Add(new UIText("Recovery"));

                Check(root.Children.Count == 2,
                    "Structural mutation recovers after commit failure");

                Check(!ConditionalEvaluator.IsEvaluating,
                    "Evaluator released after structural recovery");
            });
        });
    }

    // Reentrant evaluation

    private static void TestReentrancy()
    {
        Group("Reentrant evaluation", () =>
        {
            var inner = new UIText("Inner");

            bool rejected = false;
            bool remainedEvaluating = false;

            var outer = new UIText("Outer")
            {
                Predicate = () =>
                {
                    rejected = Throws<InvalidOperationException>(() =>
                        ConditionalEvaluator.Evaluate(inner));

                    remainedEvaluating =
                        ConditionalEvaluator.IsEvaluating;

                    return true;
                }
            };

            Check(ConditionalEvaluator.Evaluate(outer),
                "Outer evaluation succeeds");

            Check(rejected,
                "Reentrant evaluation remains prohibited");

            Check(remainedEvaluating,
                "Rejected reentrancy preserves outer evaluation state");

            Check(!ConditionalEvaluator.IsEvaluating,
                "Outer evaluation releases evaluator");

            Check(ConditionalEvaluator.Evaluate(inner),
                "Independent evaluation succeeds afterward");
        });
    }

    // Structural mutation safety

    private static void TestStructuralGuard()
    {
        Group("Structural mutation guard", () =>
        {
            var root = new UIStack();
            var existing = new UIText("Existing");
            var incoming = new UIText("Incoming");

            root.Add(existing);

            bool addRejected = false;
            bool removeRejected = false;
            bool replaceRejected = false;
            bool clearRejected = false;

            root.Predicate = () =>
            {
                addRejected = Throws<InvalidOperationException>(() =>
                    root.Add(incoming));

                removeRejected = Throws<InvalidOperationException>(() =>
                    root.Remove(existing));

                replaceRejected = Throws<InvalidOperationException>(() =>
                    root.Children[0] = incoming);

                clearRejected = Throws<InvalidOperationException>(() =>
                    root.Clear());

                return true;
            };

            Check(ConditionalEvaluator.Evaluate(root),
                "Evaluation succeeds after rejected mutations");

            Check(addRejected,
                "Insertion during evaluation rejected");

            Check(removeRejected,
                "Removal during evaluation rejected");

            Check(replaceRejected,
                "Replacement during evaluation rejected");

            Check(clearRejected,
                "Clear during evaluation rejected");

            Check(root.Children.Count == 1 &&
                  ReferenceEquals(root.Children[0], existing),
                "Rejected mutations preserve composition");

            Check(ReferenceEquals(existing.Parent, root),
                "Rejected mutations preserve existing ownership");

            Check(incoming.Parent == null,
                "Rejected mutations preserve incoming ownership");

            Check(!ConditionalEvaluator.IsEvaluating,
                "Evaluator released after rejected mutations");
        });
    }

    // Thread isolation

    private static void TestThreadIsolation()
    {
        Group("Thread isolation", () =>
        {
            bool outerEvaluating = false;
            bool workerInitiallyInactive = false;
            bool workerEvaluating = false;
            bool workerReleased = false;
            bool outerStillEvaluating = false;

            var outer = new UIText("Outer")
            {
                Predicate = () =>
                {
                    outerEvaluating =
                        ConditionalEvaluator.IsEvaluating;

                    Task.Run(() =>
                    {
                        workerInitiallyInactive =
                            !ConditionalEvaluator.IsEvaluating;

                        var inner = new UIText("Inner")
                        {
                            Predicate = () =>
                            {
                                workerEvaluating =
                                    ConditionalEvaluator.IsEvaluating;

                                return true;
                            }
                        };

                        ConditionalEvaluator.Evaluate(inner);

                        workerReleased =
                            !ConditionalEvaluator.IsEvaluating;

                    }).GetAwaiter().GetResult();

                    outerStillEvaluating =
                        ConditionalEvaluator.IsEvaluating;

                    return true;
                }
            };

            Check(ConditionalEvaluator.Evaluate(outer),
                "Outer evaluation succeeds");

            Check(outerEvaluating,
                "Evaluator active on originating thread");

            Check(workerInitiallyInactive,
                "Evaluation state isolated from worker thread");

            Check(workerEvaluating,
                "Worker thread supports independent evaluation");

            Check(workerReleased,
                "Worker evaluation releases its own state");

            Check(outerStillEvaluating,
                "Worker completion preserves originating state");

            Check(!ConditionalEvaluator.IsEvaluating,
                "Originating evaluation releases its state");
        });
    }
}