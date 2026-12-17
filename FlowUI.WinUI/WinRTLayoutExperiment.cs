using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using Windows.Foundation;
using System.Numerics;
using Microsoft.UI.Xaml.Hosting;
using Microsoft.UI.Xaml.Media;

internal static class WinRTLayoutExperiment
{
    public static void Run()
    {
        var assembly = typeof(StackPanel).Assembly;

        Debug.WriteLine($"Assembly: {assembly.FullName}");

        foreach (var type in assembly.GetTypes())
        {
            if (!IsRelevant(type))
                continue;

            Debug.WriteLine($"\n{type.FullName}");
            Debug.WriteLine($"GUID: {type.GUID}");

            const BindingFlags flags =
                BindingFlags.Public |
                BindingFlags.NonPublic |
                BindingFlags.Instance |
                BindingFlags.Static |
                BindingFlags.DeclaredOnly;

            foreach (var method in type.GetMethods(flags))
                Debug.WriteLine($"    {method}");

            foreach (var field in type.GetFields(flags))
                Debug.WriteLine($"    {field}");
        }
    }

    private static bool IsRelevant(Type type)
    {
        var name = type.FullName ?? "";

        return name.Contains("IStackPanelFactory")
            || name.Contains("IFrameworkElementOverrides")
            || name.Contains("IUIElementOverrides");
    }

    public static void Inspect(StackPanel panel)
    {
        var native = ((WinRT.IWinRTObject)panel).NativeObject;

        Debug.WriteLine(
            $"Native pointer: 0x{native.ThisPtr.ToInt64():X}");

        Debug.WriteLine(
            $"Reference type: {native.GetType().FullName}");
    }

    public static void TryDisplacement()
    {
        try
        {
            var panel = new StackPanel
            {
                Width = 120,
                Height = 80,
                Translation = new Vector3(10, 20, 0),
                RenderTransform = new TranslateTransform
                {
                    X = 5,
                    Y = 8
                }
            };

            var parent = new Grid();
            parent.Children.Add(panel);

            var visual =
                ElementCompositionPreview.GetElementVisual(panel);

            void Layout(double width, double height)
            {
                parent.InvalidateMeasure();
                panel.InvalidateMeasure();

                parent.Measure(new Size(width, height));
                parent.Arrange(new Rect(0, 0, width, height));
            }

            void Dump(string stage)
            {
                Debug.WriteLine($"\n[DISPLACEMENT] {stage}");

                Debug.WriteLine(
                    $"Native translation: {panel.Translation}");

                Debug.WriteLine(
                    $"Visual offset: {visual.Offset}");

                Debug.WriteLine(
                    $"Visual matrix: {visual.TransformMatrix}");

                if (panel.RenderTransform is TranslateTransform transform)
                {
                    Debug.WriteLine(
                        $"RenderTransform: {transform.X}, {transform.Y}");
                }

                Debug.WriteLine(
                    $"Actual bounds: " +
                    panel.TransformToVisual(parent).TransformBounds(
                        new Rect(
                            0, 0,
                            panel.ActualWidth,
                            panel.ActualHeight)));
            }

            Layout(300, 200);
            Dump("BASELINE");

            var original = visual.TransformMatrix;

            var displacement =
                Matrix4x4.CreateTranslation(50, -30, 0);

            visual.TransformMatrix = original * displacement;

            Dump("DISPLACED");

            Layout(400, 300);
            Dump("AFTER RELAYOUT");

            panel.Translation = new Vector3(25, 35, 0);
            Dump("AFTER NATIVE TRANSLATION CHANGE");

            ((TranslateTransform)panel.RenderTransform).X = 15;
            Dump("AFTER NATIVE TRANSFORM CHANGE");

            visual.TransformMatrix = original;

            Dump("RESTORED");

            Layout(300, 200);
            Dump("AFTER FINAL RELAYOUT");
        }
        catch (Exception exception)
        {
            Debug.WriteLine("[DISPLACEMENT FAILED]");
            Debug.WriteLine(exception.ToString());
        }
    }

