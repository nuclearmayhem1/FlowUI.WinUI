using FlowUI.WinUI.Core.Component.GridSolver;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FlowUI.WinUI.Core.Component.GridLayout;

internal readonly record struct GridBoundaryPoint(double X, double Y);
internal readonly record struct GridBoundarySegment(GridBoundaryPoint Start, GridBoundaryPoint End);
internal readonly record struct GridBoundaryMember(
    UIGridMemberStructure Structure,
    UIGridAllocatedBounds Allocation,
    UIGridAllocatedBounds Effective);

internal static class GridBoundaryGeometry
{
    internal static UIGridAllocatedBounds Bounds => new(0, 0, 1, 1);

    private static bool HasArea(UIGridAllocatedBounds r)
        => r.Width > 0 && r.Height > 0;

    internal static UIGridAllocatedBounds[] CellBorders(IReadOnlyList<GridBoundaryMember> members)
        => members.Select(m => m.Effective).Where(HasArea).ToArray();

    internal static GridBoundarySegment[] StructuralGrid(
        IReadOnlyList<GridBoundaryMember> members, bool subdivide)
    {
        var lines = new Dictionary<(bool Horizontal, double Coordinate), List<(double Start, double End)>>();
        void Add(bool horizontal, double coordinate, double start, double end)
        {
            if (end <= start) return;
            var key = (horizontal, coordinate);
            if (!lines.TryGetValue(key, out var intervals))
                lines.Add(key, intervals = new());
            intervals.Add((start, end));
        }

        foreach (var member in members)
        {
            var r = member.Allocation;
            if (!HasArea(r)) continue;
            Add(true, r.Top, r.Left, r.Right);
            Add(true, r.Bottom, r.Left, r.Right);
            Add(false, r.Left, r.Top, r.Bottom);
            Add(false, r.Right, r.Top, r.Bottom);
            if (!subdivide) continue;
            for (int i = 1; i < member.Structure.ColumnSpan; i++)
                Add(false, r.Left + r.Width * ((double)i / member.Structure.ColumnSpan), r.Top, r.Bottom);
            for (int i = 1; i < member.Structure.RowSpan; i++)
                Add(true, r.Top + r.Height * ((double)i / member.Structure.RowSpan), r.Left, r.Right);
        }

        var result = new List<GridBoundarySegment>();
        foreach (var entry in lines.OrderBy(e => e.Key.Horizontal).ThenBy(e => e.Key.Coordinate))
        {
            var (horizontal, coordinate) = entry.Key;
            var intervals = entry.Value.OrderBy(i => i.Start).ThenBy(i => i.End).ToArray();
            var (start, end) = intervals[0];
            void Emit() => result.Add(horizontal
                ? new(new(start, coordinate), new(end, coordinate))
                : new(new(coordinate, start), new(coordinate, end)));
            for (int i = 1; i < intervals.Length; i++)
            {
                var next = intervals[i];
                if (next.Start <= end) end = Math.Max(end, next.End);
                else { Emit(); (start, end) = next; }
            }
            Emit();
        }
        return result.ToArray();
    }

