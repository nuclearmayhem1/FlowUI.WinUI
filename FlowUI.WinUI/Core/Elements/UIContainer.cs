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

public partial class UIContainer : UIElement, IEnumerable<UIElement>
{
    public UIElementCollection Children { get; }

    public virtual bool Remove(UIElement element) => Children.Remove(element);
    public virtual void Clear() => Children.Clear();

    public IEnumerator<UIElement> GetEnumerator() => Children.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public dynamic? this[string name]
    {
        get => Get(name);
        set => SetNamed(name, (object?)value);
    }

    public UIElement? Get(string name)
    {
        VerifyAccess();
        return Children.FirstOrDefault(x => x.Name == name);
    }

    public T? Get<T>(string name) where T : UIElement => Get(name) as T;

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

    protected internal virtual void ValidateDirectChildMutation() { }

    protected internal virtual void ValidateCompositionDestination(string? name) { }

    protected internal virtual bool HandleNamedAssignment(
    string name, UIElement element, Action? committed = null) => false;

    protected internal virtual bool HandleChildInsertion(
    int index, UIElement element, Action? committed = null) => false;

    protected internal virtual bool HandleChildReplacement(
        int index, UIElement element) => false;

    protected internal virtual bool HandleChildRemoval(
        int index) => false;

    protected internal virtual bool HandleChildClear() => false;

    protected internal virtual bool HandleChildMove(
        int oldIndex, int newIndex) => false;

    /// <summary>
    /// Atomically reconciles logical children with component-specific structure.
    /// </summary>
    /// <remarks>
    /// The apply callback installs the proposed component structure.
    /// The rollback callback restores the previous component structure,
    /// including after a partially completed application.
    /// The commit callback publishes component-specific notifications.
    ///
    /// Callbacks must not initiate structural mutations.
    /// Rollback must not publish notifications.
    /// Commit failures do not reverse committed changes.
    /// </remarks>
    protected void ReconcileChildren(
        IReadOnlyList<UIElement> children,
        Action apply,
        Action rollback,
        Action commit,
        UIElement? namedElement = null,
        string? assignedName = null,
        Action? committed = null)
    {
        ReconcileChildren(
            children,
            apply,
            rollback,
            commit,
            namedElement,
            assignedName,
            committed,
            authority: null);
    }

    internal void ReconcileChildren(
        IReadOnlyList<UIElement> children,
        Action apply,
        Action rollback,
        Action commit,
        UIElement? namedElement,
        string? assignedName,
        Action? committed,
        UIElement? authority)
    {
        Children.Reconcile(
            children,
            apply,
            rollback,
            commit,
            namedElement,
            assignedName,
            authority: authority,
            committed: committed);
    }

    protected void ValidateChildOwnership(UIElement element)
    => Children.ValidateOwnership(element);

    protected override UIElement CreateClone()
        => new UIContainer();

    protected internal virtual void CloneCompositionTo(UIContainer destination)
    {
        destination._constraint = _constraint;

        foreach (var child in Children)
            destination.Children.Add(child.CloneCore());
    }

    public override bool TryGetMember(GetMemberBinder binder, out object? result)
    {
        result = Get(binder.Name);
        return result != null;
    }

    public override bool TrySetMember(SetMemberBinder binder, object? value)
    {
        SetNamed(binder.Name, value);
        return true;
    }

    public override bool TryInvokeMember(InvokeMemberBinder binder, object?[]? args, out object? result)
    {
        if (binder.CallInfo.ArgumentNames.Count == 0 && args != null)
        {
            if (binder.Name == nameof(Add) && args.Length == 1)
            {
                result = Compose(() => Component.CompositionResolver.Resolve(args[0])).Element;
                return true;
            }
            if (binder.Name == nameof(Insert) && args.Length == 2 && args[0] is int index)
            {
                result = Compose(() => Component.CompositionResolver.Resolve(args[1]), index).Element;
                return true;
            }
        }
        return base.TryInvokeMember(binder, args, out result);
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

            Stylesheet.VerifyNotApplying();
            UIElementCollection.VerifyNotApplyingReconciliation();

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