# `FieldContext<T>`

[Index](../Index.md) · [All types](../Glossary.md) · [Build an editor](../topics/fields.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core.Component.Field` · class

Typed interface to read accepted state, request edits and register presentation synchronization.

## Declaration

```csharp
public sealed class FieldContext<T>
```

`Core/Component/Field/FieldContext.cs` L5–38

**Types named in signatures**  
[`ExpressionParameters`](ExpressionParameters.md)

## Members

**Public and protected**  
[`Parameters`](FieldContext-T.md#m-parameters-1) · [`Synchronize`](FieldContext-T.md#m-synchronize-7) · [`Value`](FieldContext-T.md#m-value-8) · [`CanEdit`](FieldContext-T.md#m-canedit-9) · [`Edit`](FieldContext-T.md#m-edit-10)

**Implementation**  
[`_read`](FieldContext-T.md#m-read-2) · [`_canEdit`](FieldContext-T.md#m-canedit-3) · [`_edit`](FieldContext-T.md#m-edit-4) · [`_registerSynchronization`](FieldContext-T.md#m-registersynchronization-5) · [`FieldContext`](FieldContext-T.md#m-fieldcontext-6)

<a id="m-parameters-1"></a>

### `Parameters`

```csharp
public ExpressionParameters Parameters { get; }
```

`Core/Component/Field/FieldContext.cs` L7

<a id="m-synchronize-7"></a>

### `Synchronize`

Runs now and on later synchronization while the presentation remains current.

```csharp
public void Synchronize(Action synchronize)
```

`Core/Component/Field/FieldContext.cs` L22–27

Local names in the expression or body  
[`_registerSynchronization`](FieldContext-T.md#m-registersynchronization-5)

<a id="m-value-8"></a>

### `Value`

```csharp
public T Value { get; }
```

`Core/Component/Field/FieldContext.cs` L29

Local names in the expression or body  
[`_read`](FieldContext-T.md#m-read-2)

Expression  `_read()`

<a id="m-canedit-9"></a>

### `CanEdit`

Check this when responding to delayed callbacks. A stale generation may no longer accept edits.

```csharp
public bool CanEdit { get; }
```

`Core/Component/Field/FieldContext.cs` L30

Local names in the expression or body  
[`_canEdit`](FieldContext-T.md#m-canedit-3)

Expression  `_canEdit()`

<a id="m-edit-10"></a>

### `Edit`

Returns the current accepted value, which can differ from the request. Synchronize the editor to this result.

```csharp
public T Edit(T value)
```

`Core/Component/Field/FieldContext.cs` L32–37

Local names in the expression or body  
[`_read`](FieldContext-T.md#m-read-2) · [`_edit`](FieldContext-T.md#m-edit-4) · [`CanEdit`](FieldContext-T.md#m-canedit-9)

<a id="m-read-2"></a>

### `_read`

```csharp
private readonly Func<T> _read
```

`Core/Component/Field/FieldContext.cs` L8

<a id="m-canedit-3"></a>

### `_canEdit`

```csharp
private readonly Func<bool> _canEdit
```

`Core/Component/Field/FieldContext.cs` L9

<a id="m-edit-4"></a>

### `_edit`

```csharp
private readonly Action<T> _edit
```

`Core/Component/Field/FieldContext.cs` L10

<a id="m-registersynchronization-5"></a>

### `_registerSynchronization`

```csharp
private readonly Action<Action>? _registerSynchronization
```

`Core/Component/Field/FieldContext.cs` L11

<a id="m-fieldcontext-6"></a>

### `FieldContext`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal FieldContext(Func<T> read, Func<bool> canEdit, Action<T> edit, ExpressionParameters parameters, Action<Action>? registerSynchronization = null)
```

`Core/Component/Field/FieldContext.cs` L13–20

Local names in the expression or body  
[`Parameters`](FieldContext-T.md#m-parameters-1) · [`_read`](FieldContext-T.md#m-read-2) · [`_canEdit`](FieldContext-T.md#m-canedit-3) · [`_edit`](FieldContext-T.md#m-edit-4) · [`_registerSynchronization`](FieldContext-T.md#m-registersynchronization-5)
