using System;
using System.Collections.Generic;

namespace FlowUI.WinUI.Core;

public sealed class Convention
{
    public int Order { get; }
    public Type NativeType { get; }
    public string? TemplateName { get; }
    public bool HasPredicate { get; }
    public string Explanation { get; }

    private readonly List<object> _data = new();

    public IReadOnlyList<object> Data { get; }

    internal Convention(
        int order,
        Type nativeType,
        string? templateName,
        bool hasPredicate,
        string explanation)
    {
        Order = order;
        NativeType = nativeType;
        TemplateName = templateName;
        HasPredicate = hasPredicate;
        Explanation = explanation;

        Data = _data.AsReadOnly();
    }

    public Convention AddData(object data)
    {
        ArgumentNullException.ThrowIfNull(data);

        _data.Add(data);

        return this;
    }
}