using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Core.Component;
using FlowUI.WinUI.Core.Component.Field;
using FlowUI.WinUI.Rendering;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Numerics;
using static FlowUI.WinUI.Core.Component.ExpressionExtensions;

namespace FlowUI.WinUI.Tests;

public static class FieldImplementationTest
{
    private static TestResult _result = null!;
    private static TestSection _section = null!;
    private static void Check(bool ok, string name) => _section.Assertions.Add(new(name, ok));
    private static void Group(string name, Action action)
    {
        _section = new(name); _result.Sections.Add(_section);
        try { action(); } catch (Exception e) { Check(false, "Unexpected exception: " + e); }
    }
    private static bool Throws<T>(Action action) where T : Exception
    { try { action(); return false; } catch (T) { return true; } }
    private static UIField Field<T>(LiftedExpression<T> expression)
    {
        var stack = new UIStack();
        var field = (UIField)stack.Add(expression)!;

        stack.Remove(field);

        return field;
    }
    private static void Mounted(UIField field, Action<ContentControl> action)
    {
        var host = WinUIRenderer.Mount(field);

        try { action((ContentControl)((Border)host).Child); }
        finally { WinUIRenderer.Unmount(host); }
    }

    private static FrameworkElement? Representation(ContentControl host)
        => (host.Content as Border)?.Child as FrameworkElement;

    private enum Sample { Zero, One, Alias = One, Two }
    private sealed record Person(string Name, int Age);
    private static void Representation<T>(T value, Type nativeType)
    {
        Group("Representation: " + typeof(T).Name, () =>
        {
            var field = new UIField<T>(value);
            Check(Equals(field.Value, value), "Initial value preserved");
            Mounted(field, host => Check(Representation(host)?.GetType() == nativeType, "Expected native representation: " + nativeType.Name));
        });
    }

    private static void VerifyConvertedEditDeduplication<T>(
    T initial, double first, double second, T expected)
    where T : INumber<T>
    {
        string name = typeof(T).Name;
        FieldContext<T>? context = null;

        var implementation = new FieldImplementation<T>(
            c => new UIText(c.Value.ToString()!),
            c => { context = c; return new UIText(c.Value.ToString()!); });

        var field = new UIField<T>(initial, implementation: implementation);
        int edits = 0;

        field.OnEdited = _ => edits++;

        Check(first != second,
            name + " native inputs are distinct");

        bool firstAccepted = StandardFieldImplementations.TryConvertNumericEdit<T>(first, out var firstValue);
        bool secondAccepted = StandardFieldImplementations.TryConvertNumericEdit<T>(second, out var secondValue);

        Check(firstAccepted && secondAccepted,
            name + " both conversions accepted");

        Check(firstValue == expected && secondValue == expected,
            name + " both conversions resolve to identical typed value");

        context!.Edit(firstValue);

        Check(field.Value == expected,
            name + " first converted edit becomes authoritative");

        Check(edits == 1,
            name + " first converted edit commits once");

        context.Edit(secondValue);

        Check(field.Value == expected,
            name + " second converted edit preserves authoritative value");

        Check(edits == 1,
            name + " distinct equivalent input suppresses redundant edit");
    }

    private static void VerifyNonFiniteConversion<T>() where T : INumber<T>
    {
        string name = typeof(T).Name;

        Check(!StandardFieldImplementations.TryConvertNumericEdit<T>(double.NaN, out _),
            name + " rejects NaN");

        Check(!StandardFieldImplementations.TryConvertNumericEdit<T>(double.PositiveInfinity, out _),
            name + " rejects positive infinity");

        Check(!StandardFieldImplementations.TryConvertNumericEdit<T>(double.NegativeInfinity, out _),
            name + " rejects negative infinity");
    }

