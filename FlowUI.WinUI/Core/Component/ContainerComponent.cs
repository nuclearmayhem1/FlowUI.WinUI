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


    public TComponent Native(
        Action<TNative> configure,
        params string[] properties)
    {
        AddNativeConfiguration(configure, properties);

        return (TComponent)this;
    }

    /// <summary>Creates the native container without altering its normal child-host layout algorithm.</summary>
    protected virtual TNative Create()
        => ComponentPipeline.CreateNative<TNative>();

    protected abstract IChildHost CreateChildHost(TNative native);

    protected virtual void Configure(
        ComponentContext<TNative> context)
    { }

    protected virtual void Connect(
        ComponentContext<TNative> context)
    { }

    FrameworkElement IComponent.RenderComponent()
        => ComponentPipeline.RenderContainer(
            this, Create, CreateChildHost, Configure, Connect);
}