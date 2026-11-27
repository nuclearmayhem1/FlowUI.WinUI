using System;

namespace FlowUI.WinUI.Core;

public class UIField : UIElement
{
    private object? _value;
    public object? Value
    {
        get => _value;
        set
        {
            if (Equals(_value, value)) return;
            _value = value;
            OnPropertyChanged();
        }
    }

    private bool _isReadOnly = true;
    public bool IsReadOnly
    {
        get => _isReadOnly;
        set
        {
            if (_isReadOnly == value) return;
            _isReadOnly = value;
            OnPropertyChanged();
        }
    }

    public Action<object?>? OnEdited { get; set; }

    public void SetFromUI(object? value)
    {
        if (IsReadOnly || Equals(Value, value)) return;

        Value = value;
        OnEdited?.Invoke(value);
    }
}