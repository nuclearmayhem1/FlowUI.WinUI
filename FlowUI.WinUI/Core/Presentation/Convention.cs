using System;
using System.Collections.Generic;

namespace FlowUI.WinUI.Core;

public sealed class Convention
{
    public int Order { get; }
    public Type? ComponentType { get; }
    public Type? NativeType { get; }

    public bool HasLogicalConfiguration { get; }
    public bool HasNativeConfiguration { get; }
    public string? TemplateName { get; }
    public string? NativeTag { get; }
    public bool HasPredicate { get; }
    public string Explanation { get; }

    private readonly List<object> _data = new();

    public IReadOnlyList<object> Data { get; }

    internal Convention(
        int order,
        Type? nativeType,
        string? templateName,
        bool hasPredicate,
        string explanation,
        Type? componentType = null,
        bool hasLogicalConfiguration = false,
        bool hasNativeConfiguration = true,
        string? nativeTag = null)
    {
        Order = order;
        ComponentType = componentType;
        NativeType = nativeType;
        TemplateName = templateName;
        NativeTag = nativeTag;
        HasPredicate = hasPredicate;
        Explanation = explanation;

        HasLogicalConfiguration = hasLogicalConfiguration;
        HasNativeConfiguration = hasNativeConfiguration;

        Data = _data.AsReadOnly();
    }

    public Convention AddData(object data)
    {
        ArgumentNullException.ThrowIfNull(data);

        _data.Add(data);

        return this;
    }
}