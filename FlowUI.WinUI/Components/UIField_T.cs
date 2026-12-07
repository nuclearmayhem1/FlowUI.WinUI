using FlowUI.WinUI.Core.Component;
using FlowUI.WinUI.Core.Component.Field;

namespace FlowUI.WinUI.Core;

public class UIField<T> : UIField
{
    public new T Value { get => (T)base.Value!; set => base.Value = value; }

    public UIField(T value = default!, string? name = null, FieldImplementation<T>? implementation = null)
        : base(typeof(T), value, name, implementation) { }

    private UIField(T value, FieldImplementation? implementation, ExpressionParameters parameters, bool canEdit)
        : base(typeof(T), value, null, implementation, parameters, canEdit) { }

    protected override UIElement CreateClone() => new UIField<T>(Value, Implementation, Parameters, CanEdit) { OnEdited = OnEdited };
}
