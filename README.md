# FlowUI

**Declarative interface composition in familiar C#.**

FlowUI is an open-source framework for constructing, composing and presenting user interfaces through ordinary C# objects. Its first implementation, `FlowUI.WinUI`, targets WinUI 3 and provides a logical interface model, reactive properties, conditional composition, reusable presentation rules and extensible components.

FlowUI is intended to let developers describe what an interface is and how it should behave without repeatedly implementing the mechanics that connect those intentions to native controls. It requires neither a new markup language nor a custom compiler.

## Origins

FlowUI began during the development of a desktop application, specifically an inspector responsible for presenting data whose structure could not always be predicted in advance.

The challenge was not simply displaying dynamic data. Known structures needed to follow predefined presentation conventions, while unfamiliar structures needed to accommodate entirely new presentations. The interface had to remain coherent even when the data it represented was not known beforehand.

As a developer with a strong C# background but relatively little experience with this kind of interface development, I wanted to solve that problem using the language and programming practices I already understood. Learning a separate syntax and its associated conventions felt like an unnecessary barrier to expressing ideas that were already clear in C#.

What began as a solution to a particular application problem gradually developed into a more general framework for interface composition. The logical objects, presentation rules and rendering mechanisms became useful independently of the application that motivated them.

FlowUI is the result of that development. It does not itself infer presentations from arbitrary data; rather, it provides a foundation on which such systems can be built.

## Quick start

FlowUI supports two hosting approaches: standalone applications, where FlowUI starts the native application, and integrated applications, where an existing WinUI application hosts FlowUI content. Both use the same component model.

### Requirements

- .NET 10 and C# 14
- WinUI 3 and Windows App SDK 2.7.0
- Target framework: `net10.0-windows10.0.19041.0`
- Configured minimum Windows platform: `10.0.17763.0` (actual deployment requirements also depend on the Windows App SDK)
- Appropriate Windows development tools and SDK

### Installation

Once version 1.0.0 is available from your configured NuGet source, install it into a configured WinUI executable project:

```shell
dotnet add package FlowUI.WinUI --version 1.0.0
```

For standalone hosting, add the following project property and remove competing application definitions and entry points. The package supplies the application bootstrap.

```xml
<PropertyGroup>
    <FlowUIStandalone>true</FlowUIStandalone>
</PropertyGroup>
```

A minimal standalone application:

```csharp
using System;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Components;
using Microsoft.UI.Xaml.Media;

public static class Program
{
    [STAThread]
    public static void Main()
    {
        var message = new UIText("Hello, FlowUI!");

        var app = new UIApplication("Example")
            .Add(new UIWindow("Main")
                .Content(new UIStack()
                    .Add(message)
                    .Add(new UIButton("Click me", () =>
                        message.Text.Value = "Clicked!")))
                .Native(window =>
                {
                    window.Title = "FlowUI";
                    window.SystemBackdrop = new MicaBackdrop();
                }));

        UIRuntime.Run(app);
    }
}
```

For integrated hosting, retain your existing WinUI application and mount FlowUI content using `WinUIRenderer.Mount`, pairing it with `WinUIRenderer.Unmount` when the host lifetime ends. See [Getting started](Documentation/01-Getting-Started.md) for both approaches and their setup requirements.

## What FlowUI provides

- **Logical composition:** named elements, containers, windows and applications, with fluent, initializer-based, indexed and optional dynamic composition.
- **Reactivity:** component-owned logical properties and independent shared state, with automatic dependency tracking for reactive presentation.
- **Conditional composition:** predicates and container constraints that determine eligibility for native representation, with explicit invalidation for external condition changes.
- **Presentation:** typed templates, scoped rules, stylesheets and documented conventions.
- **Extensibility:** custom components and child hosts using the same contracts as built-in components, plus access to native WinUI controls.
- **Lifecycle management:** mounting, unmounting, window management and cleanup of framework-managed subscriptions.
- **Cloning and transfer:** reusable logical composition with explicit ownership rules.

## Architectural philosophy

### Identity before representation

An interface element is first a logical object, not a native control. Its identity, properties and relationships can exist independently of whether it currently has a native representation.

A component can retain its logical state while its native representation is removed and later recreated. This allows composition to describe the interface itself rather than merely the controls currently visible on screen. Native-only state is not automatically preserved by this process.

### Explicit intent, implicit mechanics

Developers should explicitly describe meaningful decisions: which elements belong together, which state they depend on, when they are eligible to appear and how they should be presented.

The repetitive mechanics of representing those decisions, synchronizing properties and managing subscriptions should be handled by the framework where its contracts permit. This is not an attempt to conceal every implementation detail. Structural reevaluation, ownership and lifecycle operations remain explicit where their consequences matter.

### Compositional freedom

A framework should not require an entire application to adopt its highest-level abstraction simply to benefit from its smallest one. FlowUI can compose an application, a window, a subtree or an individual component within an existing native interface.

