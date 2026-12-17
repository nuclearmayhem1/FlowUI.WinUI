using FlowUI.WinUI.Core;
using FlowUI.WinUI.Core.Component.GridLayout;
using FlowUI.WinUI.Core.Component.GridSolver;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using FlowElement = FlowUI.WinUI.Core.UIElement;

namespace FlowUI.WinUI.Components;

public partial class UIFlexGrid :
    IComponent,
    INativeConfigurable<UIFlexGrid, Border>
{

    private UIGridAllocatedBounds[]? _presentationGeometrySource;

    private IReadOnlyDictionary<FlowElement, UIGridAllocatedBounds>?
        _presentationGeometry;

    public UIFlexGrid Native(
    Action<Border> configure,
    params string[] properties)
    {
        AddNativeConfiguration(configure, properties);

        return this;
    }

    FrameworkElement IComponent.RenderComponent()
    {
        return ComponentPipeline.Render<Border>(
            this,
            ComponentPipeline.CreateNative<Border>,
            connect: context =>
            {
                var content = context.MountSubroot(_composition);
                var surface = new GridPresentationSurface(content);

                context.Native.Child = surface;

                context.OnCleanup(
                    () => context.Native.Child = null);

                context.OnCleanup(ClearPresentationGeometry);

                void Refresh()
                {
                    ReactiveEffect.Untracked(() =>
                    {
                        if (!HasVisibleBoundaries())
                        {
                            surface.Overlay.Clear();
                            return true;
                        }

                        surface.Overlay.Render(
                            this,
                            ResolveBoundaryMembers(),
                            surface.ArrangedSize);

                        return true;
                    });
                }

                context.Subscribe(
                    () => AppearanceInvalidated += Refresh,
                    () => AppearanceInvalidated -= Refresh);

                context.Subscribe(
                    () => GeometryInvalidated += Refresh,
                    () => GeometryInvalidated -= Refresh);

                context.Subscribe(
                    () => surface.ArrangedSizeChanged += Refresh,
                    () => surface.ArrangedSizeChanged -= Refresh);

                void OnThemeChanged(
                    FrameworkElement sender,
                    object args)
                    => Refresh();

                context.Subscribe(
                    () => surface.ActualThemeChanged += OnThemeChanged,
                    () => surface.ActualThemeChanged -= OnThemeChanged);

                context.OnCleanup(surface.Overlay.Clear);

                Refresh();
            });
    }

    private IReadOnlyDictionary<FlowElement, UIGridAllocatedBounds>
        ResolvePresentationGeometry()
    {
        var (members, _, effective) = ResolveGeometry();

        if (ReferenceEquals(_presentationGeometrySource, effective) &&
            _presentationGeometry != null)
            return _presentationGeometry;

        var result =
            new Dictionary<FlowElement, UIGridAllocatedBounds>(
                members.Length,
                ReferenceEqualityComparer.Instance);

        for (int i = 0; i < members.Length; i++)
            result.Add(members[i], effective[i]);

        if (!ConditionalEvaluator.IsEvaluating)
        {
            _presentationGeometrySource = effective;
            _presentationGeometry = result;
        }

        return result;
    }

    private void ClearPresentationGeometry()
    {
        _presentationGeometrySource = null;
        _presentationGeometry = null;
    }

    private sealed class GridComposition : UIContainer, IComponent
    {
        private readonly UIFlexGrid _owner;

        internal GridComposition(UIFlexGrid owner)
        {
            _owner = owner;
        }

        FrameworkElement IComponent.RenderComponent()
        {
            return ComponentPipeline.RenderContainer(
                this,
                () => new GridLayoutPanel(
                    _owner.ResolvePresentationGeometry),
                panel => new GridChildHost(panel),
                connect: context =>
                {
                    Action invalidate =
                        context.Native.InvalidateMeasure;

                    context.Subscribe(
                        () => _owner.GeometryInvalidated += invalidate,
                        () => _owner.GeometryInvalidated -= invalidate);

                    invalidate();
                });
        }
    }
}