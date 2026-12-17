using FlowUI.WinUI.Rendering;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using System;
using System.Dynamic;
using System.Runtime.CompilerServices;
using System.Collections.Generic;

namespace FlowUI.WinUI.Core;

public sealed partial class UIWindow : DynamicObject
{
    public UIApplication? Application { get; internal set; }

    private string? _name;

    public string? Name
    {
        get => _name;
        set
        {
            VerifyAccess();

            if (_name == value) return;

            ConditionalEvaluator.VerifyNotEvaluating();
            Stylesheet.VerifyNotApplying();
            UIElementCollection.VerifyNotApplyingReconciliation();

            Application?.ValidateName(value, this);

            _name = value;
        }
    }

    private static readonly ConditionalWeakTable<Window, UIWindow>
    NativeOwners = new();

    private Window? _nativeWindow;
    private FrameworkElement? _mountedContent;
    private WindowLayerHost? _layerHost;

    internal WindowLayerHost? CurrentLayerHost => _layerHost;

    internal WindowLayerHost EnsureLayerHost()
    {
        VerifyAccess();
        if (_layerHost != null) return _layerHost;
        if (_nativeWindow == null)
            throw new InvalidOperationException("Layers require an explicit native window.");

        var host = new WindowLayerHost(this);
        // During initial root mounting the primary native representation is
        // not available yet. MountContent will install it after rendering.
        if (_mountedContent is { } primary)
        {
            if (!ReferenceEquals(_nativeWindow.Content, primary))
                throw new InvalidOperationException("Native window content changed outside FlowUI.");
            _layerHost = host;
            try
            {
                _nativeWindow.Content = null;
                host.AttachPrimary(primary);
                _nativeWindow.Content = host;
            }
            catch
            {
                try
                {
                    if (ReferenceEquals(_nativeWindow.Content, host))
                        _nativeWindow.Content = null;
                    host.Dispose();
                    _nativeWindow.Content = primary;
                }
                finally { _layerHost = null; }
                throw;
            }
        }
        return _layerHost = host;
    }
    private DispatcherQueue? _dispatcher;
    private int? _owningThread;
    private bool _lifecycleBusy;

    internal void VerifyLifecycleIdle()
    {
        if (_lifecycleBusy)
            throw new InvalidOperationException(
                "Recursive window lifecycle operations are not supported.");
    }

