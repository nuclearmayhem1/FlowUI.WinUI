using System;
using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using Microsoft.UI.Xaml;
using Windows.Foundation;

namespace FlowUI.WinUI.Rendering;

internal sealed class NativeCoreController : IDisposable
{
    private static readonly ConcurrentDictionary<nint, NativeCoreController>
        Active = new();

    private readonly FrameworkElement _native;
    private readonly NativeCoreShadowTable _table;
    private readonly nint _core;

    private nint _identity;
    private bool _disposed;

    internal Func<Size, Func<Size, Size>, Size>? Measure { get; set; }
    internal Func<Size, Func<Size, Size>, Size>? Arrange { get; set; }

    // Scoped to the original ArrangeCore call; null axes retain native behavior.
    internal (double? Width, double? Height)? PresentationOverride { get; set; }

    internal static NativeCoreController? Find(nint core)
        => Active.TryGetValue(core, out var controller) ? controller : null;

    internal static NativeCoreController? GetController(FrameworkElement native)
    {
        if (!native.DispatcherQueue.HasThreadAccess)
            throw new InvalidOperationException("Native core lookup requires UI-thread access.");

        var identity = NativeIdentityResolver.AcquireIdentity(native);
        if (identity == 0) return null;
        try
        {
            foreach (var controller in Active.Values)
                if (controller.IsAttached && controller._identity == identity)
                    return controller;
            return null;
        }
        finally
        {
            Marshal.Release(identity);
            GC.KeepAlive(native);
        }
    }

    internal nint Core => _core;

    internal NativeCoreShadowTable Table => _table;

    internal bool IsAttached => !_disposed;

    internal static int ActiveCount => Active.Count;

    private NativeCoreController(
        FrameworkElement native,
        NativeCoreResolver.Resolution resolution,
        NativeCoreShadowTable table,
        nint identity)
    {
        _native = native;
        _core = resolution.Core;
        _table = table;
        _identity = identity;
    }

    internal static NativeCoreController Attach(
        FrameworkElement native)
    {
        if (!native.DispatcherQueue.HasThreadAccess)
            throw new InvalidOperationException(
                "Native core attachment requires UI-thread access.");

        if (!NativeCoreCompatibility.IsSupported)
            throw new NotSupportedException(
                NativeCoreCompatibility.UnsupportedReason ?? "Native XAML runtime is unverified.");

        nint identity = NativeIdentityResolver.AcquireIdentity(native);

        if (identity == 0)
            throw new InvalidOperationException(
                "Native lifetime ownership could not be acquired.");

        try
        {
            if (!NativeCoreResolver.TryResolve(native, out var resolution))
                throw new NotSupportedException(
                    $"Native core interception is not supported for " +
                    $"{native.GetType().FullName}.");

            var table = NativeCoreShadowTable.GetOrCreate(resolution);

            var controller = new NativeCoreController(
                native,
                resolution,
                table,
                identity);

            if (!Active.TryAdd(resolution.Core, controller))
                throw new InvalidOperationException(
                    "Native core already registered.");

            try
            {
                if (!NativeMemoryAccess.IsWritable(
                    resolution.Core, IntPtr.Size))
                    throw new InvalidOperationException(
                        "Native core pointer is not writable.");

                if (Marshal.ReadIntPtr(resolution.Core) != table.Original)
                    throw new InvalidOperationException(
                        "Native instance vtable has changed.");

                Marshal.WriteIntPtr(
                    resolution.Core,
                    table.Shadow);

                identity = 0;

                return controller;
            }
            catch
            {
                Active.TryRemove(resolution.Core, out _);
                throw;
            }
        }
        finally
        {
            if (identity != 0)
                Marshal.Release(identity);

            GC.KeepAlive(native);
        }
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        if (!_native.DispatcherQueue.HasThreadAccess)
            throw new InvalidOperationException(
                "Native core restoration requires UI-thread access.");

        if (!NativeMemoryAccess.IsWritable(_core, IntPtr.Size))
            throw new InvalidOperationException(
                "Native core pointer is no longer writable.");

        if (Marshal.ReadIntPtr(_core) != _table.Shadow)
            throw new InvalidOperationException(
                "Native instance vtable has changed externally.");

        Marshal.WriteIntPtr(_core, _table.Original);

        Active.TryRemove(_core, out _);

        _disposed = true;
        Measure = null;
        Arrange = null;
        PresentationOverride = null;

        var identity = _identity;
        _identity = 0;

        if (identity != 0)
            Marshal.Release(identity);

        GC.KeepAlive(_native);
    }
}