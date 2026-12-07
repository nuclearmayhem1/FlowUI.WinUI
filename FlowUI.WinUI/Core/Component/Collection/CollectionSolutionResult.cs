
namespace FlowUI.WinUI.Core.Component.Collection;

internal sealed class CollectionSolutionResult
{
    internal UIElement Presentation { get; }

    internal CollectionAcquisitions Acquisitions { get; }

    private CollectionMaterialization? _materialization;

    internal CollectionSolutionResult(
        UIElement presentation,
        CollectionAcquisitions acquisitions,
        CollectionMaterialization? materialization)
    {
        Presentation = presentation;
        Acquisitions = acquisitions;
        _materialization = materialization;
    }

    internal void Commit()
    {
        _materialization?.Commit();
        _materialization = null;
    }

    internal void Release()
    {
        _materialization = null;
        Acquisitions.Release();
    }
}
