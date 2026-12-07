
using System;

namespace FlowUI.WinUI.Core.Component.Collection;

internal sealed class CollectionAcquisitionScope : IDisposable
{
    [ThreadStatic]
    private static CollectionAcquisitions? _current;

    private readonly CollectionAcquisitions? _previous;

    internal CollectionAcquisitionScope(
        CollectionAcquisitions acquisitions)
    {
        _previous = _current;
        _current = acquisitions;
    }

    internal static void ObserveConstruction(UIElement element)
        => _current?.RegisterGenerated(element);

    internal static void ValidateAcquisition(
        UIElement element,
        UIElement owner)
        => _current?.ValidateAcquisition(element, owner);

    internal static void ValidateSubrootAcquisition(
        UIElement element,
        UIElement owner)
        => _current?.ValidateSubrootAcquisition(element, owner);

    internal static void Observe(
        UIElement element,
        UIContainer parent)
        => _current?.ObserveAcquisition(element, parent);

    public void Dispose()
        => _current = _previous;
}
