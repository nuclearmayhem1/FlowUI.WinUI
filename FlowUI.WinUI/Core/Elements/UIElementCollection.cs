using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using FlowUI.WinUI.Core.Component.Collection;

namespace FlowUI.WinUI.Core;

public class UIElementCollection : ObservableCollection<UIElement>
{
    private readonly UIContainer _owner;

    public UIElementCollection(UIContainer owner) => _owner = owner;

    private void VerifyStructuralAuthority(UIElement? authority = null)
    {
        if (_owner.SubrootOwner != null &&
            !ReferenceEquals(_owner.SubrootOwner, authority))
            throw new LogicalContractException(
                "Structural mutations of owned roots require component authorization.");
    }

    internal void PrevalidateComposition(int? index, string? name)
    {
        _owner.VerifyAccess();
        ConditionalEvaluator.VerifyNotEvaluating();
        Stylesheet.VerifyNotApplying();
        VerifyNotPublishing();
        VerifyStructuralAuthority();
        if (index is int i && (i < 0 || i > Count))
            throw new ArgumentOutOfRangeException(nameof(index));
        _owner.ValidateCompositionDestination(name);
    }

    internal void SetNamedElement(string name, UIElement element, Action? committed = null)
    {
        _owner.VerifyAccess();
        ConditionalEvaluator.VerifyNotEvaluating();
        Stylesheet.VerifyNotApplying();
        VerifyNotPublishing();
        VerifyStructuralAuthority();

        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(element);

        if (_owner.HandleNamedAssignment(name, element, committed))
            return;

        _owner.ValidateDirectChildMutation();

        var existing = _owner[name];

        if (ReferenceEquals(existing, element)) { committed?.Invoke(); return; }

        ValidateOwnership(element);
        ValidateName(name, existing);
        _owner.ValidateChild(element, existing);

        var previousName = element.Name;
        bool nameChanged = previousName != name;

        int index = existing != null
            ? IndexOf(existing)
            : Count;

        var version = element.OwnershipVersion;
        var existingVersion = existing?.OwnershipVersion ?? 0;

        element.SetNameSilently(name);

        if (existing != null)
        {
            Items[index] = element;
            existing.LogicalParent = null;
        }
        else
        {
            Items.Insert(index, element);
        }

        element.LogicalParent = _owner;

        _owner.EvaluateIfMounted(
            rollback: () =>
            {
                if (existing != null)
                {
                    Items[index] = existing;
                    existing.RestoreOwnership(_owner, existingVersion);
                }
                else
                {
                    Items.RemoveAt(index);
                }

                element.RestoreOwnership(null, version);
                element.SetNameSilently(previousName);
            },
            commit: () =>
            {
                committed?.Invoke();
                List<Exception>? errors = null;

                try
                {
                    PublishMutation(
                        existing != null
                            ? new NotifyCollectionChangedEventArgs(
                                NotifyCollectionChangedAction.Replace,
                                element, existing, index)
                            : new NotifyCollectionChangedEventArgs(
                                NotifyCollectionChangedAction.Add,
                                element, index),
                        existing == null);
                }
                catch (Exception ex)
                {
                    (errors ??= new()).Add(ex);
                }

                if (nameChanged)
                {
                    try
                    {
                        element.NotifyNameChanged();
                    }
                    catch (Exception ex)
                    {
                        (errors ??= new()).Add(ex);
                    }
                }

                if (errors != null)
                    throw new AggregateException(errors).Flatten();
            });
    }

    public override event NotifyCollectionChangedEventHandler? CollectionChanged;

    protected override event PropertyChangedEventHandler? PropertyChanged;

    private bool _isPublishing;

    private bool _isReconciling;

    [ThreadStatic]
    private static bool _isApplyingReconciliation;

    internal static void VerifyNotApplyingReconciliation()
    {
        if (_isApplyingReconciliation)
            throw new LogicalContractException(
                "Structural mutations during reconciliation callbacks are not supported.");
    }

