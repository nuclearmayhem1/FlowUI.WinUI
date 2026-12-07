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
    private static FieldImplementation<T> EnumImplementation<T>() where T : struct, Enum
        => new(p => Prepared<T>((c, editable) =>
        {
            var values = Enum.GetValues<T>().Distinct().ToArray();
            var combo = new UIComboBox<T>();
            void Sync()
            {
                var current = c.Value;
                var items = values.Contains(current) ? values : values.Append(current).ToArray();
                combo.Items.Value = items;
                combo.SelectedIndex.Value = Array.IndexOf(items, current);
                combo.CanEdit.Value = editable && c.CanEdit;
            }
            combo.ItemFormatter = v => Enum.GetNames<T>().FirstOrDefault(n => EqualityComparer<T>.Default.Equals(Enum.Parse<T>(n), v)) ?? v.ToString();
            combo.OnSelectionCommitted = v => { c.Edit(v); Sync(); };
            c.Synchronize(Sync);
            return combo;
        }));
}