    private void ExecuteLifecycle(Action action)
    {
        VerifyAccess();
        VerifyLifecycleIdle();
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
    private Func<Window> _factory = static () => new Window();

    private readonly List<Action<Window>> _nativeConfigurations = new();
    private readonly List<ReactiveEffect> _nativeEffects = new();

    public Window? NativeWindow => _nativeWindow;

    public bool IsOpen => _nativeWindow != null;

    internal bool HasThreadAffinity => _owningThread != null;

    private UIContainer? _root;

    public UIContainer? Root
    {
        get => _root;
        set => ExecuteLifecycle(() => SetRoot(value));
    }

    private void SetRoot(UIContainer? value)
    {
        ConditionalEvaluator.VerifyNotEvaluating();
        Stylesheet.VerifyNotApplying();

        if (ReferenceEquals(_root, value)) return;

            if (value != null)
            {
                value.VerifySubtreeAccess();

            if (value.LogicalParent != null)
                throw new InvalidOperationException(
                        "Window roots cannot belong to another container.");

                if (value.OwningWindow != null)
                    throw new InvalidOperationException(
                        "Container already belongs to a window.");

            if (value.SubrootOwner != null || value.LayerReservation != null)
                throw new InvalidOperationException(
                    "Component-owned roots must be released before window assignment.");

            if (value.IsRootMounted)
                    throw new InvalidOperationException(
                        "Independently mounted containers must be unmounted before assignment.");
            }

            if (_root?.IsRootMounted == true &&
                _mountedContent == null)
                throw new InvalidOperationException(
                    "Independently mounted roots cannot be replaced.");

            var previous = _root;

            UnmountContent();

            if (previous != null)
                previous.OwningWindow = null;

            _root = value;

            if (_root != null)
                _root.OwningWindow = this;

            try
            {
                MountContent();
            }
            catch (Exception mountError)
            {
                if (_root != null)
                    _root.OwningWindow = null;

                _root = previous;

                if (previous != null)
                    previous.OwningWindow = this;

                try
                {
                    MountContent();
                }
                catch (Exception restoreError)
                {
                    throw new AggregateException(
                        mountError, restoreError).Flatten();
                }

            throw;
        }
    }

    public UIWindow(string? name = null) => Name = name;

    internal void VerifyAccess()
    {
        Application?.VerifyAccess();
        if (_owningThread != null && _owningThread != Environment.CurrentManagedThreadId)
            throw new InvalidOperationException(
                "FlowUI windows must be accessed from their owning UI thread.");
        if (_dispatcher != null && !_dispatcher.HasThreadAccess)
            throw new InvalidOperationException(
                "Open FlowUI windows must be accessed from their owning UI thread.");

        _root?.VerifyAccess();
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

        if (IsOpen)
            throw new InvalidOperationException(
                "Window stylesheets must be declared before opening.");

        if (_stylesheet != null)
            throw new InvalidOperationException(
                "A stylesheet has already been declared for this window.");

        _stylesheet = stylesheet;
    }

    internal Stylesheet? ResolveStylesheet(UIApplication? application)
    => _root?.DeclaredStylesheet
        ?? _stylesheet
        ?? application?.DeclaredStylesheet;

    internal void ValidateStylesheetTransition(UIApplication? destination)
    {
        VerifyAccess();

        if (!IsOpen) return;

        if (!ReferenceEquals(
            ResolveStylesheet(Application),
            ResolveStylesheet(destination)))
            throw new InvalidOperationException(
                "Open windows cannot change their effective stylesheet identity.");
    }

    internal void SetFactory(Func<Window> factory)
    {
        VerifyAccess();
        VerifyLifecycleIdle();

        ArgumentNullException.ThrowIfNull(factory);

        if (IsOpen)
            throw new InvalidOperationException(
                "The factory cannot be changed while the window is open.");

        _factory = factory;
    }

    internal void AddNativeConfiguration(Action<Window> configure)
    {
        VerifyAccess();
        VerifyLifecycleIdle();

        ArgumentNullException.ThrowIfNull(configure);

        if (IsOpen)
            throw new InvalidOperationException(
                "Native configurations must be declared before opening.");

        _nativeConfigurations.Add(configure);
    }

    private void ApplyNativeConfigurations()
    {
        var window = _nativeWindow;

        if (window == null) return;

        foreach (var configure in _nativeConfigurations)
        {
            var effect = new ReactiveEffect(() =>
            {
                VerifyAccess();
                configure(window);
            });

            _nativeEffects.Add(effect);

            effect.Run();
        }
    }

    private void ClearNativeEffects()
    {
        var errors = new List<Exception>();

        foreach (var effect in _nativeEffects)
        {
            try
            {
                effect.Dispose();
            }
            catch (Exception ex)
            {
                errors.Add(ex);
            }
        }

        _nativeEffects.Clear();

        if (errors.Count > 0)
            throw new AggregateException(errors).Flatten();
    }

    internal UIWindow CloneCore()
    {
        VerifyAccess();
        VerifyLifecycleIdle();

        var clone = new UIWindow(Name);

        clone._factory = _factory;
        clone._stylesheet = _stylesheet;
        clone._nativeConfigurations.AddRange(_nativeConfigurations);

        if (_root != null)
            clone.Root = _root.Clone();

        return clone;
    }

    private void MountContent()
    {
        if (_nativeWindow == null || _root == null) return;

        if (_mountedContent != null)
            throw new InvalidOperationException(
                "Window content is already mounted.");

        if (_nativeWindow.Content != null)
            throw new InvalidOperationException(
                "Native window content must be empty before mounting a FlowUI root.");

        FrameworkElement? content = null;
        try
        {
            content = WinUIRenderer.MountWindowRoot(_root, this);
            if (_layerHost is { } host)
            {
                host.AttachPrimary(content);
                _nativeWindow.Content = host;
            }
            else
                _nativeWindow.Content = content;
            _mountedContent = content;
        }
        catch (Exception mountError)
        {
            var errors = new List<Exception> { mountError };
            try
            {
                if (ReferenceEquals(_nativeWindow.Content, _layerHost) ||
                    ReferenceEquals(_nativeWindow.Content, content))
                    _nativeWindow.Content = null;
            }
            catch (Exception e) { errors.Add(e); }
            try { if (content != null) WinUIRenderer.Unmount(content); }
            catch (Exception e) { errors.Add(e); }
            try { _layerHost?.Dispose(); }
            catch (Exception e) { errors.Add(e); }
            finally { _layerHost = null; }
            if (errors.Count > 1) throw new AggregateException(errors).Flatten();
            throw;
        }
    }

    private void UnmountContent(bool detach = true)
    {
        var content = _mountedContent;
        var host = _layerHost;
        if (content == null && host == null) return;
        _mountedContent = null;
        var errors = new List<Exception>();
        try
        {
            if (detach && _nativeWindow != null &&
                (ReferenceEquals(_nativeWindow.Content, host) ||
                 ReferenceEquals(_nativeWindow.Content, content)))
                _nativeWindow.Content = null;
        }
        catch (Exception e) { errors.Add(e); }
        try { if (content != null) WinUIRenderer.Unmount(content); }
        catch (Exception e) { errors.Add(e); }
        try { host?.Dispose(); }
        catch (Exception e) { errors.Add(e); }
        finally { _layerHost = null; }
        if (errors.Count == 1)
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(errors[0]).Throw();
        if (errors.Count > 1) throw new AggregateException(errors).Flatten();
    }

    internal void Attach(Window window)
        => ExecuteLifecycle(() => AttachCore(window));

    private void AttachCore(Window window)
    {
        VerifyAccess();

        ArgumentNullException.ThrowIfNull(window);

        if (IsOpen)
            throw new InvalidOperationException(
                "The window already has a native representation.");

        if (!window.DispatcherQueue.HasThreadAccess)
            throw new InvalidOperationException(
                "Windows must be attached on their owning UI thread.");

        if (NativeOwners.TryGetValue(window, out _))
            throw new InvalidOperationException(
                "The native window already belongs to a FlowUI window.");

        NativeOwners.Add(window, this);

        _owningThread ??= Environment.CurrentManagedThreadId;
        Application?.AcquireThreadAffinity();

        _dispatcher = window.DispatcherQueue;
        _nativeWindow = window;

        window.Closed += NativeWindow_Closed;

        try
        {
            ApplyNativeConfigurations();
            MountContent();
        }
        catch (Exception attachError)
        {
            var errors = new List<Exception> { attachError };

            try
            {
                ClearNativeEffects();
            }
            catch (Exception cleanupError)
            {
                errors.Add(cleanupError);
            }

            window.Closed -= NativeWindow_Closed;
            NativeOwners.Remove(window);

            _nativeWindow = null;
            _dispatcher = null;

            if (errors.Count > 1)
                throw new AggregateException(errors).Flatten();

            throw;
        }
    }

    public void Open(bool activate = true)
        => ExecuteLifecycle(() => OpenCore(activate));

    private void OpenCore(bool activate)
    {
        VerifyAccess();

        if (!IsOpen)
        {
            if (DispatcherQueue.GetForCurrentThread() == null)
                throw new InvalidOperationException(
                    "Windows must be opened on a UI thread.");

            var window = _factory()
                ?? throw new InvalidOperationException(
                "The window factory returned null.");

            try
            {
                AttachCore(window);
            }
            catch (Exception attachError)
            {
                if (NativeOwners.TryGetValue(window, out _))
                    throw;

                try
                {
                    window.Close();
                }
                catch (Exception closeError)
                {
                    throw new AggregateException(
                        attachError, closeError).Flatten();
                }

                throw;
            }
        }

        if (activate)
            _nativeWindow!.Activate();
    }

    public void Activate() => Open();

    public void Close()
        => ExecuteLifecycle(() => _nativeWindow?.Close());

    private void NativeWindow_Closed(
        object sender,
        WindowEventArgs args)
    {
        if (sender is not Window window ||
            !ReferenceEquals(window, _nativeWindow))
            return;
        var wasBusy = _lifecycleBusy;
        _lifecycleBusy = true;

        var errors = new List<Exception>();

        try
        {
            window.Closed -= NativeWindow_Closed;

            try
            {
                ClearNativeEffects();
            }
            catch (Exception ex)
            {
                errors.Add(ex);
            }

            try
            {
                UnmountContent(detach: false);
            }
            catch (Exception ex)
            {
                errors.Add(ex);
            }
        }
        finally
        {
            NativeOwners.Remove(window);

            _nativeWindow = null;
            _dispatcher = null;

            _lifecycleBusy = wasBusy;
        }
        if (errors.Count > 0)
            throw new AggregateException(errors).Flatten();
    }

    private UIContainer RequireCompositionRoot()
    {
        VerifyAccess();
        return _root ?? throw new InvalidOperationException("Window does not have a content root.");
    }

    public dynamic? this[string name]
    {
        get => Get(name);
        set => RequireCompositionRoot().SetNamed(name, (object?)value);
    }

    public UIElement? Get(string name)
    {
        VerifyAccess();
        return _root?.Get(name);
    }

    public T? Get<T>(string name) where T : UIElement => Get(name) as T;

    public override bool TryGetMember(GetMemberBinder binder, out object? result)
    {
        result = Get(binder.Name);
        return result != null;
    }

    public override bool TrySetMember(SetMemberBinder binder, object? value)
        => RequireCompositionRoot().TrySetMember(binder, value);

    public override bool TryInvokeMember(InvokeMemberBinder binder, object?[]? args, out object? result)
    {
        if (binder.CallInfo.ArgumentNames.Count == 0 && args != null &&
            ((binder.Name == nameof(Add) && args.Length == 1) ||
             (binder.Name == nameof(Insert) && args.Length == 2 && args[0] is int index)))
            return RequireCompositionRoot().TryInvokeMember(binder, args, out result);

        return base.TryInvokeMember(binder, args, out result);
    }
}