    private void VerifyNotPublishing()
    {

        VerifyNotApplyingReconciliation();

        if (_isPublishing)
            throw new LogicalContractException(
                "Collection mutations during notification publication are not supported.");

        if (_isReconciling)
            throw new LogicalContractException(
                "Collection mutations during reconciliation are not supported.");
    }

    protected override void OnCollectionChanged(
    NotifyCollectionChangedEventArgs e)
    {
        var handlers = CollectionChanged;

        if (handlers == null) return;

        List<Exception>? errors = null;

        using (BlockReentrancy())
        {
            foreach (NotifyCollectionChangedEventHandler handler
                in handlers.GetInvocationList())
            {
                try
                {
                    handler(this, e);
                }
                catch (Exception ex)
                {
                    (errors ??= new()).Add(ex);
                }
            }
        }

        if (errors != null)
            throw new AggregateException(errors);
    }

    protected override void OnPropertyChanged(
        PropertyChangedEventArgs e)
    {
        var handlers = PropertyChanged;

        if (handlers == null) return;

        List<Exception>? errors = null;

        foreach (PropertyChangedEventHandler handler
            in handlers.GetInvocationList())
        {
            try
            {
                handler(this, e);
            }
            catch (Exception ex)
            {
                (errors ??= new()).Add(ex);
            }
        }

        if (errors != null)
            throw new AggregateException(errors);
    }

    private void PublishMutation(
        NotifyCollectionChangedEventArgs args,
        bool countChanged)
    {
        List<Exception>? errors = null;

        void Publish(Action notification)
        {
            try
            {
                notification();
            }
            catch (Exception ex)
            {
                (errors ??= new()).Add(ex);
            }
        }

        _isPublishing = true;

        try
        {
            if (countChanged)
                Publish(() => OnPropertyChanged(
                    new PropertyChangedEventArgs(nameof(Count))));

            Publish(() => OnPropertyChanged(
                new PropertyChangedEventArgs("Item[]")));

            Publish(() => OnCollectionChanged(args));
        }
        finally
        {
            _isPublishing = false;
        }

        if (errors != null)
            throw new AggregateException(errors).Flatten();
    }

    protected override void InsertItem(int index, UIElement item) => InsertCommitted(index, item);