    internal static GridBoundaryPoint[][] Perimeter(IReadOnlyList<GridBoundaryMember> members)
    {
        var occupied = CellBorders(members);
        if (occupied.Length == 0) return Array.Empty<GridBoundaryPoint[]>();
        var xs = occupied.SelectMany(r => new[] { r.Left, r.Right }).Distinct().OrderBy(x => x).ToArray();
        var ys = occupied.SelectMany(r => new[] { r.Top, r.Bottom }).Distinct().OrderBy(y => y).ToArray();
        int width = xs.Length - 1, height = ys.Length - 1;
        var cells = new bool[width, height];
        foreach (var r in occupied)
            for (int x = Array.BinarySearch(xs, r.Left); x < Array.BinarySearch(xs, r.Right); x++)
                for (int y = Array.BinarySearch(ys, r.Top); y < Array.BinarySearch(ys, r.Bottom); y++)
                    cells[x, y] = true;

        // Bridge along original occupied strips only; do not recursively bridge synthetic regions.
        var filled = (bool[,])cells.Clone();
        for (int y = 0; y < height; y++)
        {
            int first = 0, last = width - 1;
            while (first < width && !cells[first, y]) first++;
            while (last > first && !cells[last, y]) last--;
            for (int x = first; x <= last; x++) filled[x, y] = true;
        }
        for (int x = 0; x < width; x++)
        {
            int first = 0, last = height - 1;
            while (first < height && !cells[x, first]) first++;
            while (last > first && !cells[x, last]) last--;
            for (int y = first; y <= last; y++) filled[x, y] = true;
        }

        // Flood exterior empty cells. Enclosed holes are not perimeter boundaries.
        var exterior = new bool[width, height];
        var queue = new Queue<(int X, int Y)>();
        void Visit(int x, int y)
        {
            if (x < 0 || y < 0 || x >= width || y >= height || filled[x, y] || exterior[x, y]) return;
            exterior[x, y] = true;
            queue.Enqueue((x, y));
        }
        for (int x = 0; x < width; x++) { Visit(x, 0); Visit(x, height - 1); }
        for (int y = 0; y < height; y++) { Visit(0, y); Visit(width - 1, y); }
        while (queue.Count > 0)
        {
            var (x, y) = queue.Dequeue();
            Visit(x - 1, y); Visit(x + 1, y); Visit(x, y - 1); Visit(x, y + 1);
        }
        bool Outside(int x, int y) => x < 0 || y < 0 || x >= width || y >= height || exterior[x, y];
        var edges = new Dictionary<Vertex, List<Vertex>>();
        void Edge(Vertex a, Vertex b)
        {
            if (!edges.TryGetValue(a, out var targets)) edges.Add(a, targets = new());
            targets.Add(b);
        }
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            if (exterior[x, y]) continue;
            if (Outside(x, y - 1)) Edge(new(x, y), new(x + 1, y));
            if (Outside(x + 1, y)) Edge(new(x + 1, y), new(x + 1, y + 1));
            if (Outside(x, y + 1)) Edge(new(x + 1, y + 1), new(x, y + 1));
            if (Outside(x - 1, y)) Edge(new(x, y + 1), new(x, y));
        }
        var contours = new List<GridBoundaryPoint[]>();
        while (edges.Count > 0)
        {
            var start = edges.First().Key;
            var previous = start;
            var current = edges[start][0];
            var vertices = new List<Vertex> { start };
            RemoveEdge(previous, current);
            while (current != start)
            {
                vertices.Add(current);
                int incoming = Direction(previous, current);
                var next = edges[current].OrderBy(v => TurnPriority(incoming, Direction(current, v))).First();
                RemoveEdge(current, next);
                previous = current;
                current = next;
            }
            var corners = new List<GridBoundaryPoint>();
            for (int i = 0; i < vertices.Count; i++)
            {
                var a = vertices[(i + vertices.Count - 1) % vertices.Count];
                var b = vertices[i];
                var c = vertices[(i + 1) % vertices.Count];
                if ((a.X == b.X && b.X == c.X) || (a.Y == b.Y && b.Y == c.Y)) continue;
                corners.Add(new(xs[b.X], ys[b.Y]));
            }
            if (corners.Count >= 4) contours.Add(corners.ToArray());
        }
        return contours.ToArray();

        void RemoveEdge(Vertex a, Vertex b)
        {
            var targets = edges[a];
            targets.Remove(b);
            if (targets.Count == 0) edges.Remove(a);
        }
    }

    private readonly record struct Vertex(int X, int Y);
    private static int Direction(Vertex a, Vertex b)
        => b.X > a.X ? 0 : b.Y > a.Y ? 1 : b.X < a.X ? 2 : 3;
    private static int TurnPriority(int incoming, int outgoing)
        => ((outgoing - incoming + 4) % 4) switch { 1 => 0, 0 => 1, 3 => 2, _ => 3 };
}
