using System;
using System.Collections.Generic;
using Microsoft.UI.Xaml;

namespace FlowUI.WinUI.Core;

public abstract partial class Stylesheet
{
    private sealed record NativeTagEntry(Type NativeType, string Tag, Delegate Configure);
    private readonly List<NativeTagEntry> _nativeTagRules = new();

    protected Convention NativeTagRule<TNative>(string tag, Action<TNative> configure, string explanation)
        where TNative : FrameworkElement
        => RegisterNativeTag(tag, configure, null, explanation, true)!;

    protected Convention NativeTagRule<TNative>(string tag, NativeTagTemplate<TNative> template, string explanation)
        where TNative : FrameworkElement
    {
        ArgumentNullException.ThrowIfNull(template);
        return RegisterNativeTag(tag, template.Configure, template.Name, explanation, true)!;
    }

    protected void NativeTagRule<TNative>(string tag, Action<TNative> configure)
        where TNative : FrameworkElement
        => RegisterNativeTag(tag, configure, null, null, false);

    protected void NativeTagRule<TNative>(string tag, NativeTagTemplate<TNative> template)
        where TNative : FrameworkElement
    {
        ArgumentNullException.ThrowIfNull(template);
        RegisterNativeTag(tag, template.Configure, template.Name, null, false);
    }

    private Convention? RegisterNativeTag<TNative>(string tag, Action<TNative> configure,
        string? templateName, string? explanation, bool documented)
        where TNative : FrameworkElement
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tag);
        ArgumentNullException.ThrowIfNull(configure);
        if (documented && string.IsNullOrWhiteSpace(explanation))
            throw ConventionException<TNative>(null, templateName, "requires a non-empty convention explanation.");
        if (!documented && ConventionsEnabled)
            throw ConventionException<TNative>(null, templateName, "requires convention documentation.");

        var order = _rules.Count + _nativeTagRules.Count + 1;
        _nativeTagRules.Add(new NativeTagEntry(typeof(TNative), tag, configure));
        if (!documented) return null;
        var convention = new Convention(order, typeof(TNative), templateName, false,
            explanation!, nativeTag: tag);
        _conventions.Add(convention);
        return convention;
    }

    public Action<TNative> PrepareNative<TNative>(string? tag) where TNative : FrameworkElement
    {
        var matched = new List<Action<TNative>>();
        foreach (var rule in _nativeTagRules)
            if (rule.NativeType == typeof(TNative) && string.Equals(rule.Tag, tag, StringComparison.Ordinal))
                matched.Add((Action<TNative>)rule.Configure);

        var actions = matched.ToArray();
        return control =>
        {
            ArgumentNullException.ThrowIfNull(control);
            foreach (var action in actions)
                ExecuteConfiguration(() => action(control));
        };
    }
}
