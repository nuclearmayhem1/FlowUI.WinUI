using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml.Controls;

namespace FlowUI.WinUI.Components;

public class UIError : Component<UIError, InfoBar>
{
    private readonly UIProperty<string> _title;
    public string Title
    {
        get => _title.Value;
        set => _title.Value = value;
    }

    private readonly UIProperty<string> _message;
    public string Message
    {
        get => _message.Value;
        set => _message.Value = value;
    }

    private readonly UIProperty<bool> _isClosable;
    public bool IsClosable
    {
        get => _isClosable.Value;
        set => _isClosable.Value = value;
    }

    public UIError(
        string title = "Error",
        string message = "",
        string? name = null)
        : base(name)
    {
        _title = Property(nameof(Title), title);
        _message = Property(nameof(Message), message);
        _isClosable = Property(nameof(IsClosable), false);
    }

    protected override InfoBar Create()
        => ComponentPipeline.CreateNative<InfoBar>(native =>
        {
            native.IsOpen = true;
            native.Severity = InfoBarSeverity.Error;
        });

    protected override void Configure(ComponentContext<InfoBar> context)
    {
        context.Bind(_title, (native, value) => native.Title = value);
        context.Bind(_message, (native, value) => native.Message = value);
        context.Bind(_isClosable, (native, value) => native.IsClosable = value);
    }

    protected override UIElement CreateClone() =>
        new UIError(Title, Message)
        {
            IsClosable = IsClosable
        };
}