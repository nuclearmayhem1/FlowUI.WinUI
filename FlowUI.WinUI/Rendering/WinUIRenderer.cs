using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.UI.Dispatching;
using FlowElement = FlowUI.WinUI.Core.UIElement;

namespace FlowUI.WinUI.Rendering;

public static class WinUIRenderer
{
    public static RenderErrorMode ErrorMode { get; set; } = RenderErrorMode.Show;

    private static FrameworkElement RenderError(FlowElement element, Exception exception)
    {
        return new InfoBar
        {
            IsOpen = true,
            IsClosable = ErrorMode == RenderErrorMode.Closable,
            Severity = InfoBarSeverity.Error,
            Title = $"Failed to render {element.GetType().Name}",
            Message = exception.Message
        };
    }

    private static void DeferDelete(FlowElement element)
    {
        var parent = element.Parent;
        var version = element.OwnershipVersion;

        if (parent == null) return;

        var dispatcher = DispatcherQueue.GetForCurrentThread();

        if (dispatcher == null || !dispatcher.TryEnqueue(() =>
        {
            if (!ReferenceEquals(element.Parent, parent) ||
                element.OwnershipVersion != version)
                return;

            try
            {
                element.Remove();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Deferred deletion encountered an error: {ex}");
            }
        }))
        {
            Debug.WriteLine("Failed to schedule deferred deletion.");
        }
    }

    private static FrameworkElement? RenderSafe(FlowElement element)
    {
        if (!element.IsEligible) return null;

        try
        {
            return RenderTransactional(element);
        }
        catch (Exception e)
        {
            if (ErrorMode == RenderErrorMode.DeferredDelete)
            {
                DeferDelete(element);
                return null;
            }

            if (ErrorMode == RenderErrorMode.Skip)
                return null;

            if (ErrorMode == RenderErrorMode.Hide)
                return new Border { Visibility = Visibility.Collapsed };

            return RenderError(element, e);
        }
    }

    private static FrameworkElement RenderTransactional(FlowElement element)
    {
        element.AcquireThreadAffinity();

        bool ownsTransaction = _transaction == null;

        var transaction = _transaction ??= new();
        int checkpoint = transaction.Count;

        try
        {
            var control = Render(element);

            RegisterCleanup(control, element.ReleaseThreadAffinity);

            return control;
        }
        catch (Exception renderError)
        {
            var errors = new List<Exception> { renderError };

            try
            {
                for (int i = transaction.Count - 1; i >= checkpoint; i--)
                {
                    try
                    {
                        Cleanup(transaction[i]);
                    }
                    catch (Exception cleanupError)
                    {
                        errors.Add(cleanupError);
                    }
                }
            }
            finally
            {
                transaction.RemoveRange(
                    checkpoint,
                    transaction.Count - checkpoint);

                try
                {
                    element.ReleaseThreadAffinity();
                }
                catch (Exception releaseError)
                {
                    errors.Add(releaseError);
                }
            }

            if (errors.Count == 1)
                throw;

            throw new AggregateException(
                "Rendering and rollback encountered errors.",
                errors).Flatten();
        }
        finally
        {
            if (ownsTransaction)
                _transaction = null;
        }
    }

    public static FrameworkElement Mount(FlowElement element)
        => MountCore(element, null);

    internal static FrameworkElement MountWindowRoot(
        UIContainer element,
        UIWindow window)
        => MountCore(element, window);

