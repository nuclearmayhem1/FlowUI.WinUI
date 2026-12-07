using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Dynamic;
using System.Linq;

namespace FlowUI.WinUI.Core;

public sealed class UIApplication : DynamicObject, IEnumerable<UIWindow>
{
    private readonly List<UIWindow> _windows = new();
    private int? _owningThread;
    private bool _lifecycleBusy;

    private void VerifyLifecycleIdle()
    {
        if (_lifecycleBusy)
            throw new InvalidOperationException(
                "Recursive application lifecycle operations are not supported.");
    }

    private void ExecuteLifecycle(Action action)
    {
        VerifyAccess();
        VerifyLifecycleIdle();
        ConditionalEvaluator.VerifyNotEvaluating();
        Stylesheet.VerifyNotApplying();
        UIElementCollection.VerifyNotApplyingReconciliation();

        _lifecycleBusy = true;

        try
        {
            action();
        }
        finally
        {
            _lifecycleBusy = false;
        }
    }

    public IReadOnlyList<UIWindow> Windows { get; }

    private string? _name;

    public string? Name
    {
        get => _name;
        set
        {
            VerifyAccess();
            _name = value;
        }
    }

    private WindowActivationPolicy _activationPolicy
        = WindowActivationPolicy.FirstWindow;

    public WindowActivationPolicy ActivationPolicy
    {
        get => _activationPolicy;
        set
        {
            VerifyAccess();
            VerifyLifecycleIdle();

            if (!Enum.IsDefined(value))
                throw new ArgumentOutOfRangeException(nameof(value));

            _activationPolicy = value;
        }
    }

    public UIApplication(string? name = null)
    {
        Name = name;
        Windows = _windows.AsReadOnly();
    }

    internal void VerifyAccess()
    {
        if (_owningThread != null &&
            _owningThread != Environment.CurrentManagedThreadId)
            throw new InvalidOperationException(
                "FlowUI applications must be accessed from their owning UI thread.");
    }

    internal void AcquireThreadAffinity()
    {
        VerifyAccess();

        _owningThread ??= Environment.CurrentManagedThreadId;
    }

    private Stylesheet? _stylesheet;

    internal Stylesheet? DeclaredStylesheet => _stylesheet;

    internal void SetStylesheet(Stylesheet stylesheet)
    {
        VerifyAccess();
        VerifyLifecycleIdle();
        ConditionalEvaluator.VerifyNotEvaluating();
        Stylesheet.VerifyNotApplying();
        UIElementCollection.VerifyNotApplyingReconciliation();

        ArgumentNullException.ThrowIfNull(stylesheet);

        if (_windows.Any(window => window.IsOpen))
            throw new InvalidOperationException(
                "Application stylesheets must be declared before opening windows.");

        if (_stylesheet != null)
            throw new InvalidOperationException(
                "A stylesheet has already been declared for this application.");

        _stylesheet = stylesheet;
    }

    internal void ValidateName(string? name, UIWindow? excluding = null)
    {
        if (name == null) return;

        if (_windows.Any(x => x != excluding && x.Name == name))
            throw new InvalidOperationException(
                $"A window named '{name}' already exists.");
    }

    private void ValidateOwnership(UIWindow window)
    {
        ArgumentNullException.ThrowIfNull(window);

        window.VerifyAccess();
        window.VerifyLifecycleIdle();

        if (window.Application != null)
            throw new InvalidOperationException(
                "The window already belongs to an application.");
    }

    public UIApplication Add(UIWindow window)
    {
        VerifyAccess();
        VerifyLifecycleIdle();
        ConditionalEvaluator.VerifyNotEvaluating();
        Stylesheet.VerifyNotApplying();
        UIElementCollection.VerifyNotApplyingReconciliation();

        ValidateOwnership(window);
        ValidateName(window.Name);

        window.ValidateStylesheetTransition(this);

        if (window.HasThreadAffinity)
            AcquireThreadAffinity();

        _windows.Add(window);
        window.Application = this;

        return this;
    }

    public bool Remove(UIWindow window)
    {
        VerifyAccess();
        VerifyLifecycleIdle();
        ConditionalEvaluator.VerifyNotEvaluating();
        Stylesheet.VerifyNotApplying();
        UIElementCollection.VerifyNotApplyingReconciliation();

        if (!_windows.Contains(window)) return false;

        window.VerifyAccess();
        window.VerifyLifecycleIdle();

        window.ValidateStylesheetTransition(null);

        _windows.Remove(window);
        window.Application = null;

        return true;
    }

