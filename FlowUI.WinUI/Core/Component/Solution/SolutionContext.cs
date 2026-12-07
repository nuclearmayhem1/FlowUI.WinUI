using System;

namespace FlowUI.WinUI.Core.Component.Solution;

public sealed class SolutionContext
{
    private readonly Func<
        SolutionMember,
        SolutionDeclaration?,
        UIElement?> _resolveMember;

    public SolutionStructure Structure { get; }
    public ExpressionParameters Parameters { get; }

    public object? Source => Structure.Source;

    public int Depth { get; }

    public bool IsReadOnly { get; }

    public Action<object?>? Edit { get; }

    internal SolutionContext(
        SolutionStructure structure,
        int depth,
        bool isReadOnly,
        Action<object?>? edit,
        Func<
            SolutionMember,
            SolutionDeclaration?,
            UIElement?> resolveMember, ExpressionParameters? parameters = null)
    {
        Structure = structure;
        Parameters = parameters ?? ExpressionParameters.Empty;
        Depth = depth;
        IsReadOnly = isReadOnly;
        Edit = edit;
        _resolveMember = resolveMember;
    }

    public UIElement? ResolveMember(
        SolutionMember member,
        SolutionDeclaration? solution = null)
    {
        ArgumentNullException.ThrowIfNull(member);

        return _resolveMember(member, solution);
    }
}