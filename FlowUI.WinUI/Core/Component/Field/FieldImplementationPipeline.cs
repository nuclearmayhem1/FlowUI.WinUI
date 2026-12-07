using System;

namespace FlowUI.WinUI.Core.Component.Field;

internal static class FieldImplementationPipeline
{
    internal static PreparedFieldImplementation Prepare(Type valueType,
        FieldImplementation? explicitImplementation = null, ExpressionParameters? parameters = null)
    {
        ArgumentNullException.ThrowIfNull(valueType);
        var implementation = explicitImplementation ?? FieldImplementationRegistry.GetDefault(valueType) ?? StandardFieldImplementations.Resolve(valueType) ??
            throw new InvalidOperationException($"No field implementation is available for type '{valueType}'. Create a representation using FieldImplementation<T> and supply it explicitly or register it through FieldImplementationRegistry.");
        if (implementation.ValueType != valueType)
            throw new InvalidOperationException($"Field implementation for '{implementation.ValueType}' cannot represent '{valueType}'.");
        return ReactiveEffect.Untracked(() => implementation.Prepare(parameters ?? ExpressionParameters.Empty));
    }

    internal static object? Coerce(PreparedFieldImplementation prepared, object? value)
    {
        ValidateValue(prepared.ValueType, value);
        var result = ReactiveEffect.Untracked(() => prepared.CoerceValue(value));
        ValidateValue(prepared.ValueType, result);
        return result;
    }

    private static void ValidateValue(Type type, object? value)
    {
        var underlying = Nullable.GetUnderlyingType(type);
        if (value is null ? type.IsValueType && underlying is null : !(underlying ?? type).IsInstanceOfType(value))
            throw new ArgumentException($"Invalid field value for '{type}'.", nameof(value));
    }

    internal static UIElement Execute(PreparedFieldImplementation prepared,
        Func<object?> read, Func<bool> canEdit, Action<object?> edit, ExpressionParameters? parameters = null, Action<Action>? registerSynchronization = null)
    {
        ArgumentNullException.ThrowIfNull(prepared);
        ArgumentNullException.ThrowIfNull(read);
        ArgumentNullException.ThrowIfNull(canEdit);
        ArgumentNullException.ThrowIfNull(edit);
        var result = prepared.Execute(read, canEdit, edit, parameters ?? ExpressionParameters.Empty, registerSynchronization) ??
            throw new InvalidOperationException("Field implementation returned no presentation.");
        result.VerifyAccess();
        if (result.OwnershipParent != null)
            throw new LogicalContractException("Field presentation already has a logical owner.");
        return result;
    }
}
