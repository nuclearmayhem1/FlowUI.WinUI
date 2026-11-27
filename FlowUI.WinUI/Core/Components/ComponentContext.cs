using FlowUI.WinUI.Rendering;
using Microsoft.UI.Xaml;
using System;

namespace FlowUI.WinUI.Core;

public sealed class ComponentContext<TNative>
    where TNative : FrameworkElement
{
    private readonly UIElement _owner;
    private bool _disposed;
    private int _synchronizationDepth;

    public TNative Native { get; }

    public bool IsSynchronizing => _synchronizationDepth > 0;

    internal ComponentContext(UIElement owner, TNative native)
    {
        _owner = owner;
        Native = native;

        WinUIRenderer.RegisterNativeCleanup(
            Native, () => _disposed = true);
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