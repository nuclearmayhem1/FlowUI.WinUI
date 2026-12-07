// NUMERICAL BLACK BOX. Keep numerical domain operations isolated here.
// Do not introduce presentation, native controls or reactive state.
using System;
using System.Collections.Generic;
using System.Numerics;

namespace FlowUI.WinUI.Core.Component;

internal static class NumericConstraintInterpreter
{
    internal static NumericDomain<T> Interpret<T>(ExpressionParameters parameters) where T : INumber<T>
    {
        var (minimum, maximum) = Limits<T>();
        bool boundedBelow = false, boundedAbove = false;
        bool constrained = false;
        T Read(object? value)
        {
            if (value is not T typed || T.IsNaN(typed))
                throw new InvalidOperationException($"Invalid numeric constraint for {typeof(T)}.");
            return typed;
        }
        void Lower(T value, bool strict)
        {
            constrained = boundedBelow = true;
            if (strict && !TryAdjacent(value, true, out value)) throw Empty<T>();
            if (minimum is null || value > minimum.Value) minimum = new Bound<T>(value);
        }
        void Upper(T value, bool strict)
        {
            constrained = boundedAbove = true;
            if (strict && !TryAdjacent(value, false, out value)) throw Empty<T>();
            if (maximum is null || value < maximum.Value) maximum = new Bound<T>(value);
        }
        foreach (var value in parameters.ValueGreaterThan) Lower(Read(value), true);
        foreach (var value in parameters.ValueGreaterThanOrEqual) Lower(Read(value), false);
        foreach (var value in parameters.ValueLessThan) Upper(Read(value), true);
        foreach (var value in parameters.ValueLessThanOrEqual) Upper(Read(value), false);
        foreach (var value in parameters.ValueEqual) { var v = Read(value); Lower(v, false); Upper(v, false); }
        var excluded = new HashSet<T>();
        foreach (var value in parameters.ValueNotEqual) excluded.Add(Read(value));
        while (minimum is not null && excluded.Contains(minimum.Value))
        {
            if (!TryAdjacent(minimum.Value, true, out T next)) throw Empty<T>();
            minimum = new Bound<T>(next);
        }
        while (maximum is not null && excluded.Contains(maximum.Value))
        {
            if (!TryAdjacent(maximum.Value, false, out T next)) throw Empty<T>();
            maximum = new Bound<T>(next);
        }
        if (minimum is not null && maximum is not null && minimum.Value > maximum.Value) throw Empty<T>();
        return new NumericDomain<T>(minimum, maximum, excluded, constrained, boundedBelow && boundedAbove);
    }

    internal static InvalidOperationException Empty<T>() => new($"Numeric constraints define an empty domain for {typeof(T)}.");

    private static (Bound<T>?, Bound<T>?) Limits<T>() where T : INumber<T>
    {
        Type t = typeof(T);
        if (t == typeof(BigInteger)) return (null, null);
        if (t == typeof(double) || t == typeof(float) || t == typeof(Half))
            return (new(T.CreateChecked(double.NegativeInfinity)), new(T.CreateChecked(double.PositiveInfinity)));
        object min, max;
        if (t == typeof(byte)) { min = byte.MinValue; max = byte.MaxValue; }
        else if (t == typeof(sbyte)) { min = sbyte.MinValue; max = sbyte.MaxValue; }
        else if (t == typeof(short)) { min = short.MinValue; max = short.MaxValue; }
        else if (t == typeof(ushort)) { min = ushort.MinValue; max = ushort.MaxValue; }
        else if (t == typeof(int)) { min = int.MinValue; max = int.MaxValue; }
        else if (t == typeof(uint)) { min = uint.MinValue; max = uint.MaxValue; }
        else if (t == typeof(long)) { min = long.MinValue; max = long.MaxValue; }
        else if (t == typeof(ulong)) { min = ulong.MinValue; max = ulong.MaxValue; }
        else if (t == typeof(nint)) { min = nint.MinValue; max = nint.MaxValue; }
        else if (t == typeof(nuint)) { min = nuint.MinValue; max = nuint.MaxValue; }
        else if (t == typeof(Int128)) { min = Int128.MinValue; max = Int128.MaxValue; }
        else if (t == typeof(UInt128)) { min = UInt128.MinValue; max = UInt128.MaxValue; }
        else if (t == typeof(decimal)) { min = decimal.MinValue; max = decimal.MaxValue; }
        else throw new NotSupportedException($"Unsupported numeric type {t}.");
        return (new((T)min), new((T)max));
    }

    internal static bool TryAdjacent<T>(T value, bool up, out T result) where T : INumber<T>
    {
        result = value;
        if (T.IsNaN(value) || (up ? T.IsPositiveInfinity(value) : T.IsNegativeInfinity(value))) return false;
        try
        {
            if (value is double d) result = (T)(object)(up ? Math.BitIncrement(d) : Math.BitDecrement(d));
            else if (value is float f) result = (T)(object)(up ? MathF.BitIncrement(f) : MathF.BitDecrement(f));
            else if (value is Half h) result = (T)(object)(up ? Half.BitIncrement(h) : Half.BitDecrement(h));
            else if (value is decimal m) result = (T)(object)AdjacentDecimal(m, up);
            else result = up ? checked(value + T.One) : checked(value - T.One);
            return up ? result > value : result < value;
        }
        catch (OverflowException) { return false; }
    }

