using System;
using System.Collections.Generic;

namespace FlowUI.WinUI.Core;

public static class ConditionalEvaluator
{

    [ThreadStatic]
    private static bool _isEvaluating;

    public static bool IsEvaluating => _isEvaluating;

    internal static void VerifyNotEvaluating()
    {
        if (_isEvaluating)
            throw new InvalidOperationException(
                "Structural mutations during conditional evaluation are not supported.");
    }

    public static bool Evaluate(UIElement element)
        => Evaluate(element, null);

    internal static bool Evaluate(UIElement element, Action? rollback, Action? commit = null)
    {
        if (_isEvaluating)
        {
            rollback?.Invoke();

            throw new InvalidOperationException(
                "Reentrant conditional evaluation is not supported.");
        }

        _isEvaluating = true;

        try
        {
            var changes = new List<(UIElement Element, bool Previous)>();

            bool result;

            try
            {
                result = EvaluateRecursive(element, changes);
            }
            catch
            {
                for (int i = changes.Count - 1; i >= 0; i--)
                {
                    var change = changes[i];
                    change.Element.SetEligibility(change.Previous);
                }

                rollback?.Invoke();

                throw;
            }

            List<Exception>? errors = null;

            try
            {
                commit?.Invoke();
            }
            catch (Exception ex)
            {
                (errors ??= new()).Add(ex);
            }

            foreach (var change in changes)
            {
                try
                {
                    change.Element.NotifyEligibilityChanged();
                }
                catch (Exception ex)
                {
                    (errors ??= new()).Add(ex);
                }
            }

            if (errors != null)
                throw new AggregateException(errors).Flatten();

            return result;
        }
        finally
        {
            _isEvaluating = false;
        }
    }

    private static bool EvaluateRecursive(
        UIElement element,
        List<(UIElement Element, bool Previous)> changes)
    {
        element.VerifyAccess();

        bool result;

        if (element is UIContainer container)
        {
            int eligible = 0;

            foreach (var child in container.Children)
            {
                if (EvaluateRecursive(child, changes))
                    eligible++;
            }

            result = element.EvaluatePredicate()
                && container.EvaluateConstraint(
                    eligible, container.Children.Count);
        }
        else
        {
            result = element.EvaluatePredicate();
        }

        if (element.IsEligible != result)
        {
            changes.Add((element, element.IsEligible));
            element.SetEligibility(result);
        }

        return result;
    }
}