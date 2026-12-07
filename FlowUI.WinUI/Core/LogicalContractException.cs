
using System;

namespace FlowUI.WinUI.Core;

public sealed class LogicalContractException
    : InvalidOperationException
{
    public LogicalContractException(string message)
        : base(message)
    { }

    internal static bool IsPresent(Exception exception)
    {
        if (exception is LogicalContractException)
            return true;

        if (exception is AggregateException aggregate)
        {
            foreach (var inner in aggregate.InnerExceptions)
                if (IsPresent(inner))
                    return true;

            return false;
        }

        return exception.InnerException != null &&
            IsPresent(exception.InnerException);
    }
}
