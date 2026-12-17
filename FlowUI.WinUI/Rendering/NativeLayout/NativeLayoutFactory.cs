using Microsoft.UI.Xaml;
using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Windows.Foundation;
using System.Runtime.CompilerServices;
using System.Collections.Concurrent;

namespace FlowUI.WinUI.Rendering;

// Legacy composable activation is used only when the projected type lacks
// a public parameterless constructor. Layout interception is independent of it.
internal static class NativeLayoutFactory
{
    private static readonly Assembly NativeAssembly =
        typeof(FrameworkElement).Assembly;

    private static readonly Type OverrideInterface =
        NativeAssembly.GetType(
            "Microsoft.UI.Xaml.IFrameworkElementOverrides",
            throwOnError: true)!;

    private static readonly ConditionalWeakTable<
    FrameworkElement,
    NativeLayoutController> Controllers = new();

    // Cache activation metadata by concrete native type; activation references
    // themselves are obtained on the calling UI thread.
    private static class Activation<TNative> where TNative : FrameworkElement
    {
        internal static readonly Guid FactoryId;
        internal static readonly MethodInfo? CreateInstance;

        static Activation()
        {
            var nativeType = typeof(TNative);

            // The ABI aggregation path is only established for WinUI's
            // own projected native types. Managed/custom controls keep
            // their normal constructors and layout overrides.
            if (nativeType.Assembly != NativeAssembly || nativeType.IsAbstract)
                return;

            var factory = NativeAssembly.GetType(
                $"{nativeType.Namespace}.I{nativeType.Name}Factory");

            if (factory == null)
                return;

            var method = nativeType.GetNestedType(
                    $"_I{nativeType.Name}FactoryMethods",
                    BindingFlags.Public | BindingFlags.NonPublic)
                ?.GetMethod(
                    "CreateInstance",
                    BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic,
                    binder: null,
                    types: new[]
                    {
                        typeof(WinRT.IObjectReference),
                        typeof(object),
                        typeof(IntPtr).MakeByRefType()
                    },
                    modifiers: null);

            if (method == null || method.ReturnType != typeof(IntPtr) ||
                factory.GUID == Guid.Empty)
                return;

            FactoryId = factory.GUID;
            CreateInstance = method;
        }
    }

    internal static bool Supports<TNative>()
        where TNative : FrameworkElement
        => Activation<TNative>.CreateInstance != null;

    internal static void Diagnose<TNative>()
    where TNative : FrameworkElement
    {
        var type = typeof(TNative);

        const BindingFlags flags =
            BindingFlags.Public |
            BindingFlags.NonPublic |
            BindingFlags.Static |
            BindingFlags.Instance;

        void Log(string text)
            => System.Diagnostics.Debug.WriteLine(text);

        Log($"\n=== NATIVE ACTIVATION: {type.FullName} ===");
        Log($"Assembly: {type.Assembly.GetName().Name}");
        Log($"WinUI assembly: {type.Assembly == NativeAssembly}");
        Log($"Sealed: {type.IsSealed}");
        Log($"Abstract: {type.IsAbstract}");
        Log($"Supported: {Supports<TNative>()}");

        for (Type? current = type;
             current != null;
             current = current.BaseType)
        {
            Log($"\nType: {current.FullName}");

            var factory = current.Assembly.GetType(
                $"{current.Namespace}.I{current.Name}Factory");

            Log($"Factory: {factory?.FullName ?? "None"}");

            foreach (var nested in current.GetNestedTypes(flags))
            {
                if (!nested.Name.Contains("Factory"))
                    continue;

                Log($"Factory methods: {nested.FullName}");

                foreach (var method in nested.GetMethods(flags))
                    if (method.Name.Contains("CreateInstance"))
                        Log($"  {method}");
            }

            foreach (var method in current.GetMethods(
                flags | BindingFlags.DeclaredOnly))
            {
                if (method.Name is not
                    ("MeasureOverride" or "ArrangeOverride"))
                    continue;

                Log($"Layout: {method}");
                Log($"  Virtual: {method.IsVirtual}");
                Log($"  Final: {method.IsFinal}");
                Log($"  Protected: {method.IsFamily}");
            }

            if (current == typeof(FrameworkElement))
                break;
        }
    }

    public static TNative Create<TNative>(
        Func<Size, Func<Size, Size>, Size>? measure = null,
        Func<Size, Func<Size, Size>, Size>? arrange = null)
        where TNative : FrameworkElement
    {
        return Create<TNative>(
            out _,
            measure,
            arrange);
    }

    public static TNative Create<TNative>(
        out NativeLayoutController controller,
        Func<Size, Func<Size, Size>, Size>? measure = null,
        Func<Size, Func<Size, Size>, Size>? arrange = null)
        where TNative : FrameworkElement
    {
        var nativeType = typeof(TNative);
        var createInstance = Activation<TNative>.CreateInstance
            ?? throw new NotSupportedException(
                $"Composable native layout activation is unavailable for {nativeType}.");
        using var factoryReference = WinRT.ActivationFactory.Get(
            nativeType.FullName!, Activation<TNative>.FactoryId);

        var outer = DispatchProxy.Create(
            OverrideInterface,
            typeof(NativeLayoutController<TNative>));

        var proxyType = outer.GetType();

        ProxyAssemblies.TryAdd(
            proxyType.Assembly.FullName!,
            proxyType.Assembly);

        RuntimeClassNames.TryAdd(
            proxyType,
            typeof(TNative).FullName!);

        controller = (NativeLayoutController)outer;

        controller.Measure = measure;
        controller.Arrange = arrange;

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

            controller.Initialize(innerPointer);

            // Transfer ownership to the controller.
            innerPointer = IntPtr.Zero;

            var native = WinRT.MarshalInspectable<TNative>
    .FromAbi(instancePointer)
    ?? throw new InvalidOperationException(
        $"Native projection failed for {nativeType}.");

            Controllers.Add(native, controller);

            controller.RegisterIdentities(native);

            WinUIRenderer.RegisterNativeCleanup(
                native, controller.ReleaseIdentities);

            return native;
        }
        catch
        {
            try
            {
                controller.ReleaseIdentities();
            }
            finally
            {
                controller.ReleaseInner();
            }

            throw;
        }
        finally
        {
            if (instancePointer != IntPtr.Zero)
                Marshal.Release(instancePointer);

            if (innerPointer != IntPtr.Zero)
                Marshal.Release(innerPointer);

            GC.KeepAlive(outer);
        }
    }

    internal static NativeLayoutController? GetController(
        FrameworkElement native)
    {
        if (Controllers.TryGetValue(native, out var controller))
            return controller;

        var identity = NativeIdentityResolver.AcquireIdentity(native);

        try
        {
            return NativeIdentityResolver.ResolveAlias(identity);
        }
        finally
        {
            if (identity != IntPtr.Zero)
                Marshal.Release(identity);
        }
    }

    internal static void Disconnect(FrameworkElement native)
        => GetController(native)?.Disconnect();

    static NativeLayoutFactory()
    {
        WinRT.ComWrappersSupport.RegisterTypeRuntimeClassNameLookup(
            type => RuntimeClassNames.TryGetValue(type, out var name)
                ? name
                : null!);

        AppDomain.CurrentDomain.AssemblyResolve += (_, args) =>
            ProxyAssemblies.TryGetValue(args.Name, out var assembly)
                ? assembly
                : null;
    }

    private static readonly ConcurrentDictionary<Type, string>
    RuntimeClassNames = new();

    private static readonly ConcurrentDictionary<string, Assembly>
    ProxyAssemblies = new();

}