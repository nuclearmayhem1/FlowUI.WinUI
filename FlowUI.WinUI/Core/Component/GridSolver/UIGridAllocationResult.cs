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

internal readonly record struct UIGridAllocatedBounds(
    double Left, double Top, double Right, double Bottom)
{
    public double Width => Right - Left;
    public double Height => Bottom - Top;
}

[Flags]
internal enum UIGridAllocationOutcome
{
    Completed = 0,
    SearchBudgetExhausted = 1,
    NumericallyLimited = 2
}

internal sealed class UIGridAllocationResult
{
    internal IReadOnlyList<UIGridAllocatedBounds> Bounds { get; }
    internal UIGridAllocationOutcome Outcome { get; }

    internal UIGridAllocationResult(UIGridAllocatedBounds[] bounds, UIGridAllocationOutcome outcome)
    {
        Bounds = Array.AsReadOnly((UIGridAllocatedBounds[])bounds.Clone());
        Outcome = outcome;
    }
}
