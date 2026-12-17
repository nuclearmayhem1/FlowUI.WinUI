using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Dynamic;
using System.Linq.Expressions;
using System.Reflection;
using FlowElement = FlowUI.WinUI.Core.UIElement;
using FlowUI.WinUI.Core.Components;

namespace FlowUI.WinUI.Components;

/// <summary>
/// Provides a lightweight FlowUI component backed by a native WinUI control,
/// with optional reactive properties declared through inline native bindings.
/// </summary>
/// <remarks>
/// Inline components are intended for compositions that do not warrant a
/// dedicated component class. When declaring bindings, consider which properties
/// would naturally belong to the public interface of an equivalent dedicated
/// component. Prefer exposing meaningful component properties as reactive
/// bindings unless there is a reason to keep them native-only.
///
/// Native configurations are applied before binding initialization.
/// Explicit initial binding values are then assigned in declaration order,
/// respecting native coercion behavior. Bindings without explicit initial
/// values adopt the resulting native values.
///
/// Bound properties maintain bidirectional synchronization between the logical
/// component and its native representation.
///
/// For components requiring specialized behavior, lifecycle management or
/// greater control over synchronization, implement a dedicated component
/// using the component pipeline.
/// </remarks>
public class UI<T> : FlowElement, INativeElement, INativeConfigurable<UI<T>, T> where T : FrameworkElement, new()
{

    private readonly Dictionary<string, IBinding> _bindings
    = new(StringComparer.Ordinal);

    private interface IBinding
    {
        string Name { get; }
        object Property { get; }

        void Initialize(T native);
        void Reconcile(T native);
        void Connect(ComponentContext<T> context, Action<Action> synchronize);
        void CloneTo(UI<T> owner);
    }

    private sealed class Binding<TValue> : IBinding
    {
        private readonly PropertyInfo _member;
        private readonly UIProperty<TValue> _property;
        private bool _initialized;

        public string Name => _property.Name;
        public object Property => _property;

        public Binding(
            UI<T> owner,
            string name,
            PropertyInfo member,
            bool initialized,
            TValue value)
        {
            _member = member;
            _initialized = initialized;

            _property = owner.Property(
                name,
                value,
                onChanged: _ => _initialized = true);
        }

        public void Initialize(T native)
        {
            if (_initialized)
                _member.SetValue(native, _property.Value);
        }

        public void Reconcile(T native)
        {
            _property.Value = (TValue)_member.GetValue(native)!;
            _initialized = true;
        }

        public void Connect(
            ComponentContext<T> context,
            Action<Action> synchronize)
        {
            var native = context.Native;
            var dependencyProperty = ResolveDependencyProperty(_member);

            var unsubscribe = _property.Subscribe(() =>
                synchronize(() =>
                    _member.SetValue(native, _property.Value)));

            context.OnCleanup(unsubscribe);

            long token = native.RegisterPropertyChangedCallback(
                dependencyProperty,
                (_, _) => synchronize(() => { }));

            context.OnCleanup(() =>
                native.UnregisterPropertyChangedCallback(
                    dependencyProperty, token));
        }

        public void CloneTo(UI<T> owner)
        {
            owner._bindings.Add(Name, new Binding<TValue>(
                owner,
                Name,
                _member,
                _initialized,
                _property.Value));
        }
    }

    public override bool TryGetMember(
    GetMemberBinder binder,
    out object? result)
    {
        VerifyAccess();

        if (_bindings.TryGetValue(binder.Name, out var binding))
        {
            result = binding.Property;
            return true;
        }

        return base.TryGetMember(binder, out result);
    }

    private static PropertyInfo ResolveMember(
    Expression<Func<T, object?>> selector)
    {
        ArgumentNullException.ThrowIfNull(selector);

        Expression body = selector.Body;

        if (body is UnaryExpression conversion &&
            conversion.NodeType == ExpressionType.Convert)
        {
            body = conversion.Operand;
        }

        if (body is not MemberExpression member ||
            member.Member is not PropertyInfo property ||
            member.Expression != selector.Parameters[0] ||
            property.GetMethod?.IsPublic != true ||
            property.SetMethod?.IsPublic != true)
        {
            throw new ArgumentException(
                "A binding must select a readable and writable native property.",
                nameof(selector));
        }

        return property;
    }

