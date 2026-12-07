
using System.Collections.Generic;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Core.Component;
using FlowUI.WinUI.Core.Component.Solution;
using System;
using Microsoft.UI.Xaml.Controls;

namespace FlowUI.WinUI.Components;

public class UICollection1D<T>
    : UICollection<T[]>, IEnumerable<T>
{
    public int Count => Source.Length;

    public T this[int index]
    {
        get { VerifyAccess(); return Source[index]; }
        set => Mutate(() => { Source[index] = value; });
    }

    public UICollection1D() : this(Array.Empty<T>()) { }

    public UICollection1D(
        T[] source,
        SolutionDeclaration? solution = null,
        string? name = null)
        : base(source, solution, name)
    { }

    public new IEnumerator<T> GetEnumerator()
        => ((IEnumerable<T>)Source).GetEnumerator();

    public new UICollection1D<T> Clone() => (UICollection1D<T>)CloneCore();

    public new UICollection1D<T> Native(Action<ContentControl> configure, params string[] properties) { base.Native(configure, properties); return this; }

    internal UICollection1D(T[] source, SolutionDeclaration? solution, string? name, ExpressionParameters? parameters)
        : base(source, solution, name, parameters) { }

    protected override UIElement CreateClone()
        => new UICollection1D<T>(
            (T[])CloneSource(), Solution, null, Parameters);
}
