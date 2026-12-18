# `LogicalContractException`

[Index](../Index.md) · [All types](../Glossary.md) · [Compose, name and replace](../topics/composition.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Structural or ownership contract violation. Diagnose the invalid operation before retrying.

## Declaration

```csharp
public sealed class LogicalContractException : InvalidOperationException
```

`Core/LogicalContractException.cs` L6–30

## Members

**Public and protected**  
[`LogicalContractException`](LogicalContractException.md#m-logicalcontractexception-1)

**Implementation**  
[`IsPresent`](LogicalContractException.md#m-ispresent-2)

<a id="m-logicalcontractexception-1"></a>

### `LogicalContractException`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public LogicalContractException(string message) : base(message)
```

`Core/LogicalContractException.cs` L9–11

<a id="m-ispresent-2"></a>

### `IsPresent`

```csharp
internal static bool IsPresent(Exception exception)
```

`Core/LogicalContractException.cs` L13–29

Local names in the expression or body  
[`LogicalContractException`](LogicalContractException.md#m-logicalcontractexception-1)
