# FlowUI

**Declarative interface composition in familiar C#.**

FlowUI is an open-source framework for constructing, composing and presenting user interfaces through ordinary C# objects. Its first implementation, `FlowUI.WinUI`, targets WinUI 3 and provides a logical interface model, reactive properties, conditional composition, reusable presentation rules and extensible components.

FlowUI is intended to let developers describe what an interface is and how it should behave without repeatedly implementing the mechanics that connect those intentions to native controls. It requires neither a new markup language nor a custom compiler.

## Origins

FlowUI began during the development of a desktop application, specifically an inspector responsible for presenting data whose structure could not always be predicted in advance.

Known structures needed to follow predefined presentation conventions, while unfamiliar structures needed to accommodate entirely new presentations. The interface had to remain coherent even when the data it represented was not known beforehand.

As a developer with a strong C# background but relatively little experience with this kind of interface development, I wanted to solve that problem using the language and programming practices I already understood. Learning a separate syntax and its associated conventions felt like an unnecessary barrier to expressing ideas that were already clear in C#.

What began as a solution to a particular application problem gradually developed into a more general framework for interface composition. The logical objects, presentation rules and rendering mechanisms became useful independently of the application that motivated them.

FlowUI grew out of that work. It does not prescribe a presentation for every possible object. It gives developers the tools to define those presentations themselves.

## Quick start

You can start a standalone application with FlowUI or mount a single FlowUI component inside an existing WinUI application. Both approaches use the same logical objects and component model.

### Requirements

- Windows x64 with a supported Windows App Runtime
- .NET 10 and C# 14
- WinUI 3 and Windows App SDK 2.7.0
- Target framework: `net10.0-windows10.0.19041.0`
- Configured minimum Windows platform: `10.0.17763.0` (actual deployment requirements also depend on the Windows App SDK)
- Appropriate Windows development tools and SDK

### Installation

**Check runtime compatibility before deploying.** FlowUI.WinUI 3.0.0 verifies the loaded `Microsoft.UI.Xaml.dll` against a specific x64 binary before attaching native layout support. This check applies even to ordinary controls. A serviced runtime can have a different binary. See [Hosting and deployment](https://github.com/nuclearmayhem1/FlowUI.WinUI/blob/HEAD/Documentation/topics/hosting.md#compatibility-gate) for the expected fingerprint and verification steps.

Run the following command in your WinUI executable project directory.

```shell
dotnet add package FlowUI.WinUI --version 3.0.0
```

If you started from a bundled 1.0.0 template, update its package reference and select x64. For Release publishing, set `PublishTrimmed` to `false` to preserve the constructors and members that FlowUI discovers through reflection.

### Standalone application

For standalone hosting, add the following project property and remove competing application definitions and entry points. The package supplies the application bootstrap.

```xml
<PropertyGroup>
    <FlowUIStandalone>true</FlowUIStandalone>
</PropertyGroup>
```

The following application opens a window with a message and a button. Clicking the button changes the text of the existing logical element.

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
        var content = new UIStack
        {
            message,
            new UIButton("Click me", () => message.Text.Value = "Clicked!")
        };

        var app = new UIApplication("Example")
            .Add(new UIWindow("Main")
                .Content(content)
                .Native(window =>
                {
                    window.Title = "FlowUI";
                    window.SystemBackdrop = new MicaBackdrop();
                }));

        UIRuntime.Run(app);
    }
}
```

The braces call `Add` for each sibling. In a fluent declaration, use `With` to keep composing the same container. Use `Add` when you want the child it returns.

### Integrated hosting

Keep your existing WinUI application and entry point. Leave `FlowUIStandalone` unset. In your window constructor, after `InitializeComponent()`, mount a logical tree into a WinUI `ContentControl` named `RootHost`. Use the same Core and Components imports as above.

```csharp
var message = new UIText("Hello, FlowUI!");
var content = new UIStack
{
    message,
    new UIButton("Click me", () => message.Text.Value = "Clicked!")
};

var host = FlowUI.WinUI.Rendering.WinUIRenderer.Mount(content);
RootHost.Content = host;

