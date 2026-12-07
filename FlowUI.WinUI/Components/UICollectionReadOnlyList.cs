
using System.Collections.Generic;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Core.Component;
using FlowUI.WinUI.Core.Component.Solution;
using System;
using Microsoft.UI.Xaml.Controls;

namespace FlowUI.WinUI.Components;

public class UICollectionReadOnlyList<T>
    : UICollection<IReadOnlyList<T>>, IEnumerable<T>
{
    public int Count => Source.Count;

    public T this[int index]
    {
        get { VerifyAccess(); return Source[index]; }
    }

    public UICollectionReadOnlyList() : this(Array.Empty<T>()) { }

    public UICollectionReadOnlyList(
        IReadOnlyList<T> source,
        SolutionDeclaration? solution = null,
        string? name = null)
        : base(source, solution, name)
    { }

    public new IEnumerator<T> GetEnumerator()
        => Source.GetEnumerator();

    public new UICollectionReadOnlyList<T> Clone() => (UICollectionReadOnlyList<T>)CloneCore();

    public new UICollectionReadOnlyList<T> Native(Action<ContentControl> configure, params string[] properties) { base.Native(configure, properties); return this; }

    internal UICollectionReadOnlyList(IReadOnlyList<T> source, SolutionDeclaration? solution, string? name, ExpressionParameters? parameters)
        : base(source, solution, name, parameters) { }

    protected override UIElement CreateClone()
        => new UICollectionReadOnlyList<T>(
            (IReadOnlyList<T>)CloneSource(), Solution, null, Parameters);
}
