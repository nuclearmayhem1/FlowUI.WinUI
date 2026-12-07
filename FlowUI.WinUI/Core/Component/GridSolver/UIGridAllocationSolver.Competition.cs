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
    private sealed record AxisInput(double[] Weights, double[] Demands, UIGridPrecedenceGraph Graph);

    private static void ValidateInput(IReadOnlyList<UIGridAllocationInput> members)
    {
        ArgumentNullException.ThrowIfNull(members);
        foreach (var member in members)
        {
            var s = member.Structure;
            if (s.Row < 0 || s.Column < 0 || s.RowSpan <= 0 || s.ColumnSpan <= 0 ||
                (long)s.Row + s.RowSpan > int.MaxValue ||
                (long)s.Column + s.ColumnSpan > int.MaxValue)
                throw new ArgumentException("Invalid structural rectangle.", nameof(members));
            if (!double.IsFinite(member.WeightX) || member.WeightX < 0 ||
                !double.IsFinite(member.WeightY) || member.WeightY < 0)
                throw new ArgumentException("Weights must be finite and non-negative.", nameof(members));
        }
    }

    private static AxisInput BuildAxis(IReadOnlyList<UIGridAllocationInput> members, bool horizontal)
    {
        int n = members.Count;
        var weights = new double[n];
        var demands = new double[n];
        var starts = new int[n];
        var ends = new int[n];
        var events = new SortedDictionary<int, (List<int> Enter, List<int> Leave)>();
        (List<int> Enter, List<int> Leave) Event(int coordinate)
        {
            if (!events.TryGetValue(coordinate, out var entry))
                events.Add(coordinate, entry = (new List<int>(), new List<int>()));
            return entry;
        }

        for (int i = 0; i < n; i++)
        {
            var s = members[i].Structure;
            weights[i] = horizontal ? members[i].WeightX : members[i].WeightY;
            demands[i] = 1;
            starts[i] = horizontal ? s.Column : s.Row;
            ends[i] = horizontal ? s.ColumnEnd : s.RowEnd;
            Event(horizontal ? s.Row : s.Column).Enter.Add(i);
            Event(horizontal ? s.RowEnd : s.ColumnEnd).Leave.Add(i);
        }

        var order = Enumerable.Range(0, n).OrderBy(i => starts[i]).ThenBy(i => i).ToArray();
        var rank = new int[n];
        for (int i = 0; i < n; i++) rank[order[i]] = i;
        var active = new SortedSet<int>(Comparer<int>.Create((a, b) => rank[a].CompareTo(rank[b])));
        var edges = new HashSet<(int From, int To)>();

        // The active set is constant between consecutive structural events.
        // Repeated identical strips have no additional competitive influence.
        foreach (var entry in events.Values)
        {
            foreach (int i in entry.Leave) active.Remove(i);
            foreach (int i in entry.Enter) active.Add(i);
            if (active.Count == 0) continue;

            double maximum = 0;
            int previous = -1;
            foreach (int i in active)
            {
                if (previous >= 0)
                {
                    if (ends[previous] > starts[i])
                        throw new ArgumentException("Structural rectangles overlap.", nameof(members));
                    edges.Add((previous, i));
                }
                maximum = Math.Max(maximum, weights[i]);
                previous = i;
            }
            if (maximum == 0)
                throw new ArgumentException("A nonempty competition group has only zero weights.", nameof(members));

            // Compensated summation of locally normalized weights.
            double total = 0, correction = 0;
            foreach (int i in active)
            {
                double value = weights[i] / maximum - correction;
                double next = total + value;
                correction = (next - total) - value;
                total = next;
            }
            foreach (int i in active)
                demands[i] = Math.Min(demands[i], (weights[i] / maximum) / total);
        }

        return new AxisInput(weights, demands, new UIGridPrecedenceGraph(order, edges));
    }
}
