using FlowUI.WinUI.Rendering;
using Microsoft.UI.Xaml;
using System;
using System.Collections.Generic;

namespace FlowUI.WinUI.Core;

public sealed class ComponentContext<TNative>
    where TNative : FrameworkElement
{
    private readonly UIElement _owner;
    private readonly object? _presentationScope;
    private bool _disposed;
    private int _synchronizationDepth;

    private Dictionary<UIElement, FrameworkElement?>? _subroots;

    public TNative Native { get; }

    public bool IsSynchronizing => _synchronizationDepth > 0;

    internal ComponentContext(UIElement owner, TNative native)
    {
        _owner = owner;
        _presentationScope = WinUIRenderer.CurrentPresentationScope;
        Native = native;

        WinUIRenderer.RegisterNativeCleanup(
            Native, () => _disposed = true);

        WinUIRenderer.RegisterNativeCleanup(
            Native, CleanupSubroots);
    }

    private void VerifyAccess()
    {
        if (_disposed)
            throw new ObjectDisposedException(
                nameof(ComponentContext<TNative>));

        _owner.VerifyAccess();

        if (!Native.DispatcherQueue.HasThreadAccess)
            throw new InvalidOperationException(
                "Component context must be accessed on its owning UI thread.");
    }

    public FrameworkElement MountSubroot(UIElement root)
    {
        ArgumentNullException.ThrowIfNull(root);

        VerifyAccess();

        if (!ReferenceEquals(root.SubrootOwner, _owner))
            throw new InvalidOperationException(
                "The root does not belong to this component.");

        var subroots = _subroots ??=
            new(ReferenceEqualityComparer.Instance);

        if (!subroots.TryAdd(root, null))
            throw new InvalidOperationException(
                "The subroot is already mounted or mounting.");

        try
        {
            var presentation =
                WinUIRenderer.MountSubroot(root, _owner, _presentationScope);

            if (_disposed)
            {
                var error = new ObjectDisposedException(
                    nameof(ComponentContext<TNative>));

                try
                {
                    WinUIRenderer.UnmountSubroot(
                        presentation, _owner, automatic: true);
                }
                catch (Exception cleanupError)
                {
                    throw new AggregateException(
                        error, cleanupError).Flatten();
                }

                throw error;
            }

            subroots[root] = presentation;

            return presentation;
        }
        catch
        {
            subroots.Remove(root);
            throw;
        }
    }

    public void UnmountSubroot(UIElement root)
    {
        ArgumentNullException.ThrowIfNull(root);

        VerifyAccess();

        if (!ReferenceEquals(root.SubrootOwner, _owner))
            throw new InvalidOperationException(
                "The root does not belong to this component.");

        if (_subroots == null ||
            !_subroots.TryGetValue(root, out var presentation))
            return;

        if (presentation == null)
            throw new InvalidOperationException(
                "The subroot is currently mounting.");

        Stylesheet.VerifyNotApplying();
        UIElementCollection.VerifyNotApplyingReconciliation();

        _subroots.Remove(root);

        WinUIRenderer.UnmountSubroot(presentation, _owner);
    }

    private void CleanupSubroots()
    {
        if (_subroots == null) return;

        var subroots = _subroots;
        _subroots = null;

        List<Exception>? errors = null;

        foreach (var presentation in subroots.Values)
        {
            if (presentation == null) continue;

            try
            {
                WinUIRenderer.UnmountSubroot(
                    presentation, _owner, automatic: true);
            }
            catch (Exception ex)
            {
                (errors ??= new()).Add(ex);
            }
        }

        subroots.Clear();

        if (errors != null)
            throw new AggregateException(errors).Flatten();
    }

    public void Bind<T>(
        UIProperty<T> property,
        Action<TNative, T> configure)
    {
        ArgumentNullException.ThrowIfNull(property);
        ArgumentNullException.ThrowIfNull(configure);

        VerifyAccess();

        if (!ReferenceEquals(property.Owner, _owner))
            throw new InvalidOperationException(
                "A component binding must target its own property.");

        void Update()
        {
            _synchronizationDepth++;

            try
            {
                ReactiveEffect.Untracked(
                    () => configure(Native, property.Value));
            }
            finally
            {
                _synchronizationDepth--;
            }
        }

        var unsubscribe = property.Subscribe(Update);

        OnCleanup(unsubscribe);

        Update();
    }

    public void React(Action<TNative> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        VerifyAccess();

        var effect = new ReactiveEffect(() => configure(Native));

        OnCleanup(effect.Dispose);

        effect.Run();
    }

    public void Subscribe(Action subscribe, Action unsubscribe)
    {
        ArgumentNullException.ThrowIfNull(subscribe);
        ArgumentNullException.ThrowIfNull(unsubscribe);

        OnCleanup(unsubscribe);

        subscribe();
    }

    public void OnCleanup(Action cleanup)
    {
        ArgumentNullException.ThrowIfNull(cleanup);

        VerifyAccess();

        WinUIRenderer.RegisterNativeCleanup(Native, cleanup);
    }
}