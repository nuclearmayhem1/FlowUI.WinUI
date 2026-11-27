using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;

namespace FlowUI.WinUI.Core;

public static class ChildHost
{
    public static IChildHost Panel(Panel panel)
    {
        ArgumentNullException.ThrowIfNull(panel);

        return new PanelChildHost(panel);
    }

    private sealed class PanelChildHost : IChildHost
    {
        private readonly Panel _panel;

        public PanelChildHost(Panel panel)
            => _panel = panel;

        public void Insert(int index, FrameworkElement child)
            => _panel.Children.Insert(index, child);

        public void Remove(FrameworkElement child)
            => _panel.Children.Remove(child);
    }
}