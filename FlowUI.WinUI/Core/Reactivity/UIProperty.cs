using System;
using System.Collections.Generic;

namespace FlowUI.WinUI.Core;

public sealed class UIProperty<T>
{
    private readonly UIElement _owner;
    private readonly Func<T, bool>? _validate;
    private readonly Func<T, T>? _coerce;
    private readonly Action<T>? _onChanged;

    private T _value;

    private event Action? Changed;

    public string Name { get; }

    internal UIElement Owner => _owner;

    internal UIProperty(
        UIElement owner,
        string name,
        T value,
        Func<T, bool>? validate = null,
        Func<T, T>? coerce = null,
        Action<T>? onChanged = null)
    {
        _owner = owner;
        Name = name;

        _validate = validate;
        _coerce = coerce;
        _onChanged = onChanged;

        _value = PrepareValue(value);
    }

    public T Value
    {
        get
        {
            _owner.VerifyAccess();

            ReactiveEffect.Track(this, Subscribe);

            return _value;
        }
        set
        {
            _owner.VerifyAccess();

            value = PrepareValue(value);

            if (EqualityComparer<T>.Default.Equals(_value, value))
                return;

            ReactiveEffect.VerifyWriteAccess();

            _value = value;

            NotifyChanged();
        }
    }

    private T PrepareValue(T value)
    {
        return ReactiveEffect.Untracked(() =>
        {
            if (_validate?.Invoke(value) == false)
                throw new ArgumentException(
                    $"Invalid value for property '{Name}'.",
                    nameof(value));

            return _coerce != null ? _coerce(value) : value;
        });
    }

    public void Coerce()
    {
        _owner.VerifyAccess();

        Value = _value;
    }

    internal void NotifyValueChanged()
    {
        _owner.VerifyAccess();
        ReactiveEffect.VerifyWriteAccess();

        NotifyChanged();
    }

    internal Action Subscribe(Action callback)
    {
        _owner.VerifyAccess();

        ArgumentNullException.ThrowIfNull(callback);

        Changed += callback;

        return () => Changed -= callback;
    }

    private void NotifyChanged()
    {
        List<Exception>? errors = null;

        try
        {
            _onChanged?.Invoke(_value);
        }
        catch (Exception ex)
        {
            (errors ??= new()).Add(ex);
        }

        var handlers = Changed;

        if (handlers != null)
        {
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
        }

        try
        {
            _owner.NotifyPropertyChanged(Name);
        }
        catch (Exception ex)
        {
            (errors ??= new()).Add(ex);
        }

        if (errors != null)
            throw new AggregateException(errors).Flatten();
    }
}