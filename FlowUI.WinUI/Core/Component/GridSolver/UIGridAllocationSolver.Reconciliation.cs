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
    private static ProgressionResult Reconcile(AxisInput axis, UIGridPrecedenceGraph graph)
    {
        // Full demand is already optimal if feasible.
        var starts = new double[graph.Count];
        var ends = new double[graph.Count];
        if (graph.Forward(axis.Demands, starts, ends) <= 1)
            return new ProgressionResult((double[])axis.Demands.Clone(), UIGridAllocationOutcome.Completed);

        return Progress(graph, new double[graph.Count], axis.Demands, axis.Demands);
    }
}
