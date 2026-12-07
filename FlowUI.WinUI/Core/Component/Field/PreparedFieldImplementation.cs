using System;

namespace FlowUI.WinUI.Core.Component.Field;

public abstract class PreparedFieldImplementation
{
    public Type ValueType { get; }

    private protected PreparedFieldImplementation(Type valueType) => ValueType = valueType;

    internal abstract object? CoerceValue(object? value);
    internal abstract UIElement Execute(Func<object?> read, Func<bool> canEdit,
        Action<object?> edit, ExpressionParameters parameters, Action<Action>? registerSynchronization = null);
}

public sealed class PreparedFieldImplementation<T> : PreparedFieldImplementation
{
    public Func<FieldContext<T>, UIElement> NonEditable { get; }
    public Func<FieldContext<T>, UIElement> Editable { get; }
    public Func<T, T>? Coerce { get; }

    public PreparedFieldImplementation(Func<FieldContext<T>, UIElement> nonEditable,
        Func<FieldContext<T>, UIElement> editable, Func<T, T>? coerce = null)
        : base(typeof(T))
    {
        ArgumentNullException.ThrowIfNull(nonEditable);
        ArgumentNullException.ThrowIfNull(editable);
        NonEditable = nonEditable;
        Editable = editable;
        Coerce = coerce;
    }

    internal override object? CoerceValue(object? value) => Coerce is null ? value : Coerce((T)value!);

    internal override UIElement Execute(Func<object?> read, Func<bool> canEdit,
        Action<object?> edit, ExpressionParameters parameters, Action<Action>? registerSynchronization = null)
    {
        var context = new FieldContext<T>(() => (T)read()!, canEdit, value => edit(value), parameters, registerSynchronization);
        return (canEdit() ? Editable : NonEditable)(context);
    }
}
