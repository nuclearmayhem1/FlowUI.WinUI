using FlowUI.WinUI.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Dynamic;
using FlowUI.WinUI.Core.Component;
using FlowUI.WinUI.Core.Component.GridSolver;

namespace FlowUI.WinUI.Components;

public partial class UIFlexGrid : UIElement
{
    private readonly GridComposition _composition;

    private UIElement[,] _occupancy = new UIElement[0, 0];

    private Dictionary<UIElement, UIGridMemberStructure> _structure =
    new(ReferenceEqualityComparer.Instance);

    private Dictionary<UIElement, UIGridMemberGeometry> _geometry =
    new(ReferenceEqualityComparer.Instance);

    public UIGridMemberGeometry DefaultGeometry { get; }

    public int RowCount => _occupancy.GetLength(0);
    public int ColumnCount => _occupancy.GetLength(1);

    public UIFlexGrid(string? name = null) : base(name)
    {
        DefaultGeometry = new(this);

        ShowGridBounds = Property(
            nameof(ShowGridBounds), false,
            onChanged: _ => InvalidateAppearance());

        ShowGridPerimeter = Property(
            nameof(ShowGridPerimeter), false,
            onChanged: _ => InvalidateAppearance());

        ShowCellBorders = Property(
            nameof(ShowCellBorders), false,
            onChanged: _ => InvalidateAppearance());

        ShowInternalGrid = Property(
            nameof(ShowInternalGrid), false,
            onChanged: _ => InvalidateAppearance());

        ShowOccupancyGrid = Property(
            nameof(ShowOccupancyGrid), false,
            onChanged: _ => InvalidateAppearance());

        GridBoundsStyle = new(this, nameof(GridBoundsStyle));
        GridPerimeterStyle = new(this, nameof(GridPerimeterStyle));
        CellBorderStyle = new(this, nameof(CellBorderStyle));
        InternalGridStyle = new(this, nameof(InternalGridStyle));
        OccupancyGridStyle = new(this, nameof(OccupancyGridStyle));

        _composition = new(this);

        AcquireSubroot(_composition);
    }

    public UIFlexGrid(UIElement[,] occupancy, string? name = null)
    : this(name)
    {
        SetOccupancy(occupancy);
    }

    public UIFlexGrid(UIElement[][] occupancy, string? name = null)
    : this(NormalizeOccupancy(occupancy), name)
    { }

    public UIElement[,] GetOccupancy()
    {
        VerifyAccess();
        return (UIElement[,])_occupancy.Clone();
    }

    public UIGridMemberGeometry GetGeometry(UIElement member)
    {
        VerifyAccess();

        ArgumentNullException.ThrowIfNull(member);

        if (!_geometry.TryGetValue(member, out var geometry))
            throw new InvalidOperationException(
                "The element is not a member of this grid.");

        return geometry;
    }


    private UIGridMemberPreferences ResolvePreferences(UIElement member)
    {
        var structure = _structure[member];
        var geometry = _geometry[member];

        return new(
            geometry.WeightX ?? DefaultGeometry.WeightX ?? structure.ColumnSpan,
            geometry.WeightY ?? DefaultGeometry.WeightY ?? structure.RowSpan,
            geometry.ExtentX ?? DefaultGeometry.ExtentX ?? 1,
            geometry.ExtentY ?? DefaultGeometry.ExtentY ?? 1,
            geometry.OffsetX ?? DefaultGeometry.OffsetX ?? 0,
            geometry.OffsetY ?? DefaultGeometry.OffsetY ?? 0,
            geometry.GreedyX ?? DefaultGeometry.GreedyX ?? false,
            geometry.GreedyY ?? DefaultGeometry.GreedyY ?? false);
    }

    private static UIElement[,] NormalizeOccupancy(UIElement[][] occupancy)
    {
        ArgumentNullException.ThrowIfNull(occupancy);

        foreach (var row in occupancy)
            ArgumentNullException.ThrowIfNull(row);

        int rows = occupancy.Length;
        int columns = rows == 0 ? 0 : occupancy.Max(row => row.Length);

        var result = new UIElement[rows, columns];

        for (int row = 0; row < rows; row++)
        {
            var source = occupancy[row];

            if (source.Length == 0)
            {
                var empty = new UIElement();

                for (int column = 0; column < columns; column++)
                    result[row, column] = empty;

                continue;
            }

            for (int column = 0; column < columns; column++)
                result[row, column] =
                    source[Math.Min(column, source.Length - 1)];
        }

        return result;
    }

