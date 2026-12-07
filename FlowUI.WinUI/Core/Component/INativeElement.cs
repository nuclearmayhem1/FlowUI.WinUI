using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;

namespace FlowUI.WinUI.Core;

public interface INativeElement
{
    FrameworkElement RenderNative();
}