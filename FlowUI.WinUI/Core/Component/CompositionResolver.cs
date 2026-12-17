using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core.Component.Solution;
using FlowUI.WinUI.Solutions;

namespace FlowUI.WinUI.Core.Component;

internal static class CompositionResolver
{
    internal static CompositionResult Resolve(object? source, Type? declaredType = null, SolutionDeclaration? explicitSolution = null)
    {
        if (source is IExplicitExpression expression)
        {
            explicitSolution = expression.Solution;
            declaredType = expression.SourceType;
            source = expression.Source;
        }

        ExpressionParameters? parameters = null;

        if (source is ILiftedExpression lifted)
        {
            if (lifted.IsAlternate)
            {
                var alternateSolution =
                    GetAlternateCollectionSolution(lifted);

                if (alternateSolution == null)
                    return CompositionResult.Success(
                        CreateAlternate(lifted));

                explicitSolution ??= alternateSolution;
            }

            source = lifted.Value;
            declaredType = lifted.ValueType;
            parameters = lifted.Parameters;
        }

        if (source is UIElement element)
        {
            element.VerifyAccess();
            if (element is UICollection collection)
            {
                if (explicitSolution != null) collection.Solution = explicitSolution;
                return CompositionResult.Success(element);
            }
            explicitSolution ??= element.ExplicitSolution;
            if (explicitSolution == null && SolutionRegistry.CanUseIdentityFastPath)
                return CompositionResult.Success(element);
        }

        if (source == null && IsCollectionContract(declaredType))
            throw new ArgumentNullException(nameof(source));

        if (SolutionNormalizer.Recognize(source) != SolutionShape.Singular)
            return CompositionResult.Success(CreateCollection(source!, declaredType, explicitSolution, parameters), temporary: true);

        try
        {
            if (source == null && explicitSolution == null)
                return CompositionResult.Success(declaredType != null && typeof(UIElement).IsAssignableFrom(declaredType)
                    ? ComponentConstruction.Create(declaredType) : new UIElement(), nullMaterialization: true);

            return CompositionResult.Success(SolutionPipeline.Solve(source, declaredType, explicitSolution, parameters: parameters),
                nullMaterialization: source == null && explicitSolution == null);
        }
        catch (Exception error) when (!LogicalContractException.IsPresent(error) && error is not AggregateException)
        {
            return CompositionResult.Failed(error);
        }
    }

    internal static CompositionResult ResolveArray<T>(T[] source, SolutionDeclaration? solution = null)
        => Temporary(source, () => new UICollection1D<T>(source, solution));
    internal static CompositionResult ResolveArray<T>(T[,] source, SolutionDeclaration? solution = null)
        => Temporary(source, () => new UICollection2D<T>(source, solution));
    internal static CompositionResult ResolveArray<T>(T[,,] source, SolutionDeclaration? solution = null)
        => Temporary(source, () => new UICollection3D<T>(source, solution));
    internal static CompositionResult ResolveList<T>(IList<T> source, SolutionDeclaration? solution = null)
        => Temporary(source, () => new UICollectionList<T>(source, solution));
    internal static CompositionResult ResolveReadOnlyList<T>(IReadOnlyList<T> source, SolutionDeclaration? solution = null)
        => Temporary(source, () => new UICollectionReadOnlyList<T>(source, solution));
    internal static CompositionResult ResolveEnumerable<T>(IEnumerable<T> source, SolutionDeclaration? solution = null)
        => Temporary(source, () => new UICollectionEnumerable<T>(source, solution));

    private static CompositionResult Temporary(object? source, Func<UICollection> create)
    {
        ArgumentNullException.ThrowIfNull(source);
        return CompositionResult.Success(create(), temporary: true);
    }

    private static bool IsCollectionContract(Type? type)
        => type != null && (type.IsArray || type.IsGenericType && WrapperDefinition(type.GetGenericTypeDefinition()) != null);

    private static Type? WrapperDefinition(Type definition)
        => definition == typeof(IList<>) ? typeof(UICollectionList<>)
        : definition == typeof(IReadOnlyList<>) ? typeof(UICollectionReadOnlyList<>)
        : definition == typeof(IEnumerable<>) ? typeof(UICollectionEnumerable<>) : null;

    internal static SolutionDeclaration? GetAlternateCollectionSolution(
    ILiftedExpression expression)
    {
        return expression.Value switch
        {
            Array { Rank: 1 } => WrapSolution.Declaration,
            Array { Rank: 2 } => FlexGridSolution.Declaration,
            Array => null,
            string => null,
            UIElement => null,
            System.Collections.IEnumerable => WrapSolution.Declaration,
            _ => null
        };
    }

    internal static UIField CreateAlternate(ILiftedExpression expression)
        => new UIField(
            expression.ValueType,
            expression.Value,
            null,
            expression.Parameters.Implementation,
            expression.Parameters);

    private static UICollection CreateCollection(object source, Type? declaredType, SolutionDeclaration? solution, ExpressionParameters? parameters)
    {
        Type? wrapper = null;
        if (declaredType != null && declaredType.IsGenericType && declaredType.IsInstanceOfType(source))
            wrapper = WrapperDefinition(declaredType.GetGenericTypeDefinition())?.MakeGenericType(declaredType.GetGenericArguments());

        if (wrapper == null && source is Array array)
        {
            var type = declaredType?.IsArray == true && declaredType.IsInstanceOfType(source) ? declaredType : array.GetType();
            if (array.Rank == 1 && array.GetType().IsSZArray)
                wrapper = typeof(UICollection1D<>).MakeGenericType(type.GetElementType()!);
            else if (array.Rank == 2 && array.GetLowerBound(0) == 0 && array.GetLowerBound(1) == 0)
                wrapper = typeof(UICollection2D<>).MakeGenericType(type.GetElementType()!);
            else if (array.Rank == 3 && array.GetLowerBound(0) == 0 && array.GetLowerBound(1) == 0 && array.GetLowerBound(2) == 0)
                wrapper = typeof(UICollection3D<>).MakeGenericType(type.GetElementType()!);
        }
        else if (wrapper == null)
        {
            var interfaces = source.GetType().GetInterfaces();
            var memberTypes = interfaces.Where(t => t.IsGenericType && t.GetGenericTypeDefinition() == typeof(IEnumerable<>))
                .Select(t => t.GetGenericArguments()[0]).Distinct().ToArray();
            if (memberTypes.Length == 1)
            {
                foreach (var definition in new[] { typeof(IList<>), typeof(IReadOnlyList<>), typeof(IEnumerable<>) })
                {
                    if (!definition.MakeGenericType(memberTypes).IsInstanceOfType(source)) continue;
                    wrapper = WrapperDefinition(definition)!.MakeGenericType(memberTypes);
                    break;
                }
            }
        }

        if (wrapper == null) return new UICollection(source, solution, null, parameters);
        try
        {
            return (UICollection)Activator.CreateInstance(wrapper, BindingFlags.Instance | BindingFlags.NonPublic, null, new object?[] { source, solution, null, parameters }, null)!;
        }
        catch (TargetInvocationException error) when (error.InnerException != null)
        {
            ExceptionDispatchInfo.Capture(error.InnerException).Throw();
            throw;
        }
    }
}