    public static void TryComposition()
    {
        try
        {
            var assembly = typeof(StackPanel).Assembly;

            var overrideInterface = assembly.GetType(
                "Microsoft.UI.Xaml.IFrameworkElementOverrides",
                throwOnError: true)!;

            var outer = DispatchProxy.Create(
                overrideInterface,
                typeof(LayoutOverrideProxy));

            var controller = (LayoutOverrideProxy)outer;

            controller.Measure = available =>
            {
                Debug.WriteLine(
                    $"[INTERCEPTED MEASURE] {available}");

                var natural = controller.InvokeOriginal(
                    "MeasureOverride", available);

                Debug.WriteLine(
                    $"[ORIGINAL MEASURE] {natural}");

                var contribution = new Size(
    natural.Width,
    natural.Height / 2);

                Debug.WriteLine(
                    $"[REPORTED MEASURE] {contribution}");

                return contribution;
            };

            controller.Arrange = final =>
            {
                Debug.WriteLine(
                    $"[INTERCEPTED ARRANGE] {final}");

                var effective = new Size(final.Width, 80);

                Debug.WriteLine(
                    $"[EFFECTIVE ARRANGE] {effective}");

                var arranged = controller.InvokeOriginal(
                    "ArrangeOverride", effective);

                Debug.WriteLine(
                    $"[ORIGINAL ARRANGE] {arranged}");

                return arranged;
            };

            Debug.WriteLine(
                $"[COMPOSITION] Controller created: {outer.GetType()}");

            var factoryInterface = assembly.GetType(
                "Microsoft.UI.Xaml.Controls.IStackPanelFactory",
                throwOnError: true)!;

            var factoryReference = WinRT.ActivationFactory.Get(
                "Microsoft.UI.Xaml.Controls.StackPanel",
                factoryInterface.GUID);

            Debug.WriteLine(
                "[COMPOSITION] Activation factory acquired.");

            var factoryMethods = assembly.GetType(
    "Microsoft.UI.Xaml.Controls.StackPanel+_IStackPanelFactoryMethods",
    throwOnError: true)!;

            var createInstance = factoryMethods.GetMethod(
                "CreateInstance",
                BindingFlags.Static |
                BindingFlags.Public |
                BindingFlags.NonPublic)!;

            object?[] arguments =
            {
    factoryReference,
    outer,
    IntPtr.Zero
};

            var instancePointer = IntPtr.Zero;
            var innerPointer = IntPtr.Zero;

            try
            {
                instancePointer = (IntPtr)createInstance.Invoke(
                    null,
                    arguments)!;

                innerPointer = (IntPtr)arguments[2]!;

                controller.Inner = innerPointer;

                Debug.WriteLine(
                    $"[COMPOSITION] Instance: 0x{instancePointer.ToInt64():X}");

                Debug.WriteLine(
                    $"[COMPOSITION] Inner: 0x{innerPointer.ToInt64():X}");

                Debug.WriteLine(
                    "[COMPOSITION] Raw activation completed.");
                var interfaces = new[]
{
    "Microsoft.UI.Xaml.Controls.IStackPanel",
    "Microsoft.UI.Xaml.Controls.IPanel",
    "Microsoft.UI.Xaml.IFrameworkElement",
    "Microsoft.UI.Xaml.IUIElement",
    "Microsoft.UI.Xaml.IFrameworkElementOverrides",
    "Microsoft.UI.Xaml.IUIElementOverrides"
};

                foreach (var name in interfaces)
                {
                    var type = assembly.GetType(name);

                    if (type == null)
                    {
                        Debug.WriteLine($"[QI] Type unavailable: {name}");
                        continue;
                    }

                    ProbeInterface(
                        $"Instance / {type.Name}",
                        instancePointer,
                        type.GUID);

                    ProbeInterface(
                        $"Inner / {type.Name}",
                        innerPointer,
                        type.GUID);
                }
                var unknown = new Guid(
    "00000000-0000-0000-C000-000000000046");

                ProbeInterface(
                    "Instance / IUnknown",
                    instancePointer,
                    unknown);

                ProbeInterface(
                    "Inner / IUnknown",
                    innerPointer,
                    unknown);

                Debug.WriteLine("[PROJECTION] Attempting managed projection.");

                var panel = WinRT.MarshalInspectable<StackPanel>
                    .FromAbi(instancePointer);

                Debug.WriteLine($"[PROJECTION] Type: {panel.GetType().FullName}");

                panel.Orientation = Orientation.Vertical;

                panel.Children.Add(new Border
                {
                    Width = 120,
                    Height = 40
                });

                panel.Children.Add(new Border
                {
                    Width = 80,
                    Height = 30
                });

                panel.Spacing = 10;

                Debug.WriteLine($"[PROJECTION] Children: {panel.Children.Count}");

                Debug.WriteLine("[LAYOUT] Invoking Measure.");

                var baseline = new StackPanel
                {
                    Orientation = Orientation.Vertical,
                    Spacing = 10
                };

                baseline.Children.Add(new Border
                {
                    Width = 120,
                    Height = 40
                });

                baseline.Children.Add(new Border
                {
                    Width = 80,
                    Height = 30
                });

                baseline.Measure(new Size(300, 200));

                Debug.WriteLine(
                    $"[BASELINE] DesiredSize: {baseline.DesiredSize}");

                var sibling = new Border
                {
                    Width = 120,
                    Height = 40
                };

                var parent = new StackPanel
                {
                    Orientation = Orientation.Vertical
                };

                parent.Children.Add(panel);
                parent.Children.Add(sibling);

                parent.Measure(new Size(300, 200));

                Debug.WriteLine(
                    $"[PANEL] DesiredSize: {panel.DesiredSize}");

                Debug.WriteLine(
                    $"[PARENT] DesiredSize: {parent.DesiredSize}");

                parent.Arrange(new Rect(0, 0, 300, 200));

                Debug.WriteLine(
                    $"[PANEL] ActualHeight: {panel.ActualHeight}");

                Debug.WriteLine(
                    $"[PANEL] Slot: " +
                    Microsoft.UI.Xaml.Controls.Primitives
                        .LayoutInformation.GetLayoutSlot(panel));

                Debug.WriteLine(
                    $"[SIBLING] Slot: " +
                    Microsoft.UI.Xaml.Controls.Primitives
                        .LayoutInformation.GetLayoutSlot(sibling));

                Debug.WriteLine("[LAYOUT] Arrange completed.");

                GC.KeepAlive(panel);
                GC.KeepAlive(controller);
            }
            finally
            {
                controller.Inner = IntPtr.Zero;
                if (instancePointer != IntPtr.Zero)
                    System.Runtime.InteropServices.Marshal.Release(instancePointer);

                if (innerPointer != IntPtr.Zero)
                    System.Runtime.InteropServices.Marshal.Release(innerPointer);

                GC.KeepAlive(outer);
                GC.KeepAlive(factoryReference);
            }
        }
        catch (Exception exception)
        {
            Debug.WriteLine("[COMPOSITION FAILED]");
            Debug.WriteLine(exception.ToString());
        }
    }

