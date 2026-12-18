# `UIWindow`

[Index](../Index.md) · [All types](../Glossary.md) · [Host an application](../topics/hosting.md) · [Source map](../SourceMap.md)

**Public declaration** · `FlowUI.WinUI.Core` · class

Connects one logical root to a native window. Coordinates activation, content replacement and close.

## Declaration

```csharp
public sealed partial class UIWindow
```

```csharp
public sealed partial class UIWindow : DynamicObject
```

`Core/Windows/UIWindow.Overloads.cs` L10–160  
`Core/Windows/UIWindow.cs` L11–612

**Types named in signatures**  
[`ExplicitExpression<TSource, TResult>`](ExplicitExpression-TSource-TResult.md) · [`ExplicitExpression<TSource>`](ExplicitExpression-TSource.md) · [`ReactiveEffect`](ReactiveEffect.md) · [`Stylesheet`](Stylesheet.md) · [`UIApplication`](UIApplication.md) · [`UICollection1D<T>`](UICollection1D-T.md) · [`UICollection2D<T>`](UICollection2D-T.md) · [`UICollection3D<T>`](UICollection3D-T.md) · [`UICollectionEnumerable<T>`](UICollectionEnumerable-T.md) · [`UICollectionList<T>`](UICollectionList-T.md) · [`UICollectionReadOnlyList<T>`](UICollectionReadOnlyList-T.md) · [`UIContainer`](UIContainer.md) · [`UIElement`](UIElement.md) · [`UIIndicator`](UIIndicator.md) · [`UIText`](UIText.md) · [`WindowLayerHost`](WindowLayerHost.md)

## Members

**Public and protected**  
[`Add`](UIWindow.md#m-add-1) · [`Insert`](UIWindow.md#m-insert-2) · [`With`](UIWindow.md#m-with-3) · [`Application`](UIWindow.md#m-application-4) · [`Name`](UIWindow.md#m-name-6) · [`NativeWindow`](UIWindow.md#m-nativewindow-21) · [`IsOpen`](UIWindow.md#m-isopen-22) · [`Root`](UIWindow.md#m-root-25) · [`UIWindow`](UIWindow.md#m-uiwindow-27) · [`Open`](UIWindow.md#m-open-43) · [`Activate`](UIWindow.md#m-activate-45) · [`Close`](UIWindow.md#m-close-46) · [`this[]`](UIWindow.md#m-this-49) · [`Get`](UIWindow.md#m-get-50) · [`TryGetMember`](UIWindow.md#m-trygetmember-51) · [`TrySetMember`](UIWindow.md#m-trysetmember-52) · [`TryInvokeMember`](UIWindow.md#m-tryinvokemember-53)

**Implementation**  
[`_name`](UIWindow.md#m-name-5) · [`NativeOwners`](UIWindow.md#m-nativeowners-7) · [`_nativeWindow`](UIWindow.md#m-nativewindow-8) · [`_mountedContent`](UIWindow.md#m-mountedcontent-9) · [`_layerHost`](UIWindow.md#m-layerhost-10) · [`CurrentLayerHost`](UIWindow.md#m-currentlayerhost-11) · [`EnsureLayerHost`](UIWindow.md#m-ensurelayerhost-12) · [`_dispatcher`](UIWindow.md#m-dispatcher-13) · [`_owningThread`](UIWindow.md#m-owningthread-14) · [`_lifecycleBusy`](UIWindow.md#m-lifecyclebusy-15) · [`VerifyLifecycleIdle`](UIWindow.md#m-verifylifecycleidle-16) · [`ExecuteLifecycle`](UIWindow.md#m-executelifecycle-17) · [`_factory`](UIWindow.md#m-factory-18) · [`_nativeConfigurations`](UIWindow.md#m-nativeconfigurations-19) · [`_nativeEffects`](UIWindow.md#m-nativeeffects-20) · [`HasThreadAffinity`](UIWindow.md#m-hasthreadaffinity-23) · [`_root`](UIWindow.md#m-root-24) · [`SetRoot`](UIWindow.md#m-setroot-26) · [`VerifyAccess`](UIWindow.md#m-verifyaccess-28) · [`_stylesheet`](UIWindow.md#m-stylesheet-29) · [`DeclaredStylesheet`](UIWindow.md#m-declaredstylesheet-30) · [`SetStylesheet`](UIWindow.md#m-setstylesheet-31) · [`ResolveStylesheet`](UIWindow.md#m-resolvestylesheet-32) · [`ValidateStylesheetTransition`](UIWindow.md#m-validatestylesheettransition-33) · [`SetFactory`](UIWindow.md#m-setfactory-34) · [`AddNativeConfiguration`](UIWindow.md#m-addnativeconfiguration-35) · [`ApplyNativeConfigurations`](UIWindow.md#m-applynativeconfigurations-36) · [`ClearNativeEffects`](UIWindow.md#m-clearnativeeffects-37) · [`CloneCore`](UIWindow.md#m-clonecore-38) · [`MountContent`](UIWindow.md#m-mountcontent-39) · [`UnmountContent`](UIWindow.md#m-unmountcontent-40) · [`Attach`](UIWindow.md#m-attach-41) · [`AttachCore`](UIWindow.md#m-attachcore-42) · [`OpenCore`](UIWindow.md#m-opencore-44) · [`NativeWindow_Closed`](UIWindow.md#m-nativewindow-closed-47) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

<a id="m-add-1"></a>

### `Add`

49 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
[OverloadResolutionPriority(7)] public T? Add<T>(T? source) where T : UIElement
```

`Core/Windows/UIWindow.Overloads.cs` L12

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(6)] public UIElement? Add(UIElement? source)
```

`Core/Windows/UIWindow.Overloads.cs` L13

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(0)] public UIElement? Add(object? source)
```

`Core/Windows/UIWindow.Overloads.cs` L14

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIIndicator? Add(bool source)
```

`Core/Windows/UIWindow.Overloads.cs` L15

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(string? source)
```

`Core/Windows/UIWindow.Overloads.cs` L16

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(char source)
```

`Core/Windows/UIWindow.Overloads.cs` L17

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(byte source)
```

`Core/Windows/UIWindow.Overloads.cs` L18

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(sbyte source)
```

`Core/Windows/UIWindow.Overloads.cs` L19

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(short source)
```

`Core/Windows/UIWindow.Overloads.cs` L20

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(ushort source)
```

`Core/Windows/UIWindow.Overloads.cs` L21

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(int source)
```

`Core/Windows/UIWindow.Overloads.cs` L22

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(uint source)
```

`Core/Windows/UIWindow.Overloads.cs` L23

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(long source)
```

`Core/Windows/UIWindow.Overloads.cs` L24

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(ulong source)
```

`Core/Windows/UIWindow.Overloads.cs` L25

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(nint source)
```

`Core/Windows/UIWindow.Overloads.cs` L26

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(nuint source)
```

`Core/Windows/UIWindow.Overloads.cs` L27

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(Half source)
```

`Core/Windows/UIWindow.Overloads.cs` L28

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(float source)
```

`Core/Windows/UIWindow.Overloads.cs` L29

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(double source)
```

`Core/Windows/UIWindow.Overloads.cs` L30

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(decimal source)
```

`Core/Windows/UIWindow.Overloads.cs` L31

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(Int128 source)
```

`Core/Windows/UIWindow.Overloads.cs` L32

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(UInt128 source)
```

`Core/Windows/UIWindow.Overloads.cs` L33

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(BigInteger source)
```

`Core/Windows/UIWindow.Overloads.cs` L34

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(DateTime source)
```

`Core/Windows/UIWindow.Overloads.cs` L35

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(DateTimeOffset source)
```

`Core/Windows/UIWindow.Overloads.cs` L36

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(DateOnly source)
```

`Core/Windows/UIWindow.Overloads.cs` L37

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(TimeOnly source)
```

`Core/Windows/UIWindow.Overloads.cs` L38

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(TimeSpan source)
```

`Core/Windows/UIWindow.Overloads.cs` L39

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Add(Guid source)
```

`Core/Windows/UIWindow.Overloads.cs` L40

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(4)] public UICollection1D<T> Add<T>(T[] source)
```

`Core/Windows/UIWindow.Overloads.cs` L41

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UICollection1D<T> Add<T>(ExplicitExpression<T[]> source)
```

`Core/Windows/UIWindow.Overloads.cs` L42

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UICollection1D<T> Add<T,R>(ExplicitExpression<T[],R> source) where R : UIElement
```

`Core/Windows/UIWindow.Overloads.cs` L43

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(4)] public UICollection2D<T> Add<T>(T[,] source)
```

`Core/Windows/UIWindow.Overloads.cs` L44

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(4)] public UICollection3D<T> Add<T>(T[,,] source)
```

