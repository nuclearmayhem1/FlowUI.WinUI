using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Numerics;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.UI.Composition;
using WinRT;

namespace FlowUI.WinUI.Rendering;

/// <summary>
/// Intercepts just IVisual.put_Offset. WinUI supplies its original offset;
/// FlowUI adds its independently owned displacement before forwarding.
/// </summary>
/// <remarks>
/// Windows x64 ABI interception using the fixed IVisual interface contract.
/// One process-lifetime shadow table per original vtable; each attachment
/// retains and releases its own interface reference.
/// </remarks>
internal sealed class NativeOffsetController : IDisposable
{
    private static readonly Guid VisualId = new("C0EEAB6C-C897-5AC6-A1C9-63ABD5055B9B");
    private const int OffsetSlot = 21;
    private const int SlotCount = 39;

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate int OffsetSetter(IntPtr self, Vector3 value);

    private static readonly object TablesGate = new();
    private static readonly Dictionary<IntPtr, ShadowTable> Tables = new();
    private static readonly HashSet<IntPtr> ShadowAddresses = new();

    // Shared for all objects with the same original native ABI table.
    // The table and reverse thunk remain rooted until process exit. Individual
    // controllers are removed and their native QI reference is released on detach.
    private sealed class ShadowTable
    {
        public readonly IntPtr Original, Shadow;
        public readonly OffsetSetter SetOriginal;
        private readonly OffsetSetter _callback;

        public readonly ConcurrentDictionary<IntPtr, NativeOffsetController> Active = new();

        public ShadowTable(IntPtr original)
        {
            Original = original;
            if (!NativeMemoryAccess.IsReadable(original, SlotCount * IntPtr.Size) ||
                !NativeMemoryAccess.TryReadPointer(original + OffsetSlot * IntPtr.Size, out var entry) ||
                !NativeMemoryAccess.IsExecutable(entry))
                throw new NotSupportedException("The IVisual offset vtable is not readable or its setter is not executable.");

            SetOriginal = Marshal.GetDelegateForFunctionPointer<OffsetSetter>(entry);
            _callback = OnOffset;
            Shadow = Marshal.AllocHGlobal(SlotCount * IntPtr.Size);

            try
            {
                for (int i = 0; i < SlotCount; i++)
                    Marshal.WriteIntPtr(Shadow, i * IntPtr.Size,
                        Marshal.ReadIntPtr(original, i * IntPtr.Size));

                Marshal.WriteIntPtr(Shadow, OffsetSlot * IntPtr.Size,
                    Marshal.GetFunctionPointerForDelegate(_callback));
            }
            catch
            {
                Marshal.FreeHGlobal(Shadow);
                throw;
            }
        }

        private int OnOffset(IntPtr self, Vector3 value)
        {
            try
            {
                // A late call after restoration still has a valid original
                // function. It must not access a retired controller.
                return Active.TryGetValue(self, out var controller)
                    ? controller.Forward(self, value)
                    : SetOriginal(self, value);
            }
            catch (Exception ex)
            {
                // Managed exceptions must never cross the native ABI boundary.
                return Marshal.GetHRForException(ex);
            }
        }
    }

    private readonly object _gate = new();
    private readonly ShadowTable _table;
    private IntPtr _interface;
    private Vector3 _nativeOffset;
    private Vector3 _displacement;
    private bool _attached;

    internal bool IsAttached
    {
        get { lock (_gate) return _attached; }
    }

    private NativeOffsetController(
        IntPtr pointer,
        ShadowTable table,
        Vector3 nativeOffset)
    {
        _interface = pointer;
        _table = table;
        _nativeOffset = nativeOffset;
    }

    public static NativeOffsetController Attach(Visual visual)
    {
        ArgumentNullException.ThrowIfNull(visual);

        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ||
            RuntimeInformation.ProcessArchitecture != Architecture.X64)
            throw new PlatformNotSupportedException(
                "FlowUI native offset interception is currently verified on Windows x64 only.");

        if (visual is not IWinRTObject)
            throw new InvalidOperationException("A native composition visual is required.");

        var inspectable = MarshalInspectable<Visual>.FromManaged(visual);
        if (inspectable == IntPtr.Zero)
            throw new InvalidOperationException("Unable to marshal the composition visual.");

