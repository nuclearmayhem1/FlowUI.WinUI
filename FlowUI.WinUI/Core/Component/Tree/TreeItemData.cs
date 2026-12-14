namespace FlowUI.WinUI.Core;

public class TreeItemData
{
    public string Key { get; set; } = "";
    public string Name { get; set; } = "";
    public bool IsFolder { get; set; }

    internal bool HasBeenOpened { get; set; }
}
