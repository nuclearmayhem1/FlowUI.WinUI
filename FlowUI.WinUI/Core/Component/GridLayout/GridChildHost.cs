using Microsoft.UI.Xaml;
using System;
using System.Collections.Generic;
using FlowElement = FlowUI.WinUI.Core.UIElement;

namespace FlowUI.WinUI.Core.Component.GridLayout;

internal sealed class GridChildHost : IChildHost
{
    private readonly GridLayoutPanel _panel;

    private readonly Dictionary<FlowElement, GridMemberHost> _hosts =
        new(ReferenceEqualityComparer.Instance);

    internal GridChildHost(GridLayoutPanel panel)
    {
        _panel = panel;
    }

    public void Insert(int index, FrameworkElement child)
        => throw new NotSupportedException(
            "Grid insertion requires logical member identity.");

    public void Remove(FrameworkElement child)
        => throw new NotSupportedException(
            "Grid removal requires logical member identity.");

    public void Insert(
        int index,
        FlowElement element,
        FrameworkElement child)
    {
        if (_hosts.ContainsKey(element))
            throw new InvalidOperationException(
                "The grid member already has a presentation host.");

        var host = new GridMemberHost(element, child);

        try
        {
            _panel.Children.Insert(index, host);
            _hosts.Add(element, host);
        }
        catch (Exception insertionError)
        {
            var errors = new List<Exception> { insertionError };

            try
            {
                _panel.Children.Remove(host);
            }
            catch (Exception ex)
            {
                errors.Add(ex);
            }

            try
            {
                host.ReleaseRepresentation();
            }
            catch (Exception ex)
            {
                errors.Add(ex);
            }

            if (errors.Count == 1)
                throw;

            throw new AggregateException(errors).Flatten();
        }
    }

    public void Remove(
        FlowElement element,
        FrameworkElement child)
    {
        if (!_hosts.TryGetValue(element, out var host))
            return;

        VerifyRepresentation(host, child);

        List<Exception>? errors = null;

        try
        {
            _panel.Children.Remove(host);
        }
        catch (Exception ex)
        {
            (errors ??= new()).Add(ex);
        }

        try
        {
            host.ReleaseRepresentation();
        }
        catch (Exception ex)
        {
            (errors ??= new()).Add(ex);
        }

        if (errors != null)
            throw new AggregateException(errors).Flatten();

        _hosts.Remove(element);
    }

    public void Move(
        int previousIndex,
        int targetIndex,
        FlowElement element,
        FrameworkElement child)
    {
        if (!_hosts.TryGetValue(element, out var host))
            throw new InvalidOperationException(
                "The grid member has no presentation host.");

        VerifyRepresentation(host, child);

        if (_panel.Children.IndexOf(host) != previousIndex)
            throw new InvalidOperationException(
                "The grid member presentation index is inconsistent.");

        if (previousIndex == targetIndex)
            return;

        try
        {
            _panel.Children.RemoveAt(previousIndex);
        }
        catch (Exception ex)
        {
            throw new ChildHostMoveException(false, ex);
        }

        try
        {
            _panel.Children.Insert(targetIndex, host);
        }
        catch (Exception moveError)
        {
            try
            {
                if (_panel.Children.Contains(host))
                    _panel.Children.Remove(host);

                _panel.Children.Insert(previousIndex, host);
            }
            catch (Exception restoreError)
            {
                throw new ChildHostMoveException(
                    false,
                    new AggregateException(
                        moveError, restoreError).Flatten());
            }

            throw new ChildHostMoveException(true, moveError);
        }
    }

    private static void VerifyRepresentation(
        GridMemberHost host,
        FrameworkElement child)
    {
        if (!ReferenceEquals(host.Representation, child))
            throw new InvalidOperationException(
                "The native representation does not match the grid member.");
    }
}