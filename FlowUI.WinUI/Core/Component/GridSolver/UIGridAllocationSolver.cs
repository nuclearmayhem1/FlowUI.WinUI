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

namespace FlowUI.WinUI.Core.Component.GridSolver;

// Batch I: constants only. The Solve entry point is introduced after the
// complete pipeline exists; no incomplete allocation can escape this subsystem.
internal static partial class UIGridAllocationSolver
{
    private const double SaturationTolerance = 1e-12;
    private const double GrowthTolerance = 1e-15;
    private const double SatisfactionTolerance = 1e-12;
    private const int MaxBisectionIterations = 64;
    private const int MaxCandidateEvaluations = 64;
}
