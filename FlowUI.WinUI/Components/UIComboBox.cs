using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.System;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FlowUI.WinUI.Components;

public class UIComboBox<T> : Component<UIComboBox<T>, ComboBox>
{
    public UIProperty<IReadOnlyList<T>> Items { get; }
    public UIProperty<int> SelectedIndex { get; }
    public UIProperty<bool> CanEdit { get; }
    public UIProperty<string> PlaceholderText { get; }
    public bool HasSelection => SelectedIndex.Value >= 0;
    public T? SelectedItem => HasSelection ? Items.Value[SelectedIndex.Value] : default;
    public Func<T, string>? ItemFormatter { get; set; }
    public Action<T>? OnSelectionCommitted { get; set; }
    private IReadOnlyList<T> _previous;

    public UIComboBox() : this(Array.Empty<T>()) { }
    public UIComboBox(IReadOnlyList<T> items) : this(items, -1) { }
    public UIComboBox(IReadOnlyList<T> items, int selectedIndex, string? name = null) : base(name)
    {
        _previous = items ?? throw new ArgumentNullException(nameof(items));
        Items = Property(nameof(Items), items, validate: x => x != null, onChanged: Reconcile);
        SelectedIndex = Property(nameof(SelectedIndex), selectedIndex, validate: x => x >= -1 && x < Items.Value.Count);
        CanEdit = Property(nameof(CanEdit), true);
        PlaceholderText = Property(nameof(PlaceholderText), "");
    }
    private void Reconcile(IReadOnlyList<T> items)
    {
        var index = SelectedIndex.Value;
        var old = _previous;
        _previous = items;
        if (index < 0) return;
        var comparer = EqualityComparer<T>.Default;
        var item = old[index];
        if (index < items.Count && comparer.Equals(items[index], item)) return;
        var next = -1;
        for (int i = 0; i < items.Count; i++) if (comparer.Equals(items[i], item)) { next = i; break; }
        SelectedIndex.Value = next;
    }
    protected override ComboBox Create() => new();
    protected override void Configure(ComponentContext<ComboBox> context)
    {
        context.Bind(Items, (n, items) => { n.ItemsSource = items.Select(x => ItemFormatter?.Invoke(x) ?? x?.ToString() ?? "null").ToArray(); n.SelectedIndex = SelectedIndex.Value; });
        context.Bind(SelectedIndex, (n, v) => n.SelectedIndex = v);
        context.Bind(CanEdit, (n, v) => n.IsEnabled = v);
        context.Bind(PlaceholderText, (n, v) => n.PlaceholderText = v);
    }
    protected override void Connect(ComponentContext<ComboBox> context)
    {
        var native = context.Native;
        bool open = false, cancelled = false, restoring = false;
        void Restore() { restoring = true; try { native.SelectedIndex = SelectedIndex.Value; } finally { restoring = false; } }
        void Commit()
        {
            int index = native.SelectedIndex;
            if (!CanEdit.Value || index < 0 || index >= Items.Value.Count) { Restore(); return; }
            if (index == SelectedIndex.Value) return;
            SelectedIndex.Value = index;
            OnSelectionCommitted?.Invoke(Items.Value[index]);
        }
        void Changed(object sender, SelectionChangedEventArgs e) { if (!context.IsSynchronizing && !restoring && !open) Commit(); }
        void Opened(object sender, object e) { open = true; cancelled = false; }
        void Closed(object sender, object e) { open = false; if (cancelled || context.IsSynchronizing) Restore(); else Commit(); }
        void Key(object sender, KeyRoutedEventArgs e) { if (open && e.Key == VirtualKey.Escape) { cancelled = true; Restore(); } }
        void Reset() { if (open) { cancelled = true; Restore(); } }
        context.OnCleanup(Items.Subscribe(Reset));
        context.OnCleanup(SelectedIndex.Subscribe(Reset));
        context.OnCleanup(CanEdit.Subscribe(Reset));
        context.Subscribe(() => native.SelectionChanged += Changed, () => native.SelectionChanged -= Changed);
        context.Subscribe(() => native.DropDownOpened += Opened, () => native.DropDownOpened -= Opened);
        context.Subscribe(() => native.DropDownClosed += Closed, () => native.DropDownClosed -= Closed);
        context.Subscribe(() => native.PreviewKeyDown += Key, () => native.PreviewKeyDown -= Key);
    }
    protected override UIElement CreateClone() => new UIComboBox<T>(Items.Value.ToArray(), SelectedIndex.Value)
    {
        CanEdit = { Value = CanEdit.Value }, PlaceholderText = { Value = PlaceholderText.Value },
        ItemFormatter = ItemFormatter, OnSelectionCommitted = OnSelectionCommitted
    };
}
