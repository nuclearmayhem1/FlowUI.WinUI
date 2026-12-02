using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;

namespace FlowUI.WinUI.Core;

public class UIElementCollection : ObservableCollection<UIElement>
{
    private readonly UIContainer _owner;

    public UIElementCollection(UIContainer owner) => _owner = owner;

    internal void SetNamedElement(string name, UIElement element)
    {
        _owner.VerifyAccess();
        ConditionalEvaluator.VerifyNotEvaluating();
        VerifyNotPublishing();

        var existing = _owner[name];

        if (ReferenceEquals(existing, element)) return;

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
            existing.Parent = null;
        }
        else
        {
            Items.Insert(index, element);
        }

        element.Parent = _owner;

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

    private void VerifyNotPublishing()
    {
        if (_isPublishing)
            throw new InvalidOperationException(
                "Collection mutations during notification publication are not supported.");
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

    protected override void InsertItem(int index, UIElement item)
    {
        _owner.VerifyAccess();
        ConditionalEvaluator.VerifyNotEvaluating();
        VerifyNotPublishing();

        Validate(item);
        item.VerifyAccess();

        var version = item.OwnershipVersion;

        Items.Insert(index, item);
        item.Parent = _owner;

        _owner.EvaluateIfMounted(
            rollback: () =>
            {
                Items.RemoveAt(index);
                item.RestoreOwnership(null, version);
            },
            commit: () => PublishMutation(
                new NotifyCollectionChangedEventArgs(
                    NotifyCollectionChangedAction.Add, item, index),
                true));
    }

    protected override void SetItem(int index, UIElement item)
    {
        _owner.VerifyAccess();
        ConditionalEvaluator.VerifyNotEvaluating();
        VerifyNotPublishing();

        var previous = this[index];

        if (ReferenceEquals(previous, item)) return;

        Validate(item, previous);
        item.VerifyAccess();
        previous.VerifyAccess();

        var previousVersion = previous.OwnershipVersion;
        var itemVersion = item.OwnershipVersion;

        Items[index] = item;

        previous.Parent = null;
        item.Parent = _owner;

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
        VerifyNotPublishing();

        var item = this[index];

        item.VerifyAccess();

        var version = item.OwnershipVersion;

        Items.RemoveAt(index);
        item.Parent = null;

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
        VerifyNotPublishing();

        var previous = new List<UIElement>(Items);
        var versions = previous
            .Select(child => child.OwnershipVersion)
            .ToArray();

        foreach (var child in previous)
            child.VerifyAccess();

        Items.Clear();

        foreach (var child in previous)
            child.Parent = null;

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
        VerifyNotPublishing();

        var item = this[oldIndex];

        item.VerifyAccess();

        if (newIndex < 0 || newIndex >= Count)
            throw new ArgumentOutOfRangeException(nameof(newIndex));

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

        VerifyNotPublishing();
        destination.VerifyNotPublishing();

        int originalIndex = IndexOf(element);

        if (originalIndex < 0 ||
            !ReferenceEquals(element.Parent, _owner))
            throw new InvalidOperationException(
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
            if (element.Parent == null)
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

        if (element.Parent != null &&
            !ReferenceEquals(element.Parent, transferringFrom))
                throw new InvalidOperationException(
                    "Element already belongs in a container.");

        if (element.OwningWindow != null)
            throw new InvalidOperationException(
                "Window-owned roots must be released before insertion.");

        if (element.DeclaredStylesheet != null)
            throw new InvalidOperationException(
                "Containers with a declared stylesheet must remain roots.");

        if (element.IsRootMounted)
            throw new InvalidOperationException(
                "Independently mounted elements must be unmounted before insertion.");

        for (UIContainer? ancestor = _owner; ancestor != null; ancestor = ancestor.Parent)
        {
            if (ReferenceEquals(ancestor, element))
                throw new InvalidOperationException("Circular references are not allowed.");
        }
    }

    internal void ValidateName(string? name, UIElement? replacing = null)
    {
        if (name == null) return;

        foreach (UIElement child in this)
        {
            if (!ReferenceEquals(child, replacing) && child.Name == name)
                throw new InvalidOperationException($"An element named '{name}' already exists.");
        }
    }
}