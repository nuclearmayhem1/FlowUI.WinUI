using System;
using System.Runtime.InteropServices;
using Microsoft.UI.Xaml;
using WinRT;

namespace FlowUI.WinUI.Rendering;

internal static class NativeCoreResolver
{
    private const int PeerCoreOffset = 0x88;
    // Verified base-class offsets for the exact image in NativeCoreCompatibility.
    // The two legitimate COM interface pointers must independently locate
    // the same native peer; the core must reciprocally identify that peer.
    private const int FrameworkToPeer = -0x110;
    private const int UIToPeer = -0xb0;
    private const int CoreToPeer = 0x28;

    // Observed ABI IIDs. The projected interface types are internal to WinUI.
    private static readonly Guid FrameworkElementId =
        new("fe08f13d-dc6a-5495-ad44-c2d8d21863b0");

    private static readonly Guid UIElementId =
        new("c3c01020-320c-5cf6-9d24-d396bbfa4d8b");

    internal readonly record struct Resolution(
        nint Core,
        nint Vtable,
        NativeCoreCompatibility.VtableProfile Profile,
        bool ManagedDerived)
    {
        internal string? Route { get; init; }
    }

    internal static bool TryResolve(
        FrameworkElement native,
        out Resolution resolution)
        => TryResolve(native, out resolution, null);

    internal static bool TryResolve(
        FrameworkElement native,
        out Resolution resolution,
        Action<string>? trace)
    {
        resolution = default;
        if (!NativeCoreCompatibility.IsSupported ||
            !native.DispatcherQueue.HasThreadAccess)
        {
            trace?.Invoke("REJECT | Runtime or UI-thread access unsupported");
            return false;
        }

        nint identity = 0;
        try
        {
            identity = NativeIdentityResolver.AcquireIdentity(native);
            if (identity == 0)
                return false;

            if (TryResolveDirect(native, identity, out resolution))
            {
                trace?.Invoke($"RESOLVED | {resolution.Route}: {resolution.Profile.Name}");
                return true;
            }

            trace?.Invoke("Direct resolution rejected; querying native base interfaces");

            if (!TryAcquireInterfaces(identity, out var interfaces))
            {
                trace?.Invoke("REJECT | Verified XAML base interfaces unavailable");
                return false;
            }

            using (interfaces)
            {
                trace?.Invoke($"IFrameworkElement: {Address(interfaces.Framework)}; table RVA {Rva(interfaces.FrameworkTable)}");
                trace?.Invoke($"IUIElement: {Address(interfaces.UI)}; table RVA {Rva(interfaces.UITable)}");

                // Both actual QI results must belong to this controlling identity.
                if (!HasIdentity(interfaces.Framework, identity) ||
                    !HasIdentity(interfaces.UI, identity))
                {
                    trace?.Invoke("REJECT | Base interface identity mismatch");
                    return false;
                }

                if (TryResolveInterfaces(interfaces, out resolution, trace))
                    return true;

                trace?.Invoke("REJECT | No unambiguous verified native peer/core relationship");
                return false;
            }
        }
        finally
        {
            if (identity != 0)
                Marshal.Release(identity);

            GC.KeepAlive(native);
        }
    }

    private static bool TryResolveDirect(
        FrameworkElement native,
        nint identity,
        out Resolution resolution)
    {
        if (identity != 0 &&
            TryReadNativeTable(identity, out _) &&
            TryResolvePeer(identity - (PeerCoreOffset - NativeCoreCompatibility.OrdinaryCoreOffset),
                false, out resolution))
        {
            resolution = resolution with { Route = "Canonical identity" };
            return true;
        }

        if (native is IWinRTObject winrt && winrt.NativeObject is { } reference)
        {
            try
            {
                var origin = reference.ThisPtr;
                if (TryReadNativeTable(origin, out _) &&
                    TryResolvePeer(origin + (NativeCoreCompatibility.ManagedCoreOffset - PeerCoreOffset),
                        true, out resolution))
                {
                    resolution = resolution with { Route = "NativeObject" };
                    return true;
                }
            }
            finally { GC.KeepAlive(reference); }
        }

        // Only construction of a projected type without a public constructor
        // can require the retained legacy composable activation path.
        if (native.GetType().GetConstructor(Type.EmptyTypes) == null &&
            NativeLayoutFactory.GetController(native) is { } composable &&
            composable.InnerPointer != 0 &&
            TryResolvePeer(composable.InnerPointer + 0x10, false, out resolution))
        {
            resolution = resolution with { Route = "Composable inner" };
            return true;
        }

        resolution = default;
        return false;
    }

