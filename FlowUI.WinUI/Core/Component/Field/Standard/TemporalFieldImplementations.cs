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
    private static FieldImplementation? Temporal(Type type) =>
        type == typeof(DateTime) ? TextImplementation<DateTime>(v => v.ToString("O", CultureInfo.InvariantCulture), (string s, out DateTime v) => DateTime.TryParseExact(s, "O", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out v)) :
        type == typeof(DateTimeOffset) ? TextImplementation<DateTimeOffset>(v => v.ToString("O", CultureInfo.InvariantCulture), (string s, out DateTimeOffset v) => DateTimeOffset.TryParseExact(s, "O", CultureInfo.InvariantCulture, DateTimeStyles.None, out v)) :
        type == typeof(DateOnly) ? TextImplementation<DateOnly>(v => v.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), (string s, out DateOnly v) => DateOnly.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out v)) :
        type == typeof(TimeOnly) ? TextImplementation<TimeOnly>(v => v.ToString("O", CultureInfo.InvariantCulture), (string s, out TimeOnly v) => TimeOnly.TryParseExact(s, "O", CultureInfo.InvariantCulture, DateTimeStyles.None, out v)) :
        type == typeof(TimeSpan) ? TextImplementation<TimeSpan>(v => v.ToString("c", CultureInfo.InvariantCulture), (string s, out TimeSpan v) => TimeSpan.TryParseExact(s, "c", CultureInfo.InvariantCulture, out v)) : null;
}