    private static void VerifyFractionalSlider<T>(
    LiftedExpression<T> expression,
    double nativeValue,
    T expected,
    string name) where T : INumber<T>
    {
        var field = Field(expression);
        int edits = 0;

        field.OnEdited = _ => edits++;

        Mounted(field, host =>
        {
            Check(Representation(host) is Slider,
                name + " bounded slider representation");

            if (Representation(host) is not Slider slider) return;

            slider.Value = nativeValue;

            Check(Equals(field.Value, expected),
                name + " fractional conversion accepted");

            Check(edits == 1,
                name + " fractional conversion commits once");

            slider.Value = nativeValue;

            Check(Equals(field.Value, expected),
                name + " repeated native value preserves authoritative value");

            Check(edits == 1,
                name + " repeated native value suppresses redundant edit");
        });
    }
    public static TestResult Run()
    {
        var watch = Stopwatch.StartNew(); _result = new("Field Implementations");
        Group("Ordinary components", () =>
        {
            var text = new UITextBox("a"); int edits = 0;
            text.OnTextChanged = _ => edits++; text.OnTextCommitted = _ => edits++;
            text.Text.Value = "b";
            Check(edits == 0, "Programmatic text is silent");
            Check(text.CanEdit.Value && !text.AcceptsReturn.Value && text.MaxLength.Value == 0, "Text defaults");
            var number = new UINumberBox(5); number.OnValueCommitted = _ => edits++;
            number.Maximum.Value = 3;
            Check(number.Value.Value == 3 && edits == 0, "Number bounds coerce silently");
            var combo = new UIComboBox<string>(new[] { "a", "b", "b" }, 2);
            combo.Items.Value = new[] { "b", "a", "b" };
            Check(combo.SelectedIndex.Value == 2, "Preserve equal index");
            combo.Items.Value = new[] { "b", "a" };
            Check(combo.SelectedIndex.Value == 0, "First equal replacement");
            combo.Items.Value = new[] { "a" };
            Check(!combo.HasSelection, "Missing selection clears");
            var nullable = new UIComboBox<string?>(new string?[] { null }, 0);
            Check(nullable.HasSelection && nullable.SelectedItem == null, "Selected null distinct from no selection");
            var slider = new UISlider(5, 0, 10);
            Check(!slider.CommitOnRelease.Value, "Slider continuous default");
        });
        Group("Resolution and prepared contract", () =>
        {
            var previous = FieldImplementationRegistry.GetDefault(typeof(int));
            int preparations = 0, editable = 0, readOnly = 0, sync = 0;
            FieldContext<int>? context = null;
            var custom = new FieldImplementation<int>(p =>
            {
                preparations++;
                return new PreparedFieldImplementation<int>(c => { readOnly++; return new UIText(c.Value.ToString()); }, c =>
                {
                    editable++; context = c; c.Synchronize(() => sync++); return new UIText(c.Value.ToString());
                }, v => Math.Clamp(v, 0, 10));
            });
            try
            {
                FieldImplementationRegistry.SetDefault(custom);
                var field = new UIField<int>(20); int events = 0;
                field.OnEdited = _ => events++;
                Check(field.Value == 10 && preparations == 1 && editable == 1 && readOnly == 0, "Prepare once, coerce initial, construct applicable factory");
                field.Value = -5;
                Check(field.Value == 0 && events == 0 && sync == 2, "Programmatic coercion and synchronization");
                Check(context!.Edit(7) == 7 && events == 1, "Context edit returns authoritative value");
                Check(context.Edit(7) == 7 && events == 1, "Equal edit suppressed");
                field.OnEdited = _ => { events++; field.Value = 4; };
                Check(context.Edit(8) == 4, "Reentrant edit returns final value");
                var stale = context; field.CanEdit = false;
                Check(readOnly == 1 && preparations == 1 && !stale.CanEdit, "Permission reconstructs without preparation");
                Check(stale.Edit(9) == 4 && field.Value == 4, "Stale context rejected");
                var before = sync; field.Value = 2;
                Check(sync == before, "Old synchronization removed");
                field.SetFromUI(8); Check(field.Value == 2, "Authoritative permission gate");
                field.CanEdit = true;
                Check(editable == 2 && !stale.CanEdit, "New generation independent");
                var clone = field.Clone(); clone.Value = 9;
                Check(clone.Value == 9 && field.Value == 2 && preparations == 2, "Clone prepares independently");
                var explicitImpl = new FieldImplementation<int>(c => new UIText("explicit"), c => new UIText("explicit"));
                Check(new UIField<int>(20, implementation: explicitImpl).Value == 20, "Explicit overrides registry");
                Check(Throws<InvalidOperationException>(() => new UIField(typeof(bool), true, implementation: custom)), "Wrong implementation type rejected");
            }
            finally { if (previous == null) FieldImplementationRegistry.RemoveDefault(typeof(int)); else FieldImplementationRegistry.SetDefault(previous); }
        });

        Group("Fluent implementation resolution and lifecycle", () =>
        {
            int preparations = 0;
            int editable = 0;
            int readOnly = 0;

            ExpressionParameters? preparedParameters = null;
            FieldContext<int>? context = null;

            var implementation = new FieldImplementation<int>(p =>
            {
                preparations++;
                preparedParameters = p;

                return new PreparedFieldImplementation<int>(
                    c =>
                    {
                        readOnly++;
                        return new UIText("Read-only");
                    },
                    c =>
                    {
                        editable++;
                        context = c;
                        return new UIText("Editable");
                    },
                    v => Math.Clamp(v, 0, 10));
            });

            var root = new UIStack();

            Check(root.Add(5.Imp(implementation)) is UIText,
                "Implementation selection alone retains implicit solution");

            Check(preparations == 0,
                "Implicit solution does not prepare field implementation");

            var expression = !(0 <= ~5.Imp(implementation) <= 10);

            var field = Field(expression);

            Check(field.ValueType == typeof(int),
                "Fluent implementation preserves field type");

            Check(Equals(field.Value, 5),
                "Fluent implementation preserves initial value");

            Check(ReferenceEquals(field.Implementation, implementation),
                "Field retains explicit implementation");

            Check(ReferenceEquals(field.Parameters, expression.Parameters),
                "Field retains complete parameter snapshot");

            Check(preparations == 1,
                "Fluent implementation prepared exactly once");

            Check(editable == 1 && readOnly == 0,
                "Selected editable factory invoked");

            Check(ReferenceEquals(
                preparedParameters, expression.Parameters),
                "Preparation receives complete parameter snapshot");

            Check(preparedParameters != null &&
                preparedParameters.ValueGreaterThanOrEqual
                    .SequenceEqual(new object?[] { 0 }) &&
                preparedParameters.ValueLessThanOrEqual
                    .SequenceEqual(new object?[] { 10 }),
                "Preparation receives numerical constraints");

            Check(preparedParameters?.IsAlternateCommitment == true,
                "Preparation receives commitment parameter");

            Check(ReferenceEquals(
                context?.Parameters, expression.Parameters),
                "Field context receives complete parameter snapshot");

            int edits = 0;
            field.OnEdited = _ => edits++;

            field.Value = 20;

            Check(Equals(field.Value, 10),
                "Selected implementation controls coercion");

            Check(edits == 0,
                "Programmatic coercion remains silent");

            Check(context!.Edit(7) == 7 &&
                Equals(field.Value, 7),
                "Selected implementation edits authoritative field");

            Check(edits == 1,
                "Implementation edit commits exactly once");

            Mounted(field, host =>
            {
                Check(Representation(host) is TextBlock text &&
                    text.Text == "Editable",
                    "Explicit implementation overrides native slider");

                var stale = context;

                field.CanEdit = false;

                Check(Representation(host) is TextBlock disabled &&
                    disabled.Text == "Read-only",
                    "Selected read-only factory produces native presentation");

                Check(readOnly == 1 && preparations == 1,
                    "Permission change does not repeat preparation");

                Check(stale!.Edit(3) == 7 &&
                    Equals(field.Value, 7),
                    "Previous editable context becomes stale");

                field.CanEdit = true;

                Check(Representation(host) is TextBlock enabled &&
                    enabled.Text == "Editable",
                    "Selected editable presentation restored");

                Check(editable == 2 && preparations == 1,
                    "Editable reconstruction reuses preparation");

                Check(!ReferenceEquals(stale, context),
                    "Editable reconstruction creates independent context");
            });

            Check(!field.IsMounted,
                "Fluent implementation unmounts correctly");

            Mounted(field, host =>
            {
                Check(Representation(host) is TextBlock text &&
                    text.Text == "Editable",
                    "Fluent implementation survives remount");
            });

            var clone = field.Clone();

            Check(ReferenceEquals(clone.Implementation, implementation),
                "Clone retains selected implementation");

            Check(ReferenceEquals(clone.Parameters, field.Parameters),
                "Clone retains immutable parameter snapshot");

            Check(preparations == 2,
                "Clone prepares implementation independently");

            clone.Value = 3;

            Check(Equals(clone.Value, 3) &&
                Equals(field.Value, 7),
                "Clone retains independent authoritative value");

            Mounted(clone, host =>
            {
                Check(Representation(host) is TextBlock text &&
                    text.Text == "Editable",
                    "Clone uses selected native presentation");
            });

            var replacement = new FieldImplementation<int>(
                c => new UIText("Replacement"),
                c => new UIText("Replacement"));

            var replaced = Field(
                ~5.Imp(implementation).Implementation(replacement));

            Check(ReferenceEquals(replaced.Implementation, replacement),
                "Last selected implementation reaches field");

            Check(preparations == 2,
                "Superseded implementation is not prepared");

            Mounted(replaced, host =>
            {
                Check(Representation(host) is TextBlock text &&
                    text.Text == "Replacement",
                    "Last selected implementation controls native presentation");
            });

            var canonical = Field(~5.Implementation(replacement));
            var concise = Field(~5.Imp(replacement));

            Check(ReferenceEquals(
                canonical.Implementation, concise.Implementation),
                "Canonical and concise syntax resolve equivalently");

            Check(Equals(canonical.Value, concise.Value),
                "Canonical and concise syntax preserve equivalent values");
        });

        Group("Custom reference type", () =>
        {
            var implementation = new FieldImplementation<Person>(c => new UIText(c.Value.Name), c => new UIText(c.Value.Name));
            var field = new UIField<Person>(new Person("Ada", 30), implementation: implementation);
            Check(field.Value.Age == 30, "Custom type supported");
            field.SetFromUI(new Person("Ada", 31)); Check(field.Value.Age == 31, "Custom value edit");
            Check(Throws<InvalidOperationException>(() => new UIField<Person>(new Person("Ada", 30))), "Unsupported type actionable failure");
        });
        Group("Integral constraints", () =>
        {
            for (int n = -20; n <= 20; n++)
            {
                var field = Field(0 <= ~L(n) <= 10);
                Check(Equals(field.Value, Math.Clamp(n, 0, 10)), "Inclusive initial " + n);
                field.Value = n; Check(Equals(field.Value, Math.Clamp(n, 0, 10)), "Inclusive assignment " + n);
                var strict = Field(0 < ~L(n) < 10);
                Check(Equals(strict.Value, Math.Clamp(n, 1, 9)), "Strict initial " + n);
                var excluded = Field((0 <= ~L(n) <= 10) != 5);
                int expected = Math.Clamp(n, 0, 10); if (expected == 5) expected = 4;
                Check(Equals(excluded.Value, expected), "Excluded value " + n);
            }
            Check(Equals(Field(~L(99) == 3).Value, 3), "Equality singleton");
            Check(Equals(Field(((~L(5) != 5) != 4) != 6).Value, 3), "Multiple exclusions tie lower");
        });
        Group("Numeric boundaries", () =>
        {
            Check(Equals(Field(~L(long.MinValue) > long.MinValue).Value, long.MinValue + 1), "Int64 strict minimum");
            Check(Equals(Field(~L(ulong.MaxValue) < ulong.MaxValue).Value, ulong.MaxValue - 1), "UInt64 strict maximum");
            Check(Equals(Field(~L(0d) > 0d).Value, double.Epsilon), "Double next representable");
            Check(Equals(Field(~L(0f) > 0f).Value, float.Epsilon), "Single next representable");
            Check(Equals(Field(~L(0m) > 0m).Value, 0.0000000000000000000000000001m), "Decimal next representable");
            var huge = BigInteger.One << 200;
            Check(Equals(Field(~L(huge) > huge).Value, huge + 1), "BigInteger exact boundary");
        });
        Group("Bounded native representation and lifecycle", () =>
        {
            var field = Field(0 <= ~L(5) <= 10); int edits = 0; field.OnEdited = _ => edits++;
            Mounted(field, host =>
            {
                Check(Representation(host) is Slider, "Bounded integer slider");
                if (Representation(host) is not Slider slider) return;
                field.Value = 8; Check(slider.Value == 8 && edits == 0, "Programmatic native synchronization");
                slider.Value = 6; Check(Equals(field.Value, 6) && edits == 1, "Native edit committed once");
                field.CanEdit = false;
                Check(Representation(host) is Slider disabled && !disabled.IsEnabled && !ReferenceEquals(slider, disabled), "Permission rebuild and disable");
                field.CanEdit = true; Check(Representation(host) is Slider enabled && enabled.IsEnabled, "Permission restored");
            });
            Check(!field.IsMounted, "Unmount clears field native lifetime");
            Mounted(field, host => Check(Representation(host) is Slider s && s.Value == (int)field.Value!, "Remount authoritative value"));
        });

        Group("Direct numerical reverse conversion", () =>
        {
            Check(StandardFieldImplementations.TryConvertNumericEdit<int>(7d, out var integer) && integer == 7,
                "Exact integral conversion accepted");

            Check(!StandardFieldImplementations.TryConvertNumericEdit<int>(7.5d, out _),
                "Fractional integral conversion rejected");

            Check(!StandardFieldImplementations.TryConvertNumericEdit<byte>(256d, out _),
                "Byte overflow rejected");

            Check(!StandardFieldImplementations.TryConvertNumericEdit<uint>(-1d, out _),
                "Unsigned underflow rejected");

            Check(!StandardFieldImplementations.TryConvertNumericEdit<float>(double.MaxValue, out _),
                "Single positive overflow rejected");

            Check(!StandardFieldImplementations.TryConvertNumericEdit<float>(-double.MaxValue, out _),
                "Single negative overflow rejected");

            Check(!StandardFieldImplementations.TryConvertNumericEdit<Half>(double.MaxValue, out _),
                "Half positive overflow rejected");

            Check(!StandardFieldImplementations.TryConvertNumericEdit<Half>(-double.MaxValue, out _),
                "Half negative overflow rejected");

            Check(StandardFieldImplementations.TryConvertNumericEdit<float>(0.1d, out var single) && single == 0.1f,
                "Single representational rounding accepted");

            Check(StandardFieldImplementations.TryConvertNumericEdit<Half>(0.1d, out var half) && half == (Half)0.1d,
                "Half representational rounding accepted");

            Check(StandardFieldImplementations.TryConvertNumericEdit<double>(0.1d, out var number) && number == 0.1d,
                "Double precision preserved");

            VerifyNonFiniteConversion<byte>();
            VerifyNonFiniteConversion<sbyte>();
            VerifyNonFiniteConversion<short>();
            VerifyNonFiniteConversion<ushort>();
            VerifyNonFiniteConversion<int>();
            VerifyNonFiniteConversion<uint>();
            VerifyNonFiniteConversion<nint>();
            VerifyNonFiniteConversion<nuint>();
            VerifyNonFiniteConversion<Half>();
            VerifyNonFiniteConversion<float>();
            VerifyNonFiniteConversion<double>();
        });

        Group("Converted edit deduplication", () =>
        {
            VerifyConvertedEditDeduplication(
                (Half)0, 0.5d, 0.50001d, (Half)0.5d);

            VerifyConvertedEditDeduplication(
                0f, 0.5d, 0.500000001d, 0.5f);
        });

        Group("Numerical reverse conversion", () =>
        {
            VerifyFractionalSlider(
                0f <= ~L(0.5f) <= 1f,
                0.1d, 0.1f, "Single");

            VerifyFractionalSlider(
                (Half)0 <= ~L((Half)0.5) <= (Half)1,
                0.1d, (Half)0.1d, "Half");

            VerifyFractionalSlider(
                0d <= ~L(0.5d) <= 1d,
                0.1d, 0.1d, "Double");

            var integer = new UIField<int>(5);
            int integerEdits = 0;
            integer.OnEdited = _ => integerEdits++;

            Mounted(integer, host =>
            {
                Check(Representation(host) is NumberBox,
                    "Integral NumberBox representation");

                if (Representation(host) is not NumberBox box) return;

                box.Value = 7;
                Check(integer.Value == 7,
                    "Exact integral conversion accepted");
                Check(integerEdits == 1,
                    "Exact integral conversion commits once");

                box.Value = 7.5;
                Check(integer.Value == 7,
                    "Fractional integral conversion rejected");
                Check(integerEdits == 1,
                    "Rejected fractional conversion does not commit");

                box.Value = double.NaN;
                Check(integer.Value == 7,
                    "NaN does not become authoritative");
                Check(integerEdits == 1,
                    "NaN does not produce an edit");
            });

            var bounded = Field(
                (0f <= ~L(0.5f) <= 1f) != 0.25f);

            int boundedEdits = 0;
            bounded.OnEdited = _ => boundedEdits++;

            Mounted(bounded, host =>
            {
                Check(Representation(host) is Slider,
                    "Constrained Single slider representation");

                if (Representation(host) is not Slider slider) return;

                slider.Value = 0.25d;

                Check(bounded.Value is float value &&
                      value != 0.25f &&
                      value >= 0f &&
                      value <= 1f,
                    "Converted edit respects numerical exclusions");

                Check(boundedEdits == 1,
                    "Coerced fractional edit commits once");
            });
        });
        Group("Nullable and enum", () =>
        {
            var field = new UIField<int?>(null); Check(field.Value == null, "Absent nullable");
            field.Value = 8; Check(field.Value == 8, "Present nullable");
            field.Value = null; Check(field.Value == null, "Nullable cleared");
            var text = new UIField<string?>(null); Check(text.Value == null, "Absent string");
            text.Value = "hello"; Check(text.Value == "hello", "Present string");
            var e = new UIField<Sample>((Sample)42);
            Mounted(e, host =>
            {
                Check(Representation(host) is ComboBox, "Enum combo");
                if (Representation(host) is ComboBox combo)
                {
                    Check(combo.Items.Count == 4, "Aliases deduplicated and unnamed value retained");
                    Check(combo.SelectedIndex >= 0, "Unnamed value selected");
                }
            });
        });
        Group("Text conversion and reconciliation", () =>
        {
            var field = new UIField<long>(long.MaxValue); int edits = 0; field.OnEdited = _ => edits++;
            Mounted(field, host =>
            {
                Check(Representation(host) is TextBox, "Int64 uses lossless text");
                if (Representation(host) is TextBox box)
                {
                    Check(box.Text == long.MaxValue.ToString(CultureInfo.CurrentCulture), "Exact initial text");
                    field.Value = long.MinValue;
                    Check(box.Text == long.MinValue.ToString(CultureInfo.CurrentCulture) && edits == 0, "Exact programmatic text");
                }
            });
        });
        Representation(true, typeof(ToggleSwitch));
        Representation('x', typeof(TextBox));
        Representation((byte)5, typeof(NumberBox));
        Representation((sbyte)5, typeof(NumberBox));
        Representation((short)5, typeof(NumberBox));
        Representation((ushort)5, typeof(NumberBox));
        Representation(5, typeof(NumberBox));
        Representation(5u, typeof(NumberBox));
        Representation(5L, typeof(TextBox));
        Representation(5UL, typeof(TextBox));
        Representation((nint)5, IntPtr.Size == 4 ? typeof(NumberBox) : typeof(TextBox));
        Representation((nuint)5, IntPtr.Size == 4 ? typeof(NumberBox) : typeof(TextBox));
        Representation((Int128)5, typeof(TextBox));
        Representation((UInt128)5, typeof(TextBox));
        Representation((Half)0.5, typeof(TextBox));
        Representation(0.5f, typeof(TextBox));
        Representation(0.5d, typeof(TextBox));
        Representation(0.5m, typeof(TextBox));
        Representation(BigInteger.One << 200, typeof(TextBox));
        Representation(new DateTime(2020, 1, 1), typeof(TextBox));
        Representation(new DateTimeOffset(2020, 1, 1, 0, 0, 0, TimeSpan.Zero), typeof(TextBox));
        Representation(new DateOnly(2020, 1, 1), typeof(TextBox));
        Representation(new TimeOnly(12, 30), typeof(TextBox));
        Representation(TimeSpan.FromTicks(123456789), typeof(TextBox));
        Representation(Guid.Empty, typeof(TextBox));
        watch.Stop(); _result.Duration = watch.Elapsed; return _result;
    }
}
