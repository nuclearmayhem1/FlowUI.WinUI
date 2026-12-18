# `UIGridMemberStructure`

[Index](../Index.md) · [All types](../Glossary.md) · [Size and arrange elements](../topics/layout.md) · [Source map](../SourceMap.md)

**Implementation detail** · `FlowUI.WinUI.Core.Component` · record

Structural occupancy data for a distinct grid participant.

## Declaration

```csharp
internal readonly record struct UIGridMemberStructure( int Row, int Column, int RowSpan, int ColumnSpan)
```

`Core/Component/UIGridMemberStructure.cs` L3–11

## Members

**Implementation**  
[`RowEnd`](UIGridMemberStructure.md#m-rowend-1) · [`ColumnEnd`](UIGridMemberStructure.md#m-columnend-2)

<a id="m-rowend-1"></a>

### `RowEnd`

```csharp
public int RowEnd { get; }
```

`Core/Component/UIGridMemberStructure.cs` L9

Expression  `Row + RowSpan`

<a id="m-columnend-2"></a>

### `ColumnEnd`

```csharp
public int ColumnEnd { get; }
```

`Core/Component/UIGridMemberStructure.cs` L10

Expression  `Column + ColumnSpan`
