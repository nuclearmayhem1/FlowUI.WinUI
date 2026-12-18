# `TreeContinuationData`

[Index](../Index.md) · [All types](../Glossary.md) · [Load a tree in pages](../topics/tree.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Components` · class

Native row state for paging, progress and recoverable errors. Treat as infrastructure.

## Declaration

```csharp
public sealed class TreeContinuationData : INotifyPropertyChanged
```

`Components/UITreeView.Loading.cs` L13–49

**Types named in signatures**  
[`TreeInfrastructureStyles`](TreeInfrastructureStyles.md) · [`TreeRetryKind`](TreeRetryKind.md)

## Members

**Public and protected**  
[`ErrorMessage`](TreeContinuationData.md#m-errormessage-5) · [`ErrorVisibility`](TreeContinuationData.md#m-errorvisibility-6) · [`Command`](TreeContinuationData.md#m-command-8) · [`LoadMoreStyle`](TreeContinuationData.md#m-loadmorestyle-11) · [`LoadingStyle`](TreeContinuationData.md#m-loadingstyle-12) · [`ErrorStyle`](TreeContinuationData.md#m-errorstyle-13) · [`PropertyChanged`](TreeContinuationData.md#m-propertychanged-14) · [`ButtonVisibility`](TreeContinuationData.md#m-buttonvisibility-15) · [`ProgressVisibility`](TreeContinuationData.md#m-progressvisibility-16) · [`Loading`](TreeContinuationData.md#m-loading-17) · [`IsIndeterminate`](TreeContinuationData.md#m-isindeterminate-18) · [`Value`](TreeContinuationData.md#m-value-19)

**Implementation**  
[`Token`](TreeContinuationData.md#m-token-1) · [`RetryKind`](TreeContinuationData.md#m-retrykind-2) · [`Target`](TreeContinuationData.md#m-target-3) · [`IsAuxiliary`](TreeContinuationData.md#m-isauxiliary-4) · [`SetError`](TreeContinuationData.md#m-seterror-7) · [`_styles`](TreeContinuationData.md#m-styles-9) · [`TreeContinuationData`](TreeContinuationData.md#m-treecontinuationdata-10) · [`SetLoading`](TreeContinuationData.md#m-setloading-20) · [`Report`](TreeContinuationData.md#m-report-21)

<a id="m-errormessage-5"></a>

### `ErrorMessage`

```csharp
public string? ErrorMessage { get; private set; }
```

`Components/UITreeView.Loading.cs` L19

<a id="m-errorvisibility-6"></a>

### `ErrorVisibility`

```csharp
public Visibility ErrorVisibility { get; }
```

`Components/UITreeView.Loading.cs` L20

Local names in the expression or body  
[`ErrorMessage`](TreeContinuationData.md#m-errormessage-5) · [`Loading`](TreeContinuationData.md#m-loading-17)

Expression  `ErrorMessage != null && !Loading ? Visibility.Visible : Visibility.Collapsed`

<a id="m-command-8"></a>

### `Command`

```csharp
public ICommand Command { get; }
```

`Components/UITreeView.Loading.cs` L26

<a id="m-loadmorestyle-11"></a>

### `LoadMoreStyle`

```csharp
public object? LoadMoreStyle { get; }
```

`Components/UITreeView.Loading.cs` L29

Local names in the expression or body  
[`_styles`](TreeContinuationData.md#m-styles-9)

Expression  `_styles.LoadMore`

<a id="m-loadingstyle-12"></a>

### `LoadingStyle`

```csharp
public object? LoadingStyle { get; }
```

`Components/UITreeView.Loading.cs` L30

Local names in the expression or body  
[`_styles`](TreeContinuationData.md#m-styles-9) · [`Loading`](TreeContinuationData.md#m-loading-17)

Expression  `_styles.Loading`

<a id="m-errorstyle-13"></a>

### `ErrorStyle`

```csharp
public object? ErrorStyle { get; }
```

`Components/UITreeView.Loading.cs` L31

Local names in the expression or body  
[`_styles`](TreeContinuationData.md#m-styles-9)

Expression  `_styles.Error`

<a id="m-propertychanged-14"></a>

### `PropertyChanged`

```csharp
public event PropertyChangedEventHandler? PropertyChanged
```

`Components/UITreeView.Loading.cs` L32

<a id="m-buttonvisibility-15"></a>

### `ButtonVisibility`

```csharp
public Visibility ButtonVisibility { get; }
```

`Components/UITreeView.Loading.cs` L33

Local names in the expression or body  
[`IsAuxiliary`](TreeContinuationData.md#m-isauxiliary-4) · [`ErrorMessage`](TreeContinuationData.md#m-errormessage-5) · [`Loading`](TreeContinuationData.md#m-loading-17)

Expression  `Loading || ErrorMessage != null || IsAuxiliary ? Visibility.Collapsed : Visibility.Visible`

<a id="m-progressvisibility-16"></a>

### `ProgressVisibility`

```csharp
public Visibility ProgressVisibility { get; }
```

`Components/UITreeView.Loading.cs` L34

Local names in the expression or body  
[`Loading`](TreeContinuationData.md#m-loading-17)

Expression  `Loading ? Visibility.Visible : Visibility.Collapsed`

<a id="m-loading-17"></a>

### `Loading`

```csharp
public bool Loading { get; private set; }
```

`Components/UITreeView.Loading.cs` L35

<a id="m-isindeterminate-18"></a>

### `IsIndeterminate`

```csharp
public bool IsIndeterminate { get; private set; }
```

`Components/UITreeView.Loading.cs` L36

<a id="m-value-19"></a>

### `Value`

```csharp
public double Value { get; private set; }
```

`Components/UITreeView.Loading.cs` L37

<a id="m-token-1"></a>

### `Token`

```csharp
internal object? Token
```

`Components/UITreeView.Loading.cs` L15

<a id="m-retrykind-2"></a>

### `RetryKind`

```csharp
internal TreeRetryKind RetryKind
```

`Components/UITreeView.Loading.cs` L16

<a id="m-target-3"></a>

### `Target`

```csharp
internal TreeViewNode? Target
```

`Components/UITreeView.Loading.cs` L17

<a id="m-isauxiliary-4"></a>

### `IsAuxiliary`

```csharp
internal bool IsAuxiliary
```

`Components/UITreeView.Loading.cs` L18

<a id="m-seterror-7"></a>

### `SetError`

```csharp
internal void SetError(string message)
```

`Components/UITreeView.Loading.cs` L21–25

Local names in the expression or body  
[`ErrorMessage`](TreeContinuationData.md#m-errormessage-5) · [`PropertyChanged`](TreeContinuationData.md#m-propertychanged-14) · [`Loading`](TreeContinuationData.md#m-loading-17)

<a id="m-styles-9"></a>

### `_styles`

```csharp
private readonly TreeInfrastructureStyles _styles
```

`Components/UITreeView.Loading.cs` L27

<a id="m-treecontinuationdata-10"></a>

### `TreeContinuationData`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
internal TreeContinuationData(ICommand command, TreeInfrastructureStyles styles)
```

`Components/UITreeView.Loading.cs` L28

Local names in the expression or body  
[`Command`](TreeContinuationData.md#m-command-8) · [`_styles`](TreeContinuationData.md#m-styles-9)

<a id="m-setloading-20"></a>

### `SetLoading`

```csharp
internal void SetLoading(bool loading)
```

`Components/UITreeView.Loading.cs` L38–42

Local names in the expression or body  
[`ErrorMessage`](TreeContinuationData.md#m-errormessage-5) · [`PropertyChanged`](TreeContinuationData.md#m-propertychanged-14) · [`Loading`](TreeContinuationData.md#m-loading-17) · [`IsIndeterminate`](TreeContinuationData.md#m-isindeterminate-18) · [`Value`](TreeContinuationData.md#m-value-19)

<a id="m-report-21"></a>

### `Report`

```csharp
internal void Report(double value)
```

`Components/UITreeView.Loading.cs` L43–48

Local names in the expression or body  
[`PropertyChanged`](TreeContinuationData.md#m-propertychanged-14) · [`Loading`](TreeContinuationData.md#m-loading-17) · [`IsIndeterminate`](TreeContinuationData.md#m-isindeterminate-18) · [`Value`](TreeContinuationData.md#m-value-19)
