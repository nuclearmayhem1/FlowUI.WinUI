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
    private delegate bool Parser<T>(string text, out T value);
    private static FieldImplementation<T> TextImplementation<T>(Func<T,string> format, Parser<T> parse, int maxLength = 0)
        => new(p => Prepared<T>((c, editable) => TextRepresentation(c, editable, format, parse, maxLength)));

    private static UITextBox TextRepresentation<T>(FieldContext<T> c, bool editable, Func<T,string> format, Parser<T> parse, int maxLength = 0)
    {
        var box = new UITextBox(format(c.Value));
        box.MaxLength.Value = maxLength;
        bool submitting = false;
        void Sync() { box.CanEdit.Value = editable && c.CanEdit; if (!submitting) box.Text.Value = format(c.Value); }
        void Commit(string text) { if (parse(text, out var value)) c.Edit(value); Sync(); }
        box.OnTextCommitted = Commit;
        if (c.Parameters.IsAlternateCommitment)
            box.OnTextChanged = text =>
            {
                if (!parse(text, out var value)) return;
                T actual;
                submitting = true;
                try { actual = c.Edit(value); }
                finally { submitting = false; }
                if (!EqualityComparer<T>.Default.Equals(value, actual)) Sync();
                box.SetCommitBaseline(format(actual));
            };
        c.Synchronize(Sync);
        return box;
    }
}