    private static UIElement[] ValidateOccupancy(
    UIElement[,] occupancy,
    out Dictionary<UIElement, UIGridMemberStructure> structure)
    {
        var bounds = new Dictionary<UIElement,
            (int Top, int Bottom, int Left, int Right, int Count)>(
            ReferenceEqualityComparer.Instance);

        var members = new List<UIElement>();

        for (int row = 0; row < occupancy.GetLength(0); row++)
            for (int column = 0; column < occupancy.GetLength(1); column++)
            {
                var member = occupancy[row, column];
                ArgumentNullException.ThrowIfNull(member);

                if (bounds.TryGetValue(member, out var span))
                    bounds[member] = (
                        Math.Min(span.Top, row),
                        Math.Max(span.Bottom, row),
                        Math.Min(span.Left, column),
                        Math.Max(span.Right, column),
                        span.Count + 1);
                else
                {
                    bounds.Add(member, (row, row, column, column, 1));
                    members.Add(member);
                }
            }

        structure = new(bounds.Count, ReferenceEqualityComparer.Instance);

        foreach (var entry in bounds)
        {
            var span = entry.Value;

            int rowSpan = span.Bottom - span.Top + 1;
            int columnSpan = span.Right - span.Left + 1;

            if (span.Count != (long)rowSpan * columnSpan)
                throw new InvalidOperationException(
                    "Member occupancy must form a contiguous rectangle.");

            structure.Add(entry.Key, new(
                span.Top,
                span.Left,
                rowSpan,
                columnSpan));
        }

        return members.ToArray();
    }

    private Dictionary<UIElement, UIGridMemberGeometry> CreateGeometryMap(
    IReadOnlyList<UIElement> members)
    {
        var result = new Dictionary<UIElement, UIGridMemberGeometry>(
            members.Count, ReferenceEqualityComparer.Instance);

        foreach (var member in members)
            result.Add(member,
                _geometry.TryGetValue(member, out var geometry)
                    ? geometry
                    : new UIGridMemberGeometry(this));

        return result;
    }

    public UIFlexGrid SetOccupancy(UIElement[,] occupancy)
    => SetOccupancy(occupancy, null, null);

    private UIFlexGrid SetOccupancy(
    UIElement[,] occupancy,
    UIElement? namedElement,
    string? assignedName)
    {
        VerifyAccess();

        ArgumentNullException.ThrowIfNull(occupancy);

        var next = (UIElement[,])occupancy.Clone();
        var members = ValidateOccupancy(next, out var nextStructure);

        var previous = _occupancy;
        var previousStructure = _structure;
        var previousGeometry = _geometry;
        var nextGeometry = CreateGeometryMap(members);

        ReconcileSubroot(
            _composition, members,
            apply: () =>
            {
                _occupancy = next;
                _structure = nextStructure;
                _geometry = nextGeometry;

                ClearAllocationCache();
            },
            rollback: () =>
            {
                foreach (var entry in nextGeometry)
                    if (!previousGeometry.ContainsKey(entry.Key))
                        entry.Value.Detach();

                _occupancy = previous;
                _structure = previousStructure;
                _geometry = previousGeometry;

                ClearAllocationCache();
            },
            commit: () =>
            {
                foreach (var entry in previousGeometry)
                    if (!nextGeometry.ContainsKey(entry.Key))
                        entry.Value.Detach();

                ReconcileGeometrySubscriptions(
                    previousGeometry, nextGeometry);

                PublishGeometryCommit();
            },
            namedElement: namedElement,
            assignedName: assignedName);

        return this;
    }

    private void PublishOccupancyChanged()
    {
        List<Exception>? errors = null;

        foreach (var property in new[]
        {
            nameof(RowCount), nameof(ColumnCount), "Occupancy"
        })
        {
            try { OnPropertyChanged(property); }
            catch (Exception ex) { (errors ??= new()).Add(ex); }
        }

        if (errors != null)
            throw new AggregateException(errors).Flatten();
    }

    public UIFlexGrid SetOccupancy(UIElement[][] occupancy)
    => SetOccupancy(NormalizeOccupancy(occupancy));

    public UIElement this[int row, int column]
    {
        get
        {
            VerifyAccess();
            return _occupancy[row, column];
        }
        set
        {
            VerifyAccess();

            ArgumentNullException.ThrowIfNull(value);

            if (ReferenceEquals(_occupancy[row, column], value))
                return;

            var next = GetOccupancy();

            next[row, column] = value;

            SetOccupancy(next);
        }
    }

    public bool Remove(UIElement element)
    {
        VerifyAccess();

        ArgumentNullException.ThrowIfNull(element);

        if (!_composition.Children.Any(child => ReferenceEquals(child, element)))
            return false;

        var next = GetOccupancy();
        var empty = new UIElement();

        for (int row = 0; row < RowCount; row++)
            for (int column = 0; column < ColumnCount; column++)
                if (ReferenceEquals(next[row, column], element))
                    next[row, column] = empty;

        SetOccupancy(next);

        return true;
    }

    public void Clear()
    => SetOccupancy(new UIElement[0, 0]);

