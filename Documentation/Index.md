# FlowUI.WinUI

**3.0.0** · WinUI 3 · C# 14 · Source edition

Build a screen from a tree of C# objects, update it through observable state and extend it with components, solutions and field implementations.

## Start here

| I want to… | Open |
|---|---|
| Run my first screen | [UserContext.md](UserContext.md) |
| Find a control or learn a convention | [UserGlossary.md](UserGlossary.md) |
| Check a method, overload or internal type | [Glossary.md](Glossary.md) |
| Give an assistant application development context | [LLMContext.md](LLMContext.md) |
| Follow a change through the framework | [UserMaintain.md](UserMaintain.md) |
| Give a coding assistant the implementation contracts | [LLMMaintain.md](LLMMaintain.md) |
| Evaluate the supplied release | [Review.md](Review.md) |
| Find a declaration by file | [SourceMap.md](SourceMap.md) |

**Check the host before deployment.** This snapshot requires a verified Windows x64 native runtime for its ordinary rendering path. Check [the native image profile](topics/hosting.md#compatibility-gate) and update the older starter projects before using the examples.

## Build a screen

1. [Choose an application host](topics/hosting.md) and mount a root.
2. [Compose children](topics/composition.md) using initializers, fluent calls or named slots.
3. [Update state](topics/state.md) and decide when input should commit.
4. [Arrange the content](topics/layout.md) in stacks, grids or depth planes.
5. [Apply shared styles](topics/styling.md) and [add overlays](topics/layers.md).

## Work with data

* [Solutions and expressions](topics/solutions.md) turn a domain value into a logical representation.
* [Fields](topics/fields.md) separate accepted values from editing controls.
* [Collections](topics/collections.md) map vectors, matrices and volumes onto presentation trees.
* [Paged trees](topics/tree.md) load a hierarchy on demand.

## Extend the framework

Start with [a two-way component, container and private subroot](topics/components.md). Follow [the renderer](api/WinUIRenderer.md), [component lifecycle](api/ComponentContext-TNative.md), [solution execution](api/SolutionPipeline.md) or [grid solver](api/UIGridAllocationSolver.md) into the implementation.

## Reading this edition

The practical glossary groups the public surface by task. The complete glossary includes internal and nested types. Public visibility alone does not imply a supported application extension point. A type page shows source declaration headers and normalized member signatures, with bodies omitted. Overloads appear together. Local name references are navigation hints derived from source text and may include same-named locals. They are not a compiler-resolved call graph. File locations refer to the supplied source, relative to FlowUI.WinUI. See the source map for fingerprints.

Open FlowUI-Reference.html locally for offline search or read the Markdown directly. The examples assume a configured host and imports from the relevant chapter. They were checked for C# syntax, without compilation or Windows runtime verification.
