using System;

namespace FlowUI.WinUI.Core.Component.Field;

public sealed class FieldImplementation<T> : FieldImplementation
{
    private readonly Func<ExpressionParameters, PreparedFieldImplementation<T>> _prepare;

    public FieldImplementation(
        Func<FieldContext<T>, UIElement> nonEditable,
        Func<FieldContext<T>, UIElement> editable)
        : base(typeof(T))
    {
        ArgumentNullException.ThrowIfNull(nonEditable);
        ArgumentNullException.ThrowIfNull(editable);
        _prepare = _ => new PreparedFieldImplementation<T>(nonEditable, editable);
    }

    public FieldImplementation(Func<ExpressionParameters, PreparedFieldImplementation<T>> prepare)
        : base(typeof(T))
    {
        ArgumentNullException.ThrowIfNull(prepare);
        _prepare = prepare;
    }

    internal override PreparedFieldImplementation Prepare(ExpressionParameters parameters) =>
        _prepare(parameters) ?? throw new InvalidOperationException("Field implementation returned no prepared configuration.");
}
