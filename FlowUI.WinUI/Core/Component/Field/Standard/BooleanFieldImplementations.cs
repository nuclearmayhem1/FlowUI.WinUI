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
    private static FieldImplementation<bool> BooleanImplementation() => new(p => Prepared<bool>((c, editable) =>
    {
        var toggle = new UIToggle(c.Value);
        toggle.Native(n => n.IsEnabled = editable && c.CanEdit);
        void Sync() => toggle.IsOn.Value = c.Value;
        toggle.OnToggled = value => { c.Edit(value); Sync(); };
        c.Synchronize(Sync);
        return toggle;
    }));
}
