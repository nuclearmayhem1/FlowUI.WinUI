# `TreeInfrastructureStyles`

[Index](../Index.md) · [All types](../Glossary.md) · [Load a tree in pages](../topics/tree.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Components` · class

Carries prepared native rules for infrastructure rows.

## Declaration

```csharp
internal sealed class TreeInfrastructureStyles
```

`Components/UITreeView.Appearance.cs` L36–46

## Members

**Implementation**  
[`FolderClosed`](TreeInfrastructureStyles.md#m-folderclosed-1) · [`FolderOpen`](TreeInfrastructureStyles.md#m-folderopen-2) · [`File`](TreeInfrastructureStyles.md#m-file-3) · [`ItemName`](TreeInfrastructureStyles.md#m-itemname-4) · [`Retry`](TreeInfrastructureStyles.md#m-retry-5) · [`LoadMore`](TreeInfrastructureStyles.md#m-loadmore-6) · [`Loading`](TreeInfrastructureStyles.md#m-loading-7) · [`Error`](TreeInfrastructureStyles.md#m-error-8)

<a id="m-folderclosed-1"></a>

### `FolderClosed`

```csharp
internal Action<FontIcon>? FolderClosed
```

`Components/UITreeView.Appearance.cs` L38

<a id="m-folderopen-2"></a>

### `FolderOpen`

```csharp
internal Action<FontIcon>? FolderOpen
```

`Components/UITreeView.Appearance.cs` L39

<a id="m-file-3"></a>

### `File`

```csharp
internal Action<FontIcon>? File
```

`Components/UITreeView.Appearance.cs` L40

<a id="m-itemname-4"></a>

### `ItemName`

```csharp
internal Action<TextBlock>? ItemName
```

`Components/UITreeView.Appearance.cs` L41

<a id="m-retry-5"></a>

### `Retry`

```csharp
internal Action<Button>? Retry
```

`Components/UITreeView.Appearance.cs` L42

<a id="m-loadmore-6"></a>

### `LoadMore`

```csharp
internal Action<Button>? LoadMore
```

`Components/UITreeView.Appearance.cs` L43

<a id="m-loading-7"></a>

### `Loading`

```csharp
internal Action<ProgressBar>? Loading
```

`Components/UITreeView.Appearance.cs` L44

<a id="m-error-8"></a>

### `Error`

```csharp
internal Action<Border>? Error
```

`Components/UITreeView.Appearance.cs` L45
