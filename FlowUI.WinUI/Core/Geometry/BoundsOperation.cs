namespace FlowUI.WinUI.Core;

internal enum BoundsOperationKind
{
    Extend,
    Move,
    Relinquish
}

internal readonly record struct BoundsOperation(
    BoundsOperationKind Kind,
    BoundsDirection Direction,
    Anchor Vector,
    BoundsExtent Extent);