        IntPtr pointer = IntPtr.Zero;
        try
        {
            var iid = VisualId;
            Marshal.ThrowExceptionForHR(
                Marshal.QueryInterface(inspectable, ref iid, out pointer));

            if (pointer == IntPtr.Zero || !IsWritable(pointer))
                throw new InvalidOperationException("The IVisual interface is unavailable or not writable.");

            var original = Marshal.ReadIntPtr(pointer);
            if (original == IntPtr.Zero)
                throw new InvalidOperationException("IVisual has no vtable.");

            var table = GetTable(original);
            var controller = new NativeOffsetController(pointer, table, visual.Offset);

            lock (controller._gate)
            {
                if (!table.Active.TryAdd(pointer, controller))
                    throw new InvalidOperationException("This IVisual already has an offset controller.");

                try
                {
                    if (Marshal.ReadIntPtr(pointer) != table.Original)
                        throw new InvalidOperationException("IVisual vtable changed during attachment.");

                    controller._attached = true;
                    Marshal.WriteIntPtr(pointer, table.Shadow);
                }
                catch
                {
                    controller._attached = false;
                    table.Active.TryRemove(pointer, out _);
                    throw;
                }
            }

            pointer = IntPtr.Zero; // transfer the QI reference
            return controller;
        }
        finally
        {
            if (pointer != IntPtr.Zero) Marshal.Release(pointer);
            Marshal.Release(inspectable);
        }
    }

    private static ShadowTable GetTable(IntPtr original)
    {
        lock (TablesGate)
        {
            if (ShadowAddresses.Contains(original))
                throw new InvalidOperationException("This IVisual already has an offset controller.");

            if (Tables.TryGetValue(original, out var table))
                return table;

            VerifyProjection();
            table = new ShadowTable(original);
            Tables.Add(original, table);
            ShadowAddresses.Add(table.Shadow);
            return table;
        }
    }

    private int Forward(IntPtr self, Vector3 value)
    {
        lock (_gate)
        {
            if (!_attached || self != _interface)
                return _table.SetOriginal(self, value);

            var effective = value + _displacement;
            Validate(effective);
            int result = _table.SetOriginal(self, effective);

            if (result >= 0)
                _nativeOffset = value;

            return result;
        }
    }

    public void SetDisplacement(Vector3 displacement)
    {
        Validate(displacement);

        lock (_gate)
        {
            if (!_attached || _interface == IntPtr.Zero)
                throw new ObjectDisposedException(nameof(NativeOffsetController));

            if (_displacement == displacement)
                return;

            var effective = _nativeOffset + displacement;
            Validate(effective);

            // Bypass our interceptor. Never treat the effective offset as
            // a new native input and never touch the transform matrix.
            Marshal.ThrowExceptionForHR(
                _table.SetOriginal(_interface, effective));

            _displacement = displacement;
        }
    }

    public void Dispose()
    {
        IntPtr release = IntPtr.Zero;
        try
        {
            lock (_gate)
            {
                if (!_attached)
                    return;

                if (!IsWritable(_interface) || Marshal.ReadIntPtr(_interface) != _table.Shadow)
                    throw new InvalidOperationException(
                        "IVisual vtable changed externally; refusing to overwrite it.");

                try
                {
                    if (_displacement != Vector3.Zero)
                        Marshal.ThrowExceptionForHR(
                            _table.SetOriginal(_interface, _nativeOffset));
                }
                finally
                {
                    var pointer = _interface;
                    Marshal.WriteIntPtr(pointer, _table.Original);
                    _attached = false;
                    _displacement = Vector3.Zero;
                    _interface = IntPtr.Zero;
                    _table.Active.TryRemove(pointer, out _);
                    release = pointer;
                }
            }
        }
        finally
        {
            // The shared table and callback remain valid after detach; only
            // the object-specific state and QI reference are released.
            if (release != IntPtr.Zero) Marshal.Release(release);
        }
    }

    private static void Validate(Vector3 value)
    {
        if (!float.IsFinite(value.X) || !float.IsFinite(value.Y) || !float.IsFinite(value.Z))
            throw new InvalidOperationException("Native displacement must be finite.");
    }

    private static void VerifyProjection()
    {
        var assembly = typeof(Visual).Assembly;
        var projected = assembly.GetType("Microsoft.UI.Composition.IVisual");

        if (projected != null &&
            projected.IsDefined(typeof(GuidAttribute), false) &&
            projected.GUID != VisualId)
            throw new InvalidOperationException("Unexpected IVisual interface ID.");

        // Some C#/WinRT versions expose no projected Vftbl metadata. The
        // known IID fixes the ABI layout, validated in the native playground.
        var table = assembly.GetType("ABI.Microsoft.UI.Composition.IVisual+Vftbl");
        if (table == null) return;

        foreach (var field in table.GetFields(
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
        {
            if (!field.Name.StartsWith("put_Offset", StringComparison.Ordinal) &&
                !field.Name.StartsWith("set_Offset", StringComparison.Ordinal))
                continue;

            int index;
            try { index = Marshal.OffsetOf(table, field.Name).ToInt32() / IntPtr.Size; }
            catch (ArgumentException) { return; }
            catch (TypeLoadException) { return; }

            if (index != OffsetSlot)
                throw new InvalidOperationException("Unexpected IVisual offset setter slot.");
            return;
        }
    }

    private static bool IsWritable(IntPtr address)
        => NativeMemoryAccess.IsWritable(address, IntPtr.Size);

}
