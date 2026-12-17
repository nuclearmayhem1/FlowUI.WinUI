using System;
using System.Runtime.InteropServices;

namespace FlowUI.WinUI.Rendering;

internal static class NativeMemoryAccess
{
    [StructLayout(LayoutKind.Sequential)]
    private struct MemoryRegion
    {
        public IntPtr BaseAddress, AllocationBase;
        public uint AllocationProtect;
        public ushort PartitionId;
        public UIntPtr RegionSize;
        public uint State, Protect, Type;
    }

    [DllImport("kernel32.dll", ExactSpelling = true)]
    private static extern UIntPtr VirtualQuery(
        IntPtr address,
        out MemoryRegion info,
        UIntPtr length);

    private static bool TryQuery(
        nint address,
        int length,
        out uint protection)
    {
        protection = 0;

        if (address == 0 || length <= 0)
            return false;

        if (VirtualQuery(
            address,
            out var info,
            new UIntPtr((uint)Marshal.SizeOf<MemoryRegion>()))
            == UIntPtr.Zero)
            return false;

        if (info.State != 0x1000 ||
            (info.Protect & 0x100) != 0)
            return false;

        ulong start = unchecked((ulong)address.ToInt64());
        ulong regionStart =
            unchecked((ulong)info.BaseAddress.ToInt64());

        if (start < regionStart)
            return false;

        ulong offset = start - regionStart;
        ulong regionSize = info.RegionSize.ToUInt64();

        if (offset >= regionSize ||
            (ulong)length > regionSize - offset)
            return false;

        protection = info.Protect & 0xff;
        return true;
    }

    internal static bool IsReadable(nint address, int length)
        => TryQuery(address, length, out var protection) &&
           protection is 0x02 or 0x04 or 0x08
                      or 0x20 or 0x40 or 0x80;

    internal static bool IsWritable(nint address, int length)
        => TryQuery(address, length, out var protection) &&
           protection is 0x04 or 0x08 or 0x40 or 0x80;

    internal static bool IsExecutable(nint address)
        => TryQuery(address, 1, out var protection) &&
           protection is 0x10 or 0x20 or 0x40 or 0x80;

    internal static bool TryReadPointer(
        nint address,
        out nint value)
    {
        value = 0;

        if (!IsReadable(address, IntPtr.Size))
            return false;

        value = Marshal.ReadIntPtr(address);
        return true;
    }
}