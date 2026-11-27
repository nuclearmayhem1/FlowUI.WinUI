using System;
using System.Collections.Generic;

namespace FlowUI.WinUI.Core;

public static class ConditionalExtensions
{
    public static T When<T>(this T element, Func<bool> predicate)
        where T : UIElement
    {
        ArgumentNullException.ThrowIfNull(predicate);

        var previous = element.Predicate;

        element.Predicate = previous is null
            ? predicate
            : () => previous() && predicate();

        return element;
    }

    private static T AddConstraint<T>(T container, Func<IReadOnlyList<UIElement>, int, int, bool> constraint) where T : UIContainer
    {
        var previous = container.Constraint;

        container.Constraint = previous is null
            ? constraint
            : (children, eligible, total) =>
                previous(children, eligible, total)
                && constraint(children, eligible, total);

        return container;
    }

    // Arbitrary constraint
    public static T Require<T>(this T container, Func<bool> constraint)
        where T : UIContainer
    {
        ArgumentNullException.ThrowIfNull(constraint);

        return AddConstraint(container,
            (children, eligible, total) => constraint());
    }

    // Count-based constraint
    public static T Require<T>(
        this T container, Func<int, int, bool> constraint)
            where T : UIContainer
    {
        ArgumentNullException.ThrowIfNull(constraint);

        return AddConstraint(container,
            (children, eligible, total) => constraint(eligible, total));
    }

    // Child-based constraint
    public static T Require<T>(
        this T container, Func<IReadOnlyList<UIElement>, bool> constraint)
            where T : UIContainer
    {
        ArgumentNullException.ThrowIfNull(constraint);

        return AddConstraint(container,
            (children, eligible, total) => constraint(children));
    }

    // Predefined constraints
    public static T RequireAny<T>(this T container)
        where T : UIContainer
            => container.Require((eligible, total) => eligible > 0);

    public static T RequireAll<T>(this T container)
        where T : UIContainer
            => container.Require((eligible, total) => eligible == total);

    public static T RequireNone<T>(this T container)
        where T : UIContainer
            => container.Require((eligible, total) => eligible == 0);

    public static T RequireExactly<T>(this T container, int count)
        where T : UIContainer
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        return container.Require((eligible, total) => eligible == count);
    }

    public static T RequireAtLeast<T>(this T container, int count)
        where T : UIContainer
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        return container.Require((eligible, total) => eligible >= count);
    }

    public static T RequireAtMost<T>(this T container, int count)
        where T : UIContainer
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        return container.Require((eligible, total) => eligible <= count);
    }
}