    internal void InsertCommitted(int index, UIElement item, Action? committed = null)
    {
        _owner.VerifyAccess();
        ConditionalEvaluator.VerifyNotEvaluating();
        Stylesheet.VerifyNotApplying();
        VerifyNotPublishing();
        VerifyStructuralAuthority();

        ArgumentNullException.ThrowIfNull(item);

        if (index < 0 || index > Count)
            throw new ArgumentOutOfRangeException(nameof(index));

        if (_owner.HandleChildInsertion(index, item, committed))
            return;

        _owner.ValidateDirectChildMutation();

        Validate(item);
        item.VerifyAccess();

        var version = item.OwnershipVersion;

        Items.Insert(index, item);
        item.LogicalParent = _owner;

        _owner.EvaluateIfMounted(
            rollback: () =>
            {
                Items.RemoveAt(index);
                item.RestoreOwnership(null, version);
            },
            commit: () =>
            {
                committed?.Invoke();
                PublishMutation(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, item, index), true);
            });
    }

    protected override void SetItem(int index, UIElement item)
    {
        _owner.VerifyAccess();
        ConditionalEvaluator.VerifyNotEvaluating();
        Stylesheet.VerifyNotApplying();
        VerifyNotPublishing();
        VerifyStructuralAuthority();

        ArgumentNullException.ThrowIfNull(item);

        if (index < 0 || index >= Count)
            throw new ArgumentOutOfRangeException(nameof(index));

        if (_owner.HandleChildReplacement(index, item))
            return;

        _owner.ValidateDirectChildMutation();

        var previous = this[index];

        if (ReferenceEquals(previous, item)) return;

        Validate(item, previous);
        item.VerifyAccess();
        previous.VerifyAccess();

        var previousVersion = previous.OwnershipVersion;
        var itemVersion = item.OwnershipVersion;

        Items[index] = item;

        previous.LogicalParent = null;
        item.LogicalParent = _owner;

        _owner.EvaluateIfMounted(
            rollback: () =>
            {
                Items[index] = previous;

                previous.RestoreOwnership(_owner, previousVersion);
                item.RestoreOwnership(null, itemVersion);
            },
            commit: () => PublishMutation(
                new NotifyCollectionChangedEventArgs(
                    NotifyCollectionChangedAction.Replace,
                    item, previous, index),
                false));
    }

    protected override void RemoveItem(int index)
    {
        _owner.VerifyAccess();
        ConditionalEvaluator.VerifyNotEvaluating();
        Stylesheet.VerifyNotApplying();
        VerifyNotPublishing();
        VerifyStructuralAuthority();

        if (index < 0 || index >= Count)
            throw new ArgumentOutOfRangeException(nameof(index));

        if (_owner.HandleChildRemoval(index))
            return;

        _owner.ValidateDirectChildMutation();

        var item = this[index];

        item.VerifyAccess();

        var version = item.OwnershipVersion;

        Items.RemoveAt(index);
        item.LogicalParent = null;

        _owner.EvaluateIfMounted(
            rollback: () =>
            {
                Items.Insert(index, item);
                item.RestoreOwnership(_owner, version);
            },
            commit: () => PublishMutation(
                new NotifyCollectionChangedEventArgs(
                    NotifyCollectionChangedAction.Remove, item, index),
                true));
    }

    protected override void ClearItems()
    {
        _owner.VerifyAccess();
        ConditionalEvaluator.VerifyNotEvaluating();
        Stylesheet.VerifyNotApplying();
        VerifyNotPublishing();
        VerifyStructuralAuthority();

        if (_owner.HandleChildClear())
            return;

        _owner.ValidateDirectChildMutation();

        var previous = new List<UIElement>(Items);
        var versions = previous
            .Select(child => child.OwnershipVersion)
            .ToArray();

        foreach (var child in previous)
            child.VerifyAccess();

        Items.Clear();

        foreach (var child in previous)
            child.LogicalParent = null;

        _owner.EvaluateIfMounted(
            rollback: () =>
            {
                for (int i = 0; i < previous.Count; i++)
                {
                    var child = previous[i];

                    Items.Add(child);
                    child.RestoreOwnership(_owner, versions[i]);
                }
            },
            commit: () => PublishMutation(
                new NotifyCollectionChangedEventArgs(
                    NotifyCollectionChangedAction.Reset),
                true));
    }

    protected override void MoveItem(int oldIndex, int newIndex)
    {
        _owner.VerifyAccess();
        ConditionalEvaluator.VerifyNotEvaluating();
        Stylesheet.VerifyNotApplying();
        VerifyNotPublishing();
        VerifyStructuralAuthority();

        if (oldIndex < 0 || oldIndex >= Count)
            throw new ArgumentOutOfRangeException(nameof(oldIndex));

        if (newIndex < 0 || newIndex >= Count)
            throw new ArgumentOutOfRangeException(nameof(newIndex));

        if (_owner.HandleChildMove(oldIndex, newIndex))
            return;

        _owner.ValidateDirectChildMutation();

        var item = this[oldIndex];

        item.VerifyAccess();

        Items.RemoveAt(oldIndex);
        Items.Insert(newIndex, item);

        _owner.EvaluateIfMounted(
            rollback: () =>
            {
                Items.RemoveAt(newIndex);
                Items.Insert(oldIndex, item);
            },
            commit: () => PublishMutation(
                new NotifyCollectionChangedEventArgs(
                    NotifyCollectionChangedAction.Move,
                    item, newIndex, oldIndex),
                false));
    }

    internal void Reconcile(
        IReadOnlyList<UIElement> children,
        Action apply,
        Action rollback,
        Action commit,
        UIElement? namedElement = null,
        string? assignedName = null,
        UIElement? authority = null, Action? committed = null)
    {
        _owner.VerifyAccess();
        ConditionalEvaluator.VerifyNotEvaluating();
        Stylesheet.VerifyNotApplying();
        VerifyNotPublishing();
        VerifyStructuralAuthority(authority);

        ArgumentNullException.ThrowIfNull(children);
        ArgumentNullException.ThrowIfNull(apply);
        ArgumentNullException.ThrowIfNull(rollback);
        ArgumentNullException.ThrowIfNull(commit);

        _isReconciling = true;
        _isApplyingReconciliation = true;

        try
        {
            ReconcileCore(
                children,
                apply,
                rollback,
                commit,
                namedElement,
                assignedName, committed);
        }
        finally
        {
            _isApplyingReconciliation = false;
            _isReconciling = false;
        }
    }

    private void ReconcileCore(
        IReadOnlyList<UIElement> children,
        Action apply,
        Action rollback,
        Action commit,
        UIElement? namedElement,
        string? assignedName, Action? committed)
    {

        var previous = Items.ToArray();
        var next = children.ToArray();

        var previousSet = new HashSet<UIElement>(
            previous, ReferenceEqualityComparer.Instance);

        var nextSet = new HashSet<UIElement>(
            next, ReferenceEqualityComparer.Instance);

        if (nextSet.Count != next.Length)
            throw new LogicalContractException(
                "Duplicate logical children are not allowed.");

        var names = new HashSet<string>();

        var previousName = namedElement?.Name;

        bool nameChanged = namedElement != null &&
            previousName != assignedName;

        if (namedElement != null && !nextSet.Contains(namedElement))
            throw new LogicalContractException(
                "Named element must belong to the resulting collection.");

        foreach (var child in next)
        {
            ArgumentNullException.ThrowIfNull(child);

            ValidateOwnership(child,
                previousSet.Contains(child) ? _owner : null);

            var name = ReferenceEquals(child, namedElement)
                ? assignedName
                : child.Name;

            if (name != null && !names.Add(name))
                throw new LogicalContractException(
                    $"An element named '{name}' already exists.");

            _owner.ValidateChild(child);
        }

        var removed = previous
            .Where(child => !nextSet.Contains(child))
            .ToArray();

        var added = next
            .Where(child => !previousSet.Contains(child))
            .ToArray();

        var removedVersions = removed
            .Select(child => child.OwnershipVersion)
            .ToArray();

        var addedVersions = added
            .Select(child => child.OwnershipVersion)
            .ToArray();

        foreach (var child in removed)
            child.VerifyAccess();

        Items.Clear();

        foreach (var child in next)
            Items.Add(child);

        foreach (var child in removed)
            child.LogicalParent = null;

        foreach (var child in added)
            child.LogicalParent = _owner;

        if (nameChanged)
            namedElement!.SetNameSilently(assignedName);

        void Restore()
        {
            bool previousIsolation = _isApplyingReconciliation;

            _isApplyingReconciliation = true;

            try
            {
                Items.Clear();

                foreach (var child in previous)
                    Items.Add(child);

                for (int i = 0; i < removed.Length; i++)
                    removed[i].RestoreOwnership(
                        _owner, removedVersions[i]);

                for (int i = 0; i < added.Length; i++)
                    added[i].RestoreOwnership(
                        null, addedVersions[i]);

                if (nameChanged)
                    namedElement!.SetNameSilently(previousName);

                rollback();
            }
            finally
            {
                _isApplyingReconciliation = previousIsolation;
            }
        }

        try
        {
            apply();
        }
        catch (Exception applicationError)
        {
            try
            {
                Restore();
            }
            catch (Exception rollbackError)
            {
                throw new AggregateException(
                    applicationError, rollbackError).Flatten();
            }

            throw;
        }

        _isApplyingReconciliation = false;

        _owner.EvaluateIfMounted(
            rollback: Restore, commit: () =>
            {
                committed?.Invoke();
                List<Exception>? errors = null;

                try
                {
                    PublishMutation(
                        new NotifyCollectionChangedEventArgs(
                            NotifyCollectionChangedAction.Reset),
                        previous.Length != next.Length);
                }
                catch (Exception ex)
                {
                    (errors ??= new()).Add(ex);
                }

                try
                {
                    commit();
                }
                catch (Exception ex)
                {
                    (errors ??= new()).Add(ex);
                }

                if (nameChanged)
                {
                    try
                    {
                        namedElement!.NotifyNameChanged();
                    }
                    catch (Exception ex)
                    {
                        (errors ??= new()).Add(ex);
                    }
                }

                if (errors != null)
                    throw new AggregateException(errors).Flatten();
            });
    }

    internal void Transfer(
    UIElement element,
    UIElementCollection destination,
    int? index = null)
    {
        ArgumentNullException.ThrowIfNull(element);
        ArgumentNullException.ThrowIfNull(destination);

        _owner.VerifyAccess();
        destination._owner.VerifyAccess();

        ConditionalEvaluator.VerifyNotEvaluating();
        Stylesheet.VerifyNotApplying();

        VerifyNotPublishing();
        destination.VerifyNotPublishing();

        VerifyStructuralAuthority();
        destination.VerifyStructuralAuthority();

        _owner.ValidateDirectChildMutation();
        destination._owner.ValidateDirectChildMutation();

        int originalIndex = IndexOf(element);

        if (originalIndex < 0 ||
            !ReferenceEquals(element.LogicalParent, _owner))
            throw new LogicalContractException(
                "The element does not belong to the source container.");

        if (ReferenceEquals(this, destination))
        {
            int target = index ?? Count - 1;

            if (target < 0 || target >= Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            if (originalIndex != target)
                Move(originalIndex, target);

            return;
        }

        int destinationIndex = index ?? destination.Count;

        if (destinationIndex < 0 ||
            destinationIndex > destination.Count)
            throw new ArgumentOutOfRangeException(nameof(index));

        destination.ValidateOwnership(element, _owner);
        destination.ValidateName(element.Name);
        destination._owner.ValidateChild(element);

        try
        {
            RemoveAt(originalIndex);

            destination.Insert(destinationIndex, element);
        }
        catch (Exception transferError)
        {
            if (element.LogicalParent == null)
            {
                try
                {
                    Insert(originalIndex, element);
                }
                catch (Exception restoreError)
                {
                    throw new AggregateException(
                        transferError, restoreError).Flatten();
                }
            }

            throw;
        }
    }

    internal void Validate(UIElement element, UIElement? replacing = null)
    {
        ValidateOwnership(element);
        ValidateName(element.Name, replacing);
        _owner.ValidateChild(element, replacing);
    }

    internal void ValidateOwnership(UIElement element, UIContainer? transferringFrom = null)
    {
        ArgumentNullException.ThrowIfNull(element);

        element.VerifySubtreeAccess();

        CollectionAcquisitionScope.ValidateAcquisition(element, _owner);

        if (element.LogicalParent != null &&
            !ReferenceEquals(element.LogicalParent, transferringFrom))
                throw new LogicalContractException(
                    "Element already belongs in a container.");

        if (element.OwningWindow != null)
            throw new LogicalContractException(
                "Window-owned roots must be released before insertion.");

        if (element.SubrootOwner != null || element.LayerReservation != null)
            throw new LogicalContractException(
                "Component-owned roots must be released before insertion.");

        if (element.DeclaredStylesheet != null)
            throw new LogicalContractException(
                "Containers with a declared stylesheet must remain roots.");

        if (element.IsRootMounted)
            throw new LogicalContractException(
                "Independently mounted elements must be unmounted before insertion.");

        for (UIElement? ancestor = _owner;
            ancestor != null;
            ancestor = ancestor.OwnershipParent)
        {
            if (ReferenceEquals(ancestor, element))
                throw new LogicalContractException(
                    "Circular references are not allowed.");
        }
    }

    internal void ValidateName(string? name, UIElement? replacing = null)
    {
        if (name == null) return;

        foreach (UIElement child in this)
        {
            if (!ReferenceEquals(child, replacing) && child.Name == name)
                throw new LogicalContractException($"An element named '{name}' already exists.");
        }
    }
}