    private static DependencyProperty ResolveDependencyProperty(
    PropertyInfo property)
    {
        string name = property.Name + "Property";

        const BindingFlags flags =
            BindingFlags.Public |
            BindingFlags.Static |
            BindingFlags.FlattenHierarchy;

        if (typeof(T).GetProperty(name, flags)?.GetValue(null)
            is DependencyProperty dependencyProperty)
        {
            return dependencyProperty;
        }

        if (typeof(T).GetField(name, flags)?.GetValue(null)
            is DependencyProperty dependencyField)
        {
            return dependencyField;
        }

        throw new NotSupportedException(
            $"Native property '{property.Name}' does not expose a dependency property.");
    }

    private void AddBinding(NativeBinding<T> declaration)
    {
        ArgumentNullException.ThrowIfNull(declaration);

        if (_bindings.ContainsKey(declaration.Name))
            throw new ArgumentException(
                $"Binding '{declaration.Name}' already exists.");

        if (GetType().GetMember(declaration.Name).Length != 0)
            throw new ArgumentException(
                $"Binding '{declaration.Name}' conflicts with an existing member.");

        var member = ResolveMember(declaration.Member);

        var method = typeof(UI<T>)
            .GetMethod(
                nameof(CreateBinding),
                BindingFlags.Instance | BindingFlags.NonPublic)!
            .MakeGenericMethod(member.PropertyType);

        var binding = (IBinding)method.Invoke(
            this, new object[] { declaration, member })!;

        _bindings.Add(declaration.Name, binding);
    }

    private IBinding CreateBinding<TValue>(
        NativeBinding<T> declaration,
        PropertyInfo member)
    {
        TValue value = declaration.HasInitialValue
            ? (TValue)declaration.InitialValue!
            : default!;

        return new Binding<TValue>(
            this,
            declaration.Name,
            member,
            declaration.HasInitialValue,
            value);
    }

    public UI<T> Native(Action<T> configure, params string[] properties)
    {
        AddNativeConfiguration(configure, properties);
        return this;
    }

    internal void ApplyNative(T control)
    {
        ApplyTemplateScopes(control);
        ApplyNativeConfigurations(control);
    }

    public UI() : this(null, Array.Empty<NativeBinding<T>>()) { }

    public UI(
    string? name = null,
    params NativeBinding<T>[] bindings) : base(name)
    {
        ArgumentNullException.ThrowIfNull(bindings);

        foreach (var binding in bindings)
            AddBinding(binding);
    }

    private void ConnectBindings(ComponentContext<T> context)
    {
        var native = context.Native;
        bool synchronizing = false;

        void Reconcile()
        {
            foreach (var binding in _bindings.Values)
                binding.Reconcile(native);
        }

        void Synchronize(Action update)
        {
            if (synchronizing) return;

            synchronizing = true;

            try
            {
                update();
                Reconcile();
            }
            finally
            {
                synchronizing = false;
            }
        }

        foreach (var binding in _bindings.Values)
            binding.Initialize(native);

        Reconcile();

        foreach (var binding in _bindings.Values)
            binding.Connect(context, Synchronize);
    }

    public FrameworkElement RenderNative()
    {
        if (_bindings.Count == 0)
        {
            var control = ComponentPipeline.CreateNative<T>();
            ApplyNative(control);
            return control;
        }

        return ComponentPipeline.Render<T>(
            this,
            ComponentPipeline.CreateNative<T>,
            connect: ConnectBindings);
    }

    protected override FlowElement CreateClone()
    {
        var clone = new UI<T>();

        foreach (var binding in _bindings.Values)
            binding.CloneTo(clone);

        return clone;
    }
}
