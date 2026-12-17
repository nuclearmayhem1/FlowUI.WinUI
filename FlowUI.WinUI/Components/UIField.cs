using System;
using System.Collections.Generic;
using System.Linq;
using FlowUI.WinUI.Core.Component.Solution;
using FlowUI.WinUI.Core.Component;
using FlowUI.WinUI.Core.Component.Field;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace FlowUI.WinUI.Core;

public class UIField : Component<UIField, ContentControl>
{
    public Type ValueType { get; }
    public ExpressionParameters Parameters { get; }
    public FieldImplementation? Implementation { get; }
    private readonly PreparedFieldImplementation? _prepared;
    private readonly UIProperty<object?> _value;
    private readonly UIProperty<bool> _canEdit;
    private UIElement? _presentation;
    private ComponentContext<ContentControl>? _context;
    private List<Action>? _synchronizers;
    private object? _generation;
    private readonly bool _rankThree;
    private Array? _representedArray;

    public object? Value { get => _value.Value; set => _value.Value = value; }
    public bool CanEdit { get => _canEdit.Value; set => _canEdit.Value = value; }
    public Action<object?>? OnEdited { get; set; }

    public UIField() : this(typeof(object), null, null, null, null, true, true) { }
    public UIField(object value, string? name = null, FieldImplementation? implementation = null)
        : this(value?.GetType() ?? throw new ArgumentNullException(nameof(value)), value, name, implementation) { }
    public UIField(Type valueType, object? value, string? name = null, FieldImplementation? implementation = null)
        : this(valueType, value, name, implementation, null, true, false) { }

    internal UIField(Type valueType, object? value, string? name, FieldImplementation? implementation,
        ExpressionParameters? parameters, bool canEdit = true, bool placeholder = false) : base(name)
    {
        ArgumentNullException.ThrowIfNull(valueType);
        ValueType = valueType;
        Parameters = parameters ?? ExpressionParameters.Empty;
        Implementation = implementation;
        _rankThree = !placeholder && implementation == null && valueType.IsArray && valueType.GetArrayRank() == 3;
        // Collection-valued fields retain their logical value until the collection integration batch.
        if (!placeholder && (implementation != null || !IsCollectionType(valueType)))
            _prepared = FieldImplementationPipeline.Prepare(valueType, implementation, Parameters);
        _value = Property<object?>(nameof(Value), value, validate: AcceptsValue,
            coerce: v => _prepared == null ? v : FieldImplementationPipeline.Coerce(_prepared, v),
            onChanged: _ => Synchronize());
        _canEdit = Property(nameof(CanEdit), canEdit, onChanged: _ => Rebuild());
        Rebuild();
    }

    private static bool IsCollectionType(Type type) => type != typeof(string) &&
        typeof(System.Collections.IEnumerable).IsAssignableFrom(type);

    private bool AcceptsValue(object? value)
    {
        var underlying = Nullable.GetUnderlyingType(ValueType);
        return value == null ? !ValueType.IsValueType || underlying != null : (underlying ?? ValueType).IsInstanceOfType(value);
    }

    internal void NotifyValueChanged() => _value.NotifyValueChanged();

    public void SetFromUI(object? value)
    {
        VerifyAccess();
        if (!CanEdit || !AcceptsValue(value)) return;
        var previous = Value;
        Value = value;
        var committed = Value;
        if (!Equals(previous, committed)) OnEdited?.Invoke(committed);
    }

    private void Synchronize()
    {
        if (_rankThree && !ReferenceEquals(Value, _representedArray)) { Rebuild(); return; }
        var callbacks = _synchronizers;
        if (callbacks == null) return;
        foreach (var callback in callbacks.ToArray())
        {
            if (!ReferenceEquals(callbacks, _synchronizers)) break;
            callback();
        }
    }

    private void Rebuild()
    {
        if (_prepared == null && !_rankThree) return;
        _generation = null;
        _synchronizers = null;
        if (_presentation != null)
        {
            if (_context != null)
            {
                _context.Native.Content = null;
                _context.UnmountSubroot(_presentation);
            }
            ReleaseSubroot(_presentation);
            _presentation = null;
        }
        var generation = new object();
        var callbacks = new List<Action>();
        var editable = CanEdit;
        _generation = generation;
        try
        {
            var presentation = _rankThree ? BuildRankThree(generation, callbacks) : FieldImplementationPipeline.Execute(_prepared!, () => Value,
                () => ReferenceEquals(_generation, generation) && editable && CanEdit,
                v => { if (ReferenceEquals(_generation, generation)) SetFromUI(v); }, Parameters, callbacks.Add);
            if (presentation != null) AcquireSubroot(presentation);
            _presentation = presentation;
            _synchronizers = callbacks;
        }
        catch (Exception error) when (!LogicalContractException.IsPresent(error) && error is not AggregateException)
        {
            _generation = null;
            var presentation = LogicalErrorPolicy.Resolve("Field representation failed", error);
            if (presentation != null) { AcquireSubroot(presentation); _presentation = presentation; }
        }
        MountPresentation();
    }

    private UIElement? BuildRankThree(object generation, List<Action> callbacks)
    {
        _representedArray = Value as Array;
        if (_representedArray is not { } array) return null;
        var structure = SolutionNormalizer.Normalize(array, ValueType);
        var solution = SolutionResolver.Resolve(structure, null);
        var prepared = FieldImplementationPipeline.Prepare(ValueType.GetElementType()!, null, Parameters);
        bool Active() => ReferenceEquals(_generation, generation) && ReferenceEquals(Value, array) && CanEdit;
        var context = new SolutionContext(structure, 0, !CanEdit, null, (member, explicitSolution) =>
        {
            if (explicitSolution != null)
                return SolutionPipeline.Solve(member.Value, member.DeclaredType, explicitSolution);
            var indices = member.Coordinates.Select((coordinate, axis) => coordinate + array.GetLowerBound(axis)).ToArray();
            return FieldImplementationPipeline.Execute(prepared,
                () => array.GetValue(indices), Active,
                value =>
                {
                    if (!Active()) return;
                    var committed = FieldImplementationPipeline.Coerce(prepared, value);
                    if (Equals(array.GetValue(indices), committed)) return;
                    array.SetValue(committed, indices);
                    NotifyValueChanged();
                    OnEdited?.Invoke(array);
                }, Parameters, callbacks.Add);
        }, Parameters);
        return solution.Execute(context);
    }

    private void MountPresentation()
    {
        if (_context == null || _presentation == null) return;
        var native = _context.MountSubroot(_presentation);
        try { _context.Native.Content = native; }
        catch { _context.UnmountSubroot(_presentation); throw; }
    }

    protected override ContentControl Create()
        => ComponentPipeline.CreateNative<ContentControl>(native =>
        {
            native.Padding = new Thickness(0);
            native.BorderThickness = new Thickness(0);
            native.HorizontalContentAlignment = HorizontalAlignment.Stretch;
            native.VerticalContentAlignment = VerticalAlignment.Stretch;
        });

    protected override void Configure(ComponentContext<ContentControl> context)
    {
        _context = context;
        context.OnCleanup(() =>
        {
            if (ReferenceEquals(_context, context)) _context = null;
            context.Native.Content = null;
        });
        MountPresentation();
    }

    protected override UIElement CreateClone() => new UIField(ValueType, Value, null, Implementation, Parameters, CanEdit, _prepared == null && ValueType == typeof(object)) { OnEdited = OnEdited };
}
