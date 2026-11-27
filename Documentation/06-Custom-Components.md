# Custom components

[Documentation index](README.md)

A custom component exposes logical properties and translates them into native controls. Use Component for leaves and ContainerComponent for child hosts. The self type must match the actual component type.

## A reusable counter

```csharp
using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using FlowElement = FlowUI.WinUI.Core.UIElement;

public sealed class UICounter : Component<UICounter, Button>
{
    public UIProperty<int> Count { get; }

    public UICounter(int count = 0, string? name = null) : base(name)
        => Count = Property(nameof(Count), count);

    protected override Button Create() => new();

    protected override void Configure(ComponentContext<Button> context)
        => context.Bind(Count, (native, value) => native.Content = $"Count: {value}");

    protected override void Connect(ComponentContext<Button> context)
    {
        RoutedEventHandler handler = (_, _) => Count.Value++;
        context.Subscribe(() => context.Native.Click += handler,
                          () => context.Native.Click -= handler);
    }

    protected override FlowElement CreateClone() => new UICounter(Count.Value);
}
```

Create returns a fresh native control. Configure binds logical state to native properties. Connect attaches events after initial presentation. Subscribe registers matching cleanup, so unmounting releases the native handler. CreateClone returns a fresh logical instance of the exact same type; the framework copies common declarations.

Property accepts optional validation, coercion and change callbacks. Bind accepts properties owned by this component, applies the initial value immediately and follows changes. React tracks shared or logical state. IsSynchronizing is useful for suppressing native event feedback during binding updates. OnCleanup registers additional per-mount cleanup. Do not retain a context after its native lifetime ends.

## Custom child hosts

```csharp
public sealed class UIHorizontal : ContainerComponent<UIHorizontal, StackPanel>
{
    public UIHorizontal(string? name = null) : base(name) { }
    protected override StackPanel Create() => new() { Orientation = Orientation.Horizontal };
    protected override IChildHost CreateChildHost(StackPanel native) => ChildHost.Panel(native);
    protected override FlowElement CreateClone() => new UIHorizontal();
}
```

ChildHost.Panel adapts a panel whose children are exclusively framework-managed. For other native layouts implement IChildHost with Insert(int, FrameworkElement) and Remove(FrameworkElement). The index refers to represented children, not every logical child. Do not render children manually in Configure or copy children inside CreateClone.

Keep persistent logical state separate from per-mount native resources. If your component does not implement cloning, cloning it throws NotSupportedException. Avoid callbacks that accidentally retain the original component when cloning.

Next: [Windows and lifecycle](07-Windows-and-Lifecycle.md).
