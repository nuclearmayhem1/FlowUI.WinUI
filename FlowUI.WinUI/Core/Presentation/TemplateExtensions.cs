using System;

namespace FlowUI.WinUI.Core;

public static class TemplateExtensions
{
    public static TElement ReactiveTemplate<TElement, TNative>(
        this INativeConfigurable<TElement, TNative> element,
        Func<TemplateKey<TNative>> selector)
        where TElement : UIElement
    {
        ArgumentNullException.ThrowIfNull(element);
        ArgumentNullException.ThrowIfNull(selector);

        return element.Native(control =>
        {
            var key = selector();

            ReactiveEffect.Untracked(() =>
                TemplateRegistry.Get(key)(control));
        });
    }

    public static TElement ReactiveTemplate<TElement, TNative>(
        this INativeConfigurable<TElement, TNative> element,
        Func<Action<TNative>> selector)
        where TElement : UIElement
    {
        ArgumentNullException.ThrowIfNull(element);
        ArgumentNullException.ThrowIfNull(selector);

        return element.Native(control =>
        {
            var configure = selector();

            ArgumentNullException.ThrowIfNull(configure);

            ReactiveEffect.Untracked(() => configure(control));
        });
    }
    public static TElement Template<TElement, TNative>(
        this INativeConfigurable<TElement, TNative> element,
        string name)
        where TElement : UIElement
    {
        ArgumentNullException.ThrowIfNull(element);

        if (element is not TElement target)
            throw new InvalidOperationException(
                "Template target must be a compatible FlowUI element.");

        target.AddTemplateConfiguration(
            TemplateRegistry.Get<TNative>(name));

        return target;
    }

    public static TElement Template<TElement, TNative>(
        this INativeConfigurable<TElement, TNative> element,
        TemplateKey<TNative> key)
        where TElement : UIElement
        => element.Template(key.Name);

    public static TElement Template<TElement, TNative>(
        this INativeConfigurable<TElement, TNative> element,
        string name,
        Func<UIElement, bool> predicate)
        where TElement : UIElement
    {
        ArgumentNullException.ThrowIfNull(element);
        ArgumentNullException.ThrowIfNull(predicate);

        if (element is not TElement target)
            throw new InvalidOperationException(
                "Template target must be a compatible FlowUI element.");

        target.AddTemplateConfiguration(
            TemplateRegistry.Get<TNative>(name),
            predicate);

        return target;
    }

    public static TElement Template<TElement, TNative>(
        this INativeConfigurable<TElement, TNative> element,
        TemplateKey<TNative> key,
        Func<UIElement, bool> predicate)
        where TElement : UIElement
        => element.Template(key.Name, predicate);

    public static TElement TemplateScope<TElement, TNative>(
        this TElement element,
        Action<TNative> configure)
        where TElement : UIElement
    {
        ArgumentNullException.ThrowIfNull(element);

        element.AddTemplateScope(configure);
        return element;
    }

    public static TElement TemplateScope<TElement, TNative>(
        this TElement element,
        Action<TNative> configure,
        Func<UIElement, bool> predicate)
        where TElement : UIElement
    {
        ArgumentNullException.ThrowIfNull(element);
        ArgumentNullException.ThrowIfNull(predicate);

        element.AddTemplateScope(configure, predicate);
        return element;
    }

    public static TElement TemplateScope<TElement, TNative>(
        this TElement element,
        TemplateKey<TNative> key)
        where TElement : UIElement
    {
        ArgumentNullException.ThrowIfNull(element);

        element.AddTemplateScope(
            TemplateRegistry.Get(key),
            templateName: key.Name);

        return element;
    }

    public static TElement TemplateScope<TElement, TNative>(
        this TElement element,
        TemplateKey<TNative> key,
        Func<UIElement, bool> predicate)
        where TElement : UIElement
    {
        ArgumentNullException.ThrowIfNull(element);
        ArgumentNullException.ThrowIfNull(predicate);

        element.AddTemplateScope(
            TemplateRegistry.Get(key),
            predicate,
            key.Name);

        return element;
    }
}