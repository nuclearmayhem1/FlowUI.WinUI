# `LogicalErrorPolicy`

[Index](../Index.md) · [All types](../Glossary.md) · [Compose, name and replace](../topics/composition.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Maps a recoverable composition failure to an error representation or omission.

## Declaration

```csharp
public static class LogicalErrorPolicy
```

`Core/LogicalErrorPolicy.cs` L6–40

**Types named in signatures**  
[`LogicalErrorMode`](LogicalErrorMode.md) · [`UIElement`](UIElement.md)

## Members

**Public and protected**  
[`ErrorMode`](LogicalErrorPolicy.md#m-errormode-1) · [`Resolve`](LogicalErrorPolicy.md#m-resolve-2)

<a id="m-errormode-1"></a>

### `ErrorMode`

Controls the presentation of recoverable logical failures. Structural contract violations may propagate.

```csharp
public static LogicalErrorMode ErrorMode { get; set; }
```

`Core/LogicalErrorPolicy.cs` L8–9

<a id="m-resolve-2"></a>

### `Resolve`

```csharp
public static UIElement? Resolve( string title, Exception exception, string? name = null)
```

`Core/LogicalErrorPolicy.cs` L11–39

Direct throws in source include `ArgumentOutOfRangeException`.

Local names in the expression or body  
[`ErrorMode`](LogicalErrorPolicy.md#m-errormode-1)
