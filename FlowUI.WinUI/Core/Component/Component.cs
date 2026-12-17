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

    /// <summary>Creates the actual native representation; the renderer manages interception and cleanup.</summary>
    protected virtual TNative Create()
        => ComponentPipeline.CreateNative<TNative>();

    protected virtual void Configure(
        ComponentContext<TNative> context)
    { }

    protected virtual void Connect(
        ComponentContext<TNative> context)
    { }

    // Compound components may redirect native configuration to their actual
    // content panels instead of applying it to an infrastructure wrapper.
    protected virtual bool ConfigureNativeRepresentation => true;

    FrameworkElement IComponent.RenderComponent()
        => ComponentPipeline.Render(
            this, Create, Configure, Connect, ConfigureNativeRepresentation);
}