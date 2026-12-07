
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Core.Component;
using FlowUI.WinUI.Core.Component.Solution;
using System;
using Microsoft.UI.Xaml.Controls;

namespace FlowUI.WinUI.Components;

public abstract class UICollection<TSource> : UICollection
    where TSource : class
{
    public new TSource Source
    {
        get => (TSource)base.Source;
        set => base.Source = value;
    }

    protected UICollection(
        TSource source,
        SolutionDeclaration? solution = null,
        string? name = null)
        : base(source, typeof(TSource), solution, name)
    { }

    private protected UICollection(TSource source, SolutionDeclaration? solution, string? name, ExpressionParameters? parameters)
        : base(source, typeof(TSource), solution, name, parameters) { }

    public new UICollection<TSource> Clone() => (UICollection<TSource>)CloneCore();

    public new UICollection<TSource> Native(Action<ContentControl> configure, params string[] properties) { base.Native(configure, properties); return this; }

}
