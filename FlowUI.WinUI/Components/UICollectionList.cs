
using System.Collections.Generic;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Core.Component;
using FlowUI.WinUI.Core.Component.Solution;
using System;
using Microsoft.UI.Xaml.Controls;

namespace FlowUI.WinUI.Components;

public class UICollectionList<T>
    : UICollection<IList<T>>, IEnumerable<T>
{
    public int Count => Source.Count;
    public bool IsReadOnly => Source.IsReadOnly;

    public T this[int index]
    {
        get { VerifyAccess(); return Source[index]; }
        set => Mutate(() => { Source[index] = value; });
    }

    public UICollectionList() : this(new List<T>()) { }

    public UICollectionList(
        IList<T> source,
        SolutionDeclaration? solution = null,
        string? name = null)
        : base(source, solution, name)
    { }

    public void Add(T item) => Mutate(() => Source.Add(item));

    public void Insert(int index, T item) => Mutate(() => Source.Insert(index, item));

    public bool Remove(T item) => Mutate(() => Source.Remove(item));

    public void RemoveAt(int index) => Mutate(() => Source.RemoveAt(index));

    public void Clear() => Mutate(() => Source.Clear());

    public bool Contains(T item) => Source.Contains(item);

    public int IndexOf(T item) => Source.IndexOf(item);

    public new IEnumerator<T> GetEnumerator()
        => Source.GetEnumerator();

    public new UICollectionList<T> Clone() => (UICollectionList<T>)CloneCore();

    public new UICollectionList<T> Native(Action<ContentControl> configure, params string[] properties) { base.Native(configure, properties); return this; }

    internal UICollectionList(IList<T> source, SolutionDeclaration? solution, string? name, ExpressionParameters? parameters)
        : base(source, solution, name, parameters) { }

    protected override UIElement CreateClone()
        => new UICollectionList<T>(
            (IList<T>)CloneSource(), Solution, null, Parameters);
}