`Core/Windows/UIWindow.Overloads.cs` L45

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UICollection2D<T> Add<T>(ExplicitExpression<T[,]> source)
```

`Core/Windows/UIWindow.Overloads.cs` L46

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UICollection3D<T> Add<T>(ExplicitExpression<T[,,]> source)
```

`Core/Windows/UIWindow.Overloads.cs` L47

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UICollection2D<T> Add<T,R>(ExplicitExpression<T[,],R> source) where R : UIElement
```

`Core/Windows/UIWindow.Overloads.cs` L48

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UICollection3D<T> Add<T,R>(ExplicitExpression<T[,,],R> source) where R : UIElement
```

`Core/Windows/UIWindow.Overloads.cs` L49

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(3)] public UICollectionList<T> Add<T>(IList<T> source)
```

`Core/Windows/UIWindow.Overloads.cs` L50

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UICollectionList<T> Add<T>(ExplicitExpression<IList<T>> source)
```

`Core/Windows/UIWindow.Overloads.cs` L51

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UICollectionList<T> Add<T,R>(ExplicitExpression<IList<T>,R> source) where R : UIElement
```

`Core/Windows/UIWindow.Overloads.cs` L52

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(2)] public UICollectionReadOnlyList<T> Add<T>(IReadOnlyList<T> source)
```

`Core/Windows/UIWindow.Overloads.cs` L53

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UICollectionReadOnlyList<T> Add<T>(ExplicitExpression<IReadOnlyList<T>> source)
```

`Core/Windows/UIWindow.Overloads.cs` L54

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UICollectionReadOnlyList<T> Add<T,R>(ExplicitExpression<IReadOnlyList<T>,R> source) where R : UIElement
```

`Core/Windows/UIWindow.Overloads.cs` L55

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(1)] public UICollectionEnumerable<T> Add<T>(IEnumerable<T> source)
```

`Core/Windows/UIWindow.Overloads.cs` L56

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UICollectionEnumerable<T> Add<T>(ExplicitExpression<IEnumerable<T>> source)
```

