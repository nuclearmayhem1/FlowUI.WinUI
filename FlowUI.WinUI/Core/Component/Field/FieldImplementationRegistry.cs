using System;
using System.Collections.Generic;

namespace FlowUI.WinUI.Core.Component.Field;

public static class FieldImplementationRegistry
{
    private static readonly object _sync = new();
    private static readonly Dictionary<Type, FieldImplementation> _defaults = new();

    public static void SetDefault(FieldImplementation implementation)
    {
        ArgumentNullException.ThrowIfNull(implementation);
        lock (_sync)
            _defaults[implementation.ValueType] = implementation;
    }

    public static FieldImplementation? GetDefault(Type valueType)
    {
        ArgumentNullException.ThrowIfNull(valueType);
        lock (_sync)
            return _defaults.TryGetValue(valueType, out var implementation) ? implementation : null;
    }

    public static bool RemoveDefault(Type valueType)
    {
        ArgumentNullException.ThrowIfNull(valueType);
        lock (_sync)
            return _defaults.Remove(valueType);
    }
}
