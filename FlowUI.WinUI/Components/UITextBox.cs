using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.System;
using System;

namespace FlowUI.WinUI.Components;

public class UITextBox : Component<UITextBox, TextBox>
{
    public UIProperty<string> Text { get; }
    public UIProperty<string> PlaceholderText { get; }
    public UIProperty<bool> CanEdit { get; }
    public UIProperty<bool> AcceptsReturn { get; }
    public UIProperty<int> MaxLength { get; }
    public Action<string>? OnTextChanged { get; set; }
    public Action<string>? OnTextCommitted { get; set; }
    private string _baseline;
    private bool _editing;

    public UITextBox(string text = "", string? name = null) : base(name)
    {
        _baseline = text;
        Text = Property(nameof(Text), text, validate: x => x != null,
            onChanged: x => { if (!_editing) _baseline = x; });
        PlaceholderText = Property(nameof(PlaceholderText), "");
        CanEdit = Property(nameof(CanEdit), true);
        AcceptsReturn = Property(nameof(AcceptsReturn), false);
        MaxLength = Property(nameof(MaxLength), 0, validate: x => x >= 0);
    }

    internal void SetCommitBaseline(string text) => _baseline = text;

    protected override TextBox Create() => new();
    protected override void Configure(ComponentContext<TextBox> context)
    {
        context.Bind(Text, (n, v) => { if (n.Text != v) n.Text = v; });
        context.Bind(PlaceholderText, (n, v) => n.PlaceholderText = v);
        context.Bind(CanEdit, (n, v) => n.IsReadOnly = !v);
        context.Bind(AcceptsReturn, (n, v) => n.AcceptsReturn = v);
        context.Bind(MaxLength, (n, v) => n.MaxLength = v);
    }
    protected override void Connect(ComponentContext<TextBox> context)
    {
        var native = context.Native;
        _baseline = Text.Value;
        void Changed(object sender, TextChangedEventArgs e)
        {
            if (context.IsSynchronizing || !CanEdit.Value || Text.Value == native.Text) return;
            _editing = true;
            try { Text.Value = native.Text; }
            finally { _editing = false; }
            OnTextChanged?.Invoke(Text.Value);
        }
        void Commit()
        {
            if (!CanEdit.Value || Text.Value == _baseline) return;
            _baseline = Text.Value;
            OnTextCommitted?.Invoke(_baseline);
        }
        void Lost(object sender, Microsoft.UI.Xaml.RoutedEventArgs e) => Commit();
        void Key(object sender, KeyRoutedEventArgs e)
        {
            if (!CanEdit.Value) return;
            if (e.Key == VirtualKey.Escape) { Text.Value = _baseline; e.Handled = true; }
            else if (e.Key == VirtualKey.Enter && !AcceptsReturn.Value) { Commit(); e.Handled = true; }
        }
        context.Subscribe(() => native.TextChanged += Changed, () => native.TextChanged -= Changed);
        context.Subscribe(() => native.LostFocus += Lost, () => native.LostFocus -= Lost);
        context.Subscribe(() => native.KeyDown += Key, () => native.KeyDown -= Key);
    }
    protected override UIElement CreateClone() => new UITextBox(Text.Value)
    {
        PlaceholderText = { Value = PlaceholderText.Value }, CanEdit = { Value = CanEdit.Value },
        AcceptsReturn = { Value = AcceptsReturn.Value }, MaxLength = { Value = MaxLength.Value },
        OnTextChanged = OnTextChanged, OnTextCommitted = OnTextCommitted
    };
}
