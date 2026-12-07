using Microsoft.UI.Xaml;

namespace FlowUI.WinUI.Core;

public interface IChildHost
{
    void Insert(int index, FrameworkElement child);
    void Remove(FrameworkElement child);

    void Insert(int index, UIElement element, FrameworkElement child)
        => Insert(index, child);

    void Remove(UIElement element, FrameworkElement child)
        => Remove(child);

    void Move(
        int previousIndex,
        int targetIndex,
        UIElement element,
        FrameworkElement child)
    {
        try
        {
            Remove(element, child);
        }
        catch (System.Exception ex)
        {
            throw new ChildHostMoveException(false, ex);
        }

        try
        {
            Insert(targetIndex, element, child);
        }
        catch (System.Exception moveError)
        {
            try
            {
                Insert(previousIndex, element, child);
            }
            catch (System.Exception restoreError)
            {
                throw new ChildHostMoveException(
                    false,
                    new System.AggregateException(
                        moveError, restoreError).Flatten());
            }

            throw new ChildHostMoveException(true, moveError);
        }
    }
}