# `UIError`

[Index](../Index.md) · [All types](../Glossary.md) · [Update state and commit input](../topics/state.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Components` · class

An InfoBar presentation for an error title and message with optional dismissal.

## Declaration

```csharp
public class UIError : Component<UIError, InfoBar>
```

`Components/UIError.cs` L6–59

**Types named in signatures**  
[`Component<TComponent, TNative>`](Component-TComponent-TNative.md) · [`ComponentContext<TNative>`](ComponentContext-TNative.md) · [`UIElement`](UIElement.md) · [`UIProperty<T>`](UIProperty-T.md)

## Members

**Public and protected**  
[`Title`](UIError.md#m-title-2) · [`Message`](UIError.md#m-message-4) · [`IsClosable`](UIError.md#m-isclosable-6) · [`UIError`](UIError.md#m-uierror-7) · [`Create`](UIError.md#m-create-8) · [`Configure`](UIError.md#m-configure-9) · [`CreateClone`](UIError.md#m-createclone-10)

**Implementation**  
[`_title`](UIError.md#m-title-1) · [`_message`](UIError.md#m-message-3) · [`_isClosable`](UIError.md#m-isclosable-5)

<a id="m-title-2"></a>

### `Title`

```csharp
public string Title { get; set; }
```

`Components/UIError.cs` L9–13

Local names in the expression or body  
[`_title`](UIError.md#m-title-1)

<a id="m-message-4"></a>

### `Message`

```csharp
public string Message { get; set; }
```

`Components/UIError.cs` L16–20

Local names in the expression or body  
[`_message`](UIError.md#m-message-3)

<a id="m-isclosable-6"></a>

### `IsClosable`

```csharp
public bool IsClosable { get; set; }
```

`Components/UIError.cs` L23–27

Local names in the expression or body  
[`_isClosable`](UIError.md#m-isclosable-5)

<a id="m-uierror-7"></a>

### `UIError`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public UIError( string title = "Error", string message = "", string? name = null) : base(name)
```

`Components/UIError.cs` L29–38

Local names in the expression or body  
[`_title`](UIError.md#m-title-1) · [`Title`](UIError.md#m-title-2) · [`_message`](UIError.md#m-message-3) · [`Message`](UIError.md#m-message-4) · [`_isClosable`](UIError.md#m-isclosable-5) · [`IsClosable`](UIError.md#m-isclosable-6)

<a id="m-create-8"></a>

### `Create`

Creates or supplies the native representation for this mount.

```csharp
protected override InfoBar Create()
```

`Components/UIError.cs` L40–45

<a id="m-configure-9"></a>

### `Configure`

Component configuration hook. Runs before the connection phase for this native mount.

```csharp
protected override void Configure(ComponentContext<InfoBar> context)
```

`Components/UIError.cs` L47–52

Local names in the expression or body  
[`_title`](UIError.md#m-title-1) · [`Title`](UIError.md#m-title-2) · [`_message`](UIError.md#m-message-3) · [`Message`](UIError.md#m-message-4) · [`_isClosable`](UIError.md#m-isclosable-5) · [`IsClosable`](UIError.md#m-isclosable-6)

<a id="m-createclone-10"></a>

### `CreateClone`

Component-specific construction step of logical cloning. Check copied values and captured references.

```csharp
protected override UIElement CreateClone()
```

`Components/UIError.cs` L54–58

Local names in the expression or body  
[`IsClosable`](UIError.md#m-isclosable-6)

<a id="m-title-1"></a>

### `_title`

```csharp
private readonly UIProperty<string> _title
```

`Components/UIError.cs` L8

<a id="m-message-3"></a>

### `_message`

```csharp
private readonly UIProperty<string> _message
```

`Components/UIError.cs` L15

<a id="m-isclosable-5"></a>

### `_isClosable`

```csharp
private readonly UIProperty<bool> _isClosable
```

`Components/UIError.cs` L22
