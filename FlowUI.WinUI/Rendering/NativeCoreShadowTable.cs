using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using Windows.Foundation;

namespace FlowUI.WinUI.Rendering;

internal sealed class NativeCoreShadowTable
{
    private const int PrefixCount = 2;
    private const int ArrangeOverrideSlot = NativeCoreCompatibility.ArrangeOverrideSlot;

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate int MeasureCoreCallback(
        nint self,
        ulong availableSize,
        nint desiredSize);

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate int ArrangeCoreCallback(
        nint self,
        nint finalRect);

    private static readonly object Gate = new();

    private static readonly Dictionary<nint, NativeCoreShadowTable>
        Tables = new();

    internal nint Original { get; }
    internal nint Shadow { get; }
    internal int EntryCount { get; }

    internal nint OriginalMeasure { get; }
    internal nint OriginalArrange { get; }

    private readonly nint _allocation;
    private readonly nint _originalArrangeOverridePointer;
    private readonly MeasureCoreCallback _originalArrangeOverride;
    private readonly MeasureCoreCallback _arrangeOverrideCallback;
    private readonly nint _arrangeOverrideCallbackPointer;

    private readonly MeasureCoreCallback _originalMeasure;
    private readonly ArrangeCoreCallback _originalArrange;

    private readonly MeasureCoreCallback _measureCallback;
    private readonly ArrangeCoreCallback _arrangeCallback;

    private readonly nint _measureCallbackPointer;
    private readonly nint _arrangeCallbackPointer;

    private long _measureCount;
    private long _arrangeCount;

    internal long MeasureCount => Interlocked.Read(ref _measureCount);
    internal long ArrangeCount => Interlocked.Read(ref _arrangeCount);

    private NativeCoreShadowTable(
        NativeCoreResolver.Resolution resolution)
    {
        Original = resolution.Vtable;
        EntryCount = resolution.Profile.EntryCount;

        int prefixSize = PrefixCount * IntPtr.Size;
        int allocationSize =
            (PrefixCount + EntryCount) * IntPtr.Size;

        var source = Original - prefixSize;

        if (!NativeMemoryAccess.IsReadable(source, allocationSize))
            throw new InvalidOperationException(
                "Native vtable range is not readable.");

        OriginalMeasure = Marshal.ReadIntPtr(
            Original,
            NativeCoreCompatibility.MeasureSlot * IntPtr.Size);

        OriginalArrange = Marshal.ReadIntPtr(
            Original,
            NativeCoreCompatibility.ArrangeSlot * IntPtr.Size);

        var moduleBase = NativeCoreCompatibility.BaseAddress;

        if (OriginalMeasure != moduleBase + resolution.Profile.MeasureRva ||
            OriginalArrange != moduleBase + resolution.Profile.ArrangeRva)
            throw new InvalidOperationException(
                "Native layout dispatch targets have changed.");

        _originalMeasure =
            Marshal.GetDelegateForFunctionPointer<MeasureCoreCallback>(
                OriginalMeasure);

        _originalArrange =
            Marshal.GetDelegateForFunctionPointer<ArrangeCoreCallback>(
                OriginalArrange);

        if (EntryCount <= ArrangeOverrideSlot)
            throw new NotSupportedException("Native ArrangeOverride slot is unavailable.");
        _originalArrangeOverridePointer = Marshal.ReadIntPtr(Original, ArrangeOverrideSlot * IntPtr.Size);
        if (!NativeMemoryAccess.IsExecutable(_originalArrangeOverridePointer) ||
            !NativeCoreCompatibility.IsModuleAddress(_originalArrangeOverridePointer))
            throw new NotSupportedException("Native ArrangeOverride target is outside the verified module.");
        _originalArrangeOverride = Marshal.GetDelegateForFunctionPointer<MeasureCoreCallback>(_originalArrangeOverridePointer);
        _arrangeOverrideCallback = OnArrangeOverride;
        _arrangeOverrideCallbackPointer = Marshal.GetFunctionPointerForDelegate(_arrangeOverrideCallback);

        _measureCallback = OnMeasure;
        _arrangeCallback = OnArrange;

        _measureCallbackPointer =
            Marshal.GetFunctionPointerForDelegate(_measureCallback);

        _arrangeCallbackPointer =
            Marshal.GetFunctionPointerForDelegate(_arrangeCallback);

        _allocation = Marshal.AllocHGlobal(allocationSize);
        Shadow = _allocation + prefixSize;

        try
        {
            for (int i = -PrefixCount; i < EntryCount; i++)
            {
                int offset = i * IntPtr.Size;

                Marshal.WriteIntPtr(
                    Shadow,
                    offset,
                    Marshal.ReadIntPtr(Original, offset));
            }

            Marshal.WriteIntPtr(
                Shadow,
                NativeCoreCompatibility.MeasureSlot * IntPtr.Size,
                _measureCallbackPointer);

            Marshal.WriteIntPtr(
                Shadow,
                NativeCoreCompatibility.ArrangeSlot * IntPtr.Size,
                _arrangeCallbackPointer);

            Marshal.WriteIntPtr(Shadow, ArrangeOverrideSlot * IntPtr.Size, _arrangeOverrideCallbackPointer);

            if (!VerifyCopy())
                throw new InvalidOperationException(
                    "Native shadow vtable verification failed.");
        }
        catch
        {
            Marshal.FreeHGlobal(_allocation);
            throw;
        }
    }

