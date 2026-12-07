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
    internal static FieldImplementation? Resolve(Type type)
    {
        var underlying = Nullable.GetUnderlyingType(type);
        if (underlying != null)
        {
            var inner = FieldImplementationRegistry.GetDefault(underlying) ?? Resolve(underlying);
            return inner == null ? null : (FieldImplementation)typeof(StandardFieldImplementations)
                .GetMethod(nameof(WrapNullable), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!
                .MakeGenericMethod(underlying).Invoke(null, new object[] { inner })!;
        }
        if (type.IsEnum) return (FieldImplementation)typeof(StandardFieldImplementations)
            .GetMethod(nameof(EnumImplementation), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!
            .MakeGenericMethod(type).Invoke(null, null)!;
        return type == typeof(bool) ? BooleanImplementation() :
            type == typeof(string) ? WrapReference(TextImplementation<string>(x => x, (string s, out string v) => { v = s; return true; }), "") :
            type == typeof(char) ? TextImplementation<char>(x => x.ToString(), char.TryParse, 1) :
            type == typeof(Guid) ? TextImplementation<Guid>(x => x.ToString("D"), Guid.TryParse) :
            Temporal(type) ?? Numeric(type);
    }

    private static PreparedFieldImplementation<T> Prepared<T>(Func<FieldContext<T>, bool, UIElement> factory, Func<T,T>? coerce = null)
        => new(c => factory(c, false), c => factory(c, true), coerce);

}