`Core/Windows/UIWindow.Overloads.cs` L57

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UICollectionEnumerable<T> Add<T,R>(ExplicitExpression<IEnumerable<T>,R> source) where R : UIElement
```

`Core/Windows/UIWindow.Overloads.cs` L58

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UIElement? Add<S>(ExplicitExpression<S> source)
```

`Core/Windows/UIWindow.Overloads.cs` L59

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public R? Add<S,R>(ExplicitExpression<S,R> source) where R : UIElement
```

`Core/Windows/UIWindow.Overloads.cs` L60

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

<a id="m-insert-2"></a>

### `Insert`

49 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
[OverloadResolutionPriority(7)] public T? Insert<T>(int index, T? source) where T : UIElement
```

`Core/Windows/UIWindow.Overloads.cs` L61

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(6)] public UIElement? Insert(int index, UIElement? source)
```

`Core/Windows/UIWindow.Overloads.cs` L62

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(0)] public UIElement? Insert(int index, object? source)
```

`Core/Windows/UIWindow.Overloads.cs` L63

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIIndicator? Insert(int index, bool source)
```

`Core/Windows/UIWindow.Overloads.cs` L64

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, string? source)
```

`Core/Windows/UIWindow.Overloads.cs` L65

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, char source)
```

`Core/Windows/UIWindow.Overloads.cs` L66

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, byte source)
```

`Core/Windows/UIWindow.Overloads.cs` L67

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, sbyte source)
```

`Core/Windows/UIWindow.Overloads.cs` L68

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, short source)
```

`Core/Windows/UIWindow.Overloads.cs` L69

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, ushort source)
```

`Core/Windows/UIWindow.Overloads.cs` L70

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, int source)
```

`Core/Windows/UIWindow.Overloads.cs` L71

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, uint source)
```

`Core/Windows/UIWindow.Overloads.cs` L72

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, long source)
```

`Core/Windows/UIWindow.Overloads.cs` L73

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, ulong source)
```

`Core/Windows/UIWindow.Overloads.cs` L74

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, nint source)
```

`Core/Windows/UIWindow.Overloads.cs` L75

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, nuint source)
```

`Core/Windows/UIWindow.Overloads.cs` L76

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, Half source)
```

`Core/Windows/UIWindow.Overloads.cs` L77

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, float source)
```

`Core/Windows/UIWindow.Overloads.cs` L78

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, double source)
```

`Core/Windows/UIWindow.Overloads.cs` L79

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, decimal source)
```

`Core/Windows/UIWindow.Overloads.cs` L80

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, Int128 source)
```

`Core/Windows/UIWindow.Overloads.cs` L81

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, UInt128 source)
```

`Core/Windows/UIWindow.Overloads.cs` L82

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, BigInteger source)
```

`Core/Windows/UIWindow.Overloads.cs` L83

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, DateTime source)
```

`Core/Windows/UIWindow.Overloads.cs` L84

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, DateTimeOffset source)
```

`Core/Windows/UIWindow.Overloads.cs` L85

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, DateOnly source)
```

`Core/Windows/UIWindow.Overloads.cs` L86

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, TimeOnly source)
```

`Core/Windows/UIWindow.Overloads.cs` L87

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, TimeSpan source)
```

`Core/Windows/UIWindow.Overloads.cs` L88

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIText? Insert(int index, Guid source)
```

`Core/Windows/UIWindow.Overloads.cs` L89

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(4)] public UICollection1D<T> Insert<T>(int index, T[] source)
```

`Core/Windows/UIWindow.Overloads.cs` L90

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UICollection1D<T> Insert<T>(int index, ExplicitExpression<T[]> source)
```

`Core/Windows/UIWindow.Overloads.cs` L91

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UICollection1D<T> Insert<T,R>(int index, ExplicitExpression<T[],R> source) where R : UIElement
```

`Core/Windows/UIWindow.Overloads.cs` L92

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(4)] public UICollection2D<T> Insert<T>(int index, T[,] source)
```

`Core/Windows/UIWindow.Overloads.cs` L93

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(4)] public UICollection3D<T> Insert<T>(int index, T[,,] source)
```

`Core/Windows/UIWindow.Overloads.cs` L94

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UICollection2D<T> Insert<T>(int index, ExplicitExpression<T[,]> source)
```

`Core/Windows/UIWindow.Overloads.cs` L95

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UICollection3D<T> Insert<T>(int index, ExplicitExpression<T[,,]> source)
```

`Core/Windows/UIWindow.Overloads.cs` L96

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UICollection2D<T> Insert<T,R>(int index, ExplicitExpression<T[,],R> source) where R : UIElement
```

`Core/Windows/UIWindow.Overloads.cs` L97

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UICollection3D<T> Insert<T,R>(int index, ExplicitExpression<T[,,],R> source) where R : UIElement
```

`Core/Windows/UIWindow.Overloads.cs` L98

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(3)] public UICollectionList<T> Insert<T>(int index, IList<T> source)
```

`Core/Windows/UIWindow.Overloads.cs` L99

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UICollectionList<T> Insert<T>(int index, ExplicitExpression<IList<T>> source)
```

`Core/Windows/UIWindow.Overloads.cs` L100

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UICollectionList<T> Insert<T,R>(int index, ExplicitExpression<IList<T>,R> source) where R : UIElement
```

