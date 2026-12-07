
namespace FlowUI.WinUI.Core.Component;

internal readonly record struct UIGridMemberPreferences(
    double WeightX,
    double WeightY,
    double ExtentX,
    double ExtentY,
    double OffsetX,
    double OffsetY,
    bool GreedyX,
    bool GreedyY);
