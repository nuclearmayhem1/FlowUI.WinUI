# One collection, several presentations

```csharp
var values = new[] { 10, 20, 30 };
var list = new UICollection1D<int>(values);
var page = new UIStack { list };
list[0] = 11;
values[1] = 21;
list.Resolve();
```

The indexer calls the wrapper's mutation path. The plain array assignment is invisible until the explicit Resolve. The same wrapper can remain in the page while its private subtree changes. Keep durable selection and scroll policy in your model if rebuilding that subtree can lose them.

## Shape table

| Input | Ordinary composition | Alternate expression |
|---|---|---|
| string | UIText | Text field |
| Standard vector or supported linear enumerable | Stack through a collection wrapper | Wrap |
| Rectangular rank two | Grid | Flex grid |
| Rectangular rank three | Grid of depth planes | Field with specialized rank-three path |

`int[][]` is an array of arrays. It is different from `int[,]`. The specialized zero-based wrappers expose typed indexing. Mutable lists, read-only lists and general enumerables have different mutation capabilities. An iterator may be evaluated again on refresh. Snapshot streams and very expensive queries before presenting them.

## Display or edit?

* For a simple display, add the array to a parent. For mutable access keep a typed wrapper, such as UICollection1D, UICollection2D, UICollection3D or UICollectionList. Set an alternate or custom Solution and explicitly call Resolve when changing just that property.
* For a small editable list, create a fresh UIField per item and write accepted changes to the model. The example below gives each closure its own stable index. Recreate these bindings if the order changes.
* In this snapshot a direct `UIField<int[]>`, `UIField<int[,]>` or list field without an explicit implementation retains the value with no built-in presentation. The special three-dimensional field has its own representation and member edit path. A whole-array replacement can rebuild it. A direct CLR element assignment cannot notify it.

```csharp
var scores = new[] { 2, 3, 5 };
var rows = new UIStack();
for (var i = 0; i < scores.Length; i++)
{
    int slot = i;
    var field = new UIField<int>(scores[slot]);
    field.OnEdited = _ => scores[slot] = field.Value;
    rows.Add(field);
}
```

## Identity and failures

A collection of elements can acquire those objects. Do not add them to another parent at the same time. A writable null slot declared as a concrete element type can be populated during materialization. Inspect the source after composition. Read-only inputs cannot promise write-back. Do not depend on repeated references representing independent cells.

Resolution can discard the old presentation before a replacement succeeds. A mutation of the source may already have happened when an exception arrives. For atomic domain operations validate a new source first and retain a recovery snapshot. Prefer a paged [tree](tree.md) for a very large remote index. Solving every item is not virtualization.
