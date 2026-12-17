using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml.Controls;
using FlowElement = FlowUI.WinUI.Core.UIElement;

namespace FlowUI.WinUI.Components;

/// <summary>A rectangular array of independently presented ordinary grids.</summary>
public partial class UIGrid3D : Component<UIGrid3D, Grid>
{
    private FlowElement[,,] _elements = new FlowElement[0, 0, 0];
    private bool _restoreFromClone;
    private bool _reconciling;
    private LocalPresentation? _presentation;

    public UIProperty<bool> RenderLayers { get; }
    public UIProperty<bool> RenderLayerContent { get; }

    /// <summary>Retains previously mounted native grids when not in use.
    /// Inactive native grids remain collapsed until needed again.</summary>
    public UIProperty<bool> RetainNativeContent { get; }
    public UIProperty<Vector2> DepthOffset { get; }
    public UIProperty<double> DepthPosition { get; }
    public UIProperty<bool> Shadows { get; }

    public UIGrid3D(string? name = null) : this(true, name) { }

    public UIGrid3D(bool retainNativeContent, string? name = null) : base(name)
    {
        DepthPosition = Property(nameof(DepthPosition), 0d,
            validate: double.IsFinite, coerce: v => Math.Clamp(v, 0, Math.Max(0, DepthCount - 1)),
            onChanged: _ => RefreshPresentation());
        Shadows = Property(nameof(Shadows), false, onChanged: _ => RefreshPresentation());
        RenderLayers = Property(nameof(RenderLayers), true, onChanged: _ => RefreshPresentation());
        RenderLayerContent = Property(nameof(RenderLayerContent), false, onChanged: _ => RefreshPresentation());
        RetainNativeContent = Property(nameof(RetainNativeContent), retainNativeContent,
            onChanged: _ => RefreshPresentation());
        DepthOffset = Property(nameof(DepthOffset), Vector2.Zero,
            validate: v => float.IsFinite(v.X) && float.IsFinite(v.Y),
            onChanged: _ => RefreshPresentation());
    }

    public UIGrid3D(FlowElement[,,] elements, string? name = null)
        : this(elements, true, name) { }

    public UIGrid3D(FlowElement[,,] elements, bool retainNativeContent, string? name = null)
        : this(retainNativeContent, name)
        => SetElements(elements);

    private UILayer[] Planes => Layers.Where(l => l.PresentationKey == "UIGrid3D.Plane").ToArray();

    private void RestoreClone()
    {
        if (!_restoreFromClone) return;
        var planes = Planes;
        for (int z = 0; z < planes.Length; z++)
        {
            var grid = (UIGrid)planes[z].Content;
            for (int r = 0; r < _elements.GetLength(0); r++)
                for (int c = 0; c < _elements.GetLength(1); c++)
                    _elements[r,c,z] = grid[r,c];
        }
        _restoreFromClone = false;
    }

    public int RowCount => _elements.GetLength(0);
    public int ColumnCount => _elements.GetLength(1);
    public int DepthCount => _elements.GetLength(2);

    public FlowElement[,,] GetElements()
    {
        VerifyAccess();
        RestoreClone();
        return (FlowElement[,,])_elements.Clone();
    }

    public FlowElement this[int row, int column, int depth]
    {
        get { VerifyAccess(); RestoreClone(); return _elements[row,column,depth]; }
        set { var next = GetElements(); next[row,column,depth] = value; SetElements(next); }
    }

    private static FlowElement[,] Slice(FlowElement[,,] source, int z)
    {
        var result = new FlowElement[source.GetLength(0), source.GetLength(1)];
        for (int r = 0; r < result.GetLength(0); r++)
            for (int c = 0; c < result.GetLength(1); c++) result[r,c] = source[r,c,z];
        return result;
    }