    private static FrameworkElement MountCore(
        FlowElement element,
        UIWindow? window)
    {
        element.VerifySubtreeAccess();

        if (!ReferenceEquals(element.OwningWindow, window))
            throw new InvalidOperationException(
                "Window-owned roots must be mounted by their owning window.");

        if (element.Parent != null)
            throw new InvalidOperationException(
                "Only parentless FlowUI elements can be mounted independently.");

        if (DispatcherQueue.GetForCurrentThread() == null)
            throw new InvalidOperationException(
                "FlowUI must be mounted on a UI thread.");

        ConditionalEvaluator.Evaluate(element);

        var host = new Border();

        FrameworkElement? representation = null;

        element.AcquireRootMount();

        void SyncEligibility()
        {
            if (element.IsEligible)
            {
                if (representation != null) return;

                var control = RenderSafe(element);

                if (control == null) return;

                try
                {
                    host.Child = control;
                    representation = control;
                }
                catch (Exception ex)
                {
                    ExecuteCleanup(new Action[]
                    {
                    () => throw ex,
                    () => host.Child = null,
                    () => Cleanup(control)
                    });
                }
            }
            else
            {
                if (representation == null) return;

                var control = representation;
                representation = null;

                ExecuteCleanup(new Action[]
                {
                () => Cleanup(control),
                () => host.Child = null
                });
            }
        }

        PropertyChangedEventHandler handler = (_, e) =>
        {
            if (e.PropertyName == nameof(FlowElement.IsEligible))
                SyncEligibility();
        };

        element.PropertyChanged += handler;

        RegisterCleanup(host, () =>
            element.PropertyChanged -= handler);

        RegisterCleanup(host, () =>
        {
            var control = representation;
            representation = null;

            if (control != null)
                Cleanup(control);
        });

        RegisterCleanup(host, element.ReleaseRootMount);

        try
        {
            SyncEligibility();

            return host;
        }
        catch (Exception ex)
        {
            try
            {
                Cleanup(host);
            }
            catch (Exception cleanupError)
            {
                throw new AggregateException(
                    ex, cleanupError).Flatten();
            }

            throw;
        }
    }

    public static void Unmount(FrameworkElement control)
    {
        if (!control.DispatcherQueue.HasThreadAccess)
            throw new InvalidOperationException(
                "FlowUI must be unmounted on its owning UI thread.");

        Cleanup(control);
    }

    [ThreadStatic]
    private static List<FrameworkElement>? _transaction;
    [ThreadStatic]
    private static Dictionary<FrameworkElement, List<Action>>? _threadCleanup;

    private static Dictionary<FrameworkElement, List<Action>> _cleanup
        => _threadCleanup ??= new();

    internal static void RegisterNativeCleanup(object control, Action cleanup)
    {
        if (control is not FrameworkElement element)
            throw new ArgumentException(
                "Native control must be a FrameworkElement.",
                nameof(control));

        RegisterCleanup(element, cleanup);
    }

    private static void RegisterCleanup(FrameworkElement control, Action cleanup)
    {
        if (!_cleanup.TryGetValue(control, out var actions))
        {
            actions = new();
            _cleanup[control] = actions;

            _transaction?.Add(control);
        }

        actions.Add(cleanup);
    }

    private static void Cleanup(FrameworkElement control)
    {
        if (!_cleanup.Remove(control, out var actions)) return;

        ExecuteCleanup(actions);
    }

