using System;

namespace FlowUI.WinUI.Core.Component;

internal readonly struct CompositionResult
{
    internal UIElement? Element { get; }
    internal Exception? Failure { get; }
    internal bool IsTemporaryCollection { get; }
    internal bool IsNullMaterialization { get; }
    internal bool IsSuccessful => Element != null && Failure == null;
    internal bool IsSkipped => Element == null && Failure != null;

    private CompositionResult(UIElement? element, Exception? failure, bool temporary, bool nullMaterialization)
    {
        Element = element;
        Failure = failure;
        IsTemporaryCollection = temporary;
        IsNullMaterialization = nullMaterialization;
    }

    internal static CompositionResult Success(UIElement element, bool temporary = false, bool nullMaterialization = false)
        => new(element ?? throw new ArgumentNullException(nameof(element)), null, temporary, nullMaterialization);

    internal static CompositionResult Failed(Exception failure)
        => new(LogicalErrorPolicy.Resolve("Composition solution failed", failure), failure, false, false);
}
