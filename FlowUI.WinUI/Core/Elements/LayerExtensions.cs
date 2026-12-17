using FlowUI.WinUI.Components;

namespace FlowUI.WinUI.Core;

public static class LayerExtensions
{
    // Composition

    public static UILayer AddLayer<T>(
        this T owner, UILayer layer)
        where T : UIElement
    {
        owner.Layers.Add(layer);
        return layer;
    }

    public static T WithLayer<T>(
        this T owner, UILayer layer)
        where T : UIElement
    {
        owner.Layers.Add(layer);
        return owner;
    }

    public static UIElement Finalize(this UILayer layer)
    {
        var owner = layer.Owner
            ?? throw new LogicalContractException(
                "Cannot finalize a layer without an owner.");

        owner.VerifyAccess();
        return owner;
    }

    // Configuration

    public static UILayer WithContent(
        this UILayer layer, UIElement content)
    {
        layer.Content = content;
        return layer;
    }

    public static UILayer WithAnchor(
        this UILayer layer, UIElement? anchor)
    {
        layer.Anchor = anchor;
        return layer;
    }

    public static UILayer WithVisibility(
        this UILayer layer, bool visible)
    {
        layer.IsVisible = visible;
        return layer;
    }

    public static UILayer WithZIndex(
        this UILayer layer, int zIndex)
    {
        layer.ZIndex = zIndex;
        return layer;
    }
}