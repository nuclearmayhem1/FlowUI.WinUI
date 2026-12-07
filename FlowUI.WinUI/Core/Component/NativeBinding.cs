using Microsoft.UI.Xaml;
using System;
using System.Linq.Expressions;

namespace FlowUI.WinUI.Core.Components;

public sealed class NativeBinding<T>
    where T : FrameworkElement
{
    public string Name { get; }
    public Expression<Func<T, object?>> Member { get; }

    public bool HasInitialValue { get; }
    public object? InitialValue { get; }

    public NativeBinding(
        string name,
        Expression<Func<T, object?>> member)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(member);

        Name = name;
        Member = member;
    }

    public NativeBinding(
        string name,
        Expression<Func<T, object?>> member,
        object? initialValue) : this(name, member)
    {
        HasInitialValue = true;
        InitialValue = initialValue;
    }

    public static implicit operator NativeBinding<T>(
        (string Name, Expression<Func<T, object?>> Member) binding)
        => new(binding.Name, binding.Member);

    public static implicit operator NativeBinding<T>(
        (string Name, Expression<Func<T, object?>> Member, object? Value) binding)
        => new(binding.Name, binding.Member, binding.Value);
}