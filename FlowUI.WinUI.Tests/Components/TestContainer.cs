using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml.Controls;

namespace FlowUI.WinUI.Tests.Components;

public sealed class TestContainer
    : ContainerComponent<TestContainer, Border>
{
    public UIProperty<double> Spacing { get; }

    public TestContainer(double spacing = 8, string? name = null)
        : base(name)
    {
        Spacing = Property(nameof(Spacing), spacing);
    }

    protected override Border Create() => new();

    protected override IChildHost CreateChildHost(Border native)
    {
        var panel = new StackPanel();

        native.Child = panel;

        return ChildHost.Panel(panel);
    }

    protected override void Configure(ComponentContext<Border> context)
    {
        context.Bind(Spacing, (native, value) =>
        {
            ((StackPanel)native.Child).Spacing = value;
        });
    }
}