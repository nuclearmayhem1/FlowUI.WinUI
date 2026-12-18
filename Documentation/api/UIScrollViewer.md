# `UIScrollViewer`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Components` · class

Scrollable vertical child stack. Give it a finite viewport in the scroll direction.

## Declaration

```csharp
public class UIScrollViewer : ContainerComponent<UIScrollViewer, ScrollViewer>
```

`Components/UIScrollViewer.cs` L6–31

**Types named in signatures**  
[`ContainerComponent<TComponent, TNative>`](ContainerComponent-TComponent-TNative.md) · [`IChildHost`](IChildHost.md) · [`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`UIScrollViewer`](UIScrollViewer.md#m-uiscrollviewer-1) · [`Create`](UIScrollViewer.md#m-create-2) · [`CreateChildHost`](UIScrollViewer.md#m-createchildhost-3) · [`CreateClone`](UIScrollViewer.md#m-createclone-4)

<a id="m-uiscrollviewer-1"></a>

### `UIScrollViewer`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public UIScrollViewer(string? name = null) : base(name)
```

`Components/UIScrollViewer.cs` L8–10

<a id="m-create-2"></a>

### `Create`

Creates or supplies the native representation for this mount.

```csharp
protected override ScrollViewer Create()
```

`Components/UIScrollViewer.cs` L12–19

<a id="m-createchildhost-3"></a>

### `CreateChildHost`

```csharp
protected override IChildHost CreateChildHost(ScrollViewer native)
```

`Components/UIScrollViewer.cs` L21–28

<a id="m-createclone-4"></a>

### `CreateClone`

Component-specific construction step of logical cloning. Check copied values and captured references.

```csharp
protected override UIElement CreateClone()
```

`Components/UIScrollViewer.cs` L30

Local names in the expression or body  
[`UIScrollViewer`](UIScrollViewer.md#m-uiscrollviewer-1)
