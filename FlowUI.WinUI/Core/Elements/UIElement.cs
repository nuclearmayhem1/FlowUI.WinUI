using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Dynamic;
using System.Runtime.CompilerServices;
using FlowUI.WinUI.Rendering;

namespace FlowUI.WinUI.Core;

public abstract class UIElement : DynamicObject, INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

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

        ArgumentNullException.ThrowIfNull(stylesheet);

        if (this is not UIContainer || Parent != null)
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
        var window = root.OwningWindow;

        return window == null
            ? root.DeclaredStylesheet
            : window.ResolveStylesheet(window.Application);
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

    internal void ApplyTemplateScopes<T>(T control)
    {
        ResolveStylesheet()?.Apply(control, this);

        ApplyTemplateScopes(control, this);
    }

    private void ApplyTemplateScopes<T>(T control, UIElement target)
    {
        Parent?.ApplyTemplateScopes(control, target);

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

    internal long OwnershipVersion { get; private set; }

    public UIContainer? Parent
    {
        get => _parent;
        internal set
        {
            if (ReferenceEquals(_parent, value)) return;

            _parent = value;
            OwnershipVersion++;
        }
    }

    internal void RestoreOwnership(UIContainer? parent, long ownershipVersion)
    {
        _parent = parent;
        OwnershipVersion = ownershipVersion;
    }

    private readonly object _affinityLock = new();

    private int? _owningThread;
    private int _mountCount;
    private int _rootMountCount;

    internal bool IsRootMounted => _rootMountCount > 0;

    public bool IsMounted => IsRootMounted
        || Parent?.IsMounted == true;

    internal UIElement GetRoot() => Parent?.GetRoot() ?? this;

    internal UIWindow? OwningWindow { get; set; }

    public UIWindow? Window => GetRoot().OwningWindow;

    public UIApplication? Application => Window?.Application;

    public void InvalidateConditions()
    {
        VerifyAccess();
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
    }

    protected internal void VerifyAccess()
    {
        lock (_affinityLock)
        {
            if (_owningThread != null &&
                _owningThread != Environment.CurrentManagedThreadId)
            {
                throw new InvalidOperationException(
                    "Mounted FlowUI elements must be accessed from their owning UI thread.");
            }
        }

        Parent?.VerifyAccess();
    }

    public void Remove() => Parent?.Remove(this);

    protected UIElement(string? name = null) => Name = name;

    protected virtual UIElement CreateClone()
        => throw new NotSupportedException(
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

        if (clone.Parent != null || clone.OwningWindow != null)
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
            Parent?.Children.ValidateName(value, this);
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