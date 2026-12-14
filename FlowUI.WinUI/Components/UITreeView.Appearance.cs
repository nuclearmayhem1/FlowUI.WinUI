using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace FlowUI.WinUI.Components;

public partial class UITreeView
{
    public string? LoadMoreTag { get; set; } = "LoadMore";
    public string? LoadingTag { get; set; } = "Loading";
    public string? ErrorTag { get; set; } = "Error";

    public string? FolderClosedTag { get; set; } = "FolderClosed";
    public string? FolderOpenTag { get; set; } = "FolderOpen";
    public string? FileTag { get; set; } = "File";
    public string? ItemNameTag { get; set; } = "ItemName";
    public string? RetryTag { get; set; } = "Retry";

    private readonly TreeInfrastructureStyles _infrastructureStyles = new();

    private void PrepareInfrastructureStyles()
    {
        var stylesheet = ResolveStylesheet();
        _infrastructureStyles.FolderClosed = stylesheet?.PrepareNative<FontIcon>(FolderClosedTag);
        _infrastructureStyles.FolderOpen = stylesheet?.PrepareNative<FontIcon>(FolderOpenTag);
        _infrastructureStyles.File = stylesheet?.PrepareNative<FontIcon>(FileTag);
        _infrastructureStyles.ItemName = stylesheet?.PrepareNative<TextBlock>(ItemNameTag);
        _infrastructureStyles.Retry = stylesheet?.PrepareNative<Button>(RetryTag);

        _infrastructureStyles.LoadMore = stylesheet?.PrepareNative<Button>(LoadMoreTag);
        _infrastructureStyles.Loading = stylesheet?.PrepareNative<ProgressBar>(LoadingTag);
        _infrastructureStyles.Error = stylesheet?.PrepareNative<Border>(ErrorTag);
    }
}

internal sealed class TreeInfrastructureStyles
{
    internal Action<FontIcon>? FolderClosed;
    internal Action<FontIcon>? FolderOpen;
    internal Action<FontIcon>? File;
    internal Action<TextBlock>? ItemName;
    internal Action<Button>? Retry;
    internal Action<Button>? LoadMore;
    internal Action<ProgressBar>? Loading;
    internal Action<Border>? Error;
}
