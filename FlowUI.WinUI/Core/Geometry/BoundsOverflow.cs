namespace FlowUI.WinUI.Core;

/// <summary>Controls whether FlowUI adds clipping to the owning component's local render rectangle.</summary>
public enum BoundsOverflow
{
    /// <summary>Uses the owning presentation's default overflow policy.</summary>
    Auto,

    /// <summary>Does not impose FlowUI clipping; native clipping remains in effect.</summary>
    Show,

    /// <summary>Clips the component and its content to its own resolved render extent.</summary>
    /// <remarks>Temporarily owns the native Clip property. Native Clip bindings cannot be replaced.</remarks>
    Hide
}