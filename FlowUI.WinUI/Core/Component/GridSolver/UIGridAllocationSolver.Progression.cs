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

namespace FlowUI.WinUI.Core.Component.GridSolver;

internal static partial class UIGridAllocationSolver
{
    private sealed record ProgressionResult(double[] Allocations, UIGridAllocationOutcome Outcome);

    // A null ceiling denotes dynamic competitive redistribution.
    private static ProgressionResult Progress(
        UIGridPrecedenceGraph graph, double[] initial, double[] weights, double[]? ceilings)
    {
        int n = graph.Count;
        var a = (double[])initial.Clone();
        var active = new bool[n];
        var rates = new double[n];
        var trial = new double[n];
        var starts = new double[n];
        var ends = new double[n];
        var suffixes = new double[n];
        int remaining = 0;
        for (int i = 0; i < n; i++)
        {
            active[i] = weights[i] > 0 && (ceilings == null || a[i] < ceilings[i]);
            if (active[i]) remaining++;
        }
        if (!(graph.Forward(a, starts, ends) <= 1))
            throw new InvalidOperationException("Progression requires a feasible initial allocation.");

        int Freeze()
        {
            graph.Forward(a, starts, ends);
            graph.Backward(a, suffixes);
            int count = 0;
            for (int i = 0; i < n; i++)
            {
                if (!active[i]) continue;
                // Use relative demand satisfaction, not an absolute dimension
                // tolerance, for ceilings: tiny positive demands still matter.
                bool capped = ceilings != null && a[i] >= ceilings[i];
                bool saturated = starts[i] + suffixes[i] >= 1 - SaturationTolerance;
                if (!capped && !saturated) continue;
                active[i] = false;
                count++;
            }
            remaining -= count;
            return count;
        }

        bool Feasible(double t)
        {
            for (int i = 0; i < n; i++)
            {
                double next = a[i] + t * rates[i];
                if (ceilings != null) next = Math.Min(next, ceilings[i]);
                trial[i] = next;
            }
            return graph.Forward(trial, starts, ends) <= 1;
        }

        while (remaining > 0)
        {
            if (Freeze() > 0) continue;
            double maximum = 0;
            for (int i = 0; i < n; i++)
                if (active[i]) maximum = Math.Max(maximum, weights[i]);
            double upper = 1;
            for (int i = 0; i < n; i++)
            {
                rates[i] = active[i] ? weights[i] / maximum : 0;
                if (rates[i] == 0) continue;
                if (ceilings != null)
                    upper = Math.Min(upper, (ceilings[i] - a[i]) / rates[i]);
            }
            double lower = 0;
            if (Feasible(upper)) lower = upper;
            else
            {
                // Refine to representable precision if needed, within one
                // shared hard budget. No equality search on a capacity plateau.
                for (int iteration = 0; iteration < MaxBisectionIterations; iteration++)
                {
                    double mid = lower + (upper - lower) * 0.5;
                    if (mid == lower || mid == upper) break;
                    if (Feasible(mid)) lower = mid;
                    else upper = mid;
                }
            }
            if (!Feasible(lower))
                throw new InvalidOperationException("Feasible progression bracket was lost.");
            Array.Copy(trial, a, n);
            if (Freeze() == 0)
                return new ProgressionResult(a, UIGridAllocationOutcome.NumericallyLimited);
        }
        return new ProgressionResult(a, UIGridAllocationOutcome.Completed);
    }
}