Likewise, fluent declarations, collection initializers and named operations are alternative ways of working with the same logical model, rather than separate systems with incompatible semantics.

### Cognitive minimalism

The aim is not to minimize character count at any cost, but to minimize the number of concepts a developer must keep in mind simultaneously. Familiar C# constructs and a small set of consistent abstractions should make interface code easier to read, reason about and modify.

Complexity is sometimes unavoidable. The goal is to place it where it belongs, rather than distribute it throughout every interface declaration.

### Architectural self-consistency

Built-in components should participate in the same composition and extension contracts available to users. Presentation mechanisms should operate on the logical structure rather than require every component to implement its own styling system.

FlowUI is intended to be more than a convenient wrapper around WinUI controls. Native interoperability is important, but the value of the framework lies in the logical, reactive and compositional model that exists above those controls.

## Presentation as expressed intent

FlowUI distinguishes the identity of an element from its semantic role and its visual presentation. Names identify elements within their composition scope; tags can describe roles; templates, scopes and stylesheets can use those roles to establish consistent presentation.

Documented stylesheet conventions extend this idea by associating rules with explanations of their intended purpose. A convention can therefore communicate not only what a presentation rule does, but why it exists. This information can be useful to both human developers and language models.

FlowUI templates are typed configuration actions, not replacements for native WinUI control templates. Presentation rules are not a CSS cascade, and passive rules do not automatically reevaluate whenever logical state changes. The documentation describes their precise contracts.

## Human reasoning and artificial intelligence

FlowUI was developed with substantial assistance from large language models. That collaboration is part of the project's history and is not something I intend to obscure.

The project also explores a broader idea: human-designed architectural structure may improve the effectiveness of unstructured computation in large language models. By establishing consistent concepts, explicit contracts and reusable conventions, a framework may reduce the amount of context and incidental complexity a model must handle when generating or modifying an interface.

This is not exclusive to artificial intelligence. The same structure is intended to benefit human developers. FlowUI is an interface framework first, not a requirement to use AI when developing software.

The repository includes a dedicated consumer context for language models and a separate maintainer context describing the source architecture. These documents are intended to make the framework's contracts accessible without requiring a model to reconstruct them from its entire implementation.

The relationship between structured architectural reasoning and LLM-assisted development may have applications worth investigating. No comparative performance advantage is claimed as an established research result.

## Documentation

| Resource | Purpose |
| --- | --- |
| [Human documentation](Documentation/README.md) | Progressive guides for learning and using FlowUI |
| [Getting started](Documentation/01-Getting-Started.md) | Installation and hosting |
| [Composition](Documentation/02-Composition.md) | Logical structure, identity and ownership |
| [Components](Documentation/03-Components.md) | Built-in components and native interoperability |
| [State and conditions](Documentation/04-State-and-Conditions.md) | Reactivity and structural eligibility |
| [Presentation](Documentation/05-Presentation.md) | Templates, scopes, stylesheets and conventions |
| [Custom components](Documentation/06-Custom-Components.md) | Extending the framework |
| [Windows and lifecycle](Documentation/07-Windows-and-Lifecycle.md) | Application hosting and native lifetime |
| [Troubleshooting](Documentation/08-Troubleshooting.md) | Common issues and limitations |
| [LLMContext.md](LLMContext.md) | Consumer-facing context for language models |
| [SourceContext.md](SourceContext.md) | Maintainer-facing architecture and implementation contracts |

## Project status and direction

Version 1.0.0 establishes the initial framework and its contracts. FlowUI is not intended to provide a comprehensive native control catalog, automatic data-to-interface generation or a cross-platform renderer in this release. UIField is unfinished and unsupported. Other limitations are described in the troubleshooting guide.

I hope FlowUI will eventually find broad adoption and perhaps develop into an application development ecosystem of its own. That is an ambition, not a promise or a condition of the project's success. The framework should remain useful even if its community remains small.

Its future need not be determined exclusively by its original author. Extensions, alternative implementations and independent interpretations of its architecture are welcome.

## Open source and licensing

FlowUI is dedicated to the public domain under [CC0 1.0 Universal](LICENSE), to the extent permitted by law, with the fallback permissions provided by that instrument. This choice reflects a philosophical preference for unrestricted sharing and a rejection of copyright restrictions on my own work.

You are encouraged to adopt an open-source mentality: study the implementation, modify it, contribute improvements to the original project or create independent forks. You are equally free to use FlowUI in proprietary software. There is no obligation to contribute changes back.

**No attribution or credit is required for FlowUI itself.** Credit is welcome if you wish to give it, but it is not a condition of use, modification or redistribution. Third-party dependencies remain subject to their own licenses.

## Acknowledgements

I would like to acknowledge the organization and colleagues involved in the original application project, whose practical requirements helped motivate FlowUI and whose support made its independent release possible. Their identities are intentionally left private.

I also acknowledge the role of AI-assisted development in the implementation, review and documentation of this project.

FlowUI is offered as a foundation for others to use, question, improve and build upon freely.
