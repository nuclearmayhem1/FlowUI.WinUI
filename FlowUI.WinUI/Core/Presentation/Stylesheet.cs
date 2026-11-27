using System;
using System.Collections.Generic;

namespace FlowUI.WinUI.Core;

public abstract class Stylesheet
{
    private sealed record StylesheetRule(
        Type NativeType,
        Action<object> Configure,
        Func<UIElement, bool>? Predicate);

    private readonly List<StylesheetRule> _rules = new();
    private readonly List<Convention> _conventions = new();

    public bool ConventionsEnabled { get; }

    public IReadOnlyList<Convention> Conventions { get; }

    protected Stylesheet() : this(true) { }

    protected Stylesheet(bool conventionsEnabled)
    {
        ConventionsEnabled = conventionsEnabled;
        Conventions = _conventions.AsReadOnly();
    }

    // Documented rules

    protected Convention Rule<TNative>(
        Action<TNative> configure,
        string explanation)
        => RegisterRule(configure, null, null, explanation);

    protected Convention Rule<TNative>(
        Action<TNative> configure,
        Func<UIElement, bool> predicate,
        string explanation)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        return RegisterRule(
            configure, predicate, null, explanation);
    }

    protected Convention Rule<TNative>(
        TemplateKey<TNative> key,
        string explanation)
        => RegisterRule(
            TemplateRegistry.Get(key),
            null, key.Name, explanation);

    protected Convention Rule<TNative>(
        TemplateKey<TNative> key,
        Func<UIElement, bool> predicate,
        string explanation)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        return RegisterRule(
            TemplateRegistry.Get(key),
            predicate, key.Name, explanation);
    }

    // Undocumented rules

    protected void Rule<TNative>(
        Action<TNative> configure)
        => RegisterUndocumentedRule(configure, null, null);

    protected void Rule<TNative>(
        Action<TNative> configure,
        Func<UIElement, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        RegisterUndocumentedRule(configure, predicate, null);
    }

    protected void Rule<TNative>(
        TemplateKey<TNative> key)
        => RegisterUndocumentedRule(
            TemplateRegistry.Get(key), null, key.Name);

    protected void Rule<TNative>(
        TemplateKey<TNative> key,
        Func<UIElement, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        RegisterUndocumentedRule(
            TemplateRegistry.Get(key), predicate, key.Name);
    }

    // Convention enforcement

    private InvalidOperationException ConventionException<TNative>(
        Func<UIElement, bool>? predicate,
        string? templateName,
        string reason)
    {
        return new InvalidOperationException(
            $"Stylesheet '{GetType().Name}': " +
            $"Rule {_rules.Count + 1} " +
            $"({typeof(TNative).Name}, " +
            $"{(templateName == null ? "inline" : $"template '{templateName}'")}, " +
            $"{(predicate == null ? "unconditional" : "conditional")}) " +
            $"{reason}");
    }

    // Registration

    private Convention RegisterRule<TNative>(
        Action<TNative> configure,
        Func<UIElement, bool>? predicate,
        string? templateName,
        string explanation)
    {
        ArgumentNullException.ThrowIfNull(configure);

        if (string.IsNullOrWhiteSpace(explanation))
            throw ConventionException<TNative>(
                predicate, templateName,
                "requires a non-empty convention explanation.");

        var convention = new Convention(
            _rules.Count + 1,
            typeof(TNative),
            templateName,
            predicate != null,
            explanation);

        _rules.Add(new StylesheetRule(
            typeof(TNative),
            control => configure((TNative)control),
            predicate));

        _conventions.Add(convention);

        return convention;
    }

    private void RegisterUndocumentedRule<TNative>(
        Action<TNative> configure,
        Func<UIElement, bool>? predicate,
        string? templateName)
    {
        if (ConventionsEnabled)
            throw ConventionException<TNative>(
                predicate, templateName,
                "requires convention documentation.");

        ArgumentNullException.ThrowIfNull(configure);

        _rules.Add(new StylesheetRule(
            typeof(TNative),
            control => configure((TNative)control),
            predicate));
    }

    // Application

    internal void Apply<TNative>(
        TNative control,
        UIElement target)
    {
        target.VerifyAccess();

        foreach (var rule in _rules)
        {
            if (rule.NativeType != typeof(TNative))
                continue;

            ReactiveEffect.Untracked(() =>
            {
                if (rule.Predicate?.Invoke(target) != false)
                    rule.Configure(control!);
            });
        }
    }
}