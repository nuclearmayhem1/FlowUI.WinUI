using System;
using System.Collections.Generic;

namespace FlowUI.WinUI.Core;

public class UIState<T>
{
    private T _value;

    private event Action? Changed;

    private int? _owningThread;

    public UIState(T value) => _value = value;

    public T Value
    {
        get
        {
            ReactiveEffect.Track(this, Subscribe);
            return _value;
        }
        set
        {
            VerifyAccess();

            if (EqualityComparer<T>.Default.Equals(_value, value))
                return;

            ReactiveEffect.VerifyWriteAccess();

            _value = value;

            NotifyChanged();
        }
    }

    private void VerifyAccess()
    {
        if (_owningThread != null &&
            _owningThread != Environment.CurrentManagedThreadId)
            throw new InvalidOperationException(
                "UIState must be accessed on its owning thread.");
    }

    private Action Subscribe(Action callback)
    {
        VerifyAccess();

        _owningThread ??= Environment.CurrentManagedThreadId;

        Changed += callback;

        return () =>
        {
            Changed -= callback;

            if (Changed == null)
                _owningThread = null;
        };
    }

    private void NotifyChanged()
    {
        var handlers = Changed;

        if (handlers == null) return;

        List<Exception>? errors = null;

        foreach (Action handler in handlers.GetInvocationList())
        {
            try
            {
                handler();
            }
            catch (Exception ex)
            {
                (errors ??= new()).Add(ex);
            }
        }

        if (errors != null)
            throw new AggregateException(errors).Flatten();
    }
}