    public UIFlexGrid RemoveRow(int row)
    {
        VerifyAccess();

        if (row < 0 || row >= RowCount)
            throw new ArgumentOutOfRangeException(nameof(row));

        var next = new UIElement[RowCount - 1, ColumnCount];

        for (int source = 0, target = 0; source < RowCount; source++)
        {
            if (source == row) continue;

            for (int column = 0; column < ColumnCount; column++)
                next[target, column] = _occupancy[source, column];

            target++;
        }

        return SetOccupancy(next);
    }

    public UIFlexGrid AddRow(params UIElement[] elements)
    {
        VerifyAccess();

        ArgumentNullException.ThrowIfNull(elements);

        int columns = Math.Max(ColumnCount, elements.Length);

        var next = new UIElement[RowCount + 1, columns];

        for (int row = 0; row < RowCount; row++)
        {
            var empty = new UIElement();

            for (int column = 0; column < columns; column++)
                next[row, column] = ColumnCount == 0
                    ? empty
                    : _occupancy[row, Math.Min(column, ColumnCount - 1)];
        }

        var placeholder = new UIElement();

        for (int column = 0; column < columns; column++)
            next[RowCount, column] = elements.Length == 0
                ? placeholder
                : elements[Math.Min(column, elements.Length - 1)];

        return SetOccupancy(next);
    }

    public UIFlexGrid Add(UIElement element)
    {
        VerifyAccess();

        ArgumentNullException.ThrowIfNull(element);

        return SetOccupancy(CreateAppendOccupancy(element));
    }

    private UIElement[,] CreateAppendOccupancy(UIElement element)
    {
        if (RowCount == 0)
            return new UIElement[,] { { element } };

        var next = new UIElement[RowCount, ColumnCount + 1];

        for (int row = 0; row < RowCount; row++)
        {
            for (int column = 0; column < ColumnCount; column++)
                next[row, column] = _occupancy[row, column];

            next[row, ColumnCount] = row == RowCount - 1
                ? element
                : ColumnCount == 0
                    ? new UIElement()
                    : _occupancy[row, ColumnCount - 1];
        }

        return next;
    }

    public UIElement? this[string name]
    {
        get
        {
            VerifyAccess();
            ArgumentNullException.ThrowIfNull(name);
            return _composition[name];
        }
        set
        {
            VerifyAccess();
            ArgumentNullException.ThrowIfNull(name);
            ArgumentNullException.ThrowIfNull(value);

            var existing = this[name];
            if (ReferenceEquals(existing, value)) return;

            _composition.Children.ValidateOwnership(value);

            if (existing == null)
            {
                SetOccupancy(CreateAppendOccupancy(value), value, name);
                return;
            }

            var next = GetOccupancy();
            for (int row = 0; row < RowCount; row++)
                for (int column = 0; column < ColumnCount; column++)
                    if (ReferenceEquals(next[row, column], existing))
                        next[row, column] = value;

            SetOccupancy(next, value, name);
        }
    }

    public override bool TryGetMember(GetMemberBinder binder, out object? result)
    {
        result = this[binder.Name];
        return result != null;
    }

    public override bool TrySetMember(SetMemberBinder binder, object? value)
    {
        VerifyAccess();
        if (value is not UIElement element)
            throw new ArgumentException("Value must be a UIElement");

        this[binder.Name] = element;
        return true;
    }

    protected override UIElement CreateClone()
    {
        var clones = new Dictionary<UIElement, UIElement>(
            ReferenceEqualityComparer.Instance);

        var occupancy = new UIElement[RowCount, ColumnCount];

        for (int row = 0; row < RowCount; row++)
            for (int column = 0; column < ColumnCount; column++)
            {
                var member = _occupancy[row, column];

                if (!clones.TryGetValue(member, out var clone))
                {
                    clone = member.CloneCore();
                    clones.Add(member, clone);
                }

                occupancy[row, column] = clone;
            }

        var result = new UIFlexGrid(occupancy);

        result.DefaultGeometry.CopyFrom(DefaultGeometry);

        CopyAppearanceTo(result);

        foreach (var entry in clones)
            result.GetGeometry(entry.Value)
                .CopyFrom(GetGeometry(entry.Key));

        return result;
    }

    protected override void OnSubrootDeferredDelete(UIContainer root, UIElement element)
    {
        if (ReferenceEquals(root, _composition))
            Remove(element);
    }

    protected override void OnSubrootAcquisitionRelease(
    UIContainer root,
    UIElement element)
    {
        if (!ReferenceEquals(root, _composition))
        {
            base.OnSubrootAcquisitionRelease(root, element);
            return;
        }

        if (!Remove(element))
            throw new LogicalContractException(
                "The FlexGrid could not release " +
                "the acquired source component.");
    }
}
