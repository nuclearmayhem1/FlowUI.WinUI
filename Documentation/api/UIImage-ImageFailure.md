# `UIImage.ImageFailure`

[Index](../Index.md) · [All types](../Glossary.md) · [Update state and commit input](../topics/state.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Components` · class

Nested class used by `UIImage`. Projects an ImageSource with stretch, diagnostics and decode callbacks.

Containing type [`UIImage`](UIImage.md)

## Declaration

```csharp
private sealed class ImageFailure : UIError
```

`Components/UIImage.cs` L270–323

**Types named in signatures**  
[`ComponentContext<TNative>`](ComponentContext-TNative.md) · [`UIError`](UIError.md)

## Members

**Implementation**  
[`ImageFailure`](UIImage-ImageFailure.md#m-imagefailure-1) · [`Configure`](UIImage-ImageFailure.md#m-configure-2) · [`Connect`](UIImage-ImageFailure.md#m-connect-3) · [`CreateClone`](UIImage-ImageFailure.md#m-createclone-4)

<a id="m-imagefailure-1"></a>

### `ImageFailure`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal ImageFailure(string message) : base("Image failed", message)
```

`Components/UIImage.cs` L272–273

<a id="m-configure-2"></a>

### `Configure`

Component configuration hook. Runs before the connection phase for this native mount.

```csharp
protected override void Configure(ComponentContext<InfoBar> context)
```

`Components/UIImage.cs` L275–281

<a id="m-connect-3"></a>

### `Connect`

Connects the current presentation. Track corresponding cleanup when changing this hook.

```csharp
protected override void Connect(ComponentContext<InfoBar> context)
```

`Components/UIImage.cs` L283–320

<a id="m-createclone-4"></a>

### `CreateClone`

Component-specific construction step of logical cloning. Check copied values and captured references.

```csharp
protected override FlowElement CreateClone()
```

`Components/UIImage.cs` L322

Local names in the expression or body  
[`ImageFailure`](UIImage-ImageFailure.md#m-imagefailure-1)