`Core/Windows/UIWindow.Overloads.cs` L101

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(2)] public UICollectionReadOnlyList<T> Insert<T>(int index, IReadOnlyList<T> source)
```

`Core/Windows/UIWindow.Overloads.cs` L102

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UICollectionReadOnlyList<T> Insert<T>(int index, ExplicitExpression<IReadOnlyList<T>> source)
```

`Core/Windows/UIWindow.Overloads.cs` L103

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UICollectionReadOnlyList<T> Insert<T,R>(int index, ExplicitExpression<IReadOnlyList<T>,R> source) where R : UIElement
```

`Core/Windows/UIWindow.Overloads.cs` L104

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(1)] public UICollectionEnumerable<T> Insert<T>(int index, IEnumerable<T> source)
```

`Core/Windows/UIWindow.Overloads.cs` L105

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UICollectionEnumerable<T> Insert<T>(int index, ExplicitExpression<IEnumerable<T>> source)
```

`Core/Windows/UIWindow.Overloads.cs` L106

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UICollectionEnumerable<T> Insert<T,R>(int index, ExplicitExpression<IEnumerable<T>,R> source) where R : UIElement
```

`Core/Windows/UIWindow.Overloads.cs` L107

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UIElement? Insert<S>(int index, ExplicitExpression<S> source)
```

`Core/Windows/UIWindow.Overloads.cs` L108

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public R? Insert<S,R>(int index, ExplicitExpression<S,R> source) where R : UIElement
```

`Core/Windows/UIWindow.Overloads.cs` L109

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

<a id="m-with-3"></a>

### `With`

49 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
[OverloadResolutionPriority(7)] public UIWindow With<T>(T? source) where T : UIElement
```

`Core/Windows/UIWindow.Overloads.cs` L111

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(6)] public UIWindow With(UIElement? source)
```

`Core/Windows/UIWindow.Overloads.cs` L112

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(0)] public UIWindow With(object? source)
```

`Core/Windows/UIWindow.Overloads.cs` L113

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIWindow With(bool source)
```

`Core/Windows/UIWindow.Overloads.cs` L114

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIWindow With(string? source)
```

`Core/Windows/UIWindow.Overloads.cs` L115

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIWindow With(char source)
```

`Core/Windows/UIWindow.Overloads.cs` L116

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIWindow With(byte source)
```

`Core/Windows/UIWindow.Overloads.cs` L117

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIWindow With(sbyte source)
```

`Core/Windows/UIWindow.Overloads.cs` L118

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIWindow With(short source)
```

`Core/Windows/UIWindow.Overloads.cs` L119

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIWindow With(ushort source)
```

`Core/Windows/UIWindow.Overloads.cs` L120

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIWindow With(int source)
```

`Core/Windows/UIWindow.Overloads.cs` L121

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIWindow With(uint source)
```

`Core/Windows/UIWindow.Overloads.cs` L122

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIWindow With(long source)
```

`Core/Windows/UIWindow.Overloads.cs` L123

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIWindow With(ulong source)
```

`Core/Windows/UIWindow.Overloads.cs` L124

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIWindow With(nint source)
```

`Core/Windows/UIWindow.Overloads.cs` L125

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIWindow With(nuint source)
```

`Core/Windows/UIWindow.Overloads.cs` L126

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIWindow With(Half source)
```

`Core/Windows/UIWindow.Overloads.cs` L127

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIWindow With(float source)
```

`Core/Windows/UIWindow.Overloads.cs` L128

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIWindow With(double source)
```

`Core/Windows/UIWindow.Overloads.cs` L129

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIWindow With(decimal source)
```

`Core/Windows/UIWindow.Overloads.cs` L130

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIWindow With(Int128 source)
```

`Core/Windows/UIWindow.Overloads.cs` L131

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIWindow With(UInt128 source)
```

`Core/Windows/UIWindow.Overloads.cs` L132

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIWindow With(BigInteger source)
```

`Core/Windows/UIWindow.Overloads.cs` L133

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIWindow With(DateTime source)
```

`Core/Windows/UIWindow.Overloads.cs` L134

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIWindow With(DateTimeOffset source)
```

`Core/Windows/UIWindow.Overloads.cs` L135

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIWindow With(DateOnly source)
```

`Core/Windows/UIWindow.Overloads.cs` L136

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIWindow With(TimeOnly source)
```

`Core/Windows/UIWindow.Overloads.cs` L137

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIWindow With(TimeSpan source)
```

`Core/Windows/UIWindow.Overloads.cs` L138

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(5)] public UIWindow With(Guid source)
```

`Core/Windows/UIWindow.Overloads.cs` L139

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(4)] public UIWindow With<T>(T[] source)
```

`Core/Windows/UIWindow.Overloads.cs` L140

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UIWindow With<T>(ExplicitExpression<T[]> source)
```

`Core/Windows/UIWindow.Overloads.cs` L141

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UIWindow With<T,R>(ExplicitExpression<T[],R> source) where R : UIElement
```

`Core/Windows/UIWindow.Overloads.cs` L142

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(4)] public UIWindow With<T>(T[,] source)
```

`Core/Windows/UIWindow.Overloads.cs` L143

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(4)] public UIWindow With<T>(T[,,] source)
```

