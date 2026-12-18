# Solutions and expressions

A solution turns one source into a logical element. A field implementation builds a presentation for a value owned by an existing field. Choose the latter if the central problem is committing edits. Choose a solution if the central problem is deciding *what belongs here*.

## Declare a representation

The [reading example](../UserContext.md) uses `SolutionDeclaration<Reading, UIText>`. It matches the exact source type. To accept several implementations of an interface, use a pattern and the context form. This complete example uses a local explicit expression so consumers can opt in.

```csharp
using FlowUI.WinUI.Core.Component;
using FlowUI.WinUI.Core.Component.Solution;
using FlowUI.WinUI.Components;

public interface ICaptioned { string Caption { get; } }

public static class Captions
{
    public static readonly SolutionDeclaration<UIText> Display =
        new("Catalog.Caption", SolutionPattern.Singular<ICaptioned>(),
            ctx => new UIText(((ICaptioned)ctx.Source!).Caption));

    public static UIStack Show(ICaptioned item)
    {
        System.ArgumentNullException.ThrowIfNull(item);
        var stack = new UIStack();
        stack.Add(SolutionExtensions.SetExplicit(item,
            (SolutionDeclaration)Display, deferred: true));
        return stack;
    }
}
```

The expression carries a declaration to the composition boundary. Passing an existing logical element to SetExplicit selects a different overload. It associates a declaration with the element, and ClearExplicit removes that association. Do not give a prebuilt UIElement a solution that substitutes a different object.

## How a choice is made

1. The public overload supplies declared type information where available. CompositionResolver recognizes lifted inputs, explicit expressions, existing elements, nulls and collections. These special paths can bypass ordinary lookup.
2. The normalizer describes a source by DeclaredType, RuntimeType, MemberType, Shape, Rank, Dimensions and Members. Each SolutionMember carries a value, declared/runtime type and coordinates. A custom collection solution can call `context.ResolveMember(member)` for nested work. Respect a null result, read-only status and the supplied edit capability.
3. For ordinary resolution, an explicit choice wins, followed by concrete defaults, general rules and the null fallback. An incompatible explicit declaration fails. Different matching candidates at the same priority can be ambiguous. Treat overlapping general predicates as a design issue.
4. Execution validates compatibility, result type and identity. Avoid resolving the same object recursively or returning the same cached child for several parents. Construct fresh presentation objects.

## Registration

| Goal | Call |
|---|---|
| Look up by unique name | Register, then Get |
| Choose automatically for one concrete type | SetDefault with Exact or the typed declaration's Pattern |
| Match a category | SetGeneral with a general pattern |
| Stop selecting a registration | RemoveDefault or RemoveGeneral with the returned token |
| Remove a named entry | Unregister by name, which also removes automatic registrations referencing that declaration |

Apply application-wide defaults once at startup. Replacing a pattern registration uses pattern identity. Removing a replacement does not restore its predecessor. Built-in general solutions can interact with broad overrides. A concrete primitive default must preserve the public result promised by typed Add. For a custom bool badge returning another type, use an explicit declaration with a compatible expression overload or wrap the value in a domain type.

## Lifted parameters

Import `FlowUI.WinUI.Core.Component`. `value.Lift()` and the C# 14 extension property `value.L` start an expression. `ExpressionExtensions.L(value)` is a static spelling. Add `GreaterThan`, `GreaterThanOrEqual`, `LessThan`, `LessThanOrEqual`, `EqualTo` or `NotEqualTo`. Comparison operators build expression data. Use ordinary values for actual boolean tests. Supply operands convertible to the subject type. Keep a decimal literal decimal throughout.

```csharp
var samples = new UIStack();
var level = (5).Lift().GreaterThanOrEqual(0).LessThanOrEqual(10);
samples.Add(level.Alt());
samples.Add("editable".Lift().Alt().AltCommit());
```

Alt (unary ~ on an expression) requests the alternate representation. AltCommit (unary ! on the expression) requests a different commitment strategy where supported. The interpreter decides which parameters apply. A bound alone does not guarantee an editor.

[Editor selection](fields.md) · [Collection shapes](collections.md)

## A custom collection solution

When order and presentation matter more than a default stack, resolve each member in the current pipeline. This example uses a local pattern matching exactly a vector of strings. It returns a wrapping run and keeps the collection wrapper as the stable public object.

```csharp
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core.Component.Solution;

public static class Keywords
{
    public static readonly SolutionDeclaration<UIWrap> AsChips =
        new("Catalog.Keywords", SolutionPattern.Exact<string[]>(), context =>
        {
            var run = new UIWrap(UIOrientation.Horizontal);
            foreach (var member in context.Structure.Members)
            {
                var entry = context.ResolveMember(member);
                if (entry != null) run.Add(entry);
            }
            return run;
        });

    public static UICollection1D<string> Build()
        => new UICollection1D<string>(new[] { "New", "Reviewed" }, AsChips);
}
```

Change one value through the returned wrapper. A new UIWrap may be created on resolution. Keep any state that must survive the replacement above it. The declaration is local, so other arrays remain unaffected.