    public void SetElements(FlowElement[,,] elements)
    {
        VerifyAccess();
        ArgumentNullException.ThrowIfNull(elements);
        RestoreClone();
        var next = (FlowElement[,,])elements.Clone();
        var old = _elements;
        double oldPosition = DepthPosition.Value;
        var planes = Planes.ToList();
        var members = new HashSet<FlowElement>(ReferenceEqualityComparer.Instance);
        var existing = new HashSet<FlowElement>(old.Cast<FlowElement>(), ReferenceEqualityComparer.Instance);
        foreach (var member in next)
        {
            ArgumentNullException.ThrowIfNull(member);
            member.VerifyAccess();
            if (!members.Add(member)) throw new InvalidOperationException("An element cannot occupy multiple grid cells.");
            if (!existing.Contains(member) && (member.LogicalParent != null || member.SubrootOwner != null || member.LayerReservation != null || member.IsMounted))
                throw new InvalidOperationException("A grid member already has ownership.");
        }
        if (_reconciling) throw new InvalidOperationException("Reentrant grid reconciliation.");
        var originalPlanes = planes.ToArray();
        _reconciling = true;
        try
        {
            var destinations = new Dictionary<FlowElement,int>(ReferenceEqualityComparer.Instance);
            for (int z = 0; z < next.GetLength(2); z++)
                foreach (var member in Slice(next,z)) destinations.Add(member,z);
            // Release cross-plane transfers before assigning their destination.
            for (int z = 0; z < planes.Count; z++)
            {
                var grid = (UIGrid)planes[z].Content;
                var slice = grid.GetElements();
                bool changed = false;
                for (int r = 0; r < slice.GetLength(0); r++)
                    for (int c = 0; c < slice.GetLength(1); c++)
                        if (destinations.TryGetValue(slice[r,c], out int target) && target != z)
                        { slice[r,c] = new FlowElement(); changed = true; }
                if (changed) grid.SetElements(slice, this);
            }
            while (planes.Count < next.GetLength(2))
            {
                var layer = new UILayer(new UIGrid
                {
                    ConfigureOwnerNative = static (grid, context) =>
                        ((UIGrid3D)grid.SubrootOwner!)._presentation!.StylePanel(context.Native)
                })
                {
                    Anchor = this,
                    PresentationKey = "UIGrid3D.Plane",
                    OwnerManagedPresentation = true,
                    IsVisible = false
                };
                Layers.Add(layer);
                planes.Add(layer);
            }
            for (int z = 0; z < next.GetLength(2); z++) ((UIGrid)planes[z].Content).SetElements(Slice(next,z), this);
            for (int z = planes.Count - 1; z >= next.GetLength(2); z--)
            {
                _presentation?.Release(planes[z]);
                ((UIGrid)planes[z].Content).SetElements(new FlowElement[0,0], this);
                Layers.Remove(planes[z], this);
            }
            _elements = next;
            DepthPosition.Value = Math.Min(DepthPosition.Value, Math.Max(0, DepthCount - 1));
            _presentation?.InvalidateBaseline();
            UpdatePresentation();
        }
        catch (Exception failure)
        {
            var errors = new List<Exception> { failure };
            void Attempt(Action action)
            {
                try { action(); } catch (Exception error) { errors.Add(error); }
            }
            // Release all transferred members before restoring original slices.
            foreach (var layer in originalPlanes.Concat(Planes).Distinct())
                Attempt(() => ((UIGrid)layer.Content).SetElements(new FlowElement[0,0], this));
            foreach (var layer in Planes.Where(l => !originalPlanes.Contains(l)).ToArray())
                Attempt(() => { _presentation?.Release(layer); Layers.Remove(layer, this); });
            for (int z = 0; z < originalPlanes.Length; z++)
            {
                var layer = originalPlanes[z];
                var slice = Slice(old,z);
                Attempt(() => { if (layer.Owner == null) Layers.Add(layer); });
                Attempt(() => ((UIGrid)layer.Content).SetElements(slice, this));
            }
            _elements = old;
            Attempt(() => DepthPosition.Value = oldPosition);
            _presentation?.InvalidateBaseline();
            Attempt(UpdatePresentation);
            if (errors.Count > 1) throw new AggregateException(errors);
            throw;
        }
        finally { _reconciling = false; }
        OnPropertyChanged(nameof(RowCount));
        OnPropertyChanged(nameof(ColumnCount));
        OnPropertyChanged(nameof(DepthCount));
        OnPropertyChanged("Elements");
    }

    protected override void OnSubrootAcquisitionRelease(UIContainer root, FlowElement element)
    {
        if (_reconciling) throw new InvalidOperationException("Cannot acquire a grid member during reconciliation.");
        RestoreClone();
        for (int z = 0; z < DepthCount; z++)
            for (int r = 0; r < RowCount; r++)
                for (int c = 0; c < ColumnCount; c++)
                    if (ReferenceEquals(_elements[r,c,z], element) && ReferenceEquals(Planes[z].Content, root))
                    { this[r,c,z] = new FlowElement(); return; }
        base.OnSubrootAcquisitionRelease(root, element);
    }

    protected override void OnSubrootDeferredDelete(UIContainer root, FlowElement element)
        => OnSubrootAcquisitionRelease(root, element);

    protected override bool ConfigureNativeRepresentation => false;

    protected override void Connect(ComponentContext<Grid> context)
    {
        if (_presentation != null)
            throw new LogicalContractException("UIGrid3D requires a single native presentation.");

        var presentation = new LocalPresentation(this, context, CaptureTemplateScopes<Grid>());
        _presentation = presentation;
        context.OnCleanup(() =>
        {
            try { presentation.Dispose(); }
            finally { _presentation = null; }
        });
        UpdatePresentation();
    }

    private void RefreshPresentation()
    {
        if (!_reconciling) UpdatePresentation();
    }

    private void UpdatePresentation()
    {
        var planes = Planes;
        double position = Math.Clamp(DepthPosition.Value, 0, Math.Max(0, planes.Length - 1));
        int foreground = (int)Math.Floor(position);
        bool render = RenderLayers.Value && DepthOffset.Value != Vector2.Zero;
        for (int z = 0; z < planes.Length; z++)
        {
            planes[z].Inline = z == foreground;
            planes[z].IsVisible = z == foreground || (render && z > foreground);
            planes[z].ZIndex = planes.Length - 1 - z;
        }
        _presentation?.Update(planes, foreground, position, render);
    }

    protected override FlowElement CreateClone()
    {
        var clone = new UIGrid3D
        {
            DepthOffset = { Value = DepthOffset.Value },
            Shadows = { Value = Shadows.Value },
            RenderLayers = { Value = RenderLayers.Value },
            RenderLayerContent = { Value = RenderLayerContent.Value },
            RetainNativeContent = { Value = RetainNativeContent.Value },
            PanelTag = PanelTag,
            HeaderTag = HeaderTag,
            RenderLayersTag = RenderLayersTag,
            RenderLayerContentTag = RenderLayerContentTag,
            DepthSliderTag = DepthSliderTag,
            DepthIndicatorTag = DepthIndicatorTag
        };
        clone._elements = new FlowElement[RowCount,ColumnCount,DepthCount];
        clone._restoreFromClone = true;
        clone.DepthPosition.Value = DepthPosition.Value;
        return clone;
    }
}