`Core/Windows/UIWindow.Overloads.cs` L144

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UIWindow With<T>(ExplicitExpression<T[,]> source)
```

`Core/Windows/UIWindow.Overloads.cs` L145

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UIWindow With<T>(ExplicitExpression<T[,,]> source)
```

`Core/Windows/UIWindow.Overloads.cs` L146

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UIWindow With<T,R>(ExplicitExpression<T[,],R> source) where R : UIElement
```

`Core/Windows/UIWindow.Overloads.cs` L147

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UIWindow With<T,R>(ExplicitExpression<T[,,],R> source) where R : UIElement
```

`Core/Windows/UIWindow.Overloads.cs` L148

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(3)] public UIWindow With<T>(IList<T> source)
```

`Core/Windows/UIWindow.Overloads.cs` L149

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UIWindow With<T>(ExplicitExpression<IList<T>> source)
```

`Core/Windows/UIWindow.Overloads.cs` L150

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UIWindow With<T,R>(ExplicitExpression<IList<T>,R> source) where R : UIElement
```

`Core/Windows/UIWindow.Overloads.cs` L151

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(2)] public UIWindow With<T>(IReadOnlyList<T> source)
```

`Core/Windows/UIWindow.Overloads.cs` L152

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UIWindow With<T>(ExplicitExpression<IReadOnlyList<T>> source)
```

`Core/Windows/UIWindow.Overloads.cs` L153

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UIWindow With<T,R>(ExplicitExpression<IReadOnlyList<T>,R> source) where R : UIElement
```

`Core/Windows/UIWindow.Overloads.cs` L154

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(1)] public UIWindow With<T>(IEnumerable<T> source)
```

`Core/Windows/UIWindow.Overloads.cs` L155

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UIWindow With<T>(ExplicitExpression<IEnumerable<T>> source)
```

`Core/Windows/UIWindow.Overloads.cs` L156

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UIWindow With<T,R>(ExplicitExpression<IEnumerable<T>,R> source) where R : UIElement
```

`Core/Windows/UIWindow.Overloads.cs` L157

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UIWindow With<S>(ExplicitExpression<S> source)
```

`Core/Windows/UIWindow.Overloads.cs` L158

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

```csharp
[OverloadResolutionPriority(8)] public UIWindow With<S,R>(ExplicitExpression<S,R> source) where R : UIElement
```

`Core/Windows/UIWindow.Overloads.cs` L159

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

<a id="m-application-4"></a>

### `Application`

```csharp
public UIApplication? Application { get; internal set; }
```

`Core/Windows/UIWindow.cs` L13

<a id="m-name-6"></a>

### `Name`

```csharp
public string? Name { get; set; }
```

`Core/Windows/UIWindow.cs` L17–34

