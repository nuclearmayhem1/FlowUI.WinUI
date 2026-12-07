using System;
using System.Collections.Generic;
using FlowUI.WinUI.Solutions;

namespace FlowUI.WinUI.Core.Component.Solution;

public static class SolutionRegistry
{
    private static readonly object _sync = new();

    private static readonly Dictionary<
        string, SolutionDeclaration> _solutions =
            new(StringComparer.Ordinal);

    private static readonly List<SolutionRegistration> _defaults = new();
    private static readonly List<SolutionRegistration> _generals = new();

    private static readonly Dictionary<Type, Type> _protectedContracts = new();

    internal static void RegisterProtectedContract(Type source, Type result)
        => _protectedContracts.Add(source, result);

    internal static bool IsImplicitResultCompatible(SolutionStructure structure, SolutionDeclaration solution)
        => structure.Source == null || !_protectedContracts.TryGetValue(structure.RuntimeType!, out var required)
            || required.IsAssignableFrom(solution.ResultType);

    private static volatile bool _canUseIdentityFastPath;

    internal static bool CanUseIdentityFastPath
        => _canUseIdentityFastPath;

    static SolutionRegistry()
    {
        StandardSolutions.Register();
        RefreshIdentityFastPath();
    }

    public static void Register(SolutionDeclaration solution)
    {
        ArgumentNullException.ThrowIfNull(solution);

        lock (_sync)
        {
            if (!_solutions.TryAdd(solution.Name, solution))
                throw new InvalidOperationException(
                    $"Solution '{solution.Name}' is already registered.");
        }
    }

    public static SolutionDeclaration Get(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        lock (_sync)
        {
            if (_solutions.TryGetValue(name, out var solution))
                return solution;
        }

        throw new KeyNotFoundException(
            $"Solution '{name}' is not registered.");
    }

    public static bool Unregister(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        lock (_sync)
        {
            if (!_solutions.Remove(name, out var solution))
                return false;

            _canUseIdentityFastPath = false;

            _defaults.RemoveAll(registration =>
                ReferenceEquals(registration.Solution, solution));

            _generals.RemoveAll(registration =>
                ReferenceEquals(registration.Solution, solution));

            RefreshIdentityFastPath();

            return true;
        }
    }

    public static SolutionRegistration SetDefault(
        SolutionPattern pattern,
        SolutionDeclaration solution)
    {
        ArgumentNullException.ThrowIfNull(pattern);

        if (pattern.Kind != SolutionPatternKind.Concrete)
            throw new ArgumentException(
                "Default registrations require a concrete pattern.",
                nameof(pattern));

        ArgumentNullException.ThrowIfNull(solution);
        if (pattern.ExactSourceType is Type source &&
            _protectedContracts.TryGetValue(source, out var required) &&
            !required.IsAssignableFrom(solution.ResultType))
            throw new LogicalContractException($"Default solution for '{source}' must declare a result assignable to '{required}'.");

        return SetRegistration(_defaults, pattern, solution);
    }

    public static SolutionRegistration SetGeneral(
        SolutionPattern pattern,
        SolutionDeclaration solution)
    {
        ArgumentNullException.ThrowIfNull(pattern);

        if (pattern.Kind != SolutionPatternKind.General)
            throw new ArgumentException(
                "General registrations require a generalized pattern.",
                nameof(pattern));

        return SetRegistration(_generals, pattern, solution);
    }

    public static bool RemoveDefault(
        SolutionRegistration registration)
        => RemoveRegistration(_defaults, registration);

    public static bool RemoveGeneral(
        SolutionRegistration registration)
        => RemoveRegistration(_generals, registration);

    internal static SolutionDeclaration? FindDefault(
        SolutionStructure structure)
        => FindRegistration(_defaults, structure, "default");

    internal static SolutionDeclaration? FindGeneral(
        SolutionStructure structure)
        => FindRegistration(_generals, structure, "general");

    private static SolutionRegistration SetRegistration(
        List<SolutionRegistration> registrations,
        SolutionPattern pattern,
        SolutionDeclaration solution)
    {
        ArgumentNullException.ThrowIfNull(pattern);
        ArgumentNullException.ThrowIfNull(solution);

        var registration = new SolutionRegistration(
            pattern, solution);

        lock (_sync)
        {
            _canUseIdentityFastPath = false;

            registrations.RemoveAll(existing =>
                ReferenceEquals(existing.Pattern, pattern));

            registrations.Add(registration);

            RefreshIdentityFastPath();
        }

        return registration;
    }

    private static bool RemoveRegistration(
        List<SolutionRegistration> registrations,
        SolutionRegistration registration)
    {
        ArgumentNullException.ThrowIfNull(registration);

        lock (_sync)
        {
            _canUseIdentityFastPath = false;

            bool removed = registrations.Remove(registration);

            RefreshIdentityFastPath();

            return removed;
        }
    }

    private static void RefreshIdentityFastPath()
    {
        _canUseIdentityFastPath = false;

        bool hasIdentity = false;

        foreach (var registration in _defaults)
        {
            if (!StandardSolutions.IsStandardRegistration(registration))
                return;
        }

        foreach (var registration in _generals)
        {
            if (!StandardSolutions.IsStandardRegistration(registration))
                return;

            if (ReferenceEquals(
                    registration.Solution,
                    IdentitySolution.Declaration))
            {
                hasIdentity = true;
            }
        }

        _canUseIdentityFastPath = hasIdentity;
    }

    private static SolutionDeclaration? FindRegistration(
        List<SolutionRegistration> registrations,
        SolutionStructure structure,
        string level)
    {
        SolutionRegistration[] snapshot;

        lock (_sync)
            snapshot = registrations.ToArray();

        SolutionDeclaration? selected = null;

        foreach (var registration in snapshot)
        {
            if (!registration.Pattern.Matches(structure))
                continue;

            if (structure.Source == null &&
                !registration.Solution.AcceptsNull)
            {
                continue;
            }

            if (!IsImplicitResultCompatible(structure, registration.Solution))
                continue;

            if (!registration.Solution.Matches(structure))
                throw new InvalidOperationException(
                    $"The {level} solution '{registration.Solution.Name}' " +
                    "is incompatible with the expression.");

            if (structure.Source == null &&
                (!registration.Solution.AcceptsNull ||
                 StandardSolutions.IsStandard(registration.Solution)))
            {
                continue;
            }

            if (selected != null && !ReferenceEquals(selected, registration.Solution))
                throw new InvalidOperationException($"Ambiguous {level} solutions for '{structure.RuntimeType ?? structure.DeclaredType}'.");

            selected = registration.Solution;
        }

        return selected;
    }
}