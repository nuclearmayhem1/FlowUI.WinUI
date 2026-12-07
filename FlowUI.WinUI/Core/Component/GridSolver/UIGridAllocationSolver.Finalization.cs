// ============================================================================
// WARNING - ISOLATED NUMERICAL SOLVER SUBSYSTEM
// ============================================================================
// This file belongs to the UIFlexGrid numerical allocation solver.
// This is an explicitly isolated black-box subsystem governed by interconnected
// mathematical contracts for weighted allocation, geometric feasibility,
// reconciliation, redistribution, convergence and numerical stability.
// DO NOT modify algorithms, tolerances, constraints or intermediate states
// without reviewing their consequences for the complete solver.
// DO NOT introduce native rendering, reactive state, logical ownership,
// conditional eligibility or effective geometry dependencies.
// Consumers must use only the designated input, entry point and result contracts.
// Changes require dedicated numerical and geometric verification.
// ============================================================================

using System;
using System.Collections.Generic;
using System.Linq;

namespace FlowUI.WinUI.Core.Component.GridSolver;

internal static partial class UIGridAllocationSolver
{
    internal static UIGridAllocationResult Solve(IReadOnlyList<UIGridAllocationInput> members)
    {
        ArgumentNullException.ThrowIfNull(members);
        var snapshot = members.ToArray();
        ValidateInput(snapshot);
        var x = BuildAxis(snapshot, true);
        var y = BuildAxis(snapshot, false);
        var pairs = DiagonalPairs(snapshot);
        var reconciled = ReconcileCrossAxis(x, y, pairs);
        ValidateFinal(snapshot, reconciled.Candidate, pairs);
        var final = Redistribute(x, y, reconciled.Candidate, pairs);
        ValidateFinal(snapshot, final, pairs);
        return new(final.Bounds, reconciled.Outcome | final.X.Outcome | final.Y.Outcome);
    }

    private static void ValidateFinal(UIGridAllocationInput[] members, Candidate candidate, Separation[] pairs)
    {
        var b = candidate.Bounds;
        if (b.Length != members.Length) throw new InvalidOperationException("Allocation count mismatch.");
        foreach (var r in b)
            if (!double.IsFinite(r.Left) || !double.IsFinite(r.Top) ||
                !double.IsFinite(r.Right) || !double.IsFinite(r.Bottom) ||
                r.Left < 0 || r.Top < 0 || r.Right > 1 || r.Bottom > 1 ||
                r.Right < r.Left || r.Bottom < r.Top)
                throw new InvalidOperationException("Invalid allocated rectangle.");
        if (!candidate.XGraph.SatisfiesEdges(b.Select(r => r.Left).ToArray(), b.Select(r => r.Right).ToArray()) ||
            !candidate.YGraph.SatisfiesEdges(b.Select(r => r.Top).ToArray(), b.Select(r => r.Bottom).ToArray()))
            throw new InvalidOperationException("Precedence violation.");
        foreach (var pair in pairs)
            if (!XSeparated(pair, b) && !YSeparated(pair, b))
                throw new InvalidOperationException("Diagonal separation violation.");
        for (int i = 0; i < b.Length; i++)
        for (int j = i + 1; j < b.Length; j++)
        {
            var a = b[i]; var c = b[j];
            if (Math.Max(a.Left, c.Left) < Math.Min(a.Right, c.Right) &&
                Math.Max(a.Top, c.Top) < Math.Min(a.Bottom, c.Bottom))
                throw new InvalidOperationException("Allocated rectangles overlap.");
        }
    }
}
