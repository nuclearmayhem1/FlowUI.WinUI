
using System;
using System.Collections.Generic;

namespace FlowUI.WinUI.Core.Component.Collection;

internal sealed class CollectionAcquisitions
{
    private sealed record Acquisition(
        UIContainer Parent,
        long Version);

    private readonly HashSet<UIElement> _sources =
        new(ReferenceEqualityComparer.Instance);

    private readonly HashSet<UIElement> _generated =
        new(ReferenceEqualityComparer.Instance);

    private readonly Dictionary<UIElement, Acquisition> _acquired =
        new(ReferenceEqualityComparer.Instance);

    internal void Register(UIElement element)
    {
        element.VerifySubtreeAccess();

        _sources.Add(element);
    }

    internal void RegisterGenerated(UIElement element)
        => _generated.Add(element);

    internal void ValidateAcquisition(
        UIElement element,
        UIElement owner)
    {
        if (!_sources.Contains(element))
            return;

        if (!_generated.Contains(owner) ||
            _sources.Contains(owner))
        {
            throw new LogicalContractException(
                "Source components may only be acquired " +
                "by generated presentation containers.");
        }
    }

    internal void ValidateSubrootAcquisition(
        UIElement element,
        UIElement owner)
    {
        if (_sources.Contains(element))
        {
            throw new LogicalContractException(
                "Source components cannot be directly acquired " +
                "as private subroots during solution execution.");
        }
    }

    internal void ObserveAcquisition(
        UIElement element,
        UIContainer parent)
    {
        if (_sources.Contains(element) &&
            _generated.Contains(parent) &&
            !_sources.Contains(parent))
        {
            _acquired[element] = new Acquisition(
                parent, element.OwnershipVersion);
        }
    }

    internal void ValidatePresentation(UIElement presentation)
    {
        foreach (var entry in _acquired)
        {
            var element = entry.Key;
            var acquisition = entry.Value;

            if (!ReferenceEquals(
                    element.LogicalParent,
                    acquisition.Parent) ||
                element.OwnershipVersion != acquisition.Version)
                continue;

            bool belongs = false;

            for (UIElement? ancestor = acquisition.Parent;
                ancestor != null;
                ancestor = ancestor.OwnershipParent)
            {
                if (ReferenceEquals(ancestor, presentation))
                {
                    belongs = true;
                    break;
                }
            }

            if (!belongs)
                throw new LogicalContractException(
                    "An acquired source component does not " +
                    "belong to the resulting presentation.");
        }

        _generated.Clear();
        _sources.Clear();
    }

    internal void Release()
    {
        List<Exception>? errors = null;

        foreach (var entry in _acquired)
        {
            var element = entry.Key;
            var acquisition = entry.Value;

            if (!ReferenceEquals(
                    element.LogicalParent,
                    acquisition.Parent) ||
                element.OwnershipVersion != acquisition.Version)
                continue;

            try
            {
                if (acquisition.Parent.SubrootOwner != null)
                    throw new LogicalContractException(
                        "Source acquisition requires authorized " +
                        "subroot release before removal.");

                acquisition.Parent.Remove(element);

                if (ReferenceEquals(
                    element.LogicalParent,
                    acquisition.Parent))
                {
                    throw new LogicalContractException(
                        "The presentation container did not " +
                        "release its source component.");
                }
            }
            catch (Exception error)
            {
                (errors ??= new()).Add(error);
            }
        }

        if (errors != null)
            throw new AggregateException(errors).Flatten();

        _acquired.Clear();
        _sources.Clear();
        _generated.Clear();
    }
}