    private static void ExecuteCleanup(IEnumerable<Action> actions)
    {
        List<Exception>? errors = null;

        foreach (var action in actions)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                (errors ??= new()).Add(ex);
            }
        }

        if (errors != null)
            throw new AggregateException(errors).Flatten();
    }

    private static FrameworkElement Render(FlowElement element)
    {
        return element switch
        {
            FlowUI.WinUI.Core.IComponent component => component.RenderComponent(),
            INativeElement native => native.RenderNative(),
            _ => throw new NotSupportedException($"Unsupported FlowUI element: {element.GetType().Name}")
        };
    }

    internal static void SyncChildren(
    UIContainer container,
    FrameworkElement owner,
    IChildHost host)
    {
        var representations =
            new Dictionary<FlowElement, FrameworkElement>();

        var eligibilityHandlers =
            new Dictionary<FlowElement, PropertyChangedEventHandler>();

        bool disposed = false;

        int GetNativeIndex(int logicalIndex)
        {
            int nativeIndex = 0;

            for (int i = 0; i < logicalIndex; i++)
            {
                if (representations.ContainsKey(container.Children[i]))
                    nativeIndex++;
            }

            return nativeIndex;
        }

        void RemoveRepresentation(FlowElement child)
        {
            if (!representations.Remove(child, out var control))
                return;

            ExecuteCleanup(new Action[]
            {
            () => Cleanup(control),
            () => host.Remove(control)
            });
        }

        void SyncEligibility(FlowElement child)
        {
            if (disposed) return;

            if (!child.IsEligible)
            {
                RemoveRepresentation(child);
                return;
            }

            if (representations.ContainsKey(child)) return;

            int index = container.Children.IndexOf(child);

            if (index < 0) return;

            var control = RenderSafe(child);

            if (control == null) return;

            try
            {
                host.Insert(GetNativeIndex(index), control);

                representations.Add(child, control);
            }
            catch (Exception ex)
            {
                ExecuteCleanup(new Action[]
                {
                () => throw ex,
                () => host.Remove(control),
                () => Cleanup(control)
                });
            }
        }

        void SubscribeEligibility(FlowElement child)
        {
            PropertyChangedEventHandler handler = (_, e) =>
            {
                if (e.PropertyName == nameof(FlowElement.IsEligible))
                    SyncEligibility(child);
            };

            eligibilityHandlers.Add(child, handler);

            child.PropertyChanged += handler;
        }

        void UnsubscribeEligibility(FlowElement child)
        {
            if (eligibilityHandlers.Remove(child, out var handler))
                child.PropertyChanged -= handler;
        }

        void AddChild(FlowElement child)
        {
            SubscribeEligibility(child);

            SyncEligibility(child);
        }

        void RemoveChild(FlowElement child)
        {
            UnsubscribeEligibility(child);

            RemoveRepresentation(child);
        }

        void ResetChildren()
        {
            foreach (var entry in eligibilityHandlers)
                entry.Key.PropertyChanged -= entry.Value;

            eligibilityHandlers.Clear();

            var controls = representations.Values.ToArray();

            representations.Clear();

            ExecuteCleanup(controls.SelectMany(control =>
                new Action[]
                {
                () => Cleanup(control),
                () => host.Remove(control)
                }));
        }

        NotifyCollectionChangedEventHandler handler = (_, e) =>
        {
            if (disposed) return;

            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    if (e.NewItems != null)
                    {
                        ExecuteCleanup(e.NewItems
                            .Cast<FlowElement>()
                            .Select(child =>
                                (Action)(() => AddChild(child))));
                    }
                    break;

                case NotifyCollectionChangedAction.Remove:
                    if (e.OldItems != null)
                    {
                        ExecuteCleanup(e.OldItems
                            .Cast<FlowElement>()
                            .Select(child =>
                                (Action)(() => RemoveChild(child))));
                    }
                    break;

                case NotifyCollectionChangedAction.Replace:
                    if (e.OldItems != null && e.NewItems != null)
                    {
                        var actions = new List<Action>();

                        foreach (FlowElement child in e.OldItems)
                            actions.Add(() => RemoveChild(child));

                        foreach (FlowElement child in e.NewItems)
                            actions.Add(() => AddChild(child));

                        ExecuteCleanup(actions);
                    }
                    break;

                case NotifyCollectionChangedAction.Move:
                    if (e.NewItems != null)
                    {
                        var child = (FlowElement)e.NewItems[0]!;

                        if (representations.TryGetValue(
                            child, out var control))
                        {
                            host.Remove(control);

                            host.Insert(
                                GetNativeIndex(e.NewStartingIndex),
                                control);
                        }
                    }
                    break;

                case NotifyCollectionChangedAction.Reset:
                    ResetChildren();
                    break;
            }
        };

        RegisterCleanup(owner, () =>
        {
            disposed = true;

            container.Children.CollectionChanged -= handler;

            foreach (var entry in eligibilityHandlers)
                entry.Key.PropertyChanged -= entry.Value;

            eligibilityHandlers.Clear();

            var controls = representations.Values.ToArray();

            representations.Clear();

            ExecuteCleanup(controls.SelectMany(control =>
                new Action[]
                {
                    () => Cleanup(control),
                    () => host.Remove(control)
                }));
        });

        foreach (FlowElement child in container.Children)
            AddChild(child);

        container.Children.CollectionChanged += handler;
    }
}