using System;
using System.Collections.Generic;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Rendering;
using Microsoft.UI.Xaml.Controls;
using UIElementCollection = FlowUI.WinUI.Core.UIElementCollection;
using FlowElement = FlowUI.WinUI.Core.UIElement;

namespace FlowUI.WinUI.Components;

/// <summary>An independently presented, layout-neutral subroot owned by a FlowUI component.</summary>
public sealed class UILayer
{
    internal Action<FlowElement, Panel>? ConfigureOwnerSurface { get; init; }
    internal Func<Microsoft.UI.Xaml.FrameworkElement, Panel?>? LocalHost { get; init; }
    // A compound component may present its own local layers with its
    // ComponentContext, while the collection still owns the logical subroots.
    internal bool OwnerManagedPresentation { get; init; }
    internal bool Inline { get; set; }
    internal string? PresentationKey { get; init; }
    internal Func<FlowElement, Windows.Foundation.Size, LayerPresentation>? Presentation { get; init; }

    public const int MaximumZIndex = int.MaxValue - 2000;

    private FlowElement _content;
    private readonly UIState<FlowElement?> _anchor = new(null);
    private readonly UIState<BoundsDeclaration> _layout =
        new(BoundsConfiguration.Fill);
    private readonly UIState<bool> _visible = new(true);
    private readonly UIState<int> _zIndex = new(0);
    private readonly List<Action<Panel>> _nativeConfigurations = new();

    public FlowElement? Owner { get; internal set; }
    internal event Action? Changed;
    internal IReadOnlyList<Action<Panel>> NativeConfigurations => _nativeConfigurations;

    public UILayer(FlowElement content)
    {
        ArgumentNullException.ThrowIfNull(content);
        content.ReserveLayerRoot(this);
        _content = content;
    }

    /// <summary>The layer owns exactly one root, even while detached from its owner.</summary>
    public FlowElement Content
    {
        get => _content;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            VerifyMutation();
            if (ReferenceEquals(value, _content)) return;
            if (OwnerManagedPresentation)
                throw new LogicalContractException("The component owns this layer's content.");
            value.ReserveLayerRoot(this);
            var previous = _content;
            try
            {
                if (Owner is { } owner)
                    owner.Layers.ReplaceContent(this, value);
                else
                {
                    _content = value;
                    previous.ReleaseLayerRoot(this);
                }
            }
            catch
            {
                if (!ReferenceEquals(_content, value) && value.SubrootOwner == null)
                    value.ReleaseLayerRoot(this);
                throw;
            }
        }
    }

    internal void CommitContent(FlowElement content) => _content = content;

    /// <summary>Live reference in the owning window. Null references its root composition.</summary>
    public FlowElement? Anchor
    {
        get => _anchor.Value;
        set
        {
            value?.VerifyAccess();
            Set(_anchor, value);
        }
    }

    /// <summary>Uses the universal geometry algebra, relative to Anchor.Bounds; defaults to Fill.</summary>
    public BoundsDeclaration LayoutBounds
    {
        get => _layout.Value;
        set => Set(_layout, value);
    }

    public UILayer WithBounds(BoundsDeclaration bounds)
    {
        LayoutBounds = bounds;
        return this;
    }

    /// <summary>Hiding a layer retains its native and logical subroot.</summary>
    public bool IsVisible
    {
        get => _visible.Value;
        set => Set(_visible, value);
    }

    /// <summary>Higher values appear above lower values. Equal values follow registration order.</summary>
    public int ZIndex
    {
        get => _zIndex.Value;
        set
        {
            if (value < 0 || value > MaximumZIndex)
                throw new ArgumentOutOfRangeException(nameof(value));
            Set(_zIndex, value);
        }
    }

    // Configure the independent surface (rotation, Transform3D, shadow, etc.).
    // Placement, clipping and effective native z-order belong to the layer host.
    public UILayer Native(Action<Panel> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);
        VerifyMutation();
        if (Owner?.IsMounted == true)
            throw new InvalidOperationException("Declare layer native configuration before mounting.");
        _nativeConfigurations.Add(configure);
        return this;
    }

    private void VerifyMutation()
    {
        Owner?.VerifyAccess();
        _content.VerifySubtreeAccess();
        ConditionalEvaluator.VerifyNotEvaluating();
        Stylesheet.VerifyNotApplying();
        UIElementCollection.VerifyNotApplyingReconciliation();
        ReactiveEffect.VerifyWriteAccess();
    }

    private void Set<T>(UIState<T> state, T value)
    {
        Owner?.VerifyAccess();
        _content.VerifyAccess();
        if (EqualityComparer<T>.Default.Equals(state.Value, value)) return;
        ReactiveEffect.VerifyWriteAccess();
        try { state.Value = value; }
        finally { Changed?.Invoke(); }
    }

    internal UILayer CloneLayer()
    {
        var clone = new UILayer(_content.CloneCore())
        {
            PresentationKey = PresentationKey,
            OwnerManagedPresentation = OwnerManagedPresentation,
            LocalHost = LocalHost,
            Inline = Inline,
            ConfigureOwnerSurface = ConfigureOwnerSurface,
            Presentation = Presentation,
            Anchor = Anchor,
            LayoutBounds = LayoutBounds,
            IsVisible = IsVisible,
            ZIndex = ZIndex
        };
        clone._nativeConfigurations.AddRange(_nativeConfigurations);
        return clone;
    }
}