Closed += (_, _) =>
{
    RootHost.Content = null;
    FlowUI.WinUI.Rendering.WinUIRenderer.Unmount(host);
};
```

Keep the host returned by `Mount` for the lifetime of that presentation. If you replace the screen before the window closes, detach and unmount the old host at replacement time. See [Hosting and deployment](https://github.com/nuclearmayhem1/FlowUI.WinUI/blob/HEAD/Documentation/topics/hosting.md) for both configurations.

## What FlowUI provides

- **Logical composition** supports named elements, containers, windows and applications through fluent calls, collection initializers, indexed assignment and optional dynamic access.
- **Reactivity** connects component properties and shared state to presentation through automatic dependency tracking.
- **Conditional composition** uses predicates and container constraints to determine which elements participate. You can explicitly invalidate conditions when external inputs change.
- **Solutions** turn values and collections into logical elements. You can choose a representation for one expression or register a convention for a category of inputs.
- **Fields** provide editable and read-only representations, typed constraints and control over when a user edit is committed.
- **Layout** includes stacks, wrapping, rectangular grids, flexible spans, depth planes, anchored layers and animated foldouts.
- **Tree views** support lazy loading, continuation pages, progress reporting and retries through centralized callbacks.
- **Presentation** combines typed templates, scoped rules, stylesheets and documented conventions.
- **Extensibility** lets you build components and child hosts using the same contracts as built-in components, with direct access to native WinUI controls.
- **Lifecycle management** covers mounting, unmounting, window management and cleanup of framework-managed subscriptions.
- **Cloning and transfer** let you copy or move logical elements under explicit ownership rules.

## Architectural philosophy

### Identity before representation

An interface element begins as a logical object. Its identity, properties and relationships can exist independently of whether it currently has a native representation.

A component can retain its logical state while its native representation is removed and later recreated. Composition can therefore describe the entire interface, including elements that are currently hidden. Native-only state is not automatically preserved by this process.

### Explicit intent, implicit mechanics

Developers should explicitly decide which elements belong together, which state they depend on, when they are eligible to appear and how they should be presented.

The repetitive mechanics of representing those decisions, synchronizing properties and managing subscriptions should be handled by the framework where its contracts permit. This is not an attempt to conceal every implementation detail. Structural reevaluation, ownership and lifecycle operations remain explicit where their consequences matter.

### Compositional freedom

A framework should not require an entire application to adopt its highest-level abstraction simply to benefit from its smallest one. FlowUI can compose an application, a window, a subtree or an individual component within an existing native interface.

Fluent declarations, collection initializers and named operations all work with the same logical model.

### Cognitive minimalism

I care more about how many concepts a developer has to keep in mind at once than how few characters it takes to declare an interface. Familiar C# constructs and a small set of consistent abstractions should make interface code easier to read, reason about and modify.

Complexity is sometimes unavoidable. I want to keep that complexity in the framework wherever possible so that each interface declaration stays easy to follow.

### Architectural self-consistency

Built-in components should participate in the same composition and extension contracts available to users. Presentation mechanisms should operate on the logical structure rather than require every component to implement its own styling system.

FlowUI is intended to be more than a convenient wrapper around WinUI controls. Native interoperability is important, but the value of the framework lies in the logical, reactive and compositional model that exists above those controls.

## Presentation as expressed intent

FlowUI distinguishes the identity of an element from its semantic role and its visual presentation. Names identify elements within their composition scope. Tags describe roles that templates, scopes and stylesheets can use to establish consistent presentation.

Documented stylesheet conventions extend this idea by associating rules with explanations of their intended purpose. A convention can therefore communicate both what a presentation rule does and why it exists. This information can be useful to both human developers and language models.

FlowUI templates are typed configuration actions. Native WinUI control templates still determine the visual structure of a control. Presentation rules are not a CSS cascade, and passive rules do not automatically reevaluate whenever logical state changes. The documentation describes their precise contracts.

## Human reasoning and artificial intelligence

FlowUI was developed with substantial assistance from large language models. That collaboration is part of the project's history and is not something I intend to obscure.

You can use FlowUI entirely through C# and the human documentation. AI assistance is optional.

The repository includes a dedicated consumer context for language models and a separate maintainer context describing the source architecture. These documents are intended to make the framework's contracts accessible without requiring a model to reconstruct them from its entire implementation.

## Documentation

Start with the [documentation index](https://github.com/nuclearmayhem1/FlowUI.WinUI/blob/HEAD/Documentation/Index.md) or download [FlowUI-Reference.html](https://github.com/nuclearmayhem1/FlowUI.WinUI/blob/HEAD/Documentation/FlowUI-Reference.html) and open it in a browser for a searchable offline copy.

| Resource | Purpose |
| --- | --- |
| [UserContext.md](https://github.com/nuclearmayhem1/FlowUI.WinUI/blob/HEAD/Documentation/UserContext.md) | Build your first screen and learn the application model |
| [UserGlossary.md](https://github.com/nuclearmayhem1/FlowUI.WinUI/blob/HEAD/Documentation/UserGlossary.md) | Find a component, operation or convention by task |
| [Glossary.md](https://github.com/nuclearmayhem1/FlowUI.WinUI/blob/HEAD/Documentation/Glossary.md) | Browse all declared types and member groups, including framework internals |
| [Hosting and deployment](https://github.com/nuclearmayhem1/FlowUI.WinUI/blob/HEAD/Documentation/topics/hosting.md) | Configure startup, verify runtime compatibility and manage native lifetime |
| [Composition](https://github.com/nuclearmayhem1/FlowUI.WinUI/blob/HEAD/Documentation/topics/composition.md) | Work with logical identity, named children and ownership |
| [State and conditions](https://github.com/nuclearmayhem1/FlowUI.WinUI/blob/HEAD/Documentation/topics/state.md) | Track dependencies and control eligibility |
| [Styling](https://github.com/nuclearmayhem1/FlowUI.WinUI/blob/HEAD/Documentation/topics/styling.md) | Apply templates, scopes, stylesheets and conventions |
| [Layout](https://github.com/nuclearmayhem1/FlowUI.WinUI/blob/HEAD/Documentation/topics/layout.md) and [layers](https://github.com/nuclearmayhem1/FlowUI.WinUI/blob/HEAD/Documentation/topics/layers.md) | Arrange elements, size grids and position overlays |
| [Solutions](https://github.com/nuclearmayhem1/FlowUI.WinUI/blob/HEAD/Documentation/topics/solutions.md), [fields](https://github.com/nuclearmayhem1/FlowUI.WinUI/blob/HEAD/Documentation/topics/fields.md) and [collections](https://github.com/nuclearmayhem1/FlowUI.WinUI/blob/HEAD/Documentation/topics/collections.md) | Present domain values and implement editors |
| [Paged trees](https://github.com/nuclearmayhem1/FlowUI.WinUI/blob/HEAD/Documentation/topics/tree.md) | Load a hierarchy on demand and handle retries |
| [Custom components](https://github.com/nuclearmayhem1/FlowUI.WinUI/blob/HEAD/Documentation/topics/components.md) | Build controls, host children and integrate native WinUI components |
| [UserMaintain.md](https://github.com/nuclearmayhem1/FlowUI.WinUI/blob/HEAD/Documentation/UserMaintain.md) | Trace the implementation and troubleshoot lifecycle issues |
| [SourceMap.md](https://github.com/nuclearmayhem1/FlowUI.WinUI/blob/HEAD/Documentation/SourceMap.md) | Locate declarations in the source tree |
| [LLMContext.md](https://github.com/nuclearmayhem1/FlowUI.WinUI/blob/HEAD/Documentation/LLMContext.md) | Give a language model context for application development |
| [LLMMaintain.md](https://github.com/nuclearmayhem1/FlowUI.WinUI/blob/HEAD/Documentation/LLMMaintain.md) | Give a language model context for framework maintenance |

## Project status and direction

FlowUI.WinUI 3.0.0 targets WinUI 3 on Windows. The framework provides a growing set of controls and lets you integrate additional native controls directly. Its built-in solutions cover common data types. Applications define how unfamiliar domain objects should appear.

For collection editing, check the [supported field and collection shapes](https://github.com/nuclearmayhem1/FlowUI.WinUI/blob/HEAD/Documentation/topics/collections.md). A direct array or list field can hold a value without displaying an editor. The guide shows how to use collection wrappers, individual fields or an explicit implementation.

I hope FlowUI will eventually find broad adoption and perhaps develop into an application development ecosystem of its own. I make no promise about adoption. The framework should remain useful even if its community remains small.

Its future need not be determined exclusively by its original author. Extensions, alternative implementations and independent interpretations of its architecture are welcome.

## Open source and licensing

FlowUI is dedicated to the public domain under [CC0 1.0 Universal](https://github.com/nuclearmayhem1/FlowUI.WinUI/blob/HEAD/LICENSE), to the extent permitted by law, with the fallback permissions provided by that instrument. This choice reflects a philosophical preference for unrestricted sharing and a rejection of copyright restrictions on my own work.

I encourage an open-source mentality. You can study the implementation, modify it, contribute improvements to the original project or create independent forks. You are equally free to use FlowUI in proprietary software. There is no obligation to contribute changes back.

**No attribution or credit is required for FlowUI itself.** Credit is welcome if you wish to give it, but it is not a condition of use, modification or redistribution. Third-party dependencies remain subject to their own licenses.

## Acknowledgements

I would like to acknowledge the organization and colleagues involved in the original application project, whose practical requirements helped motivate FlowUI and whose support made its independent release possible. Their identities are intentionally left private.

I also acknowledge the role of AI-assisted development in the implementation, review and documentation of this project.

FlowUI is offered as a foundation for others to use, question, improve and build upon freely.
