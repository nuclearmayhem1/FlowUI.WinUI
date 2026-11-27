using System;

namespace FlowUI.WinUI.Core;

public interface INativeConfigurable<TElement, TNative>
    where TElement : UIElement
{
    TElement Native(Action<TNative> configure, params string[] properties);
}