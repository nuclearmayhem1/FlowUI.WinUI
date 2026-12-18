# Overlays and foldouts

A layout child consumes space in its parent. A UILayer is an owner-associated declaration with independently mounted content. Use it for a contextual panel that should follow a logical anchor. The ordinary layer path requires an owner in a FlowUI-managed UIWindow.

```csharp
var details = new UIStack { new UIText("Current selection"), new UIToggle() };
var menu = new UIFoldout("Options", details);
menu.Animation.Value = FoldoutAnimation.Fade;
menu.AnimationDuration.Value = System.TimeSpan.FromMilliseconds(140);
menu.AnimationEasing.Value = Easing.EaseOut;
menu.DismissOnEscape.Value = true;
menu.DismissOnOutsideClick.Value = true;
```

Add only the foldout to the parent. Its Content is already owned. Open and Close are programmatic commands. IsOpen represents desired state while AnimationProgress describes the current transition. Available modes are None, FlowOut, MoveOut, Materialize and Fade. FoldoutAnchor, FoldoutBounds and FoldoutDirection control the presentation. Test small windows, keyboard dismissal and rapid reversal.

For a persistent independent callout use a layer directly.

```csharp
var owner = new UIButton("Help");
var callout = new UILayer(new UIText("Select an entry first"))
{
    Anchor = owner,
    IsVisible = false,
    LayoutBounds = BoundsConfiguration.BottomEdge
        .Extend(BoundsDirection.Bottom, BoundsExtent.Auto)
};
owner.WithLayer(callout);
owner.OnClick = () => callout.IsVisible = !callout.IsVisible;
```

WithLayer returns the owner. AddLayer returns the layer. Its Finalize extension returns the owner. ZIndex orders overlays within the allowed range. Native targets the presentation panel. A raw layer has no implied menu behavior. Implement dismissal, focus and accessibility as needed. When an anchor disappears, verify both logical eligibility and the native mount before trying to reposition it.

[Window setup](hosting.md) · [Depth grids and bounds](layout.md)
