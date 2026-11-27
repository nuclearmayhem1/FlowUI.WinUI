using System;
using System.Collections.Generic;

namespace FlowUI.WinUI.Core;

public sealed class ReactiveEffect : IDisposable
{
    [ThreadStatic]
    private static ReactiveEffect? _current;

    [ThreadStatic]
    private static int _executionDepth;

    private readonly Action _action;

    private readonly Dictionary<object, Action> _subscriptions =
        new(ReferenceEqualityComparer.Instance);

    private readonly HashSet<object> _dependencies =
        new(ReferenceEqualityComparer.Instance);

    private bool _running;
    private bool _disposed;

    public ReactiveEffect(Action action) => _action = action;

    internal static void Track(
        object source,
        Func<Action, Action> subscribe)
    {
        var effect = _current;

        if (effect == null || effect._disposed) return;

        effect._dependencies.Add(source);

        if (!effect._subscriptions.ContainsKey(source))
            effect._subscriptions.Add(source, subscribe(effect.Run));
    }

    internal static void VerifyWriteAccess()
    {
        if (_executionDepth > 0)
            throw new InvalidOperationException(
                "State mutation during reactive execution is not supported.");
    }

    public static void Untracked(Action action)
    {
        ArgumentNullException.ThrowIfNull(action);

        var previous = _current;
        _current = null;

        try
        {
            action();
        }
        finally
        {
            _current = previous;
        }
    }

    public static T Untracked<T>(Func<T> action)
    {
        ArgumentNullException.ThrowIfNull(action);

        var previous = _current;
        _current = null;

        try
        {
            return action();
        }
        finally
        {
            _current = previous;
        }
    }

    public void Run()
    {
        if (_disposed) return;

        if (_running)
            throw new InvalidOperationException(
                "Recursive reactive execution is not supported.");

        var previous = _current;

        _running = true;
        _current = this;
        _executionDepth++;
        _dependencies.Clear();

        try
        {
            _action();
        }
        finally
        {
            _current = previous;
            _executionDepth--;
            _running = false;

            foreach (var source in new List<object>(_subscriptions.Keys))
            {
                if (_dependencies.Contains(source)) continue;

                _subscriptions[source]();
                _subscriptions.Remove(source);
            }
        }
    }

    public void Dispose()
    {
        if (_disposed) return;

        _disposed = true;

        foreach (var unsubscribe in _subscriptions.Values)
            unsubscribe();

        _subscriptions.Clear();
        _dependencies.Clear();
    }
}