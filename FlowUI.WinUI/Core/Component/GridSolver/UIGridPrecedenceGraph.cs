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

internal sealed class UIGridPrecedenceGraph
{
    private readonly int[] _order;
    private readonly int[] _rank;
    private readonly int[][] _predecessors;
    private readonly int[][] _successors;
    private readonly (int From, int To)[] _edges;

    internal int Count => _order.Length;

    internal UIGridPrecedenceGraph(int[] order, IEnumerable<(int From, int To)> edges)
    {
        _order = (int[])order.Clone();
        _rank = new int[Count];
        var seen = new bool[Count];
        for (int i = 0; i < Count; i++)
        {
            int member = _order[i];
            if ((uint)member >= (uint)Count || seen[member])
                throw new ArgumentException("Invalid topological order.", nameof(order));
            seen[member] = true;
            _rank[member] = i;
        }

        _edges = edges.Distinct().OrderBy(e => e.From).ThenBy(e => e.To).ToArray();
        var predecessors = Enumerable.Range(0, Count).Select(_ => new List<int>()).ToArray();
        var successors = Enumerable.Range(0, Count).Select(_ => new List<int>()).ToArray();
        foreach (var (from, to) in _edges)
        {
            if ((uint)from >= (uint)Count || (uint)to >= (uint)Count || _rank[from] >= _rank[to])
                throw new ArgumentException("Edge violates topological order.", nameof(edges));
            predecessors[to].Add(from);
            successors[from].Add(to);
        }
        _predecessors = predecessors.Select(list => list.ToArray()).ToArray();
        _successors = successors.Select(list => list.ToArray()).ToArray();
    }

    internal UIGridPrecedenceGraph WithEdges(IEnumerable<(int From, int To)> edges)
        => new(_order, _edges.Concat(edges));

    internal bool Implies(int from, int to)
    {
        if ((uint)from >= (uint)Count || (uint)to >= (uint)Count)
            throw new ArgumentOutOfRangeException();
        if (_rank[from] >= _rank[to]) return false;
        var visited = new bool[Count];
        visited[from] = true;
        for (int i = _rank[from]; i < _rank[to]; i++)
        {
            int member = _order[i];
            if (!visited[member]) continue;
            foreach (int successor in _successors[member]) visited[successor] = true;
        }
        return visited[to];
    }

    // Caller supplies reusable work buffers. The graph never retains them.
    internal double Forward(ReadOnlySpan<double> allocations, Span<double> starts, Span<double> ends)
    {
        if (allocations.Length != Count || starts.Length != Count || ends.Length != Count)
            throw new ArgumentException("Graph buffer length mismatch.");
        double maximum = 0;
        foreach (int i in _order)
        {
            double start = 0;
            foreach (int predecessor in _predecessors[i]) start = Math.Max(start, ends[predecessor]);
            starts[i] = start;
            ends[i] = start + allocations[i];
            maximum = Math.Max(maximum, ends[i]);
        }
        return maximum;
    }

    internal void Backward(ReadOnlySpan<double> allocations, Span<double> suffixes)
    {
        if (allocations.Length != Count || suffixes.Length != Count)
            throw new ArgumentException("Graph buffer length mismatch.");
        for (int position = Count - 1; position >= 0; position--)
        {
            int i = _order[position];
            double suffix = 0;
            foreach (int successor in _successors[i]) suffix = Math.Max(suffix, suffixes[successor]);
            suffixes[i] = allocations[i] + suffix;
        }
    }

    internal bool SatisfiesEdges(ReadOnlySpan<double> starts, ReadOnlySpan<double> ends)
    {
        if (starts.Length != Count || ends.Length != Count)
            throw new ArgumentException("Graph buffer length mismatch.");
        foreach (var (from, to) in _edges)
            if (!(ends[from] <= starts[to])) return false;
        return true;
    }
}
