using Microsoft.UI.Xaml;

namespace FlowUI.WinUI.Core;

internal interface IComponent
{
    FrameworkElement RenderComponent();
}