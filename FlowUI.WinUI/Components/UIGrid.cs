using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using FlowElement = FlowUI.WinUI.Core.UIElement;

namespace FlowUI.WinUI.Components;

public class UIGrid : UIContainer,
    IComponent,
    INativeConfigurable<UIGrid, Grid>
{
    private FlowElement[,] _elements = new FlowElement[0, 0];

    private Dictionary<FlowElement, (int Row, int Column)> _coordinates =
        new(ReferenceEqualityComparer.Instance);

    private event Action? CompositionChanged;

    // Optional shared native panel styling supplied by a compound owner.
    internal Action<UIGrid, ComponentContext<Grid>>? ConfigureOwnerNative { get; init; }

    public int RowCount => _elements.GetLength(0);
    public int ColumnCount => _elements.GetLength(1);

    public UIGrid(string? name = null) : base(name) { }

    public UIGrid(FlowElement[,] elements, string? name = null)
        : this(name)
    {
        SetElements(elements);
    }

    public FlowElement[,] GetElements()
    {
        VerifyAccess();

        return (FlowElement[,])_elements.Clone();
    }

    public void SetElements(FlowElement[,] elements)
        => SetElements(elements, null, null);

    internal void SetElements(FlowElement[,] elements, FlowElement authority)
        => SetElements(elements, null, null, authority: authority);

    private void SetElements(
        FlowElement[,] elements,
        FlowElement? namedElement,
        string? assignedName, Action? committed = null, FlowElement? authority = null)
    {
        VerifyAccess();

        ArgumentNullException.ThrowIfNull(elements);

        var next = (FlowElement[,])elements.Clone();

        var members = new List<FlowElement>(next.Length);

        var coordinates =
            new Dictionary<FlowElement, (int Row, int Column)>(
                next.Length,
                ReferenceEqualityComparer.Instance);

        for (int row = 0; row < next.GetLength(0); row++)
            for (int column = 0; column < next.GetLength(1); column++)
            {
                var member = next[row, column];

                ArgumentNullException.ThrowIfNull(member);

                if (!coordinates.TryAdd(member, (row, column)))
                    throw new InvalidOperationException(
                        "An element cannot occupy multiple grid cells.");

                members.Add(member);
            }

        var previous = _elements;
        var previousCoordinates = _coordinates;

        Children.Reconcile(
            members,
            apply: () =>
            {
                _elements = next;
                _coordinates = coordinates;
            },
            rollback: () =>
            {
                _elements = previous;
                _coordinates = previousCoordinates;
            },
            commit: PublishCompositionChanged,
            namedElement: namedElement,
            assignedName: assignedName, authority: authority, committed: committed);
    }

    public FlowElement this[int row, int column]
    {
        get
        {
            VerifyAccess();

            return _elements[row, column];
        }
        set
        {
            VerifyAccess();

            ArgumentNullException.ThrowIfNull(value);

            if (ReferenceEquals(_elements[row, column], value))
                return;

            var next = GetElements();

            next[row, column] = value;

            SetElements(next);
        }
    }

    protected internal override void ValidateCompositionDestination(string? name)
    {
        if (name == null || !Children.Any(child => child.Name == name))
            ValidateDirectChildMutation();
    }

    protected internal override void ValidateDirectChildMutation()
        => throw new InvalidOperationException(
            "Grid composition must preserve rectangular structure.");

    protected internal override bool HandleChildReplacement(
        int index, FlowElement element)
    {
        this[index / ColumnCount, index % ColumnCount] = element;

        return true;
    }

    protected internal override bool HandleChildRemoval(int index)
    {
        this[index / ColumnCount, index % ColumnCount] =
            new FlowElement();

        return true;
    }

    protected internal override bool HandleChildClear()
    {
        SetElements(new FlowElement[0, 0]);

        return true;
    }

    protected internal override bool HandleNamedAssignment(
        string name, FlowElement element, Action? committed = null)
    {
        var existing = Get(name);

        if (existing == null)
            throw new InvalidOperationException(
                "Named assignment cannot introduce a new grid cell.");

        if (ReferenceEquals(existing, element))
        {
            committed?.Invoke();
            return true;
        }

        var coordinate = _coordinates[existing];
        var next = GetElements();

        next[coordinate.Row, coordinate.Column] = element;

        SetElements(next, element, name, committed);

        return true;
    }

    private void PublishCompositionChanged()
    {
        List<Exception>? errors = null;

        void Publish(Action notification)
        {
            try
            {
                notification();
            }
            catch (Exception ex)
            {
                (errors ??= new()).Add(ex);
            }
        }

        Publish(() => CompositionChanged?.Invoke());

        Publish(() => OnPropertyChanged(nameof(RowCount)));
        Publish(() => OnPropertyChanged(nameof(ColumnCount)));
        Publish(() => OnPropertyChanged("Elements"));

        if (errors != null)
            throw new AggregateException(errors).Flatten();
    }

    protected override FlowElement CreateClone()
        => new UIGrid { ConfigureOwnerNative = ConfigureOwnerNative };

    protected internal override void CloneCompositionTo(
        UIContainer destination)
    {
        var grid = (UIGrid)destination;

        grid.Constraint = Constraint;

        var elements = new FlowElement[RowCount, ColumnCount];

        for (int row = 0; row < RowCount; row++)
            for (int column = 0; column < ColumnCount; column++)
                elements[row, column] =
                    _elements[row, column].CloneCore();

        grid.SetElements(elements);
    }

    public UIGrid Native(
        Action<Grid> configure,
        params string[] properties)
    {
        AddNativeConfiguration(configure, properties);

        return this;
    }

    FrameworkElement IComponent.RenderComponent()
    {
        NativeGridHost? host = null;

        return ComponentPipeline.RenderContainer<Grid>(
            this,
            ComponentPipeline.CreateNative<Grid>,
            grid => host = new NativeGridHost(this, grid),
            configure: null,
            connect: context =>
            {
                ConfigureOwnerNative?.Invoke(this, context);
                Action refresh = host!.Refresh;

                context.Subscribe(
                    () => CompositionChanged += refresh,
                    () => CompositionChanged -= refresh);
            }, configureNative: ConfigureOwnerNative == null);
    }

    internal void RefreshDefinitions(Grid grid)
    {
        while (grid.RowDefinitions.Count > RowCount)
            grid.RowDefinitions.RemoveAt(
                grid.RowDefinitions.Count - 1);

        while (grid.RowDefinitions.Count < RowCount)
            grid.RowDefinitions.Add(new RowDefinition
            {
                Height = new GridLength(1, GridUnitType.Star)
            });

        while (grid.ColumnDefinitions.Count > ColumnCount)
            grid.ColumnDefinitions.RemoveAt(
                grid.ColumnDefinitions.Count - 1);

        while (grid.ColumnDefinitions.Count < ColumnCount)
            grid.ColumnDefinitions.Add(new ColumnDefinition
            {
                Width = new GridLength(1, GridUnitType.Star)
            });
    }


    private sealed class NativeGridHost : IChildHost
    {
        private readonly UIGrid _owner;
        private readonly Grid _grid;

        private readonly Dictionary<FlowElement, FrameworkElement>
            _children = new(ReferenceEqualityComparer.Instance);

        internal NativeGridHost(UIGrid owner, Grid grid)
        {
            _owner = owner;
            _grid = grid;

            RefreshDefinitions();
        }

        private void RefreshDefinitions() => _owner.RefreshDefinitions(_grid);

        private void Place(
            FlowElement element,
            FrameworkElement child)
        {
            var coordinate = _owner._coordinates[element];

            Grid.SetRow(child, coordinate.Row);
            Grid.SetColumn(child, coordinate.Column);
        }

        internal void Refresh()
        {
            RefreshDefinitions();

            foreach (var entry in _children)
                if (_owner._coordinates.ContainsKey(entry.Key))
                    Place(entry.Key, entry.Value);
        }

        public void Insert(
            int index,
            FlowElement element,
            FrameworkElement child)
        {
            Place(element, child);

            _children.Add(element, child);

            try
            {
                _grid.Children.Insert(index, child);
            }
            catch
            {
                _children.Remove(element);
                throw;
            }
        }

        public void Remove(
            FlowElement element,
            FrameworkElement child)
        {
            _grid.Children.Remove(child);

            _children.Remove(element);
        }

        public void Insert(int index, FrameworkElement child)
            => throw new NotSupportedException(
                "Grid insertion requires a logical element.");

        public void Remove(FrameworkElement child)
            => throw new NotSupportedException(
                "Grid removal requires a logical element.");
    }
}