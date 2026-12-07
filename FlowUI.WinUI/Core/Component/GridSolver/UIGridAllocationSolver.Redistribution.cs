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

namespace FlowUI.WinUI.Core.Component.GridSolver;

internal static partial class UIGridAllocationSolver
{
    private static Candidate Redistribute(AxisInput x, AxisInput y, Candidate candidate, Separation[] pairs)
    {
        var xGraph = candidate.XGraph;
        var yGraph = candidate.YGraph;
        var xEdges = new List<(int From, int To)>();
        var yEdges = new List<(int From, int To)>();
        foreach (var p in pairs)
        {
            if (xGraph.Implies(p.XFrom, p.XTo) || yGraph.Implies(p.YFrom, p.YTo)) continue;
            if (XSeparated(p, candidate.Bounds)) xEdges.Add((p.XFrom, p.XTo));
            else if (YSeparated(p, candidate.Bounds)) yEdges.Add((p.YFrom, p.YTo));
            else throw new InvalidOperationException("Candidate lacks diagonal separation.");
        }
        xGraph = xGraph.WithEdges(xEdges);
        yGraph = yGraph.WithEdges(yEdges);
        var rx = Progress(xGraph, candidate.X.Allocations, x.Weights, null);
        var ry = Progress(yGraph, candidate.Y.Allocations, y.Weights, null);
        return new(xGraph, yGraph, rx, ry,
            ReconstructCandidate(xGraph, yGraph, rx.Allocations, ry.Allocations), candidate.Score);
    }
}