    private static void ProbeInterface(
    string name,
    IntPtr instance,
    Guid iid)
    {
        var result = Marshal.QueryInterface(
            instance,
            ref iid,
            out var pointer);

        Debug.WriteLine(
            $"[QI] {name}: 0x{result:X8}, Pointer: 0x{pointer.ToInt64():X}");

        if (result >= 0 && pointer != IntPtr.Zero)
            Marshal.Release(pointer);
    }

}

public class LayoutOverrideProxy : DispatchProxy, ICustomQueryInterface
{
    public Func<Size, Size>? Measure { get; set; }
    public Func<Size, Size>? Arrange { get; set; }

    public Size InvokeOriginal(string methodName, Size size)
    {
        if (Inner == IntPtr.Zero)
            throw new InvalidOperationException(
                "The native inner instance is unavailable.");

        var iid = new Guid(
            "FFC6FD98-F38C-5904-9CE4-97A3427CF4BA");

        var result = Marshal.QueryInterface(
            Inner, ref iid, out var pointer);

        Marshal.ThrowExceptionForHR(result);

        try
        {
            using var reference =
                WinRT.ObjectReference<
                    WinRT.Interop.IUnknownVftbl>.FromAbi(pointer);

            var methods = typeof(StackPanel).Assembly.GetType(
                "ABI.Microsoft.UI.Xaml.IFrameworkElementOverridesMethods",
                throwOnError: true)!;

            var method = methods.GetMethod(
                methodName,
                BindingFlags.Static |
                BindingFlags.Public |
                BindingFlags.NonPublic)!;

            return (Size)method.Invoke(
                null,
                new object?[] { reference, size })!;
        }
        finally
        {
            Marshal.Release(pointer);
        }
    }

    protected override object? Invoke(
        MethodInfo? targetMethod,
        object?[]? args)
    {
        Debug.WriteLine(
            $"[WinRT Override] {targetMethod?.Name}");

        return targetMethod?.Name switch
        {
            "MeasureOverride" => Measure!((Size)args![0]!),
            "ArrangeOverride" => Arrange!((Size)args![0]!),
            "OnApplyTemplate" => null,
            "GoToElementStateCore" => false,

            _ => throw new NotSupportedException(
                targetMethod?.Name)
        };
    }
    public IntPtr Inner { get; set; }

    public CustomQueryInterfaceResult GetInterface(
        ref Guid iid,
        out IntPtr pointer)
    {
        pointer = IntPtr.Zero;

        Debug.WriteLine($"[CUSTOM QI] {iid}");

        if (Inner == IntPtr.Zero)
            return CustomQueryInterfaceResult.NotHandled;

        if (iid == new Guid("00000000-0000-0000-C000-000000000046") ||
            iid == new Guid("AF86E2E0-B12D-4C6A-9C5A-D7AA65101E90") ||
            iid == new Guid("FFC6FD98-F38C-5904-9CE4-97A3427CF4BA"))
        {
            return CustomQueryInterfaceResult.NotHandled;
        }

        var result = Marshal.QueryInterface(
            Inner,
            ref iid,
            out pointer);

        Debug.WriteLine(
            $"[FORWARDED QI] {iid}: 0x{result:X8}");

        return result >= 0 && pointer != IntPtr.Zero
            ? CustomQueryInterfaceResult.Handled
            : CustomQueryInterfaceResult.NotHandled;
    }
}