    internal void Transfer(
        UIWindow window,
        UIApplication destination)
    {
        ArgumentNullException.ThrowIfNull(window);
        ArgumentNullException.ThrowIfNull(destination);

        VerifyAccess();
        destination.VerifyAccess();

        VerifyLifecycleIdle();
        destination.VerifyLifecycleIdle();

        ConditionalEvaluator.VerifyNotEvaluating();
        Stylesheet.VerifyNotApplying();
        UIElementCollection.VerifyNotApplyingReconciliation();

        window.VerifyAccess();
        window.VerifyLifecycleIdle();

        if (!ReferenceEquals(window.Application, this))
            throw new InvalidOperationException(
                "The window does not belong to the source application.");

        if (ReferenceEquals(this, destination))
            return;

        destination.ValidateName(window.Name);

        window.ValidateStylesheetTransition(destination);

        if (window.HasThreadAffinity)
            destination.AcquireThreadAffinity();

        destination._windows.Add(window);
        _windows.Remove(window);

        window.Application = destination;
    }

    internal UIApplication CloneCore()
    {
        VerifyAccess();
        VerifyLifecycleIdle();

        var clone = new UIApplication(Name)
        {
            ActivationPolicy = ActivationPolicy,
            _stylesheet = _stylesheet
        };

        foreach (var window in _windows)
            clone.Add(window.CloneCore());

        return clone;
    }

    public void Clear()
    {
        VerifyAccess();
        VerifyLifecycleIdle();
        ConditionalEvaluator.VerifyNotEvaluating();
        Stylesheet.VerifyNotApplying();
        UIElementCollection.VerifyNotApplyingReconciliation();

        foreach (var window in _windows)
        {
            window.VerifyAccess();
            window.VerifyLifecycleIdle();

            window.ValidateStylesheetTransition(null);
        }

        foreach (var window in _windows)
            window.Application = null;

        _windows.Clear();
    }

    public UIWindow? this[string name]
    {
        get
        {
            VerifyAccess();
            ArgumentNullException.ThrowIfNull(name);

            return _windows.FirstOrDefault(x => x.Name == name);
        }
        set
        {
            ArgumentNullException.ThrowIfNull(value);

            SetNamedWindow(name, value);
        }
    }

    private void SetNamedWindow(string name, UIWindow window)
    {
        VerifyAccess();
        VerifyLifecycleIdle();
        ConditionalEvaluator.VerifyNotEvaluating();
        Stylesheet.VerifyNotApplying();
        UIElementCollection.VerifyNotApplyingReconciliation();

        ArgumentNullException.ThrowIfNull(window);

        var existing = this[name];

        if (ReferenceEquals(existing, window)) return;

        ValidateOwnership(window);
        ValidateName(name, existing);

        existing?.VerifyAccess();
        existing?.VerifyLifecycleIdle();

        existing?.ValidateStylesheetTransition(null);
        window.ValidateStylesheetTransition(this);

        if (window.HasThreadAffinity)
            AcquireThreadAffinity();

        window.Name = name;

        if (existing == null)
        {
            Add(window);
            return;
        }

        var index = _windows.IndexOf(existing);

        _windows[index] = window;

        existing.Application = null;
        window.Application = this;
    }

    public override bool TryGetMember(
    GetMemberBinder binder,
    out object? result)
    {
        result = this[binder.Name];

        return result != null;
    }

    public override bool TrySetMember(
        SetMemberBinder binder,
        object? value)
    {
        if (value is not UIWindow window) return false;

        SetNamedWindow(binder.Name, window);

        return true;
    }

    public void Activate() => ExecuteLifecycle(ActivateCore);

    private void ActivateCore()
    {
        VerifyAccess();

        var windows = _activationPolicy switch
        {
            WindowActivationPolicy.Manual => Array.Empty<UIWindow>(),
            WindowActivationPolicy.FirstWindow => _windows.Take(1).ToArray(),
            WindowActivationPolicy.AllWindows => _windows.ToArray(),
            _ => throw new InvalidOperationException(
                "Invalid window activation policy.")
        };

        foreach (var window in windows)
        {
            if (window.Application != this) continue;

            window.Activate();
        }
    }

    public void Close() => ExecuteLifecycle(CloseCore);

    private void CloseCore()
    {
        VerifyAccess();

        var errors = new List<Exception>();

        foreach (var window in _windows.ToArray())
        {
            if (window.Application != this) continue;

            try
            {
                window.Close();
            }
            catch (Exception ex)
            {
                errors.Add(ex);
            }
        }

        if (errors.Count > 0)
            throw new AggregateException(errors).Flatten();
    }

    public IEnumerator<UIWindow> GetEnumerator()
        => _windows.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => GetEnumerator();
}