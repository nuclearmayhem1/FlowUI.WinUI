# Extending FlowUI

Start with a function when all you need is a repeated layout. Prefer UI<T> for a native leaf that has no special lifecycle. Move to Component when the declaration must own properties, translate events or control private content. Choose ContainerComponent when callers compose children.

## A two-way component

```csharp
using System;
using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml.Controls;

public sealed class ArmedSwitch : Component<ArmedSwitch, ToggleSwitch>
{
    public UIProperty<bool> Armed { get; }
    public Action<bool>? Changed { get; set; }

    public ArmedSwitch(bool armed = false, string? name = null) : base(name)
        => Armed = Property(nameof(Armed), armed);

    protected override void Configure(ComponentContext<ToggleSwitch> c)
        => c.Bind(Armed, (control, value) => control.IsOn = value);

    protected override void Connect(ComponentContext<ToggleSwitch> c)
    {
        void Toggle(object sender, Microsoft.UI.Xaml.RoutedEventArgs args)
        {
            if (c.IsSynchronizing || Armed.Value == c.Native.IsOn) return;
            Armed.Value = c.Native.IsOn;
            Changed?.Invoke(Armed.Value);
        }
        c.Subscribe(() => c.Native.Toggled += Toggle,
                    () => c.Native.Toggled -= Toggle);
    }

    protected override UIElement CreateClone()
        => new ArmedSwitch(Armed.Value) { Changed = Changed };
}
```

Bind applies the initial value immediately and listens to exactly one owned property. React reruns a callback when its observed inputs change. IsSynchronizing covers Bind writes. Guard other feedback paths separately. Configure precedes user native configuration. Connect runs afterward. If a user also configures IsOn in Native, two independent writers can disagree. Give each native property a single owner.

## A container

```csharp
using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml.Controls;

public sealed class Toolbar : ContainerComponent<Toolbar, StackPanel>
{
    public Toolbar(string? name = null) : base(name) { }

    protected override IChildHost CreateChildHost(StackPanel native)
        => ChildHost.Panel(native);

    protected override void Configure(ComponentContext<StackPanel> c)
    {
        c.Native.Orientation = Orientation.Horizontal;
        c.Native.Spacing = 6;
    }

    protected override UIElement CreateClone() => new Toolbar();
}
```

The renderer inserts eligible children into the host and owns their order. Use IChildHost's logical-aware overloads if slots depend on the child identity. A custom host must implement Insert and Remove, and should verify Move recovery. Do not populate the cloned child list twice.

## A private subroot

A component with a single presentation can acquire a private root. The owner must authorize it before mounting. Keep the logical relationship across remounts. The example holds fixed content built separately for each instance.

```csharp
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml.Controls;

public sealed class Notice : Component<Notice, ContentControl>
{
    private readonly UIText message;
    public Notice(string text = "", string? name = null) : base(name)
    {
        message = new UIText(text);
        AcquireSubroot(message);
    }

    protected override void Connect(ComponentContext<ContentControl> c)
    {
        var host = c.MountSubroot(message);
        c.OnCleanup(() => c.Native.Content = null);
        c.Native.Content = host;
    }

    protected override UIElement CreateClone() => new Notice(message.Text.Value);
}
```

Automatic mount cleanup belongs to the owner's rendering session. For early replacement detach the previous native content, unmount it through the owning context, then change logical ownership using ReleaseSubroot or ReplaceSubroot as appropriate. Mount the newly authorized root and provide a recovery path on failure. Study UIField.Rebuild before implementing dynamic replacement. Independent public Mount on an acquired root violates the ownership model.

## Native bindings

```csharp
var input = new FlowUI.WinUI.Components.UI<Microsoft.UI.Xaml.Controls.TextBox>(
    null, new FlowUI.WinUI.Core.Components.NativeBinding<Microsoft.UI.Xaml.Controls.TextBox>(
        "Draft", box => box.Text));
dynamic access = input;
access.Draft.Value = "New draft";
```

Select a direct readable and writable dependency property. Reflection resolves the public static property or field ending in Property. Aliases must be unique and must not collide with existing members. Supply an explicit initial value through the binding constructor when startup direction matters. Check how native initialization affects the value. UI<T> is a leaf even when T is a panel.

## Ship checklist

Use the concrete self type, a public unambiguous shortest constructor with no required arguments, fresh native instances unless deliberately retained, clone state without sharing controls, symmetric cleanup and explicit failure behavior. Exercise a second mount, a failed first mount, a hidden parent and a clone. See [maintenance](../UserMaintain.md).
