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
using UIElementCollection = FlowUI.WinUI.Core.UIElementCollection;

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
        var parent = element.LogicalParent;
        var version = element.OwnershipVersion;

        if (parent == null) return;

        var owner = parent.SubrootOwner;
        var parentVersion = parent.OwnershipVersion;

        var dispatcher = DispatcherQueue.GetForCurrentThread();

        if (dispatcher == null || !dispatcher.TryEnqueue(() =>
        {
            if (!ReferenceEquals(element.LogicalParent, parent) ||
                element.OwnershipVersion != version ||
                !ReferenceEquals(parent.SubrootOwner, owner) ||
                parent.OwnershipVersion != parentVersion)
                return;

            try
            {
                if (owner != null)
                    owner.RequestSubrootDeferredDelete(parent, element);
                else
                    element.Remove();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    $"Deferred deletion encountered an error: {ex}");
            }
        }))
        {
            Debug.WriteLine("Failed to schedule deferred deletion.");
        }
    }

    private static FrameworkElement? RenderSafe(FlowElement element, object presentationScope)
    {
        if (!element.IsEligible) return null;

        try
        {
            return RenderTransactional(element, presentationScope);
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

    private static FrameworkElement RenderTransactional(FlowElement element, object presentationScope)
    {
        element.AcquireThreadAffinity();

        bool ownsTransaction = _transaction == null;

        var transaction = _transaction ??= new();
        int checkpoint = transaction.Count;
        var previousScope = _presentationScope;
        _presentationScope = presentationScope;

        try
        {
            var control = Render(element);

            NativeBoundsController.Attach(element, control, presentationScope);

            element.AttachLayerPresentation(control, presentationScope);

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
            _presentationScope = previousScope;
            if (ownsTransaction)
                _transaction = null;
        }
    }

    public static FrameworkElement Mount(FlowElement element)
        => MountCore(element, null, null);

    internal static FrameworkElement MountWindowRoot(
        UIContainer element,
        UIWindow window)
        => MountCore(element, window, null);

    internal static FrameworkElement MountSubroot(
    FlowElement element,
    FlowElement owner,
    object? presentationScope = null)
    => MountCore(element, null, owner, presentationScope);

    private static FrameworkElement MountCore(
        FlowElement element,
        UIWindow? window,
        FlowElement? subrootAuthority,
        object? inheritedPresentationScope = null)
    {
        Stylesheet.VerifyNotApplying();
        UIElementCollection.VerifyNotApplyingReconciliation();

        element.VerifySubtreeAccess();

        if (!ReferenceEquals(element.OwningWindow, window))
            throw new InvalidOperationException(
                "Window-owned roots must be mounted by their owning window.");

        if (element.LayerReservation != null && subrootAuthority == null)
            throw new InvalidOperationException("Layer content must be mounted by its owning component.");
        if (!ReferenceEquals(element.SubrootOwner, subrootAuthority))
            throw new InvalidOperationException(
                "Owned subroots must be mounted by their owning component.");

        if (subrootAuthority != null && element.IsRootMounted)
            throw new InvalidOperationException(
                "The subroot is already mounted.");

        if (element.LogicalParent != null)
            throw new InvalidOperationException(
                "Only parentless FlowUI elements can be mounted independently.");

        if (DispatcherQueue.GetForCurrentThread() == null)
            throw new InvalidOperationException(
                "FlowUI must be mounted on a UI thread.");

        var host = new Border();
        var presentationScope = inheritedPresentationScope ?? new object();

        FrameworkElement? representation = null;

        bool disposed = false;
        bool synchronizing = false;
        bool synchronizationPending = false;

        element.AcquireRootMount();

        try
        {
            ConditionalEvaluator.Evaluate(
                element,
                rollback: null,
                subrootAuthority: subrootAuthority);
        }
        catch
        {
            element.ReleaseRootMount();
            throw;
        }

        void SyncEligibilityCore()
        {
            if (disposed) return;

            if (element.IsEligible)
            {
                if (representation != null) return;

                var control = RenderSafe(element, presentationScope);

                if (control == null) return;

                if (disposed || !element.IsEligible)
                {
                    Cleanup(control);
                    return;
                }

                representation = control;

                try
                {
                    host.Child = control;
                }
                catch (Exception ex)
                {
                    representation = null;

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

        void SyncEligibility()
        {
            if (disposed) return;

            if (synchronizing)
            {
                synchronizationPending = true;
                return;
            }

            synchronizing = true;

            try
            {
                do
                {
                    synchronizationPending = false;

                    SyncEligibilityCore();
                }
                while (!disposed && synchronizationPending);
            }
            finally
            {
                synchronizing = false;
                synchronizationPending = false;
            }
        }

        PropertyChangedEventHandler handler = (_, e) =>
        {
            if (e.PropertyName == nameof(FlowElement.IsEligible))
                SyncEligibility();
        };

        element.PropertyChanged += handler;

        RegisterCleanup(host, () =>
        {
            disposed = true;
            element.PropertyChanged -= handler;
        });

        RegisterCleanup(host, () =>
        {
            var control = representation;
            representation = null;

            ExecuteCleanup(new Action[]
            {
                () =>
                {
                    if (control != null)
                        Cleanup(control);
                },
                () => host.Child = null
            });
        });

        RegisterCleanup(host, element.ReleaseRootMount);

        if (subrootAuthority != null)
        {
            _subrootHosts ??= new(ReferenceEqualityComparer.Instance);

            _subrootHosts.Add(host, subrootAuthority);

            RegisterCleanup(host, () => _subrootHosts.Remove(host));
        }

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
        => UnmountCore(control, null);

    internal static void UnmountSubroot(
        FrameworkElement control,
        FlowElement owner,
        bool automatic = false)
        => UnmountCore(control, owner, automatic);

    private static void UnmountCore(
        FrameworkElement control,
        FlowElement? subrootAuthority,
        bool automatic = false)
    {
        if (!automatic)
        {
            Stylesheet.VerifyNotApplying();
            UIElementCollection.VerifyNotApplyingReconciliation();
        }

        if (!control.DispatcherQueue.HasThreadAccess)
            throw new InvalidOperationException(
                "FlowUI must be unmounted on its owning UI thread.");

        if (_subrootHosts != null &&
            _subrootHosts.TryGetValue(control, out var owner))
        {
            if (!ReferenceEquals(owner, subrootAuthority))
                throw new InvalidOperationException(
                    "Owned subroots must be unmounted by their owning component.");
        }
        else if (subrootAuthority != null)
        {
            if (_cleanup.ContainsKey(control))
                throw new InvalidOperationException(
                    "The presentation does not belong to this component.");

            return;
        }

        Cleanup(control);
    }

    [ThreadStatic]
    private static Dictionary<FrameworkElement, FlowElement>? _subrootHosts;

    // A root mount owns one token, inherited by its children and subroots.
    // The ambient token is scoped only to synchronous rendering.
    [ThreadStatic]
    private static object? _presentationScope;

    internal static object? CurrentPresentationScope => _presentationScope;

    [ThreadStatic]
    private static List<FrameworkElement>? _transaction;
    [ThreadStatic]
    private static Dictionary<FrameworkElement, List<Action>>? _threadCleanup;

    private static Dictionary<FrameworkElement, List<Action>> _cleanup
        => _threadCleanup ??= new();

    // An actual WinUI object cannot belong to two visual trees at once.
    // Reject reuse before a new pipeline adds callbacks or mutates child hosts.
    internal static void VerifyNativeAvailable(FrameworkElement native)
    {
        if (_cleanup.ContainsKey(native) &&
            NativeCoreController.GetController(native) != null)
            throw new InvalidOperationException(
                "This native representation is already mounted. A simultaneous mount requires its own native instance.");
    }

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
        try
        {
            element.PrepareStylesheet();

            return element switch
            {
                FlowUI.WinUI.Core.IComponent component => component.RenderComponent(),
                INativeElement native => native.RenderNative(),
                _ when element.GetType() == typeof(FlowElement)
                    => ComponentPipeline.Render<Border>(element, ComponentPipeline.CreateNative<Border>),
                _ => throw new NotSupportedException(
                    $"Unsupported FlowUI element: {element.GetType().Name}")
            };
        }
        finally
        {
            element.ReleaseStylesheet();
        }
    }

    internal static void SyncChildren(
    UIContainer container,
    FrameworkElement owner,
    IChildHost host)
    {
        var presentationScope = _presentationScope ?? new object();

        var representations =
            new Dictionary<FlowElement, FrameworkElement>(
                ReferenceEqualityComparer.Instance);

        var eligibilityHandlers =
            new Dictionary<FlowElement, PropertyChangedEventHandler>(
                ReferenceEqualityComparer.Instance);

        var nativeOrder = new List<FlowElement>();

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

            nativeOrder.RemoveAll(element => ReferenceEquals(element, child));

            ExecuteCleanup(new Action[]
            {
            () => Cleanup(control),
            () => host.Remove(child, control)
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

            var control = RenderSafe(child, presentationScope);

            if (control == null) return;

            try
            {
                int nativeIndex = GetNativeIndex(index);

                host.Insert(nativeIndex, child, control);

                representations.Add(child, control);
                nativeOrder.Insert(nativeIndex, child);
            }
            catch (Exception ex)
            {
                ExecuteCleanup(new Action[]
                {
                () => throw ex,
                () => host.Remove(child, control),
                () => Cleanup(control)
                });
            }
        }

        void MoveRepresentation(FlowElement child, int targetIndex)
        {
            if (!representations.TryGetValue(child, out var control))
                return;

            int previousIndex = nativeOrder.FindIndex(
                element => ReferenceEquals(element, child));

            if (previousIndex == targetIndex)
                return;

            try
            {
                host.Move(previousIndex, targetIndex, child, control);
            }
            catch (ChildHostMoveException ex) when (ex.IsRestored)
            {
                throw;
            }
            catch (Exception moveError)
            {
                try
                {
                    RemoveRepresentation(child);
                }
                catch (Exception cleanupError)
                {
                    throw new AggregateException(
                        moveError, cleanupError).Flatten();
                }

                throw;
            }

            nativeOrder.RemoveAt(previousIndex);
            nativeOrder.Insert(targetIndex, child);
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
            var desired = container.Children.ToArray();

            var desiredSet = new HashSet<FlowElement>(
                desired, ReferenceEqualityComparer.Instance);

            var removed = eligibilityHandlers.Keys
                .Where(child => !desiredSet.Contains(child))
                .ToArray();

            var actions = new List<Action>();

            foreach (var child in removed)
                actions.Add(() => RemoveChild(child));

            foreach (var child in desired)
            {
                if (!eligibilityHandlers.ContainsKey(child))
                    actions.Add(() => SubscribeEligibility(child));

                if (!child.IsEligible)
                    actions.Add(() => RemoveRepresentation(child));
            }

            actions.Add(() =>
            {
                List<Exception>? errors = null;

                int targetIndex = 0;

                foreach (var child in desired)
                {
                    if (!representations.ContainsKey(child))
                        continue;

                    try
                    {
                        MoveRepresentation(child, targetIndex);
                    }
                    catch (Exception ex)
                    {
                        (errors ??= new()).Add(ex);
                    }

                    if (representations.ContainsKey(child))
                        targetIndex++;
                }

                if (errors != null)
                    throw new AggregateException(errors).Flatten();
            });

            foreach (var child in desired)
                actions.Add(() => SyncEligibility(child));

            ExecuteCleanup(actions);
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

                        MoveRepresentation(
                            child,
                            GetNativeIndex(e.NewStartingIndex));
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

            var entries = representations.ToArray();

            representations.Clear();
            nativeOrder.Clear();

            ExecuteCleanup(entries.SelectMany(entry =>
                new Action[]
                {
                    () => Cleanup(entry.Value),
                    () => host.Remove(entry.Key, entry.Value)
                }));
        });

        foreach (FlowElement child in container.Children)
            AddChild(child);

        container.Children.CollectionChanged += handler;
    }
}