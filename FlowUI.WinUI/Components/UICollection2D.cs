
using System.Collections.Generic;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Core.Component;
using FlowUI.WinUI.Core.Component.Solution;
using System;
using Microsoft.UI.Xaml.Controls;

namespace FlowUI.WinUI.Components;

public class UICollection2D<T>
    : UICollection<T[,]>, IEnumerable<T>
{
    public int Count => Source.Length;
    public int RowCount => Source.GetLength(0);
    public int ColumnCount => Source.GetLength(1);

    public T this[int row, int column]
    {
        get { VerifyAccess(); return Source[row, column]; }
        set => Mutate(() => { Source[row, column] = value; });
    }

    public UICollection2D() : this(new T[0, 0]) { }

    public UICollection2D(
        T[,] source,
        SolutionDeclaration? solution = null,
        string? name = null)
        : base(source, solution, name)
    { }

    public new IEnumerator<T> GetEnumerator()
    {
        VerifyAccess();

        foreach (T item in Source)
            yield return item;
    }

    public new UICollection2D<T> Clone() => (UICollection2D<T>)CloneCore();

    public new UICollection2D<T> Native(Action<ContentControl> configure, params string[] properties) { base.Native(configure, properties); return this; }

    internal UICollection2D(T[,] source, SolutionDeclaration? solution, string? name, ExpressionParameters? parameters)
        : base(source, solution, name, parameters) { }

    protected override UIElement CreateClone()
        => new UICollection2D<T>(
            (T[,])CloneSource(), Solution, null, Parameters);
}
