using System;

namespace FlowUI.WinUI.Core.Component.Solution;

public class SolutionDeclaration
{
    private readonly Func<SolutionContext, UIElement> _execute;
    public string Name { get; }
    public SolutionPattern Pattern { get; }
    public Type ResultType { get; }
    internal bool AcceptsNull { get; private protected init; } = true;

    public SolutionDeclaration(string name, SolutionPattern pattern, Func<SolutionContext, UIElement> execute)
        : this(name, pattern, typeof(UIElement), execute) { }

    internal SolutionDeclaration(string name, SolutionPattern pattern, Type resultType, Func<SolutionContext, UIElement> execute)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(pattern);
        ArgumentNullException.ThrowIfNull(execute);
        Name = name;
        Pattern = pattern;
        ResultType = resultType;
        _execute = execute;
    }

    public bool Matches(SolutionStructure structure)
        => (structure.Source != null || AcceptsNull) && Pattern.Matches(structure);

    internal UIElement Execute(SolutionContext context) => _execute(context);

    public static SolutionDeclaration Create<T>(string name, Func<T, UIElement> execute)
    {
        ArgumentNullException.ThrowIfNull(execute);
        return new SolutionDeclaration(name, SolutionPattern.Exact<T>(), context => execute((T)context.Source!)) { AcceptsNull = false };
    }
}

public class SolutionDeclaration<TResult> : SolutionDeclaration where TResult : UIElement
{
    public SolutionDeclaration(string name, SolutionPattern pattern, Func<SolutionContext, TResult> execute)
        : base(name, pattern, typeof(TResult), execute) { }
}

public sealed class SolutionDeclaration<TSource, TResult> : SolutionDeclaration<TResult> where TResult : UIElement
{
    public SolutionDeclaration(string name, Func<TSource, TResult> execute)
        : this(name, Adapt(execute)) { }

    public SolutionDeclaration(string name, Func<TSource, SolutionContext, TResult> execute)
        : base(name, SolutionPattern.Exact<TSource>(), AdaptContext(execute))
    {
        AcceptsNull = default(TSource) is null;
    }

    private static Func<TSource, SolutionContext, TResult> Adapt(Func<TSource, TResult> execute)
    {
        ArgumentNullException.ThrowIfNull(execute);
        return (source, _) => execute(source);
    }

    private static Func<SolutionContext, TResult> AdaptContext(Func<TSource, SolutionContext, TResult> execute)
    {
        ArgumentNullException.ThrowIfNull(execute);
        return context => execute((TSource)context.Source!, context);
    }
}
