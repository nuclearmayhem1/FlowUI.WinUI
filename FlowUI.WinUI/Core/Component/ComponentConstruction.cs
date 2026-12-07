using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;

namespace FlowUI.WinUI.Core.Component;

internal static class ComponentConstruction
{
    private static readonly ConcurrentDictionary<Type, ConstructorInfo> _constructors = new();

    internal static void Validate(Type type)
    {
        if (!type.IsAbstract && type.IsVisible) GetConstructor(type);
    }

    private static ConstructorInfo GetConstructor(Type type) => _constructors.GetOrAdd(type, static type =>
    {
        var candidates = type.GetConstructors()
            .Where(c => c.GetParameters().All(p => p.IsOptional && !p.IsDefined(typeof(ParamArrayAttribute), false)))
            .OrderBy(c => c.GetParameters().Length).ToArray();
        if (candidates.Length == 0 || (candidates.Length > 1 && candidates[0].GetParameters().Length == candidates[1].GetParameters().Length))
            throw new LogicalContractException($"'{type}' requires an unambiguous public unconfigured constructor.");
        return candidates[0];
    });

    internal static UIElement Create(Type type)
    {
        if (type.IsAbstract || type.ContainsGenericParameters)
            throw new InvalidOperationException($"Cannot construct an unconfigured '{type}'.");
        var constructor = GetConstructor(type);
        try
        {
            return (UIElement)constructor.Invoke(constructor.GetParameters().Select(_ => Type.Missing).ToArray());
        }
        catch (TargetInvocationException error) when (error.InnerException != null)
        {
            ExceptionDispatchInfo.Capture(error.InnerException).Throw();
            throw;
        }
    }
}
