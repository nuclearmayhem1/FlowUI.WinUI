using FlowUI.WinUI.Rendering;
using Microsoft.UI.Xaml;
using System;

namespace FlowUI.WinUI.Core;

public static class ComponentPipeline
{
    public static TNative Render<TNative>(
        UIElement owner,
        Func<TNative> create,
        Action<ComponentContext<TNative>>? configure = null,
        Action<ComponentContext<TNative>>? connect = null)
        where TNative : FrameworkElement
    {
        ArgumentNullException.ThrowIfNull(owner);
        ArgumentNullException.ThrowIfNull(create);

        var native = create();

        ArgumentNullException.ThrowIfNull(native);

        var context = new ComponentContext<TNative>(owner, native);

        Complete(owner, context, configure, connect);

        return native;
    }

    public static TNative RenderContainer<TNative>(
        UIContainer owner,
        Func<TNative> create,
        Func<TNative, IChildHost> createChildHost,
        Action<ComponentContext<TNative>>? configure = null,
        Action<ComponentContext<TNative>>? connect = null)
        where TNative : FrameworkElement
    {
        ArgumentNullException.ThrowIfNull(owner);
        ArgumentNullException.ThrowIfNull(create);
        ArgumentNullException.ThrowIfNull(createChildHost);

        var native = create();

        ArgumentNullException.ThrowIfNull(native);

        var host = createChildHost(native);

        ArgumentNullException.ThrowIfNull(host);

        var context = new ComponentContext<TNative>(owner, native);

        WinUIRenderer.SyncChildren(owner, native, host);

        Complete(owner, context, configure, connect);

        return native;
    }

    private static void Complete<TNative>(
        UIElement owner,
        ComponentContext<TNative> context,
        Action<ComponentContext<TNative>>? configure,
        Action<ComponentContext<TNative>>? connect)
        where TNative : FrameworkElement
    {
        configure?.Invoke(context);

        owner.ApplyTemplateScopes(context.Native);
        owner.ApplyNativeConfigurations(context.Native);

        connect?.Invoke(context);
    }
}