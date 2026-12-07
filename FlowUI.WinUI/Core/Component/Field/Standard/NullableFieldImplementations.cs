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
    private static FieldImplementation<T?> WrapNullable<T>(FieldImplementation implementation) where T : struct
        => Presence<T?,T>((FieldImplementation<T>)implementation, v => v.HasValue, v => v.GetValueOrDefault(), v => v, null, default);
    private static FieldImplementation<T> WrapReference<T>(FieldImplementation<T> implementation, T initial) where T : class
        => Presence<T,T>(implementation, v => v != null, v => v, v => v, null!, initial);

    private static FieldImplementation<TOuter> Presence<TOuter,T>(FieldImplementation<T> implementation,
        Func<TOuter,bool> has, Func<TOuter,T> unwrap, Func<T,TOuter> wrap, TOuter absent, T initial)
        => new(p =>
        {
            bool requireNull = p.ValueEqual.Any(v => v is null);
            bool requirePresent = p.ValueNotEqual.Any(v => v is null) || p.ValueEqual.Any(v => v is not null) || p.ValueLessThan.Count != 0 || p.ValueLessThanOrEqual.Count != 0 || p.ValueGreaterThan.Count != 0 || p.ValueGreaterThanOrEqual.Count != 0;
            if (requireNull && requirePresent) throw new InvalidOperationException("Conflicting null constraints.");
            var innerParameters = ExpressionParameters.Empty;
            var lists = new[] { p.ValueLessThan, p.ValueLessThanOrEqual, p.ValueGreaterThan, p.ValueGreaterThanOrEqual, p.ValueEqual, p.ValueNotEqual };
            for (int i = 0; i < lists.Length; i++) foreach (var v in lists[i])
                if (v != null) innerParameters = innerParameters.Add(i, v);
                else if (i < 4) throw new InvalidOperationException("Null cannot be an ordered boundary.");
            if (requireNull) innerParameters = ExpressionParameters.Empty;
            if (p.IsAlternateCommitment) innerParameters = innerParameters.WithAlternateCommitment();
            var inner = (PreparedFieldImplementation<T>)implementation.Prepare(innerParameters);
            T CoerceInner(T v) => inner.Coerce == null ? v : inner.Coerce(v);
            TOuter Coerce(TOuter v) => requireNull ? absent : has(v) ? wrap(CoerceInner(unwrap(v))) : requirePresent ? wrap(CoerceInner(initial)) : absent;
            UIElement Create(FieldContext<TOuter> c, bool editable)
            {
                T last = has(c.Value) ? unwrap(c.Value) : CoerceInner(initial);
                var toggle = new UIToggle(has(c.Value));
                var callbacks = new List<Action>();
                bool Enabled() => editable && c.CanEdit && has(c.Value) && !requireNull;
                var childContext = new FieldContext<T>(() => has(c.Value) ? unwrap(c.Value) : last, Enabled,
                    v => { if (Enabled()) c.Edit(wrap(v)); }, innerParameters, callbacks.Add);
                var child = (editable ? inner.Editable : inner.NonEditable)(childContext);
                void Sync()
                {
                    if (has(c.Value)) last = unwrap(c.Value);
                    toggle.IsOn.Value = has(c.Value);
                    foreach (var callback in callbacks) callback();
                }
                toggle.Native(n => n.IsEnabled = editable && c.CanEdit && !requireNull && !requirePresent);
                toggle.OnToggled = v => { if (editable && !requireNull && !requirePresent) c.Edit(v ? wrap(last) : absent); Sync(); };
                var root = new UIStack(UIOrientation.Horizontal);
                root.With(toggle).With(child);
                c.Synchronize(Sync);
                return root;
            }
            return Prepared<TOuter>(Create, Coerce);
        });
}
