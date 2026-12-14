using System;
using Microsoft.UI.Xaml;

namespace FlowUI.WinUI.Core;

public sealed class NativeTagTemplate<TNative> where TNative : FrameworkElement
{
    public string Name { get; }
    internal Action<TNative> Configure { get; }

    public NativeTagTemplate(string name, Action<TNative> configure)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(configure);
        Name = name;
        Configure = configure;
    }
}
