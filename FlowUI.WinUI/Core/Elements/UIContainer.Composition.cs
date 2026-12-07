using System;
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core.Component;

namespace FlowUI.WinUI.Core;

public partial class UIContainer
{
    internal CompositionResult Compose(Func<CompositionResult> resolve, int? index = null, string? name = null, Type? expectedType = null)
    {
        Children.PrevalidateComposition(index, name);
        var result = resolve();
        if (result.Element is not UIElement element) return result;

        bool committed = false;
        try
        {
            if (result.IsSuccessful && !result.IsNullMaterialization && expectedType != null && !expectedType.IsInstanceOfType(element))
                throw new LogicalContractException("Composition result violates the public representation contract.");

            if (name != null)
                Children.SetNamedElement(name, element, () => committed = true);
            else
                Children.InsertCommitted(index ?? Children.Count, element, () => committed = true);

            return result;
        }
        catch (Exception error)
        {
            if (!committed && result.IsTemporaryCollection && element is UICollection collection)
            {
                try { collection.ReleaseTemporaryPresentation(); }
                catch (Exception cleanup) { throw new AggregateException(error, cleanup); }
            }
            throw;
        }
    }

    internal UIElement? SetNamed(string name, object? source, Type? declaredType = null)
    {
        ArgumentNullException.ThrowIfNull(name);
        return Compose(() => CompositionResolver.Resolve(source, declaredType), name: name).Element;
    }

    internal static T? TypedResult<T>(CompositionResult result) where T : UIElement
        => result.IsSuccessful ? result.Element as T : null;
}