    internal static NativeCoreShadowTable GetOrCreate(
        NativeCoreResolver.Resolution resolution)
    {
        lock (Gate)
        {
            if (Tables.TryGetValue(
                resolution.Vtable, out var existing))
                return existing;

            var table = new NativeCoreShadowTable(resolution);

            Tables.Add(resolution.Vtable, table);

            return table;
        }
    }

    internal bool VerifyCopy()
    {
        for (int i = -PrefixCount; i < EntryCount; i++)
        {
            int offset = i * IntPtr.Size;

            nint expected = i switch
            {
                NativeCoreCompatibility.MeasureSlot
                    => _measureCallbackPointer,

                NativeCoreCompatibility.ArrangeSlot
                    => _arrangeCallbackPointer,

                ArrangeOverrideSlot => _arrangeOverrideCallbackPointer,

                _ => Marshal.ReadIntPtr(Original, offset)
            };

            if (Marshal.ReadIntPtr(Shadow, offset) != expected)
                return false;
        }

        return
            Marshal.ReadIntPtr(
                Original,
                NativeCoreCompatibility.MeasureSlot * IntPtr.Size)
                == OriginalMeasure &&

            Marshal.ReadIntPtr(
                Original,
                NativeCoreCompatibility.ArrangeSlot * IntPtr.Size)
                == OriginalArrange &&

            Marshal.ReadIntPtr(Original, ArrangeOverrideSlot * IntPtr.Size) == _originalArrangeOverridePointer &&
            NativeMemoryAccess.IsExecutable(_arrangeOverrideCallbackPointer) &&
            NativeMemoryAccess.IsExecutable(_measureCallbackPointer) &&
            NativeMemoryAccess.IsExecutable(_arrangeCallbackPointer);
    }

    internal static int TableCount
    {
        get
        {
            lock (Gate)
                return Tables.Count;
        }
    }

    private int OnMeasure(
        nint self,
        ulong availableSize,
        nint desiredSize)
    {
        try
        {
            Interlocked.Increment(ref _measureCount);

            var hook = NativeCoreController.Find(self)?.Measure;
            if (hook == null)
                return _originalMeasure(self, availableSize, desiredSize);

            if (!NativeMemoryAccess.IsWritable(desiredSize, 8))
                return unchecked((int)0x80004003);

            int hr = 0;
            Size Original(Size constraints)
            {
                hr = _originalMeasure(self, PackSize(constraints, allowInfinity: true), desiredSize);
                if (hr < 0) Marshal.ThrowExceptionForHR(hr);
                return ReadSize(desiredSize);
            }

            var result = hook(UnpackSize(availableSize), Original);
            WriteSize(desiredSize, result);
            return hr;
        }
        catch (Exception ex)
        {
            return Marshal.GetHRForException(ex);
        }
    }

