
using System.Collections.Generic;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Core.Component;
using FlowUI.WinUI.Core.Component.Solution;
using System;
using Microsoft.UI.Xaml.Controls;

namespace FlowUI.WinUI.Components;

public class UICollection3D<T>
    : UICollection<T[,,]>, IEnumerable<T>
{
    public int Count => Source.Length;
    public int RowCount => Source.GetLength(0);
    public int ColumnCount => Source.GetLength(1);
    public int DepthCount => Source.GetLength(2);

    public T this[int row, int column, int depth]
    {
        get { VerifyAccess(); return Source[row, column, depth]; }
        set => Mutate(() => { Source[row, column, depth] = value; });
    }

    public UICollection3D() : this(new T[0, 0, 0]) { }

    public UICollection3D(
        T[,,] source,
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

    public new UICollection3D<T> Clone() => (UICollection3D<T>)CloneCore();

    public new UICollection3D<T> Native(Action<ContentControl> configure, params string[] properties) { base.Native(configure, properties); return this; }

    internal UICollection3D(T[,,] source, SolutionDeclaration? solution, string? name, ExpressionParameters? parameters)
        : base(source, solution, name, parameters) { }

    protected override UIElement CreateClone()
        => new UICollection3D<T>(
            (T[,,])CloneSource(), Solution, null, Parameters);
}
