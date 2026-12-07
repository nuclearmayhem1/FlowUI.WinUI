
using System;

namespace FlowUI.WinUI.Core.Component.Collection;

internal sealed class CollectionSourceSlot
{
    private readonly Func<object?> _read;
    private readonly Action<object?> _write;

    internal CollectionSourceSlot(
        Func<object?> read,
        Action<object?> write)
    {
        _read = read;
        _write = write;
    }

    internal object? Read() => _read();

    internal void Write(object? value) => _write(value);
}
