using Microsoft.UI.Xaml.Media;
using Windows.Foundation;

namespace FlowUI.WinUI.Components;

public partial class UIGrid3D
{
    private sealed partial class Plane
    {
        private readonly RectangleGeometry _rectangleClip = new();
        private Size? _lastSize;

        // Only ordinary bounds clipping remains. Occlusion is handled by
        // stacking the opaque native grid backgrounds in depth order.
        internal void Clip(Size size)
        {
            if (_lastSize.HasValue && _lastSize.Value.Equals(size)) return;
            _lastSize = size;
            _rectangleClip.Rect = new Rect(0, 0, size.Width, size.Height);
            Surface.Clip = _rectangleClip;
        }

        private void ReleaseClip()
        {
            Surface.Clip = null;
            _lastSize = null;
        }
    }
}