Local names in the expression or body  
[`Application`](UIWindow.md#m-application-4) · [`_name`](UIWindow.md#m-name-5) · [`VerifyAccess`](UIWindow.md#m-verifyaccess-28)

<a id="m-nativewindow-21"></a>

### `NativeWindow`

The underlying WinUI window can be absent before creation. Use the Native extension to declare configuration ahead of time.

```csharp
public Window? NativeWindow { get; }
```

`Core/Windows/UIWindow.cs` L114

Local names in the expression or body  
[`_nativeWindow`](UIWindow.md#m-nativewindow-8)

Expression  `_nativeWindow`

<a id="m-isopen-22"></a>

### `IsOpen`

Use to distinguish a currently open native window from a retained logical window declaration.

```csharp
public bool IsOpen { get; }
```

`Core/Windows/UIWindow.cs` L116

Local names in the expression or body  
[`_nativeWindow`](UIWindow.md#m-nativewindow-8)

Expression  `_nativeWindow != null`

<a id="m-root-25"></a>

### `Root`

Assign a UIContainer with no competing owner. Use the Content extension for fluent construction.

```csharp
public UIContainer? Root { get; set; }
```

`Core/Windows/UIWindow.cs` L122–126

Local names in the expression or body  
[`ExecuteLifecycle`](UIWindow.md#m-executelifecycle-17) · [`_root`](UIWindow.md#m-root-24) · [`SetRoot`](UIWindow.md#m-setroot-26)

<a id="m-uiwindow-27"></a>

### `UIWindow`

Construction options. Check the defaults and any delegation to another constructor below.

```csharp
public UIWindow(string? name = null)
```

`Core/Windows/UIWindow.cs` L201

Local names in the expression or body  
[`Name`](UIWindow.md#m-name-6)

<a id="m-open-43"></a>

### `Open`

```csharp
public void Open(bool activate = true)
```

`Core/Windows/UIWindow.cs` L478–479

Local names in the expression or body  
[`OpenCore`](UIWindow.md#m-opencore-44)

<a id="m-activate-45"></a>

### `Activate`

```csharp
public void Activate()
```

`Core/Windows/UIWindow.cs` L522

Local names in the expression or body  
[`Open`](UIWindow.md#m-open-43)

<a id="m-close-46"></a>

### `Close`

```csharp
public void Close()
```

`Core/Windows/UIWindow.cs` L524–525

Local names in the expression or body  
[`_nativeWindow`](UIWindow.md#m-nativewindow-8)

<a id="m-this-49"></a>

### `this[]`

Indexed access. The declaration gives the index order and the available accessors.

```csharp
public dynamic? this[string name] { get; set; }
```

`Core/Windows/UIWindow.cs` L580–584

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48) · [`Get`](UIWindow.md#m-get-50)

<a id="m-get-50"></a>

### `Get`

2 declarations in this group. Use the parameter types and generic constraints to select an overload.

```csharp
public UIElement? Get(string name)
```

`Core/Windows/UIWindow.cs` L586–590

Local names in the expression or body  
[`_root`](UIWindow.md#m-root-24) · [`VerifyAccess`](UIWindow.md#m-verifyaccess-28)

```csharp
public T? Get<T>(string name) where T : UIElement
```

`Core/Windows/UIWindow.cs` L592

<a id="m-trygetmember-51"></a>

### `TryGetMember`

```csharp
public override bool TryGetMember(GetMemberBinder binder, out object? result)
```

`Core/Windows/UIWindow.cs` L594–598

Local names in the expression or body  
[`Name`](UIWindow.md#m-name-6) · [`Get`](UIWindow.md#m-get-50)

<a id="m-trysetmember-52"></a>

### `TrySetMember`

```csharp
public override bool TrySetMember(SetMemberBinder binder, object? value)
```

`Core/Windows/UIWindow.cs` L600–601

Local names in the expression or body  
[`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

<a id="m-tryinvokemember-53"></a>

### `TryInvokeMember`

```csharp
public override bool TryInvokeMember(InvokeMemberBinder binder, object?[]? args, out object? result)
```

`Core/Windows/UIWindow.cs` L603–611

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`Insert`](UIWindow.md#m-insert-2) · [`Name`](UIWindow.md#m-name-6) · [`RequireCompositionRoot`](UIWindow.md#m-requirecompositionroot-48)

<a id="m-name-5"></a>

### `_name`

```csharp
private string? _name
```

`Core/Windows/UIWindow.cs` L15

<a id="m-nativeowners-7"></a>

### `NativeOwners`

```csharp
private static readonly ConditionalWeakTable<Window, UIWindow> NativeOwners
```

`Core/Windows/UIWindow.cs` L36–37

Local names in the expression or body  
[`UIWindow`](UIWindow.md#m-uiwindow-27)

<a id="m-nativewindow-8"></a>

### `_nativeWindow`

```csharp
private Window? _nativeWindow
```

`Core/Windows/UIWindow.cs` L39

<a id="m-mountedcontent-9"></a>

### `_mountedContent`

```csharp
private FrameworkElement? _mountedContent
```

`Core/Windows/UIWindow.cs` L40

<a id="m-layerhost-10"></a>

### `_layerHost`

```csharp
private WindowLayerHost? _layerHost
```

`Core/Windows/UIWindow.cs` L41

<a id="m-currentlayerhost-11"></a>

### `CurrentLayerHost`

```csharp
internal WindowLayerHost? CurrentLayerHost { get; }
```

`Core/Windows/UIWindow.cs` L43

Local names in the expression or body  
[`_layerHost`](UIWindow.md#m-layerhost-10)

Expression  `_layerHost`

<a id="m-ensurelayerhost-12"></a>

### `EnsureLayerHost`

```csharp
internal WindowLayerHost EnsureLayerHost()
```

`Core/Windows/UIWindow.cs` L45–80

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_nativeWindow`](UIWindow.md#m-nativewindow-8) · [`_mountedContent`](UIWindow.md#m-mountedcontent-9) · [`_layerHost`](UIWindow.md#m-layerhost-10) · [`VerifyAccess`](UIWindow.md#m-verifyaccess-28) · [`MountContent`](UIWindow.md#m-mountcontent-39)

<a id="m-dispatcher-13"></a>

### `_dispatcher`

```csharp
private DispatcherQueue? _dispatcher
```

`Core/Windows/UIWindow.cs` L81

<a id="m-owningthread-14"></a>

### `_owningThread`

```csharp
private int? _owningThread
```

`Core/Windows/UIWindow.cs` L82

<a id="m-lifecyclebusy-15"></a>

### `_lifecycleBusy`

```csharp
private bool _lifecycleBusy
```

`Core/Windows/UIWindow.cs` L83

<a id="m-verifylifecycleidle-16"></a>

### `VerifyLifecycleIdle`

```csharp
internal void VerifyLifecycleIdle()
```

`Core/Windows/UIWindow.cs` L85–90

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_lifecycleBusy`](UIWindow.md#m-lifecyclebusy-15)

<a id="m-executelifecycle-17"></a>

### `ExecuteLifecycle`

```csharp
private void ExecuteLifecycle(Action action)
```

`Core/Windows/UIWindow.cs` L92–108

Local names in the expression or body  
[`_lifecycleBusy`](UIWindow.md#m-lifecyclebusy-15) · [`VerifyLifecycleIdle`](UIWindow.md#m-verifylifecycleidle-16) · [`VerifyAccess`](UIWindow.md#m-verifyaccess-28)

<a id="m-factory-18"></a>

### `_factory`

```csharp
private Func<Window> _factory
```

`Core/Windows/UIWindow.cs` L109

Expression  `new Window()`

<a id="m-nativeconfigurations-19"></a>

### `_nativeConfigurations`

```csharp
private readonly List<Action<Window>> _nativeConfigurations
```

`Core/Windows/UIWindow.cs` L111

<a id="m-nativeeffects-20"></a>

### `_nativeEffects`

```csharp
private readonly List<ReactiveEffect> _nativeEffects
```

`Core/Windows/UIWindow.cs` L112

<a id="m-hasthreadaffinity-23"></a>

### `HasThreadAffinity`

```csharp
internal bool HasThreadAffinity { get; }
```

`Core/Windows/UIWindow.cs` L118

Local names in the expression or body  
[`_owningThread`](UIWindow.md#m-owningthread-14)

Expression  `_owningThread != null`

<a id="m-root-24"></a>

### `_root`

```csharp
private UIContainer? _root
```

`Core/Windows/UIWindow.cs` L120

<a id="m-setroot-26"></a>

### `SetRoot`

```csharp
private void SetRoot(UIContainer? value)
```

`Core/Windows/UIWindow.cs` L128–199

Direct throws in source include `InvalidOperationException`, `AggregateException`.

Local names in the expression or body  
[`_mountedContent`](UIWindow.md#m-mountedcontent-9) · [`_root`](UIWindow.md#m-root-24) · [`MountContent`](UIWindow.md#m-mountcontent-39) · [`UnmountContent`](UIWindow.md#m-unmountcontent-40)

<a id="m-verifyaccess-28"></a>

### `VerifyAccess`

```csharp
internal void VerifyAccess()
```

`Core/Windows/UIWindow.cs` L203–214

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`Application`](UIWindow.md#m-application-4) · [`_dispatcher`](UIWindow.md#m-dispatcher-13) · [`_owningThread`](UIWindow.md#m-owningthread-14) · [`_root`](UIWindow.md#m-root-24) · [`Open`](UIWindow.md#m-open-43)

<a id="m-stylesheet-29"></a>

### `_stylesheet`

```csharp
private Stylesheet? _stylesheet
```

`Core/Windows/UIWindow.cs` L216

<a id="m-declaredstylesheet-30"></a>

### `DeclaredStylesheet`

```csharp
internal Stylesheet? DeclaredStylesheet { get; }
```

`Core/Windows/UIWindow.cs` L218

Local names in the expression or body  
[`_stylesheet`](UIWindow.md#m-stylesheet-29)

Expression  `_stylesheet`

<a id="m-setstylesheet-31"></a>

### `SetStylesheet`

```csharp
internal void SetStylesheet(Stylesheet stylesheet)
```

`Core/Windows/UIWindow.cs` L220–239

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`VerifyLifecycleIdle`](UIWindow.md#m-verifylifecycleidle-16) · [`IsOpen`](UIWindow.md#m-isopen-22) · [`VerifyAccess`](UIWindow.md#m-verifyaccess-28) · [`_stylesheet`](UIWindow.md#m-stylesheet-29)

<a id="m-resolvestylesheet-32"></a>

### `ResolveStylesheet`

```csharp
internal Stylesheet? ResolveStylesheet(UIApplication? application)
```

`Core/Windows/UIWindow.cs` L241–244

Local names in the expression or body  
[`_root`](UIWindow.md#m-root-24) · [`_stylesheet`](UIWindow.md#m-stylesheet-29) · [`DeclaredStylesheet`](UIWindow.md#m-declaredstylesheet-30)

<a id="m-validatestylesheettransition-33"></a>

### `ValidateStylesheetTransition`

```csharp
internal void ValidateStylesheetTransition(UIApplication? destination)
```

`Core/Windows/UIWindow.cs` L246–257

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`Application`](UIWindow.md#m-application-4) · [`IsOpen`](UIWindow.md#m-isopen-22) · [`VerifyAccess`](UIWindow.md#m-verifyaccess-28) · [`ResolveStylesheet`](UIWindow.md#m-resolvestylesheet-32) · [`Open`](UIWindow.md#m-open-43)

<a id="m-setfactory-34"></a>

### `SetFactory`

```csharp
internal void SetFactory(Func<Window> factory)
```

`Core/Windows/UIWindow.cs` L259–271

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`VerifyLifecycleIdle`](UIWindow.md#m-verifylifecycleidle-16) · [`_factory`](UIWindow.md#m-factory-18) · [`IsOpen`](UIWindow.md#m-isopen-22) · [`VerifyAccess`](UIWindow.md#m-verifyaccess-28)

<a id="m-addnativeconfiguration-35"></a>

### `AddNativeConfiguration`

```csharp
internal void AddNativeConfiguration(Action<Window> configure)
```

`Core/Windows/UIWindow.cs` L273–285

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`VerifyLifecycleIdle`](UIWindow.md#m-verifylifecycleidle-16) · [`_nativeConfigurations`](UIWindow.md#m-nativeconfigurations-19) · [`IsOpen`](UIWindow.md#m-isopen-22) · [`VerifyAccess`](UIWindow.md#m-verifyaccess-28)

<a id="m-applynativeconfigurations-36"></a>

### `ApplyNativeConfigurations`

```csharp
private void ApplyNativeConfigurations()
```

`Core/Windows/UIWindow.cs` L287–305

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`_nativeWindow`](UIWindow.md#m-nativewindow-8) · [`_nativeConfigurations`](UIWindow.md#m-nativeconfigurations-19) · [`_nativeEffects`](UIWindow.md#m-nativeeffects-20) · [`VerifyAccess`](UIWindow.md#m-verifyaccess-28)

<a id="m-clearnativeeffects-37"></a>

### `ClearNativeEffects`

```csharp
private void ClearNativeEffects()
```

`Core/Windows/UIWindow.cs` L307–327

Direct throws in source include `AggregateException`.

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`_nativeEffects`](UIWindow.md#m-nativeeffects-20)

<a id="m-clonecore-38"></a>

### `CloneCore`

```csharp
internal UIWindow CloneCore()
```

`Core/Windows/UIWindow.cs` L329–344

Local names in the expression or body  
[`Name`](UIWindow.md#m-name-6) · [`VerifyLifecycleIdle`](UIWindow.md#m-verifylifecycleidle-16) · [`_factory`](UIWindow.md#m-factory-18) · [`_nativeConfigurations`](UIWindow.md#m-nativeconfigurations-19) · [`_root`](UIWindow.md#m-root-24) · [`Root`](UIWindow.md#m-root-25) · [`UIWindow`](UIWindow.md#m-uiwindow-27) · [`VerifyAccess`](UIWindow.md#m-verifyaccess-28) · [`_stylesheet`](UIWindow.md#m-stylesheet-29)

<a id="m-mountcontent-39"></a>

### `MountContent`

```csharp
private void MountContent()
```

`Core/Windows/UIWindow.cs` L346–389

Direct throws in source include `InvalidOperationException`, `AggregateException`.

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`_nativeWindow`](UIWindow.md#m-nativewindow-8) · [`_mountedContent`](UIWindow.md#m-mountedcontent-9) · [`_layerHost`](UIWindow.md#m-layerhost-10) · [`_root`](UIWindow.md#m-root-24)

<a id="m-unmountcontent-40"></a>

### `UnmountContent`

```csharp
private void UnmountContent(bool detach = true)
```

`Core/Windows/UIWindow.cs` L391–414

Direct throws in source include `AggregateException`.

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`_nativeWindow`](UIWindow.md#m-nativewindow-8) · [`_mountedContent`](UIWindow.md#m-mountedcontent-9) · [`_layerHost`](UIWindow.md#m-layerhost-10)

<a id="m-attach-41"></a>

### `Attach`

```csharp
internal void Attach(Window window)
```

`Core/Windows/UIWindow.cs` L416–417

Local names in the expression or body  
[`AttachCore`](UIWindow.md#m-attachcore-42)

<a id="m-attachcore-42"></a>

### `AttachCore`

```csharp
private void AttachCore(Window window)
```

`Core/Windows/UIWindow.cs` L419–476

Direct throws in source include `InvalidOperationException`, `AggregateException`.

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`Application`](UIWindow.md#m-application-4) · [`NativeOwners`](UIWindow.md#m-nativeowners-7) · [`_nativeWindow`](UIWindow.md#m-nativewindow-8) · [`_dispatcher`](UIWindow.md#m-dispatcher-13) · [`_owningThread`](UIWindow.md#m-owningthread-14) · [`IsOpen`](UIWindow.md#m-isopen-22) · [`VerifyAccess`](UIWindow.md#m-verifyaccess-28) · [`ApplyNativeConfigurations`](UIWindow.md#m-applynativeconfigurations-36) · [`ClearNativeEffects`](UIWindow.md#m-clearnativeeffects-37) · [`MountContent`](UIWindow.md#m-mountcontent-39) · [`NativeWindow_Closed`](UIWindow.md#m-nativewindow-closed-47)

<a id="m-opencore-44"></a>

### `OpenCore`

```csharp
private void OpenCore(bool activate)
```

`Core/Windows/UIWindow.cs` L481–520

Direct throws in source include `InvalidOperationException`, `AggregateException`.

Local names in the expression or body  
[`NativeOwners`](UIWindow.md#m-nativeowners-7) · [`_nativeWindow`](UIWindow.md#m-nativewindow-8) · [`_factory`](UIWindow.md#m-factory-18) · [`IsOpen`](UIWindow.md#m-isopen-22) · [`VerifyAccess`](UIWindow.md#m-verifyaccess-28) · [`AttachCore`](UIWindow.md#m-attachcore-42) · [`Activate`](UIWindow.md#m-activate-45) · [`Close`](UIWindow.md#m-close-46)

<a id="m-nativewindow-closed-47"></a>

### `NativeWindow_Closed`

```csharp
private void NativeWindow_Closed( object sender, WindowEventArgs args)
```

`Core/Windows/UIWindow.cs` L527–572

Direct throws in source include `AggregateException`.

Local names in the expression or body  
[`Add`](UIWindow.md#m-add-1) · [`NativeOwners`](UIWindow.md#m-nativeowners-7) · [`_nativeWindow`](UIWindow.md#m-nativewindow-8) · [`_dispatcher`](UIWindow.md#m-dispatcher-13) · [`_lifecycleBusy`](UIWindow.md#m-lifecyclebusy-15) · [`ClearNativeEffects`](UIWindow.md#m-clearnativeeffects-37) · [`UnmountContent`](UIWindow.md#m-unmountcontent-40)

<a id="m-requirecompositionroot-48"></a>

### `RequireCompositionRoot`

```csharp
private UIContainer RequireCompositionRoot()
```

`Core/Windows/UIWindow.cs` L574–578

Direct throws in source include `InvalidOperationException`.

Local names in the expression or body  
[`_root`](UIWindow.md#m-root-24) · [`VerifyAccess`](UIWindow.md#m-verifyaccess-28)