    private static decimal AdjacentDecimal(decimal value, bool up)
    {
        var (n, denominator) = Rational(value);
        BigInteger limit = (BigInteger.One << 96) - 1;
        decimal? best = null;
        for (int scale = 0; scale <= 28; scale++)
        {
            BigInteger q = BigInteger.DivRem(n * BigInteger.Pow(10, scale), denominator, out var r);
            if (up) { if (r.Sign >= 0) q++; }
            else { if (r.Sign <= 0) q--; }
            if (BigInteger.Abs(q) > limit) continue;
            var magnitude = BigInteger.Abs(q);
            var candidate = new decimal(unchecked((int)(uint)(magnitude & uint.MaxValue)), unchecked((int)(uint)((magnitude >> 32) & uint.MaxValue)), unchecked((int)(uint)(magnitude >> 64)), q.Sign < 0, (byte)scale);
            if (best is null || (up ? candidate < best.Value : candidate > best.Value)) best = candidate;
        }
        return best ?? throw new OverflowException();
    }

    // Exact rational distances avoid overflow and floating-point midpoint rounding.
    private static (BigInteger, BigInteger) Rational<T>(T value) where T : INumber<T>
    {
        if (value is decimal m)
        {
            int[] b = decimal.GetBits(m);
            BigInteger n = (uint)b[0] + ((BigInteger)(uint)b[1] << 32) + ((BigInteger)(uint)b[2] << 64);
            return ((b[3] < 0 ? -n : n), BigInteger.Pow(10, (b[3] >> 16) & 255));
        }
        if (value is double || value is float || value is Half)
        {
            long bits = BitConverter.DoubleToInt64Bits(double.CreateChecked(value));
            int exponent = (int)((bits >> 52) & 2047);
            BigInteger n = bits & 0x000fffffffffffffL;
            if (exponent != 0) n += BigInteger.One << 52;
            if (bits < 0) n = -n;
            int shift = (exponent == 0 ? 1 : exponent) - 1075;
            return shift >= 0 ? (n << shift, BigInteger.One) : (n, BigInteger.One << -shift);
        }
        return (BigInteger.CreateChecked(value), BigInteger.One);
    }

    internal static T Nearest<T>(T value, T lower, T upper) where T : INumber<T>
    {
        if (T.IsNegativeInfinity(lower)) return T.IsPositiveInfinity(upper) ? lower : upper;
        if (T.IsPositiveInfinity(upper)) return lower;
        var (v, vd) = Rational(value);
        var (l, ld) = Rational(lower);
        var (u, ud) = Rational(upper);
        return (v * ld - l * vd) * ud <= (u * vd - v * ud) * ld ? lower : upper;
    }
}

internal sealed record Bound<T>(T Value);

internal sealed class NumericDomain<T> where T : INumber<T>
{
    private readonly HashSet<T> _excluded;
    private readonly bool _ordered;
    internal Bound<T>? Minimum { get; }
    internal Bound<T>? Maximum { get; }
    internal bool IsSingleton => Minimum is not null && Maximum is not null && Minimum.Value == Maximum.Value;
    internal bool AllowsNaN => !_ordered && (typeof(T) == typeof(double) || typeof(T) == typeof(float) || typeof(T) == typeof(Half));
    internal bool SupportsDouble => typeof(T) == typeof(byte) || typeof(T) == typeof(sbyte) || typeof(T) == typeof(short) || typeof(T) == typeof(ushort) || typeof(T) == typeof(int) || typeof(T) == typeof(uint) || typeof(T) == typeof(Half) || typeof(T) == typeof(float) || typeof(T) == typeof(double) || (IntPtr.Size == 4 && (typeof(T) == typeof(nint) || typeof(T) == typeof(nuint)));
    internal bool SupportsNumberBox => SupportsDouble && !AllowsNaN && Minimum is not null && Maximum is not null && T.IsFinite(Minimum.Value) && T.IsFinite(Maximum.Value) || SupportsDouble && typeof(T) != typeof(Half) && typeof(T) != typeof(float) && typeof(T) != typeof(double);
    internal bool HasExplicitBounds { get; }

    internal NumericDomain(Bound<T>? minimum, Bound<T>? maximum, HashSet<T> excluded, bool ordered, bool explicitBounds)
    {
        Minimum = minimum; Maximum = maximum; _excluded = excluded; _ordered = ordered; HasExplicitBounds = explicitBounds;
    }

    internal T Coerce(T value)
    {
        if (T.IsNaN(value)) { if (AllowsNaN) return value; value = T.Zero; }
        if (Minimum is not null && value < Minimum.Value) value = Minimum.Value;
        if (Maximum is not null && value > Maximum.Value) value = Maximum.Value;
        if (!_excluded.Contains(value)) return value;
        T lower = value, upper = value;
        bool down = true, up = true;
        while (down && _excluded.Contains(lower)) down = NumericConstraintInterpreter.TryAdjacent(lower, false, out lower) && (Minimum is null || lower >= Minimum.Value);
        while (up && _excluded.Contains(upper)) up = NumericConstraintInterpreter.TryAdjacent(upper, true, out upper) && (Maximum is null || upper <= Maximum.Value);
        if (!down && !up) throw NumericConstraintInterpreter.Empty<T>();
        return !down ? upper : !up ? lower : NumericConstraintInterpreter.Nearest(value, lower, upper);
    }

    internal bool TryGetSlider(out double minimum, out double maximum, out double step)
    {
        minimum = maximum = step = 0;
        if (!SupportsNumberBox || !HasExplicitBounds || IsSingleton || Minimum is null || Maximum is null) return false;
        minimum = double.CreateChecked(Minimum.Value); maximum = double.CreateChecked(Maximum.Value);
        bool floating = typeof(T) == typeof(Half) || typeof(T) == typeof(float) || typeof(T) == typeof(double);
        step = floating ? maximum / 1000 - minimum / 1000 : 1;
        return double.IsFinite(maximum - minimum) && double.IsFinite(step) && step > 0 && minimum + step > minimum && maximum - step < maximum;
    }
}
