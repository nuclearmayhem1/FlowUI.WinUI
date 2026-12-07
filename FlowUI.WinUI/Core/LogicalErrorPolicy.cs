using FlowUI.WinUI.Components;
using System;

namespace FlowUI.WinUI.Core;

public static class LogicalErrorPolicy
{
    public static LogicalErrorMode ErrorMode { get; set; }
        = LogicalErrorMode.Show;

    public static UIElement? Resolve(
        string title,
        Exception exception,
        string? name = null)
    {
        ArgumentNullException.ThrowIfNull(exception);

        return ErrorMode switch
        {
            LogicalErrorMode.Show =>
                new UIError(title, exception.Message, name),

            LogicalErrorMode.Closable =>
                new UIError(title, exception.Message, name)
                {
                    IsClosable = true
                },

            LogicalErrorMode.Hide =>
                new UIElement(name)
                {
                    Predicate = () => false
                },

            LogicalErrorMode.Skip => null,

            _ => throw new ArgumentOutOfRangeException(nameof(ErrorMode))
        };
    }
}