    private int OnArrange(
        nint self,
        nint finalRect)
    {
        try
        {
            Interlocked.Increment(ref _arrangeCount);

            var hook = NativeCoreController.Find(self)?.Arrange;
            if (hook == null)
                return _originalArrange(self, finalRect);

            if (!NativeMemoryAccess.IsReadable(finalRect, 16))
                return unchecked((int)0x80004003);

            var final = ReadSize(finalRect + 8);
            int hr = 0;
            Size Original(Size effective)
            {
                // Auto and pure displacement retain the caller's exact
                // native rectangle and require no unmanaged allocation.
                if (effective.Equals(final))
                {
                    hr = _originalArrange(self, finalRect);
                }
                else
                {
                    var rect = Marshal.AllocHGlobal(16);
                    try
                    {
                        Marshal.WriteInt64(rect, Marshal.ReadInt64(finalRect));
                        WriteSize(rect + 8, effective);
                        hr = _originalArrange(self, rect);
                    }
                    finally { Marshal.FreeHGlobal(rect); }
                }

                if (hr < 0) Marshal.ThrowExceptionForHR(hr);
                return effective;
            }

            hook(final, Original);
            return hr;
        }
        catch (Exception ex)
        {
            return Marshal.GetHRForException(ex);
        }
    }

    // ArrangeCore applies native alignment and natural-size constraints before
    // calling this virtual. Supply the independently resolved presentation extent
    // here and return it as ink size so native size-change bookkeeping still runs.
    private int OnArrangeOverride(nint self, ulong finalSize, nint inkSize)
    {
        try
        {
            var scope = NativeCoreController.Find(self)?.PresentationOverride;
            if (scope is not { } extent)
                return _originalArrangeOverride(self, finalSize, inkSize);
            if (!NativeMemoryAccess.IsWritable(inkSize, 8))
                return unchecked((int)0x80004003);
            var native = UnpackSize(finalSize);
            var effective = new Size(extent.Width ?? native.Width, extent.Height ?? native.Height);
            int hr = _originalArrangeOverride(self, PackSize(effective), inkSize);
            if (hr >= 0)
            {
                var actual = ReadSize(inkSize);
                WriteSize(inkSize, new Size(extent.Width ?? actual.Width, extent.Height ?? actual.Height));
            }
            return hr;
        }
        catch (Exception ex) { return Marshal.GetHRForException(ex); }
    }

    private static Size UnpackSize(ulong bits)
        => new(BitConverter.Int32BitsToSingle(unchecked((int)bits)),
               BitConverter.Int32BitsToSingle(unchecked((int)(bits >> 32))));

    private static ulong PackSize(Size size, bool allowInfinity = false)
    {
        static float ConvertDimension(double value, bool allowInfinity)
        {
            if (allowInfinity && double.IsPositiveInfinity(value))
                return float.PositiveInfinity;

            if (!double.IsFinite(value) || value < 0 || value > float.MaxValue)
                throw new InvalidOperationException(
                    "Resolved geometry exceeds the native size range.");

            return (float)value;
        }

        return (uint)BitConverter.SingleToInt32Bits(ConvertDimension(size.Width, allowInfinity)) |
               ((ulong)(uint)BitConverter.SingleToInt32Bits(ConvertDimension(size.Height, allowInfinity)) << 32);
    }

    private static Size ReadSize(nint pointer)
        => UnpackSize(unchecked((ulong)Marshal.ReadInt64(pointer)));

    private static void WriteSize(nint pointer, Size size)
        => Marshal.WriteInt64(pointer, unchecked((long)PackSize(size)));
}
