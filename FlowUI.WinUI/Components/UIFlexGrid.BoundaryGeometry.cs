using FlowUI.WinUI.Core.Component.GridLayout;

namespace FlowUI.WinUI.Components;

public partial class UIFlexGrid
{
    private GridBoundaryMember[] ResolveBoundaryMembers()
    {
        var (members, allocation, effective) = ResolveGeometry();

        var result = new GridBoundaryMember[members.Length];

        for (int i = 0; i < members.Length; i++)
            result[i] = new(
                _structure[members[i]],
                allocation.Bounds[i],
                effective[i]);

        return result;
    }
}