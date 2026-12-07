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
    private readonly record struct Separation(int XFrom, int XTo, int YFrom, int YTo);
    private sealed record Candidate(UIGridPrecedenceGraph XGraph, UIGridPrecedenceGraph YGraph,
        ProgressionResult X, ProgressionResult Y, UIGridAllocatedBounds[] Bounds, double[] Score);
    private sealed record CrossAxisResult(Candidate Candidate, UIGridAllocationOutcome Outcome);

    private static Separation[] DiagonalPairs(IReadOnlyList<UIGridAllocationInput> members)
    {
        var pairs = new List<Separation>();
        for (int i = 0; i < members.Count; i++)
        for (int j = i + 1; j < members.Count; j++)
        {
            var a = members[i].Structure;
            var b = members[j].Structure;
            bool x = a.ColumnEnd <= b.Column || b.ColumnEnd <= a.Column;
            bool y = a.RowEnd <= b.Row || b.RowEnd <= a.Row;
            if (x && y)
                pairs.Add(new Separation(a.Column < b.Column ? i : j, a.Column < b.Column ? j : i,
                    a.Row < b.Row ? i : j, a.Row < b.Row ? j : i));
        }
        return pairs.ToArray();
    }

    private static UIGridAllocatedBounds[] ReconstructCandidate(UIGridPrecedenceGraph xGraph,
        UIGridPrecedenceGraph yGraph, double[] x, double[] y)
    {
        int n = xGraph.Count;
        var left = new double[n]; var right = new double[n];
        var top = new double[n]; var bottom = new double[n];
        if (!(xGraph.Forward(x, left, right) <= 1) || !(yGraph.Forward(y, top, bottom) <= 1))
            throw new InvalidOperationException("Candidate exceeds capacity.");
        var bounds = new UIGridAllocatedBounds[n];
        for (int i = 0; i < n; i++) bounds[i] = new(left[i], top[i], right[i], bottom[i]);
        return bounds;
    }

    private static bool XSeparated(Separation p, UIGridAllocatedBounds[] b)
        => b[p.XFrom].Right <= b[p.XTo].Left;
    private static bool YSeparated(Separation p, UIGridAllocatedBounds[] b)
        => b[p.YFrom].Bottom <= b[p.YTo].Top;

    private static Candidate EvaluateCandidate(AxisInput x, AxisInput y,
        UIGridPrecedenceGraph xGraph, UIGridPrecedenceGraph yGraph)
    {
        var rx = Reconcile(x, xGraph); var ry = Reconcile(y, yGraph);
        var score = new List<double>();
        for (int i = 0; i < xGraph.Count; i++)
        {
            if (x.Demands[i] > 0) score.Add(rx.Allocations[i] / x.Demands[i]);
            if (y.Demands[i] > 0) score.Add(ry.Allocations[i] / y.Demands[i]);
        }
        score.Sort();
        return new(xGraph, yGraph, rx, ry,
            ReconstructCandidate(xGraph, yGraph, rx.Allocations, ry.Allocations), score.ToArray());
    }

    private static int CompareScore(Candidate a, Candidate b)
    {
        for (int i = 0; i < a.Score.Length; i++)
        {
            double difference = a.Score[i] - b.Score[i];
            if (Math.Abs(difference) > SatisfactionTolerance) return Math.Sign(difference);
        }
        return 0;
    }

    private static CrossAxisResult ReconcileCrossAxis(AxisInput x, AxisInput y, Separation[] pairs)
    {
        // Mandatory feasible incumbent. Every diagonal pair is separated on both axes.
        var best = EvaluateCandidate(x, y,
            x.Graph.WithEdges(pairs.Select(p => (p.XFrom, p.XTo))),
            y.Graph.WithEdges(pairs.Select(p => (p.YFrom, p.YTo))));
        int evaluations = 0;
        var outcome = best.X.Outcome | best.Y.Outcome;
        var pending = new List<Candidate>();
        void Evaluate(UIGridPrecedenceGraph gx, UIGridPrecedenceGraph gy)
        {
            var c = EvaluateCandidate(x, y, gx, gy);
            evaluations++;
            outcome |= c.X.Outcome | c.Y.Outcome;
            pending.Add(c);
        }
        Evaluate(x.Graph, y.Graph);
        while (pending.Count > 0)
        {
            int preferred = 0;
            for (int i = 1; i < pending.Count; i++)
                if (CompareScore(pending[i], pending[preferred]) > 0) preferred = i;
            var candidate = pending[preferred];
            pending.RemoveAt(preferred);
            Separation? collision = null;
            foreach (var pair in pairs)
                if (!XSeparated(pair, candidate.Bounds) && !YSeparated(pair, candidate.Bounds))
                { collision = pair; break; }
            if (collision == null)
            {
                if (CompareScore(candidate, best) > 0) best = candidate;
                continue;
            }
            // Full demand is a certified global upper bound. No approximate
            // relaxed score is used to prune a branch.
            if (best.Score.All(v => v == 1)) continue;
            var p = collision.Value;
            if (evaluations < MaxCandidateEvaluations)
                Evaluate(candidate.XGraph.WithEdges(new[] { (p.XFrom, p.XTo) }), candidate.YGraph);
            else outcome |= UIGridAllocationOutcome.SearchBudgetExhausted;
            if (evaluations < MaxCandidateEvaluations)
                Evaluate(candidate.XGraph, candidate.YGraph.WithEdges(new[] { (p.YFrom, p.YTo) }));
            else outcome |= UIGridAllocationOutcome.SearchBudgetExhausted;
        }
        return new(best, outcome);
    }
}
