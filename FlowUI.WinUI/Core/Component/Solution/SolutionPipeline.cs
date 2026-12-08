
using System;
using System.Collections.Generic;
using FlowUI.WinUI.Core.Component.Collection;

namespace FlowUI.WinUI.Core.Component.Solution;

internal sealed class SolutionPipeline
{
    private readonly HashSet<object> _activeSources =
        new(ReferenceEqualityComparer.Instance);

    private readonly CollectionAcquisitions? _acquisitions;

    private CollectionMaterialization? _materialization;

    private SolutionPipeline(
        CollectionAcquisitions? acquisitions = null)
    {
        _acquisitions = acquisitions;
    }

    internal static UIElement Solve(
        object? source,
        Type? declaredType = null,
        SolutionDeclaration? explicitSolution = null,
        bool isReadOnly = true,
        Action<object?>? edit = null, ExpressionParameters? parameters = null)
    {
        if (source is UIElement element &&
            explicitSolution == null &&
            SolutionRegistry.CanUseIdentityFastPath)
        {
            return element;
        }

        return new SolutionPipeline().Execute(
            source,
            declaredType,
            explicitSolution,
            isReadOnly,
            edit, parameters: parameters);
    }

    internal static CollectionSolutionResult SolveCollection(
        object source,
        Type declaredType,
        SolutionDeclaration? explicitSolution = null,
        bool isReadOnly = true,
        Action<object?>? edit = null, ExpressionParameters? parameters = null)
    {
        CollectionSource.Validate(source, declaredType);

        var acquisitions = new CollectionAcquisitions();
        var pipeline = new SolutionPipeline(acquisitions);

        try
        {
            UIElement presentation;

            using (new CollectionAcquisitionScope(acquisitions))
            {
                presentation = pipeline.Execute(
                    source,
                    declaredType,
                    explicitSolution,
                    isReadOnly,
                    edit, parameters: parameters);
            }

            acquisitions.ValidatePresentation(presentation);

            return new CollectionSolutionResult(
                presentation,
                acquisitions,
                pipeline._materialization);
        }
        catch (Exception solutionError)
        {
            try
            {
                acquisitions.Release();
            }
            catch (Exception cleanupError)
            {
                throw new AggregateException(
                    solutionError, cleanupError).Flatten();
            }

            throw;
        }
    }

    private UIElement Execute(
        object? source,
        Type? declaredType,
        SolutionDeclaration? explicitSolution,
        bool isReadOnly,
        Action<object?>? edit,
        int depth = 0, ExpressionParameters? parameters = null)
    {
        if (source is ILiftedExpression lifted)
        {
            if (lifted.IsAlternate)
            {
                var alternateSolution =
                    CompositionResolver.GetAlternateCollectionSolution(lifted);

                if (alternateSolution == null)
                    return CompositionResolver.CreateAlternate(lifted);

                explicitSolution ??= alternateSolution;
            }

            source = lifted.Value;
            declaredType = lifted.ValueType;
            parameters = lifted.Parameters;
        }

        if (source != null &&
            _activeSources.Contains(source))
        {
            throw new InvalidOperationException(
                "A recursive solution cycle was detected.");
        }

        if (source is UIElement existing)
        {
            _acquisitions?.Register(existing);

            if (explicitSolution == null &&
                SolutionRegistry.CanUseIdentityFastPath)
            {
                return existing;
            }
        }

        bool trackSource =
            source != null &&
            source is not string &&
            !source.GetType().IsValueType;

        if (trackSource)
            _activeSources.Add(source!);

        try
        {
            var structure = SolutionNormalizer.Normalize(
                source, declaredType);

            RegisterMembers(structure);

            var solution = SolutionResolver.Resolve(
                structure, explicitSolution);

            var context = new SolutionContext(
                structure,
                depth,
                isReadOnly,
                edit,
                (member, memberSolution) => ResolveMember(
                    structure,
                    member,
                    memberSolution,
                    isReadOnly,
                    depth + 1), parameters);

            var result = solution.Execute(context);

            if (result == null)
                throw new InvalidOperationException(
                    $"Solution '{solution.Name}' returned null.");

            if (!solution.ResultType.IsInstanceOfType(result))
                throw new InvalidOperationException($"Solution '{solution.Name}' returned an incompatible result.");

            if (source is UIElement element &&
                !ReferenceEquals(element, result))
            {
                throw new LogicalContractException(
                    $"Solution '{solution.Name}' violated " +
                    "the UIElement identity contract.");
            }

            return result;
        }
        finally
        {
            if (trackSource)
                _activeSources.Remove(source!);
        }
    }

    private void RegisterMembers(
        SolutionStructure structure)
    {
        if (_acquisitions == null ||
            !structure.IsCollection)
            return;

        foreach (var member in structure.Members)
            if (member.Value is UIElement element)
                _acquisitions.Register(element);
    }


    private UIElement ResolveMember(
        SolutionStructure structure,
        SolutionMember member,
        SolutionDeclaration? explicitSolution,
        bool isReadOnly,
        int depth)
    {
        bool canMaterialize =
            _acquisitions != null &&
            structure.IsCollection &&
            member.Value == null &&
            typeof(UIElement).IsAssignableFrom(
                member.DeclaredType);

        if (!canMaterialize)
            return Execute(
                member.Value,
                member.DeclaredType,
                explicitSolution,
                isReadOnly,
                null,
                depth);

        var source = structure.Source!;

        var existing = _materialization?.Find(
            source, member.Coordinates);

        if (existing != null)
            return existing;

        var materializationType = source is Array array
            ? array.GetType().GetElementType()!
            : member.DeclaredType;

        var result = Execute(
            null,
            materializationType,
            explicitSolution,
            isReadOnly,
            null,
            depth);

        if (!member.DeclaredType.IsInstanceOfType(result) ||
            !materializationType.IsInstanceOfType(result))
            throw new InvalidOperationException(
                "The materialized component is incompatible " +
                "with its declared source type.");

        var slot = CollectionSource.GetWritableSlot(
            source, member.Coordinates);

        if (slot == null)
            return result;

        _acquisitions!.Register(result);

        (_materialization ??= new()).Stage(
            source,
            member.Coordinates,
            slot,
            result);

        return result;
    }

}
