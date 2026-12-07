
using System.Collections.Generic;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Core.Component;
using FlowUI.WinUI.Core.Component.Solution;
using System;
using Microsoft.UI.Xaml.Controls;

namespace FlowUI.WinUI.Components;

public class UICollectionEnumerable<T>
    : UICollection<IEnumerable<T>>, IEnumerable<T>
{
    public UICollectionEnumerable() : this(System.Linq.Enumerable.Empty<T>()) { }

    public UICollectionEnumerable(
        IEnumerable<T> source,
        SolutionDeclaration? solution = null,
        string? name = null)
        : base(source, solution, name)
    { }

    public new IEnumerator<T> GetEnumerator()
        => Source.GetEnumerator();

    public new UICollectionEnumerable<T> Clone() => (UICollectionEnumerable<T>)CloneCore();

    public new UICollectionEnumerable<T> Native(Action<ContentControl> configure, params string[] properties) { base.Native(configure, properties); return this; }

    internal UICollectionEnumerable(IEnumerable<T> source, SolutionDeclaration? solution, string? name, ExpressionParameters? parameters)
        : base(source, solution, name, parameters) { }

    protected override UIElement CreateClone()
        => new UICollectionEnumerable<T>(
            (IEnumerable<T>)CloneSource(), Solution, null, Parameters);
}
