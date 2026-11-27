using Microsoft.UI.Xaml;
using System;

namespace FlowUI.WinUI.Core;

public abstract class Component<TComponent, TNative>
    : UIElement,
      IComponent,
      INativeConfigurable<TComponent, TNative>
    where TComponent : Component<TComponent, TNative>
    where TNative : FrameworkElement
{
    protected Component(string? name = null) : base(name)
    {
        if (this is not TComponent)
            throw new InvalidOperationException(
                "Invalid component type declaration.");
    }

    public TComponent Native(
        Action<TNative> configure,
        params string[] properties)
    {
        AddNativeConfiguration(configure, properties);

        return (TComponent)this;
    }

    protected abstract TNative Create();

    protected virtual void Configure(
        ComponentContext<TNative> context)
    { }

    protected virtual void Connect(
        ComponentContext<TNative> context)
    { }

    FrameworkElement IComponent.RenderComponent()
    {
        var native = Create();

        ArgumentNullException.ThrowIfNull(native);

        var context = new ComponentContext<TNative>(this, native);

        Configure(context);

        ApplyTemplateScopes(native);
        ApplyNativeConfigurations(native);

        Connect(context);

        return native;
    }
}