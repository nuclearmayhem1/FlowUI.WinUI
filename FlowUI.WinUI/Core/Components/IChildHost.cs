using Microsoft.UI.Xaml;

namespace FlowUI.WinUI.Core;

public interface IChildHost
{
    void Insert(int index, FrameworkElement child);
    void Remove(FrameworkElement child);
}