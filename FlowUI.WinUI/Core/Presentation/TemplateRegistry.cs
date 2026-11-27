using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using FlowUI.WinUI.Templates;

namespace FlowUI.WinUI.Core;

public static class TemplateRegistry
{
    private static readonly Dictionary<(Type, string), Delegate> _templates = new();

    public static TemplateKey<T> Register<T>(string name, Action<T> configure)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(configure);

        _templates.Add((typeof(T), name), configure);

        return new TemplateKey<T>(name);
    }

    public static Action<T> Get<T>(TemplateKey<T> key)
        => Get<T>(key.Name);

    public static Action<T> Get<T>(string name)
    {
        RuntimeHelpers.RunClassConstructor(typeof(StackTemplates).TypeHandle);
        RuntimeHelpers.RunClassConstructor(typeof(TextTemplates).TypeHandle);

        if (_templates.TryGetValue((typeof(T), name), out var template))
            return (Action<T>)template;

        throw new KeyNotFoundException(
            $"Template '{name}' is not registered for {typeof(T).Name}.");
    }
}