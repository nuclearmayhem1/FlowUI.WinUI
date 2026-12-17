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
        => Render(owner, create, configure, connect, true);

    internal static TNative Render<TNative>(
        UIElement owner,
        Func<TNative> create,
        Action<ComponentContext<TNative>>? configure,
        Action<ComponentContext<TNative>>? connect,
        bool configureNative)
        where TNative : FrameworkElement
    {
        ArgumentNullException.ThrowIfNull(owner);
        ArgumentNullException.ThrowIfNull(create);

        var native = create();

        ArgumentNullException.ThrowIfNull(native);
        WinUIRenderer.VerifyNativeAvailable(native);

        var context = new ComponentContext<TNative>(owner, native);

        Complete(owner, context, configure, connect, configureNative);

        return native;
    }

    public static TNative RenderContainer<TNative>(
        UIContainer owner,
        Func<TNative> create,
        Func<TNative, IChildHost> createChildHost,
        Action<ComponentContext<TNative>>? configure = null,
        Action<ComponentContext<TNative>>? connect = null)
        where TNative : FrameworkElement
        => RenderContainer(owner, create, createChildHost, configure, connect, true);

    internal static TNative RenderContainer<TNative>(
        UIContainer owner,
        Func<TNative> create,
        Func<TNative, IChildHost> createChildHost,
        Action<ComponentContext<TNative>>? configure,
        Action<ComponentContext<TNative>>? connect,
        bool configureNative)
        where TNative : FrameworkElement
    {
        ArgumentNullException.ThrowIfNull(owner);
        ArgumentNullException.ThrowIfNull(create);
        ArgumentNullException.ThrowIfNull(createChildHost);

        var native = create();

        ArgumentNullException.ThrowIfNull(native);
        WinUIRenderer.VerifyNativeAvailable(native);

        var host = createChildHost(native);

        ArgumentNullException.ThrowIfNull(host);

        var context = new ComponentContext<TNative>(owner, native);

        WinUIRenderer.SyncChildren(owner, native, host);

        Complete(owner, context, configure, connect, configureNative);

        return native;
    }

    private static void Complete<TNative>(
        UIElement owner,
        ComponentContext<TNative> context,
        Action<ComponentContext<TNative>>? configure,
        Action<ComponentContext<TNative>>? connect,
        bool configureNative)
        where TNative : FrameworkElement
    {
        configure?.Invoke(context);

        if (configureNative)
        {
            owner.ApplyTemplateScopes(context.Native);
            owner.ApplyNativeConfigurations(context.Native);
        }

        connect?.Invoke(context);
    }

    private static class NativeConstruction<TNative>
        where TNative : FrameworkElement
    {
        // Prefer ordinary activation. Preserve the old construction capability
        // only for projected types with no public parameterless constructor.
        internal static readonly Func<TNative> Create =
            typeof(TNative).GetConstructor(Type.EmptyTypes) == null &&
            NativeLayoutFactory.Supports<TNative>()
                ? static () => NativeLayoutFactory.Create<TNative>()
                : static () => Activator.CreateInstance<TNative>();
    }

    /// <summary>
    /// Constructs the actual native control. The renderer attaches verified
    /// native core interception after construction and configuration.
    /// Ordinary controls require no composable proxy or extra visual wrapper.
    /// </summary>
    public static TNative CreateNative<TNative>()
        where TNative : FrameworkElement
        => NativeConstruction<TNative>.Create();

    /// <summary>
    /// Creates and initializes a native representation before the component
    /// pipeline begins configuration, child hosting or connection.
    /// </summary>
    public static TNative CreateNative<TNative>(Action<TNative> initialize)
        where TNative : FrameworkElement
    {
        ArgumentNullException.ThrowIfNull(initialize);
        var native = CreateNative<TNative>();
        initialize(native);
        return native;
    }
}
