using FlowUI.WinUI.Components;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Specialized;

namespace FlowUI.WinUI.Core;

public class UIContainer : UIElement, IEnumerable<UIElement>
{
    public UIElementCollection Children { get; }

    public UIContainer Add(UIElement element)
    {
        Children.Add(element);
        return this;
    }
    public bool Remove(UIElement element) => Children.Remove(element);
    public void Clear() => Children.Clear();

    public IEnumerator<UIElement> GetEnumerator() => Children.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public UIElement? this[string name]
    {
        get
        {
            VerifyAccess();

            return Children.FirstOrDefault(x => x.Name == name);
        }
        set
        {
            ArgumentNullException.ThrowIfNull(value);

            Children.SetNamedElement(name, value);
        }
    }

    public UIContainer(string? name = null) : base(name)
    {
        Children = new(this);
    }

    /// <summary>
    /// Validates whether a child may be inserted into this container.
    /// </summary>
    /// <remarks>
    /// Validation must be side-effect-free.
    /// Throw an exception to reject the operation.
    /// </remarks>
    protected internal virtual void ValidateChild(
        UIElement child,
        UIElement? replacing = null)
    { }

    protected override UIElement CreateClone()
        => new UIContainer();

    internal void CloneCompositionTo(UIContainer destination)
    {
        destination._constraint = _constraint;

        foreach (var child in Children)
            destination.Add(child.CloneCore());
    }

    public override bool TryGetMember(GetMemberBinder binder, out object? result)
    {
        result = this[binder.Name];
        return result != null;
    }

    public override bool TrySetMember(SetMemberBinder binder, object? value)
    {
        VerifyAccess();

        if (value is not UIElement element)
            throw new ArgumentException("Value must be a UIElement");

        this[binder.Name] = element;

        return true;
    }

    private Func<IReadOnlyList<UIElement>, int, int, bool>? _constraint;

    /// <summary>
    /// Determines container eligibility using its logical children,
    /// eligible child count and total child count.
    /// A null constraint defaults to true.
    /// </summary>
    /// <remarks>
    /// Constraints are evaluated after child eligibility is determined
    /// and only when the container predicate succeeds.
    /// Constraints must be side-effect-free and execute synchronously.
    /// They must not mutate the logical tree or trigger conditional evaluation.
    /// </remarks>
    public Func<IReadOnlyList<UIElement>, int, int, bool>? Constraint
    {
        get => _constraint;
        set
        {
            VerifyAccess();

            if (_constraint == value) return;

            var previous = _constraint;
            _constraint = value;

            EvaluateIfMounted(
                rollback: () => _constraint = previous,
                commit: () => OnPropertyChanged(nameof(Constraint)));
        }
    }

    public bool EvaluateConstraint(int eligible, int total)
        => Constraint?.Invoke(Children, eligible, total) ?? true;

}