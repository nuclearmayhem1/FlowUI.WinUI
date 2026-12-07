using System;

namespace FlowUI.WinUI.Core.Component.Field;

public sealed class FieldContext<T>
{
    public ExpressionParameters Parameters { get; }
    private readonly Func<T> _read;
    private readonly Func<bool> _canEdit;
    private readonly Action<T> _edit;
    private readonly Action<Action>? _registerSynchronization;

    internal FieldContext(Func<T> read, Func<bool> canEdit, Action<T> edit, ExpressionParameters parameters, Action<Action>? registerSynchronization = null)
    {
        Parameters = parameters;
        _read = read;
        _canEdit = canEdit;
        _edit = edit;
        _registerSynchronization = registerSynchronization;
    }

    public void Synchronize(Action synchronize)
    {
        ArgumentNullException.ThrowIfNull(synchronize);
        synchronize();
        _registerSynchronization?.Invoke(synchronize);
    }

    public T Value => _read();
    public bool CanEdit => _canEdit();

    public T Edit(T value)
    {
        if (CanEdit)
            _edit(value);
        return _read();
    }
}
