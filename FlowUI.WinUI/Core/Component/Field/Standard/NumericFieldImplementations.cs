using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.Numerics;
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;

namespace FlowUI.WinUI.Core.Component.Field;

internal static partial class StandardFieldImplementations
{
    private static FieldImplementation? Numeric(Type type) =>
        type == typeof(byte) ? NumericImplementation<byte>() :
        type == typeof(sbyte) ? NumericImplementation<sbyte>() :
        type == typeof(short) ? NumericImplementation<short>() :
        type == typeof(ushort) ? NumericImplementation<ushort>() :
        type == typeof(int) ? NumericImplementation<int>() :
        type == typeof(uint) ? NumericImplementation<uint>() :
        type == typeof(long) ? NumericImplementation<long>() :
        type == typeof(ulong) ? NumericImplementation<ulong>() :
        type == typeof(nint) ? NumericImplementation<nint>() :
        type == typeof(nuint) ? NumericImplementation<nuint>() :
        type == typeof(Int128) ? NumericImplementation<Int128>() :
        type == typeof(UInt128) ? NumericImplementation<UInt128>() :
        type == typeof(Half) ? NumericImplementation<Half>() :
        type == typeof(float) ? NumericImplementation<float>() :
        type == typeof(double) ? NumericImplementation<double>() :
        type == typeof(decimal) ? NumericImplementation<decimal>() :
        type == typeof(BigInteger) ? NumericImplementation<BigInteger>() :
        null;
    private static FieldImplementation<T> NumericImplementation<T>() where T : INumber<T>
        => new(p => { var domain = NumericConstraintInterpreter.Interpret<T>(p); return Prepared<T>((c,e) => NumericRepresentation(c,e,domain), domain.Coerce); });

    internal static bool TryConvertNumericEdit<T>(double value, out T result) where T : INumber<T>
    {
        result = T.Zero;

        if (!double.IsFinite(value)) return false;

        bool requiresExactConversion =
            typeof(T) != typeof(Half) &&
            typeof(T) != typeof(float) &&
            typeof(T) != typeof(double) &&
            typeof(T) != typeof(decimal);

        try
        {
            var converted = T.CreateChecked(value);

            if (!T.IsFinite(converted)) return false;

            if (requiresExactConversion &&
                double.CreateChecked(converted) != value)
                return false;

            result = converted;
            return true;
        }
        catch (OverflowException)
        {
            return false;
        }
    }

    private static UIElement NumericRepresentation<T>(FieldContext<T> c, bool editable, NumericDomain<T> domain) where T : INumber<T>
    {
        if (domain.TryGetSlider(out var min, out var max, out var step))
        {
            var slider = new UISlider(double.CreateChecked(c.Value), min, max);
            slider.CommitOnRelease.Value = c.Parameters.IsAlternateCommitment;
            slider.Native(n => { n.IsEnabled = editable && c.CanEdit; n.StepFrequency = step; });
            void Sync() => slider.Value.Value = double.CreateChecked(c.Value);
            slider.OnValueCommitted = v => { if (TryConvertNumericEdit<T>(v, out var typed)) c.Edit(typed); Sync(); };
            c.Synchronize(Sync);
            return slider;
        }
        if (domain.SupportsNumberBox)
        {
            var box = new UINumberBox(double.CreateChecked(c.Value));
            box.Minimum.Value = double.CreateChecked(domain.Minimum!.Value);
            box.Maximum.Value = double.CreateChecked(domain.Maximum!.Value);
            void Sync() { box.CanEdit.Value = editable && c.CanEdit && !domain.IsSingleton; box.Value.Value = double.CreateChecked(c.Value); }
            void Commit(double v) { if (TryConvertNumericEdit<T>(v, out var typed)) c.Edit(typed); Sync(); }
            box.OnValueCommitted = Commit;
            // Native NumberBox currently reports committed changes only; do not submit twice.
            c.Synchronize(Sync);
            return box;
        }
        return TextRepresentation(c, editable && !domain.IsSingleton,
            v => v.ToString(typeof(T) == typeof(double) || typeof(T) == typeof(float) || typeof(T) == typeof(Half) ? "R" : null, CultureInfo.CurrentCulture),
            (string s, out T v) => T.TryParse(s, CultureInfo.CurrentCulture, out v));
    }
}
