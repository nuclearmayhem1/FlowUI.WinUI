using System;
using System.Runtime.InteropServices;
using Microsoft.UI.Xaml;
using WinRT;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace FlowUI.WinUI.Rendering;

internal static class NativeIdentityResolver
{
    private static readonly Guid UnknownId =
        new("00000000-0000-0000-C000-000000000046");

    internal static IntPtr AcquireIdentity(IntPtr pointer)
    {
        if (pointer == IntPtr.Zero)
            return IntPtr.Zero;

        var iid = UnknownId;

        Marshal.ThrowExceptionForHR(
            Marshal.QueryInterface(
                pointer, ref iid, out var identity));

        return identity;
    }

    internal static IntPtr AcquireIdentity(FrameworkElement native)
    {
        var pointer =
            MarshalInspectable<FrameworkElement>.FromManaged(native);

        try
        {
            return AcquireIdentity(pointer);
        }
        finally
        {
            if (pointer != IntPtr.Zero)
                Marshal.Release(pointer);

            GC.KeepAlive(native);
        }
    }

    internal static int AliasCount => Aliases.Count;

    private static readonly ConcurrentDictionary<
    IntPtr, WeakReference<NativeLayoutController>> Aliases = new();

    internal static void RegisterAlias(
        IntPtr identity,
        NativeLayoutController controller)
    {
        if (identity == IntPtr.Zero)
            return;

        Aliases[identity] = new(controller);
    }

    internal static NativeLayoutController? ResolveAlias(IntPtr identity)
    {
        if (identity == IntPtr.Zero ||
            !Aliases.TryGetValue(identity, out var reference))
            return null;

        if (reference.TryGetTarget(out var controller))
            return controller;

        Aliases.TryRemove(
            new KeyValuePair<IntPtr, WeakReference<NativeLayoutController>>(
                identity, reference));

        return null;
    }

    internal static void RemoveAlias(
        IntPtr identity,
        NativeLayoutController controller)
    {
        if (Aliases.TryGetValue(identity, out var reference) &&
            reference.TryGetTarget(out var registered) &&
            ReferenceEquals(registered, controller))
        {
            Aliases.TryRemove(
                new KeyValuePair<IntPtr, WeakReference<NativeLayoutController>>(
                    identity, reference));
        }
    }

}