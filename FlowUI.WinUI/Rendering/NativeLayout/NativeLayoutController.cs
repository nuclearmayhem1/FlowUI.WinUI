using System;
using System.Reflection;
using System.Linq.Expressions;
using NativeReference = WinRT.ObjectReference<WinRT.Interop.IUnknownVftbl>;
using System.Runtime.InteropServices;
using Windows.Foundation;

namespace FlowUI.WinUI.Rendering;

public class NativeLayoutController<TNative>
    : NativeLayoutController
    where TNative : Microsoft.UI.Xaml.FrameworkElement
{
}

public class NativeLayoutController
    : DispatchProxy, ICustomQueryInterface
{
    private static readonly Guid UnknownId =
        new("00000000-0000-0000-C000-000000000046");

    private static readonly Guid InspectableId =
        new("AF86E2E0-B12D-4C6A-9C5A-D7AA65101E90");

    private static readonly Guid OverridesId =
        new("FFC6FD98-F38C-5904-9CE4-97A3427CF4BA");

    private static readonly Type OverrideMethods =
        typeof(Microsoft.UI.Xaml.FrameworkElement)
            .Assembly.GetType(
                "ABI.Microsoft.UI.Xaml.IFrameworkElementOverridesMethods",
                throwOnError: true)!;

    private static readonly Func<NativeReference, Size, Size> OriginalMeasure =
        CreateSizeForwarder("MeasureOverride");

    private static readonly Func<NativeReference, Size, Size> OriginalArrange =
        CreateSizeForwarder("ArrangeOverride");

    private static readonly MethodInfo OriginalApplyTemplate =
        GetOriginalMethod("OnApplyTemplate");

    private static readonly MethodInfo OriginalGoToElementState =
        GetOriginalMethod("GoToElementStateCore");

    private IntPtr _inner;
    private NativeReference? _innerOwner;

    private IntPtr _outerIdentity;
    private IntPtr _innerIdentity;

    private readonly Func<Size, Size> _measureOriginal;
    private readonly Func<Size, Size> _arrangeOriginal;

    public NativeLayoutController()
    {
        _measureOriginal = MeasureOriginal;
        _arrangeOriginal = ArrangeOriginal;
    }

    internal Func<Size, Func<Size, Size>, Size>? Measure
    {
        get;
        set;
    }

    internal Func<Size, Func<Size, Size>, Size>? Arrange
    {
        get;
        set;
    }

    internal void Initialize(IntPtr inner)
    {
        if (inner == IntPtr.Zero)
            throw new ArgumentException(
                "A native inner instance is required.",
                nameof(inner));

        if (_inner != IntPtr.Zero)
            throw new InvalidOperationException(
                "The controller is already initialized.");

        // FromAbi owns an additional reference. Release the transferred factory
        // reference so that the remaining lifetime is owned by C#/WinRT.
        // Keep this owner through Disconnect: native teardown may still invoke
        // the default layout overrides after renderer cleanup.
        _innerOwner = NativeReference.FromAbi(inner)
            ?? throw new InvalidOperationException("Unable to retain the native inner instance.");
        _inner = inner;
        Marshal.Release(inner);
    }

    internal IntPtr InnerPointer => _inner;

    internal IntPtr AcquireInnerIdentity()
    {
        try
        {
            return NativeIdentityResolver.AcquireIdentity(_inner);
        }
        finally
        {
            GC.KeepAlive(_innerOwner);
        }
    }

    internal void RegisterIdentities(
    Microsoft.UI.Xaml.FrameworkElement native)
    {
        if (_outerIdentity != IntPtr.Zero ||
            _innerIdentity != IntPtr.Zero)
            throw new InvalidOperationException(
                "Native identities are already registered.");

        try
        {
            _outerIdentity =
                NativeIdentityResolver.AcquireIdentity(native);

            _innerIdentity = AcquireInnerIdentity();

            NativeIdentityResolver.RegisterAlias(_outerIdentity, this);
            NativeIdentityResolver.RegisterAlias(_innerIdentity, this);
        }
        catch
        {
            ReleaseIdentities();
            throw;
        }
    }

    internal void ReleaseIdentities()
    {
        var outer = _outerIdentity;
        var inner = _innerIdentity;

        _outerIdentity = IntPtr.Zero;
        _innerIdentity = IntPtr.Zero;

        NativeIdentityResolver.RemoveAlias(outer, this);
        NativeIdentityResolver.RemoveAlias(inner, this);

        if (outer != IntPtr.Zero)
            Marshal.Release(outer);

        if (inner != IntPtr.Zero)
            Marshal.Release(inner);
    }

    internal void Disconnect()
    {
        Measure = null;
        Arrange = null;
    }

    internal void ReleaseInner()
    {
        var owner = _innerOwner;
        _innerOwner = null;
        _inner = IntPtr.Zero;
        owner?.Dispose();
    }

    private static MethodInfo GetOriginalMethod(string name)
        => OverrideMethods.GetMethod(
            name,
            BindingFlags.Static |
            BindingFlags.Public |
            BindingFlags.NonPublic)
        ?? throw new MissingMethodException(
            OverrideMethods.FullName, name);

    private object? InvokeOriginal(
        MethodInfo method,
        params object?[] arguments)
    {
        if (_inner == IntPtr.Zero)
            throw new InvalidOperationException(
                "The native inner instance is unavailable.");

        var iid = OverridesId;

        Marshal.ThrowExceptionForHR(
            Marshal.QueryInterface(
                _inner,
                ref iid,
                out var pointer));

        try
        {
            using var reference =
                WinRT.ObjectReference<
                    WinRT.Interop.IUnknownVftbl>
                    .FromAbi(pointer);

            var parameters =
                new object?[arguments.Length + 1];

            parameters[0] = reference;

            Array.Copy(
                arguments,
                0,
                parameters,
                1,
                arguments.Length);

            return method.Invoke(null, parameters);
        }
        finally
        {
            Marshal.Release(pointer);
            GC.KeepAlive(_innerOwner);
        }
    }

    // Resolve the projected method and compile its forwarding delegate once.
    // DispatchProxy and the transient native interface reference are retained:
    // composable activation/aggregation is unchanged.
    private static Func<NativeReference, Size, Size> CreateSizeForwarder(string name)
    {
        var method = GetOriginalMethod(name);
        var parameters = method.GetParameters();
        if (parameters.Length != 2 ||
            parameters[1].ParameterType != typeof(Size) ||
            method.ReturnType != typeof(Size))
            throw new InvalidOperationException($"Unexpected native layout signature: {name}.");

        var reference = Expression.Parameter(typeof(NativeReference), "reference");
        var size = Expression.Parameter(typeof(Size), "size");
        var call = Expression.Call(
            method,
            Expression.Convert(reference, parameters[0].ParameterType),
            size);

        return Expression.Lambda<Func<NativeReference, Size, Size>>(
            call, reference, size).Compile();
    }

    private Size ForwardSize(
        Func<NativeReference, Size, Size> forward,
        Size size)
    {
        if (_inner == IntPtr.Zero)
            throw new InvalidOperationException("The native inner instance is unavailable.");

        var iid = OverridesId;
        Marshal.ThrowExceptionForHR(
            Marshal.QueryInterface(_inner, ref iid, out var pointer));

        try
        {
            using var reference = NativeReference.FromAbi(pointer)
                ?? throw new InvalidOperationException("Unable to acquire native layout overrides.");
            return forward(reference, size);
        }
        finally
        {
            Marshal.Release(pointer);
            GC.KeepAlive(_innerOwner);
        }
    }

    private Size MeasureOriginal(Size available)
        => ForwardSize(OriginalMeasure, available);

    private Size ArrangeOriginal(Size final)
        => ForwardSize(OriginalArrange, final);

    private Size MeasureCore(Size available)
        => Measure is { } measure
            ? measure(available, _measureOriginal)
            : _measureOriginal(available);

    private Size ArrangeCore(Size final)
        => Arrange is { } arrange
            ? arrange(final, _arrangeOriginal)
            : _arrangeOriginal(final);

    protected override object? Invoke(
        MethodInfo? targetMethod,
        object?[]? args)
        => targetMethod?.Name switch
        {
            "MeasureOverride" =>
                MeasureCore((Size)args![0]!),

            "ArrangeOverride" =>
                ArrangeCore((Size)args![0]!),

            "OnApplyTemplate" =>
                InvokeOriginal(OriginalApplyTemplate),

            "GoToElementStateCore" =>
                InvokeOriginal(
                    OriginalGoToElementState,
                    args!),

            _ => throw new NotSupportedException(
                targetMethod?.Name)
        };

    public CustomQueryInterfaceResult GetInterface(
        ref Guid iid,
        out IntPtr pointer)
    {
        pointer = IntPtr.Zero;

        if (_inner == IntPtr.Zero ||
            iid == UnknownId ||
            iid == InspectableId ||
            iid == OverridesId)
        {
            return CustomQueryInterfaceResult.NotHandled;
        }

        var result = Marshal.QueryInterface(
            _inner,
            ref iid,
            out pointer);

        GC.KeepAlive(_innerOwner);
        return result >= 0 && pointer != IntPtr.Zero
            ? CustomQueryInterfaceResult.Handled
            : CustomQueryInterfaceResult.NotHandled;
    }
}