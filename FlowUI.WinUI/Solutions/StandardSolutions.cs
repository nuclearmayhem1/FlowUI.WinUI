using FlowUI.WinUI.Core;
using FlowUI.WinUI.Core.Component.Solution;
using System.Collections.Generic;

namespace FlowUI.WinUI.Solutions;

internal static class StandardSolutions
{

    private static readonly HashSet<SolutionDeclaration>
    _standardDeclarations = new();

    internal static bool IsStandard(
        SolutionDeclaration solution)
        => _standardDeclarations.Contains(solution);

    internal static bool IsStandardRegistration(
        SolutionRegistration registration)
        => IsStandard(registration.Solution)
            && ReferenceEquals(
                registration.Pattern,
                registration.Solution.Pattern);

    internal static void Register()
    {
        RegisterGeneral(IdentitySolution.Declaration);
        RegisterGeneral(StackSolution.Declaration);
        RegisterGeneral(GridSolution.Declaration);
        RegisterGeneral(Grid3DSolution.Declaration);

        RegisterAvailable(WrapSolution.Declaration);
        RegisterAvailable(FlexGridSolution.Declaration);

        SolutionRegistry.Register(NullSolution.Declaration);

        RegisterDefault(PrimitiveSolutions.String);
        RegisterDefault(PrimitiveSolutions.Char);
        RegisterDefault(PrimitiveSolutions.Boolean);

        RegisterDefault(PrimitiveSolutions.Byte);
        RegisterDefault(PrimitiveSolutions.SByte);
        RegisterDefault(PrimitiveSolutions.Int16);
        RegisterDefault(PrimitiveSolutions.UInt16);
        RegisterDefault(PrimitiveSolutions.Int32);
        RegisterDefault(PrimitiveSolutions.UInt32);
        RegisterDefault(PrimitiveSolutions.Int64);
        RegisterDefault(PrimitiveSolutions.UInt64);
        RegisterDefault(PrimitiveSolutions.IntPtr);
        RegisterDefault(PrimitiveSolutions.UIntPtr);
        RegisterDefault(PrimitiveSolutions.Single);
        RegisterDefault(PrimitiveSolutions.Double);
        RegisterDefault(PrimitiveSolutions.Decimal);
        RegisterDefault(PrimitiveSolutions.Half);
        RegisterDefault(PrimitiveSolutions.Int128);
        RegisterDefault(PrimitiveSolutions.UInt128);
        RegisterDefault(PrimitiveSolutions.BigInteger);

        RegisterGeneral(PrimitiveSolutions.Enum);

        RegisterDefault(PrimitiveSolutions.DateTime);
        RegisterDefault(PrimitiveSolutions.DateTimeOffset);
        RegisterDefault(PrimitiveSolutions.DateOnly);
        RegisterDefault(PrimitiveSolutions.TimeOnly);
        RegisterDefault(PrimitiveSolutions.TimeSpan);
        RegisterDefault(PrimitiveSolutions.Guid);

        RegisterGeneral(ImageSolution.Declaration);
    }

    private static void RegisterAvailable(
        SolutionDeclaration solution)
    {
        _standardDeclarations.Add(solution);

        SolutionRegistry.Register(solution);
    }

    private static void RegisterGeneral(
        SolutionDeclaration solution)
    {
        RegisterAvailable(solution);

        SolutionRegistry.SetGeneral(
            solution.Pattern, solution);
    }

    private static void RegisterDefault<TSource, TResult>(
        SolutionDeclaration<TSource, TResult> solution) where TResult : UIElement
    {
        SolutionRegistry.RegisterProtectedContract(typeof(TSource), solution.ResultType);
        _standardDeclarations.Add(solution);

        SolutionRegistry.Register(solution);

        SolutionRegistry.SetDefault(
            solution.Pattern, solution);
    }
}