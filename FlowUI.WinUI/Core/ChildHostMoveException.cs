using System;

namespace FlowUI.WinUI.Core;

public sealed class ChildHostMoveException : Exception
{
    public bool IsRestored { get; }

    public ChildHostMoveException(
        bool isRestored,
        Exception innerException)
        : base(
            isRestored
                ? "Child movement failed. Previous placement restored."
                : "Child movement failed. Previous placement not restored.",
            innerException)
    {
        IsRestored = isRestored;
    }
}