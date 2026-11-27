using FlowUI.WinUI.Rendering;
using Microsoft.UI.Xaml;
using System;

namespace FlowUI.WinUI.Core;

public abstract class ContainerComponent<TComponent, TNative>
    : UIContainer,
      IComponent,
      INativeConfigurable<TComponent, TNative>
    where TComponent : ContainerComponent<TComponent, TNative>
    where TNative : FrameworkElement
{
    protected ContainerComponent(string? name = null) : base(name)
    {
        if (this is not TComponent)
            throw new InvalidOperationException(
                "Invalid component type declaration.");
    }

    public new TComponent Add(UIElement element)
    {
        base.Add(element);

        return (TComponent)this;
    }

    public TComponent Native(
        Action<TNative> configure,
        params string[] properties)
    {
        AddNativeConfiguration(configure, properties);

        return (TComponent)this;
    }

    protected abstract TNative Create();

    protected abstract IChildHost CreateChildHost(TNative native);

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

        var host = CreateChildHost(native);

        ArgumentNullException.ThrowIfNull(host);

        var context = new ComponentContext<TNative>(this, native);

        WinUIRenderer.SyncChildren(this, native, host);

        Configure(context);

        ApplyTemplateScopes(native);
        ApplyNativeConfigurations(native);

        Connect(context);

        return native;
    }
}