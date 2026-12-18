# Writing and changing a tree

A *declaration* creates an object. *Composition* resolves a source and places the result in an owning slot. *Mounting* makes eligible objects visible. An event that changes a label normally needs only the first object's property.

## Three useful styles

The examples share `using FlowUI.WinUI.Core;` and `using FlowUI.WinUI.Components;`. Run each snippet inside a method.

```csharp
var card = new UIStack
{
    new UIText("Account"),
    new UIStack(UIOrientation.Horizontal)
    {
        new UIText("Pending"),
        new UIIndicator()
    }
};
```

Collection initializers call Add on the container. Braces make sibling and parent relations visible. Use a local when another object needs a reference.

```csharp
var page = new UIStack();
var row = new UIStack(UIOrientation.Horizontal);
page.Add(row);
row.With(new UIText("Queue")).With(new UIProgress(35));
row.Finish(new UIButton("Close", () => row.Remove()));
```

`Finish` adds its argument and ascends one existing parent. `With` chains siblings. `Add` and `Insert(index, source)` return a representation, with overload-dependent types. `root.Add("A").Add("B")` tries to compose into a text component. For procedural construction, ignore Add's return when the variable already exists.

```csharp
var host = new UIStack();
host["body"] = new UIText("Loading");
var original = host.Get("body");
host["body"] = new UIText("Ready");
dynamic slots = host;
slots.footer = new UIText("End");
```

Use names unique among siblings. Indexing by string also handles names that are invalid C# identifiers. Dynamic member syntax trades compiler checking for concise slot assignment. Prefer Get and a type pattern when reading data from optional slots. Existing references retain their identity across replacement.

## Ownership and changes

* A non-null logical element usually enters by identity. It can have one logical owner, including private subroot ownership. Move transfers ownership. Remove detaches. Clear removes children. A collapsed or ineligible child can remain owned.
* An untyped null without a solution can produce an empty UIElement. A null declared as a concrete UIElement subtype can request unconfigured construction. A null collection is a different case. Use an empty array to request an empty collection.
* Primitive display, collection composition and explicit solutions all share the composition boundary. Boxing a value can change overload selection, the declared type available to the resolver and the return type.
* A typed failed Add can return null even when an error presentation was inserted. Inspect Children and the configured policy. Ownership, invalid structure and reentrancy can throw a LogicalContractException. Do not implement fallback by retrying the same already-owned child.
* Clone when you need another logical object. Review copied names, delegate targets, state and mutable sources. Rebuild from a factory for independent edit sessions. A UITreeView clone carries configuration and callbacks, with a fresh native tree.
* Specialized grids have structural rules. Edit occupancy or the coordinate indexer instead of assuming all UIContainer mutations are valid there.

[Value resolution](solutions.md) · [State](state.md) · [Layout](layout.md)
