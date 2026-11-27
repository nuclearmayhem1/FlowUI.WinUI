# Composition and identity

[Documentation index](README.md)

A FlowUI tree describes what the interface contains, independently of its current native representation. Keep references to logical components when you need to update them later.

```csharp
var title = new UIText("Ready", name: "Title");
var root = new UIStack(name: "Root")
    .Add(title)
    .Add(new UIButton("Start", () => title.Text.Value = "Running"));
```

Examples in this guide use `FlowUI.WinUI.Core` and `FlowUI.WinUI.Components`.

## Four ways to compose

Fluent Add, collection initializers, string indexers and dynamic member assignment all operate on the same logical tree.

```csharp
var root = new UIStack { new UIText("First"), new UIText("Second") };
root["Status"] = new UIText("Ready");
dynamic named = root;
named.Status = new UIText("Running");
((UIText)root["Status"]!).Text.Value = "Done";
```

Named assignment replaces a direct child in place or inserts a new child. Lookup returns null when no matching child exists; dynamic missing-member access fails. Names are optional, case-sensitive and unique among siblings, not across the whole tree. Prefer indexers when a name collides with a real CLR member. Indexers do not recursively search descendants.

## Ownership and order

Each child has one parent. Cycles, adding a child already owned elsewhere, and adding independently mounted or window-owned roots are invalid. Remove a child or transfer it explicitly. A stylesheet-declaring root cannot become a child.

Use `Children.Insert`, `Children.RemoveAt`, `Children.Move`, `Remove`, and `Clear` to edit a container. For transfer:

```csharp
var left = new UIStack();
var right = new UIStack();
var item = new UIText("Movable");
left.Add(item);
left.Move(item, right);
```

The logical identity survives transfer; native controls may be recreated. Cross-container transfers are not guaranteed atomic when callbacks fail.

## Semantic tags

Use names for lookup and tags for roles shared by multiple elements:

```csharp
new UIText("Settings", name: "Title").Tag("Heading");
```

Tags are unique, case-sensitive and nonblank. AddTag, RemoveTag and ClearTags modify them. Passive presentation rules do not automatically rerun when tags change.

## Cloning

```csharp
var original = new UIStack().Add(new UIText("Example"));
var copy = original.Clone();
```

Cloning creates fresh logical elements and property objects, not native controls. Names, tags and declarations are copied. Delegates, captured state, stylesheet instances and reference-valued data may remain shared. A clone is not a deep copy of arbitrary application data. Custom components must implement CreateClone to participate.

Next: [Components](03-Components.md).
