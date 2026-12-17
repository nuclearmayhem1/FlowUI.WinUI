namespace FlowUI.WinUI.Core;

public static class LayoutBoundsExtensions
{
    /// <summary>Assigns a spatial declaration without changing logical composition or native hierarchy.</summary>
    public static T WithBounds<T>(
        this T element,
        BoundsDeclaration bounds)
        where T : UIElement
    {
        element.LayoutBounds = bounds;

        return element;
    }
}