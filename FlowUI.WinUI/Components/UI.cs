using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FlowElement = FlowUI.WinUI.Core.UIElement;

namespace FlowUI.WinUI.Components;

public class UI<T> : FlowElement, INativeElement, INativeConfigurable<UI<T>, T> where T : FrameworkElement, new()
{
    public UI<T> Native(Action<T> configure, params string[] properties)
    {
        AddNativeConfiguration(configure, properties);
        return this;
    }

    internal void ApplyNative(T control)
    {
        ApplyTemplateScopes(control);
        ApplyNativeConfigurations(control);
    }

    public UI(string? name = null) : base(name) { }

    public FrameworkElement RenderNative()
    {
        var control = new T();
        ApplyNative(control);
        return control;
    }

    protected override FlowUI.WinUI.Core.UIElement CreateClone()
        => new UI<T>();
}
