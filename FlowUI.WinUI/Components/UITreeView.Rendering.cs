using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System.Collections.Generic;

namespace FlowUI.WinUI.Components;

public partial class UITreeView
{
    private ListViewBase? _realizationList;
    private int _realizationGeneration;
    private readonly HashSet<TreeViewItem> _pendingRows = new();
    private readonly Dictionary<TreeViewItem, RowPresentation> _rowPresentations = new();

    private sealed record RowPresentation(Grid Host, ContentPresenter Presenter,
        FrameworkElement Chevron, FrameworkElement Visual, double PresenterOpacity,
        double ChevronOpacity, Visibility ChevronVisibility);

    protected override void Configure(ComponentContext<TreeView> context)
    {
        PrepareInfrastructureStyles();
    }

    private void ConnectRealization(ComponentContext<TreeView> context)
    {
        var tree = context.Native;
        void Loaded(object sender, RoutedEventArgs args) => AttachRealization(tree);
        context.Subscribe(() => tree.Loaded += Loaded, () => tree.Loaded -= Loaded);
        context.OnCleanup(DetachRealization);
        if (tree.IsLoaded) AttachRealization(tree);
    }

    private static T? FindVisual<T>(DependencyObject root, string? name = null) where T : FrameworkElement
    {
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            if (child is T match && (name == null || match.Name == name)) return match;
            var nested = FindVisual<T>(child, name);
            if (nested != null) return nested;
        }
        return null;
    }

    private void AttachRealization(TreeView tree)
    {
        var list = FindVisual<ListViewBase>(tree);
        if (list == null || ReferenceEquals(list, _realizationList)) return;
        DetachRealization();
        _realizationList = list;
        list.ContainerContentChanging += RealizeRow;
        ConnectGuides(list);
        RefreshRealizedRows(list, tree);
    }

    private void DetachRealization()
    {
        DisconnectGuides();
        _realizationGeneration++;
        if (_realizationList != null) _realizationList.ContainerContentChanging -= RealizeRow;
        _realizationList = null;
        _pendingRows.Clear();
        foreach (var row in new List<TreeViewItem>(_rowPresentations.Keys)) RemovePresentation(row);
    }

    private void RefreshRealizedRows(DependencyObject root, TreeView tree)
    {
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            if (child is TreeViewItem row) QueueRow(row);
            else RefreshRealizedRows(child, tree);
        }
    }

    private void RealizeRow(ListViewBase sender, ContainerContentChangingEventArgs args)
    {
        if (args.ItemContainer is not TreeViewItem row) return;
        if (args.InRecycleQueue) { RemovePresentation(row); return; }
        QueueRow(row);
    }

    private void RefreshRow(TreeViewNode node)
    {
        if (GetNative().ContainerFromNode(node) is TreeViewItem row) QueueRow(row);
    }

    private void QueueRow(TreeViewItem row)
    {
        if (_realizationList == null || !_pendingRows.Add(row)) return;
        var generation = _realizationGeneration;
        if (!row.DispatcherQueue.TryEnqueue(() =>
        {
            if (generation != _realizationGeneration) return;
            _pendingRows.Remove(row);
            if (_realizationList == null) return;
            var tree = GetNative();
            var node = tree.NodeFromContainer(row);
            if (node == null || !ReferenceEquals(tree.ContainerFromNode(node), row) || !ContainsNode(node))
            { RemovePresentation(row); return; }
            ConfigureRow(row, node);
        })) _pendingRows.Remove(row);
    }

    private void RemovePresentation(TreeViewItem row)
    {
        if (!_rowPresentations.Remove(row, out var old)) return;
        old.Host.Children.Remove(old.Visual);
        old.Presenter.Opacity = old.PresenterOpacity;
        old.Chevron.Opacity = old.ChevronOpacity;
        old.Chevron.Visibility = old.ChevronVisibility;
    }

    private void ConfigureRow(TreeViewItem row, TreeViewNode node)
    {
        RemovePresentation(row);

        row.Padding = new Thickness(0);
        row.Margin = new Thickness(0);
        row.MinHeight = 0;

        var presenter = FindVisual<ContentPresenter>(row, "ContentPresenter");
        var chevron = FindVisual<Grid>(row, "ExpandCollapseChevron");
        if (presenter == null || chevron == null || VisualTreeHelper.GetParent(presenter) is not Grid host) return;

        FrameworkElement visual;
        if (node.Content is TreeItemData item)
        {
            var content = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
            var icon = new FontIcon
            {
                Glyph = item.IsFolder ? (node.IsExpanded ? "\uE838" : "\uE8B7") : "\uE8A5",
                FontSize = 20,
                VerticalAlignment = VerticalAlignment.Center
            };
            var name = new TextBlock { Text = item.Name, VerticalAlignment = VerticalAlignment.Center };
            var configureIcon = item.IsFolder
                ? (node.IsExpanded ? _infrastructureStyles.FolderOpen : _infrastructureStyles.FolderClosed)
                : _infrastructureStyles.File;
            configureIcon?.Invoke(icon);
            _infrastructureStyles.ItemName?.Invoke(name);
            content.Children.Add(icon);
            content.Children.Add(name);
            visual = content;
        }
        else if (node.Content is TreeContinuationData data) visual = CreateInfrastructureRow(node, data);
        else return;

        // Keep native container content and presenter bindings intact.
        Grid.SetRow(visual, Grid.GetRow(presenter));
        Grid.SetRowSpan(visual, Grid.GetRowSpan(presenter));
        Grid.SetColumn(visual, Grid.GetColumn(presenter));
        Grid.SetColumnSpan(visual, Grid.GetColumnSpan(presenter));
        visual.Margin = new Thickness(0);
        visual.HorizontalAlignment = HorizontalAlignment.Stretch;
        visual.VerticalAlignment = VerticalAlignment.Center;
        var presentation = new RowPresentation(host, presenter, chevron, visual, presenter.Opacity, chevron.Opacity, chevron.Visibility);
        host.Children.Add(visual);
        _rowPresentations.Add(row, presentation);
        presenter.Opacity = 0;
        chevron.Opacity = 0;
        chevron.Visibility = Visibility.Collapsed;
        ApplyIndentation(row, node, presentation);
    }

    private FrameworkElement CreateInfrastructureRow(TreeViewNode node, TreeContinuationData data)
    {
        if (data.Loading)
        {
            var progress = new ProgressBar
            {
                Minimum = 0,
                Maximum = 100,
                Value = data.Value,
                IsIndeterminate = data.IsIndeterminate,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalAlignment = VerticalAlignment.Center
            };

            _infrastructureStyles.Loading?.Invoke(progress);
            return progress;
        }

        if (data.ErrorMessage != null)
        {
            var grid = new Grid { ColumnSpacing = 4 };

            grid.ColumnDefinitions.Add(new ColumnDefinition
            {
                Width = new GridLength(1, GridUnitType.Star)
            });

            grid.ColumnDefinitions.Add(new ColumnDefinition
            {
                Width = GridLength.Auto
            });

            var error = new Border
            {
                MinHeight = 32,
                CornerRadius = new CornerRadius(4),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(10, 4, 10, 4),
                Background = (Brush)Microsoft.UI.Xaml.Application.Current.Resources["SystemFillColorCriticalBackgroundBrush"],
                BorderBrush = (Brush)Microsoft.UI.Xaml.Application.Current.Resources["CardStrokeColorDefaultBrush"]
            };

            var content = new Grid { ColumnSpacing = 8 };

            content.ColumnDefinitions.Add(new ColumnDefinition
            {
                Width = GridLength.Auto
            });

            content.ColumnDefinitions.Add(new ColumnDefinition
            {
                Width = new GridLength(1, GridUnitType.Star)
            });

            var icon = new FontIcon
            {
                Glyph = "\uEA39",
                FontSize = 16,
                Foreground = (Brush)Microsoft.UI.Xaml.Application.Current.Resources["SystemFillColorCriticalBrush"],
                VerticalAlignment = VerticalAlignment.Center
            };

            var message = new TextBlock
            {
                Text = data.ErrorMessage,
                TextWrapping = TextWrapping.Wrap,
                VerticalAlignment = VerticalAlignment.Center
            };

            Grid.SetColumn(message, 1);

            content.Children.Add(icon);
            content.Children.Add(message);

            error.Child = content;

            _infrastructureStyles.Error?.Invoke(error);

            var retry = new Button
            {
                Content = "Retry",
                Command = data.Command,
                CommandParameter = node,
                VerticalAlignment = VerticalAlignment.Stretch
            };

            _infrastructureStyles.Retry?.Invoke(retry);

            Grid.SetColumn(retry, 1);

            grid.Children.Add(error);
            grid.Children.Add(retry);

            return grid;
        }

        var button = new Button
        {
            Content = "Load more",
            Command = data.Command,
            CommandParameter = node,
            HorizontalAlignment = HorizontalAlignment.Stretch
        };

        _infrastructureStyles.LoadMore?.Invoke(button);
        return button;
    }
}
