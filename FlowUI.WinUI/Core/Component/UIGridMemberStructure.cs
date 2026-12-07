namespace FlowUI.WinUI.Core.Component;

internal readonly record struct UIGridMemberStructure(
    int Row,
    int Column,
    int RowSpan,
    int ColumnSpan)
{
    public int RowEnd => Row + RowSpan;
    public int ColumnEnd => Column + ColumnSpan;
}