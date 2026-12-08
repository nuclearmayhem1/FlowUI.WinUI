using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Dynamic;
using System.Runtime.CompilerServices;
using FlowUI.WinUI.Rendering;
using FlowUI.WinUI.Core.Component.Collection;
using FlowUI.WinUI.Core.Component;
using FlowUI.WinUI.Core.Component.Solution;

namespace FlowUI.WinUI.Core;

/// <remarks>Concrete components require an unambiguous public parameterless or exclusively optional-parameter constructor.</remarks>
public class UIElement : DynamicObject, INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    internal SolutionDeclaration? ExplicitSolution { get; set; }

    private HashSet<string>? _tags;
    private TagCollection? _tagCollection;

    public IReadOnlyCollection<string> Tags
        => _tagCollection ??= new TagCollection(this);

    public bool AddTag(string tag)
    {
        VerifyAccess();
        ArgumentException.ThrowIfNullOrWhiteSpace(tag);

        _tags ??= new(StringComparer.Ordinal);

        if (!_tags.Add(tag)) return false;

        OnPropertyChanged(nameof(Tags));
        return true;
    }

    public bool RemoveTag(string tag)
    {
        VerifyAccess();
        ArgumentException.ThrowIfNullOrWhiteSpace(tag);

        if (_tags?.Remove(tag) != true) return false;

        OnPropertyChanged(nameof(Tags));
        return true;
    }

    public void ClearTags()
    {
        VerifyAccess();

        if (_tags == null || _tags.Count == 0) return;

        _tags.Clear();
        OnPropertyChanged(nameof(Tags));
    }

    private sealed class TagCollection : IReadOnlyCollection<string>
    {
        private readonly UIElement _owner;

        public TagCollection(UIElement owner) => _owner = owner;

        public int Count => _owner._tags?.Count ?? 0;

        public IEnumerator<string> GetEnumerator()
            => (_owner._tags as IEnumerable<string>
                ?? Array.Empty<string>()).GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    private sealed record NativeConfiguration(
        Action<object> Configure,
        string[] Properties,
        bool IsReactive,
        Func<UIElement, bool>? Predicate = null);

    private List<NativeConfiguration>? _nativeConfigurations;

    protected internal void AddNativeConfiguration<T>(
        Action<T> configure,
        params string[] properties)
    {
        VerifyAccess();

        ArgumentNullException.ThrowIfNull(configure);
        ArgumentNullException.ThrowIfNull(properties);

        _nativeConfigurations ??= new();

        _nativeConfigurations.Add(new NativeConfiguration(
            control => configure((T)control),
            (string[])properties.Clone(),
            IsReactive: true));
    }

    internal void AddTemplateConfiguration<T>(
        Action<T> configure,
        Func<UIElement, bool>? predicate = null)
    {
        VerifyAccess();

        ArgumentNullException.ThrowIfNull(configure);

        _nativeConfigurations ??= new();

        _nativeConfigurations.Add(new NativeConfiguration(
            control => configure((T)control),
            Array.Empty<string>(),
            IsReactive: false,
            Predicate: predicate));
    }

    internal void ApplyNativeConfigurations(object control)
    {
        if (_nativeConfigurations == null) return;

        foreach (var configuration in _nativeConfigurations)
        {
            if (!configuration.IsReactive)
            {
                ReactiveEffect.Untracked(() =>
                {
                    if (configuration.Predicate?.Invoke(this) != false)
                        configuration.Configure(control);
                });

                continue;
            }

            var effect = new ReactiveEffect(
                () => configuration.Configure(control));

            WinUIRenderer.RegisterNativeCleanup(control, effect.Dispose);

            effect.Run();

            if (configuration.Properties.Length == 0) continue;

            PropertyChangedEventHandler handler = (_, e) =>
            {
                if (Array.IndexOf(configuration.Properties, e.PropertyName) >= 0)
                    effect.Run();
            };

            PropertyChanged += handler;

            WinUIRenderer.RegisterNativeCleanup(
                control,
                () => PropertyChanged -= handler);
        }
    }

    private Stylesheet? _stylesheet;

    internal Stylesheet? DeclaredStylesheet => _stylesheet;

    internal void SetStylesheet(Stylesheet stylesheet)
    {
        VerifyAccess();
        ConditionalEvaluator.VerifyNotEvaluating();

        Stylesheet.VerifyNotApplying();

        UIElementCollection.VerifyNotApplyingReconciliation();

        ArgumentNullException.ThrowIfNull(stylesheet);

        if (this is not UIContainer || LogicalParent != null)
            throw new InvalidOperationException(
                "Stylesheets can only be declared on root containers.");

        if (IsMounted)
            throw new InvalidOperationException(
                "Stylesheets must be declared before mounting.");

        if (_stylesheet != null)
            throw new InvalidOperationException(
                "A stylesheet has already been declared for this root.");

        _stylesheet = stylesheet;
    }

    internal Stylesheet? ResolveStylesheet()
    {
        var root = GetRoot();

        if (root.DeclaredStylesheet != null)
            return root.DeclaredStylesheet;

        if (root.SubrootOwner != null)
            return root.SubrootOwner.ResolveStylesheet();

        var window = root.OwningWindow;

        return window?.ResolveStylesheet(window.Application);
    }

    private sealed record TemplateScopeConfiguration(
        Action<object> Configure,
        Func<UIElement, bool>? Predicate,
        string? TemplateName);

    private Dictionary<Type, List<TemplateScopeConfiguration>>? _templateScopes;

    internal void AddTemplateScope<T>(
        Action<T> configure,
        Func<UIElement, bool>? predicate = null,
        string? templateName = null)
    {
        VerifyAccess();

        ArgumentNullException.ThrowIfNull(configure);

        _templateScopes ??= new();

        if (!_templateScopes.TryGetValue(typeof(T), out var configurations))
            _templateScopes.Add(typeof(T), configurations = new());

        configurations.Add(new TemplateScopeConfiguration(
            control => configure((T)control),
            predicate,
            templateName));
    }

    private Action<object, Type>? _preparedStylesheet;

    internal void PrepareStylesheet()
        => _preparedStylesheet = ResolveStylesheet()?.Prepare(this);

    internal void ReleaseStylesheet()
        => _preparedStylesheet = null;

    internal void ApplyTemplateScopes<T>(T control)
    {
        _preparedStylesheet?.Invoke(control!, typeof(T));

        ApplyTemplateScopes(control, this);
    }

    private void ApplyTemplateScopes<T>(T control, UIElement target)
    {
        OwnershipParent?.ApplyTemplateScopes(control, target);

        if (_templateScopes == null ||
            !_templateScopes.TryGetValue(typeof(T), out var configurations))
            return;

        foreach (var configuration in configurations)
        {
            ReactiveEffect.Untracked(() =>
            {
                if (configuration.Predicate?.Invoke(target) != false)
                    configuration.Configure(control!);
            });
        }
    }

    private UIContainer? _parent;

    private List<UIElement>? _ownedRoots;

    internal UIElement? SubrootOwner { get; private set; }

    internal UIElement? OwnershipParent
        => LogicalParent ?? SubrootOwner;

    internal long OwnershipVersion { get; private set; }

    public UIContainer? Parent
        => _parent?.SubrootOwner != null
            ? null
            : _parent;

    internal UIContainer? LogicalParent
    {
        get => _parent;
        set
        {
            if (ReferenceEquals(_parent, value)) return;

            _parent = value;
            OwnershipVersion++;

            if (value != null)
                CollectionAcquisitionScope.Observe(this, value);
        }
    }

    internal void RestoreOwnership(UIContainer? parent, long ownershipVersion)
    {
        _parent = parent;
        OwnershipVersion = ownershipVersion;
    }

    private void VerifyOwnershipMutation()
    {
        VerifyAccess();
        ConditionalEvaluator.VerifyNotEvaluating();
        Stylesheet.VerifyNotApplying();
        UIElementCollection.VerifyNotApplyingReconciliation();
    }

    private void ValidateIncomingRoot(UIElement root)
    {
        ArgumentNullException.ThrowIfNull(root);

        root.VerifySubtreeAccess();

        CollectionAcquisitionScope.ValidateSubrootAcquisition(root, this);

        if (root.LogicalParent != null ||
            root.OwningWindow != null ||
            root.SubrootOwner != null)
            throw new LogicalContractException(
                "The root already has logical ownership.");

        if (root.IsMounted || root._mountCount != 0)
            throw new LogicalContractException(
                "Mounted roots cannot be acquired.");

        for (UIElement? ancestor = this;
            ancestor != null;
            ancestor = ancestor.OwnershipParent)
        {
            if (ReferenceEquals(ancestor, root))
                throw new LogicalContractException(
                    "Circular ownership is not allowed.");
        }
    }

    private void ValidateOutgoingRoot(UIElement root)
    {
        ArgumentNullException.ThrowIfNull(root);

        if (!ReferenceEquals(root.SubrootOwner, this))
            throw new LogicalContractException(
                "The root does not belong to this component.");

        root.VerifySubtreeAccess();

        if (root.IsMounted || root._mountCount != 0)
            throw new LogicalContractException(
                "Owned roots must be unmounted before release.");
    }

    protected void AcquireSubroot(UIElement root)
    {
        VerifyOwnershipMutation();
        ValidateIncomingRoot(root);

        _ownedRoots ??= new();
        _ownedRoots.Add(root);

        root.SubrootOwner = this;
        root.OwnershipVersion++;
    }

    protected void ReleaseSubroot(UIElement root)
    {
        VerifyOwnershipMutation();
        ValidateOutgoingRoot(root);

        _ownedRoots!.RemoveAll(
            element => ReferenceEquals(element, root));

        root.SubrootOwner = null;
        root.OwnershipVersion++;
    }

    protected void ReplaceSubroot(
        UIElement previous,
        UIElement replacement)
    {
        VerifyOwnershipMutation();
        ValidateOutgoingRoot(previous);

        if (ReferenceEquals(previous, replacement)) return;

        ValidateIncomingRoot(replacement);

        int index = _ownedRoots!.FindIndex(
            element => ReferenceEquals(element, previous));

        _ownedRoots[index] = replacement;

        previous.SubrootOwner = null;
        previous.OwnershipVersion++;

        replacement.SubrootOwner = this;
        replacement.OwnershipVersion++;
    }

    protected void ReconcileSubroot(
    UIContainer root,
    IReadOnlyList<UIElement> children,
    Action apply,
    Action rollback,
    Action commit,
    UIElement? namedElement = null,
    string? assignedName = null)
    {
        VerifyOwnershipMutation();

        ArgumentNullException.ThrowIfNull(root);

        if (!ReferenceEquals(root.SubrootOwner, this))
            throw new LogicalContractException(
                "The root does not belong to this component.");

        root.Children.Reconcile(
            children,
            apply,
            rollback,
            commit,
            namedElement,
            assignedName,
            authority: this);
    }

    protected virtual void OnSubrootDeferredDelete(
    UIContainer root,
    UIElement element)
    { }

    internal void RequestSubrootDeferredDelete(
        UIContainer root,
        UIElement element)
    {
        VerifyAccess();

        if (!ReferenceEquals(root.SubrootOwner, this) ||
            !ReferenceEquals(element.LogicalParent, root))
            return;

        OnSubrootDeferredDelete(root, element);
    }

    protected virtual void OnSubrootAcquisitionRelease(
    UIContainer root,
    UIElement element)
    {
        throw new LogicalContractException(
            "The owning component does not support " +
            "source acquisition release.");
    }

    internal void RequestSubrootAcquisitionRelease(
        UIContainer root,
        UIElement element)
    {
        VerifyOwnershipMutation();

        if (!ReferenceEquals(root.SubrootOwner, this))
            throw new LogicalContractException(
                "The subroot does not belong to this component.");

        if (!ReferenceEquals(element.LogicalParent, root))
            throw new LogicalContractException(
                "The source component does not belong to the subroot.");

        OnSubrootAcquisitionRelease(root, element);
    }

    private readonly object _affinityLock = new();

    private int? _owningThread;
    private int _mountCount;
    private int _rootMountCount;

    internal bool IsRootMounted => _rootMountCount > 0;

    public bool IsMounted => IsRootMounted
        || LogicalParent?.IsMounted == true;

    internal UIElement GetRoot()
        => LogicalParent?.GetRoot() ?? this;

    internal UIWindow? OwningWindow { get; set; }

    public UIWindow? Window
    {
        get
        {
            var root = GetRoot();

            return root.SubrootOwner != null
                ? root.SubrootOwner.Window
                : root.OwningWindow;
        }
    }

    public UIApplication? Application => Window?.Application;

    public void InvalidateConditions()
    {
        VerifyAccess();
        Stylesheet.VerifyNotApplying();
        UIElementCollection.VerifyNotApplyingReconciliation();
        EvaluateIfMounted();
    }

    internal void EvaluateIfMounted(Action? rollback = null, Action? commit = null)
    {
        if (IsMounted)
            ConditionalEvaluator.Evaluate(GetRoot(), rollback, commit);
        else
            commit?.Invoke();
    }

    internal void AcquireRootMount()
    {
        AcquireThreadAffinity();
        _rootMountCount++;
    }

    internal void ReleaseRootMount()
    {
        VerifyAccess();

        if (_rootMountCount == 0) return;

        _rootMountCount--;
        ReleaseThreadAffinity();
    }

    internal void AcquireThreadAffinity()
    {
        lock (_affinityLock)
        {
            VerifyAccess();

            _owningThread = Environment.CurrentManagedThreadId;
            _mountCount++;
        }
    }

    internal void ReleaseThreadAffinity()
    {
        lock (_affinityLock)
        {
            VerifyAccess();

            if (_mountCount == 0) return;

            _mountCount--;

            if (_mountCount == 0)
                _owningThread = null;
        }
    }

    internal void VerifySubtreeAccess()
    {
        VerifyAccess();

        if (this is UIContainer container)
        {
            foreach (UIElement child in container.Children)
                child.VerifySubtreeAccess();
        }

        if (_ownedRoots != null)
        {
            foreach (var root in _ownedRoots)
                root.VerifySubtreeAccess();
        }
    }

    protected internal void VerifyAccess()
    {
        lock (_affinityLock)
        {
            if (_owningThread != null &&
                _owningThread != Environment.CurrentManagedThreadId)
            {
                throw new LogicalContractException(
                    "Mounted FlowUI elements must be accessed from their owning UI thread.");
            }
        }

        OwnershipParent?.VerifyAccess();
    }

    public void Remove()
    {
        VerifyAccess();

        if (LogicalParent?.SubrootOwner != null)
            throw new LogicalContractException(
                "Owned root members must be removed through their owning component.");

        LogicalParent?.Remove(this);
    }

    public UIElement(string? name = null)
    {
        ComponentConstruction.Validate(GetType());
        Name = name;

        CollectionAcquisitionScope.ObserveConstruction(this);
    }

    protected virtual UIElement CreateClone()
        => GetType() == typeof(UIElement)
            ? new UIElement()
            : throw new NotSupportedException(
                $"Cloning is not supported by '{GetType().Name}'.");

    internal UIElement CloneCore()
    {
        VerifySubtreeAccess();

        return ReactiveEffect.Untracked(() =>
        {
            var clone = CreateClone();

            ValidateClone(clone);
            CopyDeclarationsTo(clone);

            if (this is UIContainer source &&
                clone is UIContainer destination)
            {
                source.CloneCompositionTo(destination);
            }

            return clone;
        });
    }

    private void ValidateClone(UIElement clone)
    {
        if (clone == null)
            throw new InvalidOperationException(
                "Clone construction returned null.");

        if (ReferenceEquals(this, clone))
            throw new InvalidOperationException(
                "A clone must be a distinct element instance.");

        if (clone.GetType() != GetType())
            throw new InvalidOperationException(
                "A clone must preserve the original element's concrete type.");

        clone.VerifyAccess();

        if (clone.LogicalParent != null ||
            clone.OwningWindow != null ||
            clone.SubrootOwner != null)
            throw new InvalidOperationException(
                "A clone cannot have existing ownership.");

        if (clone.IsMounted || clone._mountCount != 0 ||
            clone._owningThread != null)
            throw new InvalidOperationException(
                "A clone cannot have an existing native lifetime.");

        if (clone is UIContainer container &&
            container.Children.Count != 0)
            throw new InvalidOperationException(
                "A cloned container must be constructed without children.");
    }

    private void CopyDeclarationsTo(UIElement clone)
    {
        clone._name = _name;
        clone.ExplicitSolution = ExplicitSolution;

        clone._tags = _tags == null
            ? null
            : new HashSet<string>(_tags, StringComparer.Ordinal);

        clone._predicate = _predicate;
        clone._stylesheet = _stylesheet;

        clone._nativeConfigurations = null;

        if (_nativeConfigurations != null)
        {
            clone._nativeConfigurations = new();

            foreach (var configuration in _nativeConfigurations)
            {
                clone._nativeConfigurations.Add(
                    configuration with
                    {
                        Properties = (string[])configuration.Properties.Clone()
                    });
            }
        }

        clone._templateScopes = null;

        if (_templateScopes != null)
        {
            clone._templateScopes = new();

            foreach (var entry in _templateScopes)
            {
                clone._templateScopes.Add(
                    entry.Key,
                    new List<TemplateScopeConfiguration>(entry.Value));
            }
        }
    }

    private string? _name;
    public string? Name
    {
        get => _name;
        set
        {
            VerifyAccess();

            if (Equals(_name, value)) return;
            Stylesheet.VerifyNotApplying();
            UIElementCollection.VerifyNotApplyingReconciliation();
            if (LogicalParent?.SubrootOwner != null)
                throw new InvalidOperationException(
                    "Owned root member names must be changed through their owning component.");

            LogicalParent?.Children.ValidateName(value, this);
            _name = value;
            OnPropertyChanged();
        }
    }

    internal void SetNameSilently(string? name) => _name = name;

    internal void NotifyNameChanged()
        => OnPropertyChanged(nameof(Name));

    private HashSet<string>? _propertyNames;

    protected UIProperty<T> Property<T>(
        string name,
        T value,
        Func<T, bool>? validate = null,
        Func<T, T>? coerce = null,
        Action<T>? onChanged = null)
    {
        VerifyAccess();

        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        _propertyNames ??= new(StringComparer.Ordinal);

        if (_propertyNames.Contains(name))
            throw new InvalidOperationException(
                $"Property '{name}' is already defined.");

        var property = new UIProperty<T>(
            this, name, value, validate, coerce, onChanged);

        _propertyNames.Add(name);

        return property;
    }

    internal void NotifyPropertyChanged(string propertyName)
        => OnPropertyChanged(propertyName);

    protected void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        var handlers = PropertyChanged;

        if (handlers == null) return;

        var args = new PropertyChangedEventArgs(propertyName);
        List<Exception>? errors = null;

        foreach (PropertyChangedEventHandler handler
            in handlers.GetInvocationList())
        {
            try
            {
                handler(this, args);
            }
            catch (Exception ex)
            {
                (errors ??= new()).Add(ex);
            }
        }

        if (errors != null)
            throw new AggregateException(errors);
    }

    private Func<bool>? _predicate;

    /// <summary>
    /// Determines whether this element is eligible for rendering.
    /// A null predicate defaults to true.
    /// </summary>
    /// <remarks>
    /// Predicates must be side-effect-free and execute synchronously.
    /// They must not mutate the logical tree or trigger conditional evaluation.
    /// Changes to captured state require explicit condition invalidation.
    /// </remarks>
    public Func<bool>? Predicate
    {
        get => _predicate;
        set
        {
            VerifyAccess();

            if (_predicate == value) return;
            Stylesheet.VerifyNotApplying();
            UIElementCollection.VerifyNotApplyingReconciliation();
            var previous = _predicate;
            _predicate = value;

            EvaluateIfMounted(
                rollback: () => _predicate = previous,
                commit: () => OnPropertyChanged(nameof(Predicate)));
        }
    }

    public bool EvaluatePredicate() => Predicate?.Invoke() ?? true;

    private bool _isEligible = true;

    public bool IsEligible => _isEligible;

    internal void SetEligibility(bool value)
    {
        VerifyAccess();
        _isEligible = value;
    }

    internal void NotifyEligibilityChanged()
        => OnPropertyChanged(nameof(IsEligible));
}