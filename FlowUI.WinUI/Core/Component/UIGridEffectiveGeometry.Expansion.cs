
using FlowUI.WinUI.Core.Component.GridSolver;
using System;
using System.Collections.Generic;

namespace FlowUI.WinUI.Core.Component;

internal static partial class UIGridEffectiveGeometry
{
    private sealed class ExpansionEdge
    {
        internal double Position;
        internal readonly double Limit;
        internal readonly bool Positive;
        internal bool Active;

        internal ExpansionEdge(
            double position,
            double limit,
            bool positive)
        {
            Position = position;
            Limit = limit;
            Positive = positive;

            Active = positive
                ? limit > position
                : limit < position;
        }

        internal double Remaining
            => Positive
                ? Limit - Position
                : Position - Limit;

        internal void Advance(double distance)
        {
            if (!Active)
                return;

            if (distance >= Remaining)
            {
                Position = Limit;
                Active = false;
                return;
            }

            Position = Positive
                ? Math.Min(Limit, Position + distance)
                : Math.Max(Limit, Position - distance);
        }
    }

    private readonly record struct ExpansionCollision(
        ExpansionEdge Positive,
        ExpansionEdge Negative);

    private static void ExpandAxis(
        IReadOnlyList<UIElement> members,
        IReadOnlyList<UIGridMemberPreferences> preferences,
        UIGridAllocatedBounds[] effective,
        IReadOnlyList<UIGridRelinquishedRegion> regions,
        bool horizontal)
    {
        int count = members.Count;

        var negative = new ExpansionEdge[count];
        var positive = new ExpansionEdge[count];

        var edges = new List<ExpansionEdge>();

        for (int i = 0; i < count; i++)
        {
            var bounds = effective[i];

            var start = AxisStart(bounds, horizontal);
            var end = AxisEnd(bounds, horizontal);

            var greedy = HasArea(bounds) &&
                (horizontal
                    ? preferences[i].GreedyX
                    : preferences[i].GreedyY);

            negative[i] = new(
                start,
                greedy
                    ? FindExpansionLimit(
                        members[i],
                        bounds,
                        regions,
                        horizontal,
                        positive: false)
                    : start,
                positive: false);

            positive[i] = new(
                end,
                greedy
                    ? FindExpansionLimit(
                        members[i],
                        bounds,
                        regions,
                        horizontal,
                        positive: true)
                    : end,
                positive: true);

            edges.Add(negative[i]);
            edges.Add(positive[i]);
        }

        var collisions = new List<ExpansionCollision>();

        for (int i = 0; i < count; i++)
        {
            if (!HasArea(effective[i]))
                continue;

            for (int j = i + 1; j < count; j++)
            {
                if (!HasArea(effective[j]))
                    continue;

                if (!IntervalsOverlap(
                        CrossStart(effective[i], horizontal),
                        CrossEnd(effective[i], horizontal),
                        CrossStart(effective[j], horizontal),
                        CrossEnd(effective[j], horizontal)))
                    continue;

                if (positive[i].Position <= negative[j].Position)
                {
                    collisions.Add(
                        new(positive[i], negative[j]));
                }
                else if (
                    positive[j].Position <= negative[i].Position)
                {
                    collisions.Add(
                        new(positive[j], negative[i]));
                }
                else
                {
                    throw new InvalidOperationException(
                        "Initial effective rectangles overlap.");
                }
            }
        }

        ProgressExpansion(edges, collisions);

        for (int i = 0; i < count; i++)
        {
            effective[i] = WithAxis(
                effective[i],
                horizontal,
                negative[i].Position,
                positive[i].Position);
        }
    }

    private static double CollisionTime(
        ExpansionCollision collision)
    {
        int speed =
            (collision.Positive.Active ? 1 : 0) +
            (collision.Negative.Active ? 1 : 0);

        if (speed == 0)
            return double.PositiveInfinity;

        var gap =
            collision.Negative.Position -
            collision.Positive.Position;

        return Math.Max(0, gap) / speed;
    }

    private static bool IsExpansionValid(
        IReadOnlyList<ExpansionEdge> edges,
        IReadOnlyList<ExpansionCollision> collisions)
    {
        foreach (var edge in edges)
        {
            if (!double.IsFinite(edge.Position) ||
                edge.Position < 0 ||
                edge.Position > 1)
                return false;

            if (edge.Positive
                    ? edge.Position > edge.Limit
                    : edge.Position < edge.Limit)
                return false;
        }

        foreach (var collision in collisions)
        {
            if (collision.Positive.Position >
                collision.Negative.Position)
                return false;
        }

        return true;
    }

    private static void ProgressExpansion(
        IReadOnlyList<ExpansionEdge> edges,
        IReadOnlyList<ExpansionCollision> collisions)
    {
        var previousPositions = new double[edges.Count];
        var previousActive = new bool[edges.Count];

        var collisionTimes = new double[collisions.Count];

        for (int iteration = 0;
             iteration < edges.Count;
             iteration++)
        {
            var distance = double.PositiveInfinity;
            int activeBefore = 0;

            foreach (var edge in edges)
            {
                if (!edge.Active)
                    continue;

                activeBefore++;
                distance = Math.Min(distance, edge.Remaining);
            }

            if (activeBefore == 0)
                return;

            for (int i = 0; i < collisions.Count; i++)
            {
                collisionTimes[i] = CollisionTime(collisions[i]);
                distance = Math.Min(distance, collisionTimes[i]);
            }

            for (int i = 0; i < edges.Count; i++)
            {
                previousPositions[i] = edges[i].Position;
                previousActive[i] = edges[i].Active;
            }

            foreach (var edge in edges)
                edge.Advance(distance);

            for (int i = 0; i < collisions.Count; i++)
            {
                if (collisionTimes[i] != distance)
                    continue;

                var collision = collisions[i];

                collision.Positive.Active = false;
                collision.Negative.Active = false;
            }

            if (!IsExpansionValid(edges, collisions))
            {
                RestoreExpansion(
                    edges,
                    previousPositions,
                    previousActive);

                return;
            }

            int activeAfter = 0;

            foreach (var edge in edges)
            {
                if (edge.Active)
                    activeAfter++;
            }

            if (activeAfter >= activeBefore)
            {
                RestoreExpansion(
                    edges,
                    previousPositions,
                    previousActive);

                return;
            }
        }
    }

    private static void RestoreExpansion(
        IReadOnlyList<ExpansionEdge> edges,
        IReadOnlyList<double> positions,
        IReadOnlyList<bool> active)
    {
        for (int i = 0; i < edges.Count; i++)
        {
            edges[i].Position = positions[i];
            edges[i].Active = active[i];
        }
    }
}
