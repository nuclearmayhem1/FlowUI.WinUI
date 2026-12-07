using System;
using System.Collections.Generic;

namespace FlowUI.WinUI.Core;

public static class ConditionalEvaluator
{

    private enum EvaluationPhase
    {
        Evaluating,
        RollingBack,
        Publishing
    }

    private sealed class EvaluationFrame
    {
        public UIElement Root { get; }
        public EvaluationPhase Phase { get; set; }

        public EvaluationFrame(UIElement root)
        {
            Root = root;
            Phase = EvaluationPhase.Evaluating;
        }
    }

    [ThreadStatic]
    private static Stack<EvaluationFrame>? _evaluations;

    public static bool IsEvaluating
        => _evaluations?.Count > 0;

    internal static void VerifyNotEvaluating()
    {
        if (IsEvaluating)
            throw new LogicalContractException(
                "Structural mutations during conditional evaluation are not supported.");
    }

    public static bool Evaluate(UIElement element)
        => Evaluate(element, null);

    internal static bool Evaluate(
        UIElement element,
        Action? rollback,
        Action? commit = null,
        UIElement? subrootAuthority = null)
    {
        Stylesheet.VerifyNotApplying();
        UIElementCollection.VerifyNotApplyingReconciliation();

        var root = element.GetRoot();

        bool authorizedSubroot =
            subrootAuthority != null &&
            ReferenceEquals(element, root) &&
            ReferenceEquals(root.SubrootOwner, subrootAuthority);

        var evaluations = _evaluations ??= new();

        bool permitted = evaluations.Count == 0;

        if (!permitted && authorizedSubroot)
        {
            permitted = true;

            foreach (var active in evaluations)
            {
                if (active.Phase != EvaluationPhase.Publishing ||
                    ReferenceEquals(active.Root, root))
                {
                    permitted = false;
                    break;
                }
            }
        }

        if (!permitted)
        {
            var error = new LogicalContractException(
                "Reentrant conditional evaluation is not supported.");

            try
            {
                rollback?.Invoke();
            }
            catch (Exception rollbackError)
            {
                throw new AggregateException(
                    error, rollbackError).Flatten();
            }

            throw error;
        }

        var frame = new EvaluationFrame(root);
        evaluations.Push(frame);

        try
        {
            var changes = new List<(UIElement Element, bool Previous)>();

            bool result;

            try
            {
                result = EvaluateRecursive(element, changes);
            }
            catch (Exception evaluationError)
            {
                frame.Phase = EvaluationPhase.RollingBack;
                for (int i = changes.Count - 1; i >= 0; i--)
                {
                    var change = changes[i];
                    change.Element.SetEligibility(change.Previous);
                }

                try
                {
                    rollback?.Invoke();
                }
                catch (Exception rollbackError)
                {
                    throw new AggregateException(
                        evaluationError, rollbackError).Flatten();
                }

                throw;
            }

            frame.Phase = EvaluationPhase.Publishing;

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
            evaluations.Pop();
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