    private static bool TryResolveInterfaces(
        InterfacePair interfaces,
        out Resolution resolution,
        Action<string>? trace)
    {
        resolution = default;
        var peer = interfaces.Framework + FrameworkToPeer;
        if (peer != interfaces.UI + UIToPeer ||
            !TryResolvePeer(peer, false, out resolution))
            return false;

        resolution = resolution with { Route = "Base interfaces (verified round trip)" };
        trace?.Invoke($"RESOLVED | {resolution.Route}: {resolution.Profile.Name}; peer {Address(peer)}; core {Address(resolution.Core)}");
        return true;
    }

    private static bool TryResolvePeer(nint peer, bool managedDerived, out Resolution resolution)
    {
        resolution = default;

        if (!TryReadNativeTable(peer, out _) ||
            !TryResolveCandidate(peer, PeerCoreOffset, managedDerived, out var candidate) ||
            !NativeMemoryAccess.TryReadPointer(candidate.Core + CoreToPeer, out var reciprocal) ||
            UntagPeer(reciprocal) != peer)
            return false;

        resolution = candidate;
        return true;
    }

    private static nint UntagPeer(nint pointer)
        => (nint)(pointer.ToInt64() & ~1L);

    private static bool HasIdentity(nint pointer, nint expected)
    {
        nint identity = 0;
        try
        {
            identity = NativeIdentityResolver.AcquireIdentity(pointer);
            return identity == expected;
        }
        finally
        {
            if (identity != 0)
                Marshal.Release(identity);
        }
    }

    private readonly record struct InterfacePair(
        nint Framework, nint UI, nint FrameworkTable, nint UITable) : IDisposable
    {
        public void Dispose()
        {
            if (UI != 0) Marshal.Release(UI);
            if (Framework != 0) Marshal.Release(Framework);
        }
    }

    private static bool TryAcquireInterfaces(nint source, out InterfacePair result)
    {
        result = default;
        if (source == 0)
            return false;

        nint framework = 0;
        nint ui = 0;
        try
        {
            var f = FrameworkElementId;
            var u = UIElementId;
            if (Marshal.QueryInterface(source, ref f, out framework) < 0 ||
                framework == 0 ||
                Marshal.QueryInterface(source, ref u, out ui) < 0 ||
                ui == 0 ||
                !TryReadNativeTable(framework, out var frameworkTable) ||
                !TryReadNativeTable(ui, out var uiTable))
                return false;

            result = new(framework, ui, frameworkTable, uiTable);
            framework = ui = 0;
            return true;
        }
        finally
        {
            if (ui != 0) Marshal.Release(ui);
            if (framework != 0) Marshal.Release(framework);
        }
    }

    private static bool TryReadNativeTable(nint origin, out nint table)
    {
        table = 0;
        if (!NativeMemoryAccess.TryReadPointer(origin, out table) ||
            !IsNativeModuleAddress(table) ||
            !NativeMemoryAccess.IsReadable(table, 3 * IntPtr.Size))
            return false;

        // Its first three entries must resemble a native COM table from the
        // same verified image. No calls are made through a speculative pointer.
        for (int i = 0; i < 3; i++)
        {
            if (!NativeMemoryAccess.TryReadPointer(table + i * IntPtr.Size, out var target) ||
                !IsNativeModuleAddress(target) ||
                !NativeMemoryAccess.IsExecutable(target))
                return false;
        }

        return true;
    }

    private static bool TryResolveCandidate(
        nint origin,
        int offset,
        bool managedDerived,
        out Resolution resolution)
    {
        resolution = default;
        if (origin == 0 ||
            !NativeMemoryAccess.TryReadPointer(origin + offset, out var core) ||
            core == 0 ||
            !NativeMemoryAccess.IsWritable(core, IntPtr.Size) ||
            !NativeMemoryAccess.TryReadPointer(core, out var vtable) ||
            !NativeCoreCompatibility.TryResolve(vtable, out var profile) ||
            !NativeMemoryAccess.IsReadable(vtable, profile.EntryCount * IntPtr.Size))
            return false;

        if (!NativeMemoryAccess.TryReadPointer(
                vtable + NativeCoreCompatibility.MeasureSlot * IntPtr.Size, out var measure) ||
            !NativeMemoryAccess.TryReadPointer(
                vtable + NativeCoreCompatibility.ArrangeSlot * IntPtr.Size, out var arrange))
            return false;

        var moduleBase = NativeCoreCompatibility.BaseAddress;
        if (measure != moduleBase + profile.MeasureRva ||
            arrange != moduleBase + profile.ArrangeRva ||
            !NativeMemoryAccess.IsExecutable(measure) ||
            !NativeMemoryAccess.IsExecutable(arrange))
            return false;

        resolution = new(core, vtable, profile, managedDerived);
        return true;
    }

    private static bool IsNativeModuleAddress(nint address)
    {
        return NativeCoreCompatibility.IsModuleAddress(address);
    }

    private static string Address(nint address) => $"0x{address.ToInt64():X16}";
    private static string Rva(nint address)
        => $"0x{address.ToInt64() - NativeCoreCompatibility.BaseAddress.ToInt64():X}";
}
