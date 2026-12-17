
using System;
using System.Collections;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Core.Component.Collection;
using FlowUI.WinUI.Core.Component;
using FlowUI.WinUI.Core.Component.Solution;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using FlowElement = FlowUI.WinUI.Core.UIElement;
using UIElementCollection = FlowUI.WinUI.Core.UIElementCollection;

namespace FlowUI.WinUI.Components;

public class UICollection
    : Component<UICollection, ContentControl>, IEnumerable
{
    private object _source;
    private readonly Type _sourceType;
    public ExpressionParameters Parameters { get; }


    private FlowElement? _presentation;
    private CollectionSolutionResult? _result;

    private ComponentContext<ContentControl>? _context;

    private bool _mutating;


    public object Source
    {
        get
        {
            VerifyAccess();

            return _source;
        }
        set => ExecuteMutation(() =>
        {
            CollectionSource.Validate(value, _sourceType);

            _source = value;

            ResolveCore();
        });
    }



    public SolutionDeclaration? Solution
    {
        get
        {
            VerifyAccess();

            return ExplicitSolution;
        }
        set
        {
            VerifyMutation();

            ExplicitSolution = value;
        }
    }


    public UICollection() : this(Array.Empty<object>()) { }

    public UICollection(
        object source,
        SolutionDeclaration? solution = null,
        string? name = null)
        : this(source, typeof(object), solution, name)
    { }

    internal UICollection(object source, SolutionDeclaration? solution, string? name, ExpressionParameters? parameters)
        : this(source, typeof(object), solution, name, parameters) { }

    protected UICollection(
        object source,
        Type sourceType,
        SolutionDeclaration? solution,
        string? name) : this(source, sourceType, solution, name, null) { }

    private protected UICollection(object source, Type sourceType, SolutionDeclaration? solution, string? name, ExpressionParameters? parameters)
        : base(name)
    {
        CollectionSource.Validate(source, sourceType);

        Parameters = parameters ?? ExpressionParameters.Empty;
        _source = source;
        _sourceType = sourceType;
        ExplicitSolution = solution;

        Resolve();
    }


    protected void VerifyMutation()
    {
        VerifyAccess();

        ConditionalEvaluator.VerifyNotEvaluating();
        Stylesheet.VerifyNotApplying();
        UIElementCollection.VerifyNotApplyingReconciliation();

        if (_mutating)
            throw new LogicalContractException(
                "The collection is already being mutated.");
    }

    private void ExecuteMutation(Action operation)
    {
        VerifyMutation();

        _mutating = true;

        try
        {
            operation();
        }
        finally
        {
            _mutating = false;
        }
    }

    public void Resolve() => ExecuteMutation(ResolveCore);


    private void ResolveCore()
    {
        ReleasePresentation();

        try
        {
            var result = SolutionPipeline.SolveCollection(
                _source,
                _sourceType,
                ExplicitSolution, parameters: Parameters);

            AcceptPresentation(result);
        }
        catch (Exception error) when (
            !LogicalContractException.IsPresent(error) &&
            error is not AggregateException &&
            _result == null &&
            _presentation == null)
        {
            var presentation = LogicalErrorPolicy.Resolve(
                "Collection solution failed",
                error);

            if (presentation != null)
            {
                AcquireSubroot(presentation);

                _presentation = presentation;
            }
        }

        MountPresentation();
    }


    protected void Mutate(Action mutation)
    {
        ArgumentNullException.ThrowIfNull(mutation);

        ExecuteMutation(() =>
        {
            mutation();

            ResolveCore();
        });
    }

    protected bool Mutate(Func<bool> mutation)
    {
        ArgumentNullException.ThrowIfNull(mutation);

        bool changed = false;

        ExecuteMutation(() =>
        {
            changed = mutation();

            if (changed)
                ResolveCore();
        });

        return changed;
    }



    private void AcceptPresentation(
        CollectionSolutionResult result)
    {
        _result = result;

        try
        {
            AcquireSubroot(result.Presentation);

            _presentation = result.Presentation;

            result.Commit();
        }
        catch (Exception error)
        {
            try
            {
                ReleasePresentation();
            }
            catch (Exception cleanupError)
            {
                throw new AggregateException(
                    error, cleanupError).Flatten();
            }

            throw;
        }
    }



    internal void ReleaseTemporaryPresentation() => ExecuteMutation(ReleasePresentation);

    private void ReleasePresentation()
    {
        if (_presentation != null)
        {
            UnmountPresentation();

            ReleaseSubroot(_presentation);

            _presentation = null;
        }

        if (_result != null)
        {
            _result.Release();

            _result = null;
        }
    }


    private void MountPresentation()
    {
        if (_context == null ||
            _presentation == null)
            return;

        var native = _context.MountSubroot(_presentation);

        try
        {
            _context.Native.Content = native;
        }
        catch
        {
            _context.UnmountSubroot(_presentation);
            throw;
        }
    }


    private void UnmountPresentation()
    {
        if (_context == null ||
            _presentation == null)
            return;

        var context = _context;
        var presentation = _presentation;

        try
        {
            context.Native.Content = null;
        }
        finally
        {
            context.UnmountSubroot(presentation);
        }
    }


    protected override ContentControl Create()
        => ComponentPipeline.CreateNative<ContentControl>(native =>
        {
            native.Padding = new Thickness(0);
            native.BorderThickness = new Thickness(0);
            native.HorizontalContentAlignment = HorizontalAlignment.Stretch;
            native.VerticalContentAlignment = VerticalAlignment.Stretch;
        });

    protected override void Configure(
        ComponentContext<ContentControl> context)
    {
        _context = context;

        context.OnCleanup(() =>
        {
            if (ReferenceEquals(_context, context))
                _context = null;

            context.Native.Content = null;
        });

        MountPresentation();
    }

    public IEnumerator GetEnumerator()
    {
        VerifyAccess();

        return ((IEnumerable)_source).GetEnumerator();
    }

    protected object CloneSource()
    {
        VerifyAccess();

        return CollectionSourceCloner.Clone(
            _source, _sourceType);
    }

    public UICollection Clone() => (UICollection)CloneCore();

    protected override FlowElement CreateClone()
        => new UICollection(
            CloneSource(), Solution, null, Parameters);
}
