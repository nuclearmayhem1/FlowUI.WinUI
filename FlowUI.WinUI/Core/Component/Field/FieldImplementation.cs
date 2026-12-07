using System;

namespace FlowUI.WinUI.Core.Component.Field;

public abstract class FieldImplementation
{
    public Type ValueType { get; }

    private protected FieldImplementation(Type valueType) => ValueType = valueType;

    internal abstract PreparedFieldImplementation Prepare(ExpressionParameters parameters);
}
