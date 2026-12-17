using System;
using System.Collections.Generic;

namespace FlowUI.WinUI.Core;

/// <summary>Applies passive logical and native presentation conventions during rendering.</summary>
/// <remarks>Logical rules match polymorphically and may configure LayoutBounds; native rules match the projected type exactly.</remarks>
public abstract partial class Stylesheet
{
    private sealed record StylesheetRule(
        Type? NativeType,
        Action<object>? Configure,
        Func<UIElement, bool>? Predicate,
        Type? ComponentType = null,
        Action<UIElement>? ConfigureComponent = null);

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

    // Combined component and native rules

    protected Convention Rule<TComponent, TNative>(
        string explanation,
        Action<TComponent>? configure = null,
        Action<TNative>? native = null,
        Func<UIElement, bool>? predicate = null)
        where TComponent : UIElement
        where TNative : Microsoft.UI.Xaml.FrameworkElement
    {
        var rule = CreateCombinedRule(configure, native, predicate);

        if (string.IsNullOrWhiteSpace(explanation))
            throw ConventionException<TNative>(
                predicate, null,
                "requires a non-empty convention explanation.");

        var convention = new Convention(
            _rules.Count + _nativeTagRules.Count + 1,
            rule.NativeType,
            null,
            predicate != null,
            explanation,
            rule.ComponentType,
            configure != null,
            native != null);

        _rules.Add(rule);
        _conventions.Add(convention);

        return convention;
    }

    protected void Rule<TComponent, TNative>(
        Action<TComponent>? configure = null,
        Action<TNative>? native = null,
        Func<UIElement, bool>? predicate = null)
        where TComponent : UIElement
        where TNative : Microsoft.UI.Xaml.FrameworkElement
    {
        if (ConventionsEnabled)
            throw ConventionException<TNative>(
                predicate, null,
                "requires convention documentation.");

        _rules.Add(CreateCombinedRule(configure, native, predicate));
    }

    private static StylesheetRule CreateCombinedRule<TComponent, TNative>(
        Action<TComponent>? configure,
        Action<TNative>? native,
        Func<UIElement, bool>? predicate)
        where TComponent : UIElement
        where TNative : Microsoft.UI.Xaml.FrameworkElement
    {
        if (configure == null && native == null)
            throw new ArgumentException(
                "A stylesheet rule requires at least one configuration action.");

        return new StylesheetRule(
            native != null ? typeof(TNative) : null,
            native != null ? control => native((TNative)control) : null,
            predicate,
            typeof(TComponent),
            configure != null ? component => configure((TComponent)component) : null);
    }

    // Convention enforcement

    private InvalidOperationException ConventionException<TNative>(
        Func<UIElement, bool>? predicate,
        string? templateName,
        string reason)
    {
        return new InvalidOperationException(
            $"Stylesheet '{GetType().Name}': " +
            $"Rule {_rules.Count + _nativeTagRules.Count + 1} " +
            $"({typeof(TNative).Name}, " +
            $"{(templateName == null ? "inline" : $"template '{templateName}'")}, " +
            $"{(predicate == null ? "unconditional" : "conditional")}) " +
            $"{reason}");
    }

    // Registration

    private static StylesheetRule CreateRule<T>(
    Action<T> configure,
    Func<UIElement, bool>? predicate)
    {
        if (typeof(UIElement).IsAssignableFrom(typeof(T)))
            return new StylesheetRule(
                null,
                null,
                predicate,
                typeof(T),
                component => configure((T)(object)component));

        return new StylesheetRule(
            typeof(T),
            control => configure((T)control),
            predicate);
    }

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

        var rule = CreateRule(configure, predicate);

        var convention = new Convention(
            _rules.Count + _nativeTagRules.Count + 1,
            rule.NativeType,
            templateName,
            predicate != null,
            explanation,
            rule.ComponentType,
            rule.ConfigureComponent != null,
            rule.Configure != null);

        _rules.Add(rule);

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

        _rules.Add(CreateRule(configure, predicate));
    }

    [ThreadStatic]
    private static int _applicationDepth;

    internal static void VerifyNotApplying()
    {
        if (_applicationDepth > 0)
            throw new LogicalContractException(
                "Structural mutations during stylesheet application are not supported.");
    }

    private static void ExecuteConfiguration(Action action)
    {
        _applicationDepth++;

        try
        {
            ReactiveEffect.Untracked(action);
        }
        finally
        {
            _applicationDepth--;
        }
    }

    // Application

    internal Action<object, Type> Prepare(UIElement target)
    {
        target.VerifyAccess();

        var matched = new HashSet<StylesheetRule>(ReferenceEqualityComparer.Instance);

        foreach (var rule in _rules)
        {
            if (rule.ComponentType == null ||
                !rule.ComponentType.IsInstanceOfType(target))
                continue;

            ExecuteConfiguration(() =>
            {
                if (rule.Predicate?.Invoke(target) == false)
                    return;

                matched.Add(rule);
                rule.ConfigureComponent?.Invoke(target);
            });
        }

        return (control, nativeType) =>
        {
            target.VerifyAccess();

            foreach (var rule in _rules)
            {
                if (rule.Configure == null ||
                    rule.NativeType != nativeType)
                    continue;

                ExecuteConfiguration(() =>
                {
                    bool applies = rule.ComponentType != null
                        ? matched.Contains(rule)
                        : rule.Predicate?.Invoke(target) != false;

                    if (applies)
                        rule.Configure(control);
                });
            }
        };
    }
}